using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;
public sealed record ConcernPerson(int Id,string Name,string Email);
public sealed record ConcernDecision(Guid Id,string Kind,string Decision,int ActorId,string ActorName,DateTime AtUtc,string Hash);
public sealed record ConcernSource(int ArticleId,string Title,string ArticleStatus,string Revision,IReadOnlyList<ConcernPerson> Authors,IReadOnlyList<ConcernDecision> Decisions);
public sealed record ConcernEvidence(Guid Id,string Key,string Name,long Size,string Hash);
public sealed record ConcernVersion(Guid Id,Guid CaseId,int Number,string Type,string Reporter,string Contact,string Report,string VerificationNote,IReadOnlyList<int> ImplicatedIds,Guid? DecisionId,int AuthorityId,string AuthorityName,int EditorId,string EditorName,ConcernSource Source,ConcernEvidence Evidence,DateTime SavedUtc,string State,DateTime? SubmittedUtc=null,string? SubmissionNote=null,int? AssessorId=null,DateTime? AssessedUtc=null,string? Assessment=null,string? AssessmentNote=null,IReadOnlyList<ConcernPerson>? ImplicatedPeople=null);
public sealed record ConcernAudit(string Action,int ActorId,string ActorName,DateTime AtUtc,string Note,ConcernVersion Version);
public sealed record ConcernAccess(bool CanView,bool CanSave,bool CanSubmit,bool CanReturn,bool CanAssess,bool CanDownloadFile,string? BlockReason);
public sealed record ConcernQueueItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,int AuthorityId,DateTime SubmittedUtc,string Stage);
public sealed record ConcernSnapshot(int ArticleId,string ArticleCode,string Stage,string Revision,ConcernSource Source,ConcernVersion? Version,IReadOnlyList<ConcernVersion> History,IReadOnlyList<ConcernAudit> Actions,IReadOnlyList<ConcernPerson> Authorities,IReadOnlyList<ConcernPerson> Participants,ConcernAccess Access);
public sealed class ConcernCommand
{
 public Guid RequestId{get;set;}public Guid? VersionId{get;set;}
 [Required,MaxLength(128)]public string ExpectedRevision{get;set;}="";
 [Required,MaxLength(20)]public string WorkRole{get;set;}="Editor";
 [Required,MaxLength(20)]public string Action{get;set;}="";
 public bool Acknowledged{get;set;}
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(20)]public string Type{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(200)]public string Reporter{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(300)]public string Contact{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string Report{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string VerificationNote{get;set;}="";
 public List<int> ImplicatedIds{get;set;}=[];public Guid? DecisionId{get;set;}public int AuthorityId{get;set;}
 [Required,MaxLength(4000)]public string Note{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(40)]public string Assessment{get;set;}="";
 public IFormFile? Evidence{get;set;}
}

public sealed record ConcernInboxItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,string Stage,DateTime UpdatedUtc);
