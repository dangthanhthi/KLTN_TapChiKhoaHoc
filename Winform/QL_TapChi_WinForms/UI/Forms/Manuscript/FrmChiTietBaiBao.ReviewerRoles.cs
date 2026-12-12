using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmChiTietBaiBao
{
    private readonly Label _reviewRoleNotice = new() { Name = "lblReviewerRoleNotice", AutoSize = true, Dock = DockStyle.Top, Font = UITheme.FontBody, UseMnemonic = false, Padding = new Padding(0, 4, 0, 10) };
    private Dictionary<int, SupplementalReviewPlan> _supplementalAssignments = new();
    private HashSet<int> _originalReviewAssignments = new();
    private RevisionDecisionReceipt? _reviewDecision;
    private bool _reviewRolesUnavailable;
    private bool _enteringReviewerTab;
    private void ConfigureReviewerRoleNotice()
    {
        tabReview.Controls.Add(_reviewRoleNotice);
        tabReview.Controls.SetChildIndex(_reviewRoleNotice, 1);
        tabReview.SizeChanged += (_, _) => _reviewRoleNotice.MaximumSize = new Size(Math.Max(100, tabReview.ClientSize.Width - tabReview.Padding.Horizontal), 0);
    }
    private void ClearReviewerRoles()
    {
        _supplementalAssignments.Clear(); _originalReviewAssignments.Clear(); _reviewDecision = null; _reviewRolesUnavailable = false;
        _reviewRoleNotice.Text = ""; _reviewRoleNotice.Visible = false;
    }
    internal static (Dictionary<int, SupplementalReviewPlan> Supplemental, HashSet<int> Original) MatchReviewerRoles(int articleId, IReadOnlyList<PhanCongPhanBien> assignments, SupplementalReviewSnapshot snapshot)
    {
        var matched = new Dictionary<int, SupplementalReviewPlan>(); var original = new HashSet<int>();
        if (snapshot.ArticleId != articleId || snapshot.History == null || assignments.Any(a => a == null || a.MaBaiBao != articleId || a.MaPhanCong <= 0 || a.MaNguoiDung <= 0 || a.SoVong <= 0)
            || assignments.Select(a => a.MaPhanCong).Distinct().Count() != assignments.Count) return (matched, original);
        var plans = snapshot.History.Concat(snapshot.Plan == null ? [] : new[] { snapshot.Plan }).Where(p => p != null).GroupBy(p => p.Id).ToArray();
        var candidates = new List<SupplementalReviewPlan>();
        foreach (var versions in plans)
        {
            // A conflicting copy is not evidence for a role label.
            if (versions.Select(p => System.Text.Json.JsonSerializer.Serialize(p, DossierJson)).Distinct().Count() != 1) continue;
            var plan = versions.First(); var b = plan.Basis;
            if (plan.Id == Guid.Empty || plan.State is not ("Invited" or "Completed") || plan.ApprovedBy is not > 0 || plan.ApprovedAtUtc is not { Year: > 1 }
                || string.IsNullOrWhiteSpace(plan.ApprovedName) || plan.AssignmentId is not > 0 || plan.Draft == null || plan.Draft.ReviewerId <= 0
                || b == null || b.ArticleId != articleId || b.Round <= 0 || b.ProposalId == Guid.Empty || b.SourceReviews == null || b.SourceReviews.Count < 2
                || b.SourceReviews.Any(r => r == null || r.AssignmentId <= 0 || r.ReviewerId <= 0 || r.EvaluationId <= 0)
                || b.SourceReviews.Select(r => r.AssignmentId).Distinct().Count() != b.SourceReviews.Count
                || b.SourceReviews.Select(r => r.ReviewerId).Distinct().Count() != b.SourceReviews.Count
                || b.SourceReviews.Any(r => r.ReviewerId == plan.Draft.ReviewerId)
                || !assignments.Any(a => a.MaPhanCong == plan.AssignmentId && a.MaNguoiDung == plan.Draft.ReviewerId && a.SoVong == b.Round)
                || b.SourceReviews.Any(r => !assignments.Any(a => a.MaPhanCong == r.AssignmentId && a.MaNguoiDung == r.ReviewerId && a.SoVong == b.Round))) continue;
            candidates.Add(plan);
        }
        foreach (var group in candidates.GroupBy(p => p.AssignmentId!.Value))
        {
            if (group.Count() != 1) continue;
            var plan = group.Single(); matched.Add(group.Key, plan);
            // Only an exact pair is identified as the initial pair for this supplemental plan.
            if (plan.Basis.SourceReviews.Count == 2) foreach (var r in plan.Basis.SourceReviews) original.Add(r.AssignmentId);
        }
        original.ExceptWith(matched.Keys);
        return (matched, original);
    }
    private async Task ReadReviewerRolesAsync(int version, CancellationToken token)
    {
        var result = await Task.Run(() => SupplementalReviewService.Read(_maBaiBao), token);
        if (token.IsCancellationRequested || !DossierCurrent || version != _dossierVersion) return;
        if (result.Success && result.Snapshot is { } snapshot && SupplementalReviewService.GetPermissions(snapshot).CanView)
        {
            _dossierActions.Add("Supplemental");
            (_supplementalAssignments, _originalReviewAssignments) = MatchReviewerRoles(_maBaiBao, _reviewers, snapshot);
            _reviewRolesUnavailable = snapshot.History.Concat(snapshot.Plan == null ? [] : new[] { snapshot.Plan }).Any(p => p.State is "Invited" or "Completed" && p.AssignmentId is > 0 && !_supplementalAssignments.ContainsKey(p.AssignmentId.Value));
        }
        else _reviewRolesUnavailable = true;
        RefreshReviewerRolePresentation();
    }
    private async Task ReadInitialDossierContextAsync(int version, CancellationToken token)
    {
        var result = await Task.Run(() => InitialReviewDecisionService.Read(_maBaiBao), token);
        if (token.IsCancellationRequested || !DossierCurrent || version != _dossierVersion) return;
        if (InitialReviewDecisionService.GetPermissions(result.Snapshot).CanView)
        {
            _dossierActions.Add("Initial");
            var receipt = result.Snapshot?.Proposal?.Decision;
            if (receipt?.ActorId > 0 && !string.IsNullOrWhiteSpace(receipt.ActorName) && receipt.AtUtc.Year > 1 && receipt.Draft?.Decision is "Accept" or "Reject" or "RequestRevision") _reviewDecision = receipt;
        }
        else if (result.Error != null) _dossierErrors["Initial"] = DossierEn ? "Unable to check a workflow status. Refresh to retry." : "Chưa kiểm tra được tiến trình xử lý bài. Đóng và mở lại bài báo để thử lại.";
        RefreshReviewerRolePresentation();
    }
    private void RefreshReviewerRolePresentation()
    {
        var cell = dgvReviewers.CurrentCell; bool binding = _bindingDossier; _bindingDossier = true;
        try
        {
            foreach (DataGridViewRow row in dgvReviewers.Rows)
                if (row.Tag is PhanCongPhanBien assignment)
                {
                    row.Cells["VaiTro"].Value = ReviewerRoleText(assignment); row.Cells["VaiTro"].ToolTipText = ReviewerRoleDetail(assignment);
                    WorkspaceRowDensity.FitReviewRow(dgvReviewers, row);
                }
            RenderReviewerRoleNotice();
            if (cell == null) { dgvReviewers.ClearSelection(); dgvReviewers.CurrentCell = null; }
            else if (dgvReviewers.CurrentCell != cell) dgvReviewers.CurrentCell = cell;
        }
        finally { _bindingDossier = binding; }
    }
    private string ReviewerRoleText(PhanCongPhanBien row) => _supplementalAssignments.ContainsKey(row.MaPhanCong) ? (DossierEn ? "Supplemental reviewer" : "Phản biện bổ sung")
        : _originalReviewAssignments.Contains(row.MaPhanCong) ? (DossierEn ? "Initial reviewer" : "Phản biện ban đầu") : "—";
    private string ReviewerRoleDetail(PhanCongPhanBien row) => _supplementalAssignments.TryGetValue(row.MaPhanCong, out var plan)
        ? (DossierEn ? "Supplemental reviewer approved by " : "Phản biện bổ sung được duyệt bởi ") + plan.ApprovedName + " · " + DossierStamp(plan.ApprovedAtUtc)
        : ReviewerRoleText(row);
    private void RenderReviewerRoleNotice()
    {
        var lines = new List<string>();
        if (_supplementalAssignments.Count > 0) lines.Add(DossierEn ? "Supplemental reviewers provide additional evaluations. The Editor-in-Chief makes the academic decision." : "Người phản biện bổ sung gửi nhận xét. Tổng biên tập ra quyết định.");
        if (_reviewDecision is { } decision)
        {
            string outcome = decision.Draft.Decision switch { "Accept" => DossierEn ? "Accepted" : "Chấp nhận đăng", "Reject" => DossierEn ? "Rejected" : "Từ chối đăng", _ => DossierEn ? "Revision requested" : "Yêu cầu sửa bài" };
            lines.Add((DossierEn ? "Decision by: " : "Người ra quyết định: ") + decision.ActorName + " · " + outcome + " · " + DossierStamp(decision.AtUtc)
                + (DossierEn ? " · First-round review" : " · Sau phản biện vòng đầu"));
        }
        if (_reviewRolesUnavailable) lines.Add(DossierEn ? "Assignment roles could not be verified. Refresh to retry." : "Chưa kiểm tra được vai trò người phản biện. Đóng và mở lại bài báo để thử lại.");
        _reviewRoleNotice.MaximumSize = new Size(Math.Max(100, tabReview.ClientSize.Width - tabReview.Padding.Horizontal), 0);
        _reviewRoleNotice.Text = string.Join("\n", lines); _reviewRoleNotice.Visible = lines.Count > 0;
    }
}
