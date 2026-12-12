using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class GridHeaderWrapping
{
    private sealed class State { internal bool Scheduled; }
    private static readonly ConditionalWeakTable<DataGridView, State> States = new();
    internal static bool IsEnabled(DataGridView grid) => States.TryGetValue(grid, out _);
    internal static void Apply(DataGridView grid)
    {
        if (IsEnabled(grid)) return;
        States.Add(grid, new State());
        grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnWidthChanged += (_, _) => Refresh(grid);
        grid.ColumnStateChanged += (_, _) => Refresh(grid);
        grid.SizeChanged += (_, _) => Refresh(grid);
        grid.FontChanged += (_, _) => Refresh(grid);
        grid.DpiChangedAfterParent += (_, _) => Refresh(grid);
        grid.HandleCreated += (_, _) => Refresh(grid);
        grid.HandleDestroyed += (_, _) => { if (States.TryGetValue(grid, out var state)) state.Scheduled = false; };
        Refresh(grid);
    }
    internal static int TextWidth(DataGridViewColumn column)
    {
        var alignment = column.HeaderCell.Style.Alignment != DataGridViewContentAlignment.NotSet
            ? column.HeaderCell.Style.Alignment : column.DefaultCellStyle.Alignment;
        int padding = alignment is DataGridViewContentAlignment.MiddleCenter or DataGridViewContentAlignment.TopCenter or DataGridViewContentAlignment.BottomCenter ? 2 : 6;
        return Math.Max(1, column.Width - padding * 2 - (column.HeaderCell.SortGlyphDirection == SortOrder.None ? 0 : 12));
    }
    internal static void Refresh(DataGridView grid)
    {
        if (!States.TryGetValue(grid, out var state) || state.Scheduled || grid.IsDisposed || !grid.IsHandleCreated) return;
        state.Scheduled = true;
        try
        {
            grid.BeginInvoke((Action)(() =>
            {
                state.Scheduled = false;
                if (grid.IsDisposed || !grid.IsHandleCreated) return;
                int Px(int value) => (int)Math.Ceiling(value * grid.DeviceDpi / 96.0);
                using var graphics = grid.CreateGraphics();
                int height = Px(56);
                foreach (DataGridViewColumn column in grid.Columns)
                    if (column.Visible)
                    {
                        int text = TextRenderer.MeasureText(graphics, column.HeaderText, column.HeaderCell.InheritedStyle.Font ?? grid.ColumnHeadersDefaultCellStyle.Font ?? UITheme.FontBodyBold,
                            new Size(TextWidth(column), int.MaxValue),
                            TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height;
                        height = Math.Max(height, text + Px(8));
                    }
                if (grid.ColumnHeadersHeight != height) grid.ColumnHeadersHeight = height;
                grid.Invalidate();
            }));
        }
        catch (InvalidOperationException) { state.Scheduled = false; }
    }
}
