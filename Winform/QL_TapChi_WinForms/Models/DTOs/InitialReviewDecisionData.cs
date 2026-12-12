

namespace QL_TapChi_WinForms.Models;

public sealed record InitialReviewProposalDraft(string Recommendation, string Summary,
    bool ManuscriptChecked, bool ReviewsCompared, string DisagreementSummary);
public sealed record InitialReviewDecisionDraft(RevisionDecisionDraft Decision, string DisagreementResolution);
public sealed record InitialReviewScore(int EvaluationId, decimal? Novelty, decimal? Methods, decimal? Results, decimal? Presentation, decimal? Total);
public sealed record InitialReviewEvidence(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    Guid? PreparationId, int SourceFileId, int? AnonymousFileId, string? SourceHash, string? AnonymousHash,
    string? PreparationVersion, string? ApprovalVersion, IReadOnlyList<RevisionIntakeFile> Files,
    IReadOnlyList<RevisionSourceReview> SourceReviews, IReadOnlyList<InitialReviewScore> Scores,
    IReadOnlyList<string> MissingItems, bool HasDisagreement)
{
    [System.Text.Json.Serialization.JsonIgnore(Condition=System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull)]
    public Guid? LegacyRecoveryId { get; init; }
}
public sealed record InitialReviewProposal(Guid Id, string State, string BasisHash, int EditorId, string EditorName,
    DateTime AtUtc, InitialReviewProposalDraft Draft, InitialReviewEvidence Evidence,
    RevisionDecisionReceipt? Decision, string DisagreementResolution);
public sealed record InitialReviewDecisionAccess(bool CanView, bool CanSaveProposal, bool CanSubmit,
    bool CanReturnToEditor, bool CanAccept, bool CanReject, bool CanRequestRevision, bool CanDownloadFile, string? BlockReason);
public sealed record InitialReviewDecisionSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    string Stage, string Revision, bool EvidenceCurrent, InitialReviewEvidence Evidence, InitialReviewProposal? Proposal,
    IReadOnlyList<InitialReviewProposal> History, InitialReviewDecisionAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
    internal string WorkRole { get; init; } = "";
}
public sealed record InitialReviewDecisionQueueItem(int ArticleId, string ArticleCode, string Title,
    Guid ProposalId, DateTime SubmittedAtUtc, bool EvidenceCurrent);
public sealed record InitialReviewDecisionResult(bool Success, string? Error, InitialReviewDecisionSnapshot? Snapshot,
    bool OutcomeUncertain = false, bool ReloadRequired = false);
public sealed record InitialReviewDecisionQueueResult(bool Success, string? Error, IReadOnlyList<InitialReviewDecisionQueueItem> Items);
public enum InitialReviewDecisionRecovery { None, RetryPending, ReloadRequired }