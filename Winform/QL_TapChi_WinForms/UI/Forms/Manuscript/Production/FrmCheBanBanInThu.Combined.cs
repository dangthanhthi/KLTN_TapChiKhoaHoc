using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmCheBanBanInThu : IProofProductionCombinedView
{
    public event EventHandler? UploadAndSendRequested;
    public void RestoreSendDraft(ProofProductionSendDraft draft)
    { dtpDeadline.Value = draft.Deadline; txtSendInstructions.Text = draft.Instructions; }

    private void OnUploadAndSendClicked(object? sender, EventArgs e)
    {
        if (!ValidateUploadInput() || !ValidateSendInput(requireSavedPdf: false)) return;
        var source = _snapshot!; var upload = UploadDraft; var send = SendDraft;
        using var dialog = new FrmXacNhanCheBan(source, "UploadAndSend", upload, send);
        _activeConfirmDialog = dialog;
        try
        {
            if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK && dialog.HasConfirmedPdf
                && ConfirmationCurrent(source, upload, send, "UploadAndSend"))
                UploadAndSendRequested?.Invoke(this, EventArgs.Empty);
        }
        finally { _activeConfirmDialog = null; }
    }
}
