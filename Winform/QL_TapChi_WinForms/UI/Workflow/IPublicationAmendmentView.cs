using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;
public interface IPublicationAmendmentView
{
 event EventHandler? ReloadRequested;event EventHandler? ExecuteRequested;event EventHandler? RetryRequested;event EventHandler? OpenFileRequested;event EventHandler? DownloadFileRequested;
 PublicationAmendmentDraft Draft{get;}string? SelectedFileKey{get;}
 void BindSnapshot(PublicationAmendmentSnapshot snapshot,bool preserveDraft=false);void ClearSnapshot();void SetBusy(bool busy);void SetRecovery(PublicationAmendmentRecovery recovery);void SetError(string? message);void SetOutcome(string? message);
}
