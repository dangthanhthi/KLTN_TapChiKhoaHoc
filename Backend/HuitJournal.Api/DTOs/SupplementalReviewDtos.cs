using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed record SupplementalReviewFile(string Key, string Name, string Kind, long Size, string Hash);
public sealed record SupplementalReviewBasis(int ArticleId, string ArticleCode, string Title, Guid ProposalId,
    string ProposalKind, string ProposalBasisHash, string ProposalSummary, Guid? SubmissionId, int Round,
    int SourceFileId, string SourceHash, string? PreparationVersion, string? ApprovalVersion,
    IReadOnlyList<RevisionSourceReview> SourceReviews,
    IReadOnlyList<SupplementalReviewFile> Files);
public sealed record SupplementalReviewDraft(int ReviewerId, DateTime ResponseDue, DateTime CompletionDue, string Reason, string Scope);
public sealed record SupplementalReviewPlan(Guid Id, string State, SupplementalReviewBasis Basis, string ParentVersion,
    SupplementalReviewDraft Draft, int EditorId, string EditorName, DateTime ProposedAtUtc,
    int? ApprovedBy, string? ApprovedName, DateTime? ApprovedAtUtc, string? ApprovalReason,
    string? ReturnReason, string? CancellationReason, int? AssignmentId, DateTime? CompletedAtUtc);
public sealed record SupplementalReviewCandidate(int ReviewerId, string Name, string? Affiliation, string Fields,
    int ActiveWorkload, bool CanSelect, string? UnavailableReason);
public sealed record SupplementalReviewAssignment(int AssignmentId, int ReviewerId, string Name, string Status,
    DateTime? ResponseDue, DateTime? CompletionDue, int? EvaluationId, DateTime? EvaluatedAt, string? Recommendation);
public sealed record SupplementalReviewAccess(bool CanView, bool CanPropose, bool CanApprove, bool CanReturn,
    bool CanInvite, bool CanCancel, bool CanMonitor, bool CanDownloadFile, string? BlockReason);
public sealed record SupplementalReviewSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    int Round, string Stage, string Revision, bool EvidenceCurrent, SupplementalReviewBasis? Basis,
    SupplementalReviewPlan? Plan, IReadOnlyList<SupplementalReviewPlan> History,
    IReadOnlyList<SupplementalReviewCandidate> Candidates, SupplementalReviewAssignment? Assignment, SupplementalReviewAccess Access);
public sealed record SupplementalReviewQueueItem(int ArticleId, string ArticleCode, string Title, Guid PlanId, int Round, string Stage);
public sealed class SupplementalReviewCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required, MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    [Required, MaxLength(30)] public string Action { get; set; } = "Propose";
    public Guid ProposalId { get; set; }
    public Guid? PlanId { get; set; }
    public SupplementalReviewDraft? Draft { get; set; }
    [MaxLength(4000)] public string Reason { get; set; } = "";
}
