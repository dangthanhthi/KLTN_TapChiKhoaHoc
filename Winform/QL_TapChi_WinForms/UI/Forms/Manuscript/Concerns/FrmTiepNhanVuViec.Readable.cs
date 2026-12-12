using QL_TapChi_WinForms.UI.Styles;
namespace QL_TapChi_WinForms.UI.Forms;
partial class FrmTiepNhanVuViec
{
    private bool _concernLayoutReady,_fittingConcern;
    private void ConfigureReadableConcern()
    {
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpHeaderBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        pnlAuthorityCard.Visible=false;

        btnClose.Visible=lblFooterHint.Visible=false;int gap=EditorialDialogLayout.Px(this,8);btnCloseFooter.Margin=new Padding(0,0,gap,0);btnExecute.Margin=Padding.Empty;
        foreach(var c in ControlsRecursive(this))
        {
            if(c is Label l)l.Font=new Font("Segoe UI",11F,l.Font.Bold?FontStyle.Bold:FontStyle.Regular);
            else if(c is TextBox or CheckBox or RadioButton or ComboBox or TabControl or ListBox)c.Font=new Font("Segoe UI",11F);
            else if(c is Button b){b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=false;b.Height=EditorialDialogLayout.Px(this,40);b.Margin=new Padding(0,0,gap,0);void SizeButton(){b.Width=TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+EditorialDialogLayout.Px(this,24);StyleConcernButton(b);}b.TextChanged+=(_,_)=>{SizeButton();FitReadableConcern();};b.EnabledChanged+=(_,_)=>StyleConcernButton(b);SizeButton();}
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblArticleCodeAndStatus.Font=new Font("Segoe UI",11F);
        MetadataTableLayout.Configure(tblSourceMeta);
        foreach(var table in new[]{tblSourceMeta}){table.ColumnStyles[0].SizeType=SizeType.Absolute;table.ColumnStyles[0].Width=EditorialDialogLayout.Px(this,220);foreach(var label in table.Controls.OfType<Label>()){label.Font=new Font("Segoe UI",11F,table.GetColumn(label)==0?FontStyle.Bold:FontStyle.Regular);label.ForeColor=Color.FromArgb(30,41,59);}}
        foreach(var l in new[]{lblSourceCardTitle,lblAuthorsTitle,lblDecisionsTitle,lblReporterCardTitle,lblEvidenceCardTitle,lblClassificationCardTitle,lblActionCardTitle,lblActionsHeader,lblHistDetailTitle})l.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);
        foreach(var g in new[]{dgvAuthors,dgvActions,dgvHistoryImplicated}){g.Font=new Font("Segoe UI",11F);g.DefaultCellStyle.Font=g.Font;g.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);g.DefaultCellStyle.Padding=new Padding(8,4,8,4);g.RowTemplate.MinimumHeight=EditorialDialogLayout.Px(this,42);}
        pnlHeader.AutoSize=pnlFooter.AutoSize=false;flpHeaderBadges.Dock=flpHeaderButtons.Dock=lblArticleTitle.Dock=lblArticleCodeAndStatus.Dock=DockStyle.None;flpHeaderBadges.AutoSize=flpHeaderButtons.AutoSize=false;flpHeaderButtons.WrapContents=false;
        flpFooterButtons.Dock=DockStyle.None;flpFooterButtons.AutoSize=false;flpFooterButtons.FlowDirection=FlowDirection.LeftToRight;flpFooterButtons.Controls.SetChildIndex(btnCloseFooter,0);
        EditorialNotificationLayout.Attach(this,btnRetry,(pnlRecoveryBanner,lblRecoveryMessage),(pnlErrorBanner,lblErrorMessage),(pnlOutcomeBanner,lblOutcomeMessage),(pnlNoticeBanner,lblNoticeMessage));
        _concernLayoutReady=true;Shown+=(_,_)=>FitReadableConcern();Resize+=(_,_)=>FitReadableConcern();lblArticleTitle.TextChanged+=(_,_)=>FitReadableConcern();lblArticleCodeAndStatus.TextChanged+=(_,_)=>FitReadableConcern();FitReadableConcern();
    }
    private void StyleConcernButton(Button b)
    {
        bool primary=b==btnExecute;bool danger=false;Color fill=danger?Color.FromArgb(220,38,38):ButtonPalette.Primary;
        b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=1;b.BackColor=!b.Enabled?Color.FromArgb(241,245,249):primary?fill:Color.White;b.ForeColor=!b.Enabled?Color.FromArgb(100,116,139):primary?Color.White:Color.FromArgb(30,41,59);b.FlatAppearance.BorderColor=primary&&b.Enabled?fill:Color.FromArgb(203,213,225);b.FlatAppearance.MouseOverBackColor=primary?(danger?Color.FromArgb(185,28,28):ButtonPalette.PrimaryHover):Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?(danger?Color.FromArgb(153,27,27):ButtonPalette.PrimaryPressed):Color.FromArgb(211,232,249);
    }
    private void FitReadableConcern()
    {
        if(!_concernLayoutReady||_fittingConcern||IsDisposed)return;_fittingConcern=true;
        try{int P(int n)=>EditorialDialogLayout.Px(this,n);int w=Math.Max(P(300),pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);flpHeaderButtons.SetBounds(pnlHeader.ClientSize.Width-pnlHeader.Padding.Right-btnReload.Width,pnlHeader.Padding.Top,btnReload.Width+P(12),btnReload.Height);flpHeaderBadges.SetBounds(pnlHeader.Padding.Left,pnlHeader.Padding.Top,Math.Max(P(100),w-btnReload.Width-P(12)),flpHeaderBadges.Height);flpHeaderBadges.Height=flpHeaderBadges.GetPreferredSize(new Size(flpHeaderBadges.Width,0)).Height;
            lblArticleTitle.MaximumSize=Size.Empty;lblArticleTitle.Location=new Point(pnlHeader.Padding.Left,Math.Max(flpHeaderBadges.Bottom,flpHeaderButtons.Bottom)+P(8));EditorialDialogLayout.Wrap(lblArticleTitle,w);lblArticleCodeAndStatus.Location=new Point(pnlHeader.Padding.Left,lblArticleTitle.Bottom+P(4));EditorialDialogLayout.Wrap(lblArticleCodeAndStatus,w);pnlHeader.Height=lblArticleCodeAndStatus.Bottom+pnlHeader.Padding.Bottom;
            WorkflowActionLayout.Footer(pnlFooter,flpFooterButtons,lblFooterHint,_snapshot!=null);
        }finally{_fittingConcern=false;}
    }
}

