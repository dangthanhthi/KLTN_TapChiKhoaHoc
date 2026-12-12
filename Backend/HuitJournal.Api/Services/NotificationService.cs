using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public class NotificationService(QLTapChiKhoaHocContext context) : INotificationService
{
    public async Task<List<ThongBaoDto>> GetNotificationsAsync(int userId, string? scope = null, int limit = 30)
    {
        var query = context.ThongBaos.AsNoTracking().Where(t => t.MaNguoiDung == userId);

        if (!string.IsNullOrWhiteSpace(scope) && !scope.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
        {
            if (scope.Equals("TacGia", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(t => t.VaiTroScope == "TacGia" || t.VaiTroScope == "Chung");
            }
            else if (scope.Equals("PhanBien", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(t => t.VaiTroScope == "PhanBien" || t.VaiTroScope == "Chung");
            }
            else if (scope.Equals("BienTap", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(t => t.VaiTroScope == "BienTap" || t.VaiTroScope == "Chung");
            }
        }

        var list = await query
            .OrderByDescending(t => t.NgayTaoUtc)
            .Take(limit)
            .Select(t => new ThongBaoDto
            {
                MaThongBao = t.MaThongBao,
                VaiTroScope = t.VaiTroScope,
                LoaiSuKien = t.LoaiSuKien,
                TieuDe = t.TieuDe,
                NoiDung = t.NoiDung,
                LienKetDieuHuong = t.LienKetDieuHuong,
                MaBaiBao = t.MaBaiBao,
                MaPhanCong = t.MaPhanCong,
                DaDoc = t.DaDoc,
                NgayTaoUtc = t.NgayTaoUtc,
                ThoiGianTuongDoi = string.Empty
            })
            .ToListAsync();

        var now = DateTime.UtcNow;
        foreach (var item in list)
        {
            item.NgayTaoUtc = DateTime.SpecifyKind(item.NgayTaoUtc, DateTimeKind.Utc);
            item.ThoiGianTuongDoi = FormatRelativeTime(item.NgayTaoUtc, now);
        }

        return list;
    }

    public async Task<NotificationUnreadSummaryDto> GetUnreadSummaryAsync(int userId)
    {
        var unread = await context.ThongBaos.AsNoTracking()
            .Where(t => t.MaNguoiDung == userId && !t.DaDoc)
            .GroupBy(t => t.VaiTroScope)
            .Select(g => new { Scope = g.Key, Count = g.Count() })
            .ToListAsync();

        var authorCount = unread.Where(x => x.Scope == "TacGia").Sum(x => x.Count);
        var reviewerCount = unread.Where(x => x.Scope == "PhanBien").Sum(x => x.Count);
        var commonCount = unread.Where(x => x.Scope == "Chung").Sum(x => x.Count);

        return new NotificationUnreadSummaryDto
        {
            TotalUnread = authorCount + reviewerCount + commonCount,
            AuthorUnread = authorCount + commonCount,
            ReviewerUnread = reviewerCount + commonCount
        };
    }

    public async Task<bool> MarkAsReadAsync(int notificationId, int userId)
    {
        var notification = await context.ThongBaos
            .FirstOrDefaultAsync(t => t.MaThongBao == notificationId && t.MaNguoiDung == userId);

        if (notification == null) return false;

        if (!notification.DaDoc)
        {
            notification.DaDoc = true;
            notification.NgayDocUtc = DateTime.UtcNow;
            await context.SaveChangesAsync();
        }

        return true;
    }

    public async Task<int> MarkAllAsReadAsync(int userId, string? scope = null)
    {
        var query = context.ThongBaos.Where(t => t.MaNguoiDung == userId && !t.DaDoc);

        if (!string.IsNullOrWhiteSpace(scope) && !scope.Equals("TatCa", StringComparison.OrdinalIgnoreCase))
        {
            if (scope.Equals("TacGia", StringComparison.OrdinalIgnoreCase))
                query = query.Where(t => t.VaiTroScope == "TacGia" || t.VaiTroScope == "Chung");
            else if (scope.Equals("PhanBien", StringComparison.OrdinalIgnoreCase))
                query = query.Where(t => t.VaiTroScope == "PhanBien" || t.VaiTroScope == "Chung");
        }

        var unreadList = await query.ToListAsync();
        if (unreadList.Count == 0) return 0;

        var now = DateTime.UtcNow;
        foreach (var item in unreadList)
        {
            item.DaDoc = true;
            item.NgayDocUtc = now;
        }

        await context.SaveChangesAsync();
        return unreadList.Count;
    }

    public async Task<ThongBaoDto> CreateNotificationAsync(CreateThongBaoDto dto)
    {
        var entity = new ThongBao
        {
            MaNguoiDung = dto.MaNguoiDung,
            VaiTroScope = dto.VaiTroScope,
            LoaiSuKien = dto.LoaiSuKien,
            TieuDe = dto.TieuDe,
            NoiDung = dto.NoiDung,
            LienKetDieuHuong = dto.LienKetDieuHuong,
            MaBaiBao = dto.MaBaiBao,
            MaPhanCong = dto.MaPhanCong,
            DaDoc = false,
            NgayTaoUtc = DateTime.UtcNow
        };

        context.ThongBaos.Add(entity);
        await context.SaveChangesAsync();

        return new ThongBaoDto
        {
            MaThongBao = entity.MaThongBao,
            VaiTroScope = entity.VaiTroScope,
            LoaiSuKien = entity.LoaiSuKien,
            TieuDe = entity.TieuDe,
            NoiDung = entity.NoiDung,
            LienKetDieuHuong = entity.LienKetDieuHuong,
            MaBaiBao = entity.MaBaiBao,
            MaPhanCong = entity.MaPhanCong,
            DaDoc = entity.DaDoc,
            NgayTaoUtc = entity.NgayTaoUtc,
            ThoiGianTuongDoi = "Vừa xong"
        };
    }

    private static string FormatRelativeTime(DateTime utcTime, DateTime nowUtc)
    {
        var span = nowUtc - utcTime;
        if (span.TotalSeconds < 60) return "Vừa xong";
        if (span.TotalMinutes < 60) return $"{(int)span.TotalMinutes} phút trước";
        if (span.TotalHours < 24) return $"{(int)span.TotalHours} giờ trước";
        if (span.TotalDays < 2) return "Hôm qua";
        if (span.TotalDays < 30) return $"{(int)span.TotalDays} ngày trước";
        return TimeZoneInfo.ConvertTimeFromUtc(DateTime.SpecifyKind(utcTime, DateTimeKind.Utc), WorkflowTools.VietnamZone).ToString("dd/MM/yyyy HH:mm");
    }
}
