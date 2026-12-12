using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class IssueWorkspaceHost
{
    internal static async Task<bool> OpenAsync(Control owner, int issueId, bool release = false, int? articleId = null, Action? changed = null)
    {
        if (owner.IsDisposed || issueId <= 0 || !IssuePreparationService.CanOpen) return false;
        var pin = new NguoiDungService.SelfProfilePin();
        var read = await Task.Run(() => IssuePreparationService.Read(issueId));
        // A release-only authority need not be granted preparation access.
        if (owner.IsDisposed || !pin.IsCurrent) return false;
        if ((!read.Success || !IssuePreparationService.GetPermissions(read.Snapshot).CanView) && release)
        {
            var authorityRead = await Task.Run(() => IssueReleaseService.Read(issueId));
            if (owner.IsDisposed || !pin.IsCurrent) return false;
            if (!authorityRead.Success || !IssueReleaseService.GetPermissions(authorityRead.Snapshot).CanView) return false;
        }
        else if (!read.Success || !IssuePreparationService.GetPermissions(read.Snapshot).CanView)
        {
            await RereviewPackageHost.OnUiAsync(owner, () => { if (pin.IsCurrent && !owner.IsDisposed) MessageBox.Show(owner, read.Error ?? read.Snapshot?.Access.BlockReason, "Số tạp chí"); });
            return false;
        }
        bool opened = false;
        await RereviewPackageHost.OnUiAsync(owner, () => {
            if (!pin.IsCurrent || owner.IsDisposed) return;
            using var workspace = Create(issueId, release, articleId);
            workspace.ShowDialog(owner.FindForm()); opened = true;
            if (pin.IsCurrent && workspace.ParentRefreshRequired) changed?.Invoke();
        });
        return opened;
    }

    internal static FrmWorkflowWorkspace Create(int issueId, bool release = false, int? articleId = null)
    {
        var workspace = new FrmWorkflowWorkspace("Quản lý số tạp chí", "Journal issue dossier");
        workspace.AddPage("metadata", "Thông tin số", "Issue information", () => {
            var form = new FrmSoTapChiDialog(new SoTapChi { MaSoTapChi = issueId }) { WorkspaceMetadataMode = true };
            return Task.FromResult(new WorkflowWorkspacePart(form, null, form.LoadWorkspaceMetadataAsync, () => form.SavedIssueId.HasValue));
        });
        workspace.AddPage("contents", "Nội dung số", "Issue contents", () => {
            var form = new FrmChuanBiSoTapChi();
            var presenter = new IssuePreparationPresenter(form, issueId);
            form.WorkspaceSave = presenter.SaveAsync;
            form.WorkspaceDoiOpener = async (snapshot, id) => {
                if (!workspace.ScopeCurrent || snapshot.IssueId != issueId || !IssuePreparationService.IsCurrent(snapshot)) return false;
                if (!workspace.ReplacePage("doi", "DOI · JST-" + id.ToString("D4"), "DOI · JST-" + id.ToString("D4"), () => {
                    var doi = new FrmQuanLyDoi(snapshot, id) { WorkspaceMode = true };
                    return Task.FromResult(new WorkflowWorkspacePart(doi, null, doi.LoadWorkspaceAsync, () => doi.Changed));
                })) return false;
                return await workspace.SelectAsync("doi");
            };
            return Task.FromResult(new WorkflowWorkspacePart(form, presenter, async () => {
                await presenter.LoadAsync();
                if (articleId.HasValue && workspace.ScopeCurrent && !form.IsDisposed) form.SelectArticleInIssue(articleId.Value);
            }, () => presenter.ParentRefreshRequired || form.HasSavedDoi));
        });
        workspace.AddPage("release", "Hồ sơ phát hành", "Release dossier", () => {
            var form = new FrmDuyetPhatHanhSo();
            var presenter = new IssueReleasePresenter(form, issueId);
            return Task.FromResult(new WorkflowWorkspacePart(form, presenter, presenter.LoadAsync, () => presenter.ParentRefreshRequired));
        });
        workspace.StartAt(release ? "release" : "contents");
        return workspace;
    }
}
