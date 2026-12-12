using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _openingListWork;
    private async Task OpenSelectedListWorkAsync()
    {
        if (_openingListWork || !UsableReviewSource || dgvArticles.CurrentRow?.Tag is not ReviewWorkspaceArticle article) return;
        _openingListWork = true;
        try
        {
            if (await WorkflowListNavigation.OpenAsync(this, article.ArticleId, article.Work, LoadData)) return;
            if (UsableReviewSource && dgvArticles.CurrentRow?.Tag is ReviewWorkspaceArticle current && current.ArticleId == article.ArticleId)
                OpenDefaultSelectedReviewArticle(useWorkflow: false);
        }
        finally { _openingListWork = false; }
    }
}
