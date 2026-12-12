using System.Drawing;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class WorkflowHeaderPresentation
{
    internal static void Badges(Form form, FlowLayoutPanel flow)
    {
        bool arranging = false;
        void Fit()
        {
            if (arranging || form.IsDisposed || flow.IsDisposed) return;
            arranging = true;
            try
            {
                var labels = flow.Controls.OfType<Label>().ToArray();
                foreach (var label in labels)
                {
                    if (label.Font.Name != "Segoe UI" || label.Font.SizeInPoints != 11F || label.Font.Style != FontStyle.Bold)
                        label.Font = UITheme.FontBodyBold;
                }
                int rowHeight = Math.Max(EditorialDialogLayout.Px(form, 32), labels.Select(label =>
                    TextRenderer.MeasureText(label.Text.Length == 0 ? "Ag" : label.Text, label.Font,
                        Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Height + label.Padding.Vertical
                        + EditorialDialogLayout.Px(form, 2)).DefaultIfEmpty(0).Max());
                foreach (var label in labels)
                {
                    AttentionPresentation.Apply(label);
                    label.Dock = DockStyle.None;
                    label.TextAlign = ContentAlignment.MiddleLeft;
                    label.AutoSize = false;
                    label.AutoEllipsis = false;
                    label.UseMnemonic = false;
                    label.TextAlign = ContentAlignment.MiddleLeft;
                    label.MinimumSize = label.MaximumSize = Size.Empty;
                    var size = TextRenderer.MeasureText(label.Text.Length == 0 ? "Ag" : label.Text,
                        label.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                    label.Size = new Size(size.Width + label.Padding.Horizontal + EditorialDialogLayout.Px(form, 6),
                        rowHeight);
                }
            }
            finally { arranging = false; }
        }
        foreach (var label in flow.Controls.OfType<Label>())
        {
            WorkflowAccentColors.Apply(label);
            label.TextChanged += (_, _) => Fit();
            label.FontChanged += (_, _) => Fit();
            label.ForeColorChanged += (_, _) => Fit();
            label.BackColorChanged += (_, _) => Fit();
        }
        flow.Layout += (_, _) => Fit();
        form.Shown += (_, _) => Fit();
        form.DpiChanged += (_, _) => Fit();
        Fit();
    }

    internal static void Reload(Form form, Button reload, Panel? recovery, Func<bool> hasSource)
    {
        RemoveReload(reload);
    }

    internal static void RemoveReload(Button reload)
    {
        // Keep presenter wiring available for initial reads; the UI has no reload action.
        reload.Visible = false;
        reload.TabStop = false;
        reload.VisibleChanged += (_, _) =>
        {
            if (!reload.IsDisposed && reload.Visible) reload.Visible = false;
        };
    }
}
