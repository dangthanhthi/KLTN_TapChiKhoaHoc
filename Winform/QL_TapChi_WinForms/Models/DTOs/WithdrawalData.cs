namespace QL_TapChi_WinForms.Models;
public sealed record WithdrawalAuthor(int? UserId,string Name,string Email,bool Primary);
public sealed record WithdrawalRequestInfo(Guid Id,int RequestedBy,DateTime AtUtc,string Reason,string State);
public sealed record WithdrawalBasis(Guid RequestId,string Reason,int RequestedBy,DateTime RequestedUtc,string ArticleStatus,int? IssueId,IReadOnlyList<WithdrawalAuthor> Authors,string SourceRevision,string Title="");
public sealed record WithdrawalEvidence(Guid Id,string Key,string Name,long Size,string Hash);
public sealed record WithdrawalVersion(Guid Id,int Number,WithdrawalBasis Basis,string ConsentStatus,string ConsentNote,string Recommendation,string Note,
 WithdrawalEvidence Evidence,int EditorId,string EditorName,DateTime SavedUtc,string State,int? DecisionActorId,string? DecisionActorName,DateTime? DecisionUtc,string? DecisionNote,string? AuthorMessage,DateTime? SubmittedUtc=null,string? SubmissionNote=null);
public sealed record WithdrawalQueueItem(int ArticleId,string ArticleCode,string Title,Guid VersionId,DateTime SubmittedUtc,bool EvidenceCurrent);
public sealed record WithdrawalAudit(string Action,int ActorId,string ActorName,DateTime AtUtc,string Note,WithdrawalVersion Version);
public sealed record WithdrawalAccess(bool CanView,bool CanSave,bool CanSubmit,bool CanReturn,bool CanApprove,bool CanReject,bool CanDownloadFile,string? BlockReason);
public sealed record WithdrawalSnapshot(int ArticleId,string ArticleCode,string Title,string ArticleStatus,string Stage,string Revision,WithdrawalBasis? Basis,
 WithdrawalVersion? Version,IReadOnlyList<WithdrawalRequestInfo> Requests,IReadOnlyList<WithdrawalVersion> History,IReadOnlyList<WithdrawalAudit> Actions,WithdrawalAccess Access)
{
 internal int? ActorId{get;init;}internal long SessionGeneration{get;init;}internal long RoleGeneration{get;init;}internal string WorkRole{get;init;}="";
}
public sealed record WithdrawalDraft(string Action,bool RequestReviewed,string ConsentStatus,string ConsentNote,string Recommendation,string Note,string AuthorMessage,string EvidencePath="");
public sealed record WithdrawalResult(bool Success,string? Error,WithdrawalSnapshot? Snapshot,bool OutcomeUncertain=false,bool ReloadRequired=false);
public enum WithdrawalRecovery{None,RetryPending,ReloadRequired}


public sealed record WithdrawalInboxItem(int ArticleId,string ArticleCode,string Title,Guid RequestId,DateTime AtUtc,string Stage,string Note);
