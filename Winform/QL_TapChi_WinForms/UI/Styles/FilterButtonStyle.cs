using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class FilterButtonStyle
{
    internal static void ApplyToggle(Button button,bool expanded)
    {
        bool en=QL_TapChi_WinForms.Services.LanguageService.CurrentLanguage=="en";
        button.Text=expanded?(en?"Clear":"Bỏ lọc"):(en?"Filters":"Bộ lọc");
        Apply(button);
        button.ForeColor=ButtonPalette.Primary;
    }
    internal static void Apply(Button button)
    {
        button.BackColor=Color.White;button.ForeColor=ButtonPalette.Primary;
        button.Font=UITheme.FontBodyBold;button.FlatStyle=FlatStyle.Flat;
        button.FlatAppearance.BorderSize=1;button.FlatAppearance.BorderColor=Color.FromArgb(203,213,225);
        button.FlatAppearance.MouseOverBackColor=Color.FromArgb(243,248,253);
        button.FlatAppearance.MouseDownBackColor=Color.FromArgb(226,232,240);
        if(button is ModernButton modern)
        {
            modern.UseConfiguredColors=true;modern.NormalColor=Color.White;
            modern.HoverColor=Color.FromArgb(243,248,253);modern.PressedColor=Color.FromArgb(226,232,240);
            modern.BorderColor=Color.FromArgb(203,213,225);
        }
        if(button is ActionButton action)action.UseConfiguredColors=true;
        button.Invalidate();
    }
}
