using System.Text.Json;

namespace QL_TapChi_WinForms.UI.Components;

/// <summary>Reconciles a read-only grid while retaining unchanged native rows and read position.</summary>
internal sealed class GridDeltaUpdate : IDisposable
{
    private readonly DataGridView _grid;
    private readonly bool _enabled;
    private readonly Dictionary<string, DataGridViewRow> _existing = new(StringComparer.Ordinal);
    private readonly HashSet<string> _seen = new(StringComparer.Ordinal);
    private readonly List<DataGridViewRow> _sourceOrder = new();
    private readonly DataGridViewRow? _selected, _top;
    private readonly string? _column, _sort;
    private readonly SortOrder _direction;
    private readonly int _horizontal;
    private int _next;
    private bool _complete;
    internal GridDeltaUpdate(DataGridView grid, bool enabled, Func<DataGridViewRow, string?> key)
    {
        _grid = grid; _enabled = enabled && grid.DataSource == null;
        if (!_enabled) { grid.Rows.Clear(); return; }
        _selected = grid.CurrentRow is { Selected: true } selected ? selected : null;
        _top = grid.FirstDisplayedScrollingRowIndex >= 0 ? grid.Rows[grid.FirstDisplayedScrollingRowIndex] : null;
        _column = grid.CurrentCell?.OwningColumn.Name;
        _sort = grid.SortedColumn?.Name; _direction = grid.SortOrder; _horizontal = grid.HorizontalScrollingOffset;
        grid.SuspendLayout();
        foreach (DataGridViewRow row in grid.Rows)
            if (!row.IsNewRow && key(row) is string id && !_existing.TryAdd(id, row)) throw new InvalidOperationException("Duplicate grid identity");
    }
    internal int Row(string key, object tag, params object?[] values)
    {
        if (!_seen.Add(key)) throw new InvalidOperationException("Duplicate desired grid identity");
        if (!_enabled)
        {
            int added = _grid.Rows.Add(values); _grid.Rows[added].Tag = tag; _sourceOrder.Add(_grid.Rows[added]); return added;
        }
        if (!_existing.TryGetValue(key, out var row))
        {
            row = _grid.Rows[_grid.Rows.Add(values)]; _existing.Add(key, row);
        }
        else
        {
            bool changed = values.Where((value, index) => !Equals(row.Cells[index].Value, value)).Any();
            if (!changed)
                try { changed = JsonSerializer.Serialize(row.Tag) != JsonSerializer.Serialize(tag); }
                catch (JsonException) { changed = true; }
            if (changed)
            {
                row.DefaultCellStyle = new DataGridViewCellStyle();
                foreach (DataGridViewCell cell in row.Cells) { cell.Style = new(); cell.ToolTipText = ""; cell.Tag = null; }
                for (int i = 0; i < values.Length; i++) if (!Equals(row.Cells[i].Value, values[i])) row.Cells[i].Value = values[i];
            }
        }
        row.Tag = tag;
        _sourceOrder.Add(row);
        if (_grid.SortedColumn == null && row.Index != _next)
        { _grid.Rows.Remove(row); _grid.Rows.Insert(_next, row); }
        _next++;
        return row.Index;
    }
    internal void Complete()
    {
        if (_complete) return; _complete = true;
        QL_TapChi_WinForms.UI.Styles.GridSortDefaults.SetOrder(_grid, _sourceOrder);
        if (!_enabled) return;
        foreach (var pair in _existing) if (!_seen.Contains(pair.Key)) _grid.Rows.Remove(pair.Value);
    }
    public void Dispose()
    {
        Complete();
        if (!_enabled || _grid.IsDisposed) return;
        if (_sort != null && _direction != SortOrder.None && _grid.Columns.Contains(_sort))
            _grid.Sort(_grid.Columns[_sort], _direction == SortOrder.Descending ? System.ComponentModel.ListSortDirection.Descending : System.ComponentModel.ListSortDirection.Ascending);
        _grid.ClearSelection(); _grid.CurrentCell = null;
        if (_selected?.DataGridView == _grid)
        {
            var column = _column != null && _grid.Columns.Contains(_column) && _grid.Columns[_column].Visible
                ? _grid.Columns[_column] : _grid.Columns.Cast<DataGridViewColumn>().First(c => c.Visible);
            _grid.CurrentCell = _selected.Cells[column.Index]; _selected.Selected = true;
        }
        if (_top?.DataGridView == _grid && _top.Visible) _grid.FirstDisplayedScrollingRowIndex = _top.Index;
        _grid.HorizontalScrollingOffset = _horizontal;
        _grid.ResumeLayout();
    }
}
