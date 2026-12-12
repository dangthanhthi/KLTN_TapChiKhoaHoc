using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;
public interface IConcernView
{
 event EventHandler? ReloadRequested;event EventHandler? ExecuteRequested;event EventHandler? RetryRequested;event EventHandler? OpenFileRequested;event EventHandler? DownloadFileRequested;
 ConcernDraft Draft{get;}string? SelectedFileKey{get;}
 void BindSnapshot(ConcernSnapshot snapshot,bool preserveDraft=false);void ClearSnapshot();void SetBusy(bool busy);void SetRecovery(ConcernRecovery recovery);void SetError(string? message);void SetOutcome(string? message);
}
