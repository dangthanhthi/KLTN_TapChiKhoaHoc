using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public class PhanBienService
    {
        public static string? LastError { get; set; }

        public static bool IsReviewCompleted(PhanCongPhanBien? r)
        {
            if (r == null) return false;
            if (ReviewQueueHelper.IsDeclined(r) || ReviewQueueHelper.IsCancelled(r)
                || string.Equals(r.TrangThai, "Từ chối phản biện", StringComparison.OrdinalIgnoreCase)
                || string.Equals(r.TrangThai, "Đã hủy", StringComparison.OrdinalIgnoreCase)
                || string.Equals(r.TrangThai, "Chờ phản hồi", StringComparison.OrdinalIgnoreCase)
                || string.Equals(r.TrangThai, "Trong hàng đợi", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            if (r.DaDanhGia) return true;
            if (!string.IsNullOrWhiteSpace(r.TrangThai))
            {
                var st = r.TrangThai.Trim();
                if (string.Equals(st, "Đã đánh giá", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(st, "Hoàn thành", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(st, "Completed", StringComparison.OrdinalIgnoreCase))
                {
                    return true;
                }
            }
            return r.DiemTongKet.HasValue && !string.IsNullOrWhiteSpace(r.KienNghi);
        }

        public static List<PhanCongPhanBien> GetPhanCongByBaiBao(int maBaiBao)
        {
            var apiList = JournalApiClient.Read<List<PhanCongPhanBien>>($"/api/desktop-editorial/assignments?maBaiBao={maBaiBao}");
            if (apiList != null) return apiList;

            // Nếu endpoint trả null do lỗi mạng hoặc timeout, tra cứu từ danh sách tổng
            var all = GetAllPhanCong();
            return all.Where(pc => pc.MaBaiBao == maBaiBao).ToList();
        }

        public static List<PhanCongPhanBien> GetAllPhanCong(string? filterStatus = null, bool requireSuccess = false)
        {
            var path = "/api/desktop-editorial/assignments";
            if (!string.IsNullOrWhiteSpace(filterStatus) && filterStatus != "Tất cả" && filterStatus != "Quá hạn")
                path += "?trangThai=" + Uri.EscapeDataString(filterStatus);

            var response = JournalApiClient.Read<List<PhanCongPhanBien>>(path);
            if (response == null && requireSuccess) throw new InvalidOperationException("Unable to load review assignments.");
            var apiList = response ?? new();

            if (string.IsNullOrWhiteSpace(filterStatus) || filterStatus == "Tất cả")
            {
                apiList = apiList.Where(pc => pc.TrangThai != "Đã hủy").ToList();
            }
            else if (filterStatus == "Quá hạn")
            {
                apiList = apiList.Where(pc => pc.TrangThai == "Quá hạn"
                    || (pc.TrangThai == "Chờ phản hồi" && pc.HanPhanHoi.HasValue && pc.HanPhanHoi.Value.Date < TimeZoneHelper.VietnamToday)
                    || (pc.TrangThai != "Đã đánh giá" && pc.TrangThai != "Trong hàng đợi" && pc.TrangThai != "Từ chối phản biện" && pc.TrangThai != "Đã hủy" && pc.HanHoanThanh.HasValue && pc.HanHoanThanh.Value.Date < TimeZoneHelper.VietnamToday))
                    .ToList();
            }

            // Đồng bộ cờ CanXuLyHangDoi từ ReviewQueueHelper nếu máy chủ API trả về build chưa nhúng trường này
            if (apiList.Any() && !apiList.Any(p => p.CanXuLyHangDoi))
            {
                var grouped = apiList.GroupBy(p => (p.MaBaiBao, p.SoVong)).ToList();
                foreach (var g in grouped)
                {
                    var roundList = g.ToList();
                    if (roundList.Any(p => p.ThuTuUuTien.HasValue))
                    {
                        var state = ReviewQueueHelper.Evaluate(g.Key.MaBaiBao, g.Key.SoVong, roundList);
                        if (state.CanDirectAssign && state.SlotsNeeded > 0 && state.IsInitialQueueExhausted)
                        {
                            foreach (var p in roundList)
                            {
                                p.CanXuLyHangDoi = true;
                            }
                        }
                    }
                }
            }

            return apiList;
        }

        public static Dictionary<int, int> GetActiveReviewerWorkloadMap()
        {
            var all = GetAllPhanCong();
            return all
                .Where(p => p.TrangThai == "Chờ phản hồi" || 
                            p.TrangThai == "Đồng ý phản biện" || 
                            p.TrangThai == "Đang đánh giá" || 
                            p.TrangThai == "Đang phản biện")
                .GroupBy(p => p.MaNguoiDung)
                .ToDictionary(g => g.Key, g => g.Count());
        }

        public static PhanCongPhanBien? GetPhanCongById(int maPhanCong)
        {
            var apiItem = JournalApiClient.Read<PhanCongPhanBien>($"/api/desktop-editorial/assignments/{maPhanCong}");
            if (apiItem != null) return apiItem;

            var all = GetAllPhanCong();
            return all.FirstOrDefault(pc => pc.MaPhanCong == maPhanCong);
        }

        public static PhieuDanhGia? GetPhieuDanhGiaByPhanCong(int maPhanCong)
        {
            return JournalApiClient.Read<PhieuDanhGia>($"/api/desktop-editorial/assignments/{maPhanCong}/evaluation");
        }

        public static void EnsureBlindManuscriptExists(int maBaiBao, int soVong = 1)
        {
            // Vô hiệu hóa: Quản lý bản thảo do backend đảm bảo
        }

        public static bool KiemTraXungDotLoiIch(int maBaiBao, int maNguoiDungReviewer, out string? errorMessage)
        {
            errorMessage = null;
            var bb = BaiBaoService.GetBaiBaoById(maBaiBao);
            if (bb != null && bb.MaNguoiDung == maNguoiDungReviewer)
            {
                errorMessage = "Xung đột lợi ích: Tác giả chính không thể làm chuyên gia phản biện bài báo của mình.";
                return false;
            }

            var reviewers = NguoiDungService.GetReviewers();
            var reviewer = reviewers.FirstOrDefault(u => u.MaNguoiDung == maNguoiDungReviewer);
            string? reviewerEmail = reviewer?.Email?.Trim().ToLowerInvariant();

            if (string.IsNullOrWhiteSpace(reviewerEmail))
            {
                var user = NguoiDungService.GetUserById(maNguoiDungReviewer);
                reviewerEmail = user?.Email?.Trim().ToLowerInvariant();
                reviewer ??= user;
            }

            if (bb != null)
            {
                if (!string.IsNullOrWhiteSpace(bb.EmailTacGia) && !string.IsNullOrWhiteSpace(reviewerEmail) &&
                    string.Equals(bb.EmailTacGia.Trim().ToLowerInvariant(), reviewerEmail, StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Xung đột lợi ích: Chuyên gia có email trùng khớp với tác giả chính của bài báo.";
                    return false;
                }

                if (reviewer != null && !string.IsNullOrWhiteSpace(bb.TenTacGia) &&
                    string.Equals(reviewer.HoTen.Trim(), bb.TenTacGia.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = "Xung đột lợi ích: Chuyên gia có họ tên trùng khớp với tác giả chính của bài báo.";
                    return false;
                }
            }

            var coAuthors = BaiBaoService.GetDongTacGia(maBaiBao);
            foreach (var ca in coAuthors)
            {
                if (!string.IsNullOrWhiteSpace(ca.Email) && !string.IsNullOrWhiteSpace(reviewerEmail) &&
                    string.Equals(ca.Email.Trim().ToLowerInvariant(), reviewerEmail, StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = $"Xung đột lợi ích: Đồng tác giả ({ca.HoTen}) không thể làm chuyên gia phản biện bài báo của mình.";
                    return false;
                }

                if (reviewer != null && !string.IsNullOrWhiteSpace(ca.HoTen) &&
                    string.Equals(ca.HoTen.Trim(), reviewer.HoTen.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    errorMessage = $"Xung đột lợi ích: Đồng tác giả ({ca.HoTen}) có họ tên trùng khớp với chuyên gia phản biện.";
                    return false;
                }
            }

            return true;
        }

        public static bool KiemTraChuyenMonReviewer(int maBaiBao, int maNguoiDungReviewer, out string? errorMessage)
        {
            errorMessage = null;
            var bb = BaiBaoService.GetBaiBaoById(maBaiBao);
            if (bb == null || bb.MaChuyenNganh <= 0) return true;

            var reviewers = NguoiDungService.GetReviewers();
            var reviewer = reviewers.FirstOrDefault(u => u.MaNguoiDung == maNguoiDungReviewer)
                           ?? NguoiDungService.GetUserById(maNguoiDungReviewer);
            if (reviewer == null) return true;

            bool hasSpecialties = reviewer.MaChuyenNganhChinh.HasValue || (reviewer.DanhSachChuyenNganh != null && reviewer.DanhSachChuyenNganh.Count > 0);
            if (hasSpecialties)
            {
                bool matches = (reviewer.MaChuyenNganhChinh.HasValue && reviewer.MaChuyenNganhChinh.Value == bb.MaChuyenNganh)
                    || (reviewer.DanhSachChuyenNganh != null && reviewer.DanhSachChuyenNganh.Contains(bb.MaChuyenNganh));
                if (!matches)
                {
                    string specName = reviewer.TenChuyenNganhChinh ?? "chuyên ngành khác";
                    string articleSpec = bb.TenChuyenNganh ?? $"chuyên ngành #{bb.MaChuyenNganh}";
                    errorMessage = $"Không đúng chuyên môn: Chuyên gia {reviewer.HoTen} ({specName}) không phù hợp với bài báo thuộc {articleSpec}.";
                    return false;
                }
            }
            return true;
        }

        public static List<TapTinBaiBao> GetTapTinChoPhanBien(int maBaiBao, int soVong)
        {
            var allFiles = BaiBaoService.GetTapTinBaiBao(maBaiBao);
            var files = allFiles.Where(f => f.SoVong == soVong &&
                (f.LoaiTapTin.Contains("ẩn danh", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("Blind", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("giải trình", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("BM-03", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("đánh dấu", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("chỉnh sửa", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("thể thức", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("sửa đổi", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("bản sửa", StringComparison.OrdinalIgnoreCase)))
                .ToList();

            // Nếu vòng hiện tại chưa có tệp riêng, lấy tệp ẩn danh vòng trước hoặc vòng 1 để phản biện có tài liệu nghiên cứu
            if (files.Count == 0 && soVong > 1)
            {
                files = allFiles.Where(f =>
                    f.LoaiTapTin.Contains("ẩn danh", StringComparison.OrdinalIgnoreCase) ||
                    f.LoaiTapTin.Contains("Blind", StringComparison.OrdinalIgnoreCase) ||
                    f.LoaiTapTin.Contains("chỉnh sửa", StringComparison.OrdinalIgnoreCase))
                    .OrderByDescending(f => f.SoVong)
                    .ToList();
            }

            return files;
        }

        public static void EnsureReviewerSpecialtyExists(int maNguoiDung, int maBaiBao)
        {
            // Vô hiệu hóa: Quản lý chuyên môn do backend đảm nhận
        }

        public static bool DaPhanCongReviewer(int maBaiBao, int maNguoiDung, int soVong)
        {
            var reviews = GetPhanCongByBaiBao(maBaiBao);
            return reviews.Any(r => r.MaNguoiDung == maNguoiDung && r.SoVong == soVong && r.TrangThai != "Từ chối phản biện" && r.TrangThai != "Đã hủy");
        }

        public static bool PhanCongReviewer(int maBaiBao, int maNguoiDung, DateTime hanPhanHoi, DateTime hanHoanThanh, int soVong = 1)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            LastError = null;
            if (soVong < 1)
            {
                LastError = "Vòng phản biện phải lớn hơn hoặc bằng 1.";
                return false;
            }

            var bb = BaiBaoService.GetBaiBaoById(maBaiBao);
            if (bb == null)
            {
                LastError = "Không tìm thấy thông tin bài báo trong hệ thống.";
                return false;
            }

            if (string.Equals(bb.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã xuất bản chính thức, không thể phân công phản biện.";
                return false;
            }

            if (bb.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã bị từ chối, không thể phân công phản biện.";
                return false;
            }

            if (bb.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã được rút, không thể phân công phản biện.";
                return false;
            }

            // Chốt chặn sơ duyệt: Nếu bản thảo đang Chờ sơ duyệt, bắt buộc phải đạt kiểm tra đạo văn trước
            if (string.Equals(bb.TrangThai, "Chờ sơ duyệt", StringComparison.OrdinalIgnoreCase))
            {
                if (!BaiBaoService.DaSoDuyetDat(maBaiBao, out decimal tyLe, out string kl))
                {
                    LastError = $"Bản thảo chưa đạt yêu cầu sơ duyệt (Tỷ lệ tương đồng {tyLe:F1}%, {kl}). Vui lòng hoàn tất sơ duyệt trước khi phân công phản biện.";
                    return false;
                }
            }

            // Kiểm tra trùng chuyên gia ở cùng một vòng phản biện
            if (DaPhanCongReviewer(maBaiBao, maNguoiDung, soVong))
            {
                LastError = $"Chuyên gia này đã được phân công thẩm định bài báo ở Vòng {soVong} rồi.";
                return false;
            }

            // Kiểm tra thời hạn
            if (hanPhanHoi.Date < TimeZoneHelper.VietnamToday)
            {
                LastError = "Hạn phản hồi lời mời không được ở trong quá khứ.";
                return false;
            }

            if (hanHoanThanh.Date < hanPhanHoi.Date)
            {
                LastError = "Hạn nộp phiếu đánh giá phải sau hạn phản hồi lời mời.";
                return false;
            }

            if ((hanHoanThanh.Date - hanPhanHoi.Date).TotalDays < 3)
            {
                LastError = "Hạn nộp phiếu phải sau hạn trả lời ít nhất 3 ngày.";
                return false;
            }

            // Kiểm tra xung đột lợi ích COI
            if (!KiemTraXungDotLoiIch(maBaiBao, maNguoiDung, out string? coiErr))
            {
                LastError = coiErr;
                return false;
            }

            // Kiểm tra phù hợp chuyên môn
            if (!KiemTraChuyenMonReviewer(maBaiBao, maNguoiDung, out string? specErr))
            {
                LastError = specErr;
                return false;
            }

            var res = JournalApiClient.Post("/api/phanbien/assign", new
            {
                maBaiBao,
                maNguoiDungReviewer = maNguoiDung,
                soVong,
                hanPhanHoi = hanPhanHoi.Date,
                hanHoanThanh = hanHoanThanh.Date
            });

            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                bool success = (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True) ||
                               (res.Value.TryGetProperty("maPhanCong", out var idProp) && (idProp.ValueKind == System.Text.Json.JsonValueKind.Number && idProp.GetInt32() > 0));

                if (success)
                {
                    if (string.Equals(bb.TrangThai, "Chờ sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(bb.TrangThai, "Chờ phản biện", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!BaiBaoService.ChuyenTrangThai(maBaiBao, "Đang phản biện", $"Phân công chuyên gia phản biện Vòng {soVong} - Bắt đầu thẩm định chuyên môn", bb.TrangThai))
                        {
                            LastError = "Đã tạo phân công nhưng chưa đổi được trạng thái bài báo: " + BaiBaoService.LastError + " Vui lòng tải lại hồ sơ; không tạo lại phân công này.";
                            return false;
                        }
                    }
                    return true;
                }
                LastError = JournalApiClient.ReadMessage(res.Value) ?? JournalApiClient.LastError ?? "Phản hồi không thành công từ hệ thống.";
                return false;
            }

            LastError = JournalApiClient.LastError ?? "Phản hồi từ hệ thống không đầy đủ. Hãy thử lại.";
            return false;
        }

        public static bool MoiPhanBienThuBa(int maBaiBao, int maNguoiDung, DateTime hanPhanHoi, DateTime hanHoanThanh, string lyDo, int soVong = 1)
        {
            if (!AuthService.IsLoggedIn || !AuthService.IsActingAsEIC()) { LastError = "Chỉ Tổng biên tập đang sử dụng vai trò Tổng biên tập được chỉ định phản biện thứ ba."; return false; }
            LastError = null;

            if (string.IsNullOrWhiteSpace(lyDo))
            {
                LastError = "Nhập lý do mời phản biện bổ sung, ví dụ: hai người phản biện có ý kiến trái ngược.";
                return false;
            }

            var bb = BaiBaoService.GetBaiBaoById(maBaiBao);
            if (bb == null)
            {
                LastError = "Không tìm thấy thông tin bài báo trong hệ thống.";
                return false;
            }

            if (string.Equals(bb.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã xuất bản chính thức, không thể mời phản biện thứ 3.";
                return false;
            }

            if (bb.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã bị từ chối, không thể mời phản biện thứ 3.";
                return false;
            }

            if (bb.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã được rút, không thể mời phản biện thứ 3.";
                return false;
            }

            // Kiểm tra trùng chuyên gia ở cùng một vòng phản biện
            if (DaPhanCongReviewer(maBaiBao, maNguoiDung, soVong))
            {
                LastError = "Người phản biện bổ sung không được trùng người đã phân công trong vòng này.";
                return false;
            }

            // Kiểm tra thời hạn
            if (hanPhanHoi.Date < TimeZoneHelper.VietnamToday)
            {
                LastError = "Hạn phản hồi lời mời không được ở trong quá khứ.";
                return false;
            }

            if (hanHoanThanh.Date < hanPhanHoi.Date)
            {
                LastError = "Hạn nộp phiếu đánh giá phải sau hạn phản hồi lời mời.";
                return false;
            }

            if ((hanHoanThanh.Date - hanPhanHoi.Date).TotalDays < 3)
            {
                LastError = "Hạn nộp phiếu phải sau hạn trả lời ít nhất 3 ngày.";
                return false;
            }

            if (!KiemTraXungDotLoiIch(maBaiBao, maNguoiDung, out string? coiErr))
            {
                LastError = coiErr;
                return false;
            }

            if (!KiemTraChuyenMonReviewer(maBaiBao, maNguoiDung, out string? specErr))
            {
                LastError = specErr;
                return false;
            }

            var res = JournalApiClient.Post("/api/phanbien/assign", new
            {
                maBaiBao,
                maNguoiDungReviewer = maNguoiDung,
                soVong,
                hanPhanHoi = hanPhanHoi.Date,
                hanHoanThanh = hanHoanThanh.Date,
                lyDo = lyDo.Trim()
            });

            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                bool success = (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True) ||
                               (res.Value.TryGetProperty("maPhanCong", out var idProp) && (idProp.ValueKind == System.Text.Json.JsonValueKind.Number && idProp.GetInt32() > 0));

                if (success)
                {
                    if (!string.Equals(bb.TrangThai, "Đang phản biện", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!BaiBaoService.ChuyenTrangThai(maBaiBao, "Đang phản biện", $"Mời chuyên gia phản biện thứ 3 Vòng {soVong}: {lyDo.Trim()}", bb.TrangThai))
                        {
                            LastError = "Đã tạo phân công người phản biện thứ ba nhưng chưa đổi được trạng thái bài báo: " + BaiBaoService.LastError + " Vui lòng tải lại hồ sơ; không tạo lại phân công này.";
                            return false;
                        }
                    }
                    return true;
                }
                LastError = JournalApiClient.ReadMessage(res.Value) ?? JournalApiClient.LastError ?? "Phản hồi không thành công từ hệ thống.";
                return false;
            }

            LastError = JournalApiClient.LastError ?? "Phản hồi từ hệ thống không đầy đủ. Hãy thử lại.";
            return false;
        }

        /// <summary>
        /// [WF-3] Tái thẩm định Vòng 2 (1-Click):
        /// Chỉ kế thừa các chuyên gia phản biện ĐÃ HOÀN THÀNH đánh giá ở Vòng 1 sang Vòng 2.
        /// Chặn bài đã xuất bản, bị từ chối, đã rút hoặc chưa đủ điều kiện tái thẩm định.
        /// Phân biệt rõ phân công thành công toàn bộ, một phần hoặc thất bại.
        /// </summary>
        public static bool TaiThamDinhVong2(int maBaiBao, out int reassignedCount, out string? message, List<int>? reviewerIdsToInherit = null)
        {
            reassignedCount = 0;
            message = null;
            if (!EditorialAccess.RequireManagement(out message)) { LastError = message; return false; }

            // 1. Kiểm tra trạng thái bài báo mới nhất
            var article = BaiBaoService.GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                message = "Không tìm thấy thông tin bài báo trong hệ thống.";
                return false;
            }

            if (string.Equals(article.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                message = "Bản thảo đã xuất bản chính thức, không thể phân công tái thẩm định.";
                return false;
            }

            if (article.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
            {
                message = "Bản thảo đã bị từ chối, không thể phân công tái thẩm định.";
                return false;
            }

            if (article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                message = "Bản thảo đã được rút, không thể phân công tái thẩm định.";
                return false;
            }

            // Chỉ cho phép bài đang ở giai đoạn chỉnh sửa, đã nộp bản sửa hoặc chờ quyết định
            bool isEligibleStatus = string.Equals(article.TrangThai, "Chờ chỉnh sửa", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(article.TrangThai, "Đã gửi bản sửa", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(article.TrangThai, "Chờ quyết định", StringComparison.OrdinalIgnoreCase)
                                 || string.Equals(article.TrangThai, "Đang phản biện", StringComparison.OrdinalIgnoreCase);

            if (!isEligibleStatus)
            {
                message = $"Trạng thái hiện tại của bản thảo ('{article.TrangThai}') không thuộc diện tái thẩm định Vòng 2.";
                return false;
            }

            // 2. Kiểm tra danh sách phân công hiện có
            var existingReviews = GetPhanCongByBaiBao(maBaiBao);
            if (existingReviews == null || existingReviews.Count == 0)
            {
                message = "Bài chưa có người phản biện vòng 1 để mời lại.";
                return false;
            }

            // Lọc các chuyên gia đã hoàn thành đánh giá ở Vòng 1
            var round1Completed = existingReviews
                .Where(r => r.SoVong == 1 && IsReviewCompleted(r))
                .GroupBy(r => r.MaNguoiDung)
                .Select(g => g.First())
                .ToList();

            if (round1Completed.Count == 0)
            {
                message = "Chưa có người nộp phiếu ở vòng 1 để mời lại ở vòng 2.";
                return false;
            }

            if (reviewerIdsToInherit != null && reviewerIdsToInherit.Count > 0)
            {
                if (reviewerIdsToInherit.Distinct().Count() < 2 || reviewerIdsToInherit.Any(id => !round1Completed.Any(r => r.MaNguoiDung == id)))
                {
                    message = "Vui lòng chọn tối thiểu 2 chuyên gia đã hoàn thành Vòng 1.";
                    return false;
                }
                round1Completed = round1Completed.Where(r => reviewerIdsToInherit.Contains(r.MaNguoiDung)).ToList();
                if (round1Completed.Count == 0)
                {
                    message = "Không có người đủ điều kiện trong danh sách mời lại ở vòng 2.";
                    return false;
                }
            }
            else if (round1Completed.Count > 2)
            {
                message = $"Bản thảo có {round1Completed.Count} chuyên gia hoàn thành Vòng 1. Chọn 2 người để mời đánh giá lại ở vòng 2.";
                return false;
            }

            // Kiểm tra xem Vòng 2 đã có chuyên gia đang thẩm định chưa
            var round2Active = existingReviews
                .Where(r => r.SoVong == 2 && r.TrangThai != "Từ chối phản biện" && r.TrangThai != "Đã hủy")
                .ToList();

            if (round1Completed.Count < 2)
            {
                message = "Cần ít nhất 2 người đã nộp phiếu vòng 1 để mời lại ở vòng 2.";
                return false;
            }
            var expectedIds = round1Completed.Select(r => r.MaNguoiDung).ToHashSet();
            if (round2Active.Any(r => !expectedIds.Contains(r.MaNguoiDung)))
            {
                message = "Vòng 2 đã có người khác được phân công. Hãy kiểm tra lại danh sách.";
                return false;
            }
            if (round2Active.Select(r => r.MaNguoiDung).ToHashSet().SetEquals(expectedIds))
            {
                if (!string.Equals(article.TrangThai, "Đang phản biện", StringComparison.OrdinalIgnoreCase))
                {
                    bool statusFixed = BaiBaoService.ChuyenTrangThai(maBaiBao, "Đang phản biện", "Bắt đầu đánh giá lại vòng 2 với người phản biện vòng 1", article.TrangThai);
                    if (statusFixed)
                    {
                        reassignedCount = round2Active.Count;
                        message = $"Đã phân công lại {reassignedCount} người để đánh giá vòng 2.";
                        return true;
                    }
                    message = $"Đã có {round2Active.Count} chuyên gia Vòng 2 nhưng cập nhật trạng thái thất bại: {BaiBaoService.LastError ?? "Lỗi hệ thống"}";
                    return false;
                }

                message = $"Bản thảo đã có đủ {round2Active.Count} chuyên gia đang thực hiện thẩm định Vòng 2.";
                return false;
            }

            var round2AssignedIds = round2Active.Select(r => r.MaNguoiDung).ToHashSet();
            var toAssign = round1Completed.Where(r => !round2AssignedIds.Contains(r.MaNguoiDung)).ToList();

            if (toAssign.Count == 0)
            {
                message = "Tất cả người đã nộp phiếu vòng 1 đều đã được mời ở vòng 2.";
                return false;
            }

            DateTime hanPhanHoi = DateTime.Today.AddDays(7);
            DateTime hanHoanThanh = DateTime.Today.AddDays(20);

            int successCount = 0;
            var failedNames = new List<string>();

            foreach (var rev in toAssign)
            {
                bool ok = PhanCongReviewer(maBaiBao, rev.MaNguoiDung, hanPhanHoi, hanHoanThanh, soVong: 2);
                if (ok)
                {
                    successCount++;
                }
                else
                {
                    failedNames.Add(rev.TenPhanBien ?? $"Chuyên gia #{rev.MaNguoiDung}");
                }
            }

            reassignedCount = successCount;
            if (successCount == 0)
            {
                message = $"Không thể phân công chuyên gia sang Vòng 2: {LastError ?? "Lỗi hệ thống"}";
                return false;
            }

            // 4. Đồng bộ trạng thái bài báo sang "Đang phản biện" nếu cần
            bool statusOk = true;
            string? statusErr = null;
            if (!string.Equals(article.TrangThai, "Đang phản biện", StringComparison.OrdinalIgnoreCase))
            {
                statusOk = BaiBaoService.ChuyenTrangThai(maBaiBao, "Đang phản biện", "Bắt đầu đánh giá lại vòng 2 với người phản biện vòng 1", article.TrangThai);
                if (!statusOk)
                {
                    statusErr = BaiBaoService.LastError ?? "Không thể cập nhật trạng thái bài báo sang Đang phản biện.";
                }
            }

            // 5. Phân biệt thành công toàn bộ vs một phần
            if (failedNames.Count > 0)
            {
                message = $"Phân công một phần: Đã phân công thành công {successCount}/{toAssign.Count} chuyên gia sang Vòng 2. Thất bại: {string.Join(", ", failedNames)}."
                    + (!statusOk ? $" (Lỗi đổi trạng thái: {statusErr})" : "");
                return false;
            }

            if (!statusOk)
            {
                message = $"Đã phân công {successCount} chuyên gia sang Vòng 2 nhưng cập nhật trạng thái bài báo thất bại: {statusErr}";
                return false;
            }

            message = $"Đã phân công lại {successCount} người đã nộp phiếu vòng 1 để đánh giá vòng 2.";
            return true;
        }

        public static bool XoaPhanCong(int maPhanCong)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            LastError = null;

            var current = GetPhanCongById(maPhanCong);
            if (current != null && IsReviewCompleted(current))
            {
                LastError = "Không thể hủy phân công chuyên gia đã hoàn tất nộp phiếu đánh giá chuyên môn.";
                return false;
            }

            var res = JournalApiClient.Post($"/api/editorial-articles/assignments/{maPhanCong}/remove", new { });
            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object &&
                res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
            {
                return true;
            }

            LastError = JournalApiClient.LastError ?? "Không thể hủy phân công phản biện.";
            return false;
        }

        public static bool ChiDinhBoSung(int articleId, int reviewerId, int round, DateTime responseDue, DateTime completionDue, string reason) =>
            JournalApiClient.Post("/api/phanbien/assign-direct-reviewer", new
            {
                maBaiBao = articleId,
                maNguoiDungReviewer = reviewerId,
                soVong = round,
                hanPhanHoi = responseDue.Date,
                hanHoanThanh = completionDue.Date,
                lyDoChiDinh = reason
            }) != null;

        public static bool NhacPhanBien(int assignmentId) =>
            JournalApiClient.Post($"/api/workflows/assignments/{assignmentId}/remind", new { }) != null;

        public static bool TuChoiPhanBien(int maPhanCong, string? lyDo = null)
        {
            if (!EditorialAccess.CanRespondToReview) { LastError = "Chỉ chuyên gia trong vai trò phản biện được phản hồi lời mời hoặc nộp đánh giá của mình."; return false; }
            LastError = null;

            var current = GetPhanCongById(maPhanCong);
            if (!EditorialAccess.OwnsReview(current) || (current!.TrangThai != "Chờ phản hồi" && current.TrangThai != "Pending"))
            {
                LastError = "Lời mời không thuộc chuyên gia hiện tại hoặc không còn chờ phản hồi.";
                return false;
            }

            if (current!.LaChiDinhTrucTiep)
            {
                LastError = "Đây là nhiệm vụ được chỉ định, không thể từ chối. Liên hệ Biên tập viên nếu cần đổi người.";
                return false;
            }

            if (current != null && IsReviewCompleted(current))
            {
                LastError = "Chuyên gia đã hoàn tất thẩm định, không thể thay đổi sang từ chối.";
                return false;
            }

            var res = JournalApiClient.Post($"/api/phanbien/assignments/{maPhanCong}/decline", new { lyDo });
            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object &&
                res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
            {
                return true;
            }

            LastError = JournalApiClient.LastError ?? "Không thể từ chối phản biện.";
            return false;
        }

        public static bool ChapNhanPhanBien(int maPhanCong)
        {
            if (!EditorialAccess.CanRespondToReview) { LastError = "Chỉ chuyên gia trong vai trò phản biện được phản hồi lời mời hoặc nộp đánh giá của mình."; return false; }
            LastError = null;

            var current = GetPhanCongById(maPhanCong);
            if (!EditorialAccess.OwnsReview(current) || (current!.TrangThai != "Chờ phản hồi" && current.TrangThai != "Pending"))
            {
                LastError = "Lời mời không thuộc chuyên gia hiện tại hoặc không còn chờ phản hồi.";
                return false;
            }

            if (current != null && IsReviewCompleted(current))
            {
                return true;
            }

            var res = JournalApiClient.Post($"/api/phanbien/assignments/{maPhanCong}/accept", new { });
            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object &&
                res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
            {
                return true;
            }

            LastError = (res.HasValue ? JournalApiClient.ReadMessage(res.Value) : null) ?? JournalApiClient.LastError ?? "Không thể chấp nhận phản biện.";
            return false;
        }

        public static bool GiaHanPhanBien(int maPhanCong, DateTime hanHoanThanhMoi, string? lyDo = null)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            LastError = null;

            if (hanHoanThanhMoi.Date <= TimeZoneHelper.VietnamToday)
            {
                LastError = "Hạn hoàn thành mới phải ở thời điểm tương lai.";
                return false;
            }

            var current = GetPhanCongById(maPhanCong);
            if (current != null)
            {
                if (IsReviewCompleted(current))
                {
                    LastError = "Chuyên gia đã hoàn tất thẩm định, không cần gia hạn thời gian.";
                    return false;
                }

                if (current.HanHoanThanh.HasValue && hanHoanThanhMoi.Date <= current.HanHoanThanh.Value.Date)
                {
                    LastError = "Hạn gia hạn mới phải sau hạn hoàn thành hiện tại.";
                    return false;
                }
            }

            var payload = new
            {
                hanHoanThanh = hanHoanThanhMoi.Date,
                lyDo = lyDo?.Trim(),
                reason = lyDo?.Trim()
            };

            var res = JournalApiClient.Post($"/api/editorial-articles/assignments/{maPhanCong}/extend", payload);
            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object &&
                res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
            {
                if (current != null)
                {
                    string reviewerName = !string.IsNullOrWhiteSpace(current.TenPhanBien) ? current.TenPhanBien : $"ID {current.MaNguoiDung}";
                    string note = string.IsNullOrWhiteSpace(lyDo)
                        ? $"Gia hạn thời gian phản biện cho chuyên gia {reviewerName} đến ngày {hanHoanThanhMoi:dd/MM/yyyy}."
                        : $"Gia hạn thời gian phản biện cho chuyên gia {reviewerName} đến ngày {hanHoanThanhMoi:dd/MM/yyyy}. Lý do: {lyDo.Trim()}";
                    try
                    {
                        var bb = BaiBaoService.GetBaiBaoById(current.MaBaiBao);
                        if (bb != null)
                        {
                            BaiBaoService.ChuyenTrangThai(current.MaBaiBao, bb.TrangThai, note, bb.TrangThai);
                        }
                    }
                    catch { }
                }
                return true;
            }

            LastError = JournalApiClient.LastError ?? "Không thể gia hạn thời gian phản biện.";
            return false;
        }

        public static bool LuuPhieuDanhGia(int maPhanCong, decimal tinhMoi, decimal phuongPhap, decimal ketQua, decimal trinhBay, string nhanXetTacGia, string? nhanXetBaoMat, string kienNghi)
        {
            if (!EditorialAccess.CanRespondToReview) { LastError = "Chỉ chuyên gia trong vai trò phản biện được phản hồi lời mời hoặc nộp đánh giá của mình."; return false; }
            LastError = null;

            bool isReviewer = AuthService.CurrentUser != null && AuthService.CurrentUser.DanhSachVaiTro.Any(r =>
                r.Contains("Phản biện", StringComparison.OrdinalIgnoreCase) ||
                r.Contains("Reviewer", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("PhanBien", StringComparison.OrdinalIgnoreCase));

            if (!isReviewer)
            {
                LastError = "Biên tập viên không được chấm điểm hoặc nộp phiếu thay người phản biện.";
                return false;
            }

            // Kiểm tra thang điểm rubric 0.0 - 10.0
            if (tinhMoi < 0m || tinhMoi > 10m || phuongPhap < 0m || phuongPhap > 10m || ketQua < 0m || ketQua > 10m || trinhBay < 0m || trinhBay > 10m)
            {
                LastError = "Điểm đánh giá từng tiêu chí của phiếu phản biện phải nằm trong thang điểm từ 0.0 đến 10.0.";
                return false;
            }

            // Kiểm tra nội dung nhận xét bắt buộc
            if (string.IsNullOrWhiteSpace(nhanXetTacGia) || nhanXetTacGia.Trim().Length < 10)
            {
                LastError = "Vui lòng nhập nội dung nhận xét chi tiết gửi tác giả (tối thiểu 10 ký tự).";
                return false;
            }

            // Kiểm tra kiến nghị học thuật bắt buộc
            if (string.IsNullOrWhiteSpace(kienNghi))
            {
                LastError = "Vui lòng chọn kết luận/kiến nghị đánh giá (Chấp nhận đăng, Chỉnh sửa, hoặc Từ chối đăng).";
                return false;
            }

            var validRecommendations = new[] { "Chấp nhận đăng", "Chỉnh sửa nhỏ", "Chỉnh sửa lớn", "Chỉnh sửa", "Từ chối đăng", "Chỉnh sửa nhỏ không cần phản biện lại", "Chỉnh sửa lớn cần phản biện lại", "Chỉnh sửa lớn và phản biện lại", "Chỉnh sửa lớn và phản biện lại vòng 2" };
            if (!validRecommendations.Contains(kienNghi.Trim(), StringComparer.OrdinalIgnoreCase))
            {
                LastError = "Kiến nghị đánh giá không hợp lệ.";
                return false;
            }

            // Kiểm tra trạng thái phân công và bài báo
            var pc = GetPhanCongById(maPhanCong);
            if (pc == null || pc.MaNguoiDung != AuthService.CurrentUser!.MaNguoiDung)
            {
                LastError = "Không xác minh được phân công thuộc chuyên gia đang đăng nhập.";
                return false;
            }
            if (!string.Equals(pc.TrangThai, "Đang đánh giá", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(pc.TrangThai, "Đồng ý phản biện", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(pc.TrangThai, "Đã nhận lời", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(pc.TrangThai, "Đang phản biện", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Chỉ phân công đã nhận lời và đang thực hiện mới được nộp phiếu.";
                return false;
            }
            if (pc != null)
            {
                if (IsReviewCompleted(pc))
                {
                    LastError = "Chuyên gia đã hoàn tất nộp phiếu đánh giá chuyên môn trước đó.";
                    return false;
                }

                if (ReviewQueueHelper.IsDeclined(pc) || ReviewQueueHelper.IsCancelled(pc))
                {
                    LastError = "Phân công phản biện này đã bị từ chối hoặc hủy, không thể nộp phiếu đánh giá.";
                    return false;
                }

                var bb = BaiBaoService.GetBaiBaoById(pc.MaBaiBao);
                if (bb == null || bb.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
                {
                    LastError = "Không xác minh được bài báo hoặc bài đã bị từ chối.";
                    return false;
                }
                if (bb != null)
                {
                    if (string.Equals(bb.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
                    {
                        LastError = "Bản thảo đã xuất bản chính thức, không thể tiếp nhận thêm phiếu đánh giá.";
                        return false;
                    }
                    if (bb.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
                    {
                        LastError = "Bản thảo đã được rút, không thể tiếp nhận thêm phiếu đánh giá.";
                        return false;
                    }
                }
            }

            decimal tongKet = Math.Round((tinhMoi + phuongPhap + ketQua + trinhBay) / 4m, 1);

            var res = JournalApiClient.Post("/api/phanbien/evaluate", new
            {
                maPhanCong,
                diemTinhMoi = tinhMoi,
                diemPhuongPhap = phuongPhap,
                diemKetQua = ketQua,
                diemTrinhBay = trinhBay,
                diemTongKet = tongKet,
                nhanXetChoTacGia = nhanXetTacGia.Trim(),
                nhanXetBaoMat = nhanXetBaoMat?.Trim(),
                kienNghi = kienNghi.Trim()
            });

            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                LastError = JournalApiClient.ReadMessage(res.Value) ?? JournalApiClient.LastError ?? "Không thể lưu phiếu đánh giá.";
                return false;
            }

            LastError = JournalApiClient.LastError ?? "Không thể lưu phiếu đánh giá.";
            return false;
        }

        public static bool PhanCongHangDoiReviewer(int maBaiBao, int soVong, DateTime hanPhanHoi, DateTime hanHoanThanh, List<PhanBienUuTienItem> danhSach)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            LastError = null;
            if (danhSach == null || danhSach.Count != 4)
            {
                LastError = "Danh sách phân công phải có đúng 4 chuyên gia phản biện.";
                return false;
            }

            if (danhSach.Select(x => x.MaNguoiDung).Distinct().Count() < 4)
            {
                LastError = "Danh sách hàng đợi phải gồm 4 chuyên gia khác nhau (không được chọn trùng).";
                return false;
            }

            var bb = BaiBaoService.GetBaiBaoById(maBaiBao);
            if (bb == null)
            {
                LastError = "Không tìm thấy thông tin bài báo trong hệ thống.";
                return false;
            }

            if (string.Equals(bb.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã xuất bản chính thức, không thể phân công hàng đợi phản biện.";
                return false;
            }

            if (bb.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã bị từ chối, không thể phân công hàng đợi phản biện.";
                return false;
            }

            if (bb.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã được rút, không thể phân công hàng đợi phản biện.";
                return false;
            }

            // Chốt chặn sơ duyệt: Nếu bản thảo đang Chờ sơ duyệt, bắt buộc phải đạt kiểm tra đạo văn trước
            if (string.Equals(bb.TrangThai, "Chờ sơ duyệt", StringComparison.OrdinalIgnoreCase))
            {
                if (!BaiBaoService.DaSoDuyetDat(maBaiBao, out decimal tyLe, out string kl))
                {
                    LastError = $"Bản thảo chưa đạt yêu cầu sơ duyệt (Tỷ lệ tương đồng {tyLe:F1}%, {kl}). Vui lòng hoàn tất sơ duyệt trước khi phân công hàng đợi phản biện.";
                    return false;
                }
            }

            // Kiểm tra thời hạn
            if (hanPhanHoi.Date < TimeZoneHelper.VietnamToday)
            {
                LastError = "Hạn phản hồi lời mời không được ở trong quá khứ.";
                return false;
            }

            if (hanHoanThanh.Date < hanPhanHoi.Date)
            {
                LastError = "Hạn nộp phiếu đánh giá phải sau hạn phản hồi lời mời.";
                return false;
            }

            if ((hanHoanThanh.Date - hanPhanHoi.Date).TotalDays < 3)
            {
                LastError = "Hạn nộp phiếu phải sau hạn trả lời ít nhất 3 ngày.";
                return false;
            }

            foreach (var pb in danhSach)
            {
                if (!KiemTraXungDotLoiIch(maBaiBao, pb.MaNguoiDung, out string? coiErr))
                {
                    LastError = coiErr;
                    return false;
                }

                if (!KiemTraChuyenMonReviewer(maBaiBao, pb.MaNguoiDung, out string? specErr))
                {
                    LastError = specErr;
                    return false;
                }
            }

            var payload = new
            {
                maBaiBao,
                soVong,
                hanPhanHoi = hanPhanHoi.Date,
                hanHoanThanh = hanHoanThanh.Date,
                danhSachPhanBien = danhSach.Select(x => new
                {
                    maNguoiDung = x.MaNguoiDung,
                    thuTuUuTien = x.ThuTuUuTien
                }).ToList()
            };

            var result = JournalApiClient.Post("/api/phanbien/assign-priority-queue", payload);
            if (result != null && result.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (result.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                LastError = JournalApiClient.ReadMessage(result.Value) ?? "Hệ thống chưa xác nhận thao tác thành công.";
                return false;
            }

            LastError = JournalApiClient.LastError ?? "Chưa nhận được phản hồi từ hệ thống.";
            return false;
        }

        public static ReviewQueueState EvaluateQueueState(int maBaiBao, int soVong, List<PhanCongPhanBien>? reviews = null, bool isEn = false)
        {
            reviews ??= GetPhanCongByBaiBao(maBaiBao);
            var roundReviews = reviews.Where(r => r.SoVong == soVong).ToList();
            return ReviewQueueHelper.Evaluate(maBaiBao, soVong, roundReviews, isEn);
        }

        public static bool ChiDinhTrucTiepReviewer(int maBaiBao, int maNguoiDungReviewer, DateTime hanPhanHoi, DateTime hanHoanThanh, string lyDo, int soVong = 1)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            LastError = null;
            if (maNguoiDungReviewer <= 0)
            {
                LastError = "Vui lòng chọn chuyên gia phản biện hợp lệ.";
                return false;
            }

            if (!KiemTraXungDotLoiIch(maBaiBao, maNguoiDungReviewer, out string? coiErr))
            {
                LastError = coiErr;
                return false;
            }

            var currentReviews = GetPhanCongByBaiBao(maBaiBao);
            var queueState = EvaluateQueueState(maBaiBao, soVong, currentReviews);
            if (!queueState.CanDirectAssign || queueState.SlotsNeeded <= 0)
            {
                LastError = !string.IsNullOrEmpty(queueState.MessageVi)
                    ? queueState.MessageVi
                    : $"Vòng {soVong} đã có đủ số vị trí chuyên gia ({queueState.ActiveCount} đã tham gia, {queueState.PendingReplacementCount} đang chờ phản hồi). Không thể chỉ định thêm.";
                return false;
            }

            if (currentReviews.Any(r => r.MaNguoiDung == maNguoiDungReviewer && r.SoVong == soVong &&
                                        !ReviewQueueHelper.IsDeclined(r) && !ReviewQueueHelper.IsCancelled(r) && !ReviewQueueHelper.IsExpiredInvitation(r)))
            {
                LastError = "Chuyên gia này đã được phân công trong vòng thẩm định này rồi.";
                return false;
            }

            var payload = new
            {
                maBaiBao,
                maNguoiDungReviewer,
                soVong,
                hanPhanHoi = hanPhanHoi.Date,
                hanHoanThanh = hanHoanThanh.Date,
                lyDoChiDinh = lyDo
            };

            var result = JournalApiClient.Post("/api/phanbien/assign-direct-reviewer", payload);
            if (result != null && result.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (result.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                LastError = JournalApiClient.ReadMessage(result.Value) ?? "Hệ thống chưa xác nhận thao tác thành công.";
                return false;
            }

            LastError = JournalApiClient.LastError ?? "Chưa nhận được phản hồi từ hệ thống.";
            return false;
        }

        public static KetQuaDongThuanPhanBien KiemTraDongThuan(int maBaiBao, int soVong = 0) => PhanTichDongThuan(maBaiBao, soVong);

        public static KetQuaDongThuanPhanBien PhanTichDongThuan(int maBaiBao, int soVong = 0)
        {
            var allReviews = GetPhanCongByBaiBao(maBaiBao);
            int targetRound = soVong > 0 ? soVong : (allReviews.Any() ? allReviews.Max(r => r.SoVong) : 1);
            var roundReviews = allReviews.Where(r => r.SoVong == targetRound).ToList();

            var completedReviews = roundReviews.Where(r =>
                r.DaDanhGia ||
                IsReviewCompleted(r) ||
                r.DiemTongKet.HasValue ||
                !string.IsNullOrWhiteSpace(r.KienNghi)
            ).ToList();

            var res = new KetQuaDongThuanPhanBien
            {
                MaBaiBao = maBaiBao,
                SoVong = targetRound,
                SoLuongDaDanhGia = completedReviews.Count,
                ChuyenGia1 = completedReviews.ElementAtOrDefault(0),
                ChuyenGia2 = completedReviews.ElementAtOrDefault(1)
            };

            if (res.ChuyenGia1 != null) res.Phieu1 = GetPhieuDanhGiaByPhanCong(res.ChuyenGia1.MaPhanCong);
            if (res.ChuyenGia2 != null) res.Phieu2 = GetPhieuDanhGiaByPhanCong(res.ChuyenGia2.MaPhanCong);

            // Kiểm tra xem có PB3 trong vòng này không
            if (res.ChuyenGia1 != null && res.ChuyenGia2 != null)
            {
                var pb3 = roundReviews.FirstOrDefault(r => r.MaNguoiDung != res.ChuyenGia1.MaNguoiDung 
                                                        && r.MaNguoiDung != res.ChuyenGia2.MaNguoiDung
                                                        && !ReviewQueueHelper.IsDeclined(r) 
                                                        && !ReviewQueueHelper.IsCancelled(r) 
                                                        && !ReviewQueueHelper.IsInQueue(r));
                if (pb3 != null)
                {
                    res.CoPhanBien3 = true;
                    res.ChuyenGia3 = pb3;
                    if (IsReviewCompleted(pb3))
                    {
                        res.Phieu3 = GetPhieuDanhGiaByPhanCong(pb3.MaPhanCong);
                    }
                }
            }

            if (res.SoLuongDaDanhGia < 2)
            {
                res.KetLuanDongThuan = $"Chưa đủ 02 phiếu đánh giá chuyên môn hoàn tất (Hiện có {res.SoLuongDaDanhGia}/2).";
                return res;
            }

            // Lấy điểm tổng kết và kiến nghị
            decimal? score1 = res.Phieu1?.DiemTongKet ?? res.ChuyenGia1?.DiemTongKet;
            decimal? score2 = res.Phieu2?.DiemTongKet ?? res.ChuyenGia2?.DiemTongKet;
            if (score1.HasValue && score2.HasValue)
            {
                res.ChenhLechDiem = Math.Abs(score1.Value - score2.Value);
            }

            string rec1 = (res.Phieu1?.KienNghi ?? res.ChuyenGia1?.KienNghi ?? "").Trim();
            string rec2 = (res.Phieu2?.KienNghi ?? res.ChuyenGia2?.KienNghi ?? "").Trim();

            bool r1Accept = rec1.Contains("Chấp nhận", StringComparison.OrdinalIgnoreCase) || rec1.Contains("Accept", StringComparison.OrdinalIgnoreCase) || (string.IsNullOrEmpty(rec1) && score1 >= 7.0m);
            bool r2Accept = rec2.Contains("Chấp nhận", StringComparison.OrdinalIgnoreCase) || rec2.Contains("Accept", StringComparison.OrdinalIgnoreCase) || (string.IsNullOrEmpty(rec2) && score2 >= 7.0m);

            bool r1Reject = rec1.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) || rec1.Contains("Reject", StringComparison.OrdinalIgnoreCase) || (string.IsNullOrEmpty(rec1) && score1 < 5.0m);
            bool r2Reject = rec2.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) || rec2.Contains("Reject", StringComparison.OrdinalIgnoreCase) || (string.IsNullOrEmpty(rec2) && score2 < 5.0m);

            // Bất đồng trực tiếp: 1 Chấp nhận - 1 Từ chối
            if ((r1Accept && r2Reject) || (r1Reject && r2Accept))
            {
                res.CoBatDong = true;
                res.LyDoBatDong = "Một người đề nghị chấp nhận đăng, người còn lại đề nghị từ chối.";
            }
            else if (res.ChenhLechDiem.HasValue && res.ChenhLechDiem.Value >= 2.5m)
            {
                res.CoBatDong = true;
                res.LyDoBatDong = $"Chênh lệch điểm số đánh giá quá lớn ({res.ChenhLechDiem.Value:F1} điểm)";
            }
            else
            {
                res.CoBatDong = false;
            }

            // Nếu đã có PB 3 hoàn tất đánh giá, giải quyết bất đồng theo nguyên tắc đa số 2/3
            if (res.CoBatDong && res.DaCoPhanBien3DanhGia && res.ChuyenGia3 != null)
            {
                decimal? score3 = res.Phieu3?.DiemTongKet ?? res.ChuyenGia3?.DiemTongKet;
                string rec3 = (res.Phieu3?.KienNghi ?? res.ChuyenGia3?.KienNghi ?? "").Trim();
                bool r3Accept = rec3.Contains("Chấp nhận", StringComparison.OrdinalIgnoreCase) || rec3.Contains("Accept", StringComparison.OrdinalIgnoreCase) || (string.IsNullOrEmpty(rec3) && score3 >= 7.0m);
                bool r3Reject = rec3.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) || rec3.Contains("Reject", StringComparison.OrdinalIgnoreCase) || (string.IsNullOrEmpty(rec3) && score3 < 5.0m);

                if (r3Accept)
                {
                    res.KetLuanDongThuan = "Người phản biện bổ sung đề nghị chấp nhận đăng, cùng ý kiến với 1 trong 2 người ban đầu.";
                }
                else if (r3Reject)
                {
                    res.KetLuanDongThuan = "Người phản biện bổ sung đề nghị từ chối đăng, cùng ý kiến với 1 trong 2 người ban đầu.";
                }
                else
                {
                    res.KetLuanDongThuan = "Phản biện thứ 3 kiến nghị Chỉnh sửa bản thảo để xem xét tiếp.";
                }
            }
            else if (res.CoBatDong)
            {
                res.KetLuanDongThuan = $"Nhận xét trái chiều: {res.LyDoBatDong}. Cần Tổng biên tập chỉ định người phản biện bổ sung.";
            }
            else
            {
                string diffTxt = res.ChenhLechDiem.HasValue ? $"Chênh lệch: {res.ChenhLechDiem.Value:F1}đ" : "Cùng nhóm kiến nghị";
                res.KetLuanDongThuan = $"Đồng thuận giữa 2 chuyên gia ({diffTxt}) · Có thể tổng hợp kết quả để trình quyết định.";
            }

            return res;
        }

        /// <summary>
        /// [Điều 15 HUIT] Kiểm tra tính hợp lệ và thẩm định điều kiện chỉ định chuyên gia phản biện thứ 3 (Trọng tài khoa học).
        /// Đảm bảo không suy diễn từ dữ liệu thiếu:
        /// - Chặn bài thảo đã xuất bản, từ chối hoặc đã rút.
        /// - Chặn nếu vòng hiện tại đã có 3 chuyên gia phản biện gán/nhận lời.
        /// - Chặn nếu chưa đủ 2 phiếu đánh giá ban đầu được nộp.
        /// - Phân định rõ: có bất đồng thực sự (1 Chấp nhận - 1 Từ chối hoặc lệch >= 2.5đ) hay cả 2 đang đồng thuận.
        /// </summary>
        public static Reviewer3Eligibility CheckReviewer3Eligibility(int maBaiBao, int round, List<PhanCongPhanBien>? cachedReviews = null, bool isEn = false)
        {
            var result = new Reviewer3Eligibility();

            var bb = BaiBaoService.GetBaiBaoById(maBaiBao);
            if (bb == null)
            {
                result.CanAssign = false;
                result.Message = isEn ? "Manuscript not found in system." : "Không tìm thấy thông tin bài báo trong hệ thống.";
                return result;
            }

            if (string.Equals(bb.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                result.CanAssign = false;
                result.Message = isEn ? "Manuscript has already been published. Cannot assign 3rd reviewer." : "Bản thảo đã xuất bản chính thức, không thể mời phản biện thứ 3.";
                return result;
            }

            if (bb.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
            {
                result.CanAssign = false;
                result.Message = isEn ? "Manuscript has been rejected. Cannot assign 3rd reviewer." : "Bản thảo đã bị từ chối, không thể mời phản biện thứ 3.";
                return result;
            }

            if (bb.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                result.CanAssign = false;
                result.Message = isEn ? "Manuscript has been withdrawn. Cannot assign 3rd reviewer." : "Bản thảo đã được rút, không thể mời phản biện thứ 3.";
                return result;
            }

            var reviews = cachedReviews ?? GetPhanCongByBaiBao(maBaiBao);
            if (reviews == null || reviews.Count == 0 || round != reviews.Max(r => r.SoVong) ||
                (bb.TrangThai != "Đang phản biện" && bb.TrangThai != "Chờ quyết định"))
            {
                result.CanAssign = false;
                result.Message = isEn ? "Only the current review round of a manuscript under review or awaiting decision can receive a third reviewer." : "Chỉ mời người phản biện thứ ba cho vòng hiện tại của bài đang phản biện hoặc chờ quyết định.";
                return result;
            }
            var roundReviews = reviews.Where(r => r.SoVong == round && r.TrangThai != "Đã hủy" && r.TrangThai != "Từ chối phản biện" && r.TrangThai != "Trong hàng đợi").DistinctBy(r => r.MaNguoiDung).ToList();

            // Nếu vòng này đã có từ 3 chuyên gia trở lên (đã có PB3)
            if (roundReviews.Count >= 3)
            {
                result.CanAssign = false;
                result.Message = isEn
                    ? $"Round {round} already has {roundReviews.Count} reviewers assigned (including Scientific Arbitrator). Regulations do not allow more than 3 reviewers per round."
                    : $"Vòng {round} đã có {roundReviews.Count} người được phân công, gồm người phản biện bổ sung. Mỗi vòng không quá 3 người.";
                return result;
            }

            var consensus = PhanTichDongThuan(maBaiBao, round);

            if (consensus.SoLuongDaDanhGia < 2)
            {
                result.CanAssign = false;
                result.Message = isEn
                    ? $"According to Article 15 of HUIT Regulations, appointing a 3rd reviewer (Scientific Arbitrator) requires conflicting evaluations between the 2 initial reviewers.\n\nCurrently, only {consensus.SoLuongDaDanhGia}/2 reviewer(s) have submitted evaluation forms for Round {round}.\nPlease wait for both initial evaluations before appointing Reviewer 3."
                    : $"Chỉ mời người phản biện bổ sung khi hai người ban đầu có ý kiến trái ngược.\n\nHiện tại Vòng {round} mới có {consensus.SoLuongDaDanhGia}/2 chuyên gia nộp phiếu đánh giá.\nChờ đủ 2 phiếu trước khi mời người phản biện bổ sung.";
                return result;
            }

            if (consensus.CoPhanBien3)
            {
                result.CanAssign = false;
                result.Message = isEn ? $"Round {round} already has Reviewer 3 assigned." : $"Vòng {round} đã có chỉ định chuyên gia phản biện thứ 3.";
                return result;
            }

            if (consensus.CoBatDong)
            {
                result.CanAssign = true;
                result.IsConflict = true;
                result.RequiresConfirmation = false;
                result.ConflictReason = consensus.LyDoBatDong ?? (isEn ? "Conflicting evaluations between initial reviewers" : "Hai người phản biện ban đầu có nhận xét trái chiều");
                result.Message = isEn
                    ? $"Academic conflict detected between 2 initial reviewers:\n• {consensus.LyDoBatDong}\n\nEligible for Editor-in-Chief to appoint Reviewer 3 (Scientific Arbitrator)."
                    : $"Hai người phản biện có ý kiến trái ngược:\n• {consensus.LyDoBatDong}\n\nTổng biên tập có thể chỉ định người phản biện bổ sung.";
            }
            else
            {
                // Cả 2 có sự đồng thuận
                result.CanAssign = true;
                result.IsConflict = false;
                result.RequiresConfirmation = true;
                result.ConflictReason = isEn ? $"Consensus: {consensus.KetLuanDongThuan}" : $"Đồng thuận: {consensus.KetLuanDongThuan}";
                result.Message = isEn
                    ? $"Both initial reviewers are in consensus ({consensus.KetLuanDongThuan}).\nUnder standard peer review regulations (Article 15 HUIT), Reviewer 3 is reserved for conflicting evaluations (1 Accept - 1 Reject).\n\nAre you sure you still want to appoint a 3rd Reviewer (Arbitrator) for this manuscript?"
                    : $"Cả 2 chuyên gia phản biện ban đầu đều có sự đồng thuận ({consensus.KetLuanDongThuan}).\nChỉ mời người phản biện bổ sung khi một người đề nghị chấp nhận đăng và người còn lại đề nghị từ chối.\n\nBạn vẫn muốn mời người phản biện bổ sung cho bài này?";
            }

            return result;
        }
    }

    public class Reviewer3Eligibility
    {
        public bool CanAssign { get; set; }
        public bool RequiresConfirmation { get; set; }
        public bool IsConflict { get; set; }
        public string ConflictReason { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
    }

    public class KetQuaDongThuanPhanBien
    {
        public int MaBaiBao { get; set; }
        public int SoVong { get; set; }
        public int SoLuongDaDanhGia { get; set; }
        public bool DuDieuKienSoSanh => SoLuongDaDanhGia >= 2;
        public bool CoBatDong { get; set; }
        public string? LyDoBatDong { get; set; }
        public decimal? ChenhLechDiem { get; set; }
        public bool CoPhanBien3 { get; set; }
        public bool DaCoPhanBien3DanhGia => ChuyenGia3 != null && PhanBienService.IsReviewCompleted(ChuyenGia3);
        public bool CanMoiPhanBien3 => CoBatDong && !CoPhanBien3;
        public PhanCongPhanBien? ChuyenGia1 { get; set; }
        public PhanCongPhanBien? ChuyenGia2 { get; set; }
        public PhanCongPhanBien? ChuyenGia3 { get; set; }
        public PhieuDanhGia? Phieu1 { get; set; }
        public PhieuDanhGia? Phieu2 { get; set; }
        public PhieuDanhGia? Phieu3 { get; set; }
        public string KetLuanDongThuan { get; set; } = string.Empty;
    }

    public class PhanBienUuTienItem
    {
        public int MaNguoiDung { get; set; }
        public int ThuTuUuTien { get; set; }
    }
}
