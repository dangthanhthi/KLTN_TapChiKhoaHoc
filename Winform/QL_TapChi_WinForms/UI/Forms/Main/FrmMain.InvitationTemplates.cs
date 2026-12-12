using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmMain
{
    private bool _invitationTemplatesOpen;

    private void OpenInvitationTemplates()
    {
        if (_invitationTemplatesOpen || IsDisposed || !InvitationTemplateService.CanOpen) return;
        _invitationTemplatesOpen = true;
        try
        {
            using var form = new FrmMauThuMoiPhanBien();
            form.ShowDialog(this);
        }
        finally { _invitationTemplatesOpen = false; }
    }
}
