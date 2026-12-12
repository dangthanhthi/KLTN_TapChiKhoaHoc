namespace QL_TapChi_WinForms.Models;
public sealed record PublicationAmendmentOriginal(int FileId,string Key,string Name,long Size,string Hash);
public sealed record PublicationAmendmentBasis(ConcernSource Source,int? IssueId,string IssueTitle,string IssueStatus,string? Doi,int? StartPage,int? EndPage,Guid? ReleaseId,PublicationAmendmentOriginal? OriginalPdf,string Revision,bool Published,bool HasHold,bool Retracted);
public sealed record PublicationAmendmentVersion(Guid Id,int ArticleId,int Number,PublicationAmendmentBasis Basis,int EditorId,string EditorName,int AuthorityId,string AuthorityName,string Kind,string ProcessBasis,string ResponseState,string ResponseNote,string Findings,string PublicTitle,string PublicText,string AuthorMessage,ConcernEvidence Evidence,ConcernEvidence NoticePdf,ConcernEvidence? CorrectedPdf,DateTime SavedUtc,string State,DateTime? SubmittedUtc=null,string? SubmissionNote=null,int? DecisionActorId=null,DateTime? DecisionUtc=null,string? DecisionNote=null,DateTime? PublishedUtc=null);
public sealed record PublicationAmendmentAudit(string Action,int ActorId,string ActorName,DateTime AtUtc,string Note,PublicationAmendmentVersion Version);
public sealed record PublicationAmendmentAccess(bool CanView,bool CanSave,bool CanSubmit,bool CanReturn,bool CanApprove,bool CanPublish,bool CanDownloadFile,string? BlockReason);
public sealed record PublicationAmendmentInboxItem(int ArticleId,string ArticleCode,string Title,Guid VersionId,string Stage,DateTime UpdatedUtc);
public sealed record PublicationAmendmentQueueItem(int ArticleId,string ArticleCode,string Title,Guid VersionId,int AuthorityId,string Stage,DateTime SubmittedUtc);
public sealed record PublicationAmendmentPublic(Guid NoticeId,Guid VersionId,int ArticleId,string Kind,string Title,string Text,int? IssueId,string? Doi,DateTime PublishedUtc,ConcernEvidence NoticePdf,ConcernEvidence? CorrectedPdf);
public sealed record PublicationAmendmentSnapshot(int ArticleId,string ArticleCode,string Stage,string Revision,PublicationAmendmentBasis Basis,PublicationAmendmentVersion? Version,IReadOnlyList<PublicationAmendmentVersion> History,IReadOnlyList<PublicationAmendmentAudit> Actions,IReadOnlyList<ConcernPerson> Authorities,PublicationAmendmentAccess Access)
{
 internal int? ActorId{get;init;}internal long SessionGeneration{get;init;}internal long RoleGeneration{get;init;}internal string WorkRole{get;init;}="";
}
public sealed record PublicationAmendmentDraft(string Action,bool Acknowledged,bool PublicFilesReviewed,int AuthorityId,string Kind,string ProcessBasis,string ResponseState,string ResponseNote,string Findings,string PublicTitle,string PublicText,string AuthorMessage,string Note,string EvidencePath="",string NoticePdfPath="",string CorrectedPdfPath="");
public sealed record PublicationAmendmentResult(bool Success,string? Error,PublicationAmendmentSnapshot? Snapshot,bool OutcomeUncertain=false,bool ReloadRequired=false);
public enum PublicationAmendmentRecovery{None,RetryPending,ReloadRequired}
