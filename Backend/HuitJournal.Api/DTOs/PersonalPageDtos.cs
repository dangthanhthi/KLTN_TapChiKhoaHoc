namespace HuitJournal.Api.DTOs;

public sealed record AuthorSummaryDto(int Total, int Progress, int Published, int Revising, int Reviewing);
public sealed record AuthorPageDto(List<BaiBaoListItemDto> Items, int Total, int Page, int PageSize, AuthorSummaryDto Summary);
public sealed record ReviewerSummaryDto(int Active, int Due, int Overdue, int Done);
public sealed record ReviewerPageDto(List<PhanCongListItemDto> Items, int Total, int Page, int PageSize, ReviewerSummaryDto Summary);
