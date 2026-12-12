using QL_TapChi_WinForms.UI.Styles;
namespace QL_TapChi_WinForms.UI.Forms;
partial class FrmCheBanBanInThu
{
    private void ConfigureReadableProduction()
    {
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpHeaderBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        btnClose.Visible=false;lblFooterHint.Visible=false;
        flpFooterButtons.FlowDirection=FlowDirection.LeftToRight;
        var footerOrder=new Control?[]{btnUploadAndSend,btnSendFooter,btnComplete,btnUploadFooter,btnCloseFooter};
        int footerIndex=0;foreach(var control in footerOrder)if(control!=null&&control.Parent==flpFooterButtons)flpFooterButtons.Controls.SetChildIndex(control,footerIndex++);
        pnlUploadActions.Visible=pnlSendActions.Visible=false;
        foreach(var c in Children(this))
        {
            if(c is Label l)l.Font=new Font("Segoe UI",11F,l.Font.Bold?FontStyle.Bold:FontStyle.Regular);
            else if(c is TextBox or ComboBox or CheckBox or DateTimePicker or TabControl)c.Font=new Font("Segoe UI",11F);
            else if(c is Button b){b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=false;b.Height=EditorialDialogLayout.Px(this,40);b.Width=TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+EditorialDialogLayout.Px(this,32);b.EnabledChanged+=(_,_)=>StyleProductionButton(b);b.TextChanged+=(_,_)=>{b.Width=TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+EditorialDialogLayout.Px(this,32);};StyleProductionButton(b);}
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblArticleTitle.ForeColor=Color.FromArgb(15,23,42);lblFooterHint.Font=new Font("Segoe UI",11F);
        foreach(var l in new[]{lblBasisHeader,lblFilesHeader,lblSavedPdfHeader,lblUploadHeader,lblProofHeader,lblSendHeader,lblHistDetailHeader})l.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);
        foreach(var grid in new[]{dgvFiles,dgvHistory}){grid.Font=new Font("Segoe UI",11F);grid.DefaultCellStyle.Font=grid.Font;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);grid.DefaultCellStyle.Padding=new Padding(8,4,8,4);grid.RowTemplate.Height=EditorialDialogLayout.Px(this,42);grid.ColumnHeadersHeight=EditorialDialogLayout.Px(this,40);}
        // Wrapped file kinds and history values must grow when columns become narrower.
        dgvFiles.AutoSizeRowsMode = dgvHistory.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        EditorialNotificationLayout.Attach(this,btnRetry,(pnlRecoveryBanner,lblRecoveryMessage),(pnlOutcomeBanner,lblOutcomeMessage),(pnlErrorBanner,lblErrorMessage),(pnlNoticeBanner,lblNoticeMessage));
        void FitDeadline()
        {
            int width = TextRenderer.MeasureText("28/10/2026 23:59", dtpDeadline.Font).Width
                + SystemInformation.VerticalScrollBarWidth + EditorialDialogLayout.Px(this, 48);
            dtpDeadline.Width = Math.Min(width, Math.Max(1, tblSendMeta.ClientSize.Width - dtpDeadline.Margin.Horizontal));
        }
        tblSendMeta.SizeChanged += (_, _) => FitDeadline();
        DpiChanged += (_, _) => FitDeadline();
        FitDeadline();
        ArrangeResponsiveLayout();
    }
    private void StyleProductionButton(Button b)
    {
        bool primary=b==btnUploadAndSend||b==btnSavePdf||b==btnUploadFooter||b==btnSendProof||b==btnSendFooter||b==btnComplete;
        Color fill=b==btnComplete?QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary:ButtonPalette.Primary;
        b.FlatStyle=FlatStyle.Flat;b.BackColor=!b.Enabled?Color.FromArgb(241,245,249):primary?fill:Color.White;b.ForeColor=!b.Enabled?Color.FromArgb(100,116,139):primary?Color.White:Color.FromArgb(30,41,59);
        b.FlatAppearance.BorderColor=primary&&b.Enabled?fill:Color.FromArgb(203,213,225);b.FlatAppearance.MouseOverBackColor=primary?ButtonPalette.PrimaryHover:Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?ButtonPalette.PrimaryPressed:Color.FromArgb(211,232,249);
        if(b==btnComplete){b.FlatAppearance.MouseOverBackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;b.FlatAppearance.MouseDownBackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryPressed;}
    }
}
