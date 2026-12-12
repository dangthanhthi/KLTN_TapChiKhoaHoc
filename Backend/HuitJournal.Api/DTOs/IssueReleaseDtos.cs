using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;
public sealed record IssueReleaseSubmission(Guid Id,int IssueId,int Number,int EditorId,string EditorName,DateTime SubmittedUtc,
 string Note,IssuePreparationVersion Contents,string State,int? DecisionActorId,string? DecisionActorName,DateTime? DecisionUtc,string? DecisionNote,DateTime? PublishedUtc);
public sealed record IssueReleaseQueueItem(int IssueId,string Title,string Status,string Stage,Guid SubmissionId,DateTime SubmittedUtc,string EditorName,bool CanApprove,bool CanPublish,string? BlockReason);
public sealed record IssueReleaseAudit(int IssueId,int ActorId,string ActorName,string WorkRole,DateTime AtUtc,string Action,string Note,IssueReleaseSubmission Submission);
public sealed record IssueReleaseAccess(bool CanView,bool CanSubmit,bool CanReturn,bool CanApprove,bool CanPublish,bool CanDownloadFile,string? BlockReason) { public bool CanSchedule { get; init; } }
public sealed record IssueReleaseSnapshot(int IssueId,string Title,string Status,string Stage,string Revision,
 IssuePreparationVersion? CurrentContents,IssueReleaseSubmission? Submission,IReadOnlyList<IssueReleaseSubmission> History,
 IReadOnlyList<IssuePreparationFinding> Findings,IReadOnlyList<IssueReleaseAudit> Actions,IssueReleaseAccess Access) { public DateTime? ScheduledAtUtc { get; init; } }
public sealed class IssueReleaseCommand
{
 public Guid RequestId {get;set;}
 [Required,MaxLength(128)]public string ExpectedRevision {get;set;}="";
 [Required,MaxLength(20)]public string WorkRole {get;set;}="Editor";
 [Required,MaxLength(20)]public string Action {get;set;}="";
 public Guid? PreparationVersionId {get;set;}
 public Guid? SubmissionId {get;set;}
 public bool ContentsChecked {get;set;}
 [Required,MaxLength(2000)]public string Note {get;set;}="";
}
