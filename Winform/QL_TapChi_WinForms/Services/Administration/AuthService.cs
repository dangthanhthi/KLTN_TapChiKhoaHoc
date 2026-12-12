using System;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public static class AuthService
    {
        public static NguoiDung? CurrentUser { get; private set; }
        public static string? LastError { get; private set; }
        private static string _activeRoleMode = "Editor";
        public static event Action? OnRoleModeChanged;

        public static string ActiveRoleMode
        {
            get => _activeRoleMode;
            set
            {
                if (_activeRoleMode != value)
                {
                    _activeRoleMode = value;
                    OnRoleModeChanged?.Invoke();
                }
            }
        }
        public static void SwitchRole(string role) => ActiveRoleMode = role;
        public static bool IsLoggedIn => CurrentUser != null && !string.IsNullOrWhiteSpace(JournalApiClient.Token);

        public static bool Login(string account, string password)
        {
            Logout();
            LastError = null;

            if (string.IsNullOrWhiteSpace(account) || string.IsNullOrWhiteSpace(password))
            {
                LastError = "Vui lòng nhập đầy đủ tên đăng nhập/email và mật khẩu.";
                return false;
            }

            try
            {
                var result = JournalApiClient.Post("/api/auth/login",
                    new { usernameOrEmail = account.Trim(), password }, requireToken: false);

                if (result is JsonElement json)
                {
                    if (json.TryGetProperty("success", out var success) && success.GetBoolean() &&
                        json.TryGetProperty("token", out var token) && token.ValueKind == JsonValueKind.String &&
                        json.TryGetProperty("user", out var profile) && profile.ValueKind == JsonValueKind.Object)
                    {
                        var roles = new List<string>();
                        if (profile.TryGetProperty("vaiTros", out var roleValues) && roleValues.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var role in roleValues.EnumerateArray())
                            {
                                if (role.ValueKind == JsonValueKind.String && role.GetString() is string name)
                                    roles.Add(name);
                            }
                        }

                        var user = new NguoiDung
                        {
                            MaNguoiDung = profile.GetProperty("maNguoiDung").GetInt32(),
                            HoTen = profile.GetProperty("hoTen").GetString() ?? "",
                            Email = profile.GetProperty("email").GetString() ?? "",
                            TenDangNhap = profile.TryGetProperty("tenDangNhap", out var un) ? un.GetString() : null,
                            HoDem = profile.TryGetProperty("hoDem", out var hd) ? hd.GetString() : null,
                            Ten = profile.TryGetProperty("ten", out var t) ? t.GetString() : null,
                            HocVi = profile.TryGetProperty("hocVi", out var degree) ? degree.GetString() : null,
                            HocHam = profile.TryGetProperty("hocHam", out var rank) ? rank.GetString() : null,
                            DonVi = profile.TryGetProperty("donVi", out var institution) ? institution.GetString() : null,
                            SoDienThoai = profile.TryGetProperty("soDienThoai", out var phone) ? phone.GetString() : null,
                            GioiTinh = profile.TryGetProperty("gioiTinh", out var gender) ? gender.GetString() : null,
                            NgonNgu = profile.TryGetProperty("ngonNgu", out var lang) ? lang.GetString() : null,
                            QuocGia = profile.TryGetProperty("quocGia", out var country) ? country.GetString() : null,
                            DiaChi = profile.TryGetProperty("diaChi", out var addr) ? addr.GetString() : null,
                            SoTaiKhoan = profile.TryGetProperty("soTaiKhoan", out var stk) ? stk.GetString() : null,
                            ChuTaiKhoan = profile.TryGetProperty("chuTaiKhoan", out var ctk) ? ctk.GetString() : null,
                            NganHang = profile.TryGetProperty("nganHang", out var bank) ? bank.GetString() : null,
                            MaORCID = profile.TryGetProperty("maORCID", out var orcid) ? orcid.GetString() : null,
                            AnhDaiDien = profile.TryGetProperty("anhDaiDien", out var avatar) ? avatar.GetString() : null,
                            DanhSachVaiTro = roles
                        };

                        if (user.MaNguoiDung <= 0 || string.IsNullOrWhiteSpace(token.GetString())
                            || string.IsNullOrWhiteSpace(user.HoTen) || string.IsNullOrWhiteSpace(user.Email))
                        {
                            LastError = "Hệ thống chưa phản hồi đủ thông tin đăng nhập. Vui lòng thử lại.";
                            return false;
                        }
                        if (!ValidateInternalAccess(user))
                        {
                            return false;
                        }

                        CurrentUser = user;
                        JournalApiClient.Token = token.GetString();
                        LastError = null;
                        if (IsEditorInChief()) ActiveRoleMode = "EIC";
                        else if (IsEditor()) ActiveRoleMode = "Editor";
                        else if (IsAdmin()) ActiveRoleMode = "Admin";
                        return true;
                    }
                    else
                    {
                        LastError = JournalApiClient.ReadMessage(json) ?? "Tài khoản hoặc mật khẩu không chính xác.";
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                LastError = $"Lỗi kết nối đến hệ thống xác thực: {ex.Message}";
                return false;
            }

            LastError ??= JournalApiClient.LastError ?? "Tên đăng nhập hoặc mật khẩu không chính xác.";
            return false;
        }

        private static bool ValidateInternalAccess(NguoiDung user)
        {
            bool isEIC = user.DanhSachVaiTro.Exists(r =>
                r.Contains("Tổng biên tập", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("EIC", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("TongBienTap", StringComparison.OrdinalIgnoreCase));

            bool isEditor = user.DanhSachVaiTro.Exists(r =>
                r.Contains("Ban biên tập", StringComparison.OrdinalIgnoreCase) ||
                r.Contains("Biên tập viên", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("Editor", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("BanBienTap", StringComparison.OrdinalIgnoreCase));

            bool isAdmin = user.DanhSachVaiTro.Exists(r =>
                r.Contains("Quản trị", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("Admin", StringComparison.OrdinalIgnoreCase) ||
                r.Equals("QuanTriVien", StringComparison.OrdinalIgnoreCase));

            if (!isEIC && !isEditor && !isAdmin)
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                string roleDisplay = isEn ? LanguageService.TranslateRole(user.VaiTroHienThi) : user.VaiTroHienThi;
                LastError = isEn
                    ? $"Account \"{user.HoTen}\" only has the role [{roleDisplay}].\n\n" +
                      "Desktop WinForms application is restricted to Editorial Board and Administration:\n" +
                      "• Editor-in-Chief (Academic decisions & publication approval)\n" +
                      "• Section Editors / Editorial Secretariat (Peer review & manuscript editing)\n" +
                      "• System Administrator (Technical infrastructure & security)\n\n" +
                      "Authors and Peer Reviewers please sign in to the online Journal Web Portal to submit manuscripts or complete evaluations."
                    : $"Tài khoản \"{user.HoTen}\" chỉ có vai trò [{user.VaiTroHienThi}].\n\n" +
                      "Ứng dụng này dành cho nhân viên tạp chí:\n" +
                      "• Tổng biên tập (Duyệt bài và xuất bản)\n" +
                      "• Biên tập viên / Ban biên tập (Quy trình thẩm định & biên tập bản thảo)\n" +
                      "• Quản trị hệ thống (Tài khoản và dữ liệu)\n\n" +
                      "Tác giả và người phản biện đăng nhập website tạp chí để nộp bài hoặc gửi đánh giá.";
                CurrentUser = null;
                JournalApiClient.Token = null;
                return false;
            }

            return true;
        }

        public static void Logout()
        {
            CurrentUser = null;
            JournalApiClient.Token = null;
            LastError = null;
            // Logout invalidates open dossiers even when the selected mode was already Editor.
            _activeRoleMode = "Editor";
            NotificationService.ClearCache();
            OnRoleModeChanged?.Invoke();
        }

        public static void SetCurrentUserForTesting(NguoiDung? user)
        {
            CurrentUser = user;
        }

        public static void RefreshCurrentUser(NguoiDung u)
        {
            if (u == null) return;
            if (IsLoggedIn && CurrentUser?.MaNguoiDung == u.MaNguoiDung)
            {
                CurrentUser.HoDem = u.HoDem;
                CurrentUser.Ten = u.Ten;
                CurrentUser.HoTen = u.HoTen;
                CurrentUser.SoDienThoai = u.SoDienThoai;
                CurrentUser.DonVi = u.DonVi;
                CurrentUser.HocVi = u.HocVi;
                CurrentUser.HocHam = u.HocHam;
                CurrentUser.GioiTinh = u.GioiTinh;
                CurrentUser.NgonNgu = u.NgonNgu;
                CurrentUser.QuocGia = u.QuocGia;
                CurrentUser.DiaChi = u.DiaChi;
                CurrentUser.SoTaiKhoan = u.SoTaiKhoan;
                CurrentUser.ChuTaiKhoan = u.ChuTaiKhoan;
                CurrentUser.NganHang = u.NganHang;
                CurrentUser.MaORCID = u.MaORCID;
                CurrentUser.AnhDaiDien = u.AnhDaiDien;
            }
        }

        public static bool HasRole(string roleName)
        {
            if (CurrentUser == null) return false;
            return CurrentUser.DanhSachVaiTro.Exists(r => r.Equals(roleName, StringComparison.OrdinalIgnoreCase));
        }

        public static bool IsAdminOrEditor()
        {
            return HasRole("Quản trị hệ thống") || HasRole("Ban biên tập") || HasRole("Tổng biên tập");
        }

        public static bool IsEditorInChief()
        {
            return HasRole("Tổng biên tập") || HasRole("EIC") || HasRole("TongBienTap");
        }

        public static bool IsEditor()
        {
            return HasRole("Ban biên tập") || HasRole("Biên tập viên") || HasRole("Editor") || HasRole("BanBienTap");
        }

        public static bool IsAdmin()
        {
            return HasRole("Quản trị hệ thống") || HasRole("Quản trị viên") || HasRole("Admin") || HasRole("QuanTriVien");
        }

        public static JournalWorkRole CurrentWorkRole => WorkRolePolicy.Resolve(
            IsLoggedIn, ActiveRoleMode, IsEditor(), IsEditorInChief(), IsAdmin());

        public static bool CanUseEditorialWorkspace() => WorkRolePolicy.CanManageEditorial(CurrentWorkRole);
        public static bool CanManageAcademicWorkflow() => WorkRolePolicy.CanManageEditorial(CurrentWorkRole);

        public static List<string> GetAvailableWorkRoleKeys()
        {
            var list = new List<string>();
            if (CurrentUser == null) return list;
            if (IsEditor()) list.Add("Editor");
            if (IsEditorInChief()) list.Add("EIC");
            if (IsAdmin()) list.Add("Admin");
            return list;
        }

        public static Func<string>? CurrentLanguageProvider { get; set; }

        public static string GetRoleDisplayName(string roleKey, string? lang = null)
        {
            string currentLang = lang ?? CurrentLanguageProvider?.Invoke() ?? "vi";
            bool isEn = currentLang == "en";
            return roleKey switch
            {
                "EIC" => isEn ? "Editor-in-Chief" : "Tổng biên tập",
                "Admin" => isEn ? "System Administrator" : "Quản trị hệ thống",
                _ => isEn ? "Editor" : "Biên tập viên"
            };
        }

        public static bool CanSwitchToRole(string targetRole)
        {
            return GetAvailableWorkRoleKeys().Contains(targetRole);
        }

        public static bool IsActingAsEIC()
        {
            return IsLoggedIn && ActiveRoleMode == "EIC" && IsEditorInChief();
        }

        public static bool IsActingAsAdmin()
        {
            return IsLoggedIn && ActiveRoleMode == "Admin" && IsAdmin();
        }

        public static bool IsActingAsEditor()
        {
            return IsLoggedIn && ActiveRoleMode == "Editor" && IsEditor();
        }

        public static bool IsActingAsEICOrAdmin()
        {
            if (ActiveRoleMode == "Editor") return false;
            if (ActiveRoleMode == "EIC") return IsEditorInChief();
            if (ActiveRoleMode == "Admin") return IsAdmin();
            return false;
        }

        public static bool DoiMatKhau(int maNguoiDung, string matKhauCu, string matKhauMoi, out string? error)
        {
            error = null;
            if (CurrentUser?.MaNguoiDung != maNguoiDung || !IsLoggedIn)
            {
                error = "Chỉ có thể đổi mật khẩu của tài khoản hiện đang đăng nhập.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(JournalApiClient.Token))
            {
                error = "Bạn đã hết thời gian đăng nhập. Vui lòng đăng nhập lại.";
                return false;
            }

            var result = ChangeOwnPasswordAsync(new NguoiDungService.SelfProfilePin(), matKhauCu, matKhauMoi).GetAwaiter().GetResult();
            error = result.Error;
            return result.Success;
        }

        internal static async Task<(bool Success, string? Error, bool Uncertain)> ChangeOwnPasswordAsync(NguoiDungService.SelfProfilePin pin, string currentPassword, string newPassword)
        {
            if (!pin.IsCurrent) return (false, "Thông tin đăng nhập đã thay đổi. Đóng hộp này và mở lại.", false);
            if (currentPassword.Length == 0 || newPassword.Length < 8 || System.Text.Encoding.UTF8.GetByteCount(newPassword) > 72 || currentPassword == newPassword)
                return (false, "Kiểm tra mật khẩu hiện tại và mật khẩu mới (ít nhất 8 ký tự, tối đa 72 byte).", false);
            var result = await JournalApiClient.PostCommandAsync("/api/auth/change-password", new { currentPassword, newPassword }).ConfigureAwait(false);
            if (!pin.IsCurrent) return (false, "Thông tin đăng nhập đã thay đổi sau khi gửi. Đăng nhập lại để kiểm tra kết quả.", true);
            if (result.Value is not JsonElement json) return (false, result.Error ?? "Chưa đổi được mật khẩu.", result.OutcomeUncertain);
            if (json.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.True
                && (!json.TryGetProperty("maNguoiDung", out var id) || id.ValueKind == JsonValueKind.Number && id.TryGetInt32(out int actual) && actual == pin.Id)
                && (!json.TryGetProperty("sessionsRevoked", out var revoked) || revoked.ValueKind == JsonValueKind.True)) return (true, null, false);
            return (false, "Chưa xác nhận được kết quả đổi mật khẩu. Đóng hộp này và đăng nhập lại trước khi thử tiếp.", true);
        }

        public static bool DatLaiMatKhau(int maNguoiDung, string matKhauMacDinh, out string? error)
        {
            error = null;
            if (!IsActingAsAdmin() || !IsLoggedIn)
            {
                error = "Chỉ Quản trị viên hệ thống mới có quyền đặt lại mật khẩu cho người dùng.";
                return false;
            }

            error = LanguageService.CurrentLanguage=="en"
                ? "Open Reset password for the selected account."
                : "Mở Đặt lại mật khẩu của tài khoản cần xử lý.";
            return false;
        }

        internal static JsonElement? ReadPasswordResetContext(int userId, out string? error)
        {
            error = null;
            if (!IsActingAsAdmin() || !IsLoggedIn || userId <= 0 || userId == CurrentUser?.MaNguoiDung)
            { error = userId == CurrentUser?.MaNguoiDung ? "Đổi mật khẩu của bạn trong Hồ sơ cá nhân." : "Chỉ Quản trị viên được đặt lại mật khẩu tài khoản."; return null; }
            long generation = JournalApiClient.CurrentSessionGeneration;
            int? actor = CurrentUser?.MaNguoiDung;
            var result = JournalApiClient.Get($"/api/desktop-admin/users/{userId}/password-reset");
            if (generation != JournalApiClient.CurrentSessionGeneration || actor != CurrentUser?.MaNguoiDung || !IsActingAsAdmin())
            { error = "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ tài khoản."; return null; }
            if (result is not JsonElement json || !json.TryGetProperty("maNguoiDung", out var id) || !id.TryGetInt32(out int actual) || actual != userId
                || !json.TryGetProperty("revision", out var revision) || revision.ValueKind != JsonValueKind.String || revision.GetString()?.Length != 64)
            { error = JournalApiClient.LastError ?? "Chưa tải được thông tin đặt lại mật khẩu."; return null; }
            return json;
        }

        internal static async Task<(bool Success, string? Error, bool Uncertain)> ResetUserPasswordAsync(
            int userId, string revision, string administratorPassword, string newPassword, long generation, int actorId)
            => await ResetUserPasswordAsync(userId,revision,newPassword,generation,actorId);

        internal static async Task<(bool Success, string? Error, bool Uncertain)> ResetUserPasswordAsync(
            int userId, string revision, string newPassword, long generation, int actorId)
        {
            if (!IsActingAsAdmin() || !IsLoggedIn || CurrentUser?.MaNguoiDung != actorId || generation != JournalApiClient.CurrentSessionGeneration
                || userId <= 0 || userId == actorId || revision.Length != 64)
                return (false, "Thông tin đăng nhập, tài khoản hoặc nội dung xác nhận không hợp lệ. Mở lại hộp đặt mật khẩu.", false);
            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 8 || System.Text.Encoding.UTF8.GetByteCount(newPassword) > 72)
                return (false, "Mật khẩu cần ít nhất 8 ký tự và không vượt quá 72 byte.", false);
            var result = await JournalApiClient.PostCommandAsync($"/api/desktop-admin/users/{userId}/password-reset",
                new { revision, newPassword });
            if (!IsActingAsAdmin() || !IsLoggedIn || CurrentUser?.MaNguoiDung != actorId || generation != JournalApiClient.CurrentSessionGeneration)
                return (false,"Thông tin đăng nhập đã thay đổi. Kiểm tra tài khoản trước khi thực hiện tiếp.",true);
            if (result.Value is JsonElement json && json.TryGetProperty("success", out var success) && success.ValueKind == JsonValueKind.True
                && json.TryGetProperty("maNguoiDung", out var id) && id.TryGetInt32(out int actual) && actual == userId
                && json.TryGetProperty("sessionsRevoked", out var revoked) && revoked.ValueKind == JsonValueKind.True)
                return (true, null, false);
            return (false, result.Error ?? "Chưa xác nhận được kết quả đặt lại mật khẩu.", result.OutcomeUncertain || result.Value != null);
        }
    }
}
