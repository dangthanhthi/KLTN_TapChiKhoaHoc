using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed record RevisionProposalDraft(string Recommendation, string Summary);
public sealed record RevisionDecisionDraft(string Decision, string InternalReason, string AuthorNotice,
    string? RevisionScope = null, DateTime? RevisionDue = null, bool? RereviewRequired = null, string? RereviewInstructions = null);
public sealed record RevisionDecisionReceipt(int ActorId, string ActorName, DateTime AtUtc, RevisionDecisionDraft Draft,
    int? TargetReviewRound);
public sealed record RevisionProposal(Guid Id, string State, string BasisHash, int EditorId, string EditorName,
    DateTime AtUtc, RevisionProposalDraft Draft, RevisionIntakeSnapshot Evidence, RevisionDecisionReceipt? Decision);
public sealed record RevisionDecisionAccess(bool CanView, bool CanSaveProposal, bool CanSubmit,
    bool CanReturnToEditor, bool CanAccept, bool CanReject, bool CanRequestRevision, bool CanRequireRereview,
    bool CanDownloadFile, string? BlockReason);
public sealed record RevisionDecisionSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    string Stage, string Revision, bool EvidenceCurrent, bool RereviewRequired, RevisionIntakeSnapshot Intake,
    RevisionProposal? Proposal, IReadOnlyList<RevisionProposal> History, RevisionDecisionAccess Access);
public sealed record RevisionDecisionQueueItem(int ArticleId, string ArticleCode, string Title,
    Guid ProposalId, Guid? SubmissionId, DateTime SubmittedAtUtc, bool EvidenceCurrent);
public sealed class RevisionDecisionCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required, MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    [Required, MaxLength(30)] public string Action { get; set; } = "SaveProposal";
    public Guid SubmissionId { get; set; }
    public Guid? ProposalId { get; set; }
    public RevisionProposalDraft? Proposal { get; set; }
    public RevisionDecisionDraft? Decision { get; set; }
}
