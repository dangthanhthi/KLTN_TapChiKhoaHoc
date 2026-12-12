using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IRereviewPackageView
{
    event EventHandler? ReloadRequested;
    event EventHandler? SavePackageRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    string? SelectedFileKey { get; }
    RereviewPackageDraft Draft { get; }
    void BindSnapshot(RereviewPackageSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(RereviewPackageRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
