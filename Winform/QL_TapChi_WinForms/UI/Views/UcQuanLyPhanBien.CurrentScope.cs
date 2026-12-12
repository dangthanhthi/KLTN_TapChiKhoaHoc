using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private static ReviewWorkspaceAssignment[] CurrentReviewAssignments(ReviewWorkspaceArticle article) => article.Assignments
        .Where(p => p.Round == article.HighestObservedRound).GroupBy(p => p.ReviewerId)
        .Select(g => g.OrderByDescending(p => p.Source.NgayPhanCong).ThenByDescending(p => p.AssignmentId).First()).ToArray();

    private static IReadOnlyList<ReviewWorkspaceAssignment> ReviewScopedAssignments(ReviewWorkspaceArticle article, bool history)
    {
        var current = CurrentReviewAssignments(article);
        var currentIds = current.Select(p => p.AssignmentId).ToHashSet();
        var cases = EvaluateReviewCases(article);
        bool active = !article.IsClosed && (history || IsCurrentReviewArticle(article));
        var today = TimeZoneHelper.VietnamToday;
        return (history ? article.Assignments : current).Select(p =>
        {
            bool submitted = p.Source.MaPhieuDaNop > 0 || p.Source.DaDanhGia || p.Kind == ReviewWorkKind.CompletedState;
            DateTime? due = submitted ? null : p.Kind == ReviewWorkKind.WaitingResponse ? p.ResponseDue
                : p.Kind == ReviewWorkKind.Reviewing ? p.CompletionDue : null;
            bool effective = active && currentIds.Contains(p.AssignmentId);
            bool overdue = effective && !submitted && (p.Kind == ReviewWorkKind.Reviewing
                ? cases.Contains(ArticleWorkCase.ReviewOverdue) && due?.Date < today
                : cases.Contains(ArticleWorkCase.InvitationExpired) &&
                    (p.Kind == ReviewWorkKind.WaitingResponse && due?.Date < today
                    || p.Status is "Quá hạn" or "Overdue" or "Expired" or "Hết hạn" or "Hết hạn lời mời" or "Invitation Expired"));
            return p with { IsOverdue = overdue, IsDueSoon = effective && due.HasValue && due.Value.Date >= today && due.Value.Date <= today.AddDays(3) };
        }).ToArray();
    }

    internal static bool IsCurrentReviewArticle(ReviewWorkspaceArticle article) =>
        !article.IsClosed && (article.AwaitingInvitation
            || WorkspacePolicy.GetArticleStatuses(WorkspaceSection.PeerReview).Contains(article.Status)
            || article.Status is "Under Review" or "Awaiting Review" or "Reviewing");

    private IReadOnlyList<ReviewWorkspaceAssignment> AllReviewScopeAssignments()
    {
        if (!UsableReviewSource) return [];
        return _snapshot.Articles.Where(a => _includeClosed || IsCurrentReviewArticle(a))
            .SelectMany(a => ReviewScopedAssignments(a, _includeClosed)).ToArray();
    }

    private static ReviewWorkspaceArticle ProjectScopedArticle(ReviewWorkspaceArticle article)
    {
        var assignments = ReviewScopedAssignments(article, false);
        return article with
        {
            Assignments = assignments,
            WaitingResponses = assignments.Count(p => p.Kind == ReviewWorkKind.WaitingResponse),
            Reviewing = assignments.Count(p => p.Kind == ReviewWorkKind.Reviewing),
            Reserves = assignments.Count(p => p.Kind == ReviewWorkKind.Reserve),
            CompletedStates = assignments.Count(p => p.Kind == ReviewWorkKind.CompletedState),
            OverdueAssignments = assignments.Count(p => p.IsOverdue),
            UnknownAssignments = assignments.Count(p => p.Kind == ReviewWorkKind.Unknown),
            QueueAttention = assignments.Any(p => p.QueueAttention)
        };
    }

    private static ReviewWorkspaceReviewer ProjectScopedReviewer(ReviewWorkspaceReviewer reviewer, IReadOnlyList<ReviewWorkspaceAssignment> assignments)
    {
        var own = assignments.Where(p => p.ReviewerId == reviewer.ReviewerId).ToArray();
        return reviewer with
        {
            Assignments = own,
            ReviewingArticles = own.Where(p => p.Kind == ReviewWorkKind.Reviewing).Select(p => p.ArticleId).Distinct().Count(),
            ReviewingAssignments = own.Count(p => p.Kind == ReviewWorkKind.Reviewing),
            WaitingResponses = own.Count(p => p.Kind == ReviewWorkKind.WaitingResponse),
            ReserveAssignments = own.Count(p => p.Kind == ReviewWorkKind.Reserve),
            OverdueAssignments = own.Count(p => p.IsOverdue),
            UnknownActiveAssignments = own.Count(p => p.Kind == ReviewWorkKind.Unknown)
        };
    }
}
