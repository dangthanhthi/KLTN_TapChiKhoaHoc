using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Styles;

// Each grid owns a bounded cache. Text, font, available width and DPI all affect wrapping.
// No controls or business records are retained after the owning grid is collected.
internal static class WorkspaceTextMetrics
{
    private readonly record struct Key(string Text, string FontName, float Points, FontStyle Style,
        GraphicsUnit Unit, int Dpi, Size Bounds, TextFormatFlags Flags);
    private static readonly ConditionalWeakTable<Control, Dictionary<Key, Size>> Caches = new();
    internal static Size Measure(Control owner, string text, Font font, Size bounds, TextFormatFlags flags)
    {
        var cache = Caches.GetOrCreateValue(owner);
        var key = new Key(text, font.Name, font.Size, font.Style, font.Unit, owner.DeviceDpi, bounds, flags);
        if (cache.TryGetValue(key, out var size)) return size;
        size = TextRenderer.MeasureText(text, font, bounds, flags);
        if (cache.Count >= 4096) cache.Clear();
        cache[key] = size;
        return size;
    }
}
