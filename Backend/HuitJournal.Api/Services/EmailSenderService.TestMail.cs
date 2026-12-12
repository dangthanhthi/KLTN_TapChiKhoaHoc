using System.Net.Mail;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class EmailSenderService
{
    public async Task<TestEmailResult> SendTestEmailAsync(Guid requestId, string recipient, string template = "Invitation")
    {
        string email = recipient.Trim().ToLowerInvariant();
        if (requestId == Guid.Empty || email.Length > 150 || !MailAddress.TryCreate(email, out var address) || address.Address != email)
            throw new ArgumentException("Địa chỉ nhận thư thử không hợp lệ.");
        if (template is not ("Invitation" or "Templates")) throw new ArgumentException("Mẫu thư thử không hợp lệ.");
        string subject = template == "Templates" ? "[HUIT Journal] Các mẫu thư WF – dữ liệu minh họa" : "[HUIT Journal] Thử gửi lời mời phản biện";
        if (_settings.SimulateDeliveryInDev)
            return new(requestId, false, "NotSent", _settings.SenderEmail, "Máy chủ đang dùng chế độ mô phỏng; chưa gửi thư thật.");
        if (string.IsNullOrWhiteSpace(_settings.SmtpHost) || string.IsNullOrWhiteSpace(_settings.SmtpUsername)
            || string.IsNullOrWhiteSpace(_settings.SmtpPassword) || !MailAddress.TryCreate(_settings.SenderEmail, out _))
            return new(requestId, false, "NotSent", _settings.SenderEmail, "Chưa đủ cấu hình gửi thư thật trên máy chủ.");

        EmailOutbox mail;
        await using (var transaction = await _context.Database.BeginTransactionAsync())
        {
            await WorkflowTools.LockAsync(_context, "Journal:TestMail:" + requestId);
            var existing = await _context.EmailOutboxes.AsNoTracking().SingleOrDefaultAsync(m => m.MaOutbox == requestId);
            if (existing != null)
            {
                if (existing.LoaiThu != "KiemTraGuiThu" || existing.NguoiNhan != email || existing.TieuDe != subject)
                    throw new ArgumentException("Mã gửi thử đã được dùng cho nội dung khác.");
                return TestEmailReceipt(existing);
            }
            string text = "Kính gửi anh/chị,\n\nĐây là thư thử từ hệ thống Tạp chí Khoa học và Công nghệ.\n"
                + "Nội dung minh họa: Ban biên tập trân trọng kính mời anh/chị phản biện bài báo thử. "
                + "Thư mời thật sẽ ghi tên bài, hạn trả lời, hạn nộp nhận xét và đường dẫn mở bài.\n\n"
                + "Thư này chỉ kiểm tra việc gửi email, không tạo phân công phản biện thật. Anh/chị không cần phản hồi.\n"
                + "Mã kiểm tra: " + requestId;
            if (template == "Templates") text = WorkflowMailSamples.Overview(_settings.PublicWebBaseUrl) + "\nMã kiểm tra: " + requestId;
            mail = WorkflowTools.Mail("KiemTraGuiThu", email, subject, text);
            mail.MaOutbox = requestId;
            mail.TrangThai = "Processing";
            mail.SoLanThuLai = 1;
            mail.GuiLucUtc = DateTime.UtcNow;
            _context.EmailOutboxes.Add(mail);
            await _context.SaveChangesAsync();
            await transaction.CommitAsync();
        }
        try
        {
            await DispatchEmailViaSmtpAsync(email, "Anh/chị", mail.TieuDe, mail.NoiDungHtml!, mail.NoiDungText!);
            mail.TrangThai = "Sent";
            mail.LoiKyThuat = null;
        }
        catch (Exception ex) when (ex is SmtpException or IOException or TimeoutException or OperationCanceledException)
        {
            // A timed-out SMTP request may have been accepted. Never automatically
            // send the same test again, including a repeated HTTP request ID.
            mail.TrangThai = "DeliveryUncertain";
            mail.LoiKyThuat = "Chưa xác nhận được kết quả gửi thử (" + ex.GetType().Name + "). Không tự gửi lại.";
        }
        await _context.SaveChangesAsync();
        return TestEmailReceipt(mail);
    }

    private TestEmailResult TestEmailReceipt(EmailOutbox mail) => new(mail.MaOutbox,
        mail.TrangThai == "Sent", mail.TrangThai, _settings.SenderEmail,
        mail.TrangThai == "Sent" ? "Máy chủ thư đã nhận thư thử. Kiểm tra hộp thư đến và thư rác."
            : "Chưa xác nhận được thư thử đã gửi. Kiểm tra hộp thư; hệ thống không tự gửi lặp.");
}
