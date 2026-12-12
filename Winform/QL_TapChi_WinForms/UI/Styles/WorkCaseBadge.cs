namespace QL_TapChi_WinForms.UI.Styles;

internal enum WorkCaseTone { Neutral, Warning, Danger, Ready }

internal static class WorkCaseBadge
{
    internal static int Height(Control owner) => TextRenderer.MeasureText("Ag", UITheme.FontBody).Height
        + (int)Math.Ceiling(8 * owner.DeviceDpi / 96.0);

    internal static void Draw(Graphics graphics, Rectangle bounds, string text, WorkCaseTone tone)
    {
        if (bounds.Width < 4 || bounds.Height < 4 || string.IsNullOrEmpty(text)) return;
        Color ink = tone == WorkCaseTone.Danger && AttentionPresentation.IsOverdue(text)
            ? AttentionPresentation.Red : UITheme.TextPrimary;
        var textRect = Rectangle.Inflate(bounds, -4, 0);
        var size = TextRenderer.MeasureText(graphics, text, UITheme.FontBody,
            new Size(Math.Max(1, textRect.Width), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        int top = textRect.Top + Math.Max(0, (textRect.Height - size.Height) / 2);
        var drawRect = new Rectangle(textRect.Left, top, textRect.Width, Math.Min(textRect.Height, size.Height));
        TextRenderer.DrawText(graphics, text, UITheme.FontBody, drawRect, ink,
            TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
    }
}
