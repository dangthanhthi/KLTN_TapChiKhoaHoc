using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

internal static class ArticleRecency
{
    internal static DateTime? Stamp(BaiBao article) => article.HasUpdatedDate && article.NgayCapNhat.Year > 1900
        ? article.NgayCapNhat : article.HasReceivedDate && article.NgayGui.Year > 1900 ? article.NgayGui : null;
}
