using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmQuanLyDoi : IWorkflowWorkspaceView
{
    internal bool WorkspaceMode { get; set; }
    bool IWorkflowWorkspaceView.WorkspaceBusy => _busy;
    bool IWorkflowWorkspaceView.WorkspaceRecovery => _needsReload;
    bool IWorkflowWorkspaceView.WorkspaceDirty => Dirty;
    internal Task LoadWorkspaceAsync() => LoadState(true);
}
