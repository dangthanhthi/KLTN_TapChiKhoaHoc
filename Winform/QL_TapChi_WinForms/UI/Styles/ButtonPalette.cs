using System.Drawing;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class ButtonPalette
{
    internal static readonly Color Primary = Color.FromArgb(2, 132, 199);
    internal static readonly Color PrimaryHover = Color.FromArgb(3, 105, 161);
    internal static readonly Color PrimaryPressed = Color.FromArgb(7, 89, 133);
    internal static readonly Color Neutral = Color.FromArgb(226, 232, 240);
    internal static readonly Color Ink = Color.Black;

    internal readonly record struct Colors(Color Fill, Color Hover, Color Pressed, Color Ink, Color Border);

    internal static bool IsDismiss(string? text) => (text ?? "").Trim() is
        "Đóng" or "Close" or "Hủy bỏ" or "Huỷ bỏ" or "Hủy" or "Huỷ" or "Cancel" or "Quay lại" or "Back" or "Đóng đối chiếu";

    internal static Colors Resolve(Color source, bool enabled, bool dismiss, bool? choice = null)
    {
        if (!enabled) return new(Color.FromArgb(241,245,249), Color.FromArgb(241,245,249),
            Color.FromArgb(241,245,249), Color.Black, Color.FromArgb(203,213,225));
        if (dismiss) return Secondary();
        if (choice.HasValue) return choice.Value ? new(Primary, PrimaryHover, PrimaryPressed, Color.White, Primary) : Secondary();
        bool red = source.R > source.G * 1.25 && source.R > source.B * 1.2
            || source.R >= 250 && source.G < 250 && source.B >= source.G && source.B < 250;
        if (red) return new(Color.FromArgb(220,38,38), Color.FromArgb(185,28,28),
            Color.FromArgb(153,27,27), Color.White, Color.FromArgb(220,38,38));
        return new(Primary, PrimaryHover, PrimaryPressed, Color.White, Primary);
    }

    internal static Colors Display(Colors source,bool dismiss=false,bool? choice=null)
    {
        if(source.Fill.ToArgb()==Color.FromArgb(241,245,249).ToArgb())return source;
        if(dismiss)return Secondary();
        if(choice==true)return new(Color.FromArgb(224,242,254),Color.FromArgb(211,235,252),Color.FromArgb(196,227,249),Primary,Color.FromArgb(186,220,244));
        var fill=source.Fill;
        if(fill.A>0&&fill.GetSaturation()>.25F)
        {
            float hue=fill.GetHue();
            Color accent=hue<15||hue>345?Color.FromArgb(220,38,38):Primary;
            Color Tint(float amount)=>Color.FromArgb((int)(accent.R+(255-accent.R)*amount),(int)(accent.G+(255-accent.G)*amount),(int)(accent.B+(255-accent.B)*amount));
            return new(Color.White,Tint(.94F),Tint(.87F),accent,Tint(.78F));
        }
        if(source.Ink.GetSaturation()>.25F && source.Ink.GetHue() is >15 and <345)
            return source with { Ink=Primary, Border=Neutral };
        if(fill.ToArgb()==Color.White.ToArgb()&&Math.Max(source.Ink.R,Math.Max(source.Ink.G,source.Ink.B))<100&&choice==null)return source with{Ink=Primary};
        return source;
    }

    internal static void SetChoice(System.Windows.Forms.Button button, bool selected)
    {
        if (button is QL_TapChi_WinForms.UI.Components.ModernButton modern) modern.ChoiceSelected = selected;
        if (button is QL_TapChi_WinForms.UI.Components.ActionButton action) action.ChoiceSelected = selected;
        button.Invalidate();
    }

    private static Colors Secondary() => new(Color.White, Color.FromArgb(248,250,252),
        Color.FromArgb(226,232,240), Ink, Color.FromArgb(203,213,225));
}
