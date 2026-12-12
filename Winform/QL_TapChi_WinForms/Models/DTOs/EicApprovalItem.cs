using System;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.Models
{
    public class EicApprovalItem
    {
        public int Id { get; set; } // MaBaiBao hoặc MaSoTapChi
        public string Code { get; set; } = string.Empty; // Mã bài (JST-xxxx) hoặc Mã số báo (SỐ-xx)
        public string Title { get; set; } = string.Empty; // Tên bản thảo hoặc tên số tạp chí
        public string RequestType { get; set; } = string.Empty; // Tên hiển thị loại yêu cầu phê duyệt
        public string RequestTypeKey { get; set; } = string.Empty; // "Decision", "Dispute", "PublishApproval", "IssueRelease"
        public string Submitter { get; set; } = string.Empty; // Người trình (BTV, Thư ký, hoặc Tổ thẩm định)
        public DateTime? ActualSubmitDate { get; set; } // Ngày trình duyệt thực tế từ API (null nếu chưa có)
        public DateTime SubmitDate 
        { 
            get => ActualSubmitDate ?? DateTime.MinValue; 
            set => ActualSubmitDate = (value == DateTime.MinValue ? null : value); 
        }
        public int? WaitingDays => ActualSubmitDate.HasValue ? Math.Max(0, (DateTime.Today - ActualSubmitDate.Value.Date).Days) : null;
        public string SubmitDateDisplay => ActualSubmitDate.HasValue 
            ? ActualSubmitDate.Value.ToString("dd/MM/yyyy HH:mm") 
            : "—";
        public string WaitingTimeDisplay => GetWaitingTimeDisplay(LanguageService.CurrentLanguage == "en");
        public string GetWaitingTimeDisplay(bool isEn)
        {
            if (!WaitingDays.HasValue) return "—";
            if (WaitingDays.Value == 0) return isEn ? "Today" : "Hôm nay";
            if (WaitingDays.Value >= 7) return isEn ? $"{WaitingDays.Value} days\r\n(Overdue)" : $"{WaitingDays.Value} ngày\r\n(Quá hạn)";
            return isEn ? $"{WaitingDays.Value} days" : $"{WaitingDays.Value} ngày";
        }
        public string SubmitterDisplay => !string.IsNullOrWhiteSpace(Submitter) 
            ? Submitter 
            : (LanguageService.CurrentLanguage == "en" ? "Not submitted" : "Chưa trình");
        public string DossierStatus { get; set; } = string.Empty; // Tóm tắt tình trạng hồ sơ & điều kiện
        public string RawStatus { get; set; } = string.Empty; // Trạng thái gốc trong CSDL
        public bool IsIssue { get; set; } = false; // true nếu là số báo, false nếu là bài báo
        public bool IsEligible { get; set; } = true; // true nếu hồ sơ hợp lệ đủ điều kiện duyệt
        public string IneligibleReason { get; set; } = string.Empty; // Lý do chưa đủ điều kiện
        public bool HasInconsistentStatus { get; set; } = false; // true nếu trạng thái nghiệp vụ không nhất quán (vd 1/2 phiếu nhưng đã Chờ quyết định)
        public object? Tag { get; set; } // Thực thể gốc (BaiBao hoặc SoTapChi)
    }

    public class EicDashboardMetrics
    {
        public int BanThaoChoQuyetDinh { get; set; }
        public int PhanBienCanQuyetDinh { get; set; }
        public int ChoDuyetXuatBan { get; set; }
        public int SoBaoChoPhatHanh { get; set; }
        public int TongViecChoDuyet => BanThaoChoQuyetDinh + PhanBienCanQuyetDinh + ChoDuyetXuatBan + SoBaoChoPhatHanh;
    }
}
