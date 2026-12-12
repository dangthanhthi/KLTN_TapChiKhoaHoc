using System;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public static class EditorialAccess
    {
        public static bool CanManage => AuthService.IsLoggedIn &&
            (AuthService.IsActingAsEditor() || AuthService.IsActingAsEIC());

        public static bool RequireManagement(out string? error)
        {
            error = CanManage ? null : "Hãy dùng vai trò Biên tập viên hoặc Tổng biên tập để xử lý bài.";
            return error == null;
        }

        public static bool CanReject(string status) => CanManage &&
            (AuthService.IsActingAsEIC() || status == "Chờ sơ duyệt" || status == "Chờ sửa hình thức");

        public static bool CanRespondToReview => AuthService.IsLoggedIn &&
            AuthService.ActiveRoleMode == "Reviewer" &&
            (AuthService.HasRole("Phản biện") || AuthService.HasRole("Reviewer") || AuthService.HasRole("PhanBien"));

        public static bool OwnsReview(PhanCongPhanBien? assignment) => CanRespondToReview &&
            assignment != null && assignment.MaNguoiDung == AuthService.CurrentUser!.MaNguoiDung;
    }
}
