using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class RevisionWorkspaceHost
{
    internal static async Task<bool> OpenAsync(Control owner, int articleId, bool proposal = false, Action? changed = null)
    {
        if (owner.IsDisposed || articleId <= 0 || !RevisionIntakeService.CanOpen) return false;
        var pin = new NguoiDungService.SelfProfilePin();
        var entry = await Task.Run(() => {
            var intake = RevisionIntakeService.Read(articleId);
            // An Editor who still has to check the current revision starts on that tab, not on the read-only proposal.
            bool checkFirst = intake.Success && NeedsCheck(intake.Snapshot);
            if (proposal && !checkFirst)
            {
                var read = RevisionDecisionService.Read(articleId);
                var permissions = RevisionDecisionService.GetPermissions(read.Snapshot);
                // After re-review, a supplemental report or a return with changed evidence, the server blocks the
                // proposal until the Editor saves a new check ("cần lưu … đối chiếu"); open that tab instead.
                bool saveCheckFirst = read.Success && permissions.CanView && !permissions.CanSaveProposal
                    && AuthService.CurrentWorkRole == JournalWorkRole.Editor
                    && intake.Success && RevisionIntakeService.GetPermissions(intake.Snapshot).CanSaveCheck
                    && read.Snapshot?.Access.BlockReason?.Contains("cần lưu", StringComparison.OrdinalIgnoreCase) == true;
                return (Allowed: read.Success && permissions.CanView,
                    Error: read.Error ?? read.Snapshot?.Access.BlockReason, Proposal: !saveCheckFirst);
            }
            return (Allowed: intake.Success && RevisionIntakeService.GetPermissions(intake.Snapshot).CanView,
                Error: intake.Error ?? intake.Snapshot?.Access.BlockReason, Proposal: false);
        });
        if (owner.IsDisposed || !pin.IsCurrent) return false;
        bool opened = false;
        await RereviewPackageHost.OnUiAsync(owner, () => {
            if (owner.IsDisposed || !pin.IsCurrent) return;
            if (!entry.Allowed)
            { MessageBox.Show(owner, entry.Error, LanguageService.CurrentLanguage == "en" ? "Revision dossier" : "Xử lý bản sửa"); return; }
            using var workspace = Create(articleId, entry.Proposal);
            workspace.ShowDialog(owner.FindForm()); opened = true;
            if (pin.IsCurrent && workspace.ParentRefreshRequired) changed?.Invoke();
        });
        return opened;
    }

    /// <summary>True when the Editor can still save a check and the current submission has no complete check yet.</summary>
    internal static bool NeedsCheck(RevisionIntakeSnapshot? snapshot)
    {
        if (snapshot == null || !RevisionIntakeService.GetPermissions(snapshot).CanSaveCheck) return false;
        var latest = snapshot.Checks.Where(c => c.SubmissionId == snapshot.SubmissionId).OrderByDescending(c => c.AtUtc).FirstOrDefault();
        return latest == null || latest.Draft.Outcome != "Complete"
            || !latest.Draft.FilesChecked || !latest.Draft.ResponseChecked || !latest.Draft.CommentsCompared;
    }

    internal static FrmWorkflowWorkspace Create(int articleId, bool proposal = false)
    {
        var workspace = new FrmWorkflowWorkspace("Xử lý bản sửa", "Revision dossier");
        workspace.AddPage("check", "Bản sửa và kiểm tra", "Revision and checks", () => {
            var form = new FrmKiemTraBanSua();
            var presenter = new RevisionIntakePresenter(form, articleId);
            presenter.ProposalOpener = async _ => { await workspace.SelectAsync("proposal", validatedContinuation: true); return false; };
            return Task.FromResult(new WorkflowWorkspacePart(form, presenter, presenter.LoadAsync, () => presenter.ParentRefreshRequired));
        });
        workspace.AddPage("proposal", AuthService.CurrentWorkRole == JournalWorkRole.Editor ? "Tờ trình" : "Quyết định",
            AuthService.CurrentWorkRole == JournalWorkRole.Editor ? "Proposal" : "Decision", () => {
                Form form = AuthService.CurrentWorkRole == JournalWorkRole.Editor ? new FrmToTrinhBanSua() : new FrmQuyetDinhBanSua();
                var presenter = new RevisionDecisionPresenter((IRevisionDecisionView)form, articleId);
                return Task.FromResult(new WorkflowWorkspacePart(form, presenter, presenter.LoadAsync, () => presenter.ParentRefreshRequired));
            });
        workspace.StartAt(proposal ? "proposal" : "check");
        return workspace;
    }
}
