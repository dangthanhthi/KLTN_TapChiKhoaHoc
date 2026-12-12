using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;
public interface IMailOperationsView
{
 event EventHandler? ReloadRequested;event EventHandler? ExecuteRequested;event EventHandler? RetryRequested;event EventHandler? SelectionChanged;
 MailOperationDraft Draft{get;}Guid? SelectedMailId{get;}
 void BindRows(IReadOnlyList<MailOperationRow> rows);
 void BindSnapshot(MailOperationSnapshot snapshot,bool preserveDraft=false);void ClearSnapshot();void SetBusy(bool busy);void SetRecovery(MailOperationRecovery recovery);void SetError(string? message);void SetOutcome(string? message);
}
