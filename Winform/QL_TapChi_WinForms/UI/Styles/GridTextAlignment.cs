namespace QL_TapChi_WinForms.UI.Styles;

internal static class GridTextAlignment
{
    internal static void Set(DataGridView grid, DataGridViewContentAlignment alignment, params string[] names)
    {
        foreach (string name in names)
        {
            if (grid.Columns[name] is not {} column) continue;
            column.DefaultCellStyle.Alignment = alignment;
            column.HeaderCell.Style.Alignment = alignment;
        }
    }

    // Starts the header text at the same inset as the cell text (measured in 96-dpi pixels),
    // so left-aligned headers line up with the content below them.
    internal static void AlignHeaderTo(DataGridView grid, int contentInset, params string[] names)
    {
        foreach (string name in names)
            if (grid.Columns[name] is {} column)
                column.HeaderCell.Style.Padding = new Padding(contentInset, 0, 0, 0);
    }

    internal static TextFormatFlags Horizontal(DataGridViewContentAlignment alignment) => alignment switch
    {
        DataGridViewContentAlignment.TopCenter or DataGridViewContentAlignment.MiddleCenter or DataGridViewContentAlignment.BottomCenter => TextFormatFlags.HorizontalCenter,
        DataGridViewContentAlignment.TopRight or DataGridViewContentAlignment.MiddleRight or DataGridViewContentAlignment.BottomRight => TextFormatFlags.Right,
        _ => TextFormatFlags.Left
    };
}
