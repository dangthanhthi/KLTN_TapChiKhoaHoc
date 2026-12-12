namespace QL_TapChi_WinForms.Models;

public sealed record ProofProductionBasis(Guid DecisionId, string DecisionKind, string DecisionVersion, DateTime AcceptedAtUtc,
    int SourceFileId, string SourceHash, Guid? SubmissionId, string Title);
public sealed record ProofProductionVersion(Guid Id, int Number, ProofProductionBasis Basis, int FileId, string FileName,
    long Size, string Hash, int EditorId, string EditorName, DateTime AtUtc, string InternalNote, Guid? ProofId, DateTime? CompletedAtUtc);
public sealed record ProofProductionReceipt(Guid Id, string State, int FileId, DateTime SentAtUtc, DateTime? Deadline,
    string Instructions, int? RespondedBy, DateTime? RespondedAtUtc, string Note, bool Current);
public sealed record ProofProductionFile(string Key, string Name, string Kind, long Size, string Hash);
public sealed record ProofProductionAccess(bool CanView, bool CanUpload, bool CanSend, bool CanComplete, bool CanDownloadFile, string? BlockReason);
public sealed record ProofProductionSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus, string Stage,
    string Revision, bool BasisCurrent, ProofProductionBasis? Basis, ProofProductionVersion? Version, ProofProductionReceipt? Proof,
    IReadOnlyList<ProofProductionVersion> History, IReadOnlyList<ProofProductionReceipt> Responses,
    IReadOnlyList<ProofProductionFile> Files, ProofProductionAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
    internal string WorkRole { get; init; } = "";
}
public sealed record ProofProductionUploadDraft(string PdfPath, bool SourceCompared, bool FormattingOnly, string InternalNote);
public sealed record ProofProductionSendDraft(DateTime Deadline, string Instructions);
public sealed record ProofProductionResult(bool Success, string? Error, ProofProductionSnapshot? Snapshot,
    bool OutcomeUncertain = false, bool ReloadRequired = false);
public enum ProofProductionRecovery { None, RetryPending, ReloadRequired }
