using System;

namespace QL_TapChi_WinForms.Models
{
    public class DongTacGia
    {
        public int MaDongTacGia { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? DonVi { get; set; }
        public int ThuTu { get; set; }
        public int MaBaiBao { get; set; }
    }
}
