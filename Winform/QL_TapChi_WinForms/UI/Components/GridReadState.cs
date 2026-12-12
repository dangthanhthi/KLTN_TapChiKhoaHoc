namespace QL_TapChi_WinForms.UI.Components;

/// <summary>Restores a read-only list by record identity after an atomic rebind.</summary>
internal sealed class GridReadState
{
    private readonly DataGridView _grid;
    private readonly Func<DataGridViewRow, int?> _key;
    private readonly int? _selected, _top;
    private readonly string? _column, _sort;
    private readonly SortOrder _direction;
    private readonly int _horizontal;

    public GridReadState(DataGridView grid, Func<DataGridViewRow, int?> key)
    {
        _grid = grid; _key = key;
        _selected = grid.CurrentRow is { Selected: true } row ? key(row) : null;
        _column = grid.CurrentCell?.OwningColumn.Name;
        _top = grid.FirstDisplayedScrollingRowIndex >= 0 ? key(grid.Rows[grid.FirstDisplayedScrollingRowIndex]) : null;
        _horizontal = grid.HorizontalScrollingOffset;
        _sort = grid.SortedColumn?.Name; _direction = grid.SortOrder;
    }

    public void Restore()
    {
        if (_grid.IsDisposed) return;
        if (_sort != null && _direction != SortOrder.None && _grid.DataSource == null
            && _grid.Columns.Contains(_sort) && _grid.Columns[_sort].SortMode == DataGridViewColumnSortMode.Automatic)
            _grid.Sort(_grid.Columns[_sort], _direction == SortOrder.Descending
                ? System.ComponentModel.ListSortDirection.Descending : System.ComponentModel.ListSortDirection.Ascending);
        _grid.ClearSelection(); _grid.CurrentCell = null;
        var selected = _selected.HasValue ? _grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => _key(r) == _selected) : null;
        if (selected != null)
        {
            var column = _column != null && _grid.Columns.Contains(_column) && _grid.Columns[_column].Visible
                ? _grid.Columns[_column] : _grid.Columns.Cast<DataGridViewColumn>().First(c => c.Visible);
            _grid.CurrentCell = selected.Cells[column.Index]; selected.Selected = true;
        }
        var top = _top.HasValue ? _grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => _key(r) == _top) : null;
        if (top is { Visible: true }) _grid.FirstDisplayedScrollingRowIndex = top.Index;
        _grid.HorizontalScrollingOffset = _horizontal;
    }
}
