using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;
namespace QL_TapChi_WinForms.Services
{
    public static class EditorialPriority
    {
        public static int Rank(int articleId, IEnumerable<PhanCongPhanBien> assignments, string status = "Đang phản biện")
        {
            if (status != "Đang phản biện" && status != "Chờ quyết định") return 4;
            var rows = assignments.Where(r => r.MaBaiBao == articleId).ToList();
            if (rows.Count == 0) return status == "Đang phản biện" ? 1 : 4;
            int round = rows.Max(r => r.SoVong);
            rows = rows.Where(r => r.SoVong == round).ToList();
            var active = rows.Where(r => !PhanBienService.IsReviewCompleted(r) &&
                (r.TrangThai == "Chờ phản hồi" || r.TrangThai == "Pending" || r.TrangThai == "Đồng ý phản biện" || r.TrangThai == "Đang đánh giá" || r.TrangThai == "Accepted" || r.TrangThai == "InProgress" || r.TrangThai == "Quá hạn")).ToList();
            DateTime? Due(PhanCongPhanBien r) => r.TrangThai == "Chờ phản hồi" || r.TrangThai == "Pending" ? r.HanPhanHoi : r.HanHoanThanh;
            var today = TimeZoneHelper.VietnamToday;
            if (active.Any(r => r.TrangThai == "Quá hạn" || Due(r)?.Date < today)) return 0;
            var alert = ReviewAlertService.EvaluateManuscriptAlert(articleId, rows, status);
            if (alert.NeedsIntervention && alert.InQueueCount == 0) return 1;
            if (active.Any(r => Due(r).HasValue && Due(r)!.Value.Date >= today && Due(r)!.Value.Date <= today.AddDays(3))) return 2;
            return alert.NeedsIntervention ? 3 : 4;
        }
    }
}
