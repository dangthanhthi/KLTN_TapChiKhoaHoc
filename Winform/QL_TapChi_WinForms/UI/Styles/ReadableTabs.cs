using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class ReadableTabs
{
    private static readonly ConditionalWeakTable<TabControl, object> Applied = new();
    internal static void Apply(Control root, bool insetPages = true)
    {
        QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(root);
        if (root is TabControl tabs && !Applied.TryGetValue(tabs, out _))
        {
            Applied.Add(tabs, new object());
            tabs.DrawMode = TabDrawMode.OwnerDrawFixed;
            tabs.DrawItem += (_, e) =>
            {
                if (e.Index < 0 || e.Index >= tabs.TabCount) return;
                bool selected = e.Index == tabs.SelectedIndex;
                using var fill = new SolidBrush(selected ? UITheme.Sky100 : Color.White);
                e.Graphics.FillRectangle(fill, e.Bounds);
                var textBounds = Rectangle.Inflate(e.Bounds, -8, -4);
                TextRenderer.DrawText(e.Graphics, tabs.TabPages[e.Index].Text, tabs.Font, textBounds,
                    selected ? ButtonPalette.Primary : UITheme.TextPrimary,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            };
            tabs.SelectedIndexChanged += (_, _) => tabs.Invalidate();
            void Fit()
            {
                if (tabs.IsDisposed) return;
                if (tabs.Font.SizeInPoints != 11F || !tabs.Font.Bold)
                    tabs.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                tabs.SizeMode = TabSizeMode.Normal;
                tabs.Padding = new Point(18, 8);
                // Tab pages keep regular body text; only the navigation captions are bold.
                foreach (TabPage page in tabs.TabPages)
                {
                    page.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
                    int gap = Math.Max(12, (int)Math.Round(12 * tabs.DeviceDpi / 96f));
                    if (insetPages) page.Padding = new Padding(gap);
                }
            }
            tabs.FontChanged += (_, _) => Fit();
            tabs.ControlAdded += (_, _) => Fit();
            tabs.DpiChangedAfterParent += (_, _) => Fit();
            Fit();
        }
        foreach (Control child in root.Controls) Apply(child, insetPages);
    }
}
