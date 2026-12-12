using System;
using System.Collections.Generic;

namespace QL_TapChi_WinForms.Models
{
    public class NguoiDung
    {
        public int ProfileContractVersion { get; set; }
        public int MaNguoiDung { get; set; }
        public string? TenDangNhap { get; set; }
        public string? HoDem { get; set; }
        public string? Ten { get; set; }
        public string HoTen { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string MatKhau { get; set; } = string.Empty;
        public string? SoDienThoai { get; set; }
        public string? DonVi { get; set; }
        public string? HocVi { get; set; }
        public string? HocHam { get; set; }
        public string? GioiTinh { get; set; }
        public string? NgonNgu { get; set; }
        public string? QuocGia { get; set; }
        public string? DiaChi { get; set; }
        public string? SoTaiKhoan { get; set; }
        public string? ChuTaiKhoan { get; set; }
        public string? NganHang { get; set; }
        public string? MaORCID { get; set; }
        public string? AnhDaiDien { get; set; }
        public bool TrangThai { get; set; } = true;
        private DateTime _ngayTao = DateTime.Now;
        public DateTime NgayTao
        {
            get => _ngayTao;
            set { _ngayTao = value; HasCreatedDate = true; }
        }
        public bool HasCreatedDate { get; private set; }

        public int? MaChuyenNganhChinh { get; set; }
        public string? TenChuyenNganhChinh { get; set; }
        public List<int> DanhSachChuyenNganh { get; set; } = new List<int>();

        public List<string> DanhSachVaiTro { get; set; } = new List<string>();
        public string VaiTroHienThi => DanhSachVaiTro.Count > 0 ? string.Join(", ", DanhSachVaiTro) : "Chưa phân quyền";
    }
}
