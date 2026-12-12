namespace QL_TapChi_WinForms.Models;

public sealed record RereviewPackageFile(string Key, string Name, string Kind, long Size);
public sealed record RereviewPackageReceipt(Guid Id, Guid DecisionId, Guid SubmissionId, int SourceReviewRound,
    int TargetReviewRound, int CleanFileId, int ResponseFileId, Guid CheckId, string BasisHash,
    int EditorId, string EditorName, DateTime AtUtc, Guid ManuscriptFileId, Guid AnonymousResponseFileId,
    string ManuscriptHash, string ResponseHash);
public sealed record RereviewPackageAccess(bool CanView, bool CanUpload, bool CanDownload, string? BlockReason);
public sealed record RereviewPackageSnapshot(int ArticleId, string ArticleCode, string Title, string ArticleStatus,
    string Stage, string Revision, Guid? DecisionId, Guid? SubmissionId, int SourceReviewRound, int TargetReviewRound,
    int? CleanFileId, int? ResponseFileId, string Instructions, DateTime? DecisionAtUtc,
    RereviewPackageReceipt? Package, bool PackageCurrent, IReadOnlyList<RereviewPackageFile> Files, RereviewPackageAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
    internal string WorkRole { get; init; } = "";
}
public sealed record RereviewPackageDraft(string ManuscriptPath, string ResponsePath,
    bool AuthorsRemoved, bool MetadataRemoved, bool ResponseAnonymized, bool ContentMatched);
public sealed record RereviewPackageResult(bool Success, string? Error, RereviewPackageSnapshot? Snapshot,
    bool OutcomeUncertain = false, bool ReloadRequired = false);
public enum RereviewPackageRecovery { None, RetryPending, ReloadRequired }
