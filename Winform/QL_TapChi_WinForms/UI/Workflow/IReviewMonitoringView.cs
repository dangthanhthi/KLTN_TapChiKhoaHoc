using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IReviewMonitoringView
{
    event EventHandler? ReloadRequested;
    event EventHandler? RemindRequested;
    event EventHandler? ExtendResponseRequested;
    event EventHandler? ExtendReviewRequested;
    event EventHandler? ReplaceWithReserveRequested;
    event EventHandler? RetryRequested;
    int? SelectedAssignmentId { get; }
    ReviewMonitoringDraft Draft { get; }
    void BindSnapshot(ReviewMonitoringSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetRecovery(ReviewMonitoringRecovery recovery);
    void SetError(string? message);
    void SetOutcome(string? message);
}
