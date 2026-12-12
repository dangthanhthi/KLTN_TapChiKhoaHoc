using QL_TapChi_WinForms.UI.Styles;
namespace QL_TapChi_WinForms.UI.Forms;
partial class FrmDuyetPhatHanhSo
{
    private bool _releaseLayoutReady,_fittingRelease;
    private static IEnumerable<Control> ReleaseControls(Control p){foreach(Control c in p.Controls){yield return c;foreach(var x in ReleaseControls(c))yield return x;}}
    private void ConfigureReadableRelease()
    {
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpHeaderBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        btnClose.Visible=lblFooterHint.Visible=false;
        int gap=EditorialDialogLayout.Px(this,8);
        btnDownloadFile.Margin=new Padding(0,0,gap,0);btnOpenFile.Margin=Padding.Empty;
        btnExecute.Margin=new Padding(0,0,gap,0);btnCloseFooter.Margin=Padding.Empty;
        lblArticlesTitle.Padding=new Padding(lblArticlesTitle.Padding.Left,lblArticlesTitle.Padding.Top,lblArticlesTitle.Padding.Right,gap);
        foreach(var c in ReleaseControls(this))
        {
            if(c is Label l)l.Font=new Font("Segoe UI",11F,l.Font.Bold?FontStyle.Bold:FontStyle.Regular);
            else if(c is TextBox or CheckBox or RadioButton or TabControl)c.Font=new Font("Segoe UI",11F);
            else if(c is Button b){b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=false;b.Height=EditorialDialogLayout.Px(this,40);void SizeButton(){b.Width=TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+EditorialDialogLayout.Px(this,24);StyleReleaseButton(b);}b.TextChanged+=(_,_)=>{SizeButton();FitReadableRelease();};b.EnabledChanged+=(_,_)=>StyleReleaseButton(b);SizeButton();}
        }
        lblIssueTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblIssueMeta.Font=new Font("Segoe UI",11F);
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        IntakeGridColumnLayout.Configure(dgvArticles,colArtTitle.Name,200,(colArtCode.Name,96),(colArtPages.Name,90),(colArtDoi.Name,160),(colArtDoiState.Name,150),(colArtPdf.Name,160));
        IntakeGridColumnLayout.Configure(dgvHistoryArticles,colHistArtTitle.Name,200,(colHistArtCode.Name,96),(colHistArtPages.Name,90),(colHistArtDoi.Name,180));
        foreach(var l in new[]{lblDossierHeader,lblArticlesTitle,lblActionCardTitle,lblFindingsHeader,lblActionsHeader,lblHistDetailTitle})l.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);
        foreach(var grid in new[]{dgvArticles,dgvFindings,dgvActions,dgvHistoryArticles}){grid.Font=new Font("Segoe UI",11F);grid.DefaultCellStyle.Font=grid.Font;grid.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);grid.ColumnHeadersDefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.DefaultCellStyle.Padding=new Padding(8,4,8,4);grid.RowTemplate.MinimumHeight=EditorialDialogLayout.Px(this,42);}
        pnlHeader.AutoSize=pnlFooter.AutoSize=false;flpHeaderBadges.Dock=flpHeaderButtons.Dock=lblIssueTitle.Dock=lblIssueMeta.Dock=DockStyle.None;flpHeaderBadges.AutoSize=flpHeaderButtons.AutoSize=false;flpHeaderButtons.WrapContents=false;
        flpFooterButtons.Dock=DockStyle.None;flpFooterButtons.AutoSize=false;flpFooterButtons.FlowDirection=FlowDirection.LeftToRight;flpFooterButtons.Controls.SetChildIndex(btnCloseFooter,flpFooterButtons.Controls.Count-1);
        EditorialNotificationLayout.Attach(this,btnRetry,(pnlRecoveryBanner,lblRecoveryMessage),(pnlErrorBanner,lblErrorMessage),(pnlOutcomeBanner,lblOutcomeMessage),(pnlNoticeBanner,lblNoticeMessage),(pnlStageNotice,lblStageNotice));
        _releaseLayoutReady=true;Shown+=(_,_)=>FitReadableRelease();Resize+=(_,_)=>FitReadableRelease();lblIssueTitle.TextChanged+=(_,_)=>FitReadableRelease();lblIssueMeta.TextChanged+=(_,_)=>FitReadableRelease();FitReadableRelease();
    }
    private void StyleReleaseButton(Button b)
    {
        bool primary=b==btnExecute;bool green=primary&&GetSelectedAction() is "Approve" or "Publish";Color fill=green?QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary:ButtonPalette.Primary;
        b.FlatStyle=FlatStyle.Flat;b.BackColor=!b.Enabled?Color.FromArgb(241,245,249):primary?fill:Color.White;b.ForeColor=!b.Enabled?Color.FromArgb(100,116,139):primary?Color.White:Color.FromArgb(30,41,59);b.FlatAppearance.BorderColor=primary&&b.Enabled?fill:Color.FromArgb(203,213,225);b.FlatAppearance.MouseOverBackColor=primary?(green?QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover:ButtonPalette.PrimaryHover):Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?(green?QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryPressed:ButtonPalette.PrimaryPressed):Color.FromArgb(211,232,249);
    }
    private void FitReadableRelease()
    {
        if(!_releaseLayoutReady||_fittingRelease||IsDisposed)return;_fittingRelease=true;
        try{int P(int n)=>EditorialDialogLayout.Px(this,n);int w=Math.Max(P(300),pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);flpHeaderButtons.SetBounds(pnlHeader.ClientSize.Width-pnlHeader.Padding.Right-btnReload.Width,pnlHeader.Padding.Top,btnReload.Width+P(4),btnReload.Height);flpHeaderBadges.SetBounds(pnlHeader.Padding.Left,pnlHeader.Padding.Top,Math.Max(P(100),w-btnReload.Width-P(12)),flpHeaderBadges.Height);flpHeaderBadges.Height=flpHeaderBadges.GetPreferredSize(new Size(flpHeaderBadges.Width,0)).Height;
            lblIssueTitle.Location=new Point(pnlHeader.Padding.Left,Math.Max(flpHeaderBadges.Bottom,flpHeaderButtons.Bottom)+P(8));EditorialDialogLayout.Wrap(lblIssueTitle,w);lblIssueMeta.Location=new Point(pnlHeader.Padding.Left,lblIssueTitle.Bottom+P(4));EditorialDialogLayout.Wrap(lblIssueMeta,w);pnlHeader.Height=lblIssueMeta.Bottom+pnlHeader.Padding.Bottom;
            WorkflowActionLayout.Footer(pnlFooter,flpFooterButtons);btnClose.Visible=lblFooterHint.Visible=false;
        }finally{_fittingRelease=false;}
    }
}
