using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmSoTapChiDialog : IWorkflowWorkspaceView
{
    internal bool WorkspaceMetadataMode { get; set; }
    public int? SavedIssueId { get; private set; }
    private readonly WorkflowDraftBaseline _workspaceMetadata = new();
    private object MetadataDraft => new { Title = txtTenSo.Text.Trim(), Volume = numTap.Value, Number = numSo.Value,
        Year = numNam.Value, Planned = chkCoPhatHanh.Checked,
        Date = chkCoPhatHanh.Checked ? dtpPhatHanh.Value.Date : (DateTime?)null, Cover = _selectedCoverPath };
    bool IWorkflowWorkspaceView.WorkspaceBusy => _metadataLoading || _metadataSaving;
    bool IWorkflowWorkspaceView.WorkspaceRecovery => _loadFailed;
    bool IWorkflowWorkspaceView.WorkspaceDirty => !_loadFailed && _workspaceMetadata.IsDirty(MetadataDraft);
    internal Task LoadWorkspaceMetadataAsync() => LoadMetadataAsync();
}
