using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Views;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class ConcernWorkspaceHost
{
    internal sealed record Bundle(ConcernResult Intake, ConcernResolutionResult Resolution);
    internal static Bundle Read(int id) => new(ConcernService.Read(id), ConcernResolutionService.Read(id));

    internal static async Task<bool> OpenAsync(Control owner, int articleId, bool resolution = false, Action? changed = null)
    {
        if (!ThesisUiScope.ExtensionsEnabled || owner.IsDisposed || articleId <= 0 || !(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.ExtensionsEnabled && ConcernService.CanOpen)) return false;
        var pin = new NguoiDungService.SelfProfilePin();
        var source = await Task.Run(() => Read(articleId));
        if (owner.IsDisposed || !pin.IsCurrent) return false;
        bool opened = false;
        await RereviewPackageHost.OnUiAsync(owner, () => {
            if (owner.IsDisposed || !pin.IsCurrent) return;
            if (!CanIntake(source) && !CanResolve(source))
            { MessageBox.Show(owner, source.Intake.Error ?? source.Resolution.Error, LanguageService.CurrentLanguage == "en" ? "Concerns" : "Phản ánh"); return; }
            using var workspace = Create(articleId, source, resolution);
            workspace.ShowDialog(owner.FindForm()); opened = true;
            if (pin.IsCurrent && workspace.ParentRefreshRequired) changed?.Invoke();
        });
        return opened;
    }
    private static bool CanIntake(Bundle b) => b.Intake.Success && ConcernService.GetPermissions(b.Intake.Snapshot).CanView;
    private static bool CanResolve(Bundle b) => b.Resolution.Success && ConcernResolutionService.GetPermissions(b.Resolution.Snapshot).CanView;

    internal static FrmWorkflowWorkspace Create(int articleId, Bundle initial, bool resolution = false)
    {
        var workspace = new FrmWorkflowWorkspace("Phản ánh", "Concerns");
        var source = initial;
        Guid? selected = resolution ? initial.Resolution.Snapshot?.Version?.CaseId ?? initial.Resolution.Snapshot?.Basis.Intake.CaseId : initial.Intake.Snapshot?.Version?.CaseId;
        var list = new UcConcernCases();
        async Task ReloadList()
        {
            var fresh = await Task.Run(() => Read(articleId));
            if (!workspace.ScopeCurrent) return;
            source = fresh;
            string? error = !CanIntake(fresh) || !CanResolve(fresh)
                ? (LanguageService.CurrentLanguage == "en" ? "Only available dossiers are shown; some data could not be read." : "Chỉ hiện hồ sơ đọc được; một phần dữ liệu chưa tải được hoặc chưa được cấp quyền.") : null;
            list.Bind(Rows(fresh), CanIntake(fresh) && fresh.Intake.Snapshot!.Version == null && ConcernService.GetPermissions(fresh.Intake.Snapshot).CanSave, error);
        }
        list.Reload = ReloadList;
        list.Open = async (caseId, resolve) => { selected = caseId; await workspace.SelectAsync(resolve ? "resolution" : "intake"); };
        workspace.AddPage("cases", "Danh sách phản ánh", "Concern cases", () => Task.FromResult(new WorkflowWorkspacePart(list, null, ReloadList)));
        workspace.AddPage("intake", "Tiếp nhận và kiểm tra", "Intake and checks", () => {
            var form = new FrmTiepNhanVuViec();
            var presenter = new ConcernPresenter(form, articleId);
            presenter.WorkspaceCaseMatches = snapshot => snapshot.Version?.CaseId == selected;
            presenter.WorkspaceCaseBound = id => selected = id;
            return Task.FromResult(new WorkflowWorkspacePart(form, presenter, presenter.LoadAsync, () => presenter.ParentRefreshRequired));
        });
        workspace.AddPage("resolution", "Giải quyết", "Resolution", () => {
            var form = new FrmGiaiQuyetVuViec();
            var presenter = new ConcernResolutionPresenter(form, articleId);
            presenter.WorkspaceCaseMatches = snapshot => selected != null && snapshot.Basis.Intake.CaseId == selected;
            return Task.FromResult(new WorkflowWorkspacePart(form, presenter, presenter.LoadAsync, () => presenter.ParentRefreshRequired));
        });
        workspace.StartAt(resolution && CanResolve(source) ? "resolution" : "cases");
        return workspace;
    }
    internal static IReadOnlyList<UcConcernCases.Row> Rows(Bundle source)
    {
        var intake = CanIntake(source) ? source.Intake.Snapshot : null;
        var resolution = CanResolve(source) ? source.Resolution.Snapshot : null;
        var versions = (intake?.History ?? []).Concat(resolution?.History.Select(v => v.Basis.Intake) ?? []);
        if (resolution != null) versions = versions.Append(resolution.Basis.Intake);
        var rows = new List<UcConcernCases.Row>();
        bool en = LanguageService.CurrentLanguage == "en";
        foreach (var group in versions.GroupBy(v => v.CaseId))
        {
            var v = group.OrderByDescending(v => v.AssessedUtc ?? v.SubmittedUtc ?? v.SavedUtc).First();
            var r = resolution?.History.Where(r => r.CaseId == group.Key).OrderByDescending(r => r.DecidedUtc ?? r.SubmittedUtc ?? r.SavedUtc).FirstOrDefault();
            bool activeIntake = intake?.Version?.CaseId == group.Key;
            bool activeResolution = resolution?.Basis.Intake.CaseId == group.Key;
            string stage = activeResolution ? resolution!.Stage : activeIntake ? intake!.Stage : r?.State ?? v.State;
            string caption = stage switch {
                "Editing" => en ? "Draft dossier" : "Đang lập hồ sơ",
                "Returned" => en ? "Needs supplementation" : "Cần bổ sung",
                "PendingAuthority" => en ? "Awaiting authority" : "Chờ người có thẩm quyền",
                "AwaitingIndependentResolution" => en ? "Awaiting resolution" : "Chờ giải quyết",
                "Resolved" => en ? "Resolved" : "Đã giải quyết",
                "FollowUp" => en ? "Follow-up" : "Đang theo dõi",
                "Closed" => en ? "Closed" : "Đã kết thúc",
                _ => en ? "View dossier status" : "Xem tình trạng trong hồ sơ"
            };
            var at = r?.DecidedUtc ?? r?.SubmittedUtc ?? r?.SavedUtc ?? v.AssessedUtc ?? v.SubmittedUtc ?? v.SavedUtc;
            string details = (en ? "Reporter: " : "Người phản ánh: ") + v.Reporter + Environment.NewLine + v.Report
                + Environment.NewLine + Environment.NewLine + (en ? "Evidence: " : "Bằng chứng: ") + v.Evidence.Name
                + Environment.NewLine + v.VerificationNote + (r == null ? "" : Environment.NewLine + Environment.NewLine + r.Findings + Environment.NewLine + r.DecisionNote);
            rows.Add(new(group.Key, "PA-" + group.Key.ToString("N")[..8].ToUpperInvariant(), v.Report, caption, at, details,
                activeIntake || activeResolution, activeResolution));
        }
        return rows.OrderByDescending(r => r.At).ToArray();
    }
}
