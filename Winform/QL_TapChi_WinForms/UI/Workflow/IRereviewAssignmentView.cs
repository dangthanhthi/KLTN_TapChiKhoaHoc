using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IRereviewAssignmentView
{
    event EventHandler? ReloadRequested;
    event EventHandler? ProposeRequested;
    event EventHandler? ApproveRequested;
    event EventHandler? ReturnRequested;
    event EventHandler? InviteRequested;
    event EventHandler? RetryRequested;
    event EventHandler? ViewPackageRequested;
    event EventHandler? MonitoringRequested;
    RereviewAssignmentDraft Draft { get; }
    void BindSnapshot(RereviewAssignmentSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(RereviewAssignmentRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
