using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public class ChuyenNganhService
    {
        public static string NormalizeName(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return string.Empty;
            var parts = raw.Trim().Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            return string.Join(" ", parts);
        }

        public static List<ChuyenNganh> GetAllChuyenNganh(bool requireSuccess = false)
        {
            var apiList = JournalApiClient.Read<List<ChuyenNganh>>("/api/desktop-editorial/categories");
            if (apiList != null) return apiList;
            if (requireSuccess) throw new InvalidOperationException(JournalApiClient.LastError ?? "Chưa tải được danh mục chuyên ngành.");
            return new();
        }

        public static bool SaveChuyenNganh(ChuyenNganh cn, out string? error)
        {
            error = null;
            if (cn == null)
            {
                error = "Dữ liệu chuyên ngành không hợp lệ.";
                return false;
            }

            // 1. Kiểm tra thẩm quyền: Chỉ Tổng biên tập trong vai trò EIC mới có quyền thêm/sửa chuyên ngành
            if (!AuthService.IsActingAsEIC())
            {
                error = "Chỉ Tổng biên tập được thêm hoặc sửa chuyên ngành.";
                return false;
            }

            // 2. Chuẩn hóa tên chuyên ngành và kiểm tra không rỗng
            string normalizedName = NormalizeName(cn.TenChuyenNganh);
            if (string.IsNullOrWhiteSpace(normalizedName))
            {
                error = "Tên chuyên ngành không được để trống.";
                return false;
            }
            cn.TenChuyenNganh = normalizedName;
            cn.MoTa = string.IsNullOrWhiteSpace(cn.MoTa) ? null : cn.MoTa.Trim();
            if (cn.MaChuyenNganh < 0 || normalizedName.Length > 255 || cn.MoTa?.Length > 500)
            {
                error = "Tên chuyên ngành tối đa 255 ký tự, mô tả tối đa 500 ký tự.";
                return false;
            }

            // 3. Kiểm tra trùng tên chuyên ngành (không phân biệt hoa thường sau khi chuẩn hóa khoảng trắng)
            long generation = JournalApiClient.CurrentSessionGeneration;
            int? actor = AuthService.CurrentUser?.MaNguoiDung;
            List<ChuyenNganh> existingList;
            try { existingList = GetAllChuyenNganh(requireSuccess: true); }
            catch (InvalidOperationException ex) { error = ex.Message; return false; }
            if (!AuthService.IsActingAsEIC() || generation != JournalApiClient.CurrentSessionGeneration || actor != AuthService.CurrentUser?.MaNguoiDung)
            { error = "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy tải lại danh mục."; return false; }
            if (cn.MaChuyenNganh > 0 && !existingList.Any(c => c.MaChuyenNganh == cn.MaChuyenNganh))
            { error = "Chuyên ngành không còn trong danh sách hiện tại. Hãy mở lại danh sách."; return false; }
            if (existingList != null)
            {
                bool isDuplicate = existingList.Any(c =>
                    c.MaChuyenNganh != cn.MaChuyenNganh &&
                    string.Equals(NormalizeName(c.TenChuyenNganh), normalizedName, StringComparison.OrdinalIgnoreCase));
                if (isDuplicate)
                {
                    error = $"Tên chuyên ngành \"{normalizedName}\" đã tồn tại trong hệ thống. Vui lòng chọn tên khác.";
                    return false;
                }
            }

            // 4. Sửa thông tin không làm thay đổi ID chuyên ngành: cn.MaChuyenNganh được giữ nguyên
            int originalId = cn.MaChuyenNganh;

            var result = JournalApiClient.Post("/api/desktop-editorial/categories/save", new
            {
                maChuyenNganh = originalId,
                tenChuyenNganh = cn.TenChuyenNganh,
                moTa = cn.MoTa
            });

            if (result != null)
            {
                if (originalId == 0 && result is { } json && json.TryGetProperty("maChuyenNganh", out var id))
                {
                    cn.MaChuyenNganh = id.GetInt32();
                }
                else
                {
                    cn.MaChuyenNganh = originalId;
                }
                return true;
            }

            error = JournalApiClient.LastError ?? "Không thể lưu thông tin chuyên ngành.";
            return false;
        }

        public static bool DeleteChuyenNganh(int maChuyenNganh, out string? error)
        {
            error = null;
            if (maChuyenNganh <= 0)
            {
                error = "Mã chuyên ngành không hợp lệ.";
                return false;
            }

            // 1. Kiểm tra thẩm quyền: Chỉ Tổng biên tập trong vai trò EIC mới có quyền xóa chuyên ngành
            if (!AuthService.IsActingAsEIC())
            {
                error = "Chỉ Tổng biên tập được xóa chuyên ngành.";
                return false;
            }

            // 2. Không xóa chuyên ngành đang được bài báo hoặc dữ liệu khác tham chiếu
            long generation = JournalApiClient.CurrentSessionGeneration;
            int? actor = AuthService.CurrentUser?.MaNguoiDung;
            List<ChuyenNganh> existingList;
            try { existingList = GetAllChuyenNganh(requireSuccess: true); }
            catch (InvalidOperationException ex) { error = ex.Message; return false; }
            if (!AuthService.IsActingAsEIC() || generation != JournalApiClient.CurrentSessionGeneration || actor != AuthService.CurrentUser?.MaNguoiDung)
            { error = "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy tải lại danh mục."; return false; }
            var target = existingList.FirstOrDefault(c => c.MaChuyenNganh == maChuyenNganh);
            if (target == null)
            {
                error = "Không tìm thấy chuyên ngành yêu cầu xóa.";
                return false;
            }
            if (target.SoBaiBao > 0)
            {
                error = $"Không thể xóa: Chuyên ngành \"{target.TenChuyenNganh}\" hiện đang có {target.SoBaiBao} bài báo liên kết trong hệ thống.";
                return false;
            }

            var result = JournalApiClient.Post($"/api/desktop-editorial/categories/{maChuyenNganh}/delete", new { });
            if (result != null) return true;
            error = JournalApiClient.LastError ?? "Không thể xóa chuyên ngành.";
            return false;
        }
    }
}
