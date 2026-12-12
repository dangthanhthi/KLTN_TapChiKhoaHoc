using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;
public interface IIssueReleaseView
{
    event EventHandler? ReloadRequested;
    event EventHandler? ExecuteRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    IssueReleaseDraft Draft { get; }
    string? SelectedFileKey { get; }
    void BindSnapshot(IssueReleaseSnapshot snapshot,bool preserveDraft=false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(IssueReleaseRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
