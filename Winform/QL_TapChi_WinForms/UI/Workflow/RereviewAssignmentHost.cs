namespace QL_TapChi_WinForms.UI.Workflow;
internal static class RereviewAssignmentHost
{
    internal static Task<bool> OpenAsync(Control owner,int articleId,Action? changed=null) => RereviewWorkspaceHost.OpenAsync(owner,articleId,true,changed);
}
