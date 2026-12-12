using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanBienBoSung
{
    private bool _readable20Ready,_fitting20;
    private Panel? _search20Frame;
    private void ConfigureReadableSupplement()
    {
        lblRoleNotice.Visible=false;
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        EditorialNotificationLayout.Attach(this,btnRetry,
            (pnlRecoveryBanner,lblRecoveryNotice),(pnlNoticeBanner,lblNoticeBannerText),
            (pnlErrorBanner,lblErrorMessage),(pnlOutcomeBanner,lblOutcomeMessage));
        foreach(var control in Descendants(this))
        {
            if(control is Label label)label.Font=new Font("Segoe UI",label.Font.SizeInPoints>=12?12.5F:11F,label.Font.Style);
            else if(control is TextBox or ComboBox or TabControl or DateTimePicker)control.Font=new Font("Segoe UI",11F);
            else if(control is DataGridView grid)
            {grid.Font=new Font("Segoe UI",11F);grid.DefaultCellStyle.Font=grid.Font;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);grid.DefaultCellStyle.Padding=new Padding(8,4,8,4);grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;ManualGridColumnSizing.Configure(grid);}
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);btnClose.Visible=false;lblFooterHint.Visible=false;
        flpFooterActions.FlowDirection=FlowDirection.LeftToRight;
        var footerOrder=new Control?[]{btnCancel,btnReturn,btnApprove,btnInvite,btnPropose,btnCloseFooter};
        int footerIndex=0;foreach(var control in footerOrder)if(control!=null&&control.Parent==flpFooterActions)flpFooterActions.Controls.SetChildIndex(control,footerIndex++);
        foreach(var box in new[]{txtAuthorComments,txtConfidentialComments,txtProposalSummary,txtAssignmentDetails,txtPlanReadOnly,txtHistoryDetails})
        {box.BorderStyle=BorderStyle.None;box.BackColor=Color.White;box.ForeColor=UITheme.TextPrimary;box.ScrollBars=ScrollBars.None;box.TextChanged+=(_,_)=>FitReadableSupplement();box.SizeChanged+=(_,_)=>FitReadableSupplement();}
        foreach(var (box,frame) in new[]{(txtReason,pnlReasonInput),(txtScope,pnlScopeInput),(txtDecisionReason,pnlDecisionReasonInput),(txtSearchCandidate,pnlSearchInput)})
        {
            bool search=box==txtSearchCandidate;
            if(!search)
            {
                bool growing=false;
                void Grow()
                {
                    if(growing||frame.IsDisposed)return;growing=true;
                    try
                    {
                        int P(int n)=>EditorialDialogLayout.Px(this,n);
                        int measured=TextRenderer.MeasureText(string.IsNullOrEmpty(box.Text)?" ":box.Text,box.Font,
                            new Size(Math.Max(P(40),frame.ClientSize.Width-frame.Padding.Horizontal-P(8)),int.MaxValue),
                            TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.TextBoxControl).Height+frame.Padding.Vertical+P(12);
                        frame.Height=Math.Clamp(measured,P(144),P(320));
                        box.ScrollBars=measured>P(320)?ScrollBars.Vertical:ScrollBars.None;
                    }
                    finally{growing=false;}
                }
                box.TextChanged+=(_,_)=>Grow();frame.SizeChanged+=(_,_)=>Grow();Grow();
            }
            if(search){_search20Frame=frame;QL_TapChi_WinForms.UI.Components.SearchPlaceholderWindow.Attach(box);}
        }
        foreach(var label in new[]{lblReasonHeader,lblScopeHeader,lblDecisionReason})label.ForeColor=Color.Black;
        ConfigureSavedPlanDetails();
        WorkflowWindowLayout.Attach(this);
        ConfigureHistoryDetails();
        FormClosing+=(_,e)=>{if(_isBusy)e.Cancel=true;};_readable20Ready=true;FitReadableSupplement();
    }
    private void FitReadableSupplement()
    {
        if(!_readable20Ready||_fitting20||IsDisposed)return;_fitting20=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);using var graphics=CreateGraphics();btnClose.Visible=false;btnReload.Visible=false;
            RenderSavedPlanDetails();
            txtHistoryDetails.Visible=false;
            foreach(var b in Descendants(this).OfType<Button>())
            {
                if(b.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl)continue;
                if(b.Font.SizeInPoints!=11F||!b.Font.Bold)b.Font=new Font("Segoe UI",11F,FontStyle.Bold);
                b.AutoSize=false;b.Height=P(40);b.Padding=new Padding(P(14),0,P(14),0);b.Width=TextRenderer.MeasureText(graphics,b.Text,b.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+b.Padding.Horizontal+P(24);b.Margin=new Padding(0,0,P(8),P(8));
                bool primary=b==btnPropose||b==btnInvite||b==btnApprove||b==btnReturn||b==btnCancel;
                Color color=b==btnApprove?Color.FromArgb(21,128,61):b==btnCancel?Color.FromArgb(220,38,38):ButtonPalette.Primary;
                Color hover=Color.FromArgb(248,250,252),pressed=Color.FromArgb(241,245,249);
                b.BackColor=Color.White;b.ForeColor=primary?color:UITheme.TextPrimary;
                if(b is ActionButton action)action.UseConfiguredColors=true;
                if(b is ModernButton modern){modern.UseConfiguredColors=true;modern.NormalColor=Color.White;modern.HoverColor=hover;modern.PressedColor=pressed;modern.BorderColor=UITheme.BorderColor;}
                else{b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=UITheme.BorderColor;b.FlatAppearance.MouseOverBackColor=hover;b.FlatAppearance.MouseDownBackColor=pressed;}
            }
            foreach(var box in new[]{txtAuthorComments,txtConfidentialComments,txtProposalSummary,txtAssignmentDetails,txtPlanReadOnly,txtHistoryDetails})
            {int height=TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(box.Text)?"—":box.Text,box.Font,new Size(Math.Max(P(80),box.Width-P(12)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);height=Math.Max(P(112),height);if(box.Height!=height)box.Height=height;}
            lblCandidateInfo.MaximumSize=new Size(Math.Max(P(100),pnlCandidatePicker.ClientSize.Width-P(12)),0);pnlCandidateSearchSpacer.Height=P(8);
            cboCandidate.IntegralHeight=false;cboCandidate.MaxDropDownItems=8;cboCandidate.DropDownHeight=P(240);
            if(cboCandidate.Items.Count>0){int desired=cboCandidate.Items.Cast<object>().Select(item=>TextRenderer.MeasureText(graphics,item.ToString()!,cboCandidate.Font).Width+P(32)).DefaultIfEmpty(cboCandidate.Width).Max();cboCandidate.DropDownWidth=Math.Max(1,Math.Max(cboCandidate.Width,Math.Min(Screen.FromControl(this).WorkingArea.Width-P(32),desired)));}
            foreach(var label in new[]{lblReasonHeader,lblScopeHeader,lblDecisionReason})if(label.Parent!=null)label.Parent.Height=Math.Max(P(36),label.PreferredHeight+P(8));
            foreach(var grid in new[]{dgvFiles,dgvSourceReviews,dgvHistory})
            {
                grid.ColumnHeadersHeight=P(40);grid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;grid.ColumnHeadersDefaultCellStyle.Padding=new Padding(P(8),P(4),P(8),P(4));
                foreach(DataGridViewColumn c in grid.Columns)if(c.Visible)c.MinimumWidth=Math.Max(P(90),TextRenderer.MeasureText(graphics,c.HeaderText,grid.ColumnHeadersDefaultCellStyle.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+P(40));
                if(grid==dgvHistory && !ManualGridColumnSizing.IsManual(grid))
                {
                    var columns=grid.Columns.Cast<DataGridViewColumn>().Where(c=>c.Visible).ToArray();
                    int available=grid.ClientSize.Width-SystemInformation.VerticalScrollBarWidth-P(4);
                    int remaining=Math.Max(0,available-columns.Sum(c=>c.MinimumWidth));
                    int[] weights={0,3,2,3,1,1};
                    grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.None;
                    for(int i=0;i<columns.Length;i++)
                    {
                        columns[i].AutoSizeMode=DataGridViewAutoSizeColumnMode.None;
                        columns[i].Width=columns[i].MinimumWidth+remaining*weights[i]/10;
                    }
                }
                foreach(DataGridViewRow row in grid.Rows)
                {
                    int height=P(44);foreach(DataGridViewCell cell in row.Cells)if(cell.Visible){cell.ToolTipText=Convert.ToString(cell.FormattedValue)??"";height=Math.Max(height,TextRenderer.MeasureText(graphics,cell.ToolTipText,grid.Font,new Size(Math.Max(P(40),cell.OwningColumn!.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(12));}
                    row.Height=Math.Clamp(height,P(44),P(96));
                }
                grid.Height=grid.ColumnHeadersHeight+grid.Rows.Cast<DataGridViewRow>().Take(grid==dgvHistory?4:3).Sum(r=>r.Height)+P(8);
            }
            WorkflowActionLayout.Footer(pnlFooter,flpFooterActions,lblFooterHint,_snapshot!=null);
        }
        finally{_fitting20=false;}
    }
}
