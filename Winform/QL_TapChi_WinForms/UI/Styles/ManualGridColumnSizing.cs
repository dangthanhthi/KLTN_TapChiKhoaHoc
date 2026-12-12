using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class ManualGridColumnSizing
{
    private sealed class State { internal bool Manual; }
    private static readonly ConditionalWeakTable<DataGridView, State> States = new();
    internal static bool IsManual(DataGridView grid) => States.TryGetValue(grid, out var state) && state.Manual;

    internal static void Configure(DataGridView grid)
    {
        if (States.TryGetValue(grid, out _)) return;
        var state = new State();
        States.Add(grid, state);
        grid.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Left || !grid.AllowUserToResizeColumns || e.Y < 0 || e.Y > grid.ColumnHeadersHeight) return;
            int tolerance = Math.Max(4, (int)Math.Round(5 * grid.DeviceDpi / 96.0));
            bool divider = grid.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible && c.Resizable != DataGridViewTriState.False)
                .Any(c => { var rect = grid.GetColumnDisplayRectangle(c.Index, false); return rect.Width > 0 && Math.Abs(e.X - (grid.RightToLeft == RightToLeft.Yes ? rect.Left : rect.Right)) <= tolerance; });
            if (!divider || state.Manual) return;
            var widths = grid.Columns.Cast<DataGridViewColumn>().Select(c => (Column: c, Width: c.Width)).ToArray();
            state.Manual = true;
            grid.SuspendLayout();
            try
            {
                grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
                foreach (var entry in widths) entry.Column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                foreach (var entry in widths) entry.Column.Width = Math.Max(entry.Width, entry.Column.MinimumWidth);
                grid.ScrollBars = ScrollBars.Both;
            }
            finally { grid.ResumeLayout(); }
        };
    }
}
