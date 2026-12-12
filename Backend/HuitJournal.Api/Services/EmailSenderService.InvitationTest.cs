using System.Net.Mail;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;
namespace HuitJournal.Api.Services;

public partial class EmailSenderService
{
    public async Task<TestEmailResult> SendInvitationTemplateTestAsync(Guid requestId, int actor, string recipient, string subject, string body)
    {
        if (!await _context.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai
            && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Tổng biên tập"))) throw new UnauthorizedAccessException();
        string email = (recipient ?? "").Trim().ToLowerInvariant();
        if (requestId == Guid.Empty || email.Length > 150 || !MailAddress.TryCreate(email, out var address) || address.Address != email)
            throw new ArgumentException("Nhập email nhận thư thử hợp lệ.");
        if (_settings.SimulateDeliveryInDev || string.IsNullOrWhiteSpace(_settings.SmtpHost)
            || string.IsNullOrWhiteSpace(_settings.SmtpUsername) || string.IsNullOrWhiteSpace(_settings.SmtpPassword)
            || !MailAddress.TryCreate(_settings.SenderEmail, out _))
            return new(requestId, false, "NotSent", _settings.SenderEmail, "Máy chủ chưa bật gửi thư thật hoặc chưa đủ cấu hình gửi.");
        EmailOutbox mail;
        string fingerprint = MailOperationPolicy.Hash(new { actor, email, subject, body });
        await using (var tx = await _context.Database.BeginTransactionAsync())
        {
            await WorkflowTools.LockAsync(_context, "Journal:TestMail:" + requestId);
            var prior = await _context.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == requestId);
            var existing = await _context.EmailOutboxes.AsNoTracking().SingleOrDefaultAsync(r => r.MaOutbox == requestId);
            if (prior != null || existing != null)
            {
                if (prior?.Kind != "InvitationTemplateTest" || prior.UserId != actor || existing?.LoaiThu != "KiemTraGuiThu")
                    throw new InvalidOperationException("Mã gửi thử đã dùng cho nội dung khác.");
                using var payload = JsonDocument.Parse(prior.Payload);
                if (payload.RootElement.GetProperty("Fingerprint").GetString() != fingerprint)
                    throw new InvalidOperationException("Mã gửi thử đã dùng cho nội dung khác.");
                return TestEmailReceipt(existing);
            }
            mail = WorkflowTools.Mail("KiemTraGuiThu", email, subject, body);
            mail.MaOutbox = requestId; mail.TrangThai = "Processing"; mail.SoLanThuLai = 1; mail.GuiLucUtc = DateTime.UtcNow;
            _context.EmailOutboxes.Add(mail);
            _context.WorkflowRecords.Add(new WorkflowRecord { Id = requestId, UserId = actor, Kind = "InvitationTemplateTest",
                State = "Created", Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint }) });
            await _context.SaveChangesAsync(); await tx.CommitAsync();
        }
        try
        {
            await DispatchEmailViaSmtpAsync(email, "Anh/chị", mail.TieuDe, mail.NoiDungHtml!, mail.NoiDungText!);
            mail.TrangThai = "Sent";
        }
        catch (Exception ex) when (ex is SmtpException or IOException or TimeoutException or OperationCanceledException)
        {
            mail.TrangThai = "DeliveryUncertain";
            mail.LoiKyThuat = "Chưa xác nhận được kết quả gửi thử. Không tự gửi lại.";
        }
        await _context.SaveChangesAsync(); return TestEmailReceipt(mail);
    }
}
