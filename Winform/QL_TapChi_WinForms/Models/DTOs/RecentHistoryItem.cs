using System;

namespace QL_TapChi_WinForms.Models
{
    public class RecentHistoryItem
    {
        public DateTime NgayChuyen { get; set; }
        public string HoTen { get; set; } = "Hệ thống";
        public string TrangThaiMoi { get; set; } = "";
        public string? GhiChu { get; set; }
    }
}

namespace QL_TapChi_WinForms.Services
{
    public class RecentHistoryItem : QL_TapChi_WinForms.Models.RecentHistoryItem { }
}
