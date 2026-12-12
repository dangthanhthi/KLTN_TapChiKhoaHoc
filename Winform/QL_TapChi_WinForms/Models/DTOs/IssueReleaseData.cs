namespace QL_TapChi_WinForms.Models;
public sealed record IssueReleaseSubmission(Guid Id,int IssueId,int Number,int EditorId,string EditorName,DateTime SubmittedUtc,
 string Note,IssuePreparationVersion Contents,string State,int? DecisionActorId,string? DecisionActorName,DateTime? DecisionUtc,string? DecisionNote,DateTime? PublishedUtc);
public sealed record IssueReleaseQueueItem(int IssueId,string Title,string Status,string Stage,Guid SubmissionId,DateTime SubmittedUtc,string EditorName,bool CanApprove,bool CanPublish,string? BlockReason);
public sealed record IssueReleaseAudit(int IssueId,int ActorId,string ActorName,string WorkRole,DateTime AtUtc,string Action,string Note,IssueReleaseSubmission Submission);
public sealed record IssueReleaseAccess(bool CanView,bool CanSubmit,bool CanReturn,bool CanApprove,bool CanPublish,bool CanDownloadFile,string? BlockReason) { public bool CanSchedule { get; init; } }
public sealed record IssueReleaseSnapshot(int IssueId,string Title,string Status,string Stage,string Revision,
 IssuePreparationVersion? CurrentContents,IssueReleaseSubmission? Submission,IReadOnlyList<IssueReleaseSubmission> History,
 IReadOnlyList<IssuePreparationFinding> Findings,IReadOnlyList<IssueReleaseAudit> Actions,IssueReleaseAccess Access)
{
 public DateTime? ScheduledAtUtc { get; init; }
 internal int? ActorId {get;init;} internal long SessionGeneration {get;init;} internal long RoleGeneration {get;init;} internal string WorkRole {get;init;}="";
}
public sealed record IssueReleaseDraft(string Action,bool ContentsChecked,string Note);
public sealed record IssueReleaseResult(bool Success,string? Error,IssueReleaseSnapshot? Snapshot,bool OutcomeUncertain=false,bool ReloadRequired=false);
public enum IssueReleaseRecovery { None,RetryPending,ReloadRequired }

