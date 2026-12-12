using System;

namespace QL_TapChi_WinForms.Models
{
    public class ChuyenNganh
    {
        public int MaChuyenNganh { get; set; }
        public string TenChuyenNganh { get; set; } = string.Empty;
        public string? MoTa { get; set; }
        public int SoBaiBao { get; set; } = 0;
    }
}
