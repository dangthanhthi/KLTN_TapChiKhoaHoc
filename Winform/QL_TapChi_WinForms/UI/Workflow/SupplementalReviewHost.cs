using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class SupplementalReviewHost
{
    internal static async Task<bool> OpenAsync(Control owner, int articleId, bool allowProposalNavigation = true,Action? changed=null,
        Func<QL_TapChi_WinForms.Models.SupplementalReviewSnapshot, bool>? matchesSource = null)
    {
        if (owner.IsDisposed || articleId <= 0 || !SupplementalReviewService.CanOpen) return false;
        int? actor = AuthService.CurrentUser?.MaNguoiDung; var role = AuthService.CurrentWorkRole;
        long session = JournalApiClient.CurrentSessionGeneration;
        bool Current() => !owner.IsDisposed && actor == AuthService.CurrentUser?.MaNguoiDung
            && role == AuthService.CurrentWorkRole && session == JournalApiClient.CurrentSessionGeneration;
        var read = await Task.Run(() => SupplementalReviewService.Read(articleId));
        bool opened = false, openInitial = false, openRevision = false;
        await RereviewPackageHost.OnUiAsync(owner, () => {
            if (!Current()) return;
            if (!read.Success || !SupplementalReviewService.GetPermissions(read.Snapshot).CanView)
            {
                MessageBox.Show(owner, read.Error ?? read.Snapshot?.Access.BlockReason,
                    LanguageService.CurrentLanguage == "en" ? "Supplemental review" : "Phản biện bổ sung", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (!SupplementalReviewService.IsCurrent(read.Snapshot!)) return;
            if (matchesSource != null && !matchesSource(read.Snapshot!))
            {
                MessageBox.Show(owner, LanguageService.CurrentLanguage == "en"
                    ? "The proposal or available action has changed. Reload the dossier."
                    : "Tờ trình hoặc thao tác được phép đã thay đổi. Hãy tải lại hồ sơ.",
                    LanguageService.CurrentLanguage == "en" ? "Supplemental review" : "Phản biện bổ sung",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            using var form = new FrmPhanBienBoSung();
            using var presenter = new SupplementalReviewPresenter(form, articleId);
            bool navigating = false;
            form.MonitoringRequested += async (_, _) => {
                if (navigating || !Current()) return;
                navigating = true;
                bool monitoringChanged=false;
                try {
                    var latest = await Task.Run(() => SupplementalReviewService.Read(articleId));
                    await RereviewPackageHost.OnUiAsync(form, () => {
                        if (!Current() || !latest.Success || !SupplementalReviewService.GetPermissions(latest.Snapshot).CanMonitor) return;
                        using var monitoring = new FrmTheoDoiPhanBien();
                        using var progress = new ReviewMonitoringPresenter(monitoring, articleId);
                        monitoring.Shown += async (_, _) => await progress.LoadAsync(); monitoring.ShowDialog(form);
                        monitoringChanged=progress.ParentRefreshRequired||monitoring.ParentRefreshRequired;
                    });
                    if (Current() && !form.IsDisposed&&monitoringChanged) await presenter.LoadAsync();
                }
                finally { navigating = false; }
            };
            bool openProposal = false;
            form.ProposalRequested += (_, _) => {
                if (navigating || !Current()) return;
                if(!allowProposalNavigation)changed?.Invoke();
                openProposal = allowProposalNavigation; form.Close();
            };
            var initialLoad = presenter.LoadAsync(read.Snapshot!);
            form.Shown += async (_, _) => await initialLoad;
            form.ShowDialog(owner.FindForm()); opened = true;
            if(Current()&&presenter.ParentRefreshRequired)changed?.Invoke();
            if (!openProposal || !Current()) return;
            if (read.Snapshot!.Basis?.ProposalKind == "InitialReviewProposal")
                openInitial = true;
            else openRevision = true;
        });
        if (openInitial && Current()) await InitialReviewDecisionHost.OpenAsync(owner, articleId, changed);
        if (openRevision && Current()) await RevisionWorkspaceHost.OpenAsync(owner, articleId, true, changed);
        return opened;
    }
}
