using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhSauPhanBien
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

    private void RenderStructuredHistory(InitialReviewProposal? proposal)
    {
        if (_historyDetailsView == null) return;
        if (proposal == null || _snapshot == null) { ClearHistoryDetails(); return; }
        bool en = LanguageService.CurrentLanguage == "en";
        var fields = new List<(string, string?)>();
        var sections = new List<(string, string?)>
        {
            (en ? "Editorial summary" : "Tổng hợp nhận xét", proposal.Draft.Summary),
            (en ? "Different recommendations" : "Ý kiến khác nhau", proposal.Draft.DisagreementSummary)
        };
        if (proposal.Decision is { } decision)
        {
            fields.Add((en ? "Decision" : "Quyết định", TranslateDecision(decision.Draft.Decision)));
            fields.Add((en ? "Decided by" : "Người quyết định", decision.ActorName));
            fields.Add((en ? "Decision date" : "Ngày quyết định", decision.AtUtc.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm")));
            sections.Add((en ? "Internal comments" : "Ý kiến xử lý nội bộ", decision.Draft.InternalReason));
            sections.Add((en ? "Notice to author" : "Thông báo gửi tác giả", decision.Draft.AuthorNotice));
            sections.Add((en ? "Disagreement resolution" : "Xử lý ý kiến khác nhau", proposal.DisagreementResolution));
            if (decision.Draft.Decision == "RequestRevision")
            {
                fields.Add((en ? "Revision scope" : "Mức sửa", decision.Draft.RevisionScope == "Major" ? (en ? "Major" : "Chỉnh sửa lớn") : (en ? "Minor" : "Chỉnh sửa nhỏ")));
                fields.Add((en ? "Due date" : "Hạn sửa", decision.Draft.RevisionDue?.ToString("dd/MM/yyyy")));
                fields.Add((en ? "Re-review" : "Tái phản biện", decision.Draft.RereviewRequired == true ? (en ? "Yes" : "Có") : (en ? "No" : "Không")));
                sections.Add((en ? "Re-review instructions" : "Yêu cầu tái phản biện", decision.Draft.RereviewInstructions));
            }
        }
        sections.Add((en ? "Manuscript in this proposal" : "Bản thảo trong tờ trình", proposal.Evidence.ArticleCode + " · " + proposal.Evidence.Title));
        string FileKind(RevisionIntakeFile file)=>file.Group switch
        {
            "Original" or "SourceManuscript"=>en?"Source manuscript":"Bản thảo gốc",
            "Anonymous" or "AnonymousManuscript"=>en?"Anonymous manuscript":"Bản thảo ẩn danh",
            _=>file.Kind
        };
        sections.Add((en ? "Files" : "File đính kèm", string.Join(Environment.NewLine, proposal.Evidence.Files.Select(f => f.Name+" · "+FileKind(f)))));
        foreach (var review in proposal.Evidence.SourceReviews)
        {
            string reviewer = review.ReviewerName + " · " + review.EvaluatedAt.ToString("dd/MM/yyyy HH:mm") + " · " + TranslateRecommendation(review.Recommendation);
            sections.Add((reviewer + (en ? " — Comments for author" : " — Nhận xét gửi tác giả"), ReviewEvaluationContent.ForDisplay(review.AuthorComments, en)));
            sections.Add((reviewer + (en ? " — Internal comments" : " — Nhận xét nội bộ"), review.ConfidentialComments));
        }
        _historyDetailsView.Present(fields, sections);
    }
}
