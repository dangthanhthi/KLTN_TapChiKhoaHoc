namespace QL_TapChi_WinForms.Models;

public sealed record IssuePaginationRow(int ArticleId, string ArticleCode, string Title, int PdfPageCount,
    int StartPage, int EndPage, int? PreviousStartPage, int? PreviousEndPage, string EvidenceRevision, string PdfHash);
public sealed record IssuePaginationPreview(int IssueId, string Revision, int StartPage, int TotalPages,
    IReadOnlyList<IssuePaginationRow> Rows);
public sealed record IssuePaginationResult(bool Success, string? Error, IssuePaginationPreview? Preview);
