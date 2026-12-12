using System;

namespace QL_TapChi_WinForms.Models
{
    public class PhieuDanhGia
    {
        public int MaPhieu { get; set; }
        public decimal? DiemTinhMoi { get; set; }
        public decimal? DiemPhuongPhap { get; set; }
        public decimal? DiemKetQua { get; set; }
        public decimal? DiemTrinhBay { get; set; }
        public decimal? DiemTongKet { get; set; }
        public string? NhanXetChoTacGia { get; set; }
        public string? NhanXetBaoMat { get; set; }
        public string? KienNghi { get; set; }
        public DateTime NgayDanhGia { get; set; }
        public int MaPhanCong { get; set; }
    }
}
