namespace QL_TapChi_WinForms.Models;

public sealed record RevisionProposalDraft(string Recommendation, string Summary);
public sealed record RevisionDecisionDraft(string Decision, string InternalReason, string AuthorNotice,
    string? RevisionScope = null, DateTime? RevisionDue = null, bool? RereviewRequired = null, string? RereviewInstructions = null);
public sealed record RevisionDecisionReceipt(int ActorId, string ActorName, DateTime AtUtc, RevisionDecisionDraft Draft, int? TargetReviewRound);
public sealed record RevisionProposal(Guid Id, string State, string BasisHash, int EditorId, string EditorName,
    DateTime AtUtc, RevisionProposalDraft Draft, RevisionIntakeSnapshot Evidence, RevisionDecisionReceipt? Decision);
public sealed record RevisionDecisionAccess(bool CanView, bool CanSaveProposal, bool CanSubmit,
    bool CanReturnToEditor, bool CanAccept, bool CanReject, bool CanRequestRevision, bool CanRequireRereview,
    bool CanDownloadFile, string? BlockReason);
public sealed record RevisionDecisionSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    string Stage, string Revision, bool EvidenceCurrent, bool RereviewRequired, RevisionIntakeSnapshot Intake,
    RevisionProposal? Proposal, IReadOnlyList<RevisionProposal> History, RevisionDecisionAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
    internal string WorkRole { get; init; } = "";
}
public sealed record RevisionDecisionQueueItem(int ArticleId, string ArticleCode, string Title,
    Guid ProposalId, Guid? SubmissionId, DateTime SubmittedAtUtc, bool EvidenceCurrent);
public sealed record RevisionDecisionResult(bool Success, string? Error, RevisionDecisionSnapshot? Snapshot,
    bool OutcomeUncertain = false, bool ReloadRequired = false);
public sealed record RevisionDecisionQueueResult(bool Success, string? Error, IReadOnlyList<RevisionDecisionQueueItem> Items);
public enum RevisionDecisionRecovery { None, RetryPending, ReloadRequired }
