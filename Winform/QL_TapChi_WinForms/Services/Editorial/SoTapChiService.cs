using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services.Editorial;

namespace QL_TapChi_WinForms.Services
{
    public class SoTapChiService
    {

        public static IssueWorkflowAccess GetPermissions(SoTapChi? issue) =>
            IssueWorkflowPolicy.GetAccess(AuthService.CurrentWorkRole, issue?.TrangThai);

        public static List<SoTapChi> GetAllSoTapChi(bool requireSuccess = false)
        {
            var apiList = JournalApiClient.Read<List<SoTapChi>>("/api/desktop-editorial/issues");
            if (apiList != null)
            {
                return apiList;
            }
            if (requireSuccess)
                throw new InvalidOperationException(JournalApiClient.LastError ?? "Không tải được danh sách số tạp chí.");
            return new List<SoTapChi>();
        }

        public static List<ChuyenNganh> GetAllChuyenNganh()
        {
            return ChuyenNganhService.GetAllChuyenNganh();
        }

        public static SoTapChi? GetSoTapChiById(int maSoTapChi)
        {
            var apiItem = JournalApiClient.Read<SoTapChi>($"/api/desktop-editorial/issues/{maSoTapChi}");
            if (apiItem == null)
            {
                var all = GetAllSoTapChi();
                apiItem = all.Find(s => s.MaSoTapChi == maSoTapChi);
            }

            return apiItem;
        }

        public static bool LuuSoTapChi(SoTapChi so) => SaveSoTapChi(so);

        public static bool SaveSoTapChi(SoTapChi so) => SaveSoTapChi(so, out _);

        public static bool SaveSoTapChi(SoTapChi so, out string? error)
            => SaveMetadataCore(so, out error, null);
        internal static bool SaveMetadataPinned(SoTapChi so, Func<bool> current, out string? error)
            => SaveMetadataCore(so, out error, current);
        private static bool SaveMetadataCore(SoTapChi so, out string? error, Func<bool>? current)
        {
            error = null;
            int requestedId=so.MaSoTapChi;
            if(current?.Invoke()==false){error="Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.";return false;}

            if (!WorkRolePolicy.CanManageEditorial(AuthService.CurrentWorkRole))
            {
                error = "Vai trò hiện tại không có quyền tạo hoặc chỉnh sửa số tạp chí.";
                return false;
            }

            if (so.MaSoTapChi <= 0 && !GetPermissions(null).CanCreate)
            {
                error = "Biên tập viên chịu trách nhiệm tạo số tạp chí nháp.";
                return false;
            }

            string? savedStatus = "Đang biên tập";
            if (so.MaSoTapChi > 0)
            {
                var existing = GetSoTapChiById(so.MaSoTapChi);
                savedStatus = existing?.TrangThai;
                if (existing == null || existing.MaSoTapChi!=requestedId || current?.Invoke()==false || !GetPermissions(existing).CanEdit)
                {
                    error = "Không thể sửa số đã xuất bản, số đang chờ duyệt ngoài quyền, hoặc số không xác minh được.";
                    return false;
                }
            }

            if (savedStatus == null || !string.Equals(so.TrangThai, savedStatus, StringComparison.OrdinalIgnoreCase))
            {
                error = "Chỉ thay đổi trạng thái số báo bằng chức năng trình duyệt hoặc phát hành riêng.";
                return false;
            }

            string? coverValue = so.HinhAnhBia ?? so.AnhBiaUrl;
            string? serverCover = null;
            bool removeCover = string.IsNullOrWhiteSpace(coverValue);

            if (!removeCover)
            {
                if (coverValue!.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    coverValue.StartsWith("https://", StringComparison.OrdinalIgnoreCase) ||
                    coverValue.StartsWith("/uploads/", StringComparison.OrdinalIgnoreCase) ||
                    coverValue.StartsWith("uploads/", StringComparison.OrdinalIgnoreCase) ||
                    coverValue.StartsWith("assets/", StringComparison.OrdinalIgnoreCase) ||
                    coverValue.StartsWith("/assets/", StringComparison.OrdinalIgnoreCase))
                {
                    serverCover = coverValue;
                }
                else if (System.IO.Path.IsPathRooted(coverValue) || coverValue.Contains('\\'))
                {
                    // Đường dẫn tệp cục bộ: Upload tệp lên máy chủ trước khi lưu liên kết
                    if(current?.Invoke()==false){error="Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.";return false;}
                    var upRes = JournalApiClient.UploadFileResultAsync("/api/sotapchi/upload-cover", coverValue).GetAwaiter().GetResult();
                    if (upRes.Success && !string.IsNullOrWhiteSpace(upRes.Url))
                    {
                        serverCover = upRes.Url;
                        so.HinhAnhBia = upRes.Url;
                        so.AnhBia = upRes.Url;
                        so.AnhBiaUrl = upRes.Url;
                    }
                    else
                    {
                        error = upRes.Error ?? "Không tải được ảnh bìa.";
                        return false;
                    }
                }
                else
                {
                    serverCover = coverValue;
                }
            }
            else
            {
                // Khi gỡ bìa: Xóa nhất quán cả HinhAnhBia, AnhBia, AnhBiaUrl; không tự xóa file vật lý
                serverCover = null;
                so.HinhAnhBia = null;
                so.AnhBia = null;
                so.AnhBiaUrl = null;
            }

            if(current?.Invoke()==false){error="Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi.";return false;}
            var result = JournalApiClient.Post("/api/sotapchi/draft/save", new
            {
                maSoTapChi = so.MaSoTapChi,
                tenSo = so.TenSo,
                tap = so.Tap,
                so = so.So,
                nam = so.Nam,
                ngayPhatHanh = so.NgayPhatHanh.HasValue ? (DateTime?)TimeZoneHelper.CalendarDate(so.NgayPhatHanh.Value) : null,
                trangThai = so.TrangThai,
                hinhAnhBia = serverCover,
                anhBiaUrl = serverCover,
                removeCover = removeCover,
                xoaAnhBia = removeCover
            });

            if(current?.Invoke()==false){error="Chưa xác nhận kết quả lưu vì thông tin đăng nhập đã thay đổi. Mở lại danh sách số để kiểm tra.";return false;}
            if (result is System.Text.Json.JsonElement json && json.ValueKind == System.Text.Json.JsonValueKind.Object
                && json.TryGetProperty("success", out var success) && success.ValueKind == System.Text.Json.JsonValueKind.True
                && json.TryGetProperty("maSoTapChi", out var idValue) && int.TryParse(idValue.ToString(), out int savedId) && savedId > 0
                && (requestedId <= 0 || savedId == requestedId))
            {
                // Confirm persistence through an independent server read, never a session cover cache.
                var saved = JournalApiClient.Read<SoTapChi>($"/api/desktop-editorial/issues/{savedId}");
                if (current?.Invoke() == false || saved == null || saved.MaSoTapChi != savedId
                    || saved.TenSo != so.TenSo.Trim() || saved.Tap != so.Tap || saved.So != so.So || saved.Nam != so.Nam
                    || saved.TrangThai != so.TrangThai || saved.NgayPhatHanh?.Date != so.NgayPhatHanh?.Date
                    || !string.Equals(saved.HinhAnhBia, serverCover, StringComparison.Ordinal))
                {
                    error = "Chưa xác nhận kết quả lưu. Đóng và mở lại số để kiểm tra trước khi lưu tiếp.";
                    return false;
                }
                so.MaSoTapChi = savedId;
                so.HinhAnhBia = saved.HinhAnhBia;
                return true;
            }

            error = result != null ? "Chưa xác nhận kết quả lưu. Mở lại danh sách số để kiểm tra trước khi lưu tiếp."
                : JournalApiClient.LastError ?? "Không lưu được số tạp chí.";
            return false;
        }

        public static bool XoaSoTapChi(int maSoTapChi, out string? error)
        {
            error = null;

            // Kiểm tra quyền theo vai trò đang chọn: CHỈ Tổng biên tập mới có quyền xóa
            if (AuthService.ActiveRoleMode != "EIC" || !AuthService.IsEditorInChief())
            {
                error = "Chỉ Tổng biên tập được xóa số chưa phát hành.";
                return false;
            }

            // Chặn xóa số đã phát hành
            var issue = GetSoTapChiById(maSoTapChi);
            if (issue != null && issue.TrangThai == "Đã xuất bản")
            {
                error = "Không thể xóa số tạp chí đã xuất bản chính thức.";
                return false;
            }

            var result = JournalApiClient.Post($"/api/sotapchi/{maSoTapChi}/draft/delete", new { });
            if (result != null && result.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (result.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                error = JournalApiClient.ReadMessage(result.Value) ?? JournalApiClient.LastError ?? "Không thể xóa số tạp chí.";
                return false;
            }

            error = JournalApiClient.LastError ?? "Không thể xóa số tạp chí.";
            return false;
        }

        public static bool TrinhDuyetSoBao(int maSoTapChi, out string? error)
        {
            error = null;

            // Quyền Biên tập viên theo vai trò đang chọn
            if (AuthService.ActiveRoleMode != "Editor" || !AuthService.IsEditor())
            {
                error = "Chỉ Biên tập viên đang chuẩn bị số được gửi số đó để duyệt.";
                return false;
            }

            var issue = GetSoTapChiById(maSoTapChi);
            if (issue == null)
            {
                error = "Không tìm thấy số tạp chí yêu cầu.";
                return false;
            }

            if (issue.TrangThai == "Đã xuất bản")
            {
                error = "Số tạp chí đã xuất bản chính thức, không thể trình duyệt lại.";
                return false;
            }

            var articles = GetDanhSachBaiBaoTrongSo(maSoTapChi);
            if (articles == null || articles.Count == 0)
            {
                error = "Số chưa có bài. Xếp ít nhất một bài vào số trước khi gửi duyệt.";
                return false;
            }

            // Kiểm tra tính hợp lệ của trang
            for (int i = 0; i < articles.Count; i++)
            {
                var a1 = articles[i];
                if (!a1.TrangBatDau.HasValue || a1.TrangBatDau.Value <= 0 ||
                    !a1.TrangKetThuc.HasValue || a1.TrangKetThuc.Value < a1.TrangBatDau.Value)
                {
                    error = $"Bài báo '{a1.TieuDe}' (#{a1.MaBaiBao}) chưa được thiết lập khoảng trang hợp lệ.";
                    return false;
                }

                for (int j = i + 1; j < articles.Count; j++)
                {
                    var a2 = articles[j];
                    if (a2.TrangBatDau.HasValue && a2.TrangKetThuc.HasValue)
                    {
                        if (a1.TrangBatDau.Value <= a2.TrangKetThuc.Value && a1.TrangKetThuc.Value >= a2.TrangBatDau.Value)
                        {
                            error = $"Phát hiện trùng lặp khoảng trang giữa bài #{a1.MaBaiBao} (trang {a1.TrangBatDau}-{a1.TrangKetThuc}) và bài #{a2.MaBaiBao} (trang {a2.TrangBatDau}-{a2.TrangKetThuc}).";
                            return false;
                        }
                    }
                }
            }

            // Kiểm tra trạng thái bài báo trong số
            foreach (var a in articles)
            {
                string st = a.TrangThai?.Trim() ?? "";
                if (st.Contains("Từ chối", StringComparison.OrdinalIgnoreCase) ||
                    st.Contains("rút", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(st, "Chờ sơ duyệt", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(st, "Đang sơ duyệt", StringComparison.OrdinalIgnoreCase))
                {
                    error = $"Bài báo '{a.TieuDe}' (#{a.MaBaiBao}) đang ở trạng thái '{st}', không thể trình duyệt trong số tạp chí.";
                    return false;
                }
            }

            // Đổi trạng thái sang "Đã đóng" để trình Tổng biên tập xét duyệt
            issue.TrangThai = "Đã đóng";
            bool ok = SaveSoTapChi(issue, out string? saveErr);
            if (!ok)
            {
                error = saveErr ?? "Không lưu được trạng thái gửi duyệt.";
                return false;
            }

            return true;
        }

        public const int MinimumArticlesForRelease = HuitJournal.Shared.IssueArticlePolicy.DefaultMinimumArticles;
        public static int GetMinimumArticles() =>
            HuitJournal.Shared.IssueArticlePolicy.ResolveMinimum(Environment.GetEnvironmentVariable("JOURNAL_MIN_ARTICLES"));

        public static bool DaPhatHanh(int maSoTapChi)
        {
            var issue = GetSoTapChiById(maSoTapChi);
            return issue != null && issue.TrangThai == "Đã xuất bản";
        }

        public static bool KiemTraDieuKienPhatHanh(int maSoTapChi, out string? error, bool bypassRoleCheck = false)
        {
            error = null;

            // Kiểm tra quyền Tổng biên tập theo vai trò đang chọn
            if (!bypassRoleCheck && (AuthService.ActiveRoleMode != "EIC" || !AuthService.IsEditorInChief()))
            {
                error = "Chỉ Tổng biên tập được duyệt phát hành số tạp chí.";
                return false;
            }

            var currentIssue = GetSoTapChiById(maSoTapChi);
            return CheckReleaseReadiness(currentIssue, () => GetDanhSachBaiBaoTrongSo(maSoTapChi), out error);
        }

        // Queue presentation uses the exact already loaded issue/article snapshot.
        // Command paths still reload through KiemTraDieuKienPhatHanh before changing state.
        internal static bool CheckReleaseReadiness(SoTapChi issue, List<BaiBao> articles, out string? error)
            => CheckReleaseReadiness(issue, () => articles, out error);

        private static bool CheckReleaseReadiness(SoTapChi? currentIssue, Func<List<BaiBao>> loadArticles, out string? error)
        {
            error = null;
            if (currentIssue == null)
            {
                error = "Không xác minh được số tạp chí. Vui lòng tải lại trước khi phát hành.";
                return false;
            }
            if (currentIssue.TrangThai == "Đã xuất bản")
            {
                error = "Số tạp chí này đã được phát hành chính thức trước đó rồi.";
                return false;
            }

            if (IssueWorkflowPolicy.GetStage(currentIssue.TrangThai) != IssueWorkflowStage.PendingApproval)
            {
                error = "Số tạp chí phải được Biên tập viên trình duyệt trước khi phát hành.";
                return false;
            }

            var articles = loadArticles();
            if (articles == null || articles.Count == 0)
            {
                error = "Số tạp chí chưa có bài báo nào để phát hành.";
                return false;
            }

            int minArticles = GetMinimumArticles();
            if (articles.Count < minArticles)
            {
                error = $"Số tạp chí hiện có {articles.Count}/{minArticles} bài theo cấu hình hệ thống. Cần bổ sung thêm {minArticles - articles.Count} bài trước khi phát hành.";
                return false;
            }

            // Kiểm tra tính toàn vẹn mục lục và đánh số trang qua PaginationIntegrityChecker
            var integrity = PaginationIntegrityChecker.Check(articles);
            if (!integrity.IsValid)
            {
                var firstErr = integrity.Issues.FirstOrDefault(i => i.Severity == PaginationIssueSeverity.Error);
                error = firstErr?.Message ?? "Mục lục hoặc số trang không hợp lệ.";
                return false;
            }

            // Kiểm tra điều kiện giai đoạn từng bài báo
            foreach (var art in articles)
            {
                if (art.TrangThai != "Chờ xuất bản" && art.TrangThai != "Sẵn sàng xuất bản" && art.TrangThai != "Đã xuất bản")
                {
                    error = $"Bài báo '{art.TieuDe}' (Mã #{art.MaBaiBao}) chưa hoàn tất quy trình biên tập và chế bản (Trạng thái hiện tại: '{art.TrangThai}').";
                    return false;
                }
            }

            return true;
        }

        public static bool PhatHanhSoBao(int maSoTapChi, out string? error)
        {
            error = null;
            if (!AuthService.IsActingAsEIC())
            {
                error = "Chỉ Tổng biên tập được duyệt phát hành số tạp chí.";
                return false;
            }

            if (!KiemTraDieuKienPhatHanh(maSoTapChi, out error))
            {
                return false;
            }

            var result = JournalApiClient.Post($"/api/sotapchi/{maSoTapChi}/publish", new { });
            if (result != null && result.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
            {
                if (result.Value.TryGetProperty("success", out var succ) && succ.ValueKind == System.Text.Json.JsonValueKind.True)
                {
                    return true;
                }
                error = JournalApiClient.ReadMessage(result.Value) ?? JournalApiClient.LastError ?? "Không thể phát hành số tạp chí.";
                return false;
            }

            error = JournalApiClient.LastError ?? "Không thể phát hành số tạp chí.";
            return false;
        }

        public static List<BaiBao> GetDanhSachBaiBaoTrongSo(int maSoTapChi) => GetMucLucSoBao(maSoTapChi);

        public static List<BaiBao> GetMucLucSoBao(int maSoTapChi)
        {
            var all = BaiBaoService.GetAllBaiBao();
            var list = all.FindAll(b => b.MaSoTapChi == maSoTapChi);
            list.Sort((a, b) => (a.TrangBatDau ?? 999999).CompareTo(b.TrangBatDau ?? 999999));
            return list;
        }

        public static int GetNextSoTapChi(out int maxTap)
        {
            maxTap = 15;
            var all = GetAllSoTapChi(requireSuccess:true);
            if (all != null && all.Count > 0)
            {
                int maxSo = all.Max(s => s.So);
                int t = all.Max(s => s.Tap);
                if (t > 0) maxTap = t;
                return maxSo + 1;
            }
            return 1;
        }

        public static string GenerateTOCPreviewHtml(SoTapChi so, List<BaiBao> articles)
        {
            var sb = new StringBuilder();
            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html lang=\"vi\">");
            sb.AppendLine("<head>");
            sb.AppendLine("  <meta charset=\"UTF-8\" />");
            sb.AppendLine($"  <title>Mục lục - {System.Net.WebUtility.HtmlEncode(so.TenSo)}</title>");
            sb.AppendLine("  <style>");
            sb.AppendLine("    body { font-family: 'Segoe UI', Arial, sans-serif; margin: 40px; color: #1e293b; background: #f8fafc; }");
            sb.AppendLine("    .container { max-width: 860px; margin: 0 auto; background: white; padding: 40px; border-radius: 8px; box-shadow: 0 4px 6px -1px rgba(0,0,0,0.1); }");
            sb.AppendLine("    .header { text-align: center; border-bottom: 2px solid #0284c7; padding-bottom: 20px; margin-bottom: 30px; }");
            sb.AppendLine("    .header h1 { font-size: 24px; color: #0369a1; margin-bottom: 6px; }");
            sb.AppendLine("    .header p { color: #64748b; font-size: 14px; margin: 0; }");
            sb.AppendLine("    table { width: 100%; border-collapse: collapse; margin-top: 16px; }");
            sb.AppendLine("    th { background: #f1f5f9; text-align: left; padding: 10px 12px; font-size: 13px; color: #475569; border-bottom: 1px solid #cbd5e1; }");
            sb.AppendLine("    td { padding: 12px; border-bottom: 1px solid #e2e8f0; font-size: 14px; }");
            sb.AppendLine("    .article-title { font-weight: 600; color: #0f172a; }");
            sb.AppendLine("    .article-author { color: #64748b; font-size: 13px; margin-top: 4px; }");
            sb.AppendLine("    .pages { text-align: center; font-weight: 600; color: #0284c7; }");
            sb.AppendLine("    .footer { text-align: center; margin-top: 40px; font-size: 12px; color: #94a3b8; }");
            sb.AppendLine("  </style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine("  <div class=\"container\">");
            sb.AppendLine("    <div class=\"header\">");
            sb.AppendLine("      <p>TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ - ĐẠI HỌC CÔNG THƯƠNG Thành phố Hồ Chí Minh (HUIT)</p>");
            sb.AppendLine($"      <h1>MỤC LỤC: {System.Net.WebUtility.HtmlEncode(so.TenSo)}</h1>");
            sb.AppendLine($"      <p>Tập {so.Tap}, Số {so.So} ({so.Nam}) · Tổng số bài: {articles?.Count ?? 0}</p>");
            sb.AppendLine("    </div>");
            sb.AppendLine("    <table>");
            sb.AppendLine("      <thead>");
            sb.AppendLine("        <tr>");
            sb.AppendLine("          <th style=\"width: 40px; text-align: center;\">#</th>");
            sb.AppendLine("          <th>Tên công trình & Tác giả</th>");
            sb.AppendLine("          <th style=\"width: 140px;\">Chuyên ngành</th>");
            sb.AppendLine("          <th style=\"width: 100px; text-align: center;\">Trang</th>");
            sb.AppendLine("        </tr>");
            sb.AppendLine("      </thead>");
            sb.AppendLine("      <tbody>");
            if (articles != null && articles.Count > 0)
            {
                int stt = 1;
                foreach (var art in articles)
                {
                    string pages = (art.TrangBatDau.HasValue && art.TrangKetThuc.HasValue) ? $"{art.TrangBatDau}-{art.TrangKetThuc}" : "Chưa gắn";
                    sb.AppendLine("        <tr>");
                    sb.AppendLine($"          <td style=\"text-align: center; color: #94a3b8;\">{stt++}</td>");
                    sb.AppendLine("          <td>");
                    sb.AppendLine($"            <div class=\"article-title\">{System.Net.WebUtility.HtmlEncode(art.TieuDe)}</div>");
                    sb.AppendLine($"            <div class=\"article-author\">{System.Net.WebUtility.HtmlEncode(art.TenTacGia ?? "Nhiều tác giả")}</div>");
                    if (!string.IsNullOrEmpty(art.MaDOI))
                    {
                        sb.AppendLine($"            <div style=\"color: #0284c7; font-size: 12px;\">DOI: {System.Net.WebUtility.HtmlEncode(art.MaDOI)}</div>");
                    }
                    sb.AppendLine("          </td>");
                    sb.AppendLine($"          <td>{System.Net.WebUtility.HtmlEncode(art.TenChuyenNganh ?? "-")}</td>");
                    sb.AppendLine($"          <td class=\"pages\">{pages}</td>");
                    sb.AppendLine("        </tr>");
                }
            }
            else
            {
                sb.AppendLine("        <tr><td colspan=\"4\" style=\"text-align:center; padding: 24px; color: #94a3b8;\">Số này chưa có bài báo nào được xếp mục lục.</td></tr>");
            }
            sb.AppendLine("      </tbody>");
            sb.AppendLine("    </table>");
            sb.AppendLine($"    <div class=\"footer\">Xuất ngày {DateTime.Now:dd/MM/yyyy HH:mm} · Hệ thống Quản trị Tòa soạn JST-HUIT</div>");
            sb.AppendLine("  </div>");
            sb.AppendLine("</body>");
            sb.AppendLine("</html>");
            return sb.ToString();
        }

        /// <summary>
        /// Tạo tài liệu XML đăng ký gói siêu dữ liệu CrossRef Batch Deposit (Schema 4.4.2)
        /// Phục vụ nộp siêu dữ liệu và kích hoạt định danh số DOI cho toàn bộ bài báo trong số tạp chí đã xuất bản.
        /// Phòng chống triệt để XML Injection (CWE-116) bằng SecurityElement.Escape.
        /// </summary>
        public static string GenerateCrossRefDepositXml(SoTapChi so, List<BaiBao> articles, out string? error)
        {
            error = null;
            if (so == null)
            {
                error = "Dữ liệu số tạp chí không hợp lệ.";
                return string.Empty;
            }

            if (articles == null || articles.Count == 0)
            {
                error = "Số tạp chí chưa có bài báo nào để tạo file đăng ký CrossRef DOI.";
                return string.Empty;
            }

            var missingDoiList = articles.Where(a => string.IsNullOrWhiteSpace(a.MaDOI)).ToList();
            if (missingDoiList.Count > 0)
            {
                error = $"Có {missingDoiList.Count} bài báo trong số chưa được cấp mã DOI hợp lệ (Ví dụ: [{missingDoiList[0].MaDinhDanh}] '{missingDoiList[0].TieuDe}').";
                return string.Empty;
            }

            string batchId = $"jst_batch_{so.MaSoTapChi}_{DateTime.UtcNow:yyyyMMddHHmmss}";
            long timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds();

            var sb = new StringBuilder();
            sb.AppendLine("<?xml version=\"1.0\" encoding=\"UTF-8\"?>");
            sb.AppendLine("<doi_batch xmlns=\"http://www.crossref.org/schema/4.4.2\"");
            sb.AppendLine("           xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\"");
            sb.AppendLine("           version=\"4.4.2\"");
            sb.AppendLine("           xsi:schemaLocation=\"http://www.crossref.org/schema/4.4.2 http://www.crossref.org/schemas/crossref4.4.2.xsd\">");

            // Head
            sb.AppendLine("  <head>");
            sb.AppendLine($"    <doi_batch_id>{System.Security.SecurityElement.Escape(batchId)}</doi_batch_id>");
            sb.AppendLine($"    <timestamp>{timestamp}</timestamp>");
            sb.AppendLine("    <depositor>");
            sb.AppendLine("      <depositor_name>HUIT Journal of Science and Technology</depositor_name>");
            sb.AppendLine("      <email_address>jst@huit.edu.vn</email_address>");
            sb.AppendLine("    </depositor>");
            sb.AppendLine("    <registrant>Ho Chi Minh City University of Industry and Trade</registrant>");
            sb.AppendLine("  </head>");

            // Body
            sb.AppendLine("  <body>");
            sb.AppendLine("    <journal>");
            sb.AppendLine("      <journal_metadata language=\"vi\">");
            sb.AppendLine("        <full_title>Tạp chí Khoa học và Công nghệ - Trường Đại học Công Thương Thành phố Hồ Chí Minh</full_title>");
            sb.AppendLine("        <abbrev_title>JST-HUIT</abbrev_title>");
            sb.AppendLine("        <issn media_type=\"electronic\">2815-5947</issn>");
            sb.AppendLine("        <issn media_type=\"print\">0866-7756</issn>");
            sb.AppendLine("      </journal_metadata>");

            // Journal Issue
            sb.AppendLine("      <journal_issue>");
            sb.AppendLine("        <publication_date media_type=\"print\">");
            sb.AppendLine($"          <year>{so.Nam}</year>");
            sb.AppendLine("        </publication_date>");
            sb.AppendLine("        <journal_volume>");
            sb.AppendLine($"          <volume>{so.Tap}</volume>");
            sb.AppendLine("        </journal_volume>");
            sb.AppendLine($"        <issue>{so.So}</issue>");
            sb.AppendLine("      </journal_issue>");

            // Articles
            foreach (var art in articles)
            {
                sb.AppendLine("      <journal_article publication_type=\"full_text\">");
                sb.AppendLine("        <titles>");
                sb.AppendLine($"          <title>{System.Security.SecurityElement.Escape(art.TieuDe ?? "")}</title>");
                if (!string.IsNullOrWhiteSpace(art.TieuDeTiengAnh))
                {
                    sb.AppendLine($"          <original_language_title>{System.Security.SecurityElement.Escape(art.TieuDeTiengAnh)}</original_language_title>");
                }
                sb.AppendLine("        </titles>");

                // Contributors
                sb.AppendLine("        <contributors>");
                string authorName = string.IsNullOrWhiteSpace(art.TenTacGia) ? "Nhiều tác giả" : art.TenTacGia.Trim();
                var nameParts = authorName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string surname = nameParts.Length > 0 ? nameParts[^1] : authorName;
                string givenName = nameParts.Length > 1 ? string.Join(" ", nameParts.Take(nameParts.Length - 1)) : "";

                sb.AppendLine("          <person_name sequence=\"first\" contributor_role=\"author\">");
                if (!string.IsNullOrWhiteSpace(givenName))
                {
                    sb.AppendLine($"            <given_name>{System.Security.SecurityElement.Escape(givenName)}</given_name>");
                }
                sb.AppendLine($"            <surname>{System.Security.SecurityElement.Escape(surname)}</surname>");
                sb.AppendLine("          </person_name>");
                sb.AppendLine("        </contributors>");

                // Publication Date
                sb.AppendLine("        <publication_date media_type=\"print\">");
                sb.AppendLine($"          <year>{so.Nam}</year>");
                sb.AppendLine("        </publication_date>");

                // Pages
                if (art.TrangBatDau.HasValue && art.TrangKetThuc.HasValue)
                {
                    sb.AppendLine("        <pages>");
                    sb.AppendLine($"          <first_page>{art.TrangBatDau.Value}</first_page>");
                    sb.AppendLine($"          <last_page>{art.TrangKetThuc.Value}</last_page>");
                    sb.AppendLine("        </pages>");
                }

                // DOI Data
                string cleanDoi = art.MaDOI!.Trim();
                sb.AppendLine("        <doi_data>");
                sb.AppendLine($"          <doi>{System.Security.SecurityElement.Escape(cleanDoi)}</doi>");
                sb.AppendLine($"          <resource>https://jst.huit.edu.vn/article/{art.MaBaiBao}</resource>");
                sb.AppendLine("        </doi_data>");

                sb.AppendLine("      </journal_article>");
            }

            sb.AppendLine("    </journal>");
            sb.AppendLine("  </body>");
            sb.AppendLine("</doi_batch>");

            return sb.ToString();
        }
    }
}
