using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmGiaiQuyetVuViec : IWorkflowWorkspaceView
{
    private readonly WorkflowDraftBaseline _workspaceDraft = new();
    bool IWorkflowWorkspaceView.WorkspaceBusy => _busy;
    bool IWorkflowWorkspaceView.WorkspaceRecovery => _recovery != ConcernResolutionRecovery.None;
    bool IWorkflowWorkspaceView.WorkspaceDirty => _snapshot != null && _workspaceDraft.IsDirty(Draft);

    private void AcceptWorkspaceDraft()
    {
        if (_snapshot == null) return;
        // Parent tabs and the presenter may still be disabled while binding.
        // Resolve the normal default from access before recording a clean draft.
        bool rendering = _rendering;
        _rendering = true;
        try
        {
            var access = ConcernResolutionService.GetPermissions(_snapshot);
            if (!radSave.Checked && !radSubmit.Checked && !radReturn.Checked && !radDecide.Checked)
            {
                if (access.CanSave) radSave.Checked = true;
                else if (access.CanSubmit && !IsDirtyComparedToSavedVersion() && cboAuthorities.Items.Count > 0) radSubmit.Checked = true;
                else if (access.CanReturn) radReturn.Checked = true;
                else if (access.CanDecide) radDecide.Checked = true;
            }
        }
        finally { _rendering = rendering; }
        UpdateControlPermissions();
        UpdateFooterButton();
        _workspaceDraft.Accept(Draft);
    }
}
