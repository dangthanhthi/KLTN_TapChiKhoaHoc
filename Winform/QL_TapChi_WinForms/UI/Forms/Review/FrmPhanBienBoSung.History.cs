using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmPhanBienBoSung
{
    private DossierSummaryView? _historyDetailsView;

    private void ConfigureHistoryDetails()
    {
        _historyDetailsView = new DossierSummaryView { Name = "historyDetailsView" };
        var parent = txtHistoryDetails.Parent!;
        int index = parent.Controls.GetChildIndex(txtHistoryDetails);
        parent.Controls.Add(_historyDetailsView);
        parent.Controls.SetChildIndex(_historyDetailsView, index);
        txtHistoryDetails.Visible = false;
    }

    private void ClearHistoryDetails()
    {
        txtHistoryDetails.Clear();
        _historyDetailsView?.Present([], []);
    }

    private void RenderStructuredHistory(SupplementalReviewPlan? plan)
    {
        if (_historyDetailsView == null) return;
        if (plan == null || _snapshot == null) { ClearHistoryDetails(); return; }
        bool en = LanguageService.CurrentLanguage == "en";
        var reviewer = _snapshot.Candidates.FirstOrDefault(c => c.ReviewerId == plan.Draft.ReviewerId);
        var fields = new List<(string, string?)>
        {
            (en ? "Reviewer" : "Chuyên gia", reviewer?.Name ?? (en ? $"Reviewer #{plan.Draft.ReviewerId}" : $"Chuyên gia #{plan.Draft.ReviewerId}")),
            (en ? "Response deadline" : "Hạn trả lời", plan.Draft.ResponseDue.ToString("dd/MM/yyyy")),
            (en ? "Review deadline" : "Hạn nộp nhận xét", plan.Draft.CompletionDue.ToString("dd/MM/yyyy"))
        };
        var sections = new List<(string, string?)>
        {
            (en ? "Proposal reason" : "Lý do đề nghị", plan.Draft.Reason),
            (en ? "Instructions sent to reviewer" : "Yêu cầu đối với chuyên gia", plan.Draft.Scope)
        };
        if (plan.ApprovedAtUtc.HasValue)
            sections.Add((en ? "Approval comments" : "Ý kiến duyệt", string.IsNullOrWhiteSpace(plan.ApprovalReason) ? (en ? "No comments recorded" : "Chưa ghi nhận ý kiến") : plan.ApprovalReason));
        sections.Add((en ? "Requested updates" : "Nội dung cần bổ sung", plan.ReturnReason));
        sections.Add((en ? "Cancellation reason" : "Lý do hủy đề nghị", plan.CancellationReason));
        foreach (var review in plan.Basis.SourceReviews)
        {
            string reviewerTitle = review.ReviewerName + " · " + review.EvaluatedAt.ToString("dd/MM/yyyy HH:mm") + " · " + TranslateRecommendation(review.Recommendation);
            sections.Add((reviewerTitle + (en ? " — Comments for author" : " — Nhận xét gửi tác giả"), review.AuthorComments));
            sections.Add((reviewerTitle + (en ? " — Internal comments" : " — Nhận xét nội bộ"), review.ConfidentialComments));
        }
        _historyDetailsView.Present(fields, sections);
    }
}
