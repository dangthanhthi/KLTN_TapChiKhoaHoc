namespace HuitJournal.Shared;

public static class EditorialFeatureScope
{
    public static bool ExtendedEditorialWorkflows { get; set; } = false;
    public static int ExtendedWorkflowVersion => ExtendedEditorialWorkflows ? 1 : 0;
    public const string RemovedWorkflowMessage = "Chức năng này đã được bỏ khỏi phạm vi ứng dụng.";
    public static IReadOnlyList<string> RetiredMailKinds { get; } = Array.AsReadOnly(new[]
        { "YeuCauRutBai", "KetQuaRutBai", "ConcernResolution", "PublicationAmendment" });

    public static void RequireExtendedWorkflows()
    {
        if (!ExtendedEditorialWorkflows) throw new InvalidOperationException(RemovedWorkflowMessage);
    }
}
