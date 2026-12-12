using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;

public sealed record AcademicSourceSeal(Guid DecisionId, int FileId, string Hash, Guid? SubmissionId, int ActorId, DateTime AtUtc);
public sealed record ProofProductionBasis(Guid DecisionId, string DecisionKind, string DecisionVersion, DateTime AcceptedAtUtc,
    int SourceFileId, string SourceHash, Guid? SubmissionId, string Title);
public sealed record ProofProductionVersion(Guid Id, int Number, ProofProductionBasis Basis, int FileId, string FileName,
    long Size, string Hash, int EditorId, string EditorName, DateTime AtUtc, string InternalNote, Guid? ProofId, DateTime? CompletedAtUtc);
public sealed record ProofProductionReceipt(Guid Id, string State, int FileId, DateTime SentAtUtc, DateTime? Deadline,
    string Instructions, int? RespondedBy, DateTime? RespondedAtUtc, string Note, bool Current);
public sealed record ProofProductionFile(string Key, string Name, string Kind, long Size, string Hash);
public sealed record ProofProductionListSummary(int ArticleId, string Stage, bool BasisCurrent, bool? ProofCurrent, string? BlockReason, bool CanView)
{
    public Guid? VersionId { get; init; }
    public Guid? ProofId { get; init; }
    public string? ProofState { get; init; }
    public DateTime? RespondedAtUtc { get; init; }
    public DateTime? CompletedAtUtc { get; init; }
}
public sealed record ProofProductionAccess(bool CanView, bool CanUpload, bool CanSend, bool CanComplete, bool CanDownloadFile, string? BlockReason);
public sealed record ProofProductionSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus, string Stage,
    string Revision, bool BasisCurrent, ProofProductionBasis? Basis, ProofProductionVersion? Version, ProofProductionReceipt? Proof,
    IReadOnlyList<ProofProductionVersion> History, IReadOnlyList<ProofProductionReceipt> Responses,
    IReadOnlyList<ProofProductionFile> Files, ProofProductionAccess Access);
public sealed class ProofProductionCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required, MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    [Required, MaxLength(20)] public string Action { get; set; } = "Send";
    public Guid VersionId { get; set; }
    public DateTime? Deadline { get; set; }
    [MaxLength(2000)] public string Instructions { get; set; } = "";
}
public sealed class ProofProductionUploadCommand
{
    public Guid RequestId { get; set; }
    [Required, MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required, MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    public Guid DecisionId { get; set; }
    public int SourceFileId { get; set; }
    public bool SourceCompared { get; set; }
    public bool FormattingOnly { get; set; }
    [Required, MaxLength(2000)] public string InternalNote { get; set; } = "";
    [Required] public IFormFile Pdf { get; set; } = null!;
}
