using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    internal sealed record ReleaseSchedule(int IssueId, Guid SubmissionId, Guid CommandId, string Note);
    private async Task<WorkflowRecord?> CurrentReleaseSchedule(int issueId, Guid submissionId)
    {
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == "IssueReleaseSchedule" && r.State == "Pending")
            .OrderByDescending(r => r.CreatedUtc).ToListAsync();
        foreach (var row in rows)
        {
            try { if (WorkflowTools.Read<ReleaseSchedule>(row) is { } plan && plan.IssueId == issueId && plan.SubmissionId == submissionId) return row; }
            catch (JsonException) { /* Malformed schedules are reported by the worker, not by unrelated dossier reads. */ }
        }
        return null;
    }
    private Task SaveReleaseSchedule(int id, int actor, IssueReleaseSnapshot snapshot, string note)
    {
        if (snapshot.CurrentContents?.PlannedDate is not DateTime due || due <= WorkflowTools.VietnamNow || snapshot.Submission == null)
            throw new InvalidOperationException("Chọn ngày phát hành trong tương lai trước khi trình duyệt hồ sơ.");
        db.WorkflowRecords.Add(new WorkflowRecord { Kind = "IssueReleaseSchedule", State = "Pending", UserId = actor,
            UpdatedUtc = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(due, DateTimeKind.Unspecified), WorkflowTools.VietnamZone),
            Payload = JsonSerializer.Serialize(new ReleaseSchedule(id, snapshot.Submission.Id, Guid.NewGuid(), note)) });
        return Task.CompletedTask;
    }
    private async Task FinishReleaseSchedules(int issueId, string state)
    {
        var rows = await db.WorkflowRecords.Where(r => r.Kind == "IssueReleaseSchedule" && r.State == "Pending").ToListAsync();
        foreach (var row in rows)
        {
            try { if (WorkflowTools.Read<ReleaseSchedule>(row)?.IssueId == issueId) { row.State = state; row.UpdatedUtc = DateTime.UtcNow; } }
            catch (JsonException) { }
        }
    }
    public async Task RunScheduledReleases(DateTime? createdFromUtc = null)
    {
        var ids = await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == "IssueReleaseSchedule" && r.State == "Pending"
            && r.UpdatedUtc <= DateTime.UtcNow && (!createdFromUtc.HasValue || r.CreatedUtc >= createdFromUtc.Value))
            .OrderBy(r => r.UpdatedUtc).Select(r => r.Id).Take(10).ToListAsync();
        foreach (var id in ids)
        {
            try
            {
                await using var tx = await db.Database.BeginTransactionAsync();
                await WorkflowTools.LockAsync(db, "Journal:IssueComposition");
                var record = await db.WorkflowRecords.SingleAsync(r => r.Id == id);
                if (record.State != "Pending") { await tx.CommitAsync(); continue; }
                var plan = WorkflowTools.Read<ReleaseSchedule>(record) ?? throw new InvalidOperationException("Lịch phát hành không còn hợp lệ.");
                var before = await ReadIssueRelease(plan.IssueId, record.UserId ?? 0, "EIC");
                if (before.Submission?.Id != plan.SubmissionId || !before.Access.CanPublish)
                    throw new InvalidOperationException("Hồ sơ đã thay đổi hoặc chưa đủ điều kiện phát hành. Tổng biên tập cần kiểm tra lại.");
                await WriteIssueRelease(plan.IssueId, record.UserId!.Value, new IssueReleaseCommand { RequestId = plan.CommandId,
                    ExpectedRevision = before.Revision, WorkRole = "EIC", Action = "Publish", ContentsChecked = true,
                    PreparationVersionId = before.Submission.Contents.Id, SubmissionId = before.Submission.Id,
                    Note = plan.Note.Length > 1900 ? plan.Note[..1900] + "\nPhát hành theo lịch đã hẹn." : plan.Note + "\nPhát hành theo lịch đã hẹn." });
                record.State = "Published"; record.UpdatedUtc = DateTime.UtcNow;
                await db.SaveChangesAsync(); await tx.CommitAsync();
            }
            catch (Exception ex) when (ex is InvalidOperationException or UnauthorizedAccessException or KeyNotFoundException or JsonException)
            {
                // The publication transaction is already rolled back. Record only
                // the validation failure in a new transaction, never partial changes.
                db.ChangeTracker.Clear();
                await using var tx = await db.Database.BeginTransactionAsync();
                await WorkflowTools.LockAsync(db, "Journal:IssueComposition");
                var record = await db.WorkflowRecords.SingleAsync(r => r.Id == id);
                if (record.State == "Pending")
                {
                    record.State = "Failed"; record.UpdatedUtc = DateTime.UtcNow;
                    db.WorkflowRecords.Add(new WorkflowRecord { UserId = record.UserId, Kind = "IssueReleaseScheduleError", State = "Failed",
                        Payload = JsonSerializer.Serialize(new { ScheduleId = id, Message = ex.Message }) });
                    if (record.UserId.HasValue) db.ThongBaos.Add(new ThongBao { MaNguoiDung = record.UserId.Value,
                        VaiTroScope = "Chung", LoaiSuKien = "IssueRelease", TieuDe = "Chưa phát hành được số đã hẹn",
                        NoiDung = ex.Message.Length > 1000 ? ex.Message[..1000] : ex.Message,
                        LienKetDieuHuong = "", NgayTaoUtc = DateTime.UtcNow });
                    await db.SaveChangesAsync();
                }
                await tx.CommitAsync();
            }
        }
    }
}
