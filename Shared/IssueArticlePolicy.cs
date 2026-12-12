namespace HuitJournal.Shared;

/// <summary>
/// A nonempty issue may be submitted for editorial approval. The Editor-in-Chief
/// decides whether its contents are sufficient; this is not a journal-wide quota.
/// </summary>
public static class IssueArticlePolicy
{
    public const int DefaultMinimumArticles = 1;

    public static int ResolveMinimum(string? configuredMinimum) =>
        int.TryParse(configuredMinimum, out int minimum) && minimum > 0
            ? minimum : DefaultMinimumArticles;
}
