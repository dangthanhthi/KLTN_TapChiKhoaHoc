using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;
public sealed record ConcernResolutionTask(int Id,int ReviewerId,string ReviewerName,string State,bool HasReview,string EvidenceRevision="");
public sealed record ConcernResolutionBasis(ConcernVersion Intake,ConcernSource Source,IReadOnlyList<ConcernResolutionTask> Tasks,string Revision,bool WithdrawalPending=false);
public sealed record ConcernResolutionVersion(Guid Id,Guid CaseId,int Number,ConcernResolutionBasis Basis,int EditorId,string EditorName,int AuthorityId,string AuthorityName,string ProcessBasis,string ResponseState,string ResponseNote,string Finding,string Findings,string ProposedOutcome,Guid? ReconsiderDecisionId,ConcernEvidence Evidence,DateTime SavedUtc,string State,DateTime? SubmittedUtc=null,string? SubmissionNote=null,int? DeciderId=null,DateTime? DecidedUtc=null,string? DecisionOutcome=null,string? DecisionNote=null,string? AuthorMessage=null);
public sealed record ConcernResolutionAudit(string Action,int ActorId,string ActorName,DateTime AtUtc,string Note,ConcernResolutionVersion Version);
public sealed record ConcernResolutionAccess(bool CanView,bool CanSave,bool CanSubmit,bool CanReturn,bool CanDecide,bool CanDownloadFile,string? BlockReason);
public sealed record ConcernResolutionInboxItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,string Stage,DateTime UpdatedUtc);
public sealed record ConcernResolutionQueueItem(int ArticleId,string ArticleCode,string Title,Guid CaseId,Guid VersionId,int AuthorityId,DateTime SubmittedUtc);
public sealed record ConcernResolutionSnapshot(int ArticleId,string ArticleCode,string Stage,string Revision,ConcernResolutionBasis Basis,ConcernResolutionVersion? Version,IReadOnlyList<ConcernResolutionVersion> History,IReadOnlyList<ConcernResolutionAudit> Actions,IReadOnlyList<ConcernPerson> Authorities,ConcernResolutionAccess Access);
public sealed class ConcernResolutionCommand
{
 public Guid RequestId{get;set;}public Guid? VersionId{get;set;}
 [Required,MaxLength(128)]public string ExpectedRevision{get;set;}="";
 [Required,MaxLength(20)]public string WorkRole{get;set;}="Editor";
 [Required,MaxLength(20)]public string Action{get;set;}="";
 public bool Acknowledged{get;set;}public int AuthorityId{get;set;}
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string ProcessBasis{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(30)]public string ResponseState{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string ResponseNote{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(30)]public string Finding{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string Findings{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(30)]public string ProposedOutcome{get;set;}="";
 public Guid? ReconsiderDecisionId{get;set;}
 [Required,MaxLength(4000)]public string Note{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(30)]public string DecisionOutcome{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string AuthorMessage{get;set;}="";
 public IFormFile? Evidence{get;set;}
}
