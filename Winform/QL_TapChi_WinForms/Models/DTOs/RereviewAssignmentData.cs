namespace QL_TapChi_WinForms.Models;

public sealed record RereviewBoundAssignment(int AssignmentId, int ReviewerId, int Priority);
public sealed record RereviewAssignmentPlan(Guid Id, string State, RereviewPackageReceipt Package,
    IReadOnlyList<int> ReviewerIds, DateTime ResponseDue, DateTime CompletionDue, string Reason,
    int EditorId, DateTime ProposedAtUtc, int? ApprovedBy, DateTime? ApprovedAtUtc, string? ReturnReason,
    IReadOnlyList<RereviewBoundAssignment> Assignments, string CleanHash, string SourceResponseHash,
    string DecisionVersion, string SubmissionVersion);
public sealed record RereviewAssignmentCandidate(int ReviewerId, string Name, string? Affiliation, string Fields,
    int ActiveWorkload, bool PreviousReviewer, bool CanSelect, string? UnavailableReason);
public sealed record RereviewAssignmentAccess(bool CanView, bool CanPropose, bool CanApprove,
    bool CanReturn, bool CanInvite, bool CanMonitor, string? BlockReason);
public sealed record RereviewAssignmentSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    int SourceReviewRound, int TargetReviewRound, string Instructions, string Stage, string Revision,
    Guid? DecisionId, Guid? SubmissionId, Guid? PackageId, bool PackageCurrent, RereviewAssignmentPlan? Plan,
    IReadOnlyList<RereviewAssignmentCandidate> Candidates, IReadOnlyList<ReviewPreparationAssignment> Assignments,
    RereviewAssignmentAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
    internal string WorkRole { get; init; } = "";
}
public sealed record RereviewAssignmentDraft(IReadOnlyList<int> ReviewerIds, DateTime ResponseDue, DateTime CompletionDue, string Reason);
public sealed record RereviewAssignmentResult(bool Success, string? Error, RereviewAssignmentSnapshot? Snapshot,
    bool OutcomeUncertain = false, bool ReloadRequired = false);
public enum RereviewAssignmentRecovery { None, RetryPending, ReloadRequired }
public sealed record RereviewAssignmentQueueItem(int ArticleId, string ArticleCode, string Title, Guid PlanId, int TargetReviewRound, string Stage);
public sealed record RereviewAssignmentQueueResult(bool Success, string? Error, IReadOnlyList<RereviewAssignmentQueueItem> Items);
