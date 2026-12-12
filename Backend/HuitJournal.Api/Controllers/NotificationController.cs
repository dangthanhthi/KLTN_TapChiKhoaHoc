using System.Security.Claims;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HuitJournal.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class NotificationController(INotificationService notificationService) : ControllerBase
{
    private int? CurrentUserId
    {
        get
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out var id) ? id : null;
        }
    }

    /// <summary>
    /// Lấy danh sách thông báo của người dùng hiện tại (hỗ trợ lọc theo vai trò: TatCa, TacGia, PhanBien)
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetNotifications([FromQuery] string? scope = null, [FromQuery] int limit = 30)
    {
        var userId = CurrentUserId;
        if (!userId.HasValue) return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var notifications = await notificationService.GetNotificationsAsync(userId.Value, scope, Math.Min(limit, 50));
        return Ok(notifications);
    }

    /// <summary>
    /// Lấy tổng số thông báo chưa đọc (phân rã: Tổng, Tác giả, Phản biện)
    /// </summary>
    [HttpGet("unread-count")]
    public async Task<IActionResult> GetUnreadCount()
    {
        var userId = CurrentUserId;
        if (!userId.HasValue) return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var summary = await notificationService.GetUnreadSummaryAsync(userId.Value);
        return Ok(summary);
    }

    /// <summary>
    /// Đánh dấu 1 thông báo là đã đọc
    /// </summary>
    [HttpPut("{id:int}/read")]
    public async Task<IActionResult> MarkAsRead(int id)
    {
        var userId = CurrentUserId;
        if (!userId.HasValue) return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var success = await notificationService.MarkAsReadAsync(id, userId.Value);
        if (!success) return NotFound(new { message = "Không tìm thấy thông báo hoặc bạn không có quyền." });

        return Ok(new { success = true });
    }

    /// <summary>
    /// Đánh dấu tất cả thông báo là đã đọc (hoặc theo scope: TatCa, TacGia, PhanBien)
    /// </summary>
    [HttpPut("mark-all-read")]
    public async Task<IActionResult> MarkAllAsRead([FromQuery] string? scope = null)
    {
        var userId = CurrentUserId;
        if (!userId.HasValue) return Unauthorized(new { message = "Phiên đăng nhập không hợp lệ." });

        var count = await notificationService.MarkAllAsReadAsync(userId.Value, scope);
        return Ok(new { success = true, markedCount = count });
    }
}
