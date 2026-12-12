using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Styles;

internal static class ArticleListStatus
{
    internal static string Key(BaiBao article) => (IntakeListService.GetGroupForStatus(article.TrangThai) != null || article.TrangThai == "Mới nộp")
        && article.ScreeningStage is "PendingEic" or "HeldForVerification" or "PendingAuthor"
            ? "screening:" + article.ScreeningStage : article.TrangThai;

    internal static string Caption(string key) => key switch
    {
        "screening:PendingEic" => LanguageService.CurrentLanguage == "en" ? "Awaiting Editor-in-Chief approval" : "Chờ Tổng biên tập duyệt",
        "screening:HeldForVerification" => LanguageService.CurrentLanguage == "en" ? "Held for verification" : "Tạm dừng xác minh",
        "screening:PendingAuthor" => LanguageService.CurrentLanguage == "en" ? "Awaiting author supplement" : "Chờ tác giả bổ sung",
        _ => LanguageService.TranslateStatus(key)
    };

    internal static string Display(BaiBao article) => Caption(Key(article));
}
