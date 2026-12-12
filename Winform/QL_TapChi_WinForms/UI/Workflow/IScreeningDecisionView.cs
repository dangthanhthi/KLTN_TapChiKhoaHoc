using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

/// <summary>Presentation contract for the EIC preliminary decision, separate from post-review decisions.</summary>
public interface IScreeningDecisionView
{
    event EventHandler? ReloadRequested;
    event EventHandler? DecideRequested;
    event EventHandler? OpenFileRequested;
    event EventHandler? DownloadFileRequested;
    string? SelectedFileKey { get; }
    string? DecisionCode { get; }
    string DecisionReason { get; }
    void BindDossier(ScreeningDossierSnapshot snapshot, ScreeningServerDocument document, ScreeningDecisionAccess access);
    void BindDecisionResult(ScreeningServerDocument document, ScreeningDecisionAccess access);
    void ClearDossier();
    void SetBusy(bool busy);
    void SetError(string? message);
}
