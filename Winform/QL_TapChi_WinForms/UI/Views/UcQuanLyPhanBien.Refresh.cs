using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _refreshingReviewSource;
    private readonly WorkspaceListRead _reviewReads = new();
    public Task RefreshFromServerAsync() => IsDisposed || !Visible || !Enabled || _snapshot == null
        ? Task.CompletedTask : _reviewReads.RunAsync(false, RefreshReviewSourceAsync);

    private async Task<bool> RefreshReviewSourceAsync()
    {
        if (_isLoading || IsDisposed || _snapshot == null) return false;
        using var freshRead = JournalApiClient.FreshCollectionReads();
        _refreshingReviewSource = true;
        long generation = Interlocked.Increment(ref _loadGeneration), revision = JournalApiClient.CurrentDataRevision;
        var pin = new NguoiDungService.SelfProfilePin();
        try
        {
            var result = await Task.Run(ReviewWorkspaceService.Read);
            if (IsDisposed || _isLoading || generation != _loadGeneration
                || revision != JournalApiClient.CurrentDataRevision || !pin.IsCurrent) return false;
            if (!result.Success || result.Snapshot == null) { _loadError = result.Error; UpdateReviewFilterCounts(); UpdateActionsState(); return false; }
            if (!ReviewWorkspaceService.IsCurrent(result.Snapshot)) return false;
            bool changed = WorkspaceListRead.Signature(_snapshot) != WorkspaceListRead.Signature(result.Snapshot);
            _loadError = null;
            _reviewDataRevision = revision;
            if (!changed)
            {
                var fresh = result.Snapshot.Articles.ToDictionary(a => a.ArticleId);
                foreach (var article in _snapshot.Articles)
                    if (fresh.TryGetValue(article.ArticleId, out var current))
                        WorkflowListService.RenewVerification(article.Work, current.Work);
                UpdateReviewFilterCounts(); UpdateActionsState(); return true;
            }
            var states = new[] {
                new GridReadState(dgvArticles, r => (r.Tag as ReviewWorkspaceArticle)?.ArticleId),
                new GridReadState(dgvReviewers, r => (r.Tag as ReviewWorkspaceReviewer)?.ReviewerId),
                new GridReadState(dgvReviews, r => (r.Tag as PhanCongPhanBien)?.MaPhanCong)
            };
            ResetReviewActionContext(); _snapshot = result.Snapshot; _reviewDataRevision = revision;
            if (_selectedReviewer != null)
                _selectedReviewer = _snapshot.Reviewers.FirstOrDefault(r => r.ReviewerId == _selectedReviewer.ReviewerId);
            RefreshActiveGrid();
            foreach (var state in states) state.Restore();
            UpdateActionsState();
            return true;
        }
        catch (Exception ex)
        {
            if (!IsDisposed && pin.IsCurrent && generation == _loadGeneration)
            { _loadError = ex.Message; UpdateReviewFilterCounts(); UpdateActionsState(); }
        }
        finally { if (generation == _loadGeneration) _refreshingReviewSource = false; }
        return false;
    }
}
