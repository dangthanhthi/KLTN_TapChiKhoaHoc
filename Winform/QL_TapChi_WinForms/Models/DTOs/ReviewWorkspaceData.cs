namespace QL_TapChi_WinForms.Models;

public enum ReviewWorkKind { WaitingResponse, Reviewing, Reserve, CompletedState, Declined, Cancelled, Unknown }
public sealed record ReviewWorkspaceAssignment(int AssignmentId, int ArticleId, int ReviewerId, int Round,
    string ReviewerName, string Affiliation, string Status, ReviewWorkKind Kind,
    DateTime? ResponseDue, DateTime? CompletionDue, DateTime? RelevantDue, bool IsOverdue, bool IsDueSoon,
    bool QueueAttention, PhanCongPhanBien Source);
public sealed record ReviewWorkspaceArticle(int ArticleId, string Code, string Title, string Status, bool IsClosed,
    int? HighestObservedRound, int WaitingResponses, int Reviewing, int Reserves, int CompletedStates,
    int OverdueAssignments, int UnknownAssignments, bool QueueAttention, IReadOnlyList<ReviewWorkspaceAssignment> Assignments)
{ public bool AwaitingInvitation { get; init; } public DateTime? UpdatedAt { get; init; } public WorkflowListState? Work { get; init; } }
public sealed record ReviewWorkspaceReviewer(int ReviewerId, string Name, string Affiliation,
    int ReviewingArticles, int ReviewingAssignments, int WaitingResponses, int ReserveAssignments,
    int OverdueAssignments, int UnknownActiveAssignments, IReadOnlyList<ReviewWorkspaceAssignment> Assignments);
public sealed record ReviewWorkspaceSnapshot(IReadOnlyList<ReviewWorkspaceArticle> Articles,
    IReadOnlyList<ReviewWorkspaceReviewer> Reviewers, DateTime AsOfDate)
{
    public string? InvitationQueueError { get; init; }
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
}
public sealed record ReviewWorkspaceResult(bool Success, string? Error, ReviewWorkspaceSnapshot? Snapshot);
