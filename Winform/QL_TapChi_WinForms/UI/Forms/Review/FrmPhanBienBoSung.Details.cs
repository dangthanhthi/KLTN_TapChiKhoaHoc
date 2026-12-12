using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanBienBoSung
{
    private SupplementalReviewSnapshot? _detailsSource;
    private string? _detailsLanguage;

    private void ConfigureSavedPlanDetails()
    {
        if (_savedPlanDetails.ColumnCount == 0)
        {
            _savedPlanDetails.ColumnCount = 1;
            _savedPlanDetails.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        }
        if (_assignmentMetadata.ColumnCount == 0)
        {
            _assignmentMetadata.ColumnCount = 2;
            _assignmentMetadata.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, EditorialDialogLayout.Px(this, 160)));
            _assignmentMetadata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        }
        txtPlanReadOnly.Visible = false;
        txtAssignmentDetails.Visible = false;
    }

    private void RenderSavedPlanDetails()
    {
        if(_savedPlanDetails==null)return;
        // The assignment card is useful after an invitation exists. Before that,
        // the header already displays the proposal state.
        pnlStatusAssignmentCard.Visible=_snapshot?.Assignment!=null;
        txtPlanReadOnly.Visible=false;
        txtAssignmentDetails.Visible=false;
        string language=LanguageService.CurrentLanguage;
        if(ReferenceEquals(_detailsSource,_snapshot)&&_detailsLanguage==language)return;
        _detailsSource=_snapshot;_detailsLanguage=language;
        var old=_savedPlanDetails.Controls.Cast<Control>().ToArray();
        _savedPlanDetails.Controls.Clear();foreach(var c in old)c.Dispose();
        _savedPlanDetails.RowStyles.Clear();_savedPlanDetails.RowCount=0;
        if(_assignmentMetadata!=null)
        {
            foreach(var c in _assignmentMetadata.Controls.Cast<Control>().ToArray())c.Dispose();
            _assignmentMetadata.Controls.Clear();_assignmentMetadata.RowStyles.Clear();_assignmentMetadata.RowCount=0;
        }
        if(_snapshot?.Plan is not { } plan)return;
        bool en=language=="en";
        int P(int n)=>EditorialDialogLayout.Px(this,n);
        void Add(Control c)
        {
            int row=_savedPlanDetails.RowCount++;
            _savedPlanDetails.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            c.Dock=DockStyle.Top;c.Margin=new Padding(0,0,0,P(12));
            _savedPlanDetails.Controls.Add(c,0,row);
        }
        var metadata=new TableLayoutPanel
        {
            Name="savedPlanMetadata",AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,
            ColumnCount=2,BackColor=Color.White,Padding=Padding.Empty
        };
        metadata.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute,P(160)));
        metadata.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,100));
        void Row(string label,string? value)
        {
            int row=metadata.RowCount++;
            metadata.Controls.Add(new Label{Text=label,Font=new Font("Segoe UI",11,FontStyle.Bold),ForeColor=Color.Black},0,row);
            metadata.Controls.Add(new Label{Text=string.IsNullOrWhiteSpace(value)?"—":value,Font=new Font("Segoe UI",11),ForeColor=Color.Black},1,row);
        }
        var reviewer=_snapshot.Candidates.FirstOrDefault(c=>c.ReviewerId==plan.Draft.ReviewerId);
        if(_snapshot.Assignment is { } assignment && _assignmentMetadata!=null)
        {
            void Progress(string label,string? value)
            {
                int row=_assignmentMetadata.RowCount++;
                _assignmentMetadata.Controls.Add(new Label{Text=label,Font=new Font("Segoe UI",11,FontStyle.Bold),ForeColor=Color.Black},0,row);
                _assignmentMetadata.Controls.Add(new Label{Text=string.IsNullOrWhiteSpace(value)?"—":value,Font=new Font("Segoe UI",11),ForeColor=Color.Black},1,row);
            }
            Progress(en?"Reviewer":"Chuyên gia",assignment.Name);
            Progress(en?"Status":"Trạng thái",TranslateAssignmentStatus(assignment.Status));
            Progress(en?"Response deadline":"Hạn trả lời",assignment.ResponseDue?.ToString("dd/MM/yyyy"));
            Progress(en?"Review deadline":"Hạn nộp nhận xét",assignment.CompletionDue?.ToString("dd/MM/yyyy"));
            if(assignment.EvaluatedAt.HasValue)
            {
                Progress(en?"Submitted":"Ngày nhận phiếu",assignment.EvaluatedAt.Value.ToString("dd/MM/yyyy HH:mm"));
                Progress(en?"Recommendation":"Kiến nghị",TranslateRecommendation(assignment.Recommendation));
            }
            MetadataTableLayout.Configure(_assignmentMetadata);
        }
        else
        {
            Row(en?"Reviewer":"Chuyên gia",reviewer?.Name ?? (en?$"Reviewer #{plan.Draft.ReviewerId}":$"Chuyên gia #{plan.Draft.ReviewerId}"));
            if(!string.IsNullOrWhiteSpace(reviewer?.Affiliation))Row(en?"Institution":"Đơn vị",reviewer.Affiliation);
            Row(en?"Response deadline":"Hạn trả lời",plan.Draft.ResponseDue.ToString("dd/MM/yyyy"));
            Row(en?"Review deadline":"Hạn nộp nhận xét",plan.Draft.CompletionDue.ToString("dd/MM/yyyy"));
        }
        Row(en?"Proposed by":"Người đề nghị",plan.EditorName);
        Row(en?"Submitted":"Ngày đề nghị",plan.ProposedAtUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"));
        MetadataTableLayout.Configure(metadata);Add(metadata);
        Add(PlanComment(en?"Proposal reason":"Lý do đề nghị",plan.Draft.Reason));
        Add(PlanComment(en?"Instructions sent to reviewer":"Yêu cầu đối với chuyên gia",plan.Draft.Scope));
        if(!string.IsNullOrWhiteSpace(plan.ApprovalReason))
        {
            Row(en?"Approved by":"Người duyệt",plan.ApprovedName);
            if(plan.ApprovedAtUtc.HasValue)Row(en?"Approved":"Ngày duyệt",plan.ApprovedAtUtc.Value.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"));
            MetadataTableLayout.Configure(metadata);
            Add(PlanComment(en?"Approval comments":"Ý kiến duyệt",plan.ApprovalReason));
        }
        if(!string.IsNullOrWhiteSpace(plan.ReturnReason))Add(PlanComment(en?"Requested updates":"Nội dung cần bổ sung",plan.ReturnReason));
        if(!string.IsNullOrWhiteSpace(plan.CancellationReason))Add(PlanComment(en?"Cancellation reason":"Lý do hủy đề nghị",plan.CancellationReason));
    }

    private Panel PlanComment(string heading,string? text)
    {
        int P(int n)=>EditorialDialogLayout.Px(this,n);
        var panel=new Panel{AutoSize=true,AutoSizeMode=AutoSizeMode.GrowAndShrink,Padding=new Padding(P(12)),BackColor=Color.White};
        var title=new Label{Text=heading,Dock=DockStyle.Top,AutoSize=true,Font=new Font("Segoe UI",11,FontStyle.Bold),ForeColor=Color.Black,Padding=new Padding(0,0,0,P(8)),UseMnemonic=false};
        var body=new TextBox{Text=text??"",Dock=DockStyle.Top,Multiline=true,ReadOnly=true,WordWrap=true,BorderStyle=BorderStyle.None,ScrollBars=ScrollBars.None,Font=new Font("Segoe UI",11),BackColor=Color.White,ForeColor=Color.Black};
        void Fit()
        {
            int width=Math.Max(P(50),body.ClientSize.Width-P(4));
            int h=TextRenderer.MeasureText(string.IsNullOrEmpty(body.Text)?"—":body.Text,body.Font,new Size(width,int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl).Height+P(12);
            if(body.Height!=h)body.Height=h;
            title.MaximumSize=new Size(Math.Max(1,panel.ClientSize.Width-panel.Padding.Horizontal),0);
        }
        body.SizeChanged+=(_,_)=>Fit();body.TextChanged+=(_,_)=>Fit();panel.SizeChanged+=(_,_)=>Fit();
        panel.Controls.Add(body);panel.Controls.Add(title);
        panel.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,Math.Max(0,panel.Width-1),Math.Max(0,panel.Height-1));};
        Fit();return panel;
    }
}
