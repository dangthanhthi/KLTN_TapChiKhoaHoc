namespace QL_TapChi_WinForms.Models;

public enum IntakeGroup { NeedsAction = 0, WaitingAuthor = 1 }
public enum IntakeSortField { ReceivedAt, ArticleCode, Title, Author, Field, StatusText, NextActionText }

public sealed record IntakeListFilter(
    IntakeGroup Group = IntakeGroup.NeedsAction,
    string? Search = null,
    int? CategoryId = null,
    DateTime? ReceivedFrom = null,
    DateTime? ReceivedTo = null,
    IntakeSortField SortBy = IntakeSortField.ReceivedAt,
    bool SortDescending = true);

public sealed record IntakeCategory(int Id, string Name);

public sealed record IntakeListItem(
    int ArticleId, string ArticleCode, string Title, string Author,
    int FieldId, string Field, DateTime? ReceivedAt,
    string StatusText, string NextActionText, IntakeGroup Group, WorkflowListState? Work = null,
    string? ScreeningStage = null);

// The snapshot belongs to the session which loaded it. It cannot authorize a mutation.
public sealed class IntakeListSnapshot
{
    public bool Success => Error == null;
    public string? Error { get; }
    public IReadOnlyList<IntakeCategory> Categories { get; }
    internal IReadOnlyList<IntakeArticle> Articles { get; }
    internal int? UserId { get; }
    internal long SessionGeneration { get; }

    internal IntakeListSnapshot(IEnumerable<IntakeArticle> articles, IEnumerable<IntakeCategory> categories,
        int? userId, long sessionGeneration, string? error = null)
    {
        Articles = Array.AsReadOnly(articles.ToArray());
        Categories = Array.AsReadOnly(categories.ToArray());
        UserId = userId;
        SessionGeneration = sessionGeneration;
        Error = error;
    }
}

internal sealed record IntakeArticle(int Id, string Title, string Author, int FieldId, string Field,
    DateTime? ReceivedAt, string Status, IntakeGroup Group, string? ScreeningStage = null, WorkflowListState? Work = null);

public sealed class IntakeListResult
{
    public bool Success => Error == null;
    public string? Error { get; }
    public IReadOnlyList<IntakeListItem> Items { get; }
    public int? NeedsActionCount { get; }
    public int? WaitingAuthorCount { get; }
    public int? VisibleCount => Success ? Items.Count : null;

    internal IntakeListResult(IEnumerable<IntakeListItem> items, int? needsAction, int? waitingAuthor, string? error = null)
    {
        Items = Array.AsReadOnly(items.ToArray());
        NeedsActionCount = needsAction;
        WaitingAuthorCount = waitingAuthor;
        Error = error;
    }
}
