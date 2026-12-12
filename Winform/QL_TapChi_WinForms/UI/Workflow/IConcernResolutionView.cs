using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;
public interface IConcernResolutionView
{
 event EventHandler? ReloadRequested;event EventHandler? ExecuteRequested;event EventHandler? RetryRequested;event EventHandler? OpenFileRequested;event EventHandler? DownloadFileRequested;
 ConcernResolutionDraft Draft{get;}string? SelectedFileKey{get;}
 void BindSnapshot(ConcernResolutionSnapshot snapshot,bool preserveDraft=false);void ClearSnapshot();void SetBusy(bool busy);void SetRecovery(ConcernResolutionRecovery recovery);void SetError(string? message);void SetOutcome(string? message);
}
