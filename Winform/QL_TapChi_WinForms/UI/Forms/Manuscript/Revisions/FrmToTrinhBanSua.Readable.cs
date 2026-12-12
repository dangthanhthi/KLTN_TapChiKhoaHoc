using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhBanSua
{
    private bool _readableProposalReady,_fittingProposal;
    private bool? _proposalStacked;
    private static IEnumerable<Control> ProposalControls(Control root){foreach(Control c in root.Controls){yield return c;foreach(var child in ProposalControls(c))yield return child;}}
    private static string RevisionProposalRoundCaption(RevisionDecisionSnapshot s)
    {string revision=s.Intake.RevisionNumber>0?s.Intake.RevisionNumber.ToString():"—",round=s.Intake.SourceReviewRound>0?s.Intake.SourceReviewRound.ToString():"—";return LanguageService.CurrentLanguage=="en"?$"Revision: {revision} · Source round: {round}":$"Bản sửa: {revision} · Nhận xét vòng: {round}";}
    private void ConfigureReadableRevisionProposal()
    {
        WorkflowWindowLayout.Attach(this);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        foreach(var control in ProposalControls(this))
        {
            if(control is Label label){label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);label.UseMnemonic=false;}
            else if(control is TextBox or ComboBox)control.Font=new Font("Segoe UI",11F);
            else if(control is DataGridView grid){grid.Font=new Font("Segoe UI",11F);grid.DefaultCellStyle.Font=grid.Font;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.RowTemplate.MinimumHeight=EditorialDialogLayout.Px(this,36);grid.RowTemplate.Height=EditorialDialogLayout.Px(this,38);}
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblRoleNotice.Font=lblSummaryCounter.Font=new Font("Segoe UI",11F);
        lblCheckMeta.Font=new Font("Segoe UI",11F);lblCheckMeta.ForeColor=Color.Black;
        pnlHeader.AutoSize=pnlHeaderTop.AutoSize=false;pnlHeaderTop.Dock=lblArticleTitle.Dock=DockStyle.None;flpBadges.Dock=flpHeaderButtons.Dock=DockStyle.None;flpBadges.AutoSize=flpHeaderButtons.AutoSize=false;flpHeaderButtons.WrapContents=false;
        btnHistory.Parent=flpHeaderButtons;
        if(_supplementalButton!=null)_supplementalButton.Parent=flpHeaderButtons;
        pnlFooter.AutoSize=false;btnHistory.Dock=flpFooterActions.Dock=DockStyle.None;flpFooterActions.AutoSize=false;flpFooterActions.WrapContents=true;
        btnClose.Parent=flpFooterActions;flpFooterActions.Controls.SetChildIndex(btnClose,flpFooterActions.Controls.Count-1);
        foreach(var box in new[]{txtAuthorSummary,txtCheckFindings}){box.BorderStyle=BorderStyle.None;box.BackColor=Color.White;box.ForeColor=UITheme.TextPrimary;box.ScrollBars=ScrollBars.None;box.TextChanged+=(_,_)=>FitReadableRevisionProposal();box.SizeChanged+=(_,_)=>FitReadableRevisionProposal();}
        var parent=txtProposalSummary.Parent!;int index=parent.Controls.GetChildIndex(txtProposalSummary);var frame=new Panel{Name="proposalSummaryFrame",Dock=DockStyle.Top,BackColor=Color.White,Height=EditorialDialogLayout.Px(this,180),Padding=new Padding(EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10),EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10))};
        txtProposalSummary.BorderStyle=BorderStyle.None;frame.Controls.Add(txtProposalSummary);txtProposalSummary.Dock=DockStyle.Fill;parent.Controls.Add(frame);parent.Controls.SetChildIndex(frame,index);frame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,frame.Width-1,frame.Height-1);};
        foreach(var panel in new[]{pnlReturnBanner,pnlPendingBanner,pnlRecoveryBanner})panel.AutoSize=false;
        FormClosing+=(_,e)=>{if(_isBusy)e.Cancel=true;};_readableProposalReady=true;FitReadableRevisionProposal();
    }
    private void FitReadableRevisionProposal()
    {
        if(!_readableProposalReady||_fittingProposal||IsDisposed||Disposing)return;_fittingProposal=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);using var graphics=CreateGraphics();
            foreach(var b in ProposalControls(this).OfType<Button>())
            {
                if(b.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl||b==btnRetry)continue;
                if(b.Font.SizeInPoints!=11F||!b.Font.Bold)b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=false;b.Height=P(40);b.Padding=new Padding(P(14),0,P(14),0);if(b.Parent!=flpHeaderButtons&&b.Parent!=flpFooterActions)b.Width=TextRenderer.MeasureText(graphics,b.Text,b.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+b.Padding.Horizontal+P(32);b.Margin=new Padding(0,0,P(8),P(8));
                bool primary=b==btnSubmit;Color blue=ButtonPalette.Primary;b.BackColor=primary?blue:Color.White;b.ForeColor=primary?Color.White:UITheme.TextPrimary;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=primary?blue:UITheme.BorderColor;b.FlatAppearance.MouseOverBackColor=primary?ButtonPalette.PrimaryHover:Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?ButtonPalette.PrimaryPressed:Color.FromArgb(211,232,249);
                if(b is ModernButton modern){modern.UseConfiguredColors=true;modern.NormalColor=b.BackColor;modern.HoverColor=b.FlatAppearance.MouseOverBackColor;modern.PressedColor=b.FlatAppearance.MouseDownBackColor;modern.BorderColor=b.FlatAppearance.BorderColor;}
            }
            int edge=pnlHeader.Padding.Left,width=Math.Max(1,pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);
            lblRoleNotice.Text=LanguageService.CurrentLanguage=="en"?(AuthService.CurrentWorkRole==JournalWorkRole.Editor?"Editor":"Read-only"):(AuthService.CurrentWorkRole==JournalWorkRole.Editor?"Biên tập viên":"Chỉ xem");
            foreach(var badge in new[]{lblArticleCode,lblArticleStatus,lblRevisionRound,lblRoleNotice}){badge.AutoSize=false;badge.TextAlign=ContentAlignment.MiddleLeft;badge.Padding=new Padding(P(8),0,P(8),0);badge.Margin=new Padding(0,0,P(8),P(8));}
            btnReload.Visible=false;
            pnlHeaderTop.SetBounds(edge,pnlHeader.Padding.Top,width,pnlHeaderTop.Height);
            WorkflowActionLayout.Header(pnlHeaderTop,flpBadges,flpHeaderButtons);
            lblArticleTitle.Location=new Point(edge,pnlHeaderTop.Bottom+P(6));EditorialDialogLayout.Wrap(lblArticleTitle,width);
            lblArticleTitle.BringToFront();pnlHeader.Height=lblArticleTitle.Bottom+P(14);
            WorkflowActionLayout.Footer(pnlFooter,flpFooterActions);
            foreach(var pair in new[]{(pnlPendingBanner,lblPendingNotice),(pnlReturnBanner,lblReturnNotice),(pnlRecoveryBanner,lblRecoveryNotice)}){var(panel,label)=pair;label.AutoSize=false;EditorialDialogLayout.Wrap(label,panel.ClientSize.Width-panel.Padding.Horizontal-(panel==pnlRecoveryBanner&&btnRetry.Visible?btnRetry.Width+P(12):0));panel.Height=Math.Max(label.Height,panel==pnlRecoveryBanner&&btnRetry.Visible?btnRetry.Height:0)+panel.Padding.Vertical;}
            bool stacked=pnlScrollContainer.ClientSize.Width<P(1100);
            if(_proposalStacked!=stacked){tblContent.SuspendLayout();try{tblContent.Controls.Clear();tblContent.ColumnStyles.Clear();tblContent.RowStyles.Clear();tblContent.ColumnCount=stacked?1:2;tblContent.RowCount=stacked?2:1;tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,stacked?100:51));if(!stacked)tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,49));tblContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));if(stacked)tblContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));tblContent.Controls.Add(pnlLeftCard,0,0);tblContent.Controls.Add(pnlRightCard,stacked?0:1,stacked?1:0);pnlLeftCard.Margin=stacked?new Padding(0,0,0,P(12)):new Padding(0,0,P(8),0);_proposalStacked=stacked;}finally{tblContent.ResumeLayout(true);}}
            foreach(var label in ProposalControls(tblContent).OfType<Label>().Where(l=>l.Dock==DockStyle.Top))EditorialDialogLayout.Wrap(label,Math.Max(P(80),label.Parent!.ClientSize.Width-label.Parent.Padding.Horizontal));
            foreach(var box in new[]{txtAuthorSummary,txtCheckFindings}){int h=TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(box.Text)?"—":box.Text.TrimEnd('\r','\n'),box.Font,new Size(Math.Max(P(80),box.Width-P(12)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);if(box.Height!=h)box.Height=h;}
            txtProposalSummary.BackColor=Color.White;txtProposalSummary.ScrollBars=txtProposalSummary.ReadOnly?ScrollBars.None:ScrollBars.Vertical;
            int proposalHeight=TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(txtProposalSummary.Text)?"—":txtProposalSummary.Text.TrimEnd('\r','\n'),txtProposalSummary.Font,new Size(Math.Max(P(80),txtProposalSummary.Width-P(8)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);txtProposalSummary.Parent!.Height=txtProposalSummary.ReadOnly?Math.Max(P(64),proposalHeight+txtProposalSummary.Parent.Padding.Vertical):P(180);
            foreach(var grid in new[]{dgvFiles,dgvSourceReviews}){grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;grid.ColumnHeadersHeight=P(42);grid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;foreach(DataGridViewRow row in grid.Rows){int h=P(48);foreach(DataGridViewCell cell in row.Cells)if(cell.Visible){cell.ToolTipText=Convert.ToString(cell.FormattedValue)??"";h=Math.Max(h,TextRenderer.MeasureText(graphics,cell.ToolTipText,grid.Font,new Size(Math.Max(P(40),cell.OwningColumn!.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(12));}row.Height=Math.Max(row.MinimumHeight,Math.Clamp(h,P(48),P(96)));}grid.Height=grid.ColumnHeadersHeight+grid.Rows.Cast<DataGridViewRow>().Take(grid==dgvFiles?5:3).Sum(r=>r.Height)+P(8);}
        }
        finally{_fittingProposal=false;}
    }
}
