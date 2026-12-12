using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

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
    IReadOnlyList<InitialReviewProposal> History, InitialReviewDecisionAccess Access);
public sealed record InitialReviewDecisionQueueItem(int ArticleId, string ArticleCode, string Title,
    Guid ProposalId, DateTime SubmittedAtUtc, bool EvidenceCurrent);
public sealed class InitialReviewDecisionCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required, MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    [Required, MaxLength(30)] public string Action { get; set; } = "SaveProposal";
    public Guid? ProposalId { get; set; }
    public InitialReviewProposalDraft? Proposal { get; set; }
    public InitialReviewDecisionDraft? Decision { get; set; }
}
