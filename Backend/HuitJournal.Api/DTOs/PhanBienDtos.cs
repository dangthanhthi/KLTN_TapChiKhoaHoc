using System.ComponentModel.DataAnnotations;

namespace HuitJournal.Api.DTOs;

public class PhanCongRequestDto
{
    [Range(1, int.MaxValue)]
    public int MaBaiBao { get; set; }

    [Range(1, int.MaxValue)]
    public int MaNguoiDungReviewer { get; set; }

    [Range(1, int.MaxValue)]
    public int? SoVong { get; set; }
    public DateTime? HanPhanHoi { get; set; }
    public DateTime? HanHoanThanh { get; set; }
    [MaxLength(1000)]
    public string? LyDo { get; set; }
}

public class PhanBienUuTienItemDto
{
    [Range(1, int.MaxValue)]
    public int MaNguoiDung { get; set; }

    [Range(1, 4)]
    public int ThuTuUuTien { get; set; }
}

public class PhanCongHangDoiRequestDto
{
    [Range(1, int.MaxValue)]
    public int MaBaiBao { get; set; }

    [Range(1, int.MaxValue)]
    public int? SoVong { get; set; }

    public DateTime? HanPhanHoi { get; set; }
    public DateTime? HanHoanThanh { get; set; }

    [Required]
    public List<PhanBienUuTienItemDto> DanhSachPhanBien { get; set; } = new();
}

public class ChiDinhTrucTiepRequestDto
{
    [Range(1, int.MaxValue)]
    public int MaBaiBao { get; set; }

    [Range(1, int.MaxValue)]
    public int MaNguoiDungReviewer { get; set; }

    [Range(1, int.MaxValue)]
    public int? SoVong { get; set; }

    public DateTime? HanPhanHoi { get; set; }
    public DateTime? HanHoanThanh { get; set; }

    [MaxLength(1000)]
    public string? LyDoChiDinh { get; set; }
}

public class PhieuDanhGiaDto
{
    [Range(1, int.MaxValue)]
    public int MaPhanCong { get; set; }

    [Range(0, 10)]
    public decimal? DiemTinhMoi { get; set; }

    [Range(0, 10)]
    public decimal? DiemPhuongPhap { get; set; }

    [Range(0, 10)]
    public decimal? DiemKetQua { get; set; }

    [Range(0, 10)]
    public decimal? DiemTrinhBay { get; set; }

    [Range(0, 10)]
    public decimal? DiemTongKet { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nhận xét cho tác giả.")]
    [MaxLength(20000, ErrorMessage = "Nhận xét cho tác giả tối đa 20.000 ký tự.")]
    public string? NhanXetChoTacGia { get; set; }
    [MaxLength(20000, ErrorMessage = "Nhận xét bảo mật tối đa 20.000 ký tự.")]
    public string? NhanXetBaoMat { get; set; }

    [Required]
    [MaxLength(255)]
    public string KienNghi { get; set; } = null!; // 'Chấp nhận đăng', 'Chỉnh sửa nhỏ', 'Chỉnh sửa lớn và phản biện lại', 'Từ chối đăng'

    [MaxLength(50)]
    public string? RubricVersion { get; set; } = "BM04-2026";
}

public class PhieuDanhGiaBanNhapDto
{
    [Range(0, 10)] public decimal? DiemTinhMoi { get; set; }
    [Range(0, 10)] public decimal? DiemPhuongPhap { get; set; }
    [Range(0, 10)] public decimal? DiemKetQua { get; set; }
    [Range(0, 10)] public decimal? DiemTrinhBay { get; set; }
    [MaxLength(20000)] public string? NhanXetChoTacGia { get; set; }
    [MaxLength(20000)] public string? NhanXetBaoMat { get; set; }
    [MaxLength(255)] public string? KienNghi { get; set; }
    [MaxLength(50)] public string? RubricVersion { get; set; } = "BM04-2026";
    public DateTimeOffset NgayCapNhatUtc { get; set; }
}

public class PhieuDanhGiaBanNhapIndexDto
{
    public int MaPhanCong { get; set; }
    public DateTimeOffset NgayCapNhatUtc { get; set; }
}

public class PhanBienResponseDto
{
    [Required]
    public bool? Accept { get; set; }

    [MaxLength(2000)]
    public string? Reason { get; set; }
}

public class PhieuDanhGiaDetailDto
{
    public int MaPhanCong { get; set; }
    public decimal? DiemTinhMoi { get; set; }
    public decimal? DiemPhuongPhap { get; set; }
    public decimal? DiemKetQua { get; set; }
    public decimal? DiemTrinhBay { get; set; }
    public decimal? DiemTongKet { get; set; }
    public string? NhanXetChoTacGia { get; set; }
    public string? NhanXetBaoMat { get; set; }
    public string? KienNghi { get; set; }
    public DateTime NgayDanhGia { get; set; }
}

public class QuyetDinhBienTapDto
{
    [Required]
    public int MaBaiBao { get; set; }

    [Required]
    public string TrangThaiMoi { get; set; } = null!; // 'Chấp nhận', 'Chờ chỉnh sửa', 'Từ chối', etc.

    [MaxLength(500)]
    public string? GhiChu { get; set; }

    [MaxLength(2000)]
    public string? ThongBaoChoTacGia { get; set; }
}

public class PhanCongListItemDto
{
    public int MaPhanCong { get; set; }
    public int MaBaiBao { get; set; }
    public string TieuDeBaiBao { get; set; } = null!;
    public string ChuyenNganh { get; set; } = null!;
    public int SoVong { get; set; }
    public DateTime NgayPhanCong { get; set; }
    public DateTime? HanPhanHoi { get; set; }
    public DateTime? HanHoanThanh { get; set; }
    public string TrangThai { get; set; } = null!;
    public bool DaDanhGia { get; set; }
    public decimal? DiemTongKet { get; set; }
    public string? KienNghi { get; set; }
    public string? TomTat { get; set; }
    public string? TomTatTiengAnh { get; set; }
    public string? TuKhoa { get; set; }
    public string? TenFileAnDanh { get; set; }
    public long? KichThuocFile { get; set; }
    public string? LyDoTuChoi { get; set; }
    public int? ThuTuUuTien { get; set; }
    public bool LaChiDinhTrucTiep { get; set; }
    // False while a (re-)review round waits for enough accepted reviewers; the form is read-only until then.
    public bool VongDaBatDau { get; set; } = true;
    // Only the approved reviewer-facing instructions; never editorial reasons or source reports.
    public string? SupplementalScope { get; set; }
}
