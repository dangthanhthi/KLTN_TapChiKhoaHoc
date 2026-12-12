using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiTaiPhanBien : IWorkflowWorkspaceView
{
    private readonly WorkflowDraftBaseline _workspaceDraft = new();
    bool IWorkflowWorkspaceView.WorkspaceBusy => _isBusy;
    bool IWorkflowWorkspaceView.WorkspaceRecovery => _recovery != RereviewPackageRecovery.None;
    bool IWorkflowWorkspaceView.WorkspaceDirty => _snapshot != null && _workspaceDraft.IsDirty(Draft);
}
