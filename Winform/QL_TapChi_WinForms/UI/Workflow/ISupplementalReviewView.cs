using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface ISupplementalReviewView
{
    event EventHandler? ReloadRequested;
    event EventHandler? ProposeRequested;
    event EventHandler? ApproveRequested;
    event EventHandler? ReturnRequested;
    event EventHandler? InviteRequested;
    event EventHandler? CancelRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    event EventHandler? MonitoringRequested;
    event EventHandler? ProposalRequested;
    SupplementalReviewDraft Draft { get; }
    string DecisionReason { get; }
    string? SelectedFileKey { get; }
    void BindSnapshot(SupplementalReviewSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(SupplementalReviewRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
