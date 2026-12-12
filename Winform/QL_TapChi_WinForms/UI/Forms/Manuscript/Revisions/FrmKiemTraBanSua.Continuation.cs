using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmKiemTraBanSua
{
    private void UpdateProposalContinuation()
    {
        bool editor = AuthService.CurrentWorkRole == JournalWorkRole.Editor;
        var permissions = RevisionIntakeService.GetPermissions(_snapshot);
        bool available = editor && permissions.CanView && !_isBusy && _recovery == RevisionIntakeRecovery.None;
        btnSaveAndOpenProposal.Visible = editor && permissions.CanSaveCheck;
        btnSaveAndOpenProposal.Enabled = available && permissions.CanSaveCheck;
        var saved = _snapshot?.Checks.Where(c => c.SubmissionId == _snapshot.SubmissionId)
            .OrderByDescending(c => c.AtUtc).FirstOrDefault();
        btnOpenProposal.Visible = editor && permissions.CanView && saved != null;
        btnOpenProposal.Enabled = available && saved != null && Draft == saved.Draft;
        bool isEn = LanguageService.CurrentLanguage == "en";
        btnOpenProposal.Text = !permissions.CanSaveCheck
            ? (isEn ? "View revision proposal" : "Xem tờ trình bản sửa")
            : (isEn ? "Prepare revision proposal" : "Lập tờ trình bản sửa");
    }
}
