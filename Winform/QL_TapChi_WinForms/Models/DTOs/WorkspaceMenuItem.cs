namespace QL_TapChi_WinForms.Models;

public enum WorkspaceSection
{
    EditorOverview, Intake, PeerReview, Revisions, Copyediting, IssuePreparation, Correspondence,
    EicOverview, Decisions, Disputes, ProductionDossiers, IssueApproval, Published, Categories,
    AdminOverview, Accounts, AuditLog, Operations, Backups, Reports, InvitationTemplates
}

// Availability describes desktop integration, not a grant of authority by the server.
public enum WorkspaceAvailability { Available, Limited, Unavailable }

public sealed record WorkspaceMenuItem(
    WorkspaceSection Section, string TitleVi, string TitleEn,
    WorkspaceAvailability Availability = WorkspaceAvailability.Available,
    string? LimitationVi = null, string? LimitationEn = null)
{
    public bool CanNavigate => Availability != WorkspaceAvailability.Unavailable;
    public string GetTitle(string? language) => language == "en" ? TitleEn : TitleVi;
    public string? GetLimitation(string? language) => language == "en" ? LimitationEn : LimitationVi;
}

public sealed class WorkspaceDataResult<T>
{
    public bool Success => Error == null;
    public IReadOnlyList<T> Items { get; }
    public string? Error { get; }

    private WorkspaceDataResult(IReadOnlyList<T> items, string? error) => (Items, Error) = (items, error);
    public static WorkspaceDataResult<T> Loaded(IEnumerable<T> items) => new(Array.AsReadOnly(items.ToArray()), null);
    public static WorkspaceDataResult<T> Failed(string error) => new(Array.Empty<T>(), error);
}
