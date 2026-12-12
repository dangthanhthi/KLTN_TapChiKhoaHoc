using System;

namespace QL_TapChi_WinForms.Models
{
    public class LichSuTrangThai
    {
        public int MaLichSu { get; set; }
        public int MaBaiBao { get; set; }
        public string? TrangThaiCu { get; set; }
        public string TrangThaiMoi { get; set; } = string.Empty;
        public DateTime NgayChuyen { get; set; } = DateTime.Now;
        public int? MaNguoiThucHien { get; set; }
        public string? TenNguoiThucHien { get; set; }
        public string? GhiChu { get; set; }
    }
}
