using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public class ManuscriptReviewAlert
    {
        public int MaBaiBao { get; set; }
        public int SoVong { get; set; } = 1;
        public string AlertMessage { get; set; } = string.Empty;
        public string ShortBadgeText { get; set; } = string.Empty;
        public string AlertLevel { get; set; } = "Normal"; // Normal, Info, Warning, Critical
        public int CompletedReviewsCount { get; set; }
        public int ConfirmedCount { get; set; }
        public int PendingInviteCount { get; set; }
        public int InQueueCount { get; set; }
        public int MissingCount { get; set; }
        public bool NeedsIntervention => AlertLevel == "Warning" || AlertLevel == "Critical";
    }

    public static class ReviewAlertService
    {
        public static ManuscriptReviewAlert EvaluateManuscriptAlert(int maBaiBao, List<PhanCongPhanBien>? assignments, string? articleStatus)
        {
            var result = new ManuscriptReviewAlert
            {
                MaBaiBao = maBaiBao
            };

            bool isEn = LanguageService.CurrentLanguage == "en";
            bool isUnderReview = string.Equals(articleStatus, "Đang phản biện", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(articleStatus, "Under Review", StringComparison.OrdinalIgnoreCase) ||
                                string.Equals(articleStatus, "Reviewing", StringComparison.OrdinalIgnoreCase);

            bool isPendingDecision = string.Equals(articleStatus, "Chờ quyết định", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(articleStatus, "Decision Pending", StringComparison.OrdinalIgnoreCase) ||
                                     string.Equals(articleStatus, "Pending Decision", StringComparison.OrdinalIgnoreCase);

            if (assignments == null || assignments.Count == 0)
            {
                if (isUnderReview)
                {
                    result.AlertLevel = "Critical";
                    result.AlertMessage = isEn ? "Missing 2 reviewers — no experts assigned yet" : "Thiếu 2 phản biện — chưa phân công chuyên gia";
                    result.ShortBadgeText = isEn ? "Missing 2 Rev." : "Thiếu 2 phản biện";
                    result.MissingCount = 2;
                }
                return result;
            }

            int currentRound = assignments.Max(a => a.SoVong);
            result.SoVong = currentRound;
            var roundList = assignments.Where(a => a.SoVong == currentRound).ToList();

            var today = TimeZoneHelper.VietnamToday;

            // 1. Phân loại các trạng thái phân công ở vòng hiện hành
            var completed = roundList.Where(r => PhanBienService.IsReviewCompleted(r)).DistinctBy(r => r.MaNguoiDung).ToList();

            var activeAccepted = roundList.Where(r =>
                r.TrangThai == "Đồng ý phản biện" ||
                r.TrangThai == "Đang đánh giá" ||
                r.TrangThai == "Accepted" ||
                r.TrangThai == "InProgress").DistinctBy(r => r.MaNguoiDung).ToList();

            var pendingInvites = roundList.Where(r =>
                r.TrangThai == "Chờ phản hồi" ||
                r.TrangThai == "Pending").DistinctBy(r => r.MaNguoiDung).ToList();

            var expiredInvites = pendingInvites.Where(r =>
                r.HanPhanHoi.HasValue && r.HanPhanHoi.Value.Date < today).ToList();

            var validPendingInvites = pendingInvites.Where(r =>
                !r.HanPhanHoi.HasValue || r.HanPhanHoi.Value.Date >= today).ToList();

            var inQueue = roundList.Where(r =>
                r.TrangThai == "Trong hàng đợi" ||
                r.TrangThai == "Queued").DistinctBy(r => r.MaNguoiDung).ToList();

            var overdueReviews = activeAccepted.Where(r =>
                r.HanHoanThanh.HasValue && r.HanHoanThanh.Value.Date < today).ToList();

            result.CompletedReviewsCount = completed.Count;
            result.ConfirmedCount = completed.Count + activeAccepted.Count;
            result.PendingInviteCount = validPendingInvites.Count;
            result.InQueueCount = inQueue.Count;

            // Quy tắc số chỗ hợp lệ cần đạt: 2 chuyên gia
            int totalOccupiedOrHeld = result.ConfirmedCount + result.PendingInviteCount;
            int missing = Math.Max(0, 2 - totalOccupiedOrHeld);
            result.MissingCount = missing;

            // Nếu bài báo ở trạng thái "Chờ quyết định" nhưng chưa đủ 2 phiếu hoàn tất
            if (isPendingDecision && completed.Count < 2)
            {
                result.AlertLevel = "Critical";
                result.AlertMessage = isEn 
                    ? $"Insufficient reviews ({completed.Count}/2 completed evaluations)"
                    : $"Hồ sơ chưa đủ kết quả phản biện (Mới có {completed.Count}/2 phiếu)";
                result.ShortBadgeText = isEn
                    ? $"Missing eval ({completed.Count}/2)"
                    : $"Thiếu phiếu ({completed.Count}/2)";
                return result;
            }

            // Với bài báo đang trong giai đoạn phản biện
            if (isUnderReview)
            {
                if (missing > 0)
                {
                    if (inQueue.Count > 0)
                    {
                        if (expiredInvites.Count > 0)
                        {
                            result.AlertLevel = "Warning";
                            result.AlertMessage = isEn ? "Invitation expired — activating backup queue" : "Lời mời quá hạn — đang chuyển người dự phòng";
                            result.ShortBadgeText = isEn ? "Backup queued" : "Mời người phản biện dự phòng";
                        }
                        else
                        {
                            result.AlertLevel = "Info";
                            result.AlertMessage = isEn ? "Inviting reviewers from prioritized queue" : "Đang mời người phản biện theo thứ tự trong danh sách";
                            result.ShortBadgeText = isEn ? "Inviting" : "Đang mời";
                        }
                    }
                    else
                    {
                        // Cạn hàng đợi và chưa đủ vị trí hợp lệ
                        result.AlertLevel = "Critical";
                        if (missing == 1)
                        {
                            result.AlertMessage = isEn ? "Missing 1 reviewer — additional assignment needed" : "Thiếu 1 phản biện — cần bổ sung";
                            result.ShortBadgeText = isEn ? "Missing 1 Rev." : "Thiếu 1 phản biện";
                        }
                        else
                        {
                            result.AlertLevel = "Critical";
                            result.AlertMessage = isEn ? "Missing 2 reviewers — queue exhausted" : "Thiếu 2 phản biện — hết người phản biện dự phòng";
                            result.ShortBadgeText = isEn ? "Queue exhausted" : "Hết người phản biện dự phòng";
                        }
                    }
                }
                else
                {
                    // Đã giữ đủ 2 vị trí (xác nhận hoặc đang chờ thư mời còn hạn)
                    if (validPendingInvites.Count > 0 && result.ConfirmedCount < 2)
                    {
                        result.AlertLevel = "Info";
                        result.AlertMessage = isEn ? "Awaiting response to invitations" : "Đang chờ phản hồi lời mời";
                        result.ShortBadgeText = isEn ? "Awaiting response" : "Chờ phản hồi";
                    }
                    else if (overdueReviews.Count > 0)
                    {
                        result.AlertLevel = "Warning";
                        result.AlertMessage = isEn ? "Review overdue — reminder required" : "Quá hạn nộp phiếu — cần đôn đốc chuyên gia";
                        result.ShortBadgeText = isEn ? "Review overdue" : "phản biện quá hạn";
                    }
                    else
                    {
                        // Đầy đủ và đúng hạn: Không còn cảnh báo thiếu, dù có dòng từ chối trong lịch sử
                        result.AlertLevel = "Normal";
                        result.AlertMessage = string.Empty;
                        result.ShortBadgeText = string.Empty;
                    }
                }
            }

            return result;
        }
    }
}
