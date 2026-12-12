using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Styles;

/// <summary>Text-sized layout for the older editorial dialogs. No workflow or access logic.</summary>
internal static class EditorialDialogLayout
{
    internal static int Px(Control control, int value) => (int)Math.Round(value * control.DeviceDpi / 96f);

    internal static int Wrap(Label label, int width)
    {
        label.MaximumSize = Size.Empty;
        label.AutoSize = false;
        label.AutoEllipsis = false;
        label.UseMnemonic = false;
        label.Width = Math.Max(1, width);
        int border = label.BorderStyle == BorderStyle.None ? 0 : 2;
        label.Height = TextRenderer.MeasureText(label.Text.Length == 0 ? "Ag" : label.Text,
            label.Font, new Size(Math.Max(1, label.Width - label.Padding.Horizontal - border), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height
            + label.Padding.Vertical + border + Px(label, 4);
        return label.Height;
    }

    internal static void Header(Panel panel, Label title, Label subtitle)
    {
        int edge = Px(panel, 24), gap = Px(panel, 4);
        title.Location = new Point(edge, Px(panel, 14));
        Wrap(title, panel.ClientSize.Width - edge * 2);
        subtitle.Location = new Point(edge, title.Bottom + gap);
        Wrap(subtitle, panel.ClientSize.Width - edge * 2);
        panel.Height = (!string.IsNullOrWhiteSpace(subtitle.Text) ? subtitle.Bottom : title.Bottom) + Px(panel, 12);
    }

    internal static void ArticleCard(Panel panel, params Label?[] labels)
    {
        int edge = Px(panel, 14), top = Px(panel, 10);
        foreach (var label in labels)
        {
            if (label == null) continue;
            label.Dock = DockStyle.None;
            label.Location = new Point(edge, top);
            Wrap(label, panel.ClientSize.Width - edge * 2);
            top = label.Bottom + Px(panel, 5);
        }
        panel.Height = top + Px(panel, 5);
    }

    internal static void Watch(Form form, Action arrange, int minimumWidth, int minimumHeight,
        params Control[] textControls)
    {
        bool running = false;
        void Arrange()
        {
            if (running || form.IsDisposed || form.Disposing) return;
            running = true;
            try { arrange(); }
            finally { running = false; }
        }
        foreach (var control in textControls) control.TextChanged += (_, _) => Arrange();
        form.Resize += (_, _) => Arrange();
        form.Load += (_, _) =>
        {
            RefreshActionPresentation.Apply(form);
            ReadableTabs.Apply(form);
            var area = Screen.FromControl(form.Owner ?? form).WorkingArea;
            int margin = Px(form, 16);
            int width = Math.Min(Px(form, minimumWidth), area.Width - margin * 2);
            int height = Math.Min(Px(form, minimumHeight), area.Height - margin * 2);
            form.Size = new Size(Math.Min(area.Width - margin * 2, Math.Max(form.Width, width)),
                Math.Min(area.Height - margin * 2, Math.Max(form.Height, height)));
            Arrange();
            form.Location = new Point(Math.Max(area.Left + margin, area.Left + (area.Width - form.Width) / 2),
                Math.Max(area.Top + margin, area.Top + (area.Height - form.Height) / 2));
        };
        form.DpiChanged += (_, _) => Arrange();
    }
}
