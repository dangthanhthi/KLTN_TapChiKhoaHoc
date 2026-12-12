using System.Text;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmToTrinhSauPhanBien
{
    private InitialReviewEvidence? _parallelEvidence;
    private string? _parallelLanguage;
    private bool? _parallelWide;
    private bool _arrangingParallel;

    private void RenderParallelReviews()
    {
        bool en = LanguageService.CurrentLanguage == "en";
        lblParallelReviews.Text = en ? "Review reports for comparison" : "Phiếu phản biện để đối chiếu";
        var evidence = InitialReviewDecisionService.GetPermissions(_snapshot).CanView ? CurrentEvidence : null;
        if (ReferenceEquals(evidence, _parallelEvidence) && _parallelLanguage == LanguageService.CurrentLanguage) return;
        _parallelEvidence = evidence;
        _parallelLanguage = LanguageService.CurrentLanguage;
        var text = new StringBuilder();
        if (evidence == null || evidence.SourceReviews.Count == 0)
            text.Append(en ? "No review reports in this dossier." : "Chưa có phiếu phản biện trong hồ sơ này.");
        else
        {
            text.AppendLine(evidence.ArticleCode + " · " + evidence.Title);
            if (ReferenceEquals(evidence, _snapshot?.Proposal?.Evidence))
                text.AppendLine(en ? "Evidence attached to this proposal." : "Phiếu nguồn được lưu cùng tờ trình này.");
            foreach (var review in evidence.SourceReviews)
            {
                text.AppendLine().AppendLine(review.ReviewerName);
                text.AppendLine(TranslateRecommendation(review.Recommendation));
                if (review.EvaluatedAt != default) text.AppendLine(review.EvaluatedAt.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"));
                var score = evidence.Scores.FirstOrDefault(s => s.EvaluationId == review.EvaluationId);
                if (score != null)
                {
                    string Number(decimal? value) => value?.ToString("0.#") ?? "—";
                    text.AppendLine(en
                        ? $"Novelty: {Number(score.Novelty)} · Methods: {Number(score.Methods)} · Results: {Number(score.Results)} · Presentation: {Number(score.Presentation)} · Total: {Number(score.Total)}"
                        : $"Tính mới: {Number(score.Novelty)} · Phương pháp: {Number(score.Methods)} · Kết quả: {Number(score.Results)} · Trình bày: {Number(score.Presentation)} · Tổng điểm: {Number(score.Total)}");
                }
                text.AppendLine(en ? "Comments for author:" : "Nhận xét gửi tác giả:");
                text.AppendLine(ReviewEvaluationContent.ForDisplay(review.AuthorComments, en));
                text.AppendLine(en ? "Internal comments:" : "Nhận xét nội bộ:");
                text.AppendLine(string.IsNullOrWhiteSpace(review.ConfidentialComments) ? "—" : review.ConfidentialComments);
            }
        }
        txtParallelReviews.Text = text.ToString();
        txtParallelReviews.Select(0, 0);
    }

    private void ArrangeParallelReviews()
    {
        if (_arrangingParallel || IsDisposed || splitProposalReviews.IsDisposed) return;
        int P(int value) => EditorialDialogLayout.Px(this, value);
        int width = splitProposalReviews.ClientSize.Width, height = splitProposalReviews.ClientSize.Height;
        if (width < P(100) || height < P(100)) return;
        _arrangingParallel = true;
        try
        {
            bool wide = width >= P(760);
            bool changed = _parallelWide != wide;
            if (changed)
            {
                splitProposalReviews.Orientation = wide ? Orientation.Vertical : Orientation.Horizontal;
                _parallelWide = wide;
            }
            int extent = (wide ? splitProposalReviews.ClientSize.Width : splitProposalReviews.ClientSize.Height) - splitProposalReviews.SplitterWidth;
            if (extent <= 0) return;
            int firstMinimum = Math.Min(P(wide ? 380 : 100), extent / 2);
            int secondMinimum = Math.Min(P(wide ? 280 : 100), extent - firstMinimum);
            int desired = changed ? (int)(extent * (wide ? 0.59 : 0.56)) : splitProposalReviews.SplitterDistance;
            int distance = Math.Clamp(desired, firstMinimum, extent - secondMinimum);
            if (splitProposalReviews.SplitterDistance != distance) splitProposalReviews.SplitterDistance = distance;
            lblParallelReviews.MaximumSize = new Size(Math.Max(P(80), splitProposalReviews.Panel2.ClientSize.Width - splitProposalReviews.Panel2.Padding.Horizontal), 0);
        }
        finally { _arrangingParallel = false; }
    }
}
