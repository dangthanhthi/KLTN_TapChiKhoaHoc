namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private static TextFormatFlags ReviewTextFlags(bool singleLine) =>
        TextFormatFlags.NoPrefix |
        (singleLine ? TextFormatFlags.SingleLine : TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);

    private static string[] ReviewTextLines(string text) => text.ReplaceLineEndings("\n").Split('\n');

    private static int ReviewTextHeight(IDeviceContext graphics, string text, Font font, int width, bool singleLine)
    {
        var flags = ReviewTextFlags(singleLine);
        return ReviewTextLines(text).Sum(line => TextRenderer.MeasureText(graphics,
            string.IsNullOrEmpty(line) ? " " : line, font, new Size(Math.Max(1, width), int.MaxValue), flags).Height);
    }

    private static void DrawReadableReviewCell(Graphics graphics, string text, Font font, Rectangle bounds,
        Color ink, DataGridViewContentAlignment alignment, bool singleLine)
    {
        var flags = ReviewTextFlags(singleLine) | Styles.GridTextAlignment.Horizontal(alignment);
        int y = bounds.Top + Math.Max(0, (bounds.Height - ReviewTextHeight(graphics, text, font, bounds.Width, singleLine)) / 2);
        foreach (string line in ReviewTextLines(text))
        {
            int height = TextRenderer.MeasureText(graphics, string.IsNullOrEmpty(line) ? " " : line,
                font, new Size(bounds.Width, int.MaxValue), ReviewTextFlags(singleLine)).Height;
            TextRenderer.DrawText(graphics, line, font, new Rectangle(bounds.Left, y, bounds.Width, height), ink, flags);
            y += height;
        }
    }

    private static void FitReadableReviewRow(DataGridView grid, DataGridViewRow row)
    {
        int Px(int n) => (int)Math.Ceiling(n * grid.DeviceDpi / 96.0);
        using var graphics = grid.CreateGraphics();
        int height = Px(56);
        foreach (DataGridViewCell cell in row.Cells)
        {
            if (!cell.Visible) continue;
            height = Math.Max(height, ReviewTextHeight(graphics, Convert.ToString(cell.Value) ?? "", grid.Font,
                Math.Max(1, cell.OwningColumn!.Width - Px(20)), cell.OwningColumn.Name == "Vong") + Px(14));
        }
        row.MinimumHeight = Px(56);
        row.Height = height;
    }
}
