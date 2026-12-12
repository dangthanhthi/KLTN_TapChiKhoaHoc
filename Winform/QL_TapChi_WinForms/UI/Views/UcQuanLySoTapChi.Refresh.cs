using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLySoTapChi
{
    private bool _refreshingIssueSource;
    private readonly WorkspaceListRead _issueReads = new();
    private bool _applyingIssueDelta;
    private bool IssueActorCurrent => _issueSourceGeneration == JournalApiClient.CurrentSessionGeneration
        && _issueSourceRole == AuthService.CurrentWorkRole && _issueSourceActor == AuthService.CurrentUser?.MaNguoiDung;
    public Task RefreshFromServerAsync() => IsDisposed || !Visible || !Enabled || !IssueActorCurrent || _deleteIssueInProgress
        ? Task.CompletedTask : _issueReads.RunAsync(false, RefreshIssueSourceAsync);

    private async Task<bool> RefreshIssueSourceAsync()
    {
        if (_isLoadingIssues || IsDisposed || !IssueActorCurrent || _deleteIssueInProgress) return false;
        using var freshRead = JournalApiClient.FreshCollectionReads();
        _refreshingIssueSource = true;
        int version = ++_loadVersion;
        long revision = JournalApiClient.CurrentDataRevision;
        var pin = new NguoiDungService.SelfProfilePin();
        try
        {
            var data = await Task.Run(ReadIssueData);
            if (IsDisposed || !pin.IsCurrent || _isLoadingIssues || _deleteIssueInProgress || version != _loadVersion
                || revision != JournalApiClient.CurrentDataRevision) return false;
            _issueDataRevision = revision;
            _issueLoadError = null;
            if (WorkspaceListRead.Signature(new { Issues = _allIssuesCache, Articles = _articlesCache,
                    Work = _articlesCache.Select(a => a.WorkflowState?.Signature), IssueWork = _allIssuesCache.Select(i => i.WorkflowState?.Signature) })
                == WorkspaceListRead.Signature(new { data.Issues, data.Articles,
                    Work = data.Articles.Select(a => a.WorkflowState?.Signature), IssueWork = data.Issues.Select(i => i.WorkflowState?.Signature) }))
            {
                var fresh = data.Articles.ToDictionary(a => a.MaBaiBao);
                foreach (var article in _articlesCache)
                    if (fresh.TryGetValue(article.MaBaiBao, out var current))
                        WorkflowListService.RenewVerification(article.WorkflowState, current.WorkflowState);
                UpdateIssueNotice(); UpdateControlsStateForCurrentRow(); return true;
            }
            var issues = new GridReadState(dgvIssues, r => (r.Tag as SoTapChi)?.MaSoTapChi);
            var articles = new GridReadState(dgvArticlesInIssue, r => (r.Tag as BaiBao)?.MaBaiBao);
            _restoreIssueId = (dgvIssues.CurrentRow?.Tag as SoTapChi)?.MaSoTapChi;
            _restoreIssueArticleId = (dgvArticlesInIssue.CurrentRow?.Tag as BaiBao)?.MaBaiBao;
            _allIssuesCache = data.Issues; _articlesCache = data.Articles; _issueLoadError = null;
            _applyingIssueDelta = true;
            try { PopulateFilterDropdowns(); UpdateTabCounts(); PopulateIssuesGrid(); issues.Restore(); }
            finally { _applyingIssueDelta = false; }
            DgvIssues_SelectionChanged(null, EventArgs.Empty); articles.Restore();
            UpdateControlsStateForCurrentRow();
            return true;
        }
        catch (Exception)
        {
            if (!IsDisposed && pin.IsCurrent && version == _loadVersion)
            {
                _issueLoadError = LanguageService.CurrentLanguage == "en" ? "Unable to update issues. Please retry." : "Chưa cập nhật được số tạp chí. Vui lòng thử lại.";
                UpdateIssueNotice(); UpdateControlsStateForCurrentRow();
            }
        }
        finally { if (version == _loadVersion) _refreshingIssueSource = false; }
        return false;
    }
}
