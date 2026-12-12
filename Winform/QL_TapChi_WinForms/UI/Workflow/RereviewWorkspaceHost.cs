using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class RereviewWorkspaceHost
{
    internal static async Task<bool> OpenAsync(Control owner, int articleId, bool assignment = false, Action? changed = null)
    {
        if (owner.IsDisposed || articleId <= 0 || !RereviewPackageService.CanOpen) return false;
        var pin = new NguoiDungService.SelfProfilePin();
        var read = await Task.Run(() => RereviewPackageService.Read(articleId));
        if (owner.IsDisposed || !pin.IsCurrent) return false;
        // The package cannot be prepared before the revision check; open that step instead of a blocked package.
        if (!assignment && read.Success && read.Snapshot != null && !RereviewPackageService.GetPermissions(read.Snapshot).CanUpload
            && await Task.Run(() => { var intake = RevisionIntakeService.Read(articleId); return intake.Success && RevisionWorkspaceHost.NeedsCheck(intake.Snapshot); }))
            return !owner.IsDisposed && pin.IsCurrent && await RevisionWorkspaceHost.OpenAsync(owner, articleId, false, changed);
        bool opened = false;
        await RereviewPackageHost.OnUiAsync(owner, () => {
            if (owner.IsDisposed || !pin.IsCurrent) return;
            if (!read.Success || read.Snapshot?.DecisionId == null || !RereviewPackageService.GetPermissions(read.Snapshot).CanView)
            { MessageBox.Show(owner, read.Error ?? read.Snapshot?.Access.BlockReason ?? "Chưa có quyết định yêu cầu tái phản biện.", LanguageService.CurrentLanguage == "en" ? "Re-review" : "Tái phản biện"); return; }
            using var workspace = Create(articleId, assignment);
            workspace.ShowDialog(owner.FindForm()); opened = true;
            if (pin.IsCurrent && workspace.ParentRefreshRequired) changed?.Invoke();
        });
        return opened;
    }
    internal static FrmWorkflowWorkspace Create(int articleId, bool assignment = false)
    {
        var workspace = new FrmWorkflowWorkspace("Tái phản biện", "Re-review");
        workspace.AddPage("package", "Hồ sơ gửi phản biện", "Re-review files", () => {
            var form = new FrmChuanBiTaiPhanBien();
            var presenter = new RereviewPackagePresenter(form, articleId);
            form.AssignmentRequested += async (_, _) => await workspace.SelectAsync("assignment");
            return Task.FromResult(new WorkflowWorkspacePart(form, presenter, () => presenter.LoadAsync(), () => presenter.ParentRefreshRequired));
        });
        workspace.AddPage("assignment", "Danh sách chuyên gia", "Reviewer roster", () => {
            var form = new FrmPhanCongTaiPhanBien();
            var presenter = new RereviewAssignmentPresenter(form, articleId);
            form.ViewPackageRequested += async (_, _) => await workspace.SelectAsync("package");
            form.MonitoringRequested += async (_, _) => {
                var read = await Task.Run(() => RereviewAssignmentService.Read(articleId));
                if (!workspace.ScopeCurrent || !read.Success || !RereviewAssignmentService.GetPermissions(read.Snapshot).CanMonitor) return;
                using var monitoring = new FrmTheoDoiPhanBien();
                using var progress = new ReviewMonitoringPresenter(monitoring, articleId);
                monitoring.Shown += async (_, _) => await progress.LoadAsync();
                monitoring.ShowDialog(workspace);
                if (workspace.ScopeCurrent && (progress.ParentRefreshRequired || monitoring.ParentRefreshRequired)) await presenter.LoadAsync();
            };
            return Task.FromResult(new WorkflowWorkspacePart(form, presenter, presenter.LoadAsync, () => presenter.ParentRefreshRequired));
        });
        workspace.StartAt(assignment ? "assignment" : "package");
        return workspace;
    }
}
