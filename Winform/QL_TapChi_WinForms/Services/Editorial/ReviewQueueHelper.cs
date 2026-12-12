using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public class ReviewQueueState
    {
        public int MaBaiBao { get; set; }
        public int SoVong { get; set; }

        // Nhóm A: Người đã đồng ý / đang đánh giá / đã hoàn tất hợp lệ
        public int ActiveCount => ActiveReviewers.Count;
        public List<PhanCongPhanBien> ActiveReviewers { get; set; } = new();

        // Nhóm B: Lời mời thay thế còn hiệu lực, đang chờ phản hồi
        public int PendingReplacementCount => PendingReplacementReviewers.Count;
        public List<PhanCongPhanBien> PendingReplacementReviewers { get; set; } = new();

        // Nhóm C: Người từ chối, lời mời đã hết hạn, phân công đã hủy
        public int InactiveCount => InactiveReviewers.Count;
        public List<PhanCongPhanBien> InactiveReviewers { get; set; } = new();

        // Hàng đợi dự phòng còn lại trong quy trình
        public int InQueueCount => InQueueReviewers.Count;
        public List<PhanCongPhanBien> InQueueReviewers { get; set; } = new();

        // Lời mời ban đầu đang chờ phản hồi
        public int InitialPendingCount => InitialPendingReviewers.Count;
        public List<PhanCongPhanBien> InitialPendingReviewers { get; set; } = new();

        // Thống kê từ chối và hết hạn phục vụ câu thông báo UI chính xác
        public int DeclinedCount { get; set; }
        public int ExpiredInvitationCount { get; set; }

        // Trạng thái cạn kiệt hàng đợi
        public bool HasExplicitExhaustedFlag { get; set; }
        public bool IsInitialQueueExhausted { get; set; }

        // Số vị trí được phép mời thêm: max(0, 2 - A - B - InitPending)
        public int SlotsNeeded => Math.Max(0, 2 - ActiveCount - PendingReplacementCount - InitialPendingCount);

        // Có được phép chỉ định trực tiếp hay không
        public bool CanDirectAssign { get; set; }
        public string MessageVi { get; set; } = string.Empty;
        public string MessageEn { get; set; } = string.Empty;
    }

    public static class ReviewQueueHelper
    {
        public static bool IsDeclined(PhanCongPhanBien x) =>
            x.TrangThai == "Từ chối phản biện" ||
            x.TrangThai == "Từ chối" ||
            x.TrangThai == "Review Declined" ||
            x.TrangThai == "Declined";

        public static bool IsCancelled(PhanCongPhanBien x) =>
            x.TrangThai == "Đã hủy" ||
            x.TrangThai == "Cancelled";

        public static bool IsInQueue(PhanCongPhanBien x) =>
            x.TrangThai == "Trong hàng đợi" ||
            x.TrangThai == "In Queue" ||
            x.TrangThai == "Queued";

        public static bool IsExpiredInvitation(PhanCongPhanBien x)
        {
            if (string.Equals(x.TrangThai, "Quá hạn", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.TrangThai, "Overdue", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.TrangThai, "Expired", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.TrangThai, "Hết hạn", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.TrangThai, "Hết hạn lời mời", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(x.TrangThai, "Invitation Expired", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            if ((string.Equals(x.TrangThai, "Chờ phản hồi", StringComparison.OrdinalIgnoreCase) ||
                 string.Equals(x.TrangThai, "Pending", StringComparison.OrdinalIgnoreCase)) &&
                x.HanPhanHoi.HasValue && x.HanPhanHoi.Value.Date < DateTime.Today)
            {
                return true;
            }

            return false;
        }

        public static bool IsActiveParticipant(PhanCongPhanBien x)
        {
            if (IsDeclined(x) || IsCancelled(x) || IsExpiredInvitation(x) || IsInQueue(x))
            {
                return false;
            }

            // Phân biệt hết hạn trả lời lời mời với chậm nộp đánh giá:
            // Không tự loại người đã đồng ý chỉ vì trễ hạn nộp (HanHoanThanh) nếu chưa có quyết định xử lý theo quy trình.
            return x.TrangThai == "Đồng ý" ||
                   x.TrangThai == "Đồng ý phản biện" ||
                   x.TrangThai == "Accepted" ||
                   x.TrangThai == "Đang phản biện" ||
                   x.TrangThai == "Đang đánh giá" ||
                   x.TrangThai == "InProgress" ||
                   x.TrangThai == "Reviewing" ||
                   x.TrangThai == "Đã đánh giá" ||
                   x.TrangThai == "Hoàn thành" ||
                   x.TrangThai == "Completed" ||
                   x.DiemTongKet.HasValue;
        }

        public static ReviewQueueState Evaluate(int maBaiBao, int soVong, List<PhanCongPhanBien> roundReviews, bool isEn = false)
        {
            var state = new ReviewQueueState
            {
                MaBaiBao = maBaiBao,
                SoVong = soVong
            };

            if (roundReviews == null || roundReviews.Count == 0)
            {
                state.CanDirectAssign = false;
                state.MessageVi = $"Bản thảo chưa có danh sách người phản biện ở Vòng {soVong}.\nLập danh sách 4 người phản biện trước khi chỉ định thêm.";
                state.MessageEn = $"This manuscript does not have a reviewer queue for Round {soVong}.\nPlease assign a 4-reviewer priority queue before direct assignment.";
                return state;
            }

            state.HasExplicitExhaustedFlag = roundReviews.Any(r =>
                string.Equals(r.TrangThai, "HangDoiCanKiet", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(r.TrangThai, "Cạn kiệt hàng đợi", StringComparison.OrdinalIgnoreCase));

            // Lọc bỏ bản ghi cờ kỹ thuật để lấy danh sách chuyên gia thực sự
            var actualReviews = roundReviews.Where(r =>
                !string.Equals(r.TrangThai, "HangDoiCanKiet", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(r.TrangThai, "Cạn kiệt hàng đợi", StringComparison.OrdinalIgnoreCase)
            ).ToList();

            // Tính theo đúng người phản biện khác nhau.
            // Để độc lập hoàn toàn với thứ tự bản ghi API (dù xuôi, ngược hay xáo trộn),
            // ta xác định thứ tự phân công theo thời điểm gán đầu tiên của mỗi chuyên gia (Min NgayPhanCong, Min MaPhanCong).
            var distinctReviews = actualReviews
                .GroupBy(r => r.MaNguoiDung)
                .Select(g => new
                {
                    FirstAssigned = g.Min(r => r.NgayPhanCong),
                    MinId = g.Min(r => r.MaPhanCong),
                    LatestRecord = g.OrderByDescending(r => r.NgayPhanCong).ThenByDescending(r => r.MaPhanCong).First()
                })
                .OrderBy(x => x.FirstAssigned)
                .ThenBy(x => x.MinId)
                .Select(x => x.LatestRecord)
                .ToList();

            // Kiểm tra toàn bộ chuyên gia còn trong trạng thái dự phòng (Queued):
            var allReserves = actualReviews.Where(IsInQueue).ToList();
            state.InQueueReviewers.AddRange(allReserves);

            // Nếu vòng đánh giá này đã có đủ 2 người tham gia hợp lệ:
            if (distinctReviews.Count(IsActiveParticipant) >= 2)
            {
                foreach (var r in distinctReviews.Where(IsActiveParticipant))
                {
                    if (!state.ActiveReviewers.Any(x => x.MaNguoiDung == r.MaNguoiDung))
                        state.ActiveReviewers.Add(r);
                }
                state.CanDirectAssign = false;
                state.MessageVi = $"Vòng {soVong} đã có đủ 2 chuyên gia tham gia đánh giá. Không cần chỉ định trực tiếp.";
                state.MessageEn = $"Round {soVong} already has 2 participating reviewers. Direct assignment is not required.";
                return state;
            }

            // Phân loại ban đầu vs thay thế:
            List<PhanCongPhanBien> initialQueue;
            List<PhanCongPhanBien> replacements;

            if (distinctReviews.Count >= 4)
            {
                initialQueue = distinctReviews.Take(4).ToList();
                replacements = distinctReviews.Skip(4).ToList();

                var initPending = initialQueue.Where(r => !IsInQueue(r) && !IsActiveParticipant(r) && !IsDeclined(r) && !IsCancelled(r) && !IsExpiredInvitation(r)).ToList();
                state.InitialPendingReviewers.AddRange(initPending);

                // Hàng đợi ban đầu cạn kiệt khi không còn ai dự phòng và số chuyên gia (đã tham gia + đang chờ phản hồi) không thể đủ 2 người
                // Lưu ý: Cờ kỹ thuật HangDoiCanKiet không được phép bỏ qua các chuyên gia dự phòng còn hiệu lực!
                int activeInQueue = initialQueue.Count(IsActiveParticipant);
                state.IsInitialQueueExhausted = (allReserves.Count == 0 && (activeInQueue + initPending.Count < 2 || initPending.Count == 0));
            }
            else if (state.HasExplicitExhaustedFlag)
            {
                // Trường hợp dữ liệu cũ có cờ cạn kiệt nhưng số lượng ban đầu ghi nhận < 4
                initialQueue = new List<PhanCongPhanBien>();
                replacements = distinctReviews;

                // Cờ cạn kiệt chỉ hợp lệ khi thực sự không còn ai dự phòng
                state.IsInitialQueueExhausted = (allReserves.Count == 0);
            }
            else
            {
                // Trường hợp số lượng chuyên gia ban đầu < 4 (ví dụ bài báo giao 2 phản biện ban đầu)
                initialQueue = distinctReviews;
                replacements = new List<PhanCongPhanBien>();

                var initPending = initialQueue.Where(r => !IsInQueue(r) && !IsActiveParticipant(r) && !IsDeclined(r) && !IsCancelled(r) && !IsExpiredInvitation(r)).ToList();
                state.InitialPendingReviewers.AddRange(initPending);

                int activeInQueue = initialQueue.Count(IsActiveParticipant);
                state.IsInitialQueueExhausted = (allReserves.Count == 0 && (activeInQueue + initPending.Count < 2 || initPending.Count == 0) && distinctReviews.Count > 0);
            }

            // Phân loại toàn bộ danh sách (initialQueue + replacements) vào A, B, C:
            foreach (var r in initialQueue)
            {
                if (IsActiveParticipant(r))
                {
                    if (!state.ActiveReviewers.Any(x => x.MaNguoiDung == r.MaNguoiDung))
                        state.ActiveReviewers.Add(r);
                }
                else if (IsDeclined(r))
                {
                    state.InactiveReviewers.Add(r);
                    state.DeclinedCount++;
                }
                else if (IsExpiredInvitation(r))
                {
                    state.InactiveReviewers.Add(r);
                    state.ExpiredInvitationCount++;
                }
                else if (IsCancelled(r))
                {
                    state.InactiveReviewers.Add(r);
                }
            }

            foreach (var r in replacements)
            {
                if (IsActiveParticipant(r))
                {
                    if (!state.ActiveReviewers.Any(x => x.MaNguoiDung == r.MaNguoiDung))
                        state.ActiveReviewers.Add(r);
                }
                else if (IsDeclined(r))
                {
                    state.InactiveReviewers.Add(r);
                    state.DeclinedCount++;
                }
                else if (IsExpiredInvitation(r))
                {
                    state.InactiveReviewers.Add(r);
                    state.ExpiredInvitationCount++;
                }
                else if (IsCancelled(r))
                {
                    state.InactiveReviewers.Add(r);
                }
                else if (IsInQueue(r))
                {
                    if (!state.InQueueReviewers.Contains(r))
                        state.InQueueReviewers.Add(r);
                }
                else
                {
                    // Lời mời thay thế còn hiệu lực, đang chờ phản hồi
                    state.PendingReplacementReviewers.Add(r);
                }
            }

            // 1. Đã đủ 2 người tham gia hợp lệ:
            if (state.ActiveCount >= 2)
            {
                state.CanDirectAssign = false;
                state.MessageVi = $"Vòng {soVong} đã có đủ 2 chuyên gia tham gia đánh giá. Không cần chỉ định trực tiếp.";
                state.MessageEn = $"Round {soVong} already has 2 participating reviewers. Direct assignment is not required.";
                return state;
            }

            // 2. Hàng đợi ban đầu chưa cạn kiệt:
            if (!state.IsInitialQueueExhausted)
            {
                state.CanDirectAssign = false;
                string queueStatusMsgVi = state.InQueueCount > 0
                    ? $"còn {state.InQueueCount} chuyên gia trong hàng đợi dự phòng"
                    : (state.InitialPendingCount > 0 ? $"còn {state.InitialPendingCount} chuyên gia đang chờ phản hồi" : "vẫn còn người phản biện dự phòng");
                string queueStatusMsgEn = state.InQueueCount > 0
                    ? $"{state.InQueueCount} reserve reviewer(s) remain in queue"
                    : (state.InitialPendingCount > 0 ? $"{state.InitialPendingCount} reviewer(s) pending response" : "queue is not exhausted");

                state.MessageVi = $"Chưa thể chỉ định thêm vì vẫn còn người trong danh sách dự phòng ({queueStatusMsgVi}).\nChỉ định thêm khi hết người dự phòng và bài vẫn thiếu người phản biện.";
                state.MessageEn = $"Cannot perform direct assignment: The reviewer queue is not exhausted ({queueStatusMsgEn}).\nDirect assignment is only allowed when the queue is completely exhausted.";
                return state;
            }

            // 3. ĐÃ ĐỦ vị trí đang chờ/tham gia (A + B + InitPending >= 2, tức SlotsNeeded == 0):
            if (state.SlotsNeeded <= 0)
            {
                state.CanDirectAssign = false;
                int totalPending = state.PendingReplacementCount + state.InitialPendingCount;
                state.MessageVi = $"Vòng {soVong} đã có đủ 2 vị trí chuyên gia ({state.ActiveCount} đã tham gia, {totalPending} đang chờ phản hồi). Không thể chỉ định thêm lúc này.";
                state.MessageEn = $"Round {soVong} already has 2 reviewer slots allocated ({state.ActiveCount} active, {totalPending} pending invitation). Direct assignment is not allowed at this time.";
                return state;
            }

            // 4. Hàng đợi cạn kiệt và còn thiếu vị trí (SlotsNeeded > 0):
            state.CanDirectAssign = true;
            state.MessageVi = string.Empty;
            state.MessageEn = string.Empty;
            return state;
        }
    }
}
