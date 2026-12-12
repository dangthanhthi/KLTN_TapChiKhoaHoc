using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmDuyetPhatHanhSo : IWorkflowWorkspaceView
{
    private readonly WorkflowDraftBaseline _workspaceDraft = new();
    bool IWorkflowWorkspaceView.WorkspaceBusy => _busy;
    bool IWorkflowWorkspaceView.WorkspaceRecovery => _recovery != IssueReleaseRecovery.None;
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
            var access = IssueReleaseService.GetPermissions(_snapshot);
            if (string.IsNullOrEmpty(GetSelectedAction()))
            {
                // Only a single possible action is preselected; Approve/Publish next to Return is the user's choice.
                var possible = new List<RadioButton>();
                if (access.CanPublish || access.CanSchedule) possible.Add(radPublish);
                if (access.CanApprove) possible.Add(radApprove);
                if (access.CanSubmit) possible.Add(radSubmit);
                if (access.CanReturn) possible.Add(radReturn);
                if (possible.Count == 1) possible[0].Checked = true;
            }
        }
        finally { _rendering = rendering; }
        UpdateControlPermissions();
        UpdateFooterButton();
        _workspaceDraft.Accept(Draft);
    }
}
