using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

/// <summary>Validates the four agreed screening routes. Grants no server action or approval.</summary>
public static class ScreeningRoutingPolicy
{
    public static ScreeningRoutingAssessment Evaluate(ScreeningDossierSnapshot? snapshot,
        ScreeningDossierDraft draft, DateTime today, bool english = false)
    {
        var errors = new List<string>();
        void Require(bool condition, string vi, string en) { if (!condition) errors.Add(english ? en : vi); }
        bool author = draft.Recommendation == ScreeningRecommendation.RequestSupplement;
        Require(ScreeningDossierService.GetPermissions(snapshot).CanEditLocalDraft,
            "Hồ sơ hoặc phiên không còn cho phép chuẩn bị sơ duyệt.", "This dossier or session is no longer editable.");
        Require(draft.Recommendation is ScreeningRecommendation.TransferToReview or ScreeningRecommendation.RecommendRejection
            or ScreeningRecommendation.RequestSupplement or ScreeningRecommendation.HoldForVerification,
            "Chọn một trong bốn cách xử lý trong danh sách.", "Select one of the four screening routes.");
        Require((draft.Notes ?? "").Trim().Length is >= 10 and <= 4000,
            "Nhập lý do/hướng dẫn từ 10 đến 4000 ký tự.", "Enter a reason or instructions of 10 to 4000 characters.");
        if (author)
            Require(draft.SupplementDueDate.HasValue && draft.SupplementDueDate.Value.Date > today.Date
                && draft.SupplementDueDate.Value.Date <= today.Date.AddDays(180),
                "Chọn hạn bổ sung sau hôm nay và không quá 180 ngày.", "Choose a supplement deadline after today, within 180 days.");
        if (draft.Recommendation == ScreeningRecommendation.TransferToReview)
        {
            Require(draft.MetadataReviewed && draft.OriginalFileReviewed && draft.AttachmentsReviewed,
                "Hoàn tất kiểm tra thông tin, bản thảo và tài liệu kèm theo.", "Complete the metadata, manuscript and attachment checks.");
            Require(snapshot?.Files.State == ScreeningReadState.Loaded && snapshot.Workflow.State == ScreeningReadState.Loaded
                && snapshot.AllFiles.Count > 0,
                "Chờ tải đủ file và tiến trình xử lý trước khi đề xuất chuyển phản biện.", "Load the complete file list and workflow before recommending peer review.");
            var similarity = ManualSimilarityService.EvaluateWithStoredReport(
                draft.Similarity?.Percent?.ToString(System.Globalization.CultureInfo.InvariantCulture),
                draft.Similarity?.ReportFilePath, snapshot?.SimilarityPercent, snapshot?.SimilarityVerified == true);
            Require(similarity.MeetsThreshold, "Cần báo cáo tương đồng và tỷ lệ dưới 20%.", "A similarity report below 20% is required.");
        }
        if (draft.Recommendation == ScreeningRecommendation.HoldForVerification)
            Require(!string.IsNullOrWhiteSpace(draft.EvidenceFilePath) && File.Exists(draft.EvidenceFilePath),
                "Chọn file bằng chứng để trình Tổng biên tập xác minh.", "Select an evidence file for Editor-in-Chief verification.");
        return new(author ? (english ? "Author" : "Tác giả") : (english ? "Editor-in-Chief" : "Tổng biên tập"), errors.AsReadOnly());
    }
}
