using QL_TapChi_WinForms.UI.Styles;
namespace QL_TapChi_WinForms.UI.Forms;
partial class FrmXuLyYeuCauRutBai
{
    private bool _withdrawalLayoutReady,_fittingWithdrawal;
    private void ConfigureReadableWithdrawal()
    {
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Badges(this, flpHeaderBadges);
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.Reload(this, btnReload, pnlRecoveryBanner, () => _snapshot != null);
        btnClose.Visible=lblFooterHint.Visible=false;int gap=EditorialDialogLayout.Px(this,8);btnCloseFooter.Margin=new Padding(0,0,gap,0);btnExecute.Margin=Padding.Empty;
        foreach(var c in ControlsRecursive(this))
        {
            if(c is Label l)l.Font=new Font("Segoe UI",11F,l.Font.Bold?FontStyle.Bold:FontStyle.Regular);
            else if(c is TextBox or CheckBox or RadioButton or ComboBox or TabControl)c.Font=new Font("Segoe UI",11F);
            else if(c is Button b){b.Font=new Font("Segoe UI",11F,FontStyle.Bold);b.AutoSize=false;b.Height=EditorialDialogLayout.Px(this,40);b.Margin=new Padding(0,0,gap,0);void SizeButton(){b.Width=TextRenderer.MeasureText(b.Text,b.Font).Width+b.Padding.Horizontal+EditorialDialogLayout.Px(this,24);StyleWithdrawalButton(b);}b.TextChanged+=(_,_)=>{SizeButton();FitReadableWithdrawal();};b.EnabledChanged+=(_,_)=>StyleWithdrawalButton(b);SizeButton();}
        }
        lblArticleTitle.Font=new Font("Segoe UI",17F,FontStyle.Bold);lblArticleCodeAndStatus.Font=new Font("Segoe UI",11F);
        foreach(var table in new[]{tblBasisMeta,tblVersionMeta}){table.ColumnStyles[0].SizeType=SizeType.Absolute;table.ColumnStyles[0].Width=EditorialDialogLayout.Px(this,220);foreach(var label in table.Controls.OfType<Label>()){label.Font=new Font("Segoe UI",11F,table.GetColumn(label)==0?FontStyle.Bold:FontStyle.Regular);label.ForeColor=Color.FromArgb(30,41,59);}}
        foreach(var l in new[]{lblBasisCardTitle,lblAuthorsCardTitle,lblEvidenceCardTitle,lblVersionInfoHeader,lblActionCardTitle,lblActionsHeader,lblHistDetailTitle,lblHistAuthorsTitle})l.Font=new Font("Segoe UI",12.5F,FontStyle.Bold);
        foreach(var g in new[]{dgvAuthors,dgvActions,dgvHistoryAuthors}){g.Font=new Font("Segoe UI",11F);g.DefaultCellStyle.Font=g.Font;g.ColumnHeadersDefaultCellStyle.Font=new Font("Segoe UI",11F,FontStyle.Bold);g.DefaultCellStyle.Padding=new Padding(8,4,8,4);g.RowTemplate.MinimumHeight=EditorialDialogLayout.Px(this,42);}
        ConfigureWithdrawalReadingAreas();
        pnlHeader.AutoSize=pnlFooter.AutoSize=false;flpHeaderBadges.Dock=flpHeaderButtons.Dock=lblArticleTitle.Dock=lblArticleCodeAndStatus.Dock=DockStyle.None;flpHeaderBadges.AutoSize=flpHeaderButtons.AutoSize=false;flpHeaderButtons.WrapContents=false;
        flpFooterButtons.Dock=DockStyle.None;flpFooterButtons.AutoSize=false;flpFooterButtons.FlowDirection=FlowDirection.LeftToRight;flpFooterButtons.Controls.SetChildIndex(btnCloseFooter,0);
        EditorialNotificationLayout.Attach(this,btnRetry,(pnlRecoveryBanner,lblRecoveryMessage),(pnlErrorBanner,lblErrorMessage),(pnlOutcomeBanner,lblOutcomeMessage),(pnlNoticeBanner,lblNoticeMessage));
        _withdrawalLayoutReady=true;Shown+=(_,_)=>FitReadableWithdrawal();Resize+=(_,_)=>FitReadableWithdrawal();lblArticleTitle.TextChanged+=(_,_)=>FitReadableWithdrawal();lblArticleCodeAndStatus.TextChanged+=(_,_)=>FitReadableWithdrawal();FitReadableWithdrawal();
    }

    private void ConfigureWithdrawalReadingAreas()
    {
        foreach (var grid in new[] { dgvAuthors, dgvHistoryAuthors })
        {
            // Set all minimums before enabling Fill. Changing minimums on live Fill
            // columns redistributes their weights and used to give the name 92%.
            void SizeColumns()
            {
                if (grid.IsDisposed || ManualGridColumnSizing.IsManual(grid)) return;
                grid.SuspendLayout();
                try
                {
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                    foreach (DataGridViewColumn column in grid.Columns)
                        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    int[] minimums = { 200, 300, 150 };
                    float[] weights = { 30F, 50F, 20F };
                    for (int index = 0; index < grid.Columns.Count; index++)
                    {
                        var column = grid.Columns[index];
                        column.MinimumWidth = EditorialDialogLayout.Px(this, minimums[index]);
                        column.FillWeight = weights[index];
                        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet;
                    }
                    grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                finally { grid.ResumeLayout(true); }
            }
            SizeColumns();
            grid.HandleCreated += (_, _) => SizeColumns();
            grid.DpiChangedAfterParent += (_, _) => { SizeColumns(); FitReadableWithdrawal(); };
            grid.RowsAdded += (_, _) => FitReadableWithdrawal();
            grid.RowsRemoved += (_, _) => FitReadableWithdrawal();
            grid.RowHeightChanged += (_, _) => FitReadableWithdrawal();
            grid.ColumnWidthChanged += (_, _) => FitReadableWithdrawal();
            grid.SizeChanged += (_, _) => FitReadableWithdrawal();
        }
        foreach (var text in new[] { txtBasisReason, txtConsentNote, txtActionNote, txtSubmissionNote, txtDecisionNote, txtAuthorMessage })
        {
            text.WordWrap = true;
            text.TextChanged += (_, _) => FitReadableWithdrawal();
            text.SizeChanged += (_, _) => FitReadableWithdrawal();
        }
        DpiChanged += (_, _) => FitReadableWithdrawal();
        Shown += (_, _) =>
        {
            FitWithdrawalOpening(Screen.FromControl(Owner ?? this).WorkingArea);
            ActiveControl = btnCloseFooter;
            pnlBasisScroll.AutoScrollPosition = Point.Empty;
            pnlProcessingScroll.AutoScrollPosition = Point.Empty;
            FitReadableWithdrawal();
        };
    }

    private void FitWithdrawalOpening(Rectangle area)
    {
        WorkflowWindowLayout.Fit(this, area, true);
        if (WindowState != FormWindowState.Normal) return;
        int margin = EditorialDialogLayout.Px(this, 16);
        Height = Math.Min(Math.Max(1, area.Height - margin * 2), Math.Max(Height, (int)(area.Height * .94)));
        Location = new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2);
    }

    private void FitWithdrawalReadingAreas()
    {
        int P(int n) => EditorialDialogLayout.Px(this, n);
        foreach (var text in new[] { txtBasisReason, txtConsentNote, txtActionNote, txtSubmissionNote, txtDecisionNote, txtAuthorMessage })
        {
            int needed = TextRenderer.MeasureText(string.IsNullOrEmpty(text.Text) ? "Ag" : text.Text, text.Font,
                new Size(Math.Max(P(100), text.ClientSize.Width - P(20)), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + P(20);
            int maximum = P(280);
            int height = Math.Clamp(needed, P(text.ReadOnly ? 104 : 128), maximum);
            if (text.Height != height) text.Height = height;
            var scrollBars = needed > maximum ? ScrollBars.Vertical : ScrollBars.None;
            if (text.ScrollBars != scrollBars) text.ScrollBars = scrollBars;
        }
        foreach (var grid in new[] { dgvAuthors, dgvHistoryAuthors })
        {
            int height = Math.Max(P(220), grid.ColumnHeadersHeight
                + grid.Rows.Cast<DataGridViewRow>().Where(row => row.Visible).Take(6).Sum(row => row.Height)
                + SystemInformation.HorizontalScrollBarHeight + P(4));
            if (grid.Height != height) grid.Height = height;
        }
    }
    private void StyleWithdrawalButton(Button b)
    {
        bool primary=b==btnExecute;bool danger=primary&&GetSelectedAction()=="Approve";Color fill=danger?Color.FromArgb(220,38,38):ButtonPalette.Primary;
        b.FlatStyle=FlatStyle.Flat;b.FlatAppearance.BorderSize=1;b.BackColor=!b.Enabled?Color.FromArgb(241,245,249):primary?fill:Color.White;b.ForeColor=!b.Enabled?Color.FromArgb(100,116,139):primary?Color.White:Color.FromArgb(30,41,59);b.FlatAppearance.BorderColor=primary&&b.Enabled?fill:Color.FromArgb(203,213,225);b.FlatAppearance.MouseOverBackColor=primary?(danger?Color.FromArgb(185,28,28):ButtonPalette.PrimaryHover):Color.FromArgb(232,243,252);b.FlatAppearance.MouseDownBackColor=primary?(danger?Color.FromArgb(153,27,27):ButtonPalette.PrimaryPressed):Color.FromArgb(211,232,249);
    }
    private void FitReadableWithdrawal()
    {
        if(!_withdrawalLayoutReady||_fittingWithdrawal||IsDisposed)return;_fittingWithdrawal=true;
        try{FitWithdrawalReadingAreas();int P(int n)=>EditorialDialogLayout.Px(this,n);int w=Math.Max(P(300),pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);flpHeaderButtons.SetBounds(pnlHeader.ClientSize.Width-pnlHeader.Padding.Right-btnReload.Width,pnlHeader.Padding.Top,btnReload.Width+P(12),btnReload.Height);flpHeaderBadges.SetBounds(pnlHeader.Padding.Left,pnlHeader.Padding.Top,Math.Max(P(100),w-btnReload.Width-P(12)),flpHeaderBadges.Height);flpHeaderBadges.Height=flpHeaderBadges.GetPreferredSize(new Size(flpHeaderBadges.Width,0)).Height;
            lblArticleTitle.Location=new Point(pnlHeader.Padding.Left,Math.Max(flpHeaderBadges.Bottom,flpHeaderButtons.Bottom)+P(8));EditorialDialogLayout.Wrap(lblArticleTitle,w);lblArticleCodeAndStatus.Location=new Point(pnlHeader.Padding.Left,lblArticleTitle.Bottom+P(4));EditorialDialogLayout.Wrap(lblArticleCodeAndStatus,w);pnlHeader.Height=lblArticleCodeAndStatus.Bottom+pnlHeader.Padding.Bottom;
            WorkflowActionLayout.Footer(pnlFooter,flpFooterButtons);lblFooterHint.Visible=false;
        }finally{_fittingWithdrawal=false;}
    }
}
