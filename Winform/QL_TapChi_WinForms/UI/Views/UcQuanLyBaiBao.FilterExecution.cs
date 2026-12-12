using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    internal static List<BaiBao> FilterArticleQuickList(List<BaiBao> articles,
        IReadOnlyList<PhanCongPhanBien> assignments, WorkspaceSection section, int key)
    {
        if (key == 0) return articles;
        var byArticle = assignments.ToLookup(p => p.MaBaiBao);
        var today = TimeZoneHelper.VietnamToday;
        return articles.Where(article => ArticleWorkCases.Matches(ArticleWorkCases.Evaluate(article, byArticle[article.MaBaiBao], today), key)).ToList();
    }

    internal static bool IsMonitoringArticle(BaiBao article, IReadOnlyList<ArticleWorkCase>? cases)
    {
        if (article == null) return false;
        if (article.TrangThai == "Chờ chỉnh sửa") return true;
        if (cases != null && cases.Any(c => c is ArticleWorkCase.ProposalPending
                                        or ArticleWorkCase.InitialProposalPending
                                        or ArticleWorkCase.RosterPending
                                        or ArticleWorkCase.SupplementalPending
                                        or ArticleWorkCase.WithdrawalPending))
            return true;
        if (cases != null && cases.Any(c => c is ArticleWorkCase.ProofAwaitingAuthor
                                        or ArticleWorkCase.ProofOverdue
                                        or ArticleWorkCase.ProofBlocked))
            return true;
        return false;
    }
}
