using System;

namespace QL_TapChi_WinForms.Models
{
    public class PhanCongPhanBien
    {
        public int? ThuTuUuTien { get; set; }
        public bool LaChiDinhTrucTiep { get; set; }
        public bool CanXuLyHangDoi { get; set; }
        public int MaPhanCong { get; set; }
        public int SoVong { get; set; } = 1;
        private DateTime _ngayPhanCong = DateTime.Now;
        public DateTime NgayPhanCong
        {
            get => _ngayPhanCong;
            set { _ngayPhanCong = value; HasAssignedDate = true; }
        }
        public bool HasAssignedDate { get; private set; }
        public DateTime? HanPhanHoi { get; set; }
        public DateTime? HanHoanThanh { get; set; }
        public string TrangThai { get; set; } = "Chờ phản hồi";
        public int MaBaiBao { get; set; }
        public int MaNguoiDung { get; set; }

        // Join properties
        public string? TenPhanBien { get; set; }
        public string? EmailPhanBien { get; set; }
        public string? DonViPhanBien { get; set; }
        public string? TieuDeBaiBao { get; set; }
        public decimal? DiemTongKet { get; set; }
        public string? KienNghi { get; set; }
        public int? MaPhieuDaNop { get; set; }
        public DateTime? NgayDanhGiaDaNop { get; set; }
        public bool DaDanhGia { get; set; }
    }
}
