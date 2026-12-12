using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.Models;
using HuitJournal.Api.DTOs;
using HuitJournal.Shared;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public static class InvitationTemplateStore
{
    internal const string RecordKind = "InvitationTemplateVersion";
    internal static async Task<InvitationTemplateVersion?> Current(QLTapChiKhoaHocContext db, string kind)
    {
        if (!ReviewerInvitationTemplate.IsKind(kind)) throw new ArgumentException("Loại thư mời không hợp lệ.");
        var record = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Kind == RecordKind && r.State == kind);
        return WorkflowTools.Read<InvitationTemplateVersion>(record);
    }
    public static async Task<InvitationTemplate> Load(QLTapChiKhoaHocContext db, string kind) =>
        (await Current(db, kind))?.Template ?? ReviewerInvitationTemplate.Default(kind);

    public static EmailOutbox Mail(InvitationTemplate template, string kind, NguoiDung reviewer, BaiBao article,
        int round, DateTime? responseDue, DateTime? completionDue, string webUrl, int? assignmentId = null, string? scope = null)
    {
        var facts = new InvitationFacts(reviewer.HoTen, $"JST-{article.MaBaiBao:D4}", article.TieuDe, round,
            responseDue ?? throw new InvalidOperationException("Lời mời chưa có hạn trả lời."),
            completionDue ?? throw new InvalidOperationException("Lời mời chưa có hạn nộp nhận xét."),
            webUrl.TrimEnd('/') + "/reviewer.html" + (assignmentId > 0 ? "?assignmentId=" + assignmentId : ""), scope);
        var text = ReviewerInvitationTemplate.Render(template, facts);
        return WorkflowTools.Mail(kind, reviewer.Email, text.Subject, text.Body);
    }
}

public partial class JournalWorkflowService
{
    public async Task<object> CurrentInvitationTemplate(string kind, int actor, string workRole)
    {
        string required = workRole == "Editor" ? "Ban biên tập" : workRole == "EIC" ? "Tổng biên tập" : "";
        if (required == "" || !await db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai
            && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == required))) throw new UnauthorizedAccessException();
        return new { Template = await InvitationTemplateStore.Load(db, kind), WebUrl = settings.Value.PublicWebBaseUrl };
    }
    public async Task<InvitationTemplateDocument> ReadInvitationTemplate(string kind, int actor)
    {
        await MailOperator(actor);
        var current = await InvitationTemplateStore.Current(db, kind);
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == InvitationTemplateStore.RecordKind
            && (r.State == kind || r.State == "History:" + kind)).OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).Take(30).ToListAsync();
        return new(kind, current?.Id ?? Guid.Empty, current?.Template ?? ReviewerInvitationTemplate.Default(kind),
            ReviewerInvitationTemplate.Default(kind), settings.Value.SenderEmail,
            ReviewerInvitationTemplate.Sample(settings.Value.PublicWebBaseUrl, kind),
            rows.Select(r => WorkflowTools.Read<InvitationTemplateVersion>(r)!).ToArray());
    }
    public async Task<InvitationTemplateDocument> SaveInvitationTemplate(string kind, int actor, SaveInvitationTemplate command)
    {
        await MailOperator(actor);
        if (command.WorkRole != "EIC") throw new UnauthorizedAccessException();
        if (!ReviewerInvitationTemplate.IsKind(kind) || command.RequestId == Guid.Empty) throw new ArgumentException("Yêu cầu lưu mẫu không hợp lệ.");
        var template = ReviewerInvitationTemplate.Validate(command.Template);
        string fingerprint = MailOperationPolicy.Hash(new { kind, actor, command.ExpectedVersion, Template = template });
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:InvitationTemplate:" + kind);
        await WorkflowTools.LockAsync(db, "Journal:InvitationTemplateRequest:" + command.RequestId);
        var prior = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == command.RequestId);
        if (prior != null)
        {
            if (prior.Kind != "InvitationTemplateCommand" || prior.UserId != actor) throw new InvalidOperationException("Mã lưu mẫu đã dùng cho yêu cầu khác.");
            using var payload = JsonDocument.Parse(prior.Payload);
            if (payload.RootElement.GetProperty("Fingerprint").GetString() != fingerprint) throw new InvalidOperationException("Mã lưu mẫu đã dùng cho nội dung khác.");
            return payload.RootElement.GetProperty("Document").Deserialize<InvitationTemplateDocument>()!;
        }
        var current = await InvitationTemplateStore.Current(db, kind);
        if ((current?.Id ?? Guid.Empty) != command.ExpectedVersion)
            throw new InvalidOperationException("Mẫu thư đã được người khác cập nhật. Đóng rồi mở lại để xem mẫu mới.");
        var old = await db.WorkflowRecords.SingleOrDefaultAsync(r => r.Kind == InvitationTemplateStore.RecordKind && r.State == kind);
        if (old != null) old.State = "History:" + kind;
        string name = await db.NguoiDungs.Where(u => u.MaNguoiDung == actor).Select(u => u.HoTen).SingleAsync();
        var version = new InvitationTemplateVersion(Guid.NewGuid(), kind, template, actor, name, DateTime.UtcNow);
        db.WorkflowRecords.Add(new WorkflowRecord { Id = version.Id, UserId = actor, Kind = InvitationTemplateStore.RecordKind,
            State = kind, Payload = JsonSerializer.Serialize(version), CreatedUtc = version.AtUtc, UpdatedUtc = version.AtUtc });
        await db.SaveChangesAsync();
        var document = await ReadInvitationTemplate(kind, actor);
        db.WorkflowRecords.Add(new WorkflowRecord { Id = command.RequestId, UserId = actor, Kind = "InvitationTemplateCommand",
            State = "Saved", Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = document }) });
        await db.SaveChangesAsync(); await tx.CommitAsync();
        return document;
    }
    public async Task<InvitationText> PrepareInvitationTemplateTest(string kind, int actor, TestInvitationTemplate command)
    {
        await MailOperator(actor);
        if (command.WorkRole != "EIC" || !ReviewerInvitationTemplate.IsKind(kind)) throw new UnauthorizedAccessException();
        var text = ReviewerInvitationTemplate.Render(command.Template, ReviewerInvitationTemplate.Sample(settings.Value.PublicWebBaseUrl, kind));
        return new("[THƯ THỬ] " + text.Subject, "Đây là thư thử với dữ liệu minh họa, không tạo lời mời phản biện thật.\n\n" + text.Body);
    }
}
