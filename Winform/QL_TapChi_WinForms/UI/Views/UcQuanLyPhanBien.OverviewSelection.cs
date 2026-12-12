using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _overviewSelectionBound;
    private ReviewWorkspaceSnapshot? _overviewSelectionSource;
    private int? _overviewSelectedArticleId;

    public void SetReviewOverviewSelection(ReviewWorkspaceSnapshot? snapshot, int? articleId)
    {
        _overviewSelectionBound = true;
        _overviewSelectionSource = snapshot;
        _overviewSelectedArticleId = snapshot != null && ReviewWorkspaceService.IsCurrent(snapshot)
            && snapshot.Articles.Any(a => a.ArticleId == articleId) ? articleId : null;
        UpdateMonitoringAction();
    }

    private int? SelectedMonitoringArticleId()
    {
        if (_overviewSelectionBound)
            return _overviewSelectionSource != null && ReviewWorkspaceService.IsCurrent(_overviewSelectionSource)
                ? _overviewSelectedArticleId : null;
        if (_viewMode == ReviewViewMode.ByArticle)
            return UsableReviewSource && dgvArticles.CurrentRow is { Selected: true, Tag: ReviewWorkspaceArticle article }
                ? article.ArticleId : null;
        return dgvReviews.CurrentRow?.Tag is PhanCongPhanBien { MaBaiBao: > 0 } selected ? selected.MaBaiBao : null;
    }
}
