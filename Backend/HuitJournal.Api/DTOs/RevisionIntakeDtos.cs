namespace HuitJournal.Api.DTOs;

public sealed record RevisionIntakeAccess(bool CanView, bool CanSaveCheck, bool CanDownloadFile,
    bool CanReturnAuthor, bool CanSubmitToEic, bool CanSendRereview, string? BlockReason, string NextStepReason);
public sealed record RevisionIntakeFile(int FileId, string Name, string Kind, int Round, long Size, string Group);
public sealed record RevisionSourceReview(int AssignmentId, int ReviewerId, string ReviewerName,
    int EvaluationId, string? Recommendation, string? AuthorComments, string? ConfidentialComments, DateTime EvaluatedAt);
public sealed record RevisionIntakeDecision(int HistoryId, int? ActorId, string? ActorName,
    string OldStatus, string NewStatus, string? Instructions, DateTime At);
public sealed record RevisionIntakeDraft(bool FilesChecked, bool ResponseChecked, bool CommentsCompared,
    string Outcome, string Findings);
public sealed record RevisionIntakeCheck(Guid Id, Guid SubmissionId, int EditorId, string EditorName,
    DateTime AtUtc, RevisionIntakeDraft Draft);
public sealed record RevisionIntakeSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    string Stage, string Revision, Guid? SubmissionId, int SourceReviewRound, int RevisionNumber,
    int? PreviousFileId, int? CleanFileId, int? ResponseFileId, int? TrackedFileId, DateTime? ReceivedAt,
    string Summary, IReadOnlyList<string> MissingItems, IReadOnlyList<RevisionIntakeFile> Files,
    IReadOnlyList<RevisionSourceReview> SourceReviews, IReadOnlyList<RevisionIntakeDecision> Decisions,
    IReadOnlyList<RevisionIntakeCheck> Checks, RevisionIntakeAccess Access)
;
public sealed class RevisionIntakeCommand
{
 public Guid RequestId { get; set; }
 [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MaxLength(128)] public string ExpectedRevision { get; set; } = "";
 public string WorkRole { get; set; } = "Editor";
 public string Action { get; set; } = "SaveCheck";
 public Guid SubmissionId { get; set; }
 public bool FilesChecked { get; set; }
 public bool ResponseChecked { get; set; }
 public bool CommentsCompared { get; set; }
 [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MaxLength(30)] public string Outcome { get; set; } = "";
 [System.ComponentModel.DataAnnotations.Required, System.ComponentModel.DataAnnotations.MaxLength(4000)] public string Findings { get; set; } = "";
}
