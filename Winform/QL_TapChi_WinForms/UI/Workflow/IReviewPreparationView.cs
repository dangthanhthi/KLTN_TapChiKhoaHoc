using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IReviewPreparationView
{
    event EventHandler? ReloadRequested;
    event EventHandler? UploadAnonymousRequested;
    event EventHandler? InviteRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    int? SelectedFileId { get; }
    ReviewPreparationDraft Draft { get; }
    void BindSnapshot(ReviewPreparationSnapshot snapshot, bool preserveDraft = false);
    void ClearSnapshot();
    void SetBusy(bool busy);
    void SetError(string? message);
}
