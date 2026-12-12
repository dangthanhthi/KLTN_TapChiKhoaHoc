namespace HuitJournal.Api.DTOs;

public class ThongBaoDto
{
    public int MaThongBao { get; set; }
    public string VaiTroScope { get; set; } = "Chung"; // 'TacGia', 'PhanBien', 'Chung'
    public string LoaiSuKien { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
    public string LienKetDieuHuong { get; set; } = string.Empty;
    public int? MaBaiBao { get; set; }
    public int? MaPhanCong { get; set; }
    public bool DaDoc { get; set; }
    public DateTime NgayTaoUtc { get; set; }
    public string ThoiGianTuongDoi { get; set; } = string.Empty;
}

public class NotificationUnreadSummaryDto
{
    public int TotalUnread { get; set; }
    public int AuthorUnread { get; set; }
    public int ReviewerUnread { get; set; }
}

public class CreateThongBaoDto
{
    public int MaNguoiDung { get; set; }
    public string VaiTroScope { get; set; } = "Chung";
    public string LoaiSuKien { get; set; } = string.Empty;
    public string TieuDe { get; set; } = string.Empty;
    public string NoiDung { get; set; } = string.Empty;
    public string LienKetDieuHuong { get; set; } = string.Empty;
    public int? MaBaiBao { get; set; }
    public int? MaPhanCong { get; set; }
}
