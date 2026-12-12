namespace HuitJournal.Api.DTOs;

public sealed record IssuePaginationRow(int ArticleId, string ArticleCode, string Title, int PdfPageCount,
    int StartPage, int EndPage, int? PreviousStartPage, int? PreviousEndPage, string EvidenceRevision, string PdfHash);
public sealed record IssuePaginationPreview(int IssueId, string Revision, int StartPage, int TotalPages,
    IReadOnlyList<IssuePaginationRow> Rows);
