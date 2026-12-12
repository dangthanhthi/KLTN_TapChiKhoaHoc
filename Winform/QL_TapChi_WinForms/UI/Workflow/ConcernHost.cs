namespace QL_TapChi_WinForms.UI.Workflow;
internal static class ConcernHost
{
    internal static Task<bool> OpenAsync(Control owner,int id,Action? changed=null) => ConcernWorkspaceHost.OpenAsync(owner,id,false,changed);
}
