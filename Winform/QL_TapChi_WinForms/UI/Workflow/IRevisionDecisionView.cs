using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IRevisionDecisionView
{
    event EventHandler? ReloadRequested;
    event EventHandler? SaveProposalRequested;
    event EventHandler? SubmitRequested;
    event EventHandler? DecideRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    int? SelectedFileId { get; }
    RevisionProposalDraft ProposalDraft { get; }
    RevisionDecisionDraft DecisionDraft { get; }
    void BindSnapshot(RevisionDecisionSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(RevisionDecisionRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
