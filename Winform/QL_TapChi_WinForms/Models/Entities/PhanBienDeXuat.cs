using System;

namespace QL_TapChi_WinForms.Models
{
    public class PhanBienDeXuat
    {
        public int MaDeXuat { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? DonVi { get; set; }
        public string? LinhVuc { get; set; }
        public bool LaChuyenGiaHeThong { get; set; }
        public int MaBaiBao { get; set; }
        public int? MaNguoiDung { get; set; }
        public DateTime NgayTao { get; set; } = DateTime.Now;
    }
}
