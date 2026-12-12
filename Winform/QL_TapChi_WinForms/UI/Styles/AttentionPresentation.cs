namespace QL_TapChi_WinForms.UI.Styles;

internal static class AttentionPresentation
{
    internal static readonly Color Gold=Color.FromArgb(202,138,4);
    internal static readonly Color Red=Color.FromArgb(185,28,28);
    internal static bool IsOverdue(string value) => value.Contains("Quá hạn", StringComparison.OrdinalIgnoreCase)
        || value.Contains("Overdue", StringComparison.OrdinalIgnoreCase)
        || value.Contains("Expired", StringComparison.OrdinalIgnoreCase)
        || value.Contains("Hết hạn", StringComparison.OrdinalIgnoreCase);
    internal static bool HasAttention(string value)=>value.StartsWith("Chờ ",StringComparison.OrdinalIgnoreCase)
        ||value.Contains("Quá hạn",StringComparison.OrdinalIgnoreCase)||value.Contains("Sắp đến hạn",StringComparison.OrdinalIgnoreCase)
        ||value.Contains("Overdue",StringComparison.OrdinalIgnoreCase)||value.Contains("Awaiting",StringComparison.OrdinalIgnoreCase)
        ||value.Contains("Pending approval",StringComparison.OrdinalIgnoreCase);
    internal static void Apply(Label label)
    {
        string value=label.Text;
        label.ForeColor=IsOverdue(value)?Red:UITheme.TextPrimary;
        label.BackColor=Color.Transparent;
    }
}
