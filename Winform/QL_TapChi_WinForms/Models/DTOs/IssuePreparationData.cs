namespace QL_TapChi_WinForms.Models;

public sealed record IssuePreparationRow(int ArticleId, int? StartPage, int? EndPage, string EvidenceRevision);
public sealed record IssuePreparationArticle(int ArticleId, string ArticleCode, string Title, string Status, int? IssueId,
    int? StartPage, int? EndPage, string? Doi, string DoiState, Guid? ProofVersionId, int? ProofNumber,
    string? PdfName, string? PdfHash, string? FileKey, string EvidenceRevision, bool CanSelect, string? UnavailableReason);
public sealed record IssuePreparationVersion(Guid Id, int IssueId, int Number, int EditorId, string EditorName, DateTime AtUtc,
    string IssueTitle, int Volume, int IssueNumber, int Year, DateTime? PlannedDate, bool ProofsChecked, string Note,
    IReadOnlyList<IssuePreparationArticle> Articles);
public sealed record IssuePreparationFinding(string Code, string Message, int? ArticleId);
public sealed record IssuePreparationAccess(bool CanView, bool CanSave, bool CanDownloadFile, string? BlockReason);
public sealed record IssuePreparationSnapshot(int IssueId, string Title, int Volume, int Number, int Year,
    DateTime? PlannedDate, string Status, string Stage, string Revision, bool ContentsComplete,
    IReadOnlyList<IssuePreparationRow> Rows, IReadOnlyList<IssuePreparationArticle> Candidates,
    IssuePreparationVersion? Version, IReadOnlyList<IssuePreparationVersion> History,
    IReadOnlyList<IssuePreparationFinding> Findings, IssuePreparationAccess Access)
{
    internal int? ActorId { get; init; }
    internal long SessionGeneration { get; init; }
    internal long RoleGeneration { get; init; }
    internal string WorkRole { get; init; } = "";
}
public sealed record IssuePreparationDraft(IReadOnlyList<IssuePreparationRow> Rows, bool ProofsChecked, string Note);
public sealed record IssuePreparationResult(bool Success, string? Error, IssuePreparationSnapshot? Snapshot, bool OutcomeUncertain=false, bool ReloadRequired=false);
public enum IssuePreparationRecovery { None, RetryPending, ReloadRequired }
