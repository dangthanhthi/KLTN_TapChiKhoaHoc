using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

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
    RereviewAssignmentAccess Access);
public sealed class RereviewAssignmentCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required, MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    [Required, MaxLength(30)] public string Action { get; set; } = "";
    public Guid PackageId { get; set; }
    public Guid? PlanId { get; set; }
    public int[] ReviewerIds { get; set; } = [];
    public DateTime? ResponseDue { get; set; }
    public DateTime? CompletionDue { get; set; }
    [MaxLength(2000)] public string Reason { get; set; } = "";
}
