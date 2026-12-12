using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class InitialReviewDecisionHost
{
    internal static async Task<bool> OpenAsync(Control owner, int articleId, Action? changed=null)
    {
        if (owner.IsDisposed || articleId <= 0 || !InitialReviewDecisionService.CanOpen) return false;
        int? actor = AuthService.CurrentUser?.MaNguoiDung; var role = AuthService.CurrentWorkRole;
        long session = JournalApiClient.CurrentSessionGeneration;
        bool Current() => !owner.IsDisposed && actor == AuthService.CurrentUser?.MaNguoiDung
            && role == AuthService.CurrentWorkRole && session == JournalApiClient.CurrentSessionGeneration;
        var read = await Task.Run(() => InitialReviewDecisionService.Read(articleId));
        bool opened = false;
        await RereviewPackageHost.OnUiAsync(owner, () => {
            if (!Current()) return;
            if (!read.Success || !InitialReviewDecisionService.GetPermissions(read.Snapshot).CanView)
            {
                MessageBox.Show(owner, read.Error ?? read.Snapshot?.Access.BlockReason,
                    LanguageService.CurrentLanguage == "en" ? (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? "Post-review decision" : "Post-review proposal") : (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? "Ra quyết định sau phản biện" : "Tờ trình sau phản biện"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!InitialReviewDecisionService.IsCurrent(read.Snapshot!)) return;
            using var form = new FrmToTrinhSauPhanBien();
            using var presenter = new InitialReviewDecisionPresenter(form, articleId);
            form.Shown += async (_, _) => await presenter.LoadAsync(read.Snapshot!);
            form.ShowDialog(owner.FindForm()); opened = true;
            if(Current()&&presenter.ParentRefreshRequired)changed?.Invoke();
        });
        return opened;
    }
}
