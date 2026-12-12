using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmQuyetDinhBanSua
{
    private bool _readableDecisionReady,_fittingDecision;
    private bool? _decisionStacked;
    private static string DecisionTimestamp(DateTime value)=>value==default?"—":(value.Kind==DateTimeKind.Unspecified?DateTime.SpecifyKind(value,DateTimeKind.Utc):value).ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
    private static IEnumerable<Control> DecisionControls(Control root){foreach(Control c in root.Controls){yield return c;foreach(var child in DecisionControls(c))yield return child;}}
    private static string RevisionDecisionRoundCaption(RevisionDecisionSnapshot s)
    {var evidence=s.Proposal?.Evidence;string revision=evidence?.RevisionNumber>0?evidence.RevisionNumber.ToString():"—",round=evidence?.SourceReviewRound>0?evidence.SourceReviewRound.ToString():"—";return LanguageService.CurrentLanguage=="en"?$"Revision: {revision} · Source round: {round}":$"Bản sửa: {revision} · Nhận xét vòng: {round}";}
    private void ConfigureReadableRevisionDecision()
    {
        WorkflowWindowLayout.Attach(this);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        foreach(var control in DecisionControls(this))
        {
            if(control is Label label){label.Font=new Font("Segoe UI",label.Font.Bold?12.5F:11F,label.Font.Style);label.UseMnemonic=false;}
            else if(control is TextBox or ComboBox)control.Font=new Font("Segoe UI",11F);
            else if(control is DataGridView grid){grid.Font=new Font("Segoe UI",11F);grid.DefaultCellStyle.Font=grid.Font;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.RowTemplate.MinimumHeight=EditorialDialogLayout.Px(this,36);grid.RowTemplate.Height=EditorialDialogLayout.Px(this,38);}
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);foreach(var label in new[]{lblRoleNotice,lblInternalCounter,lblAuthorNoticeCounter,lblRereviewInstCounter,lblBtvMeta,lblCheckMeta})label.Font=new Font("Segoe UI",11F);
        lblRoleNotice.BackColor=Color.White;lblRoleNotice.ForeColor=lblBtvMeta.ForeColor=lblCheckMeta.ForeColor=UITheme.TextSecondary;
        pnlHeader.AutoSize=pnlHeaderTop.AutoSize=false;pnlHeaderTop.Dock=lblArticleTitle.Dock=DockStyle.None;flpBadges.Dock=flpHeaderButtons.Dock=DockStyle.None;flpBadges.AutoSize=flpHeaderButtons.AutoSize=false;flpHeaderButtons.WrapContents=false;
        flpHeaderButtons.Controls.Add(btnHistory); _ = flpHeaderButtons.Handle; _ = btnHistory.Handle; btnHistory.Visible = true;
        if(_supplementalButton!=null)_supplementalButton.Parent=flpHeaderButtons;
        btnReload.Visible=false;
        pnlFooter.AutoSize=false;btnHistory.Dock=flpFooterActions.Dock=DockStyle.None;flpFooterActions.AutoSize=false;flpFooterActions.WrapContents=true;
        btnClose.Parent=flpFooterActions;flpFooterActions.Controls.SetChildIndex(btnClose,flpFooterActions.Controls.Count-1);
        if(_packageViewButton!=null)_packageViewButton.Parent=flpHeaderButtons;
        foreach(var box in new[]{txtAuthorSummary,txtCheckFindings,txtBtvSummary}){box.BorderStyle=BorderStyle.None;box.BackColor=Color.White;box.ForeColor=UITheme.TextPrimary;box.ScrollBars=ScrollBars.None;box.TextChanged+=(_,_)=>FitReadableRevisionDecision();box.SizeChanged+=(_,_)=>FitReadableRevisionDecision();}
        foreach(var box in new[]{txtInternalReason,txtAuthorNotice,txtRereviewInstructions})
        {
            var parent=box.Parent!;int index=parent.Controls.GetChildIndex(box);var frame=new Panel{Name=box.Name+"Frame",Dock=DockStyle.Top,BackColor=Color.White,Height=EditorialDialogLayout.Px(this,112),Padding=new Padding(EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10),EditorialDialogLayout.Px(this,12),EditorialDialogLayout.Px(this,10))};
            box.BorderStyle=BorderStyle.None;frame.Controls.Add(box);box.Dock=DockStyle.Fill;parent.Controls.Add(frame);parent.Controls.SetChildIndex(frame,index);frame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColor);e.Graphics.DrawRectangle(pen,0,0,frame.Width-1,frame.Height-1);};
            box.TextChanged+=(_,_)=>FitReadableRevisionDecision();
        }
        foreach(var panel in new[]{pnlStaleBanner,pnlRereviewNoticeBanner,pnlRecoveryBanner})panel.AutoSize=false;
        ReadonlySummaryPresentation.Attach(txtBtvSummary);
        FormClosing+=(_,e)=>{if(_isBusy)e.Cancel=true;};_readableDecisionReady=true;FitReadableRevisionDecision();
    }
    private void FitReadableRevisionDecision()
    {
        if(!_readableDecisionReady||_fittingDecision||IsDisposed||Disposing)return;_fittingDecision=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);using var graphics=CreateGraphics();
            foreach(var b in DecisionControls(this).OfType<Button>())
            {
                if(b.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl||b==btnRetry)continue;
                string code=GetSelectedDecisionCode();bool en=LanguageService.CurrentLanguage=="en";
                if(b==btnDecide)b.Text=code switch{"Accept"=>en?"Accept manuscript":"Chấp nhận đăng","Reject"=>en?"Reject manuscript":"Từ chối đăng","ReturnToEditor"=>en?"Return to editor":"Yêu cầu bổ sung","RequestRevision"=>en?"Request revision":"Yêu cầu sửa bản thảo","RequireRereview"=>en?"Require re-review":"Yêu cầu tái phản biện",_=>en?"Confirm decision":"Xác nhận quyết định"};
                if(b.Font.SizeInPoints!=11F||!b.Font.Bold)b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=false;b.Height=P(40);b.Padding=new Padding(P(14),0,P(14),0);if(b.Parent!=flpHeaderButtons&&b.Parent!=flpFooterActions)b.Width=TextRenderer.MeasureText(graphics,b.Text,b.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+b.Padding.Horizontal+P(32);b.Margin=new Padding(0,0,P(8),P(8));
                bool primary=b==btnDecide;Color fill=code=="Accept"?Color.FromArgb(21,128,61):code=="Reject"?Color.FromArgb(220,38,38):Color.FromArgb(2,132,199);Color hover=code=="Accept"?Color.FromArgb(22,101,52):code=="Reject"?Color.FromArgb(185,28,28):Color.FromArgb(3,105,161);Color pressed=code=="Accept"?Color.FromArgb(20,83,45):code=="Reject"?Color.FromArgb(153,27,27):Color.FromArgb(2,132,199);b.BackColor=primary?fill:Color.White;b.ForeColor=primary?Color.White:UITheme.TextPrimary;b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderColor=primary?fill:UITheme.BorderColor;b.FlatAppearance.MouseOverBackColor=primary?hover:Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?pressed:Color.FromArgb(211,232,249);
                if(b is ModernButton modern){modern.UseConfiguredColors=true;modern.NormalColor=b.BackColor;modern.HoverColor=b.FlatAppearance.MouseOverBackColor;modern.PressedColor=b.FlatAppearance.MouseDownBackColor;modern.BorderColor=b.FlatAppearance.BorderColor;}
            }
            int edge=pnlHeader.Padding.Left,width=Math.Max(1,pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);
            lblRoleNotice.Text=LanguageService.CurrentLanguage=="en"?(AuthService.CurrentWorkRole==JournalWorkRole.EditorInChief?"Editor-in-Chief":"Read-only"):(AuthService.CurrentWorkRole==JournalWorkRole.EditorInChief?"Tổng biên tập":"Chỉ xem");
            foreach(var badge in new[]{lblArticleCode,lblArticleStatus,lblRevisionRound,lblRoleNotice}){badge.AutoSize=false;badge.TextAlign=ContentAlignment.MiddleLeft;badge.Padding=new Padding(P(8),0,P(8),0);badge.Margin=new Padding(0,0,P(8),P(8));}
            btnReload.Visible=false;
            pnlHeaderTop.SetBounds(edge,pnlHeader.Padding.Top,width,pnlHeaderTop.Height);
            WorkflowActionLayout.Header(pnlHeaderTop,flpBadges,flpHeaderButtons);
            lblArticleTitle.Location=new Point(edge,pnlHeaderTop.Bottom+P(6));EditorialDialogLayout.Wrap(lblArticleTitle,width);
            lblArticleTitle.BringToFront();pnlHeader.Height=lblArticleTitle.Bottom+P(14);
            WorkflowActionLayout.Footer(pnlFooter,flpFooterActions);
            foreach(var pair in new[]{(pnlRereviewNoticeBanner,lblRereviewNotice),(pnlStaleBanner,lblStaleNotice),(pnlRecoveryBanner,lblRecoveryNotice)}){var(panel,label)=pair;label.AutoSize=false;EditorialDialogLayout.Wrap(label,panel.ClientSize.Width-panel.Padding.Horizontal-(panel==pnlRecoveryBanner&&btnRetry.Visible?btnRetry.Width+P(12):0));panel.Height=Math.Max(label.Height,panel==pnlRecoveryBanner&&btnRetry.Visible?btnRetry.Height:0)+panel.Padding.Vertical;}
            bool stacked=pnlScrollContainer.ClientSize.Width<P(1100);
            if(_decisionStacked!=stacked){tblContent.SuspendLayout();try{tblContent.Controls.Clear();tblContent.ColumnStyles.Clear();tblContent.RowStyles.Clear();tblContent.ColumnCount=stacked?1:2;tblContent.RowCount=stacked?2:1;tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,stacked?100:51));if(!stacked)tblContent.ColumnStyles.Add(new ColumnStyle(SizeType.Percent,49));tblContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));if(stacked)tblContent.RowStyles.Add(new RowStyle(SizeType.AutoSize));tblContent.Controls.Add(pnlLeftCard,0,0);tblContent.Controls.Add(pnlRightCard,stacked?0:1,stacked?1:0);pnlLeftCard.Margin=stacked?new Padding(0,0,0,P(12)):new Padding(0,0,P(8),0);_decisionStacked=stacked;}finally{tblContent.ResumeLayout(true);}}
            foreach(var label in DecisionControls(tblContent).OfType<Label>().Where(l=>l.Dock==DockStyle.Top))EditorialDialogLayout.Wrap(label,Math.Max(P(80),label.Parent!.ClientSize.Width-label.Parent.Padding.Horizontal));
            foreach(var box in new[]{txtAuthorSummary,txtCheckFindings,txtBtvSummary}){int h=TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(box.Text)?"—":box.Text.TrimEnd('\r','\n'),box.Font,new Size(Math.Max(P(80),box.Width-P(12)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);if(box.Height!=h)box.Height=h;}
            foreach(var box in new[]{txtInternalReason,txtAuthorNotice,txtRereviewInstructions}){box.BackColor=Color.White;box.ScrollBars=box.ReadOnly?ScrollBars.None:ScrollBars.Vertical;var frame=box.Parent!;int measured=TextRenderer.MeasureText(graphics,string.IsNullOrEmpty(box.Text)?"—":box.Text.TrimEnd('\r','\n'),box.Font,new Size(Math.Max(P(80),box.Width-P(8)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix|TextFormatFlags.NoPadding).Height+P(16);frame.Height=box.ReadOnly?Math.Max(P(64),measured+frame.Padding.Vertical):P(112);}
            foreach(var grid in new[]{dgvFiles,dgvSourceReviews}){grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;grid.ColumnHeadersHeight=P(42);grid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.False;foreach(DataGridViewRow row in grid.Rows){int h=P(48);foreach(DataGridViewCell cell in row.Cells)if(cell.Visible){cell.ToolTipText=Convert.ToString(cell.FormattedValue)??"";h=Math.Max(h,TextRenderer.MeasureText(graphics,cell.ToolTipText,grid.Font,new Size(Math.Max(P(40),cell.OwningColumn!.Width-P(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(12));}row.Height=Math.Max(row.MinimumHeight,Math.Clamp(h,P(48),P(96)));}grid.Height=grid.ColumnHeadersHeight+grid.Rows.Cast<DataGridViewRow>().Take(grid==dgvFiles?5:3).Sum(r=>r.Height)+P(8);}
        }
        finally{_fittingDecision=false;}
    }
}

