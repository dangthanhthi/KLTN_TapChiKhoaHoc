using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmTiepNhanVuViec : IWorkflowWorkspaceView
{
    private readonly WorkflowDraftBaseline _workspaceDraft = new();
    bool IWorkflowWorkspaceView.WorkspaceBusy => _busy;
    bool IWorkflowWorkspaceView.WorkspaceRecovery => _recovery != ConcernRecovery.None;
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
            var access = ConcernService.GetPermissions(_snapshot);
            if (!ConcernService.Permitted(_snapshot, GetSelectedAction()))
            {
                if (access.CanSave) radSave.Checked = true;
                else if (access.CanSubmit && !IsDirtyComparedToSavedVersion() && cboAuthorities.Items.Count > 0) radSubmit.Checked = true;
                else if (access.CanReturn) radReturn.Checked = true;
                else if (access.CanAssess) radAssess.Checked = true;
            }
        }
        finally { _rendering = rendering; }
        UpdateControlPermissions();
        UpdateFooterButton();
        _workspaceDraft.Accept(Draft);
    }
}
