using HuitJournal.Api.DTOs;

namespace HuitJournal.Api.Services;

public interface INotificationService
{
    Task<List<ThongBaoDto>> GetNotificationsAsync(int userId, string? scope = null, int limit = 30);
    Task<NotificationUnreadSummaryDto> GetUnreadSummaryAsync(int userId);
    Task<bool> MarkAsReadAsync(int notificationId, int userId);
    Task<int> MarkAllAsReadAsync(int userId, string? scope = null);
    Task<ThongBaoDto> CreateNotificationAsync(CreateThongBaoDto dto);
}
