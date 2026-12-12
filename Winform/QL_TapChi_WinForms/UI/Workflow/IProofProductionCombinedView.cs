using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Workflow;

public interface IProofProductionCombinedView
{
    event EventHandler? UploadAndSendRequested;
    void RestoreSendDraft(ProofProductionSendDraft draft);
}
