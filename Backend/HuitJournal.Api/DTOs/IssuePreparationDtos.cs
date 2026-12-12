using System.ComponentModel.DataAnnotations;
namespace HuitJournal.Api.DTOs;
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
    IReadOnlyList<IssuePreparationFinding> Findings, IssuePreparationAccess Access);
public sealed class IssuePreparationCommand
{
    public Guid RequestId { get; set; }
    [Required,MaxLength(128)] public string ExpectedRevision { get; set; } = "";
    [Required,MaxLength(20)] public string WorkRole { get; set; } = "Editor";
    public bool ProofsChecked { get; set; }
    [Required,MaxLength(2000)] public string Note { get; set; } = "";
    [Required] public List<IssuePreparationRow> Rows { get; set; } = new();
}
