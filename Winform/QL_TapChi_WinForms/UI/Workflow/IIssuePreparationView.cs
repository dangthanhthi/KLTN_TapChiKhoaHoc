using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;
public interface IIssuePreparationView
{
    event EventHandler? ReloadRequested;
    event EventHandler? SaveRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    IssuePreparationDraft Draft { get; }
    string? SelectedFileKey { get; }
    void BindSnapshot(IssuePreparationSnapshot snapshot,bool preserveDraft=false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(IssuePreparationRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
