using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;
public interface IWithdrawalView
{
    event EventHandler? ReloadRequested;
    event EventHandler? ExecuteRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    WithdrawalDraft Draft { get; }
    string? SelectedFileKey { get; }
    void BindSnapshot(WithdrawalSnapshot snapshot,bool preserveDraft=false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(WithdrawalRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
