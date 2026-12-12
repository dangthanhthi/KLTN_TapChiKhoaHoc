using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IRevisionIntakeView
{
    event EventHandler? ReloadRequested;
    event EventHandler? SaveCheckRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    int? SelectedFileId { get; }
    RevisionIntakeDraft Draft { get; }
    void BindSnapshot(RevisionIntakeSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(RevisionIntakeRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
