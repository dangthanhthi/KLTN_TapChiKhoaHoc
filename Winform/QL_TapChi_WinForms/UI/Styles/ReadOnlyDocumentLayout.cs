namespace QL_TapChi_WinForms.UI.Styles;

internal static class ReadOnlyDocumentLayout
{
    internal static void Configure(TextBox text)
    {
        if (!text.ReadOnly || !text.Multiline) throw new ArgumentException("Read-only multiline text required.", nameof(text));
        text.ScrollBars = ScrollBars.None;
        text.WordWrap = true;
        text.AutoSize = false;
        bool queued = false;
        void Schedule()
        {
            if (queued || text.IsDisposed || !text.IsHandleCreated) return;
            queued = true;
            text.BeginInvoke((Action)(() =>
            {
                queued = false;
                if (text.IsDisposed) return;
                Fit(text);
            }));
        }
        text.TextChanged += (_, _) => Schedule();
        text.SizeChanged += (_, _) => Schedule();
        text.FontChanged += (_, _) => Schedule();
        text.VisibleChanged += (_, _) => Schedule();
        text.HandleCreated += (_, _) => Schedule();
    }

    private static void Fit(TextBox text)
    {
        if (text.ClientSize.Width < 20) return;
        int width = Math.Max(1, text.ClientSize.Width - 8);
        using var graphics = text.CreateGraphics();
        var flags = TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix;
        int height = TextRenderer.MeasureText(graphics, string.IsNullOrEmpty(text.Text) ? "Ag" : text.Text + "\nAg",
            text.Font, new Size(width, int.MaxValue), flags).Height;
        int minimum = text.Font.Height * 3;
        int chrome = text.Height - text.ClientSize.Height;
        int target = Math.Max(minimum, height + chrome + (int)Math.Round(8 * text.DeviceDpi / 96.0));
        if (text.Height != target) text.Height = target;
    }
}
