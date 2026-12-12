using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmChuanBiPhanBien
{
    private bool _readablePreparationReady, _fittingPreparation;
    private readonly Dictionary<TextBox,Panel> _preparationInputs=new();
    private void ConfigureReadablePreparation()
    {
        WorkflowHeaderPresentation.Reload(this, btnReload, null, () => _snapshot != null);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpHeaderBadges);
        void Typography(Control root)
        {
            foreach(Control control in root.Controls)
            {
                if(control is Label label&&label!=lblArticleTitle)label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);
                else if(control is TextBox or ComboBox or CheckBox or DateTimePicker)control.Font=new Font("Segoe UI",11F);
                Typography(control);
            }
        }
        Typography(this);
        lblRound.ForeColor = Color.FromArgb(71,85,105);
        lblRound.BackColor = Color.FromArgb(241,245,249);
        lblRound.Font = new Font("Segoe UI",11F,FontStyle.Bold);
        SearchPlaceholderWindow.Attach(txtSearchReviewer);
        foreach(var input in new[]{txtAnonymousFilePath,txtSearchReviewer})
        {
            var parent=input.Parent!;int index=parent.Controls.GetChildIndex(input);
            var frame=new Panel{Name=input.Name+"Frame",BackColor=input.BackColor,Dock=DockStyle.Fill};
            parent.Controls.Add(frame);input.Parent=frame;parent.Controls.SetChildIndex(frame,index);
            if(input==txtAnonymousFilePath){pnlUploadRow.Controls.Add(frame,0,0);pnlUploadRow.RowCount=1;}
            input.BorderStyle=BorderStyle.None;input.Dock=DockStyle.None;input.Anchor=AnchorStyles.Left|AnchorStyles.Top;
            frame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColorStrong);e.Graphics.DrawRectangle(pen,0,0,Math.Max(0,frame.Width-1),Math.Max(0,frame.Height-1));};
            frame.SizeChanged+=(_,_)=>FitReadablePreparation();_preparationInputs.Add(input,frame);
        }
        foreach(var grid in new[]{dgvFiles,dgvAssignments})
        {grid.Font=UITheme.FontBody;grid.DefaultCellStyle.Font=UITheme.FontBody;ManualGridColumnSizing.Configure(grid);}
        _readablePreparationReady=true;
        SizeChanged+=(_,_)=>FitReadablePreparation();Shown+=(_,_)=>FitReadablePreparation();
    }
    private void FitReadablePreparation()
    {
        if(!_readablePreparationReady||_fittingPreparation||IsDisposed)return;
        _fittingPreparation=true;
        try
        {
            int Px(int value)=>(int)Math.Round(value*DeviceDpi/96.0);
            using var graphics=CreateGraphics();var blue=ButtonPalette.Primary;
            foreach(var button in new[]{btnReload,btnClose,btnBack,btnNext,btnPrimaryAction,btnOpenFile,btnDownloadFile,btnBrowseFile,btnStep1,btnStep2})
            {
                if(button.Font.SizeInPoints!=11F||!button.Font.Bold)button.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                button.AutoSize=false;button.Padding=new Padding(Px(14),0,Px(14),0);button.Height=Px(40);
                if(button.Parent!=flpPreparationActions&&button.Parent!=flpPreparationLeading)button.Width=TextRenderer.MeasureText(graphics,button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+Px(32);
                button.UseConfiguredColors=true;button.NormalColor=Color.White;button.ForeColor=UITheme.TextPrimary;
                button.BorderColor=UITheme.BorderColor;button.HoverColor=UITheme.Sky050;button.PressedColor=UITheme.Sky100;
                button.Margin=new Padding(0,0,Px(8),Px(8));
            }
            pnlStepTabBar.WrapContents=true;
            btnPrimaryAction.NormalColor=blue;btnPrimaryAction.ForeColor=Color.White;btnPrimaryAction.BorderColor=blue;
            btnPrimaryAction.HoverColor=Color.FromArgb(10,96,151);btnPrimaryAction.PressedColor=Color.FromArgb(8,78,123);
            foreach(var button in new[]{btnStep1,btnStep2})
            {bool active=button==(_currentStep==1?btnStep1:btnStep2);QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(button, active);button.NormalColor=active?UITheme.Sky100:Color.White;button.BorderColor=active?blue:UITheme.BorderColor;button.ForeColor=active?blue:UITheme.TextPrimary;}
            foreach(var label in new[]{lblArticleCode,lblRound,lblStage})
            {
                bool bold=true;
                if(label.Font.SizeInPoints!=11F||label.Font.Bold!=bold)label.Font=bold?new Font("Segoe UI",11F,FontStyle.Bold):UITheme.FontBody;
                label.AutoSize=false;label.TextAlign=ContentAlignment.MiddleLeft;
                label.Padding=new Padding(Px(8),0,Px(8),0);label.Margin=new Padding(0,Px(4),Px(8),Px(4));
                
            }
            btnReload.Location=new Point(Math.Max(0,pnlHeaderTop.ClientSize.Width-btnReload.Width),0);
            flpHeaderBadges.Width=Math.Max(Px(100),btnReload.Left-Px(12));flpHeaderBadges.Height=Px(40);pnlHeaderTop.Height=Px(48);
            pnlFooter.Padding=new Padding(Px(16),Px(12),Px(16),Px(12));
            foreach(var button in new[]{btnBack,btnNext,btnClose,btnPrimaryAction})button.Dock=DockStyle.None;
            WorkflowActionLayout.Footer(pnlFooter,flpPreparationActions,flpPreparationLeading);
            foreach(var combo in new[]{cboReviewer1,cboReviewer2,cboReviewer3,cboReviewer4})
            {
                int desired=combo.Items.Cast<object>().Select(item=>TextRenderer.MeasureText(graphics,item.ToString(),combo.Font).Width+Px(32)).DefaultIfEmpty(combo.Width).Max();
                combo.DropDownWidth=Math.Max(1,Math.Max(combo.Width,Math.Min(Screen.FromControl(this).WorkingArea.Width-Px(32),desired)));
                combo.IntegralHeight=false;combo.DropDownHeight=Px(240);
            }
            pnlUploadRow.AutoSize=false;pnlUploadRow.Height=Px(48);pnlUploadRow.RowStyles[0].SizeType=SizeType.Absolute;pnlUploadRow.RowStyles[0].Height=Px(48);
            pnlUploadRow.ColumnStyles[1].Width=btnBrowseFile.Width+Px(8);btnBrowseFile.Dock=DockStyle.Fill;btnBrowseFile.Anchor=AnchorStyles.None;btnBrowseFile.Margin=new Padding(0,Px(4),0,Px(4));
            pnlSearchRow.Height=Px(48);
            foreach(var pair in _preparationInputs)
            {pair.Value.Margin=new Padding(0,Px(4),Px(8),Px(4));pair.Key.SetBounds(Px(12),Math.Max(0,(pair.Value.Height-pair.Key.PreferredHeight)/2),Math.Max(1,pair.Value.Width-Px(24)),pair.Key.PreferredHeight);}
            FitReviewerLabels();
            foreach(var pair in new[]{(lblReviewer1,cboReviewer1),(lblReviewer2,cboReviewer2),(lblReviewer3,cboReviewer3),(lblReviewer4,cboReviewer4)})
            {
                var label=pair.Item1;var combo=pair.Item2;
                label.AutoSize=false;
                label.Dock=DockStyle.Top;
                label.TextAlign=ContentAlignment.MiddleLeft;
                label.Margin=new Padding(label.Margin.Left,combo.Parent!.Margin.Top+combo.Top,label.Margin.Right,0);
                label.Height=combo.Height;
            }
            lblInviteSummary.Font=UITheme.FontBody;lblInviteSummary.ForeColor=UITheme.TextPrimary;lblInviteSummary.BackColor=Color.White;
            foreach(var info in new[]{lblReviewerInfo1,lblReviewerInfo2,lblReviewerInfo3,lblReviewerInfo4})
            {
                if(info.Font.SizeInPoints!=11F)info.Font=new Font("Segoe UI",11F);
                info.AutoSize=true;info.MaximumSize=new Size(Math.Max(Px(100),info.Parent!.ClientSize.Width-info.Parent.Padding.Horizontal),0);
            }
            foreach(var label in new[]{lblStep1Title,lblStep2Title,lblUploadHeader,lblInviteSummary,lblErrorMessage})
            {label.AutoSize=true;label.MaximumSize=new Size(Math.Max(Px(100),label.Parent!.ClientSize.Width-label.Parent.Padding.Horizontal-Px(8)),0);}
            // A Dock.Top AutoSize panel retains its previous preferred height when
            // a wrapped error disappears. Measure the header independently of it.
            pnlHeader.AutoSize = false;
            int headerWidth = Math.Max(1, pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal);
            lblArticleTitle.MaximumSize = new Size(headerWidth, 0);
            lblMetaSummary.MaximumSize = new Size(headerWidth, 0);
            lblArticleTitle.Height = lblArticleTitle.GetPreferredSize(new Size(headerWidth, 0)).Height;
            lblMetaSummary.Height = lblMetaSummary.GetPreferredSize(new Size(headerWidth, 0)).Height;
            if (pnlError.Visible)
            {
                pnlError.AutoSize = false;
                int errorWidth = Math.Max(1, headerWidth - pnlError.Padding.Horizontal);
                lblErrorMessage.MaximumSize = new Size(errorWidth, 0);
                pnlError.Height = lblErrorMessage.GetPreferredSize(new Size(errorWidth, 0)).Height + pnlError.Padding.Vertical;
            }
            pnlHeader.Height = pnlHeader.Padding.Vertical + pnlHeaderTop.Height
                + lblArticleTitle.Height + lblMetaSummary.Height + (pnlError.Visible ? pnlError.Height : 0);
            FitFileRows();
            FitAssignmentRows();
        }
        finally{_fittingPreparation=false;}
    }
}
