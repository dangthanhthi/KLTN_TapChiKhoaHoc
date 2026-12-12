namespace QL_TapChi_WinForms.Services;

// Presentation only. Keep stored status values and API commands unchanged.
internal static class EditorialUiText
{
    internal static string ReviewStatus(string? status, bool english) => status switch
    {
        "Từ chối phản biện" or "Đã từ chối" or "Review Declined" or "Declined" => english ? "Invitation declined" : "Từ chối lời mời",
        _ => english ? LanguageService.TranslateStatus(status ?? "—") : status ?? "—"
    };
}
