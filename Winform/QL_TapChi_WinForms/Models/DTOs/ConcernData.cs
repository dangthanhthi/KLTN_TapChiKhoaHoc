namespace QL_TapChi_WinForms.Models;
public sealed record ConcernPerson(int Id,string Name,string Email);
public sealed record ConcernDecision(Guid Id,string Kind,string Decision,int ActorId,string ActorName,DateTime AtUtc,string Hash);
public sealed record ConcernSource(int ArticleId,string Title,string ArticleStatus,string Revision,IReadOnlyList<ConcernPerson> Authors,IReadOnlyList<ConcernDecision> Decisions);
public sealed record ConcernEvidence(Guid Id,string Key,string Name,long Size,string Hash);
public sealed record ConcernVersion(Guid Id,Guid CaseId,int Number,string Type,string Reporter,string Contact,string Report,string VerificationNote,IReadOnlyList<int> ImplicatedIds,Guid? DecisionId,int AuthorityId,string AuthorityName,int EditorId,string EditorName,ConcernSource Source,ConcernEvidence Evidence,DateTime SavedUtc,string State,DateTime? SubmittedUtc=null,string? SubmissionNote=null,int? AssessorId=null,DateTime? AssessedUtc=null,string? Assessment=null,string? AssessmentNote=null,IReadOnlyList<ConcernPerson>? ImplicatedPeople=null);
public sealed record ConcernAudit(string Action,int ActorId,string ActorName,DateTime AtUtc,string Note,ConcernVersion Version);
public sealed record ConcernAccess(bool CanView,bool CanSave,bool CanSubmit,bool CanReturn,bool CanAssess,bool CanDownloadFile,string? BlockReason);
public sealed record ConcernQueueItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,int AuthorityId,DateTime SubmittedUtc,string Stage);
public sealed record ConcernSnapshot(int ArticleId,string ArticleCode,string Stage,string Revision,ConcernSource Source,ConcernVersion? Version,IReadOnlyList<ConcernVersion> History,IReadOnlyList<ConcernAudit> Actions,IReadOnlyList<ConcernPerson> Authorities,IReadOnlyList<ConcernPerson> Participants,ConcernAccess Access)
{
 internal int? ActorId{get;init;}internal long SessionGeneration{get;init;}internal long RoleGeneration{get;init;}internal string WorkRole{get;init;}="";
}
public sealed record ConcernDraft(string Action,bool Acknowledged,string Type,string Reporter,string Contact,string Report,string VerificationNote,IReadOnlyList<int> ImplicatedIds,Guid? DecisionId,int AuthorityId,string Note,string Assessment,string EvidencePath="");
public sealed record ConcernResult(bool Success,string? Error,ConcernSnapshot? Snapshot,bool OutcomeUncertain=false,bool ReloadRequired=false);
public enum ConcernRecovery{None,RetryPending,ReloadRequired}

public sealed record ConcernInboxItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,string Stage,DateTime UpdatedUtc);
