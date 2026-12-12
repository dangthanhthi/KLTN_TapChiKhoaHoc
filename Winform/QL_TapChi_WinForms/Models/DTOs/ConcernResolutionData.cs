namespace QL_TapChi_WinForms.Models;
public sealed record ConcernResolutionTask(int Id,int ReviewerId,string ReviewerName,string State,bool HasReview,string EvidenceRevision="");
public sealed record ConcernResolutionBasis(ConcernVersion Intake,ConcernSource Source,IReadOnlyList<ConcernResolutionTask> Tasks,string Revision,bool WithdrawalPending=false);
public sealed record ConcernResolutionVersion(Guid Id,Guid CaseId,int Number,ConcernResolutionBasis Basis,int EditorId,string EditorName,int AuthorityId,string AuthorityName,string ProcessBasis,string ResponseState,string ResponseNote,string Finding,string Findings,string ProposedOutcome,Guid? ReconsiderDecisionId,ConcernEvidence Evidence,DateTime SavedUtc,string State,DateTime? SubmittedUtc=null,string? SubmissionNote=null,int? DeciderId=null,DateTime? DecidedUtc=null,string? DecisionOutcome=null,string? DecisionNote=null,string? AuthorMessage=null);
public sealed record ConcernResolutionAudit(string Action,int ActorId,string ActorName,DateTime AtUtc,string Note,ConcernResolutionVersion Version);
public sealed record ConcernResolutionAccess(bool CanView,bool CanSave,bool CanSubmit,bool CanReturn,bool CanDecide,bool CanDownloadFile,string? BlockReason);
public sealed record ConcernResolutionInboxItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,string Stage,DateTime UpdatedUtc);
public sealed record ConcernResolutionQueueItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,int AuthorityId,DateTime SubmittedUtc);
public sealed record ConcernResolutionSnapshot(int ArticleId,string ArticleCode,string Stage,string Revision,ConcernResolutionBasis Basis,ConcernResolutionVersion? Version,IReadOnlyList<ConcernResolutionVersion> History,IReadOnlyList<ConcernResolutionAudit> Actions,IReadOnlyList<ConcernPerson> Authorities,ConcernResolutionAccess Access)
{
 internal int? ActorId{get;init;}internal long SessionGeneration{get;init;}internal long RoleGeneration{get;init;}internal string WorkRole{get;init;}="";
}
public sealed record ConcernResolutionDraft(string Action,bool Acknowledged,int AuthorityId,string ProcessBasis,string ResponseState,string ResponseNote,string Finding,string Findings,string ProposedOutcome,Guid? ReconsiderDecisionId,string Note,string DecisionOutcome,string AuthorMessage,string EvidencePath="");
public sealed record ConcernResolutionResult(bool Success,string? Error,ConcernResolutionSnapshot? Snapshot,bool OutcomeUncertain=false,bool ReloadRequired=false);
public enum ConcernResolutionRecovery{None,RetryPending,ReloadRequired}
