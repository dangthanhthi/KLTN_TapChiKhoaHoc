using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLySoTapChi
{
    private bool _openingIssueArticleWork;
    private async Task OpenSelectedIssueArticleWorkAsync()
    {
        if (_openingIssueArticleWork || !CanUseSelectedIssueArticle()
            || dgvArticlesInIssue.CurrentRow?.Tag is not BaiBao article) return;
        _openingIssueArticleWork = true;
        try
        {
            if (await WorkflowListNavigation.OpenAsync(this, article.MaBaiBao, article.WorkflowState, LoadIssues)) return;
            if (!CanUseSelectedIssueArticle() || dgvArticlesInIssue.CurrentRow?.Tag is not BaiBao current
                || current.MaBaiBao != article.MaBaiBao) return;
            if (WorkflowListService.IsCurrent(article.WorkflowState)
                && article.WorkflowState!.Cases.Any(c => c is WorkflowListCase.DoiPending or WorkflowListCase.DoiFailed or WorkflowListCase.PagesNeedChecking)
                && AuthService.CurrentWorkRole == JournalWorkRole.Editor && _btnPreparation.Enabled)
                await OpenIssuePreparationAsync(article.MaSoTapChi!.Value, article.MaBaiBao);
            else BtnArticleDetail_Click(this, EventArgs.Empty);
        }
        finally { _openingIssueArticleWork = false; }
    }
}
