namespace QL_TapChi_WinForms.Models;

public sealed record ReviewPreparationAccess(bool CanView, bool CanUploadAnonymous, bool CanInvite,
    bool CanDownloadFile, string? BlockReason);
public sealed record ReviewPreparationFile(int FileId, string Name, string Kind, long Size, int? Round);
public sealed record ReviewCandidate(int ReviewerId, string Name, string? Affiliation, string Fields,
    int ActiveWorkload, bool CanSelect, string? UnavailableReason);
public sealed record ReviewPreparationAssignment(int AssignmentId, int ReviewerId, string Name, int? Priority,
    string Status, DateTime? ResponseDue, DateTime? CompletionDue);
public sealed record ReviewPreparationSnapshot(int ArticleId, string ArticleCode, string Title, string Field,
    int Round, int SourceFileId, int? AnonymousFileId, string Stage, string Revision,
    IReadOnlyList<ReviewPreparationFile> Files, IReadOnlyList<ReviewCandidate> Candidates,
    IReadOnlyList<ReviewPreparationAssignment> Assignments, ReviewPreparationAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
}
public sealed record ReviewPreparationDraft(string AnonymousFilePath, bool AuthorsRemoved, bool MetadataRemoved,
    bool ManuscriptChecked, IReadOnlyList<int> ReviewerIds, DateTime? ResponseDue, DateTime? CompletionDue);
public sealed record ReviewPreparationResult(bool Success, string? Error, ReviewPreparationSnapshot? Snapshot);
public sealed record ReviewPreparationQueueItem(int ArticleId, string ArticleCode, string Title, string Field);
