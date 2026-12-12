using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiSoTapChi : IWorkflowWorkspaceView
{
    bool IWorkflowWorkspaceView.WorkspaceBusy => _busy;
    bool IWorkflowWorkspaceView.WorkspaceRecovery => _recovery != IssuePreparationRecovery.None;
    bool IWorkflowWorkspaceView.WorkspaceDirty => _snapshot != null && (_dirty || HasUnappliedPages());
}
