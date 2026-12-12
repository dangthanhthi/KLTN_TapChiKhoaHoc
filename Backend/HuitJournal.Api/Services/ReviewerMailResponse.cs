using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using HuitJournal.Shared;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public static class ReviewerMailResponse
{
    public const string Kind = "ReviewerMailResponse";
    public sealed record Ticket(int AssignmentId, string SecretHash, string EmailHash, bool? Accepted = null);
    internal static string Hash(string text) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(text)));
    internal static bool Matches(string secret, string hash) => secret.Length == 64 &&
        CryptographicOperations.FixedTimeEquals(Encoding.ASCII.GetBytes(Hash(secret)), Encoding.ASCII.GetBytes(hash));

    public static async Task<EmailOutbox> Mail(QLTapChiKhoaHocContext db, PhanCongPhanBien assignment,
        InvitationTemplate template, string kind, NguoiDung reviewer, BaiBao article, string webUrl,
        string? apiBaseUrl, string? scope = null)
    {
        if (assignment.LaChiDinhTrucTiep)
        {
            if (db.Database.CurrentTransaction == null) throw new InvalidOperationException("Phân công cần nằm trong giao dịch.");
            if (assignment.MaPhanCong <= 0) await db.SaveChangesAsync();
            if (assignment.MaPhanCong <= 0 || assignment.TrangThai != "Đồng ý phản biện"
                || assignment.MaBaiBao != article.MaBaiBao || assignment.MaNguoiDung != reviewer.MaNguoiDung)
                throw new InvalidOperationException("Nhiệm vụ chỉ định chưa sẵn sàng.");
            return DirectReviewAssignment.Mail(assignment, reviewer, article, webUrl, scope);
        }
        var mail = InvitationTemplateStore.Mail(template, kind, reviewer, article, assignment.SoVong,
            assignment.HanPhanHoi, assignment.HanHoanThanh, webUrl, assignment.MaPhanCong, scope);
        if (string.IsNullOrWhiteSpace(apiBaseUrl)) return mail;
        if (!Uri.TryCreate(apiBaseUrl, UriKind.Absolute, out var api) ||
            (api.Scheme != "https" && !(api.Scheme == "http" && api.IsLoopback)) || api.UserInfo != "" || api.Query != "" || api.Fragment != "")
            throw new InvalidOperationException("Địa chỉ trả lời lời mời chưa hợp lệ.");
        if (db.Database.CurrentTransaction == null) throw new InvalidOperationException("Tạo lời mời cần nằm trong giao dịch phân công.");
        if (assignment.MaPhanCong <= 0) await db.SaveChangesAsync();
        if (assignment.MaPhanCong <= 0 || assignment.TrangThai != "Chờ phản hồi")
            throw new InvalidOperationException("Phân công chưa sẵn sàng để gửi lời mời.");
        if (assignment.MaBaiBao != article.MaBaiBao || assignment.MaNguoiDung != reviewer.MaNguoiDung)
            throw new InvalidOperationException("Người nhận hoặc bài báo không khớp phân công.");
        var secret = Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
        var ticket = new WorkflowRecord { ArticleId = article.MaBaiBao, UserId = reviewer.MaNguoiDung, Kind = Kind, State = "Active",
            Payload = JsonSerializer.Serialize(new Ticket(assignment.MaPhanCong, Hash(secret), Hash(reviewer.Email.Trim().ToLowerInvariant()))) };
        db.WorkflowRecords.Add(ticket);
        string link = apiBaseUrl.TrimEnd('/') + "/api/review-invitations/" + ticket.Id + "?token=" + secret;
        string accept = link + "&choice=accept", decline = link + "&choice=decline";
        mail.NoiDungText += "\n\nNhận lời phản biện: " + accept + "\nTừ chối lời mời: " + decline;
        string Button(string url, string label, string color) => $"<a href=\"{WebUtility.HtmlEncode(url)}\" style=\"display:inline-block;padding:12px 20px;margin:8px 12px 8px 0;border-radius:6px;background:{color};color:white;text-decoration:none;font-weight:bold\">{label}</a>";
        mail.NoiDungHtml += "<p>" + Button(accept, "Nhận lời phản biện", "#008ac4") + Button(decline, "Từ chối", "#596575") + "</p>";
        return mail;
    }

    public static async Task<(WorkflowRecord Record, Ticket Data, PhanCongPhanBien Assignment)?> Read(
        QLTapChiKhoaHocContext db, Guid id, string? secret, bool tracking = false)
    {
        if (string.IsNullOrEmpty(secret) || secret.Length != 64) return null;
        var query = tracking ? db.WorkflowRecords.AsQueryable() : db.WorkflowRecords.AsNoTracking();
        var record = await query.SingleOrDefaultAsync(r => r.Id == id && r.Kind == Kind);
        if (record == null || record.CreatedUtc < DateTime.UtcNow.AddDays(-181)) return null;
        var data = WorkflowTools.Read<Ticket>(record);
        if (data == null || !Matches(secret, data.SecretHash)) return null;
        var assignments = tracking ? db.PhanCongPhanBiens.AsQueryable() : db.PhanCongPhanBiens.AsNoTracking();
        var assignment = await assignments.Include(p => p.BaiBao).Include(p => p.ChuyenGia)
            .SingleOrDefaultAsync(p => p.MaPhanCong == data.AssignmentId && p.MaBaiBao == record.ArticleId && p.MaNguoiDung == record.UserId);
        if (assignment == null || !assignment.ChuyenGia.TrangThai ||
            Hash(assignment.ChuyenGia.Email.Trim().ToLowerInvariant()) != data.EmailHash ||
            !await db.NguoiDungVaiTros.AnyAsync(r => r.MaNguoiDung == record.UserId && r.VaiTro.TenVaiTro == "Chuyên gia phản biện")) return null;
        return (record, data, assignment);
    }
}

public partial class PhanBienService
{
    public async Task<(bool Success, string Message)> RespondFromMail(Guid ticket, string secret, bool accept, string? reason)
    {
        var found = await ReviewerMailResponse.Read(_context, ticket, secret);
        if (found == null) return (false, "Link không hợp lệ hoặc đã hết hạn. Bạn có thể mở lời mời trên web.");
        return await RespondToAssignmentCoreAsync(found.Value.Assignment.MaPhanCong,
            found.Value.Assignment.MaNguoiDung, accept, reason, ticket, secret);
    }
}
