using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanCongTaiPhanBien
{
    private static string AssignmentRoundCaption(Models.RereviewAssignmentSnapshot source)
    {
        bool en=Services.LanguageService.CurrentLanguage=="en";
        if(source.SourceReviewRound<=0&&source.TargetReviewRound<=0)return en?"Review round not available":"Chưa có thông tin vòng phản biện";
        if(source.SourceReviewRound<=0)return en?$"Re-review round {source.TargetReviewRound}":$"Tái phản biện vòng {source.TargetReviewRound}";
        if(source.TargetReviewRound<=0)return en?$"Source round {source.SourceReviewRound}":$"Nhận xét vòng {source.SourceReviewRound}";
        return en?$"Source round {source.SourceReviewRound} → Re-review round {source.TargetReviewRound}":$"Nhận xét vòng {source.SourceReviewRound} → Tái phản biện vòng {source.TargetReviewRound}";
    }
    private bool _fittingAssignmentFonts;
    private int _assignmentViewportRevision;
    private void ResetAssignmentViewport(Models.RereviewAssignmentSnapshot snapshot)
    {
        int revision=++_assignmentViewportRevision;
        if(!Visible||!IsHandleCreated)return;
        BeginInvoke(new Action(()=>
        {
            if(IsDisposed||Disposing||revision!=_assignmentViewportRevision||!ReferenceEquals(snapshot,_snapshot))return;
            pnlScrollContainer.PerformLayout();pnlCardsContainer.PerformLayout();
            ActiveControl=btnCloseFooter;
            pnlScrollContainer.AutoScrollPosition=Point.Empty;
        }));
    }
    private static IEnumerable<Control> AssignmentControls(Control root){foreach(Control c in root.Controls){yield return c;foreach(var child in AssignmentControls(c))yield return child;}}
    private void ConfigureReadableAssignmentFonts()
    {
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        btnMonitoring.VisibleChanged+=(_,_)=>FitReadableAssignmentFonts();
        lblRoleNotice.Visible=false;
        foreach(var label in new[]{lblReviewer1,lblReviewer2,lblReviewer3,lblReviewer4})label.TextAlign=ContentAlignment.TopLeft;
        foreach(var c in AssignmentControls(this))
        {
            if(c is Label l){l.Font=new Font("Segoe UI",11F,l.Font.Bold?FontStyle.Bold:FontStyle.Regular);l.UseMnemonic=false;}
            else if(c is TextBox or ComboBox or DateTimePicker)c.Font=new Font("Segoe UI",11F);
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);
        foreach(var l in new[]{lblInstructionsTitle,lblAssignmentsTitle,lblRosterTitle})l.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);
        foreach(var l in new[]{lblRoleNotice,lblReasonCounter})l.Font=new Font("Segoe UI",11F);
        dgvAssignments.Font=new Font("Segoe UI",11F);dgvAssignments.DefaultCellStyle.Font=dgvAssignments.Font;dgvAssignments.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);
        txtInstructions.BorderStyle=BorderStyle.None;txtInstructions.BackColor=Color.White;txtInstructions.ScrollBars=ScrollBars.None;txtInstructions.TextChanged+=(_,_)=>FitReadableAssignmentFonts();
        btnViewPackage.Dock=lblInstructionsTitle.Dock=DockStyle.None;btnViewPackage.AutoSize=false;
        foreach(var button in AssignmentControls(this).OfType<Button>())
        {
                if(button.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl)continue;
            button.AutoSize=false;button.Height=EditorialDialogLayout.Px(this,40);
            void FitCaption()=>button.Width=TextRenderer.MeasureText(button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+button.Padding.Horizontal+EditorialDialogLayout.Px(this,24);
            button.TextChanged+=(_,_)=>FitCaption();button.FontChanged+=(_,_)=>FitCaption();button.DpiChangedAfterParent+=(_,_)=>FitCaption();FitCaption();
            button.EnabledChanged+=(_,_)=>StyleAssignmentButton(button);StyleAssignmentButton(button);
        }
        flpFooterActions.FlowDirection = FlowDirection.LeftToRight;
        var footerOrder = new Control?[] { btnPrimaryPropose, btnInvite, btnApprove, btnReturn, btnCloseFooter };
        int footerIndex = 0;
        foreach (var control in footerOrder)
            if (control != null && control.Parent == flpFooterActions)
                flpFooterActions.Controls.SetChildIndex(control, footerIndex++);
        foreach(var button in flpFooterActions.Controls.OfType<Button>())
        {
                if(button.Parent is QL_TapChi_WinForms.UI.Components.ArticleProgressControl)continue;
            button.Margin = button == btnCloseFooter ? Padding.Empty : new Padding(0, 0, EditorialDialogLayout.Px(this, 8), 0);
            button.VisibleChanged+=(_,_)=>FitReadableAssignmentFonts();
        }
        pnlFooter.SizeChanged+=(_,_)=>FitReadableAssignmentFonts();
        pnlHeaderTop.SizeChanged+=(_,_)=>FitReadableAssignmentFonts();
        Shown+=(_,_)=>{if(_snapshot!=null)ResetAssignmentViewport(_snapshot);};
        foreach(var label in new[]{lblAssignmentsSubtitle,lblRosterSubtitle,lblReasonSubtitle,lblReviewerInfo1,lblReviewerInfo2,lblReviewerInfo3,lblReviewerInfo4})
            label.ForeColor=Color.Black;
        lblResponseDue.TextChanged+=(_,_)=>FitReadableAssignmentFonts();
        lblCompletionDue.TextChanged+=(_,_)=>FitReadableAssignmentFonts();
        Shown+=(_,_)=>FitReadableAssignmentFonts();Resize+=(_,_)=>FitReadableAssignmentFonts();pnlInstructionsHeader.SizeChanged+=(_,_)=>FitReadableAssignmentFonts();btnViewPackage.TextChanged+=(_,_)=>FitReadableAssignmentFonts();FitReadableAssignmentFonts();
    }
    private void StyleAssignmentButton(Button button)
    {
        bool primary=button==btnPrimaryPropose||button==btnInvite||button==btnApprove||button==btnReturn;
        button.BackColor=Color.White;
        button.ForeColor=!button.Enabled?Color.FromArgb(100,116,139):button==btnApprove?QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary:primary?ButtonPalette.Primary:Color.FromArgb(30,41,59);
        if(button is UI.Components.ActionButton action)action.UseConfiguredColors=true;
        button.FlatStyle=FlatStyle.Flat;
        button.FlatAppearance.BorderColor=Color.FromArgb(203,213,225);
        button.FlatAppearance.MouseOverBackColor=Color.FromArgb(248,250,252);
        button.FlatAppearance.MouseDownBackColor=Color.FromArgb(241,245,249);
    }
    private void FitReadableAssignmentFonts()
    {
        if(_fittingAssignmentFonts||IsDisposed||Disposing)return;_fittingAssignmentFonts=true;
        try
        {
            int P(int n)=>EditorialDialogLayout.Px(this,n);btnReload.Visible=false;
            pnlSearchReviewer.Height = P(44);
            var pickerLabels=new[]{lblReviewer1,lblReviewer2,lblReviewer3,lblReviewer4};
            tblReviewerPickers.ColumnStyles[0].SizeType=SizeType.Absolute;
            using var pickerGraphics=tblReviewerPickers.CreateGraphics();
            tblReviewerPickers.ColumnStyles[0].Width=pickerLabels.Max(label=>TextRenderer.MeasureText(pickerGraphics,label.Text,label.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+label.Padding.Horizontal+label.Margin.Horizontal)+P(6);
            foreach(var pair in new[]{(Label:lblResponseDue,Column:0),(Label:lblCompletionDue,Column:2)})
            {
                tblDeadlines.ColumnStyles[pair.Column].SizeType=SizeType.Absolute;
                tblDeadlines.ColumnStyles[pair.Column].Width=TextRenderer.MeasureText(pair.Label.Text,pair.Label.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+pair.Label.Margin.Horizontal+P(8);
            }
            lblInstructionsTitle.Location=Point.Empty;EditorialDialogLayout.Wrap(lblInstructionsTitle,Math.Max(P(100),pnlInstructionsHeader.ClientSize.Width));pnlInstructionsHeader.Height=lblInstructionsTitle.Height+P(8);
            txtInstructions.Height=TextRenderer.MeasureText(string.IsNullOrWhiteSpace(txtInstructions.Text)?"—":txtInstructions.Text,txtInstructions.Font,new Size(Math.Max(P(80),txtInstructions.Width-P(8)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+P(16);
            lblArticleTitle.MaximumSize=new Size(Math.Max(P(100),pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal),0);
            lblRosterSubtitle.MaximumSize=new Size(Math.Max(P(100),pnlRosterCard.ClientSize.Width-pnlRosterCard.Padding.Horizontal),0);
            WorkflowActionLayout.Footer(pnlFooter,flpFooterActions,lblFooterHint,_snapshot!=null);
        }
        finally{_fittingAssignmentFonts=false;}
    }
}
