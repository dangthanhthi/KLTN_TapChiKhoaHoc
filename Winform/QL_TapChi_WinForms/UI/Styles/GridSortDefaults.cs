using System.Collections;
using System.Runtime.CompilerServices;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Styles;

/// <summary>Keeps the source order separately from the user's temporary column sort.</summary>
internal static class GridSortDefaults
{
    private sealed class State
    {
        internal readonly List<DataGridViewRow> DefaultRows = new();
        internal Action? Reset;
        internal bool Sorted;
        internal DataGridViewRow? MenuSelection;
        internal string? MenuColumn;
    }
    private static readonly ConditionalWeakTable<DataGridView, State> States = new();
    internal static void Configure(DataGridView grid)
    {
        if (States.TryGetValue(grid, out _)) return;
        var state = new State(); States.Add(grid, state);
        var menu = new ContextMenuStrip();
        var reset = new ToolStripMenuItem(); menu.Items.Add(reset);
        reset.Click += (_, _) => Reset(grid);
        void Attach(DataGridViewColumn column) => column.HeaderCell.ContextMenuStrip = menu;
        foreach (DataGridViewColumn column in grid.Columns) Attach(column);
        grid.ColumnAdded += (_, e) => Attach(e.Column);
        menu.Opening += (_, e) =>
        {
            reset.Text = LanguageService.CurrentLanguage == "en" ? "Default order" : "Thứ tự mặc định";
            reset.Enabled = grid.Rows.Count > 0 && (state.Reset != null || grid.DataSource == null);
            e.Cancel = !grid.Columns.Cast<DataGridViewColumn>().Any(c => c.Visible && c.SortMode != DataGridViewColumnSortMode.NotSortable);
        };
        grid.RowsAdded += (_, e) =>
        {
            if (grid.DataSource != null) return;
            for (int i = e.RowIndex; i < Math.Min(grid.Rows.Count, e.RowIndex + e.RowCount); i++)
            {
                var row = grid.Rows[i];
                if (!row.IsNewRow && !state.DefaultRows.Contains(row)) state.DefaultRows.Add(row);
            }
        };
        grid.RowsRemoved += (_, _) => state.DefaultRows.RemoveAll(r => r.DataGridView != grid);
        grid.MouseDown += (_, e) =>
        {
            if (e.Button == MouseButtons.Right && grid.HitTest(e.X, e.Y).Type == DataGridViewHitTestType.ColumnHeader)
            {
                state.MenuSelection = grid.CurrentRow is { Selected: true } selected ? selected : null;
                state.MenuColumn = grid.CurrentCell?.OwningColumn.Name;
            }
            if (e.Button != MouseButtons.Left || grid.HitTest(e.X, e.Y).Type != DataGridViewHitTestType.ColumnHeader) return;
            int index = grid.HitTest(e.X, e.Y).ColumnIndex;
            if (index < 0 || grid.Columns[index].SortMode == DataGridViewColumnSortMode.NotSortable) return;
            var rect = grid.GetColumnDisplayRectangle(index, false);
            int tolerance = Math.Max(4, (int)Math.Round(5 * grid.DeviceDpi / 96.0));
            if (Math.Abs(e.X - rect.Right) <= tolerance || Math.Abs(e.X - rect.Left) <= tolerance) return;
            if (!state.Sorted && grid.DataSource == null) SetOrder(grid, grid.Rows.Cast<DataGridViewRow>());
            state.Sorted = true;
        };
        grid.Disposed += (_, _) => menu.Dispose();
    }
    internal static void SetResetAction(DataGridView grid, Action reset)
    { Configure(grid); States.GetValue(grid, _ => new()).Reset = reset; }
    internal static void SetOrder(DataGridView grid, IEnumerable<DataGridViewRow> rows)
    {
        Configure(grid); var state = States.GetValue(grid, _ => new());
        var list = rows.Where(r => !r.IsNewRow && r.DataGridView == grid).Distinct().ToArray();
        state.DefaultRows.Clear(); state.DefaultRows.AddRange(list);
    }
    internal static void Reset(DataGridView grid)
    {
        if (!States.TryGetValue(grid, out var state) || grid.IsDisposed) return;
        state.Sorted = false;
        if (state.MenuSelection?.DataGridView == grid)
        {
            var selected = state.MenuSelection;
            var col = state.MenuColumn != null && grid.Columns.Contains(state.MenuColumn) && grid.Columns[state.MenuColumn].Visible
                ? grid.Columns[state.MenuColumn] : grid.Columns.Cast<DataGridViewColumn>().First(c => c.Visible);
            grid.ClearSelection(); grid.CurrentCell = selected.Cells[col.Index]; selected.Selected = true;
        }
        state.MenuSelection = null; state.MenuColumn = null;
        if (state.Reset != null) state.Reset();
        else if (grid.DataSource == null)
        {
            var selected = grid.CurrentRow is { Selected: true } row ? row : null;
            string? column = grid.CurrentCell?.OwningColumn.Name;
            var order = state.DefaultRows.Where(r => r.DataGridView == grid).Select((r, i) => (r, i)).ToDictionary(p => p.r, p => p.i);
            grid.Sort(new DefaultRows(order));
            grid.ClearSelection(); grid.CurrentCell = null;
            if (selected?.DataGridView == grid)
            {
                var col = column != null && grid.Columns.Contains(column) && grid.Columns[column].Visible
                    ? grid.Columns[column] : grid.Columns.Cast<DataGridViewColumn>().First(c => c.Visible);
                grid.CurrentCell = selected.Cells[col.Index]; selected.Selected = true;
            }
        }
        foreach (DataGridViewColumn col in grid.Columns) col.HeaderCell.SortGlyphDirection = SortOrder.None;
        grid.Invalidate();
    }
    private sealed class DefaultRows(Dictionary<DataGridViewRow, int> order) : IComparer
    {
        public int Compare(object? x, object? y) => order.GetValueOrDefault((DataGridViewRow)x!, int.MaxValue)
            .CompareTo(order.GetValueOrDefault((DataGridViewRow)y!, int.MaxValue));
    }
}
