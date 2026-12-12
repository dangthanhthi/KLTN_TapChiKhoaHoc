using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services.Editorial;
using QL_TapChi_WinForms.Services.Utilities;

namespace QL_TapChi_WinForms.Services
{
    public enum DoiCheckResult
    {
        KhongTrung,
        Trung,
        KhongKiemTraDuoc
    }

    public class BaiBaoService
    {
        private const string Root = "/api/desktop-editorial/articles";
        private static string Q(string value) => Uri.EscapeDataString(value);

        public static string? LastError { get; set; }
        private static readonly HashSet<int> _viewedArticleIds = new();
        public static bool IsArticleViewed(int maBaiBao) => _viewedArticleIds.Contains(maBaiBao);
        public static void MarkArticleAsViewed(int maBaiBao)
        {
            if (maBaiBao > 0) _viewedArticleIds.Add(maBaiBao);
        }

        public static List<BaiBao> GetAllBaiBao(string? keyword = null, string? trangThai = null,
            int? maChuyenNganh = null, IEnumerable<string>? danhSachTrangThai = null, bool requireSuccess = false)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(keyword)) query.Add($"keyword={Q(keyword.Trim())}");
            if (!string.IsNullOrWhiteSpace(trangThai) && trangThai != "Tất cả") query.Add($"trangThai={Q(trangThai)}");
            if (maChuyenNganh > 0) query.Add($"maChuyenNganh={maChuyenNganh}");
            
            var response = JournalApiClient.Read<List<BaiBao>>(Root + (query.Count == 0 ? "" : "?" + string.Join("&", query)));
            if (response == null && requireSuccess)
                throw new InvalidOperationException(JournalApiClient.LastError ?? "Chưa tải được danh sách bản thảo.");
            var list = response ?? new();

            if (danhSachTrangThai != null)
            {
                var allowed = danhSachTrangThai.ToHashSet(StringComparer.Ordinal);
                if (allowed.Count > 0) list = list.Where(b => allowed.Contains(b.TrangThai)).ToList();
            }

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim();
                list = list.Where(b =>
                    b.TieuDe.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    (b.TieuDeTiengAnh != null && b.TieuDeTiengAnh.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                    (b.TenTacGia != null && b.TenTacGia.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                    (b.TuKhoa != null && b.TuKhoa.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                    (b.MaDOI != null && b.MaDOI.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                    b.MaDinhDanh.Contains(kw, StringComparison.OrdinalIgnoreCase) ||
                    b.MaBaiBao.ToString() == kw
                ).ToList();
            }

            return list;
        }

        public static Dictionary<string, int> GetArticleCountByStatus()
        {
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var list = JournalApiClient.Read<List<BaiBao>>(Root);
            if (list != null)
            {
                foreach (var b in list)
                {
                    if (!string.IsNullOrEmpty(b.TrangThai))
                    {
                        dict[b.TrangThai] = (dict.TryGetValue(b.TrangThai, out int count) ? count : 0) + 1;
                    }
                }
            }
            return dict;
        }

        public static BaiBao? GetBaiBaoById(int maBaiBao)
        {
            return JournalApiClient.Read<BaiBao>($"{Root}/{maBaiBao}");
        }

        public static List<DongTacGia> GetDongTacGia(int maBaiBao)
        {
            var apiList = JournalApiClient.Read<List<DongTacGia>>($"{Root}/{maBaiBao}/coauthors");
            return apiList ?? new();
        }

        public static List<TapTinBaiBao> GetTapTinBaiBao(int maBaiBao)
        {
            var apiList = JournalApiClient.Read<List<TapTinBaiBao>>($"{Root}/{maBaiBao}/files");
            return apiList ?? new();
        }

        public static bool ThemTapTinBaiBao(int maBaiBao, string tenTapTin, string duongDan, string loaiTapTin, long kichThuoc, int soVong = 1)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            string safeLoai = "Bản thảo gốc";
            if (!string.IsNullOrWhiteSpace(loaiTapTin))
            {
                if (loaiTapTin.Contains("ẩn danh", StringComparison.OrdinalIgnoreCase) || loaiTapTin.Contains("Blind", StringComparison.OrdinalIgnoreCase)) safeLoai = "File ẩn danh";
                else if (loaiTapTin.Contains("giải trình", StringComparison.OrdinalIgnoreCase) || loaiTapTin.Contains("BM-03", StringComparison.OrdinalIgnoreCase)) safeLoai = "Bản giải trình BM-03";
                else if (loaiTapTin.Contains("đánh dấu", StringComparison.OrdinalIgnoreCase) || loaiTapTin.Contains("Track", StringComparison.OrdinalIgnoreCase)) safeLoai = "Bản đánh dấu sửa đổi";
                else if (loaiTapTin.Contains("phụ lục", StringComparison.OrdinalIgnoreCase) || loaiTapTin.Contains("Appendix", StringComparison.OrdinalIgnoreCase)) safeLoai = "Phụ lục";
                else if (loaiTapTin.Contains("chỉnh sửa", StringComparison.OrdinalIgnoreCase) || loaiTapTin.Contains("Revision", StringComparison.OrdinalIgnoreCase)) safeLoai = "Bản chỉnh sửa";
                else if (soVong > 1) safeLoai = "Bản chỉnh sửa";
                else safeLoai = loaiTapTin.Trim();
            }
            else if (soVong > 1)
            {
                safeLoai = "Bản chỉnh sửa";
            }

            string finalServerPath = duongDan;
            string localPhysicalPath = duongDan;
            if (!System.IO.File.Exists(localPhysicalPath) && !string.IsNullOrWhiteSpace(duongDan))
            {
                string candidate = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, duongDan.TrimStart('\\', '/'));
                if (System.IO.File.Exists(candidate)) localPhysicalPath = candidate;
            }

            if (!string.IsNullOrWhiteSpace(localPhysicalPath) && System.IO.File.Exists(localPhysicalPath) && (System.IO.Path.IsPathRooted(localPhysicalPath) || localPhysicalPath.Contains('\\') || localPhysicalPath.Contains('/')))
            {
                try
                {
                    var uploadFields = new Dictionary<string, string>
                    {
                        { "soVong", soVong.ToString() },
                        { "loaiTapTin", safeLoai }
                    };
                    var upRes = JournalApiClient.UploadFileResultAsync($"/api/baibao/{maBaiBao}/upload", localPhysicalPath, uploadFields).GetAwaiter().GetResult();
                    if (upRes.Success && !string.IsNullOrWhiteSpace(upRes.Url))
                    {
                        finalServerPath = upRes.Url;
                    }
                    else
                    {
                        // Upload thất bại hoặc endpoint máy chủ chưa hỗ trợ: Dừng ngay, không gửi đường dẫn cục bộ
                        return false;
                    }
                }
                catch
                {
                    return false;
                }
            }

            var res = JournalApiClient.Post($"/api/baibao/{maBaiBao}/files", new
            {
                tenTapTin = tenTapTin,
                duongDan = finalServerPath,
                loaiTapTin = safeLoai,
                kichThuoc = kichThuoc,
                soVong = soVong
            });

            if (res is System.Text.Json.JsonElement json && json.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (json.TryGetProperty("success", out var succ))
                {
                    if (succ.ValueKind == System.Text.Json.JsonValueKind.True) return true;
                    if (succ.ValueKind == System.Text.Json.JsonValueKind.False) return false;
                }
                if (json.TryGetProperty("maTapTin", out var idProp))
                {
                    if (idProp.ValueKind == System.Text.Json.JsonValueKind.Number && idProp.TryGetInt32(out var n1) && n1 > 0) return true;
                    if (idProp.ValueKind == System.Text.Json.JsonValueKind.String && int.TryParse(idProp.GetString(), out var s1) && s1 > 0) return true;
                }
                if (json.TryGetProperty("id", out var idProp2))
                {
                    if (idProp2.ValueKind == System.Text.Json.JsonValueKind.Number && idProp2.TryGetInt32(out var n2) && n2 > 0) return true;
                    if (idProp2.ValueKind == System.Text.Json.JsonValueKind.String && int.TryParse(idProp2.GetString(), out var s2) && s2 > 0) return true;
                }
                return false;
            }
            return false;
        }

        public static bool DaCoTapTin(int maBaiBao, int soVong, string tenTapTin)
        {
            var files = GetTapTinBaiBao(maBaiBao);
            return files.Any(f => f.SoVong == soVong && string.Equals(f.TenTapTin, tenTapTin, StringComparison.OrdinalIgnoreCase));
        }

        public static bool DaGuiYeuCauBanInThu(int maBaiBao)
        {
            // Kiểm tra qua lịch sử bài báo hoặc danh sách tệp của bài
            var history = GetLichSuTrangThai(maBaiBao);
            return history.Any(h => h.GhiChu != null && (h.GhiChu.Contains("bản in thử", StringComparison.OrdinalIgnoreCase) || h.GhiChu.Contains("Galley Proof", StringComparison.OrdinalIgnoreCase)));
        }

        public static bool KiemTraQuyenTruyCapTapTin(int maBaiBao, int maNguoiDung, out string? lyDoTuChoi)
        {
            lyDoTuChoi = null;
            if (!AuthService.IsLoggedIn || AuthService.CurrentUser?.MaNguoiDung != maNguoiDung)
            {
                lyDoTuChoi = "Không thể truy cập file thay tài khoản khác hoặc khi phiên đăng nhập đã hết hạn.";
                return false;
            }


            if (AuthService.CurrentUser != null && AuthService.CurrentUser.MaNguoiDung == maNguoiDung)
            {
                if (EditorialAccess.CanManage)
                    return true;
            }

            var bb = GetBaiBaoById(maBaiBao);
            if (bb != null && bb.MaNguoiDung == maNguoiDung)
                return true;

            var dongTacGia = GetDongTacGia(maBaiBao);
            string? targetEmail = AuthService.CurrentUser?.Email?.Trim();

            if (!string.IsNullOrWhiteSpace(targetEmail))
            {
                if (dongTacGia.Any(dtg => !string.IsNullOrWhiteSpace(dtg.Email) &&
                    string.Equals(dtg.Email.Trim(), targetEmail, StringComparison.OrdinalIgnoreCase)))
                    return true;
            }

            var reviews = PhanBienService.GetPhanCongByBaiBao(maBaiBao);
            if (reviews.Any(r => r.MaNguoiDung == maNguoiDung && r.TrangThai != "Từ chối phản biện" && r.TrangThai != "Đã hủy"))
                return true;

            lyDoTuChoi = "Bạn không có quyền xem hoặc tải file của bài này.";
            return false;
        }

        public static bool ChuyenSangCheBan(int maBaiBao, string? ghiChu, out string? error)
        {
            error = null;
            LastError = null;

            if (!EditorialAccess.CanManage)
            {
                error = "Vai trò hiện tại không có quyền thực hiện nghiệp vụ biên tập bản thảo.";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                error = "Không tìm thấy thông tin bài báo.";
                LastError = error;
                return false;
            }

            string currentStatus = article.TrangThai?.Trim() ?? string.Empty;
            if (string.Equals(currentStatus, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã xuất bản chính thức, không thể chuyển sang chế bản.";
                LastError = error;
                return false;
            }
            if (string.Equals(currentStatus, "Từ chối", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(currentStatus, "Đã từ chối", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã bị từ chối, không thể chuyển sang chế bản.";
                LastError = error;
                return false;
            }
            if (currentStatus.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã được rút, không thể chuyển sang chế bản.";
                LastError = error;
                return false;
            }

            if (!string.Equals(currentStatus, "Đã chấp nhận", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(currentStatus, "Chấp nhận đăng", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(currentStatus, "Chờ chế bản", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(currentStatus, "Đang chế bản", StringComparison.OrdinalIgnoreCase))
            {
                error = $"Chưa thể chế bản: bài chưa được chấp nhận đăng (trạng thái: '{currentStatus}'). Chỉ chuyển sang chế bản sau khi bài được chấp nhận đăng.";
                LastError = error;
                return false;
            }

            string note = ghiChu ?? $"[Khởi động Chế bản & Dàn trang] Bài báo được chuyển sang bộ phận kỹ thuật để thiết kế bố cục trang và bản in thử (Biên tập viên: {AuthService.CurrentUser?.HoTen ?? "Ban biên tập"}).";
            bool ok = ChuyenTrangThai(maBaiBao, "Đang chế bản", note, article.TrangThai);
            if (!ok)
            {
                error = LastError ?? "Không thể chuyển trạng thái bài báo sang Đang chế bản.";
                return false;
            }
            return true;
        }

        public static bool KiemTraDieuKienGuiBanInThu(
            int maBaiBao,
            DateTime deadline,
            string? instructions,
            string? localFilePath,
            out string? error)
        {
            error = null;
            LastError = null;

            if (!EditorialAccess.CanManage)
            {
                error = "Quản trị viên không được gửi hoặc duyệt bản in thử.";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                error = "Không tìm thấy thông tin bài báo.";
                LastError = error;
                return false;
            }

            string status = article.TrangThai?.Trim() ?? string.Empty;
            if (string.Equals(status, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã xuất bản chính thức, không thể gửi bản in thử.";
                LastError = error;
                return false;
            }
            if (string.Equals(status, "Từ chối", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Đã từ chối", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã bị từ chối, không thể gửi bản in thử.";
                LastError = error;
                return false;
            }
            if (status.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã được rút, không thể gửi bản in thử.";
                LastError = error;
                return false;
            }

            if (string.Equals(status, "Chờ sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Chờ sửa hình thức", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Đang sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Đang phản biện", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Chờ chỉnh sửa", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Đã gửi bản sửa", StringComparison.OrdinalIgnoreCase))
            {
                error = $"Bản thảo đang ở giai đoạn '{status}' chưa được Tổng biên tập chấp nhận đăng nên chưa thể gửi bản in thử.";
                LastError = error;
                return false;
            }

            if (deadline <= DateTime.Now.AddHours(2))
            {
                error = "Hạn chót phản hồi phải sau thời điểm hiện tại ít nhất 2 giờ để tác giả kịp rà soát bản in thử.";
                LastError = error;
                return false;
            }
            if (deadline > DateTime.Now.AddDays(30))
            {
                error = "Thời hạn duyệt bản in thử không được vượt quá 30 ngày theo quy chế tòa soạn.";
                LastError = error;
                return false;
            }

            if (string.IsNullOrWhiteSpace(instructions) || instructions.Trim().Length < 10)
            {
                error = "Nhập hướng dẫn kiểm tra bản in thử cho tác giả (ít nhất 10 ký tự).";
                LastError = error;
                return false;
            }

            if (!string.IsNullOrWhiteSpace(localFilePath))
            {
                if (!File.Exists(localFilePath))
                {
                    error = "Không tìm thấy file bản in thử trên máy. Hãy chọn lại file.";
                    LastError = error;
                    return false;
                }

                var fi = new FileInfo(localFilePath);
                if (fi.Length == 0)
                {
                    error = "File bản in thử đính kèm bị rỗng (dung lượng 0 byte). Vui lòng kiểm tra lại file.";
                    LastError = error;
                    return false;
                }

                string ext = Path.GetExtension(localFilePath).ToLowerInvariant();
                if (ext != ".pdf" && ext != ".docx")
                {
                    error = "Định dạng file bản in thử không hợp lệ. Chỉ chấp nhận file định dạng .pdf hoặc .docx.";
                    LastError = error;
                    return false;
                }
            }
            else
            {
                var existing = GetTapTinBaiBao(maBaiBao);
                if (existing == null || existing.Count == 0)
                {
                    error = "Chưa có bản in thử. Hãy chọn file từ máy tính.";
                    LastError = error;
                    return false;
                }
            }

            return true;
        }

        public static bool GuiYeuCauDuyetBanInThu(
            int maBaiBao,
            DateTime deadline,
            string? instructions,
            string? localFilePath,
            out string? error)
        {
            error = null;
            LastError = null;

            if (!KiemTraDieuKienGuiBanInThu(maBaiBao, deadline, instructions, localFilePath, out error))
            {
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);

            if (!string.IsNullOrWhiteSpace(localFilePath) && File.Exists(localFilePath))
            {
                try
                {
                    string fileName = Path.GetFileName(localFilePath);
                    long sizeBytes = new FileInfo(localFilePath).Length;
                    string uploadDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Uploads", "Manuscripts");
                    if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);
                    string safeName = $"Proof_JST_{maBaiBao:D4}_{DateTime.Now:yyyyMMddHHmmss}{Path.GetExtension(localFilePath)}";
                    string destPath = Path.Combine(uploadDir, safeName);
                    File.Copy(localFilePath, destPath, true);
                    var existing = GetTapTinBaiBao(maBaiBao);
                    int fileRound = (existing != null && existing.Count > 0) ? existing.Max(f => f.SoVong) : 1;
                    string relPath = Path.Combine("Uploads", "Manuscripts", safeName);
                    bool uploaded = ThemTapTinBaiBao(maBaiBao, fileName, relPath, "Bản in thử", sizeBytes, fileRound);
                    if (!uploaded)
                    {
                        error = "Không thể lưu file bản in thử. Yêu cầu duyệt chưa được gửi tới tác giả.";
                        LastError = error;
                        return false;
                    }
                }
                catch (Exception ex)
                {
                    error = $"Lỗi khi chuẩn bị file bản in thử: {ex.Message}. Yêu cầu duyệt chưa được gửi.";
                    LastError = error;
                    return false;
                }
            }

            string note = $"[Gửi bản in thử - Hạn chót: {deadline:dd/MM/yyyy HH:mm}] {instructions?.Trim()}";
            var res = JournalApiClient.Post($"/api/baibao/{maBaiBao}/proof/send", new
            {
                maBaiBao = maBaiBao,
                hanChot = deadline,
                ghiChu = note
            });

            if (res is System.Text.Json.JsonElement json && json.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (json.TryGetProperty("success", out var succ))
                {
                    if (succ.ValueKind == System.Text.Json.JsonValueKind.True) return true;
                    if (succ.ValueKind == System.Text.Json.JsonValueKind.False)
                    {
                        error = JournalApiClient.ReadMessage(json) ?? JournalApiClient.LastError ?? "Hệ thống từ chối yêu cầu gửi bản in thử.";
                        LastError = error;
                        return false;
                    }
                }
                if (json.TryGetProperty("id", out var idProp))
                {
                    if (idProp.ValueKind == System.Text.Json.JsonValueKind.Number && idProp.TryGetInt32(out var pNum) && pNum > 0) return true;
                    if (idProp.ValueKind == System.Text.Json.JsonValueKind.String && int.TryParse(idProp.GetString(), out var pStr) && pStr > 0) return true;
                }
                if (json.TryGetProperty("proofId", out var proofProp))
                {
                    if (proofProp.ValueKind == System.Text.Json.JsonValueKind.Number && proofProp.TryGetInt32(out var prNum) && prNum > 0) return true;
                    if (proofProp.ValueKind == System.Text.Json.JsonValueKind.String && int.TryParse(proofProp.GetString(), out var prStr) && prStr > 0) return true;
                }
                return true;
            }

            error = JournalApiClient.LastError ?? "Không nhận được phản hồi hợp lệ từ hệ thống khi gửi bản in thử.";
            LastError = error;
            return false;
        }

        public static bool GuiYeuCauDuyetBanInThu(int maBaiBao, string? ghiChu, out string? error)
        {
            return GuiYeuCauDuyetBanInThu(maBaiBao, DateTime.Now.AddDays(3), ghiChu ?? "Gửi tác giả kiểm tra và phản hồi bản in thử", null, out error);
        }

        public static bool XacNhanPhanHoiBanInThu(int maBaiBao, bool dongY, string? yKienTacGia, out string? error)
        {
            error = null;
            LastError = null;

            if (!AuthService.IsLoggedIn || AuthService.ActiveRoleMode != "Author" || !(AuthService.HasRole("Tác giả") || AuthService.HasRole("Author")))
            {
                error = "Chỉ tác giả được phản hồi bản in thử của mình; ban biên tập không duyệt thay tác giả.";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null || article.MaNguoiDung != AuthService.CurrentUser?.MaNguoiDung)
            {
                error = "Không tìm thấy thông tin bài báo.";
                LastError = error;
                return false;
            }

            if (dongY)
            {
                string note = "[Tác giả duyệt bản in thử: ĐỒNG Ý KHÔNG SỬA ĐỔI] Tác giả đã kiểm tra và xác nhận bản in thử hoàn thiện, sẵn sàng xuất bản.";
                var res = JournalApiClient.Post($"/api/baibao/{maBaiBao}/proof/approve", new
                {
                    maBaiBao,
                    dongY = true,
                    ghiChu = note
                });
                if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    if (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.False)
                    {
                        error = JournalApiClient.ReadMessage(res.Value) ?? JournalApiClient.LastError ?? "Hệ thống từ chối xác nhận duyệt bản in thử.";
                        LastError = error;
                        return false;
                    }
                    return true;
                }
                error = JournalApiClient.LastError ?? "Không thể kết nối đến hệ thống để xác nhận duyệt bản in thử.";
                LastError = error;
                return false;
            }
            else
            {
                if (string.IsNullOrWhiteSpace(yKienTacGia) || yKienTacGia.Trim().Length < 10)
                {
                    error = "Nhập các điểm tác giả yêu cầu sửa trong bản in thử (ít nhất 10 ký tự).";
                    LastError = error;
                    return false;
                }
                string note = $"[Tác giả yêu cầu đính chính bản in thử] {yKienTacGia.Trim()}";
                var res = JournalApiClient.Post($"/api/baibao/{maBaiBao}/proof/corrections", new
                {
                    maBaiBao,
                    dongY = false,
                    ghiChu = note
                });
                if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
                {
                    if (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.False)
                    {
                        error = JournalApiClient.ReadMessage(res.Value) ?? JournalApiClient.LastError ?? "Hệ thống từ chối gửi yêu cầu đính chính bản in thử.";
                        LastError = error;
                        return false;
                    }
                    return true;
                }
                error = JournalApiClient.LastError ?? "Không thể kết nối đến hệ thống để gửi yêu cầu đính chính bản in thử.";
                LastError = error;
                return false;
            }
        }

        public static bool HoanTatCheBan(int maBaiBao, string? ghiChu, out string? error)
        {
            error = null;
            LastError = null;

            if (!EditorialAccess.CanManage)
            {
                error = "Quản trị viên không được xác nhận hoàn tất chế bản.";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                error = "Không tìm thấy thông tin bài báo.";
                LastError = error;
                return false;
            }

            string status = article.TrangThai?.Trim() ?? string.Empty;
            if (!string.Equals(status, "Đang chế bản", StringComparison.OrdinalIgnoreCase))
            {
                error = $"Không thể hoàn tất chế bản: Bài báo đang ở trạng thái '{status}'. Thao tác này chỉ áp dụng cho bài báo đang trong giai đoạn chế bản ('Đang chế bản').";
                LastError = error;
                return false;
            }

            var files = GetTapTinBaiBao(maBaiBao);
            bool hasProofFile = files != null && files.Any(f =>
                (!string.IsNullOrWhiteSpace(f.LoaiTapTin) && (
                    f.LoaiTapTin.Contains("in thử", StringComparison.OrdinalIgnoreCase) ||
                    f.LoaiTapTin.Contains("chế bản", StringComparison.OrdinalIgnoreCase) ||
                    f.LoaiTapTin.Contains("proof", StringComparison.OrdinalIgnoreCase) ||
                    f.LoaiTapTin.Contains("hoàn thiện", StringComparison.OrdinalIgnoreCase))));

            if (!hasProofFile)
            {
                error = "Chưa có bản in thử hoàn chỉnh. Đính kèm PDF bản in thử trước khi xác nhận hoàn tất chế bản.";
                LastError = error;
                return false;
            }

            string note = ghiChu ?? $"[Hoàn tất Chế bản & Bản in thử · Biên tập viên {AuthService.CurrentUser?.HoTen ?? "Ban biên tập"}] Đã dàn trang xong, sẵn sàng xếp số.";
            bool ok = ChuyenTrangThai(maBaiBao, "Sẵn sàng xuất bản", note, article.TrangThai);
            if (!ok)
            {
                error = LastError ?? "Có lỗi xảy ra khi chuyển trạng thái bài báo sang Sẵn sàng xuất bản.";
                return false;
            }
            return true;
        }

        public static List<LichSuTrangThai> GetLichSuTrangThai(int maBaiBao)
        {
            var apiList = JournalApiClient.Read<List<LichSuTrangThai>>($"{Root}/{maBaiBao}/history");
            return apiList ?? new();
        }

        public static bool ChuyenTrangThai(int maBaiBao, string trangThaiMoi, string ghiChu, string? trangThaiHienTai = null, string? thongBaoChoTacGia = null)
        {
            LastError = null;
            if (!EditorialAccess.CanManage)
            {
                LastError = "Vai trò hiện tại không có quyền thực hiện nghiệp vụ biên tập bản thảo.";
                return false;
            }

            var currentArticle = GetBaiBaoById(maBaiBao);
            if (currentArticle == null || string.IsNullOrWhiteSpace(currentArticle.TrangThai))
            {
                LastError = "Không xác minh được trạng thái hiện tại của bài báo. Vui lòng tải lại trước khi thao tác.";
                return false;
            }
            string hienTai = currentArticle.TrangThai;
            if (trangThaiMoi.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) && !EditorialAccess.CanReject(hienTai))
            {
                LastError = "Sau sơ duyệt, Biên tập viên phải lập tờ trình; Tổng biên tập quyết định từ chối đăng.";
                return false;
            }

            if (trangThaiHienTai != null && !string.Equals(trangThaiHienTai, hienTai, StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Trạng thái bài báo đã thay đổi. Vui lòng tải lại hồ sơ trước khi thao tác.";
                return false;
            }

            if (!string.IsNullOrWhiteSpace(hienTai))
            {
                if (string.Equals(hienTai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
                {
                    LastError = "Bản thảo đã xuất bản chính thức, không thể thay đổi trạng thái.";
                    return false;
                }
                if (hienTai.Contains("rút", StringComparison.OrdinalIgnoreCase))
                {
                    LastError = "Bản thảo đã được rút, không thể thực hiện thao tác biên tập.";
                    return false;
                }
                if (hienTai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) && !trangThaiMoi.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
                {
                    LastError = "Bản thảo đã bị từ chối, không thể chuyển sang trạng thái biên tập khác.";
                    return false;
                }

                if (trangThaiMoi == "Đang chế bản")
                {
                    if (!string.Equals(hienTai, "Đã chấp nhận", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(hienTai, "Chấp nhận đăng", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(hienTai, "Chờ chế bản", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(hienTai, "Đang chế bản", StringComparison.OrdinalIgnoreCase))
                    {
                        LastError = $"Chưa thể chế bản: bài chưa được chấp nhận đăng (trạng thái: '{hienTai}'). Chỉ chuyển sang chế bản sau khi bài được chấp nhận đăng.";
                        return false;
                    }
                }

                if (trangThaiMoi == "Sẵn sàng xuất bản")
                {
                    if (!string.Equals(hienTai, "Đang chế bản", StringComparison.OrdinalIgnoreCase) &&
                        !string.Equals(hienTai, "Sẵn sàng xuất bản", StringComparison.OrdinalIgnoreCase))
                    {
                        LastError = $"Chưa thể chuyển sang Sẵn sàng xuất bản: bài cần hoàn tất chế bản (trạng thái: '{hienTai}').";
                        return false;
                    }
                }
            }

            if ((trangThaiMoi == "Đã xuất bản" || trangThaiMoi == "Chấp nhận đăng" || trangThaiMoi == "Đã chấp nhận" || trangThaiMoi == "Đã rút") && !AuthService.IsActingAsEIC())
            {
                LastError = (trangThaiMoi == "Đã rút")
                    ? "Chỉ Tổng biên tập được duyệt rút hoặc thu hồi bài."
                    : "Chỉ Tổng biên tập được chấp nhận đăng hoặc duyệt phát hành bài.";
                return false;
            }

            var res = JournalApiClient.Post("/api/phanbien/decision", new
            {
                maBaiBao,
                trangThaiMoi,
                ghiChu,
                trangThaiHienTai,
                thongBaoChoTacGia = thongBaoChoTacGia
            });

            if (res.HasValue && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                if (res.Value.TryGetProperty("message", out var msgProp) && msgProp.ValueKind == System.Text.Json.JsonValueKind.String)
                {
                    LastError = msgProp.GetString();
                }
            }

            LastError ??= JournalApiClient.LastError ?? "Thao tác chuyển trạng thái không thành công.";
            return false;
        }

        public static bool GanSoTapChi(int maBaiBao, int maSoTapChi, int? trangBatDau, int? trangKetThuc, string? maDOI)
        {
            return GanSoTapChi(maBaiBao, maSoTapChi, trangBatDau, trangKetThuc, maDOI, out _);
        }

        public static bool GanSoTapChi(int maBaiBao, int maSoTapChi, int? trangBatDau, int? trangKetThuc, string? maDOI, out string? error)
        {
            error = null;
            LastError = null;

            if (AuthService.CurrentWorkRole != JournalWorkRole.Editor)
            {
                error = "Chỉ Biên tập viên đang ở chế độ biên tập được xếp bài vào số tạp chí.";
                LastError = error;
                return false;
            }

            var targetIssue = SoTapChiService.GetSoTapChiById(maSoTapChi);
            if (targetIssue == null)
            {
                LastError = error = "Không xác minh được số tạp chí đích. Vui lòng thử lại.";
                return false;
            }
            if (!SoTapChiService.GetPermissions(targetIssue).CanEdit)
            {
                error = "Chỉ được xếp bài vào số đang biên tập hoặc được trả lại để chỉnh sửa.";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                LastError = error = "Không xác minh được bài báo cần xếp số. Vui lòng thử lại.";
                return false;
            }
            if (article.MaSoTapChi is > 0)
            {
                var sourceIssue = SoTapChiService.GetSoTapChiById(article.MaSoTapChi.Value);
                if (sourceIssue == null || !SoTapChiService.GetPermissions(sourceIssue).CanEdit)
                {
                    LastError = error = "Chỉ được chuyển bài ra khỏi số đang biên tập hoặc được trả lại để chỉnh sửa; cần xác minh được số nguồn.";
                    return false;
                }
            }
            if (article != null)
            {
                string status = article.TrangThai?.Trim() ?? string.Empty;
                if (string.Equals(status, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã xuất bản chính thức trong một số tạp chí khác, không thể gán lại.";
                    LastError = error;
                    return false;
                }
                if (status.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã bị từ chối, không thể xếp vào số tạp chí.";
                    LastError = error;
                    return false;
                }
                if (status.Contains("rút", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã được rút, không thể xếp vào số tạp chí.";
                    LastError = error;
                    return false;
                }

                bool isEligible = string.Equals(status, "Đã chấp nhận", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(status, "Chấp nhận đăng", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(status, "Đang chế bản", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(status, "Chờ xuất bản", StringComparison.OrdinalIgnoreCase) ||
                                  string.Equals(status, "Sẵn sàng xuất bản", StringComparison.OrdinalIgnoreCase);
                if (!isEligible)
                {
                    error = $"Bài chưa đủ điều kiện xếp số (trạng thái: '{status}'). Chỉ xếp số cho bài đã chấp nhận đăng hoặc đang chế bản.";
                    LastError = error;
                    return false;
                }
            }

            if (trangBatDau.HasValue && trangBatDau.Value <= 0)
            {
                error = "Khoảng trang không hợp lệ: Trang bắt đầu phải lớn hơn 0.";
                LastError = error;
                return false;
            }
            if (trangKetThuc.HasValue && trangKetThuc.Value <= 0)
            {
                error = "Khoảng trang không hợp lệ: Trang kết thúc phải lớn hơn 0.";
                LastError = error;
                return false;
            }
            if (trangBatDau.HasValue && trangKetThuc.HasValue && trangKetThuc.Value < trangBatDau.Value)
            {
                error = "Khoảng trang không hợp lệ: Trang kết thúc không được nhỏ hơn trang bắt đầu.";
                LastError = error;
                return false;
            }

            if (trangBatDau.HasValue && trangKetThuc.HasValue)
            {
                var (conflict, details) = PaginationIntegrityChecker.CheckSingleArticlePageConflict(maSoTapChi, maBaiBao, trangBatDau.Value, trangKetThuc.Value);
                if (conflict)
                {
                    error = details ?? "Khoảng trang bị trùng lặp với bài báo khác trong cùng số tạp chí.";
                    LastError = error;
                    return false;
                }
            }

            if (!string.IsNullOrWhiteSpace(maDOI))
            {
                if (!ChuanHoaVaKiemTraDoi(maDOI, out string? normDoi, out string? syntaxErr))
                {
                    error = syntaxErr ?? "Mã DOI không đúng định dạng.";
                    LastError = error;
                    return false;
                }
                maDOI = normDoi;

                var doiCheck = KiemTraTrungDoiChiTiet(maDOI, maBaiBao, out _, out string? doiErr);
                if (doiCheck == DoiCheckResult.Trung)
                {
                    error = $"Mã DOI '{maDOI}' đã được cấp cho một bài báo khác trong hệ thống. Vui lòng kiểm tra lại.";
                    LastError = error;
                    return false;
                }
                if (doiCheck == DoiCheckResult.KhongKiemTraDuoc)
                {
                    error = $"Chưa kiểm tra được mã DOI có bị trùng hay không ({doiErr ?? "Lỗi kết nối hệ thống"}). Vui lòng thử lại sau.";
                    LastError = error;
                    return false;
                }
            }

            var res = JournalApiClient.Post($"/api/baibao/{maBaiBao}/assign-issue", new
            {
                maSoTapChi,
                trangBatDau,
                trangKetThuc,
                maDOI
            });

            if (res.HasValue && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                error = JournalApiClient.ReadMessage(res.Value) ?? JournalApiClient.LastError ?? "Không thể xếp bài báo vào số tạp chí.";
                LastError = error;
                return false;
            }

            error = JournalApiClient.LastError ?? "Không thể xếp bài báo vào số tạp chí.";
            LastError = error;
            return false;
        }

        public static List<BaiBao> GetBaiBaoChuaGanSo()
        {
            var apiList = JournalApiClient.Read<List<BaiBao>>(Root + "?chuaGanSo=true");
            if (apiList != null && apiList.Count > 0) return apiList;

            // Lọc từ danh sách bài báo của API
            var all = GetAllBaiBao();
            return all.Where(b => b.MaSoTapChi == null &&
                (b.TrangThai == "Đang chế bản" || b.TrangThai == "Đã chấp nhận" || b.TrangThai == "Chấp nhận đăng" ||
                 b.TrangThai == "Chờ xuất bản" || b.TrangThai == "Sẵn sàng xuất bản")).ToList();
        }

        public static bool GoBaiKhoiSo(int maBaiBao, out string? error)
        {
            error = null;
            LastError = null;

            if (AuthService.CurrentWorkRole != JournalWorkRole.Editor)
            {
                error = "Chỉ Biên tập viên đang ở chế độ biên tập được gỡ bài khỏi số tạp chí.";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null || article.TrangThai == "Đã xuất bản")
            {
                LastError = error = "Không thể sửa bài đã xuất bản hoặc không xác minh được hồ sơ.";
                return false;
            }

            if (article.MaSoTapChi is not > 0)
            {
                LastError = error = "Bài báo chưa được xếp vào số tạp chí.";
                return false;
            }

            if (article.MaSoTapChi.HasValue && article.MaSoTapChi.Value > 0)
            {
                var issue = SoTapChiService.GetSoTapChiById(article.MaSoTapChi.Value);
                if (issue == null || !SoTapChiService.GetPermissions(issue).CanEdit)
                {
                    error = "Chỉ được gỡ bài khỏi số đang biên tập hoặc được trả lại để chỉnh sửa.";
                    LastError = error;
                    return false;
                }
            }

            var result = JournalApiClient.Post($"/api/editorial-articles/{maBaiBao}/unassign", new { });
            if (result != null && result.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (result.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                error = JournalApiClient.ReadMessage(result.Value) ?? JournalApiClient.LastError ?? "Không thể gỡ bài báo khỏi số tạp chí.";
                LastError = error;
                return false;
            }

            error = JournalApiClient.LastError ?? "Không thể gỡ bài báo khỏi số tạp chí.";
            LastError = error;
            return false;
        }

        public static bool CapNhatTrangVaDOI(int maBaiBao, int? start, int? end, string? doi, out string? error)
        {
            error = null;
            LastError = null;

            if (AuthService.CurrentWorkRole != JournalWorkRole.Editor)
            {
                error = "Chỉ Biên tập viên đang ở chế độ biên tập được chỉnh sửa trang và DOI.";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null || article.TrangThai == "Đã xuất bản")
            {
                LastError = error = "Không thể sửa bài đã xuất bản hoặc không xác minh được hồ sơ.";
                return false;
            }

            if (article.MaSoTapChi.HasValue && article.MaSoTapChi.Value > 0)
            {
                var issue = SoTapChiService.GetSoTapChiById(article.MaSoTapChi.Value);
                if (issue == null || !SoTapChiService.GetPermissions(issue).CanEdit)
                {
                    error = "Chỉ được sửa trang và DOI khi số đang biên tập hoặc được trả lại để chỉnh sửa.";
                    LastError = error;
                    return false;
                }

                if (start.HasValue && end.HasValue && start.Value > 0 && end.Value >= start.Value)
                {
                    var (conflict, details) = PaginationIntegrityChecker.CheckSingleArticlePageConflict(article.MaSoTapChi.Value, maBaiBao, start.Value, end.Value);
                    if (conflict)
                    {
                        error = details ?? "Khoảng trang bị trùng lặp với bài báo khác trong cùng số tạp chí.";
                        LastError = error;
                        return false;
                    }
                }
            }

            if (start.HasValue && start.Value <= 0)
            {
                error = "Khoảng trang không hợp lệ: Trang bắt đầu phải lớn hơn 0.";
                LastError = error;
                return false;
            }
            if (end.HasValue && end.Value <= 0)
            {
                error = "Khoảng trang không hợp lệ: Trang kết thúc phải lớn hơn 0.";
                LastError = error;
                return false;
            }
            if (start.HasValue && end.HasValue && end.Value < start.Value)
            {
                error = "Khoảng trang không hợp lệ: Trang kết thúc không được nhỏ hơn trang bắt đầu.";
                LastError = error;
                return false;
            }

            if (!string.IsNullOrWhiteSpace(doi))
            {
                if (!ChuanHoaVaKiemTraDoi(doi, out string? normDoi, out string? syntaxErr))
                {
                    error = syntaxErr ?? "Mã DOI không đúng định dạng.";
                    LastError = error;
                    return false;
                }
                doi = normDoi;

                var doiCheck = KiemTraTrungDoiChiTiet(doi, maBaiBao, out _, out string? doiErr);
                if (doiCheck == DoiCheckResult.Trung)
                {
                    error = $"Mã DOI '{doi}' đã được cấp cho một bài báo khác trong hệ thống. Vui lòng kiểm tra lại.";
                    LastError = error;
                    return false;
                }
                if (doiCheck == DoiCheckResult.KhongKiemTraDuoc)
                {
                    error = $"Chưa kiểm tra được mã DOI có bị trùng hay không ({doiErr ?? "Lỗi kết nối hệ thống"}). Vui lòng thử lại sau.";
                    LastError = error;
                    return false;
                }
            }

            var result = JournalApiClient.Post($"/api/editorial-articles/{maBaiBao}/pages", new
            {
                trangBatDau = start,
                trangKetThuc = end,
                maDOI = doi
            });

            if (result != null && result.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (result.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                error = JournalApiClient.ReadMessage(result.Value) ?? JournalApiClient.LastError ?? "Không thể cập nhật trang và DOI.";
                LastError = error;
                return false;
            }

            error = JournalApiClient.LastError ?? "Không thể cập nhật trang và DOI.";
            LastError = error;
            return false;
        }

        private static readonly System.Text.RegularExpressions.Regex DoiRegex =
            new(@"^10\.\d{4,9}/[-._;()/:A-Za-z0-9]+$", System.Text.RegularExpressions.RegexOptions.Compiled);

        /// <summary>
        /// Chuẩn hóa và kiểm tra cú pháp mã định danh số DOI theo chuẩn quốc tế ISO 26324 và CrossRef.
        /// Tự động tách bỏ các tiền tố URL phổ biến:
        /// - https://doi.org/
        /// - http://doi.org/
        /// - https://dx.doi.org/
        /// - http://dx.doi.org/
        /// - doi.org/
        /// - dx.doi.org/
        /// - doi: / DOI:
        /// Trả về true nếu chuỗi rỗng (không bắt buộc DOI khi chưa gán) hoặc chuỗi DOI hợp lệ chuẩn ISO.
        /// </summary>
        public static bool ChuanHoaVaKiemTraDoi(string? rawDoi, out string? normalizedDoi, out string? errorMessage)
        {
            normalizedDoi = null;
            errorMessage = null;

            if (string.IsNullOrWhiteSpace(rawDoi))
            {
                return true;
            }

            string clean = rawDoi.Trim();

            // Loại bỏ tiền tố URL / giao thức nếu người dùng dán cả link
            string[] prefixes = new[]
            {
                "https://doi.org/",
                "http://doi.org/",
                "https://dx.doi.org/",
                "http://dx.doi.org/",
                "doi.org/",
                "dx.doi.org/",
                "doi:",
                "DOI:"
            };

            foreach (var prefix in prefixes)
            {
                if (clean.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    clean = clean.Substring(prefix.Length).Trim();
                    break;
                }
            }

            clean = clean.TrimStart('/');

            if (!DoiRegex.IsMatch(clean))
            {
                errorMessage = $"Mã DOI '{rawDoi}' không đúng định dạng. Ví dụ: 10.59876/huit.jst.2026.15.2.0001.";
                return false;
            }

            normalizedDoi = clean;
            return true;
        }

        /// <summary>
        /// Sinh mã DOI chuẩn CrossRef theo công thức Tòa soạn HUIT:
        /// 10.59876/huit.jst.[Nam].[Tap].[So].[MaBai:D4]
        /// Yêu cầu bắt buộc bài báo phải được xếp vào một Số tạp chí hợp lệ (có Năm, Tập, Số).
        /// Trả về chuỗi rỗng nếu chưa có thông tin số báo để tránh sinh DOI ảo/sai thực tế.
        /// </summary>
        public static string SinhMaDoiChuan(BaiBao article, SoTapChi? issue, out string? errorMessage)
        {
            errorMessage = null;
            if (article == null)
            {
                errorMessage = "Dữ liệu bài báo không hợp lệ.";
                return string.Empty;
            }

            if (article.MaBaiBao <= 0)
            {
                errorMessage = "Lưu bài trước khi tạo mã DOI.";
                return string.Empty;
            }

            if (issue == null && article.MaSoTapChi.HasValue && article.MaSoTapChi.Value > 0)
            {
                issue = SoTapChiService.GetSoTapChiById(article.MaSoTapChi.Value);
            }

            if (issue == null || issue.Nam <= 0 || issue.Tap <= 0 || issue.So <= 0)
            {
                errorMessage = "Xếp bài vào số có đủ năm, tập và số trước khi tạo DOI.";
                return string.Empty;
            }

            return $"10.59876/huit.jst.{issue.Nam}.{issue.Tap}.{issue.So}.{article.MaBaiBao:D4}";
        }

        public static string SinhMaDoiChuan(BaiBao article, SoTapChi? issue = null)
        {
            return SinhMaDoiChuan(article, issue, out _);
        }

        /// <summary>
        /// Kiểm tra mã DOI có bị trùng với bài báo khác trong hệ thống hay không (Chống trùng mã định danh số).
        /// Trả về enum 3 trạng thái: KhongTrung, Trung, KhongKiemTraDuoc (khi API/kết nối lỗi).
        /// </summary>
        public static DoiCheckResult KiemTraTrungDoiChiTiet(string? doi, int excludeArticleId, out BaiBao? duplicateArticle, out string? errorMessage)
        {
            duplicateArticle = null;
            errorMessage = null;
            if (string.IsNullOrWhiteSpace(doi)) return DoiCheckResult.KhongTrung;

            string cleanDoi = doi.Trim();
            var all = JournalApiClient.Read<List<BaiBao>>(Root);
            if (all == null)
            {
                errorMessage = JournalApiClient.LastError ?? "Không thể kết nối đến hệ thống để tải danh sách bài báo kiểm tra trùng DOI.";
                return DoiCheckResult.KhongKiemTraDuoc;
            }

            duplicateArticle = all.FirstOrDefault(b => b.MaBaiBao != excludeArticleId &&
                string.Equals(b.MaDOI?.Trim(), cleanDoi, StringComparison.OrdinalIgnoreCase));

            if (duplicateArticle != null)
            {
                errorMessage = $"Mã DOI '{cleanDoi}' đã được cấp cho bài báo [{duplicateArticle.MaDinhDanh}] {duplicateArticle.TieuDe}";
                return DoiCheckResult.Trung;
            }

            return DoiCheckResult.KhongTrung;
        }

        public static bool KiemTraTrungDoi(string? doi, int excludeArticleId, out BaiBao? duplicateArticle)
        {
            var res = KiemTraTrungDoiChiTiet(doi, excludeArticleId, out duplicateArticle, out _);
            return res == DoiCheckResult.Trung;
        }

        public static bool ThemBaiBao(string tieuDe, string? tieuDeEn, string? tomTat, string? tuKhoa,
            int maChuyenNganh, int maTacGia, out int newId)
        {
            return ThemBaiBao(tieuDe, tieuDeEn, tomTat, tuKhoa, maChuyenNganh, maTacGia, out newId, out _);
        }

        public static bool ThemBaiBao(string tieuDe, string? tieuDeEn, string? tomTat, string? tuKhoa,
            int maChuyenNganh, int maTacGia, out int newId, out string? error)
        {
            newId = 0;
            error = null;
            if (!EditorialAccess.RequireManagement(out error)) { LastError = error; return false; }
            var result = JournalApiClient.Post(Root, new
            {
                tieuDe,
                tieuDeTiengAnh = tieuDeEn,
                tomTat,
                tuKhoa,
                maChuyenNganh,
                maTacGia
            });

            if (result is { } json && json.TryGetProperty("maBaiBao", out var id))
            {
                newId = id.GetInt32();
                return true;
            }

            error = JournalApiClient.LastError ?? "Không thể tiếp nhận bản thảo.";
            return false;
        }

        public static bool CapNhatThongTinBaiBao(int maBaiBao, string tieuDe, string? tieuDeEn,
            string? tomTat, string? tuKhoa, int maChuyenNganh)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            var article = GetBaiBaoById(maBaiBao);
            if (article == null || article.TrangThai == "Đã xuất bản" || article.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) || article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Không thể sửa hồ sơ đã kết thúc hoặc không xác minh được bản thảo.";
                return false;
            }

            var res = JournalApiClient.Post($"{Root}/{maBaiBao}/edit", new
            {
                tieuDe,
                tieuDeTiengAnh = tieuDeEn,
                tomTat,
                tuKhoa,
                maChuyenNganh,
                maTacGia = article?.MaNguoiDung ?? 0
            });

            if (res != null && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (res.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                return false;
            }
            return false;
        }

        public static bool XoaBaiBao(int maBaiBao, out string? error)
        {
            error = null;
            if (!AuthService.IsActingAsEIC())
            {
                error = "Chỉ Tổng biên tập được xóa hoặc duyệt rút bài.";
                LastError = error;
                return false;
            }

            var result = JournalApiClient.Post($"{Root}/{maBaiBao}/withdraw", new { });
            if (result != null && result.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (result.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                error = JournalApiClient.ReadMessage(result.Value) ?? JournalApiClient.LastError ?? "Không thể rút bản thảo.";
                return false;
            }

            error = JournalApiClient.LastError ?? "Không thể rút bản thảo.";
            return false;
        }

        public static decimal KiemTraDaoVan(int maBaiBao, out string ketLuan)
        {
            ketLuan = "Chưa thực hiện kiểm tra độ tương đồng.";
            decimal tyLe = 0m;

            var history = GetLichSuTrangThai(maBaiBao);
            var item = history
                .OrderByDescending(h => h.MaLichSu)
                .ThenByDescending(h => h.NgayChuyen)
                .FirstOrDefault(h => h.GhiChu != null && 
                    (h.GhiChu.Contains("kiểm tra độ tương đồng", StringComparison.OrdinalIgnoreCase) ||
                     h.GhiChu.Contains("tương đồng", StringComparison.OrdinalIgnoreCase) ||
                     h.GhiChu.Contains("kiểm tra đạo văn", StringComparison.OrdinalIgnoreCase) ||
                     h.GhiChu.Contains("trùng lặp", StringComparison.OrdinalIgnoreCase) ||
                     h.GhiChu.Contains("sơ duyệt", StringComparison.OrdinalIgnoreCase)));

            if (item != null && !string.IsNullOrWhiteSpace(item.GhiChu))
            {
                string note = item.GhiChu;
                var match = System.Text.RegularExpressions.Regex.Match(note, @"(\d+(\.\d+)?)%");
                if (match.Success && decimal.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out decimal parsed))
                {
                    tyLe = parsed;
                }
                int idxKetLuan = note.IndexOf("Kết luận:", StringComparison.OrdinalIgnoreCase);
                if (idxKetLuan >= 0)
                {
                    ketLuan = note.Substring(idxKetLuan + "Kết luận:".Length).Trim();
                }
                else if (note.Contains("ngoại lệ", StringComparison.OrdinalIgnoreCase) || note.Contains("chấp thuận ngoại lệ", StringComparison.OrdinalIgnoreCase))
                {
                    ketLuan = $"Chấp thuận ngoại lệ tỷ lệ tương đồng ({tyLe:F1}%) theo phê duyệt của Ban biên tập.";
                }
                else
                {
                    ketLuan = tyLe <= 20
                        ? "Đạt yêu cầu về tỷ lệ tương đồng theo kết quả đã lưu."
                        : "Không đạt yêu cầu: tỷ lệ tương đồng trên 20%. Yêu cầu tác giả chỉnh sửa.";
                }
                return tyLe;
            }

            // Nếu không có ghi chú trong lịch sử, kiểm tra tệp đính kèm
            var files = GetTapTinBaiBao(maBaiBao);
            var reportFile = files.FirstOrDefault(f => f.LoaiTapTin != null &&
                (f.LoaiTapTin.Contains("sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("đạo văn", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("trùng lặp", StringComparison.OrdinalIgnoreCase)));

            if (reportFile != null)
            {
                ketLuan = "Đã lưu file báo cáo sơ duyệt / kiểm tra độ tương đồng vào danh sách file đính kèm.";
                return 10.0m; // Giá trị định danh hợp lệ cho bài đã có tệp báo cáo
            }

            return tyLe;
        }

        public static bool DaSoDuyetDat(int maBaiBao, out decimal tyLe, out string ketLuan)
        {
            tyLe = KiemTraDaoVan(maBaiBao, out ketLuan);
            if (ketLuan.Contains("Chưa thực hiện", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // 1. Tỷ lệ tương đồng đạt chuẩn <= 20%
            if (tyLe > 0m && tyLe <= 20m)
            {
                return true;
            }

            // 2. Kiểm tra phê duyệt ngoại lệ học thuật
            var history = GetLichSuTrangThai(maBaiBao);
            bool hasExceptionNote = history.Any(h => h.GhiChu != null &&
                (h.GhiChu.Contains("ngoại lệ", StringComparison.OrdinalIgnoreCase) ||
                 h.GhiChu.Contains("chấp thuận ngoại lệ", StringComparison.OrdinalIgnoreCase) ||
                 h.GhiChu.Contains("duyệt ngoại lệ", StringComparison.OrdinalIgnoreCase)));

            if (hasExceptionNote || ketLuan.Contains("ngoại lệ", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            // 3. Nếu kết luận xác nhận Không đạt / vượt ngưỡng và không có ngoại lệ, chặn tuyệt đối
            if (ketLuan.Contains("Không đạt", StringComparison.OrdinalIgnoreCase) ||
                ketLuan.Contains("vượt ngưỡng", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            // 4. Có ghi chú sơ duyệt đạt chuẩn và tỷ lệ không vượt quá 20%
            bool hasApprovedNote = history.Any(h => h.GhiChu != null &&
                (h.GhiChu.Contains("sơ duyệt đạt", StringComparison.OrdinalIgnoreCase) ||
                 h.GhiChu.Contains("duyệt sơ bộ thể thức hợp lệ", StringComparison.OrdinalIgnoreCase)));

            if (hasApprovedNote && tyLe <= 20m)
            {
                if (tyLe == 0m) tyLe = 10m;
                return true;
            }

            // 5. Có tệp báo cáo đính kèm và tỷ lệ <= 20%
            var files = GetTapTinBaiBao(maBaiBao);
            bool hasReportFile = files.Any(f => f.LoaiTapTin != null &&
                (f.LoaiTapTin.Contains("sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                 f.LoaiTapTin.Contains("đạo văn", StringComparison.OrdinalIgnoreCase)));

            if (hasReportFile && tyLe <= 20m)
            {
                return true;
            }

            return false;
        }

        private static string GenerateTemporaryScreeningDocx(int maBaiBao, decimal tyLe, string ketLuan)
        {
            string tempDir = Path.GetTempPath();
            string docxPath = Path.Combine(tempDir, $"Screening_Report_{maBaiBao}_{DateTime.UtcNow.Ticks}.docx");

            var paragraphs = new List<string>
            {
                $"[BÁO CÁO SƠ DUYỆT & KIỂM TRA ĐỘ TƯƠNG ĐỒNG] - BÀI BÁO #{maBaiBao}",
                $"Thời gian kiểm tra: {DateTime.Now:yyyy-MM-dd HH:mm:ss}",
                $"Người thực hiện: {AuthService.CurrentUser?.HoTen ?? "Ban biên tập"}",
                $"Tỷ lệ tương đồng tổng thể: {tyLe:F1}%",
                $"Kết luận: {ketLuan}",
                "Biên bản kiểm tra được tạo từ hệ thống tạp chí."
            };

            string body = string.Join("", paragraphs.Select(p =>
                $"<w:p><w:r><w:t xml:space=\"preserve\">{System.Security.SecurityElement.Escape(p)}</w:t></w:r></w:p>"));

            using (var zip = System.IO.Compression.ZipFile.Open(docxPath, System.IO.Compression.ZipArchiveMode.Create))
            {
                var entryTypes = zip.CreateEntry("[Content_Types].xml");
                using (var writer = new StreamWriter(entryTypes.Open()))
                {
                    writer.Write("<?xml version=\"1.0\"?><Types xmlns=\"http://schemas.openxmlformats.org/package/2006/content-types\"><Default Extension=\"rels\" ContentType=\"application/vnd.openxmlformats-package.relationships+xml\"/><Default Extension=\"xml\" ContentType=\"application/xml\"/><Override PartName=\"/word/document.xml\" ContentType=\"application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml\"/></Types>");
                }

                var entryRels = zip.CreateEntry("_rels/.rels");
                using (var writer = new StreamWriter(entryRels.Open()))
                {
                    writer.Write("<?xml version=\"1.0\"?><Relationships xmlns=\"http://schemas.openxmlformats.org/package/2006/relationships\"><Relationship Id=\"rId1\" Type=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument\" Target=\"word/document.xml\"/></Relationships>");
                }

                var entryDoc = zip.CreateEntry("word/document.xml");
                using (var writer = new StreamWriter(entryDoc.Open()))
                {
                    writer.Write($"<?xml version=\"1.0\" encoding=\"UTF-8\"?><w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"><w:body>{body}<w:sectPr/></w:body></w:document>");
                }
            }

            return docxPath;
        }

        public static bool LuuKetQuaScreening(
            int maBaiBao,
            decimal similarityPercent,
            decimal? highestSingleSourcePercent,
            bool approve,
            string reportFilePath,
            bool exceptionApproved,
            string? exceptionReason,
            string note,
            out string? errorMessage)
        {
            errorMessage = null;
            if (!EditorialAccess.RequireManagement(out errorMessage)) { LastError = errorMessage; return false; }
            LastError = null;
            if (exceptionApproved && !AuthService.IsActingAsEIC())
            {
                errorMessage = LastError = "Chỉ Tổng biên tập được phê duyệt ngoại lệ kết quả sàng lọc.";
                return false;
            }


            if (string.IsNullOrWhiteSpace(reportFilePath) || !File.Exists(reportFilePath))
            {
                errorMessage = "Vui lòng chọn file báo cáo kiểm tra trùng lặp (PDF hoặc Word).";
                LastError = errorMessage;
                return false;
            }

            var fields = new Dictionary<string, string>
            {
                ["SimilarityPercent"] = similarityPercent.ToString(System.Globalization.CultureInfo.InvariantCulture),
                ["ExceptionApproved"] = exceptionApproved ? "true" : "false",
                ["ExceptionReason"] = exceptionReason?.Trim() ?? string.Empty,
                ["Approve"] = approve ? "true" : "false",
                ["Note"] = note?.Trim() ?? string.Empty
            };

            if (highestSingleSourcePercent.HasValue)
            {
                fields["HighestSingleSourcePercent"] = highestSingleSourcePercent.Value.ToString(System.Globalization.CultureInfo.InvariantCulture);
            }

            var result = JournalApiClient.UploadFileResult(
                $"/api/workflows/article/{maBaiBao}/screening",
                reportFilePath,
                fields,
                fileFieldName: "Report");

            if (result.Success)
            {
                return true;
            }

            errorMessage = result.Error ?? JournalApiClient.LastError ?? "Không thể lưu kết quả sơ duyệt.";
            LastError = errorMessage;
            return false;
        }

        public static bool LuuKetQuaDaoVan(int maBaiBao, decimal tyLe, string ketLuan, string? reportFilePath = null)
        {
            if (!EditorialAccess.RequireManagement(out var denied)) { LastError = denied; return false; }
            LastError = null;
            string? tempCreatedFile = null;
            try
            {
                string targetFile = reportFilePath ?? string.Empty;
                if (string.IsNullOrWhiteSpace(targetFile) || !File.Exists(targetFile))
                {
                    targetFile = GenerateTemporaryScreeningDocx(maBaiBao, tyLe, ketLuan);
                    tempCreatedFile = targetFile;
                }

                bool approve = tyLe <= 20;
                string note = $"Biên bản kiểm tra độ tương đồng: Tỷ lệ {tyLe:F1}%. Kết luận: {ketLuan}";

                bool ok = LuuKetQuaScreening(
                    maBaiBao,
                    tyLe,
                    null,
                    approve,
                    targetFile,
                    false,
                    null,
                    note,
                    out string? err);

                if (!ok)
                {
                    LastError = err ?? "Không lưu được báo cáo kiểm tra tương đồng.";
                    return false;
                }

                return true;
            }
            catch (Exception ex)
            {
                LastError = $"Lỗi xử lý lưu biên bản sơ duyệt: {ex.Message}";
                return false;
            }
            finally
            {
                if (tempCreatedFile != null && File.Exists(tempCreatedFile))
                {
                    try { File.Delete(tempCreatedFile); } catch { }
                }
            }
        }

        public static void EnsureAuthorSpecialtyForArticle(int maBaiBao, int? overrideChuyenNganh = null)
        {
            // Vô hiệu hóa: Quản lý chuyên môn do backend đảm nhận
        }

        public static List<PhanBienDeXuat> GetPhanBienDeXuat(int maBaiBao)
        {
            return new();
        }

        /// <summary>
        /// [NV-5] Yêu cầu chỉnh sửa bản thảo:
        /// - Chỉnh sửa nhỏ (Minor Revision - 15 ngày)
        /// - Chỉnh sửa lớn (Major Revision - 30 ngày)
        /// - Chỉnh sửa hình thức (Formatting Revision - 7 ngày)
        /// Ràng buộc:
        /// - BTV hoặc EIC có quyền, Admin kỹ thuật bị chặn.
        /// - Chặn bản thảo đã xuất bản, đã từ chối, đã rút.
        /// - Hạn nộp phải ở tương lai và không quá 180 ngày.
        /// - Hướng dẫn chỉnh sửa tối thiểu 10 ký tự.
        /// - Giai đoạn sơ duyệt chỉ cho phép Sửa hình thức.
        /// </summary>
        public static bool YeuCauChinhSua(int maBaiBao, string loaiChinhSua, DateTime hanNop, string huongDanChinhSua, bool guiEmail = true)
        {
            LastError = null;

            if (!EditorialAccess.CanManage)
            {
                LastError = "Quản trị viên không được yêu cầu tác giả sửa bài.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(loaiChinhSua))
            {
                LastError = "Chọn loại chỉnh sửa: nhỏ, lớn hoặc hình thức.";
                return false;
            }

            if (hanNop.Date <= DateTime.Today)
            {
                LastError = "Hạn nộp bản chỉnh sửa phải ở trong tương lai (sau ngày hiện tại).";
                return false;
            }

            if (hanNop.Date > DateTime.Today.AddDays(180))
            {
                LastError = "Hạn nộp bản chỉnh sửa không được vượt quá 180 ngày theo quy chế tòa soạn.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(huongDanChinhSua) || huongDanChinhSua.Trim().Length < 10)
            {
                LastError = "Nhập hướng dẫn sửa bài cho tác giả (ít nhất 10 ký tự).";
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                LastError = "Không tìm thấy thông tin bài báo trong hệ thống.";
                return false;
            }

            if (string.Equals(article.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã xuất bản chính thức, không thể yêu cầu chỉnh sửa.";
                return false;
            }

            if (article.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã bị từ chối, không thể yêu cầu chỉnh sửa.";
                return false;
            }

            if (article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                LastError = "Bản thảo đã được rút, không thể yêu cầu chỉnh sửa.";
                return false;
            }

            bool isFormatting = loaiChinhSua.Contains("hình thức", StringComparison.OrdinalIgnoreCase) ||
                                loaiChinhSua.Contains("Formatting", StringComparison.OrdinalIgnoreCase);

            bool isPreReview = string.Equals(article.TrangThai, "Chờ sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(article.TrangThai, "Đang sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                               string.Equals(article.TrangThai, "Chờ sửa hình thức", StringComparison.OrdinalIgnoreCase);

            if (isPreReview && !isFormatting)
            {
                LastError = "Bản thảo đang ở giai đoạn sơ duyệt chưa qua phản biện, chỉ được phép yêu cầu Chỉnh sửa hình thức.";
                return false;
            }

            string targetStatus = isFormatting ? "Chờ sửa hình thức" : "Chờ chỉnh sửa";
            string finalNote = $"[{loaiChinhSua.Trim()} - Hạn nộp: {hanNop:dd/MM/yyyy}] {huongDanChinhSua.Trim()}";

            bool ok = ChuyenTrangThai(maBaiBao, targetStatus, finalNote, article.TrangThai);
            if (ok && guiEmail)
            {
                NotificationService.InvalidateCache();
            }

            return ok;
        }

        /// <summary>
        /// [NV-5] Tiếp nhận tệp bản thảo chỉnh sửa & Bản giải trình tiếp thu ý kiến (BM-03):
        /// - Kiểm tra trạng thái bài báo phải là Chờ chỉnh sửa hoặc Chờ sửa hình thức.
        /// - Chặn tệp rỗng, sai định dạng (chỉ chấp nhận .docx, .pdf).
        /// - Tự động lưu tệp phiên bản mới với soVong tương ứng.
        /// - Với Chỉnh sửa lớn (soVong >= 2): Bắt buộc có Bản giải trình BM-03.
        /// - Tự động chuyển trạng thái bài báo sang Đã gửi bản sửa (hoặc Đang sơ duyệt nếu sửa hình thức).
        /// </summary>
        public static bool TiepNhanBanChinhSua(
            int maBaiBao,
            int soVong,
            string tenFileBanSua,
            string duongDanBanSua,
            long kichThuocBanSua,
            string? tenFileGiaiTrinh,
            string? duongDanGiaiTrinh,
            long kichThuocGiaiTrinh,
            string? tenFileTrackChanges,
            string? duongDanTrackChanges,
            long kichThuocTrackChanges,
            string? ghiChuTacGia,
            out string? error)
        {
            error = null;
            if (!EditorialAccess.RequireManagement(out error)) { LastError = error; return false; }
            LastError = null;

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                error = "Không tìm thấy thông tin bản thảo trong hệ thống.";
                LastError = error;
                return false;
            }

            if (string.Equals(article.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã xuất bản chính thức, không thể nộp bản chỉnh sửa.";
                LastError = error;
                return false;
            }

            if (article.TrangThai.Contains("Từ chối", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã bị từ chối, không thể nộp bản chỉnh sửa.";
                LastError = error;
                return false;
            }

            if (article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                error = "Bản thảo đã được rút, không thể nộp bản chỉnh sửa.";
                LastError = error;
                return false;
            }

            bool isFormatStage = string.Equals(article.TrangThai, "Chờ sửa hình thức", StringComparison.OrdinalIgnoreCase);
            bool isContentStage = string.Equals(article.TrangThai, "Chờ chỉnh sửa", StringComparison.OrdinalIgnoreCase);

            if (!isFormatStage && !isContentStage)
            {
                error = $"Trạng thái hiện tại của bản thảo ('{article.TrangThai}') không thuộc diện tiếp nhận bản chỉnh sửa.";
                LastError = error;
                return false;
            }

            if (string.IsNullOrWhiteSpace(tenFileBanSua) || kichThuocBanSua <= 0)
            {
                error = "Vui lòng cung cấp file bản thảo đã hoàn thiện chỉnh sửa (dung lượng > 0 byte).";
                LastError = error;
                return false;
            }

            string ext = System.IO.Path.GetExtension(tenFileBanSua).ToLowerInvariant();
            if (ext != ".docx" && ext != ".pdf")
            {
                error = "Định dạng file bản thảo chỉnh sửa không hợp lệ. Chỉ chấp nhận file định dạng .docx hoặc .pdf.";
                LastError = error;
                return false;
            }

            // Với chỉnh sửa nội dung chuyên môn (soVong >= 2): Bắt buộc phải có Bản giải trình tiếp thu ý kiến phản biện (BM-03)
            if (isContentStage && (string.IsNullOrWhiteSpace(tenFileGiaiTrinh) || string.IsNullOrWhiteSpace(duongDanGiaiTrinh) || kichThuocGiaiTrinh <= 0))
            {
                error = "Thiếu bản giải trình. Tác giả cần giải trình từng ý kiến phản biện.";
                LastError = error;
                return false;
            }

            // Lưu tệp bản thảo chỉnh sửa
            int targetRound = Math.Max(soVong, 2);
            if (string.IsNullOrWhiteSpace(duongDanBanSua) || !ThemTapTinBaiBao(maBaiBao, tenFileBanSua, duongDanBanSua, "Bản chỉnh sửa", kichThuocBanSua, targetRound))
            {
                error = LastError ?? "Không lưu được bản sửa. Trạng thái bài báo chưa được thay đổi.";
                return false;
            }

            // Lưu tệp giải trình BM-03 nếu có
            if (!string.IsNullOrWhiteSpace(tenFileGiaiTrinh) && !string.IsNullOrWhiteSpace(duongDanGiaiTrinh))
            {
                if (!ThemTapTinBaiBao(maBaiBao, tenFileGiaiTrinh, duongDanGiaiTrinh, "Bản giải trình BM-03", kichThuocGiaiTrinh, targetRound))
                {
                    error = "Đã lưu bản sửa nhưng chưa lưu được bản giải trình. Trạng thái chưa thay đổi; hãy kiểm tra file đã lưu trước khi thử lại.";
                    LastError = error;
                    return false;
                }
            }

            // Lưu tệp đánh dấu sửa đổi (Track Changes) nếu có
            if (!string.IsNullOrWhiteSpace(tenFileTrackChanges) && !string.IsNullOrWhiteSpace(duongDanTrackChanges))
            {
                if (!ThemTapTinBaiBao(maBaiBao, tenFileTrackChanges, duongDanTrackChanges, "Bản đánh dấu sửa đổi", kichThuocTrackChanges, targetRound))
                {
                    error = "Đã lưu một phần file nhưng chưa lưu được bản đánh dấu sửa đổi. Trạng thái chưa thay đổi; hãy kiểm tra file đã lưu trước khi thử lại.";
                    LastError = error;
                    return false;
                }
            }

            string targetStatus = isFormatStage ? "Đang sơ duyệt" : "Đã gửi bản sửa";
            string note = $"[Tác giả nộp bản sửa Vòng {targetRound}] File: {tenFileBanSua}" +
                          (!string.IsNullOrWhiteSpace(tenFileGiaiTrinh) ? $" kèm Bản giải trình: {tenFileGiaiTrinh}" : "") +
                          (!string.IsNullOrWhiteSpace(ghiChuTacGia) ? $" · Ghi chú: {ghiChuTacGia.Trim()}" : "");

            bool ok = ChuyenTrangThai(maBaiBao, targetStatus, note, article.TrangThai);
            if (!ok)
            {
                error = LastError ?? "Không thể cập nhật trạng thái bài báo sau khi nộp bản sửa.";
                return false;
            }

            return true;
        }

        /// <summary>
        /// [NV-5] Kiểm tra bản thảo có bị quá hạn nộp chỉnh sửa theo quy định SLA tòa soạn:
        /// - Minor Revision: 15 ngày
        /// - Major Revision: 30 ngày
        /// - Formatting Revision: 7 ngày
        /// </summary>
        public static bool KiemTraQuaHanChinhSua(int maBaiBao, out int soNgayQuaHan, out DateTime? hanNop, out string? thongBao)
        {
            soNgayQuaHan = 0;
            hanNop = null;
            thongBao = null;

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                thongBao = "Không tìm thấy thông tin bản thảo.";
                return false;
            }

            if (article.TrangThai != "Chờ chỉnh sửa" && article.TrangThai != "Chờ sửa hình thức")
            {
                thongBao = $"Bản thảo không ở trạng thái chờ chỉnh sửa (Hiện tại: '{article.TrangThai}').";
                return false;
            }

            var history = GetLichSuTrangThai(maBaiBao);
            var latestRevisionEntry = history
                .Where(h => (h.TrangThaiMoi == "Chờ chỉnh sửa" || h.TrangThaiMoi == "Chờ sửa hình thức") && !string.IsNullOrWhiteSpace(h.GhiChu))
                .OrderByDescending(h => h.NgayChuyen)
                .FirstOrDefault();

            if (latestRevisionEntry != null && !string.IsNullOrWhiteSpace(latestRevisionEntry.GhiChu))
            {
                var match = System.Text.RegularExpressions.Regex.Match(latestRevisionEntry.GhiChu, @"Hạn nộp:\s*(\d{1,2}/\d{1,2}/\d{4})");
                if (match.Success && DateTime.TryParseExact(match.Groups[1].Value, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var dt))
                {
                    hanNop = dt;
                }
            }

            if (!hanNop.HasValue)
            {
                int defaultDays = (article.TrangThai == "Chờ sửa hình thức") ? 7 : 15;
                DateTime baseDate = latestRevisionEntry?.NgayChuyen ?? article.NgayCapNhat;
                hanNop = baseDate.Date.AddDays(defaultDays);
            }

            if (DateTime.Today > hanNop.Value.Date)
            {
                soNgayQuaHan = (int)(DateTime.Today - hanNop.Value.Date).TotalDays;
                thongBao = $"Bản thảo đã QUÁ HẠN nộp chỉnh sửa {soNgayQuaHan} ngày (Hạn chót: {hanNop.Value:dd/MM/yyyy}). Cần gửi thông báo nhắc nhở tác giả.";
                return true;
            }

            int soNgayConLai = (int)(hanNop.Value.Date - DateTime.Today).TotalDays;
            thongBao = $"Bản thảo trong hạn nộp chỉnh sửa (Còn {soNgayConLai} ngày, Hạn chót: {hanNop.Value:dd/MM/yyyy}).";
            return false;
        }

        public static bool LuuDanhSachDongTacGia(int maBaiBao, List<DongTacGia> list)
        {
            // Cần endpoint POST /api/desktop-editorial/articles/{id}/coauthors từ backend
            return false;
        }

        /// <summary>
        /// [NV-6] Kiểm tra toàn diện điều kiện học thuật để Chấp nhận đăng bài báo theo Quy chế Tạp chí HUIT (Điều 14, 15) và chuẩn COPE:
        /// 1. Bản thảo không ở trạng thái cuối (Đã xuất bản, Từ chối, Đã rút).
        /// 2. Bản thảo không ở khâu sơ duyệt (bắt buộc phải qua phản biện độc lập).
        /// 3. Bản thảo không ở khâu Chờ chỉnh sửa (tác giả chưa nộp lại bài sửa).
        /// 4. Vòng phản biện hiện tại phải có tối thiểu 2 phiếu đánh giá chuyên môn hoàn thành.
        /// 5. Không còn chuyên gia nào đang trong quá trình thực hiện thẩm định dở dang.
        /// 6. Nếu có bất đồng ý kiến (Dispute), bắt buộc phải có kết luận của Phản biện thứ 3 (Trọng tài).
        /// </summary>
        public static bool KiemTraDieuKienChapNhanDang(int maBaiBao, out string? message, out int completedCount, out int pendingCount)
        {
            completedCount = 0;
            pendingCount = 0;
            message = null;

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                message = "Không tìm thấy thông tin bản thảo trong hệ thống.";
                return false;
            }

            if (string.Equals(article.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
            {
                message = "Bản thảo đã xuất bản chính thức, không thể ban hành lại quyết định chấp nhận.";
                return false;
            }
            if (string.Equals(article.TrangThai, "Từ chối", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(article.TrangThai, "Đã từ chối", StringComparison.OrdinalIgnoreCase))
            {
                message = "Bản thảo đã bị từ chối, không thể chấp nhận đăng.";
                return false;
            }
            if (article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
            {
                message = "Bản thảo đã được rút, không thể thực hiện thao tác biên tập.";
                return false;
            }

            // Chặn ở khâu Sơ duyệt
            if (string.Equals(article.TrangThai, "Chờ sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(article.TrangThai, "Đang sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(article.TrangThai, "Chờ kiểm tra đạo văn", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(article.TrangThai, "Chờ sửa hình thức", StringComparison.OrdinalIgnoreCase))
            {
                message = "Bài chưa qua phản biện. Cần ít nhất 2 phiếu đã nộp từ 2 người phản biện độc lập để xét chấp nhận đăng.";
                return false;
            }

            // Chặn khi tác giả chưa nộp bài sửa
            if (string.Equals(article.TrangThai, "Chờ chỉnh sửa", StringComparison.OrdinalIgnoreCase))
            {
                message = "Đang chờ tác giả nộp bản sửa. Chưa thể chấp nhận đăng khi chưa nhận được bản sửa.";
                return false;
            }

            // Lấy danh sách phản biện
            var reviews = PhanBienService.GetPhanCongByBaiBao(maBaiBao);
            if (reviews == null || reviews.Count == 0)
            {
                message = "Bài chưa được phân công phản biện. Cần ít nhất 2 người phản biện độc lập để xét chấp nhận đăng.";
                return false;
            }

            int currentRound = reviews.Max(r => r.SoVong);
            var currentRoundReviews = reviews.Where(r => r.SoVong == currentRound).ToList();

            var completed = currentRoundReviews
                .Where(r => PhanBienService.IsReviewCompleted(r)
                            && r.TrangThai != "Từ chối phản biện"
                            && r.TrangThai != "Đã hủy"
                            && r.TrangThai != "Trong hàng đợi"
                            && r.MaNguoiDung > 0)
                .GroupBy(r => r.MaNguoiDung)
                .Select(g => g.First())
                .ToList();
            completedCount = completed.Count;

            var pending = currentRoundReviews
                .Where(r => (r.TrangThai == "Chờ phản hồi" ||
                             r.TrangThai == "Đồng ý phản biện" ||
                             r.TrangThai == "Đang đánh giá" ||
                             r.TrangThai == "Đang phản biện")
                            && r.TrangThai != "Trong hàng đợi"
                            && r.TrangThai != "Đã hủy")
                .ToList();
            pendingCount = pending.Count;

            if (completedCount < 2)
            {
                message = $"Chưa đủ điều kiện chấp nhận đăng: Vòng {currentRound} phải có tối thiểu 2 phiếu phản biện đã hoàn thành đánh giá (Hiện có {completedCount}/2).";
                return false;
            }

            if (pendingCount > 0)
            {
                message = $"Chưa đủ điều kiện chấp nhận đăng: Vẫn còn {pendingCount} người chưa nộp phiếu ở vòng {currentRound}. Chờ đủ kết quả hoặc hủy phân công trước khi quyết định.";
                return false;
            }

            // Kiểm tra bất đồng ý kiến
            var dongThuan = PhanBienService.KiemTraDongThuan(maBaiBao, currentRound);
            if (dongThuan.CoBatDong && !dongThuan.DaCoPhanBien3DanhGia)
            {
                message = "Hai người phản biện có ý kiến trái ngược và chưa có kết quả phản biện bổ sung. Chưa thể chấp nhận đăng.";
                return false;
            }

            message = "Đủ điều kiện chấp nhận đăng theo Quy chế Tạp chí HUIT.";
            return true;
        }

        /// <summary>
        /// [NV-6] Ban hành Quyết định học thuật hoặc Lập tờ trình:
        /// - "Đã chấp nhận" / "Chấp nhận đăng": Phê duyệt chấp nhận đăng (Độc quyền Tổng biên tập EIC).
        /// - "Chờ quyết định": BTV lập Tờ trình đề xuất Chấp nhận đăng gửi lên Tổng biên tập.
        /// - "Từ chối": Từ chối xuất bản (Desk Reject hoặc Post-review Reject).
        /// - "Đã rút": TBT duyệt rút bài báo khoa học theo đơn hoặc thu hồi bài báo (Retraction).
        /// </summary>
        public static bool RaQuyetDinhXuatBan(
            int maBaiBao,
            string loaiQuyetDinh,
            string noiDungQuyetDinh,
            out string? error,
            string? lyDoTuChoi = null,
            bool guiEmailThongBao = true)
        {
            error = null;
            LastError = null;

            if (!EditorialAccess.CanManage)
            {
                error = "Vai trò hiện tại không có quyền thực hiện nghiệp vụ biên tập bản thảo.";
                LastError = error;
                return false;
            }

            if (string.IsNullOrWhiteSpace(noiDungQuyetDinh) || noiDungQuyetDinh.Trim().Length < 10)
            {
                error = "Vui lòng nhập nội dung quyết định / tờ trình chi tiết (tối thiểu 10 ký tự).";
                LastError = error;
                return false;
            }

            var article = GetBaiBaoById(maBaiBao);
            if (article == null)
            {
                error = "Không tìm thấy thông tin bản thảo trong hệ thống.";
                LastError = error;
                return false;
            }

            string cleanLoai = loaiQuyetDinh.Trim();

            if (cleanLoai.Equals("Đã chấp nhận", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Chấp nhận đăng", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Chấp nhận", StringComparison.OrdinalIgnoreCase))
            {
                if (!AuthService.IsActingAsEIC())
                {
                    error = "Chỉ Tổng biên tập được quyết định chấp nhận đăng. Biên tập viên chọn 'Lập tờ trình' để gửi duyệt.";
                    LastError = error;
                    return false;
                }

                if (!KiemTraDieuKienChapNhanDang(maBaiBao, out string? condErr, out _, out _))
                {
                    error = condErr;
                    LastError = error;
                    return false;
                }

                string? emailNotice = null;
                if (guiEmailThongBao && !string.IsNullOrWhiteSpace(article.EmailTacGia))
                {
                    var emailMsg = EmailTemplateHelper.BuildFormalAcceptance(article, article.MaDOI, AuthService.CurrentUser?.HoTen);
                    emailNotice = emailMsg?.BodyText;
                }

                string note = $"[Quyết định Chấp nhận đăng · Tổng biên tập {AuthService.CurrentUser?.HoTen} lúc {DateTime.Now:dd/MM/yyyy HH:mm}] {noiDungQuyetDinh}";
                bool ok = ChuyenTrangThai(maBaiBao, "Đã chấp nhận", note, article.TrangThai, emailNotice);
                if (ok)
                {
                    return true;
                }
                error = LastError ?? "Có lỗi xảy ra khi ban hành quyết định chấp nhận đăng.";
                return false;
            }

            if (cleanLoai.Equals("Chờ quyết định", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Lập tờ trình", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Trình Tổng biên tập", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(article.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã xuất bản chính thức, không thể lập tờ trình quyết định.";
                    LastError = error;
                    return false;
                }
                if (string.Equals(article.TrangThai, "Từ chối", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(article.TrangThai, "Đã từ chối", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã bị từ chối, không thể lập tờ trình quyết định.";
                    LastError = error;
                    return false;
                }
                if (article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã được rút, không thể lập tờ trình quyết định.";
                    LastError = error;
                    return false;
                }

                string note = $"[Tờ trình Biên tập · Biên tập viên {AuthService.CurrentUser?.HoTen} lúc {DateTime.Now:dd/MM/yyyy HH:mm}] {noiDungQuyetDinh}";
                bool ok = ChuyenTrangThai(maBaiBao, "Chờ quyết định", note, article.TrangThai);
                if (ok) return true;
                error = LastError ?? "Có lỗi xảy ra khi lập tờ trình.";
                return false;
            }

            if (cleanLoai.Equals("Từ chối", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Từ chối đăng", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Desk Reject", StringComparison.OrdinalIgnoreCase))
            {
                if (string.Equals(article.TrangThai, "Đã xuất bản", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bài đã xuất bản nên không thể từ chối đăng. Nếu cần, xử lý theo quy trình thu hồi.";
                    LastError = error;
                    return false;
                }
                if (article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã được rút, không thể thực hiện thao tác từ chối.";
                    LastError = error;
                    return false;
                }
                if (string.Equals(article.TrangThai, "Từ chối", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(article.TrangThai, "Đã từ chối", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã bị từ chối trước đó.";
                    LastError = error;
                    return false;
                }

                string fullReason = string.IsNullOrWhiteSpace(lyDoTuChoi) ? "Từ chối" : lyDoTuChoi.Trim();
                string? emailNotice = null;
                if (guiEmailThongBao && !string.IsNullOrWhiteSpace(article.EmailTacGia))
                {
                    var emailMsg = EmailTemplateHelper.BuildRejectionNotice(article, fullReason, noiDungQuyetDinh, AuthService.CurrentUser?.HoTen);
                    emailNotice = emailMsg?.BodyText;
                }

                string note = $"[Từ chối - Lý do: {fullReason}] {noiDungQuyetDinh}";
                bool ok = ChuyenTrangThai(maBaiBao, "Từ chối", note, article.TrangThai, emailNotice);
                if (ok)
                {
                    return true;
                }
                error = LastError ?? "Có lỗi xảy ra khi từ chối bản thảo.";
                return false;
            }

            if (cleanLoai.Equals("Đã rút", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Rút bài", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Rút bài báo", StringComparison.OrdinalIgnoreCase) ||
                cleanLoai.Equals("Thu hồi", StringComparison.OrdinalIgnoreCase))
            {
                if (!AuthService.IsActingAsEIC())
                {
                    error = "Chỉ Tổng biên tập được duyệt rút hoặc thu hồi bài.";
                    LastError = error;
                    return false;
                }
                if (article.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
                {
                    error = "Bản thảo đã ở trạng thái đã rút trước đó.";
                    LastError = error;
                    return false;
                }

                // Nếu bài đang nằm trong một số tạp chí, tự động gỡ bài khỏi số
                if (article.MaSoTapChi.HasValue && article.MaSoTapChi.Value > 0)
                {
                    GoBaiKhoiSo(maBaiBao, out _);
                    article.MaSoTapChi = null;
                    article.TrangBatDau = null;
                    article.TrangKetThuc = null;
                }

                string note = $"[Quyết định Rút bài · Tổng biên tập {AuthService.CurrentUser?.HoTen} lúc {DateTime.Now:dd/MM/yyyy HH:mm}] {noiDungQuyetDinh}";
                bool ok = ChuyenTrangThai(maBaiBao, "Đã rút", note, article.TrangThai);
                if (ok) return true;
                error = LastError ?? "Có lỗi xảy ra khi duyệt rút bản thảo.";
                return false;
            }

            error = $"Loại quyết định '{loaiQuyetDinh}' không hợp lệ trong hệ thống.";
            LastError = error;
            return false;
        }

        public static Dictionary<string, int> GetStatusCounts()
        {
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var list = GetAllBaiBao();
            foreach (var b in list)
            {
                if (!dict.ContainsKey(b.TrangThai))
                    dict[b.TrangThai] = 0;
                dict[b.TrangThai]++;
            }
            return dict;
        }
    }
}
