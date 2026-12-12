using HuitJournal.Api.DTOs;

namespace HuitJournal.Api.Services;

public interface IPhanBienService
{
    Task<(bool Success, string Message, int? MaPhanCong)> AssignReviewerAsync(int maNguoiThucHien, PhanCongRequestDto dto);
    Task<(bool Success, string Message)> AssignPriorityQueueAsync(int maNguoiThucHien, PhanCongHangDoiRequestDto dto);
    Task<(bool Success, string Message, int? MaPhanCong)> AssignDirectReviewerAsync(int maNguoiThucHien, ChiDinhTrucTiepRequestDto dto);
    Task<List<PhanCongListItemDto>> GetMyReviewAssignmentsAsync(int maReviewer);
    Task<ReviewerPageDto> GetMyReviewAssignmentsPageAsync(int userId, string view, string status, string sort, string? search, int page, int pageSize, int? articleId = null);
    Task<PhanCongListItemDto?> GetMyReviewAssignmentAsync(int userId, int assignmentId);
    Task<(bool Success, string Message)> RespondToAssignmentAsync(int maPhanCong, int maReviewer, bool accept, string? reason = null);
    Task<PhieuDanhGiaDetailDto?> GetMyEvaluationAsync(int maPhanCong, int maReviewer);
    Task<PhieuDanhGiaBanNhapDto?> GetMyEvaluationDraftAsync(int maPhanCong, int maReviewer);
    Task<List<PhieuDanhGiaBanNhapIndexDto>> GetMyEvaluationDraftsAsync(int maReviewer);
    Task<(bool Success, string Message, DateTimeOffset? SavedAtUtc)> SaveMyEvaluationDraftAsync(int maPhanCong, int maReviewer, PhieuDanhGiaBanNhapDto dto);
    Task<(bool Success, string Message)> DeleteMyEvaluationDraftAsync(int maPhanCong, int maReviewer);
    Task<(bool Success, string Message)> SubmitEvaluationAsync(int maReviewer, PhieuDanhGiaDto dto);
    Task<(bool Success, string Message)> MakeEditorialDecisionAsync(int maEditor, QuyetDinhBienTapDto dto);
    Task<(bool Success, string Message, string? PhysicalPath, string? FileName, string? ContentType)> GetManuscriptForReviewerAsync(int maPhanCong, int maReviewer, bool isEditorOrAdmin);
}
