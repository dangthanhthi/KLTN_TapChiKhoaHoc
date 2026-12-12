namespace QL_TapChi_WinForms.Services;

public enum JournalWorkRole { None, Editor, EditorInChief, Administrator }

public static class WorkRolePolicy
{
    public static JournalWorkRole Resolve(bool signedIn, string? activeMode, bool hasEditorRole, bool hasEicRole, bool hasAdminRole)
    {
        if (!signedIn) return JournalWorkRole.None;
        return activeMode switch
        {
            "Editor" when hasEditorRole => JournalWorkRole.Editor,
            "EIC" when hasEicRole => JournalWorkRole.EditorInChief,
            "Admin" when hasAdminRole => JournalWorkRole.Administrator,
            _ => JournalWorkRole.None
        };
    }

    public static bool CanManageEditorial(JournalWorkRole role) => role is JournalWorkRole.Editor or JournalWorkRole.EditorInChief;
    public static bool CanMakeAcademicDecision(JournalWorkRole role) => role == JournalWorkRole.EditorInChief;
    public static bool CanManageAccounts(JournalWorkRole role) => role == JournalWorkRole.Administrator;
}
