namespace QL_TapChi_WinForms.UI.Styles;

/// <summary>
/// Smooth scrolling for long workflow dialogs. Panels are double-buffered and repainted as a whole after each
/// scroll step (no torn or half-drawn rows), and read-only note boxes grow to fit their text so the mouse wheel
/// scrolls the page instead of a two-line box inside it. Only runtime properties change; the Designer layout stays.
/// </summary>
internal static class ScrollSmoothing
{
    public static void Attach(params ScrollableControl?[] panels)
    {
        foreach (var panel in panels)
        {
            if (panel == null || panel.IsDisposed) continue;
            EnableDoubleBuffer(panel);
            panel.Scroll += (_, _) => panel.Invalidate(true);
            panel.MouseWheel += (_, _) => panel.Invalidate(true);
            foreach (var child in Descendants(panel))
            {
                if (child is Panel or TableLayoutPanel or FlowLayoutPanel) EnableDoubleBuffer(child);
                if (child is TextBox { Multiline: true, ReadOnly: true } box) FitReadOnlyBox(panel, box);
            }
        }
    }

    private static void FitReadOnlyBox(ScrollableControl page, TextBox box)
    {
        int minimum = box.Height;
        bool fitting = false;
        void Fit()
        {
            if (fitting || box.IsDisposed || box.ClientSize.Width <= 0) return;
            fitting = true;
            try
            {
                var text = string.IsNullOrEmpty(box.Text) ? " " : box.Text;
                var size = TextRenderer.MeasureText(text, box.Font, new Size(Math.Max(20, box.ClientSize.Width - 6), int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
                int height = Math.Max(minimum, size.Height + (box.Height - box.ClientSize.Height) + 10);
                box.ScrollBars = ScrollBars.None;
                if (Math.Abs(box.Height - height) > 1) box.Height = height;
            }
            finally { fitting = false; }
        }
        box.TextChanged += (_, _) => Fit();
        box.SizeChanged += (_, _) => Fit();
        box.FontChanged += (_, _) => Fit();
        // The box itself no longer scrolls; pass the wheel to the page.
        box.MouseWheel += (_, e) =>
        {
            int y = Math.Max(0, -page.AutoScrollPosition.Y - e.Delta);
            page.AutoScrollPosition = new Point(-page.AutoScrollPosition.X, y);
            page.Invalidate(true);
        };
        Fit();
    }

    private static IEnumerable<Control> Descendants(Control parent)
    {
        foreach (Control child in parent.Controls)
        {
            yield return child;
            foreach (var nested in Descendants(child)) yield return nested;
        }
    }

    private static void EnableDoubleBuffer(Control control) =>
        typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
            ?.SetValue(control, true);
}
