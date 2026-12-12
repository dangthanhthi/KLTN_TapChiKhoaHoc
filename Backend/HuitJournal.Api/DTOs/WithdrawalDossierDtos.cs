using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;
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
 WithdrawalVersion? Version,IReadOnlyList<WithdrawalRequestInfo> Requests,IReadOnlyList<WithdrawalVersion> History,IReadOnlyList<WithdrawalAudit> Actions,WithdrawalAccess Access);
public sealed class WithdrawalCommand
{
 public Guid RequestId{get;set;}
 [Required,MaxLength(128)]public string ExpectedRevision{get;set;}="";
 [Required,MaxLength(20)]public string WorkRole{get;set;}="Editor";
 [Required,MaxLength(20)]public string Action{get;set;}="";
 public Guid WithdrawalRequestId{get;set;}
 public Guid? VersionId{get;set;}
 public bool RequestReviewed{get;set;}
 [MaxLength(20)]public string ConsentStatus{get;set;}="Incomplete";
 [MaxLength(2000)]public string ConsentNote{get;set;}="";
 [MaxLength(30)]public string Recommendation{get;set;}="ApproveWithdrawal";
 [Required,MaxLength(2000)]public string Note{get;set;}="";
 [DisplayFormat(ConvertEmptyStringToNull=false),MaxLength(2000)]public string AuthorMessage{get;set;}="";
 public IFormFile? Evidence{get;set;}
}

public sealed record WithdrawalInboxItem(int ArticleId,string ArticleCode,string Title,Guid RequestId,DateTime AtUtc,string Stage,string Note);
