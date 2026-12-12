using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public partial class NguoiDungService
    {
        public static string? LastError { get; set; }
        private static long _saveRoleVersion;
        static NguoiDungService() => AuthService.OnRoleModeChanged += () => System.Threading.Interlocked.Increment(ref _saveRoleVersion);

        public static List<NguoiDung> GetAllUsers(string? keyword = null, string? roleFilter = null, bool requireSuccess = false)
        {
            var query = new List<string>();
            if (!string.IsNullOrWhiteSpace(keyword)) query.Add("keyword=" + Uri.EscapeDataString(keyword.Trim()));
            if (!string.IsNullOrWhiteSpace(roleFilter) && roleFilter != "Tất cả")
                query.Add("role=" + Uri.EscapeDataString(roleFilter));
            string path = "/api/desktop-admin/users" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
            
            var apiList = JournalApiClient.Read<List<NguoiDung>>(path);
            if(apiList==null)
            {
                LastError=JournalApiClient.LastError??"Chưa tải được danh sách tài khoản.";
                if(requireSuccess)throw new InvalidOperationException(LastError);
                return new();
            }
            LastError=null;

            if (!string.IsNullOrWhiteSpace(keyword))
            {
                string kw = keyword.Trim().ToLowerInvariant();
                apiList = apiList.Where(u =>
                    (u.HoTen != null && u.HoTen.ToLowerInvariant().Contains(kw)) ||
                    (u.Email != null && u.Email.ToLowerInvariant().Contains(kw)) ||
                    (u.TenDangNhap != null && u.TenDangNhap.ToLowerInvariant().Contains(kw)) ||
                    (u.DonVi != null && u.DonVi.ToLowerInvariant().Contains(kw)) ||
                    (u.MaORCID != null && u.MaORCID.ToLowerInvariant().Contains(kw))
                ).ToList();
            }

            if (!string.IsNullOrWhiteSpace(roleFilter) && roleFilter != "Tất cả")
            {
                apiList = apiList.Where(u =>
                    u.DanhSachVaiTro != null && u.DanhSachVaiTro.Any(r => r.Equals(roleFilter, StringComparison.OrdinalIgnoreCase))
                ).ToList();
            }

            return apiList;
        }

        public static NguoiDung? GetUserById(int id)
        {
            return GetAllUsers().FirstOrDefault(u => u.MaNguoiDung == id);
        }

        public static List<NguoiDung> GetReviewers(int? maBaiBao = null)
        {
            string url = "/api/desktop-editorial/reviewers" + (maBaiBao.HasValue ? "?maBaiBao=" + maBaiBao.Value : "");
            var apiList = JournalApiClient.Read<List<NguoiDung>>(url);
            return apiList ?? new();
        }

        public static List<VaiTro> GetAllRoles(bool requireSuccess = false)
        {
            var apiList = JournalApiClient.Read<List<VaiTro>>("/api/desktop-admin/roles");
            if(apiList==null && requireSuccess)throw new InvalidOperationException(JournalApiClient.LastError??"Chưa tải được danh sách vai trò.");
            return apiList ?? new();
        }

        public static bool SaveUser(NguoiDung u, List<int> selectedRoleIds, int? maChuyenNganhChinh, out string? error)
            => SaveUser(u, selectedRoleIds, maChuyenNganhChinh, out error, out _);

        internal static bool SaveUser(NguoiDung u, List<int> selectedRoleIds, int? maChuyenNganhChinh, out string? error, out bool outcomeUncertain, int profileVersion = 0)
        {
            error = null;
            LastError = null;
            outcomeUncertain = false;
            long roleVersion = System.Threading.Interlocked.Read(ref _saveRoleVersion);

            if (u == null || u.MaNguoiDung < 0)
            {
                error = "Dữ liệu người dùng không hợp lệ.";
                LastError = error;
                return false;
            }

            // 1. Kiểm tra thẩm quyền quản trị: Chỉ Quản trị viên mới có quyền quản lý tài khoản người dùng
            if (!AuthService.IsActingAsAdmin() || !AuthService.IsLoggedIn)
            {
                error = "Chỉ Quản trị viên được quản lý tài khoản.";
                LastError = error;
                return false;
            }

            // 2. Đồng bộ Họ tên, Họ đệm, Tên
            if (!string.IsNullOrWhiteSpace(u.HoDem) || !string.IsNullOrWhiteSpace(u.Ten))
            {
                u.HoTen = $"{u.HoDem?.Trim()} {u.Ten?.Trim()}".Trim();
            }
            else if (!string.IsNullOrWhiteSpace(u.HoTen))
            {
                string full = u.HoTen.Trim();
                int lastSpace = full.LastIndexOf(' ');
                if (lastSpace > 0)
                {
                    u.HoDem = full.Substring(0, lastSpace).Trim();
                    u.Ten = full.Substring(lastSpace + 1).Trim();
                }
                else
                {
                    u.HoDem = "";
                    u.Ten = full;
                }
            }

            if (string.IsNullOrWhiteSpace(u.Ten) && string.IsNullOrWhiteSpace(u.HoTen))
            {
                error = "Vui lòng nhập họ và tên của người dùng.";
                LastError = error;
                return false;
            }

            long generation=JournalApiClient.CurrentSessionGeneration;
            int? actor=AuthService.CurrentUser?.MaNguoiDung;
            List<VaiTro> validatedRoles;
            try { validatedRoles=GetAllRoles(requireSuccess:true); }
            catch(InvalidOperationException ex){error=LastError=ex.Message;return false;}
            if(validatedRoles.Count==0||selectedRoleIds==null||selectedRoleIds.Count==0
                ||selectedRoleIds.Distinct().Count()!=selectedRoleIds.Count||selectedRoleIds.Any(id=>!validatedRoles.Any(r=>r.MaVaiTro==id)))
            {error=LastError="Chọn ít nhất một vai trò trong danh sách hiện tại.";return false;}

            // 3. Kiểm tra Email hợp lệ
            if (string.IsNullOrWhiteSpace(u.Email) || !u.Email.Contains("@") || !u.Email.Contains("."))
            {
                error = "Email không đúng định dạng. Ví dụ: name@institution.edu.vn.";
                LastError = error;
                return false;
            }
            u.Email = u.Email.Trim().ToLowerInvariant();

            // 4. Đồng bộ và kiểm tra Tên đăng nhập
            if (string.IsNullOrWhiteSpace(u.TenDangNhap))
            {
                u.TenDangNhap = u.Email.Split('@')[0].Trim().ToLowerInvariant();
            }
            else
            {
                u.TenDangNhap = u.TenDangNhap.Trim().ToLowerInvariant();
            }

            if (u.TenDangNhap.Contains(" "))
            {
                error = "Tên đăng nhập chỉ gồm chữ cái, số hoặc dấu gạch nối; không có khoảng trắng.";
                LastError = error;
                return false;
            }

            // 5. Kiểm tra mật khẩu theo chuẩn bảo mật
            if (u.MaNguoiDung == 0)
            {
                if (string.IsNullOrWhiteSpace(u.MatKhau) || u.MatKhau.Length < 8)
                {
                    error = "Mật khẩu khởi tạo cho tài khoản mới phải có tối thiểu 8 ký tự.";
                    LastError = error;
                    return false;
                }
            }
            else
            {
                if (!string.IsNullOrEmpty(u.MatKhau))
                {
                    error=LastError="Không thể đổi mật khẩu qua cập nhật hồ sơ. Hãy dùng chức năng Đổi mật khẩu hoặc Đặt lại mật khẩu.";
                    return false;
                }
                if (!string.IsNullOrWhiteSpace(u.MatKhau) && u.MatKhau.Length < 8)
                {
                    error = "Mật khẩu mới phải có tối thiểu 8 ký tự.";
                    LastError = error;
                    return false;
                }
            }

            // 6. Ràng buộc an toàn Admin: Chống tự khóa tài khoản và tự tước quyền Quản trị
            bool isCurrentActiveAdmin = AuthService.CurrentUser != null &&
                (AuthService.CurrentUser.MaNguoiDung == u.MaNguoiDung ||
                 string.Equals(AuthService.CurrentUser.Email, u.Email, StringComparison.OrdinalIgnoreCase));

            if (isCurrentActiveAdmin)
            {
                if (!u.TrangThai)
                {
                    error = "Bạn không thể tự khóa tài khoản quản trị viên đang đăng nhập của chính mình.";
                    LastError = error;
                    return false;
                }

                if (selectedRoleIds != null && selectedRoleIds.Count > 0)
                {
                    var allRoles = validatedRoles;
                    var adminRoleIds = allRoles?.Where(r => r.TenVaiTro.Contains("Quản trị") || r.TenVaiTro.Equals("QuanTriVien", StringComparison.OrdinalIgnoreCase) || r.TenVaiTro.Equals("Admin", StringComparison.OrdinalIgnoreCase)).Select(r => r.MaVaiTro).ToHashSet() ?? new HashSet<int>();
                    if (adminRoleIds.Count > 0 && !selectedRoleIds.Any(id => adminRoleIds.Contains(id)))
                    {
                        error = "Bạn không thể tự tước vai trò Quản trị viên của chính mình.";
                        LastError = error;
                        return false;
                    }
                }
            }

            // 7. Chuẩn hóa Học vị, Học hàm theo quy chuẩn HĐGSNN
            string hocVi = string.IsNullOrWhiteSpace(u.HocVi) ? "Không" : u.HocVi.Trim();
            string hocHam = string.IsNullOrWhiteSpace(u.HocHam) ? "Không" : u.HocHam.Trim();
            string gioiTinh = string.IsNullOrWhiteSpace(u.GioiTinh) ? "Nam" : u.GioiTinh.Trim();
            string ngonNgu = string.IsNullOrWhiteSpace(u.NgonNgu) ? "Tiếng Việt" : u.NgonNgu.Trim();
            string quocGia = string.IsNullOrWhiteSpace(u.QuocGia) ? "Vietnam" : u.QuocGia.Trim();

            if ((hocHam == "Phó giáo sư" || hocHam == "Giáo sư") &&
                (hocVi == "Không" || hocVi == "Cử nhân" || hocVi == "Kỹ sư" || hocVi == "Thạc sĩ"))
            {
                hocVi = "Tiến sĩ";
            }
            u.HocVi = hocVi;
            u.HocHam = hocHam;
            u.GioiTinh = gioiTinh;
            u.NgonNgu = ngonNgu;
            u.QuocGia = quocGia;

            // 8. Định danh quốc tế ORCID (16 ký tự: 0000-0000-0000-0000)
            if (profileVersion != 2 && !string.IsNullOrWhiteSpace(u.MaORCID))
            {
                string rawOrcid = u.MaORCID.Trim();
                string cleanedOrcid = rawOrcid;
                if (cleanedOrcid.StartsWith("https://orcid.org/", StringComparison.OrdinalIgnoreCase))
                    cleanedOrcid = cleanedOrcid.Substring("https://orcid.org/".Length).Trim();
                else if (cleanedOrcid.StartsWith("http://orcid.org/", StringComparison.OrdinalIgnoreCase))
                    cleanedOrcid = cleanedOrcid.Substring("http://orcid.org/".Length).Trim();
                else if (cleanedOrcid.StartsWith("orcid.org/", StringComparison.OrdinalIgnoreCase))
                    cleanedOrcid = cleanedOrcid.Substring("orcid.org/".Length).Trim();

                if (!System.Text.RegularExpressions.Regex.IsMatch(cleanedOrcid, @"^\d{4}-\d{4}-\d{4}-\d{3}[\dX]$", System.Text.RegularExpressions.RegexOptions.IgnoreCase))
                {
                    error = "ORCID phải có dạng 0000-0000-0000-0000.";
                    LastError = error;
                    return false;
                }
                u.MaORCID = cleanedOrcid.ToUpperInvariant();
            }

            // 9. Ràng buộc cấp quyền Phản biện viên: Bắt buộc chọn Chuyên môn/Lĩnh vực nghiên cứu chính
            var rolesList = validatedRoles;
            var reviewerRoleIds = rolesList?.Where(r => r.TenVaiTro.Contains("phản biện", StringComparison.OrdinalIgnoreCase) || r.TenVaiTro.Equals("PhanBien", StringComparison.OrdinalIgnoreCase) || r.TenVaiTro.Equals("Reviewer", StringComparison.OrdinalIgnoreCase)).Select(r => r.MaVaiTro).ToHashSet() ?? new HashSet<int>();
            bool hasReviewerRole = selectedRoleIds != null && selectedRoleIds.Any(id => reviewerRoleIds.Contains(id));
            if (profileVersion == 2)
            {
                try
                {
                    var contract = GetProfileContract();
                    if (contract.Version != 2) throw new InvalidOperationException("Hệ thống chưa hỗ trợ lưu đủ thông tin hồ sơ. Hãy tải lại.");
                    if (maChuyenNganhChinh.HasValue && !contract.ChuyenNganhs.Any(c => c.MaChuyenNganh == maChuyenNganhChinh))
                        throw new InvalidOperationException("Chuyên ngành đã chọn không còn trong danh mục.");
                    if (hasReviewerRole && !maChuyenNganhChinh.HasValue) throw new InvalidOperationException("Chọn chuyên ngành chính cho tài khoản Phản biện.");
                }
                catch (InvalidOperationException ex) { error = LastError = ex.Message; return false; }
            }
            if (hasReviewerRole && profileVersion != 2)
            {
                NguoiDung? existing;
                try { existing = u.MaNguoiDung > 0 ? GetAllUsers(requireSuccess: true).SingleOrDefault(x => x.MaNguoiDung == u.MaNguoiDung) : null; }
                catch (InvalidOperationException ex) { error = LastError = ex.Message; return false; }
                bool keepsReviewer = existing != null && existing.DanhSachVaiTro.Any(name => rolesList!.Any(r => reviewerRoleIds.Contains(r.MaVaiTro) && r.TenVaiTro == name));
                if (!keepsReviewer)
                {
                    error = LastError = "Chưa thể cấp vai trò Phản biện vì chưa hỗ trợ gán chuyên ngành tại đây.";
                    return false;
                }
            }

            var effectiveRoleIds=new List<int>(selectedRoleIds!);
            if(!AuthService.IsActingAsAdmin()||!AuthService.IsLoggedIn||generation!=JournalApiClient.CurrentSessionGeneration||actor!=AuthService.CurrentUser?.MaNguoiDung||roleVersion!=System.Threading.Interlocked.Read(ref _saveRoleVersion))
            {error=LastError="Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy tải lại tài khoản.";return false;}

            int targetId = u.MaNguoiDung;
            var result = JournalApiClient.PostCommandAsync("/api/desktop-admin/users/save", new
            {
                maNguoiDung = u.MaNguoiDung,
                tenDangNhap = u.TenDangNhap,
                hoTen = u.HoTen,
                email = u.Email,
                matKhauMoi = !string.IsNullOrWhiteSpace(u.MatKhau) ? u.MatKhau : null,
                soDienThoai = u.SoDienThoai,
                donVi = u.DonVi,
                hocVi = u.HocVi,
                extendedProfile = profileVersion == 2 ? new {
                    version = 2, hoDem = u.HoDem, ten = u.Ten, hocHam = u.HocHam, gioiTinh = u.GioiTinh,
                    ngonNgu = u.NgonNgu, quocGia = u.QuocGia, diaChi = u.DiaChi,
                    soTaiKhoan = u.SoTaiKhoan, chuTaiKhoan = u.ChuTaiKhoan, nganHang = u.NganHang,
                    maChuyenNganhChinh
                } : null,
                maORCID = u.MaORCID,
                trangThai = u.TrangThai,
                vaiTroIds = effectiveRoleIds
            }).GetAwaiter().GetResult();

            if(!AuthService.IsActingAsAdmin()||!AuthService.IsLoggedIn||generation!=JournalApiClient.CurrentSessionGeneration||actor!=AuthService.CurrentUser?.MaNguoiDung||roleVersion!=System.Threading.Interlocked.Read(ref _saveRoleVersion))
            {
                outcomeUncertain = true;
                error = LastError = "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi sau khi gửi yêu cầu. Kiểm tra lại danh sách tài khoản trước khi lưu tiếp.";
                return false;
            }
            if (result.Value is System.Text.Json.JsonElement json
                && json.TryGetProperty("success", out var success) && success.ValueKind == System.Text.Json.JsonValueKind.True
                && json.TryGetProperty("maNguoiDung", out var id) && id.ValueKind == System.Text.Json.JsonValueKind.Number && id.TryGetInt32(out int savedId)
                && savedId > 0 && (targetId == 0 || savedId == targetId))
            {
                if (profileVersion == 2)
                {
                    try
                    {
                        if (!json.TryGetProperty("profile", out var savedJson) || !CompleteProfile(savedJson)) throw new InvalidOperationException();
                        var saved = savedJson.Deserialize<NguoiDung>(ProfileJsonOptions);
                        var readBack = ReadCompleteProfile(savedId);
                        var roleNames = validatedRoles.Where(r => effectiveRoleIds.Contains(r.MaVaiTro)).Select(r => r.TenVaiTro).ToArray();
                        if (saved == null || saved.MaNguoiDung != savedId
                            || !ProfileMatches(u, saved, maChuyenNganhChinh, roleNames)
                            || !ProfileMatches(u, readBack, maChuyenNganhChinh, roleNames)
                            || !saved.DanhSachChuyenNganh.Order().SequenceEqual(readBack.DanhSachChuyenNganh.Order())
                            || !AuthService.IsActingAsAdmin() || !AuthService.IsLoggedIn || generation != JournalApiClient.CurrentSessionGeneration
                            || actor != AuthService.CurrentUser?.MaNguoiDung || roleVersion != System.Threading.Interlocked.Read(ref _saveRoleVersion)) throw new InvalidOperationException();
                        u.DanhSachChuyenNganh = new(readBack.DanhSachChuyenNganh);
                        u.MaChuyenNganhChinh = readBack.MaChuyenNganhChinh;
                    }
                    catch
                    {
                        outcomeUncertain = true;
                        error = LastError = "Chưa đọc lại được đầy đủ thông tin đã lưu. Đóng hộp này và kiểm tra tài khoản trước khi thực hiện lại.";
                        return false;
                    }
                }
                u.MaNguoiDung = savedId;
                return true;
            }

            outcomeUncertain = result.OutcomeUncertain || result.Value != null;
            error = outcomeUncertain
                ? "Chưa xác nhận được tài khoản đã lưu. Đóng hộp này và kiểm tra danh sách tài khoản trước khi thực hiện lại."
                : result.Error ?? "Không thể lưu thông tin người dùng.";
            LastError = error;
            return false;
        }

        public static bool SaveUser(NguoiDung u, List<int> selectedRoleIds, int? maChuyenNganhChinh = null)
        {
            return SaveUser(u, selectedRoleIds, maChuyenNganhChinh, out _);
        }

        public static bool SaveUser(NguoiDung u, List<int> selectedRoleIds, out string? error)
        {
            return SaveUser(u, selectedRoleIds, maChuyenNganhChinh: null, out error);
        }

        public static bool ToggleUserStatus(int maNguoiDung, bool newStatus, out string? error)
        {
            error = null;
            if (!AuthService.IsActingAsAdmin() || !AuthService.IsLoggedIn)
            {
                error = "Chỉ Quản trị viên được khóa hoặc mở tài khoản.";
                LastError = error;
                return false;
            }

            long generation=JournalApiClient.CurrentSessionGeneration;int? actor=AuthService.CurrentUser?.MaNguoiDung;
            List<NguoiDung> source;
            try{source=GetAllUsers(requireSuccess:true);}catch(InvalidOperationException ex){error=LastError=ex.Message;return false;}
            if(!AuthService.IsActingAsAdmin()||!AuthService.IsLoggedIn||generation!=JournalApiClient.CurrentSessionGeneration||actor!=AuthService.CurrentUser?.MaNguoiDung)
            {error=LastError="Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy tải lại tài khoản.";return false;}
            var target=source.SingleOrDefault(u=>u.MaNguoiDung==maNguoiDung);
            if(target==null){error=LastError="Tài khoản không còn trong danh sách hiện tại. Hãy mở lại danh sách.";return false;}

            if (AuthService.CurrentUser != null && (AuthService.CurrentUser.MaNguoiDung == maNguoiDung || (AuthService.CurrentUser.Email != null && string.Equals(AuthService.CurrentUser.Email, target.Email, StringComparison.OrdinalIgnoreCase))) && !newStatus)
            {
                error = "Bạn không thể tự khóa tài khoản quản trị viên đang đăng nhập của chính mình.";
                LastError = error;
                return false;
            }

            var res = JournalApiClient.Post($"/api/desktop-admin/users/{maNguoiDung}/status", new { trangThai = newStatus });
            if (res != null) return true;
            error = JournalApiClient.LastError ?? "Không thể cập nhật trạng thái tài khoản.";
            LastError = error;
            return false;
        }

        public static bool ToggleUserStatus(int maNguoiDung, bool newStatus)
        {
            return ToggleUserStatus(maNguoiDung, newStatus, out _);
        }

        public static bool DeleteUser(int maNguoiDung, out string message, out bool isSoftDeleted)
            => DeleteUser(maNguoiDung, new SelfProfilePin(), out message, out isSoftDeleted);

        internal static bool DeleteUser(int maNguoiDung, SelfProfilePin confirmation, out string message, out bool isSoftDeleted)
        {
            isSoftDeleted = false;
            message = "";

            if (!confirmation.IsCurrent || !AuthService.IsActingAsAdmin() || !AuthService.IsLoggedIn)
            {
                message = "Chỉ Quản trị viên được xóa hoặc vô hiệu hóa tài khoản.";
                LastError = message;
                return false;
            }

            long generation=JournalApiClient.CurrentSessionGeneration;int? actor=AuthService.CurrentUser?.MaNguoiDung;
            List<NguoiDung> source;
            try{source=GetAllUsers(requireSuccess:true);}catch(InvalidOperationException ex){message=LastError=ex.Message;return false;}
            if(!confirmation.IsCurrent||!AuthService.IsActingAsAdmin()||!AuthService.IsLoggedIn||generation!=JournalApiClient.CurrentSessionGeneration||actor!=AuthService.CurrentUser?.MaNguoiDung)
            {message=LastError="Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy tải lại tài khoản.";return false;}
            var target=source.SingleOrDefault(u=>u.MaNguoiDung==maNguoiDung);
            if(target==null){message=LastError="Tài khoản không còn trong danh sách hiện tại. Hãy mở lại danh sách.";return false;}

            if (AuthService.CurrentUser != null && (AuthService.CurrentUser.MaNguoiDung == maNguoiDung || (AuthService.CurrentUser.Email != null && string.Equals(AuthService.CurrentUser.Email, target.Email, StringComparison.OrdinalIgnoreCase))))
            {
                message = "Bạn không thể xóa hoặc vô hiệu hóa tài khoản đang dùng.";
                LastError = message;
                return false;
            }

            var response = JournalApiClient.PostCommandPinnedAsync($"/api/desktop-admin/users/{maNguoiDung}/delete", new { }, confirmation.Generation).GetAwaiter().GetResult();
            var result = response.Value;
            if (result is JsonElement receipt && receipt.TryGetProperty("deleted", out var deleted) && deleted.ValueKind == JsonValueKind.True &&
                receipt.TryGetProperty("maNguoiDung", out var removedId) && removedId.TryGetInt32(out int confirmedId) && confirmedId == maNguoiDung)
            {
                message = result is System.Text.Json.JsonElement json
                    ? JournalApiClient.ReadMessage(json) ?? "Đã xóa tài khoản thành công."
                    : "Đã xóa tài khoản thành công.";
                return true;
            }

            message = response.Error ?? "Chưa xác nhận được kết quả xóa tài khoản. Hãy tải lại danh sách để kiểm tra trước khi thử lại.";
            LastError = message;
            return false;
        }

        public static bool UploadAvatar(string filePath, out string? avatarUrl, out string? error)
        {
            var result = ChangeSelfAvatarAsync(new SelfProfilePin(), filePath, false).GetAwaiter().GetResult();
            avatarUrl = result.User?.AnhDaiDien; error = result.Error; return result.Success;
        }
        public static bool DeleteAvatar(out string? error)
        {
            var result = ChangeSelfAvatarAsync(new SelfProfilePin(), null, true).GetAwaiter().GetResult();
            error = result.Error; return result.Success;
        }
        public static bool UpdateProfile(NguoiDung u, out string? error)
        {
            var pin = new SelfProfilePin();
            var result = SaveSelfProfileAsync(pin, u).GetAwaiter().GetResult();
            error = result.Error;
            if (result.Success && result.User != null && pin.IsCurrent) AuthService.RefreshCurrentUser(result.User);
            return result.Success && pin.IsCurrent;
        }
    }
}
