using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed class ReviewPreparationCommand
{
    public Guid RequestId { get; set; }
    [Required] public string ExpectedRevision { get; set; } = "";
    [Range(1, int.MaxValue)] public int SourceFileId { get; set; }
    [Required] public string WorkRole { get; set; } = "Editor";
    [Required] public string Action { get; set; } = "";
    public bool AuthorsRemoved { get; set; }
    public bool MetadataRemoved { get; set; }
    public bool ManuscriptChecked { get; set; }
    [MaxLength(500)] public string? ReviewersJson { get; set; }
    public DateTime? ResponseDue { get; set; }
    public DateTime? CompletionDue { get; set; }
    public IFormFile? AnonymousFile { get; set; }
}

public sealed class ReviewPreparationState
{
    public int SourceFileId { get; set; }
    public string ApprovalRevision { get; set; } = "";
    public int? AnonymousFileId { get; set; }
    public bool AuthorsRemoved { get; set; }
    public bool MetadataRemoved { get; set; }
    public bool ManuscriptChecked { get; set; }
    public int? ResponseWindowDays { get; set; }
    public int? CompletionWindowDays { get; set; }
}
public sealed record ReviewPreparationAccess(bool CanView, bool CanUploadAnonymous, bool CanInvite,
    bool CanDownloadFile, string? BlockReason);
public sealed record ReviewPreparationFile(int FileId, string Name, string Kind, long Size, int? Round);
public sealed record ReviewCandidate(int ReviewerId, string Name, string? Affiliation, string Fields,
    int ActiveWorkload, bool CanSelect, string? UnavailableReason);
public sealed record ReviewPreparationAssignment(int AssignmentId, int ReviewerId, string Name, int? Priority,
    string Status, DateTime? ResponseDue, DateTime? CompletionDue);
public sealed record ReviewPreparationDocument(int ArticleId, string ArticleCode, string Title, string Field,
    int Round, int SourceFileId, int? AnonymousFileId, string Stage, string Revision,
    IReadOnlyList<ReviewPreparationFile> Files, IReadOnlyList<ReviewCandidate> Candidates,
    IReadOnlyList<ReviewPreparationAssignment> Assignments, ReviewPreparationAccess Access);
