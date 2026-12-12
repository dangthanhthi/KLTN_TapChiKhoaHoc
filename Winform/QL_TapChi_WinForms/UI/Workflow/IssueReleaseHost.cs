namespace QL_TapChi_WinForms.UI.Workflow;
internal static class IssueReleaseHost
{
    internal static Task<bool> OpenAsync(Control owner,int issueId,Action? changed=null) => IssueWorkspaceHost.OpenAsync(owner,issueId,true,null,changed);
}
