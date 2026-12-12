using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IInitialReviewDecisionView
{
    event EventHandler? ReloadRequested;
    event EventHandler? SaveProposalRequested;
    event EventHandler? SubmitRequested;
    event EventHandler? DecideRequested;
    event EventHandler? RetryRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    int? SelectedFileId { get; }
    InitialReviewProposalDraft ProposalDraft { get; }
    InitialReviewDecisionDraft DecisionDraft { get; }
    void BindSnapshot(InitialReviewDecisionSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(InitialReviewDecisionRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
