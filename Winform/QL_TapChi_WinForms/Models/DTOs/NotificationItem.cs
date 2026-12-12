using System;

namespace QL_TapChi_WinForms.Models
{
    public class NotificationItem
    {
        public string Id { get; set; } = string.Empty;
        public string TieuDeVi { get; set; } = string.Empty;
        public string TieuDeEn { get; set; } = string.Empty;
        public string NoiDungVi { get; set; } = string.Empty;
        public string NoiDungEn { get; set; } = string.Empty;

        public string TieuDe
        {
            get => (Services.LanguageService.CurrentLanguage == "en" && !string.IsNullOrWhiteSpace(TieuDeEn)) ? TieuDeEn : TieuDeVi;
            set
            {
                TieuDeVi = value;
                if (string.IsNullOrWhiteSpace(TieuDeEn)) TieuDeEn = value;
            }
        }

        public string NoiDung
        {
            get => (Services.LanguageService.CurrentLanguage == "en" && !string.IsNullOrWhiteSpace(NoiDungEn)) ? NoiDungEn : NoiDungVi;
            set
            {
                NoiDungVi = value;
                if (string.IsNullOrWhiteSpace(NoiDungEn)) NoiDungEn = value;
            }
        }

        public DateTime ThoiGian { get; set; } = DateTime.Now;
        public string LoaiThongBao { get; set; } = "BaiBaoMoi";
        public int MaBaiBao { get; set; }
        public int? MaSoTapChi {get;set;}
        public int? MaPhanCong { get; set; }
        public bool DaDoc { get; set; } = false;
        public bool IsActionRequired { get; set; } = false;
        public bool IsResolved { get; set; } = false;
        public int? SoVong { get; set; }

        public string HienThiThoiGian
        {
            get
            {
                if(ThoiGian==default)return "";
                var displayTime = Services.TimeZoneHelper.ToVietnamTime(ThoiGian);
                var span = Services.TimeZoneHelper.VietnamNow - displayTime;
                bool isEn = QL_TapChi_WinForms.Services.LanguageService.CurrentLanguage == "en";
                if (span < TimeSpan.Zero) return displayTime.ToString("dd/MM/yyyy HH:mm");
                if (span.TotalMinutes < 1) return isEn ? "Just now" : "Vừa xong";
                if (span.TotalMinutes < 60) return isEn ? $"{(int)span.TotalMinutes}m ago" : $"{(int)span.TotalMinutes} phút trước";
                if (span.TotalHours < 24) return isEn ? $"{(int)span.TotalHours}h ago" : $"{(int)span.TotalHours} giờ trước";
                return displayTime.ToString("dd/MM/yyyy HH:mm");
            }
        }
    }
}

namespace QL_TapChi_WinForms.Services
{
    // Giữ tương thích với các form tham chiếu NotificationItem từ namespace Services.
    public class NotificationItem : QL_TapChi_WinForms.Models.NotificationItem { }
}
