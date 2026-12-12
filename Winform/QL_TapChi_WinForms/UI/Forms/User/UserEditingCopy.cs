using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.UI.Forms;

internal static class UserEditingCopy
{
    internal static NguoiDung Create(NguoiDung? source) => source == null ? new NguoiDung() : new()
    {
        ProfileContractVersion = source.ProfileContractVersion, MaNguoiDung = source.MaNguoiDung, TenDangNhap = source.TenDangNhap,
        HoDem = source.HoDem, Ten = source.Ten, HoTen = source.HoTen, Email = source.Email,
        MatKhau = string.Empty, SoDienThoai = source.SoDienThoai, DonVi = source.DonVi,
        HocVi = source.HocVi, HocHam = source.HocHam, GioiTinh = source.GioiTinh,
        NgonNgu = source.NgonNgu, QuocGia = source.QuocGia, DiaChi = source.DiaChi,
        SoTaiKhoan = source.SoTaiKhoan, ChuTaiKhoan = source.ChuTaiKhoan, NganHang = source.NganHang,
        MaORCID = source.MaORCID, AnhDaiDien = source.AnhDaiDien, TrangThai = source.TrangThai,
        NgayTao = source.NgayTao, MaChuyenNganhChinh = source.MaChuyenNganhChinh,
        TenChuyenNganhChinh = source.TenChuyenNganhChinh,
        DanhSachChuyenNganh = new(source.DanhSachChuyenNganh), DanhSachVaiTro = new(source.DanhSachVaiTro)
    };
}
