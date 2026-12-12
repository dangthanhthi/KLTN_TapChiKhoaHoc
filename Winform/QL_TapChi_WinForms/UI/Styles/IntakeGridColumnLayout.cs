using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Styles;

/// <summary>Fits the intake grid initially, without coupling columns during manual resizing.</summary>
internal static class IntakeGridColumnLayout
{
    internal static void Configure(DataGridView grid, string titleColumn, int titleWidth,
        params (string Name, int Width)[] columns)
    {
        var defaults = columns.ToDictionary(c => c.Name, c => c.Width);
        defaults[titleColumn] = titleWidth;
        var manualWidths = new Dictionary<string, double>();
        bool applying = false, manual = false;
        int dpi = grid.DeviceDpi;

        void ApplySizes()
        {
            if (grid.IsDisposed || applying) return;
            applying = true;
            grid.SuspendLayout();
            try
            {
                int Px(double width) => (int)Math.Round(width * grid.DeviceDpi / 96.0);
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                grid.AllowUserToResizeColumns = true;
                grid.ScrollBars = ScrollBars.Both;
                grid.RightToLeft = RightToLeft.No;
                grid.ColumnHeadersHeight = Px(42);
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.Resizable = DataGridViewTriState.True;
                    var headerFont = grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font;
                    int minimum = TextRenderer.MeasureText(column.HeaderText, headerFont).Width + Px(22);
                    if (column.Name == titleColumn) minimum = Math.Max(minimum, Px(120));
                    if (column.Name == "colReceivedAt") minimum = Math.Max(minimum,
                        TextRenderer.MeasureText("30/12/2026", column.DefaultCellStyle.Font ?? grid.Font).Width + Px(22));
                    if (column.Name == "colArticleCode") minimum = Math.Max(minimum,
                        TextRenderer.MeasureText("JST-0000", column.DefaultCellStyle.Font ?? grid.Font).Width + Px(16));
                    column.MinimumWidth = minimum;
                    double desired = manual && manualWidths.TryGetValue(column.Name, out var stored)
                        ? stored : defaults.GetValueOrDefault(column.Name, 120);
                    column.Width = Math.Max(minimum, Px(desired));
                }
                if (!manual && grid.Columns[titleColumn] is { } title)
                {
                    int occupied = grid.Columns.Cast<DataGridViewColumn>()
                        .Where(c => c.Visible && c != title).Sum(c => c.Width);
                    int reserved = (grid.RowHeadersVisible ? grid.RowHeadersWidth : 0)
                        + SystemInformation.VerticalScrollBarWidth + Px(2);
                    title.Width = Math.Max(title.MinimumWidth, grid.ClientSize.Width - occupied - reserved);
                }
                grid.RowTemplate.MinimumHeight = Px(52);
                dpi = grid.DeviceDpi;
            }
            finally { grid.ResumeLayout(true); applying = false; }
        }

        grid.ColumnWidthChanged += (_, _) =>
        {
            if (applying || grid.IsDisposed || grid.DeviceDpi != dpi) return;
            manual = true;
            // Freeze all existing widths at the first user change. Another column must
            // not absorb the delta when the user moves one divider.
            foreach (DataGridViewColumn column in grid.Columns)
                manualWidths[column.Name] = column.Width * 96.0 / dpi;
        };
        grid.HandleCreated += (_, _) => ApplySizes();
        grid.DpiChangedAfterParent += (_, _) => ApplySizes();
        grid.SizeChanged += (_, _) => { if (!manual) ApplySizes(); };
        grid.DataBindingComplete += (_, _) => { if (!manual) ApplySizes(); };
        Action languageChanged = () =>
        {
            if (grid.IsDisposed) return;
            if (!grid.IsHandleCreated) { ApplySizes(); return; }
            try { grid.BeginInvoke(new Action(() => { if (!grid.IsDisposed) ApplySizes(); })); }
            catch (InvalidOperationException) { }
        };
        LanguageService.OnLanguageChanged += languageChanged;
        grid.Disposed += (_, _) => LanguageService.OnLanguageChanged -= languageChanged;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.ShowCellToolTips = true;
        ApplySizes();
    }
}
