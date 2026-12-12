using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.UI.Workflow;

public interface IProofProductionView
{
    event EventHandler? ReloadRequested;
    event EventHandler? UploadRequested;
    event EventHandler? SendRequested;
    event EventHandler? CompleteRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    ProofProductionUploadDraft UploadDraft { get; }
    ProofProductionSendDraft SendDraft { get; }
    string? SelectedFileKey { get; }
    void BindSnapshot(ProofProductionSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(ProofProductionRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
