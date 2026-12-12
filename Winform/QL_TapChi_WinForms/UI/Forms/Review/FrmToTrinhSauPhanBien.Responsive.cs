using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhSauPhanBien
{
    private bool _arranging;
    private void ConfigureResponsiveLayout()
    {
        foreach (var label in Descendants(this).OfType<Label>()) label.UseMnemonic = false;
        txtProposalReadOnly.Height = EditorialDialogLayout.Px(this, 200);
        txtDecisionReadOnly.Height = EditorialDialogLayout.Px(this, 220);
        foreach (var panel in new[] { pnlProposalHeader, pnlProposalSummaryHeader, pnlInternalReasonHeader, pnlAuthorNoticeHeader })
        {
            panel.AutoSize = false;
            panel.Height = panel.Controls.OfType<Label>().Max(l => TextRenderer.MeasureText("Ag", l.Font).Height + l.Padding.Vertical) + EditorialDialogLayout.Px(this, 10);
        }
        pnlHeader.AutoSize = pnlHeaderTop.AutoSize = false;pnlHeaderTop.Dock=DockStyle.None;
        flpHeaderButtons.Dock = flpBadges.Dock = DockStyle.None;
        flpHeaderButtons.AutoSize = false; flpHeaderButtons.WrapContents = false;
        flpBadges.AutoSize = false;
        lblArticleTitle.Dock = DockStyle.None;
        pnlFooter.AutoSize = false;
        lblFooterHint.Dock = DockStyle.None; lblFooterHint.AutoSize = false;
        flpFooterActions.Dock = DockStyle.None; flpFooterActions.AutoSize = false;
        pnlRecoveryBanner.AutoSize = false; lblRecoveryNotice.Dock = DockStyle.None;
        foreach (var grid in new[] { dgvFiles, dgvReviews, dgvHistory })
        {
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            grid.RowTemplate.MinimumHeight = 30; grid.RowTemplate.Height = 38;
            grid.ColumnHeadersHeight = 40;
            grid.DefaultCellStyle.Padding = new Padding(5, 3, 5, 3);
            grid.RowsAdded += (_, _) => ArrangeResponsiveLayout();
        }
        lblArticleTitle.TextChanged += (_, _) => ArrangeResponsiveLayout();
        lblFooterHint.TextChanged += (_, _) => ArrangeResponsiveLayout();
        lblRecoveryNotice.TextChanged += (_, _) => ArrangeResponsiveLayout();
        Shown += (_, _) => ArrangeResponsiveLayout();
        DpiChanged += (_, _) => ArrangeResponsiveLayout();
        ArrangeResponsiveLayout();
    }
    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls) { yield return child; foreach (var nested in Descendants(child)) yield return nested; }
    }
    private void ArrangeResponsiveLayout()
    {
        if (_arranging || pnlHeader.AutoSize || IsDisposed) return;
        _arranging = true;
        try
        {
            int Px(int n) => EditorialDialogLayout.Px(this, n);
            int width = Math.Max(Px(400), pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal);
            pnlHeaderTop.SetBounds(pnlHeader.Padding.Left,pnlHeader.Padding.Top,width,pnlHeaderTop.Height);
            WorkflowActionLayout.Header(pnlHeaderTop,flpBadges,flpHeaderButtons);
            lblArticleTitle.Location = new Point(pnlHeader.Padding.Left, pnlHeaderTop.Bottom + Px(6));
            EditorialDialogLayout.Wrap(lblArticleTitle,width);lblArticleTitle.BringToFront();
            pnlHeader.Height=lblArticleTitle.Bottom+pnlHeader.Padding.Bottom;
            WorkflowActionLayout.Footer(pnlFooter,flpFooterActions,lblFooterHint,_snapshot!=null);

            int retryWidth = btnRetry.Visible ? btnRetry.GetPreferredSize(Size.Empty).Width + Px(12) : 0;
            lblRecoveryNotice.Location = new Point(pnlRecoveryBanner.Padding.Left, pnlRecoveryBanner.Padding.Top);
            EditorialDialogLayout.Wrap(lblRecoveryNotice, Math.Max(Px(100), pnlRecoveryBanner.ClientSize.Width - pnlRecoveryBanner.Padding.Horizontal - retryWidth));
            pnlRecoveryBanner.Height = Math.Max(lblRecoveryNotice.Height, btnRetry.Visible ? btnRetry.GetPreferredSize(Size.Empty).Height : 0) + pnlRecoveryBanner.Padding.Vertical;
            if (!_readable19Ready)
            {
                foreach (var grid in new[] { dgvFiles, dgvReviews, dgvHistory })
                {
                    int rows = Math.Clamp(grid.Rows.Count, 2, grid == dgvHistory ? 4 : 3);
                    grid.Height = grid.ColumnHeadersHeight + rows * Px(40) + Px(4);
                }
            }
            FitReadableProposal();
            ArrangeParallelReviews();
        }
        finally { _arranging = false; }
    }
}
