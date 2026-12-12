namespace QL_TapChi_WinForms.UI.Workflow;
internal static class IssuePreparationHost
{
    internal static Task<bool> OpenAsync(Control owner,int issueId,int? articleId=null,Action? onChanged=null) => IssueWorkspaceHost.OpenAsync(owner,issueId,false,articleId,onChanged);
}
