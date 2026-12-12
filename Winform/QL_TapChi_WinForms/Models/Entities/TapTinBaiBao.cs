using System;

namespace QL_TapChi_WinForms.Models
{
    public class TapTinBaiBao
    {
        public int MaTapTin { get; set; }
        public string TenTapTin { get; set; } = string.Empty;
        public string DuongDan { get; set; } = string.Empty;
        public string LoaiTapTin { get; set; } = string.Empty;
        public long KichThuoc { get; set; }
        public int SoVong { get; set; } = 1;
        public DateTime NgayTaiLen { get; set; } = DateTime.Now;
        public int MaBaiBao { get; set; }
    }
}
