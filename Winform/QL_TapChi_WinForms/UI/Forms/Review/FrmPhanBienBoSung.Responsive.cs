using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanBienBoSung
{
    private bool _arranging;
    private void ConfigureResponsiveLayout()
    {
        foreach (var label in Descendants(this).OfType<Label>()) label.UseMnemonic = false;
        btnApprove.BackColor = Color.FromArgb(29, 161, 242);
        txtPlanReadOnly.Height = EditorialDialogLayout.Px(this, 250);
        txtHistoryDetails.Height = EditorialDialogLayout.Px(this, 240);
        foreach (var panel in new[] { pnlReasonHeader, pnlScopeHeader, pnlDecisionReasonHeader })
        {
            panel.AutoSize = false;
            panel.Height = panel.Controls.OfType<Label>().Max(l => TextRenderer.MeasureText("Ag", l.Font).Height + l.Padding.Vertical) + EditorialDialogLayout.Px(this, 10);
        }
        pnlRecoveryBanner.AutoSize = false; lblRecoveryNotice.Dock = DockStyle.None;
        foreach (var grid in new[] { dgvFiles, dgvSourceReviews, dgvHistory })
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
        if (_arranging || IsDisposed) return;
        _arranging = true;
        try
        {
            int Px(int n) => EditorialDialogLayout.Px(this, n);
            int width = Math.Max(Px(400), pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal);
            lblArticleTitle.MaximumSize = new Size(width, 0);

            int retryWidth = btnRetry.Visible ? btnRetry.GetPreferredSize(Size.Empty).Width + Px(12) : 0;
            lblRecoveryNotice.Location = new Point(pnlRecoveryBanner.Padding.Left, pnlRecoveryBanner.Padding.Top);
            EditorialDialogLayout.Wrap(lblRecoveryNotice, Math.Max(Px(100), pnlRecoveryBanner.ClientSize.Width - pnlRecoveryBanner.Padding.Horizontal - retryWidth));
            pnlRecoveryBanner.Height = Math.Max(lblRecoveryNotice.Height, btnRetry.Visible ? btnRetry.GetPreferredSize(Size.Empty).Height : 0) + pnlRecoveryBanner.Padding.Vertical;
            if (!_readable20Ready)
            {
                foreach (var grid in new[] { dgvFiles, dgvSourceReviews, dgvHistory })
                {
                    int rows = Math.Clamp(grid.Rows.Count, 2, grid == dgvHistory ? 4 : 3);
                    grid.Height = grid.ColumnHeadersHeight + rows * Px(40) + Px(4);
                }
            }
            FitReadableSupplement();
        }
        finally { _arranging = false; }
    }
}
