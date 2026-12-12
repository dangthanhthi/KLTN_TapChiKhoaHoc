using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public sealed class LegacyReviewRecoveryCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Range(1,int.MaxValue)] public int SourceFileId { get; set; }
    [Range(1,int.MaxValue)] public int AnonymousFileId { get; set; }
    public bool UseAnonymousAsTestSource { get; set; }
    public bool SourceVerified { get; set; }
    public bool AnonymityVerified { get; set; }
    [Required, MinLength(20), MaxLength(2000)] public string Reason { get; set; } = "";
}

public sealed record LegacyRecoveryFile(int FileId, string Name, string Kind, long Size, string? Hash);
public sealed record LegacyRecoveryDocument(int ArticleId, string ArticleCode, string Status, string Revision,
    bool CanConfirm, bool AnonymousTestSourceAllowed, string? BlockReason,
    IReadOnlyList<LegacyRecoveryFile> Files, Guid? ConfirmationId);

public sealed record LegacyReviewIdentity(int AssignmentId, int ReviewerId, int Round, string Status, int? EvaluationId, string? EvaluationHash);
public sealed record LegacyReviewConfirmation(Guid Id, int ArticleId, int SourceFileId, int AnonymousFileId,
    string SourceHash, string AnonymousHash, bool AnonymousTestSource, int ConfirmedBy, DateTime ConfirmedAtUtc,
    string Reason, IReadOnlyList<LegacyReviewIdentity> ExistingAssignments);

public sealed class LegacyAnonymousCopyCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    public bool IdentityRemoved { get; set; }
    public bool MetadataRemoved { get; set; }
    public bool ContentMatched { get; set; }
    [Required, MinLength(20), MaxLength(2000)] public string Reason { get; set; } = "";
    [Required] public IFormFile File { get; set; } = null!;
}
