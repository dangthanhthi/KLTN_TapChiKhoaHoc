using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;
public sealed record PublicationAmendmentOriginal(int FileId,string Key,string Name,long Size,string Hash);
public sealed record PublicationAmendmentBasis(ConcernSource Source,int? IssueId,string IssueTitle,string IssueStatus,string? Doi,int? StartPage,int? EndPage,Guid? ReleaseId,PublicationAmendmentOriginal? OriginalPdf,string Revision,bool Published,bool HasHold,bool Retracted);
public sealed record PublicationAmendmentVersion(Guid Id,int ArticleId,int Number,PublicationAmendmentBasis Basis,int EditorId,string EditorName,int AuthorityId,string AuthorityName,string Kind,string ProcessBasis,string ResponseState,string ResponseNote,string Findings,string PublicTitle,string PublicText,string AuthorMessage,ConcernEvidence Evidence,ConcernEvidence NoticePdf,ConcernEvidence? CorrectedPdf,DateTime SavedUtc,string State,DateTime? SubmittedUtc=null,string? SubmissionNote=null,int? DecisionActorId=null,DateTime? DecisionUtc=null,string? DecisionNote=null,DateTime? PublishedUtc=null);
public sealed record PublicationAmendmentAudit(string Action,int ActorId,string ActorName,DateTime AtUtc,string Note,PublicationAmendmentVersion Version);
public sealed record PublicationAmendmentAccess(bool CanView,bool CanSave,bool CanSubmit,bool CanReturn,bool CanApprove,bool CanPublish,bool CanDownloadFile,string? BlockReason);
public sealed record PublicationAmendmentInboxItem(int ArticleId,string ArticleCode,string Title,Guid VersionId,string Stage,DateTime UpdatedUtc);
public sealed record PublicationAmendmentQueueItem(int ArticleId,string ArticleCode,string Title,Guid VersionId,int AuthorityId,string Stage,DateTime SubmittedUtc);
public sealed record PublicationAmendmentPublic(Guid NoticeId,Guid VersionId,int ArticleId,string Kind,string Title,string Text,int? IssueId,string? Doi,DateTime PublishedUtc,ConcernEvidence NoticePdf,ConcernEvidence? CorrectedPdf);
public sealed record PublicationAmendmentSnapshot(int ArticleId,string ArticleCode,string Stage,string Revision,PublicationAmendmentBasis Basis,PublicationAmendmentVersion? Version,IReadOnlyList<PublicationAmendmentVersion> History,IReadOnlyList<PublicationAmendmentAudit> Actions,IReadOnlyList<ConcernPerson> Authorities,PublicationAmendmentAccess Access);
public sealed class PublicationAmendmentCommand
{
 public Guid RequestId{get;set;}public Guid? VersionId{get;set;}
 [Required,MaxLength(128)]public string ExpectedRevision{get;set;}="";
 [Required,MaxLength(20)]public string WorkRole{get;set;}="Editor";
 [Required,MaxLength(20)]public string Action{get;set;}="";
 public bool Acknowledged{get;set;}public bool PublicFilesReviewed{get;set;}public int AuthorityId{get;set;}
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(20)]public string Kind{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string ProcessBasis{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(30)]public string ResponseState{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string ResponseNote{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string Findings{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(250)]public string PublicTitle{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(10000)]public string PublicText{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(4000)]public string AuthorMessage{get;set;}="";
 [Required,MaxLength(4000)]public string Note{get;set;}="";
 public IFormFile? Evidence{get;set;}public IFormFile? NoticePdf{get;set;}public IFormFile? CorrectedPdf{get;set;}
}
