using System.Runtime.CompilerServices;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class WorkflowAccentColors
{
    private static readonly ConditionalWeakTable<Label, object> Applied = new();

    internal static void Apply(Label label)
    {
        if (Applied.TryGetValue(label, out _)) return;
        Applied.Add(label, new object());
        bool updating = false;
        void Fit()
        {
            if (updating || label.IsDisposed) return;
            updating = true;
            try
            {
                var color = label.ForeColor;
                float hue = color.GetHue();
                bool violet = hue >= 240 && hue <= 330 && color.GetSaturation() > .25F;
                bool brown = hue >= 20 && hue <= 65 && color.GetSaturation() > .35F && color.GetBrightness() < .8F;
                if ((violet || brown) && !AttentionPresentation.HasAttention(label.Text))
                {
                    label.ForeColor = ButtonPalette.Primary;
                    if (label.BackColor.A > 0 && label.BackColor != Color.White && label.BackColor != SystemColors.Control)
                        label.BackColor = Color.FromArgb(224, 242, 254);
                }
                if (label.BackColor == Color.FromArgb(238, 242, 255))
                    label.BackColor = Color.FromArgb(224, 242, 254);
            }
            finally { updating = false; }
        }
        label.ForeColorChanged += (_, _) => Fit();
        label.BackColorChanged += (_, _) => Fit();
        Fit();
    }
}
