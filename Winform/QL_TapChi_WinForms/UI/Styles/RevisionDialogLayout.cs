namespace QL_TapChi_WinForms.UI.Styles;

internal static class RevisionDialogLayout
{
    internal static void Configure(Form form, int width, int height)
    {
        var labels = Descendants(form).OfType<Label>().ToArray();
        void Arrange()
        {
            foreach (Control footer in form.Controls.Cast<Control>().Where(c => c.Dock == DockStyle.Bottom))
            {
                var buttons = Descendants(footer).OfType<Button>().ToArray();
                if (buttons.Length > 0) footer.Height = buttons.Max(b => Math.Max(EditorialDialogLayout.Px(form, 48),
                    TextRenderer.MeasureText("Ag", b.Font).Height + b.Padding.Vertical + EditorialDialogLayout.Px(form, 20)) + b.Margin.Vertical)
                    + footer.Padding.Vertical + EditorialDialogLayout.Px(form, 4);
            }
            foreach (var flow in Descendants(form).OfType<FlowLayoutPanel>().Where(p => p.Dock == DockStyle.Right))
            {
                flow.WrapContents = false;
                flow.AutoSize = false;
                flow.Width = flow.Padding.Horizontal + flow.Controls.Cast<Control>()
                    .Sum(c => c.GetPreferredSize(Size.Empty).Width + c.Margin.Horizontal);
            }
            foreach (var label in labels)
            {
                if (label.Parent == null) continue;
                int available = label.Parent.ClientSize.Width - label.Parent.Padding.Horizontal - label.Margin.Horizontal;
                if (label.Parent is TableLayoutPanel table)
                {
                    int col = table.GetColumn(label);
                    int[] columns = table.GetColumnWidths();
                    if (col >= 0 && col < columns.Length) available = columns[col] - label.Margin.Horizontal;
                    label.AutoSize = true;
                }
                label.UseMnemonic = false;
                label.MaximumSize = new Size(Math.Max(80, available), 0);
            }
        }
        EditorialDialogLayout.Watch(form, Arrange, width, height, labels);
        Arrange();
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }
}
