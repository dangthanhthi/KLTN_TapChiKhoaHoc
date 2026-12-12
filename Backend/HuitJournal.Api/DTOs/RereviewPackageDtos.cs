using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed record RereviewPackageFile(string Key, string Name, string Kind, long Size);
public sealed record RereviewPackageReceipt(Guid Id, Guid DecisionId, Guid SubmissionId, int SourceReviewRound,
    int TargetReviewRound, int CleanFileId, int ResponseFileId, Guid CheckId, string BasisHash,
    int EditorId, string EditorName, DateTime AtUtc, Guid ManuscriptFileId, Guid AnonymousResponseFileId,
    string ManuscriptHash, string ResponseHash);
public sealed record RereviewPackageAccess(bool CanView, bool CanUpload, bool CanDownload, string? BlockReason);
public sealed record RereviewPackageSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    string Stage, string Revision, Guid? DecisionId, Guid? SubmissionId, int SourceReviewRound, int TargetReviewRound,
    int? CleanFileId, int? ResponseFileId, string Instructions, DateTime? DecisionAtUtc,
    RereviewPackageReceipt? Package, bool PackageCurrent, IReadOnlyList<RereviewPackageFile> Files, RereviewPackageAccess Access);
public sealed class RereviewPackageCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required, MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    public Guid DecisionId { get; set; }
    public Guid SubmissionId { get; set; }
    public int CleanFileId { get; set; }
    public int ResponseFileId { get; set; }
    public bool AuthorsRemoved { get; set; }
    public bool MetadataRemoved { get; set; }
    public bool ResponseAnonymized { get; set; }
    public bool ContentMatched { get; set; }
    [Required] public IFormFile AnonymousManuscript { get; set; } = null!;
    [Required] public IFormFile AnonymousResponse { get; set; } = null!;
}
