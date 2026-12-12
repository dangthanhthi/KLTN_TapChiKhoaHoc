using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private const int AwaitingInvitationFilter = 10;
    private int ReviewFilterKey(int index) => _viewMode == ReviewViewMode.ByArticle && index >= 11 ? index + 2 : index;
    private int ReviewFilterIndex(int key) => _viewMode != ReviewViewMode.ByArticle ? key : key is 11 or 12 or >= 14 ? 0 : key == 13 ? 11 : key;
    private ToolTip? _quickReviewFilterTip;
    private ContextMenuStrip? _otherReviewFiltersMenu;
    private void ShowOtherReviewFilters()
    {
        if (!UsableReviewSource || _viewMode != ReviewViewMode.ByArticle) return;
        var menu = _otherReviewFiltersMenu ??= new ContextMenuStrip(components ??= new System.ComponentModel.Container());
        foreach (var previous in menu.Items.Cast<ToolStripItem>().ToArray()) previous.Dispose();
        menu.Items.Clear();
        var quickKeys = QuickReviewChoices().Select(c => c.Key).ToHashSet();
        foreach (var choice in cboStatus.Items.OfType<ReviewFilterChoice>().Where(c => !quickKeys.Contains(c.Key)))
        {
            var item = new ToolStripMenuItem(choice.ToString()) { Checked = choice.Key == _statusFilterIndex };
            item.Click += (_, _) => SelectQuickReviewFilter(choice.Key);
            menu.Items.Add(item);
        }
        menu.Show(btnQuickReviewMore, new Point(0, btnQuickReviewMore.Height));
    }
    private sealed record ReviewFilterChoice(int Key, string Caption, int? Count)
    {
        public override string ToString() => $"{Caption} ({(Count.HasValue ? Count.Value.ToString() : "—")})";
    }

    private (ModernButton Button, int Key, string Vi, string En)[] QuickReviewChoices() =>
    [
        (btnQuickReviewAll, 0, "Tất cả", "All"),
        (_awaitingInvitationsButton, AwaitingInvitationFilter, "Chưa mời", "Not invited"),
        (btnQuickReviewOverdue, 5, "Quá hạn", "Overdue"),
        (btnQuickReviewMissing, 6, "Thiếu phản biện", "Missing reviewers"),
        (btnQuickReviewReady, 7, "Đủ phiếu", "Reviews ready")
    ];

    private IEnumerable<ReviewWorkspaceArticle> ReviewArticleScope()
    {
        if (!UsableReviewSource) return [];
        string keyword = _searchText.Trim();
        return _snapshot.Articles.Select(ProjectScopedArticle).Where(a => (_includeClosed || IsCurrentReviewArticle(a))
            && (keyword.Length == 0 || a.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                || a.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase))
            && (_deadlineFilter != DeadlineFilterMode.Upcoming
                || ReviewScopedAssignments(a, false).Any(p => p.IsDueSoon))
            && (_deadlineFilter != DeadlineFilterMode.Overdue || EvaluateReviewCases(a).Any(IsOverdueReviewCase)));
    }

    private static bool MatchesReviewArticle(ReviewWorkspaceArticle article, int key, IReadOnlyList<ArticleWorkCase> cases) => key switch
    {
        1 => article.WaitingResponses > 0,
        2 => article.Reviewing > 0,
        3 => article.CompletedStates > 0,
        4 => article.QueueAttention,
        5 => cases.Any(IsOverdueReviewCase),
        6 => cases.Contains(ArticleWorkCase.MissingReviewers),
        7 => cases.Contains(ArticleWorkCase.ReviewsReady),
        8 => cases.Contains(ArticleWorkCase.ConflictingReviews),
        9 => cases.Contains(ArticleWorkCase.InvitationExpired),
        AwaitingInvitationFilter => article.AwaitingInvitation,
        11 => ArticleWorkCases.Matches(cases, 2000),
        12 => ArticleWorkCases.Matches(cases, 2001),
        13 => cases.Any(c => (int)c is >= 190 and <= 198),
        14 => cases.Contains(ArticleWorkCase.Unverified),
        _ => true
    };

    private IEnumerable<ReviewWorkspaceReviewer> ReviewReviewerScope()
    {
        if (!UsableReviewSource) return [];
        var assignments = AllReviewScopeAssignments();
        string keyword = _searchText.Trim();
        return _snapshot.Reviewers.Select(r => ProjectScopedReviewer(r, assignments))
            .Where(r => r.Assignments.Count > 0
                && (keyword.Length == 0 || r.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                    || r.Affiliation.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                && (_deadlineFilter != DeadlineFilterMode.Upcoming || r.Assignments.Any(p => p.IsDueSoon))
                && (_deadlineFilter != DeadlineFilterMode.Overdue || r.Assignments.Any(p => p.IsOverdue)));
    }

    private static bool MatchesReviewReviewer(ReviewWorkspaceReviewer reviewer, int key) => key switch
    {
        1 => reviewer.ReviewingArticles > 0,
        2 => reviewer.WaitingResponses > 0,
        3 => reviewer.ReserveAssignments > 0,
        4 => reviewer.OverdueAssignments > 0,
        _ => true
    };

    private IEnumerable<ReviewWorkspaceAssignment> ReviewAssignmentScope()
    {
        if (!UsableReviewSource || _selectedReviewer == null) return [];
        var reviewer = _snapshot.Reviewers.FirstOrDefault(r => r.ReviewerId == _selectedReviewer.ReviewerId);
        if (reviewer == null) return [];
        string keyword = _searchText.Trim();
        var closedIds = _snapshot.Articles.Where(a => a.IsClosed).Select(a => a.ArticleId).ToHashSet();
        var matchingIds = _snapshot.Articles.Where(a => a.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
            || a.Title.Contains(keyword, StringComparison.OrdinalIgnoreCase)).Select(a => a.ArticleId).ToHashSet();
        return AllReviewScopeAssignments().Where(p => p.ReviewerId == reviewer.ReviewerId && (_includeClosed || !closedIds.Contains(p.ArticleId))
            && (keyword.Length == 0 || matchingIds.Contains(p.ArticleId) || p.Round.ToString() == keyword)
            && (_deadlineFilter != DeadlineFilterMode.Upcoming || p.IsDueSoon)
            && (_deadlineFilter != DeadlineFilterMode.Overdue || p.IsOverdue));
    }

    private static bool MatchesReviewAssignment(ReviewWorkspaceAssignment assignment, int key)
    {
        ReviewWorkKind[] kinds = [ReviewWorkKind.Unknown, ReviewWorkKind.WaitingResponse, ReviewWorkKind.Reviewing,
            ReviewWorkKind.Reserve, ReviewWorkKind.CompletedState, ReviewWorkKind.Declined, ReviewWorkKind.Cancelled, ReviewWorkKind.Unknown];
        return key == 0 || key > 0 && key < kinds.Length && assignment.Kind == kinds[key];
    }

    private void SelectQuickReviewFilter(int key)
    {
        if (!UsableReviewSource || _viewMode != ReviewViewMode.ByArticle) return;
        if (key == AwaitingInvitationFilter && !string.IsNullOrEmpty(_snapshot.InvitationQueueError)) return;
        cboStatus.SelectedIndex = ReviewFilterIndex(key);
    }

    private void UpdateReviewFilterCounts()
    {
        if (pnlReviewQuickFilters == null) return;
        bool en = LanguageService.CurrentLanguage == "en";
        bool ready = UsableReviewSource;
        bool completeArticleScope = ready && string.IsNullOrEmpty(_snapshot!.InvitationQueueError);
        int?[] counts = new int?[cboStatus.Items.Count];
        if (ready)
        {
            if (_viewMode == ReviewViewMode.ByArticle)
            {
                var articles = ReviewArticleScope().Select(a => (Article: a, Cases: EvaluateReviewCases(a))).ToArray();
                for (int key = 0; key < counts.Length; key++)
                    if (completeArticleScope) counts[key] = articles.Count(a => MatchesReviewArticle(a.Article, ReviewFilterKey(key), a.Cases));
            }
            else if (_viewMode == ReviewViewMode.ByReviewer)
            {
                var reviewers = ReviewReviewerScope().ToArray();
                for (int key = 0; key < counts.Length; key++) counts[key] = reviewers.Count(r => MatchesReviewReviewer(r, key));
            }
            else if (_selectedReviewer != null)
            {
                var assignments = ReviewAssignmentScope().ToArray();
                for (int key = 0; key < counts.Length; key++) counts[key] = assignments.Count(p => MatchesReviewAssignment(p, key));
            }
        }
        bool updating = _isUpdatingStatusFilter;
        _isUpdatingStatusFilter = true;
        try
        {
            for (int key = 0; key < counts.Length; key++)
            {
                var previous = cboStatus.Items[key] as ReviewFilterChoice;
                var choice = new ReviewFilterChoice(ReviewFilterKey(key), previous?.Caption ?? cboStatus.Items[key]?.ToString() ?? "", counts[key]);
                if (previous != choice) cboStatus.Items[key] = choice;
            }
            if (counts.Length > 0) cboStatus.SelectedIndex = Math.Clamp(ReviewFilterIndex(_statusFilterIndex), 0, counts.Length - 1);
            cboStatus.DropDownWidth = Math.Max(cboStatus.Width, cboStatus.Items.Cast<object>()
                .Select(item => TextRenderer.MeasureText(item.ToString(), cboStatus.Font).Width + EditorialDialogLayout.Px(cboStatus, 32)).DefaultIfEmpty(0).Max());
        }
        finally { _isUpdatingStatusFilter = updating; }

        pnlReviewQuickFilters.Visible = _viewMode == ReviewViewMode.ByArticle;
        bool otherActive = !QuickReviewChoices().Any(c => c.Key == _statusFilterIndex);
        btnQuickReviewMore.Text = otherActive && cboStatus.SelectedItem is ReviewFilterChoice selected
            ? selected.ToString() : en ? "Other filters" : "Lọc khác";
        btnQuickReviewMore.Enabled = ready;
        ApplyTabButtonStyle(btnQuickReviewMore, otherActive);
        foreach (var choice in QuickReviewChoices())
        {
            int? count = choice.Key < counts.Length && _viewMode == ReviewViewMode.ByArticle ? counts[choice.Key] : null;
            choice.Button.Text = $"{(en ? choice.En : choice.Vi)} ({(count.HasValue ? count.Value.ToString() : "—")})";
            choice.Button.Enabled = ready && (choice.Key != AwaitingInvitationFilter || completeArticleScope);
            choice.Button.AccessibleName = choice.Button.Text;
            choice.Button.AccessibleDescription = en
                ? "Manuscripts matching the search, deadline and closed-dossier filters. Select a manuscript to see available actions."
                : "Số bài theo từ khóa, thời hạn và phạm vi hồ sơ đang xem. Chọn một bài để xem thao tác được phép.";
            ApplyTabButtonStyle(choice.Button, _viewMode == ReviewViewMode.ByArticle && _statusFilterIndex == choice.Key);
        }
        pnlReviewQuickFilters.AccessibleDescription = !ready
            ? (en ? "Counts unavailable until current data is loaded." : "Chưa có số lượng cho đến khi tải được dữ liệu hiện hành.")
            : !completeArticleScope ? _snapshot!.InvitationQueueError
            : en ? "Counts can overlap. All refers to the current search and deadline scope."
                : "Một bài có thể thuộc nhiều trường hợp. Tất cả tính trong phạm vi tìm kiếm và thời hạn đang chọn.";
        _quickReviewFilterTip ??= new ToolTip(components ??= new System.ComponentModel.Container())
            { InitialDelay = 400, AutoPopDelay = 20000, ShowAlways = true };
        foreach (var choice in QuickReviewChoices())
            _quickReviewFilterTip.SetToolTip(choice.Button, pnlReviewQuickFilters.AccessibleDescription);
        UpdateReviewScopeNotice();
        ArrangeReceivedLayout();
    }
}
