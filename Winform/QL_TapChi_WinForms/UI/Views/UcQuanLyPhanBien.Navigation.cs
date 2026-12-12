using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views;

public enum ReviewArticleFilter
{
    All = 0, WaitingResponse = 1, Reviewing = 2, HasEvaluation = 3, NeedsAttention = 4,
    Overdue = 5, MissingReviewers = 6, ReviewsReady = 7, ConflictingReviews = 8,
    InvitationExpired = 9, NotInvited = 10, Withdrawal = 11, Concerns = 12, Proposal = 13, Unverified = 14
}

public partial class UcQuanLyPhanBien
{
    private string? _reviewNavigationNotice;

    private static readonly Dictionary<string, ReviewArticleFilter> ReviewFilterAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Tất cả"] = ReviewArticleFilter.All, ["Tất cả bài báo"] = ReviewArticleFilter.All,
        ["Chờ phản biện"] = ReviewArticleFilter.WaitingResponse, ["Chờ phản hồi"] = ReviewArticleFilter.WaitingResponse,
        ["Chờ trả lời lời mời"] = ReviewArticleFilter.WaitingResponse, ["Có lời mời chưa trả lời"] = ReviewArticleFilter.WaitingResponse,
        ["Đang phản biện"] = ReviewArticleFilter.Reviewing, ["Đang đánh giá"] = ReviewArticleFilter.Reviewing,
        ["Đồng ý phản biện"] = ReviewArticleFilter.Reviewing, ["Có người đang phản biện"] = ReviewArticleFilter.Reviewing,
        ["Đã đánh giá"] = ReviewArticleFilter.HasEvaluation, ["Hoàn thành"] = ReviewArticleFilter.HasEvaluation,
        ["Có người đã đánh giá"] = ReviewArticleFilter.HasEvaluation,
        ["Có phân công cần xử lý"] = ReviewArticleFilter.NeedsAttention, ["Hàng đợi"] = ReviewArticleFilter.NeedsAttention,
        ["Cạn kiệt hàng đợi"] = ReviewArticleFilter.NeedsAttention, ["Bổ sung phản biện"] = ReviewArticleFilter.NeedsAttention,
        ["Quá hạn"] = ReviewArticleFilter.Overdue, ["Đã quá hạn"] = ReviewArticleFilter.Overdue,
        ["Có phản biện quá hạn"] = ReviewArticleFilter.Overdue, ["Có phân công quá hạn"] = ReviewArticleFilter.Overdue,
        ["Thiếu phản biện"] = ReviewArticleFilter.MissingReviewers, ["Chưa đủ 2 phản biện"] = ReviewArticleFilter.MissingReviewers,
        ["Chưa giao đủ 2 phản biện"] = ReviewArticleFilter.MissingReviewers,
        ["Đủ phiếu"] = ReviewArticleFilter.ReviewsReady, ["Đủ phiếu chờ tổng hợp"] = ReviewArticleFilter.ReviewsReady,
        ["Đã đủ 2/2 phiếu"] = ReviewArticleFilter.ReviewsReady, ["Đánh giá trái chiều"] = ReviewArticleFilter.ConflictingReviews,
        ["Phản biện bất đồng"] = ReviewArticleFilter.ConflictingReviews,
        ["Lời mời quá hạn"] = ReviewArticleFilter.InvitationExpired, ["Chưa mời"] = ReviewArticleFilter.NotInvited,
        ["Chưa mời phản biện"] = ReviewArticleFilter.NotInvited,
        ["All manuscripts"] = ReviewArticleFilter.All, ["Has unanswered invitations"] = ReviewArticleFilter.WaitingResponse,
        ["Has reviewers working"] = ReviewArticleFilter.Reviewing, ["Has completed review assignments"] = ReviewArticleFilter.HasEvaluation,
        ["Has assignments needing attention"] = ReviewArticleFilter.NeedsAttention, ["Has overdue assignments"] = ReviewArticleFilter.Overdue,
        ["Missing reviewers"] = ReviewArticleFilter.MissingReviewers, ["Reviews ready to summarize"] = ReviewArticleFilter.ReviewsReady,
        ["Conflicting reviews"] = ReviewArticleFilter.ConflictingReviews, ["Invitation expired"] = ReviewArticleFilter.InvitationExpired,
        ["Not yet invited"] = ReviewArticleFilter.NotInvited,
        ["Có yêu cầu rút bài"] = ReviewArticleFilter.Withdrawal, ["Withdrawal requests"] = ReviewArticleFilter.Withdrawal,
        ["Có phản ánh đang xử lý"] = ReviewArticleFilter.Concerns, ["Open concerns"] = ReviewArticleFilter.Concerns,
        ["Có tờ trình hoặc phản biện bổ sung"] = ReviewArticleFilter.Proposal, ["Post-review dossier"] = ReviewArticleFilter.Proposal,
        ["Chưa xác minh việc cần xử lý"] = ReviewArticleFilter.Unverified, ["Actions not verified"] = ReviewArticleFilter.Unverified
    };

    internal static bool TryResolveReviewFilter(string? value, out ReviewArticleFilter filter)
    {
        filter = ReviewArticleFilter.All;
        if (string.IsNullOrWhiteSpace(value)) return true;
        string key = value.Trim();
        if (ReviewFilterAliases.TryGetValue(key, out filter)) return true;
        return !int.TryParse(key, out _) && Enum.TryParse(key, true, out filter) && Enum.IsDefined(filter);
    }

    public void SetArticleFilter(ReviewArticleFilter filter)
    {
        if (!Enum.IsDefined(filter)) throw new ArgumentOutOfRangeException(nameof(filter));
        SetViewMode(ReviewViewMode.ByArticle);
        ResetFilters();
        _reviewFiltersExpanded = filter != ReviewArticleFilter.All;
        cboStatus.SelectedIndex = Math.Clamp(ReviewFilterIndex((int)filter), 0, Math.Max(0, cboStatus.Items.Count - 1));
        RefreshActiveGrid();
    }

    private void ApplyHighlightInternal(int? assignmentId, int articleId, bool openScoreDialog)
    {
        if (!UsableReviewSource) return;
        var reviewer = assignmentId is > 0 ? _snapshot.Reviewers.FirstOrDefault(r => r.Assignments.Any(p =>
            p.AssignmentId == assignmentId && (articleId <= 0 || p.ArticleId == articleId))) : null;
        bool exists = assignmentId is > 0 ? reviewer != null : articleId > 0 && _snapshot.Articles.Any(a => a.ArticleId == articleId);
        if (!exists)
        {
            ClearReviewNavigationSelection();
            _reviewNavigationNotice = LanguageService.CurrentLanguage == "en"
                ? "The requested dossier is no longer in your accessible list. Reload to check again."
                : "Hồ sơ cần mở không còn trong danh sách được phép xem. Tải lại để kiểm tra.";
            _pendingHighlight = (assignmentId, articleId, openScoreDialog);
            _pendingHighlightSession = JournalApiClient.CurrentSessionGeneration;
            UpdateReviewFilterCounts();
            return;
        }

        if (reviewer != null) _selectedReviewer = reviewer;
        SetViewMode(reviewer != null ? ReviewViewMode.ReviewerDetail : ReviewViewMode.ByArticle);
        _restoringReviewFilters = true;
        try
        {
            _searchText = ""; txtSearch.Text = "";
            _statusFilterIndex = 0; cboStatus.SelectedIndex = 0;
            _deadlineFilter = DeadlineFilterMode.All;
            _includeClosed = true; chkIncludeClosed.Checked = true;
            _reviewNavigationNotice = null; _pendingHighlight = null;
        }
        finally { _restoringReviewFilters = false; }
        UpdateDeadlineFilterStyles();
        ClearReviewNavigationSelection();
        RefreshActiveGrid();
        var grid = reviewer != null ? dgvReviews : dgvArticles;
        var row = grid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => reviewer != null
            ? r.Tag is PhanCongPhanBien p && p.MaPhanCong == assignmentId
            : r.Tag is ReviewWorkspaceArticle a && a.ArticleId == articleId);
        if (row == null) return;
        grid.ClearSelection(); grid.CurrentCell = row.Cells.Cast<DataGridViewCell>().First(c => c.Visible); row.Selected = true;
        grid.FirstDisplayedScrollingRowIndex = Math.Max(0, row.Index - 2);
        int targetArticle = row.Tag is PhanCongPhanBien selected ? selected.MaBaiBao : ((ReviewWorkspaceArticle)row.Tag!).ArticleId;
        SetReviewOverviewSelection(_snapshot, targetArticle);
        UpdateActionsState();
        if (reviewer != null && openScoreDialog && assignmentId is > 0) _ = OpenSelectedEvaluationWhenReadyAsync(assignmentId.Value);
    }

    private void ClearReviewNavigationSelection()
    {
        foreach (var grid in new[] { dgvArticles, dgvReviewers, dgvReviews }) { grid.ClearSelection(); grid.CurrentCell = null; }
        _refreshArticleId = _refreshReviewerId = _refreshAssignmentId = null;
        SetReviewOverviewSelection(_snapshot, null);
        UpdateActionsState();
    }
}
