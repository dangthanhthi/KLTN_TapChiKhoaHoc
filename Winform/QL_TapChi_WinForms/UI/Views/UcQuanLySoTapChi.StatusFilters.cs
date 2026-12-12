using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLySoTapChi
{
    private sealed record IssueStatusFilter(string Key, string Text, IssueWorkflowStage? Stage = null, string? RawStatus = null)
    {
        public bool Matches(string status) => RawStatus != null
            ? string.Equals(status, RawStatus, StringComparison.OrdinalIgnoreCase)
            : Stage == null || IssueWorkflowPolicy.GetStage(status) == Stage;
        public override string ToString() => Text;
    }

    private void PopulateIssueStatusFilters(IEnumerable<string> statuses)
    {
        string? previous = (cboStatus.SelectedItem as IssueStatusFilter)?.Key;
        string? previousRaw = cboStatus.SelectedItem as string;
        bool en = LanguageService.CurrentLanguage == "en";
        var values = statuses.Where(s => !string.IsNullOrWhiteSpace(s)).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
        cboStatus.Items.Clear();
        cboStatus.Items.Add(new IssueStatusFilter("All", en ? "All stages" : "Tất cả trạng thái"));
        var groups = new[]
        {
            (IssueWorkflowStage.Returned, en ? "Changes requested" : "Cần chỉnh sửa"),
            (IssueWorkflowStage.PendingApproval, en ? "Awaiting approval / release" : "Chờ duyệt / phát hành"),
            (IssueWorkflowStage.Draft, en ? "Being edited" : "Đang biên tập"),
            (IssueWorkflowStage.Published, en ? "Published" : "Đã phát hành")
        };
        foreach (var (stage, caption) in groups)
        {
            var members = values.Where(s => IssueWorkflowPolicy.GetStage(s) == stage)
                .OrderBy(LanguageService.TranslateStatus).ToArray();
            if (members.Length == 0) continue;
            cboStatus.Items.Add(new IssueStatusFilter(stage.ToString(), caption, stage));
            if (members.Length > 1 || stage == IssueWorkflowStage.PendingApproval)
                foreach (string raw in members)
                    cboStatus.Items.Add(new IssueStatusFilter("Raw:" + raw, "    " + LanguageService.TranslateStatus(raw), stage, raw));
        }
        foreach (string raw in values.Where(s => IssueWorkflowPolicy.GetStage(s) == IssueWorkflowStage.Unknown).OrderBy(LanguageService.TranslateStatus))
            cboStatus.Items.Add(new IssueStatusFilter("Raw:" + raw, LanguageService.TranslateStatus(raw), RawStatus: raw));
        cboStatus.SelectedItem = cboStatus.Items.OfType<IssueStatusFilter>().FirstOrDefault(f =>
            f.Key == previous || previous == null && string.Equals(f.RawStatus, previousRaw, StringComparison.OrdinalIgnoreCase) && previousRaw != null)
            ?? cboStatus.Items[0];
    }
}
