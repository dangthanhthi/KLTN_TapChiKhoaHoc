using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using HuitJournal.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Controllers;

public partial class SoTapChiController
{
    public sealed record MissingCoverRepairCommand(Guid RequestId, string ExpectedRevision,
        int SourceDraftIssueId, Guid ExpectedUploadId, bool MissingCoverConfirmed, string Note);

    private sealed record MissingCoverState(int IssueId, string Title, string Revision, bool CanRepair, string? BlockReason);

    [HttpGet("{id:int}/cover-repair"), Authorize(Roles = "Tổng biên tập")]
    public async Task<IActionResult> ReadMissingCoverRepair(int id)
    {
        if (await CoverRepairChief() == null) return Forbid();
        var state = await MissingCoverSnapshot(id);
        return state == null ? NotFound() : Ok(state);
    }

    [HttpPost("{id:int}/cover-repair"), Authorize(Roles = "Tổng biên tập")]
    public async Task<IActionResult> RepairMissingPublishedCover(int id, MissingCoverRepairCommand command)
    {
        int? actor = await CoverRepairChief();
        if (actor == null) return Forbid();
        if (command.RequestId == Guid.Empty || command.ExpectedUploadId == Guid.Empty ||
            command.SourceDraftIssueId <= 0 || command.SourceDraftIssueId == id ||
            command.ExpectedRevision?.Length != 64 || !command.MissingCoverConfirmed ||
            string.IsNullOrWhiteSpace(command.Note) || command.Note.Trim().Length < 10 || command.Note.Length > 1000)
            return BadRequest(new { message = "Xác nhận số đang thiếu bìa, chọn bản nháp có ảnh đã tải lên và ghi lý do bổ sung." });

        string fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { id, actor, command }))));
        await using var transaction = await _context.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(_context, "Journal:IssueComposition");
        var prior = await _context.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == command.RequestId);
        if (prior != null)
        {
            if (prior.Kind != "PublishedIssueCoverRepair" || prior.UserId != actor)
                return Conflict(new { message = "Mã thao tác đã được dùng." });
            using var payload = JsonDocument.Parse(prior.Payload);
            if (payload.RootElement.GetProperty("Fingerprint").GetString() != fingerprint)
                return Conflict(new { message = "Mã thao tác đã dùng cho nội dung khác." });
            return Ok(payload.RootElement.GetProperty("Result").Clone());
        }

        var state = await MissingCoverSnapshot(id);
        if (state == null) return NotFound();
        if (!state.CanRepair || state.Revision != command.ExpectedRevision)
            return Conflict(new { message = state.BlockReason ?? "Hồ sơ đã thay đổi. Đọc lại trước khi bổ sung bìa." });

        var published = await _soTapChiService.GetIssueDetailAsync(id);
        if (!string.IsNullOrWhiteSpace(published?.AnhBiaUrl))
        {
            string legacyPath = published.AnhBiaUrl;
            if (!legacyPath.StartsWith("assets/images/", StringComparison.Ordinal) || legacyPath.Contains("..", StringComparison.Ordinal) ||
                !Uri.TryCreate(_publicWebBaseUrl.TrimEnd('/') + "/", UriKind.Absolute, out var origin) ||
                (origin.Scheme != "https" && !origin.IsLoopback))
                return Conflict(new { message = "Chưa xác minh được ảnh bìa hiện tại. Không thay ảnh đã phát hành." });
            try
            {
                using var handler = new HttpClientHandler { AllowAutoRedirect = false };
                using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(8) };
                using var request = new HttpRequestMessage(HttpMethod.Head, new Uri(origin, legacyPath));
                using var response = await http.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, HttpContext.RequestAborted);
                if (response.StatusCode != System.Net.HttpStatusCode.NotFound)
                    return Conflict(new { message = "Ảnh bìa cũ còn truy cập được hoặc chưa xác minh được việc thiếu file. Không thay ảnh." });
            }
            catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
            {
                return Conflict(new { message = "Chưa xác minh được file bìa cũ. Thử lại khi kết nối hoạt động." });
            }
        }

        var source = await _context.SoTapChis.AsNoTracking().SingleOrDefaultAsync(s => s.MaSoTapChi == command.SourceDraftIssueId);
        if (source == null || source.TrangThai is not ("Đang biên tập" or "Yêu cầu chỉnh sửa" or "Cần chỉnh sửa"))
            return Conflict(new { message = "Ảnh cần được chuẩn bị trong một số nháp có thể chỉnh sửa." });
        var sourceBinding = await _context.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r =>
            r.Id == IssueCoverStore.BindingId(source.MaSoTapChi) && r.Kind == IssueCoverStore.BindingKind);
        var binding = sourceBinding == null ? null : JsonSerializer.Deserialize<IssueCoverStore.Binding>(sourceBinding.Payload);
        if (binding?.UploadId != command.ExpectedUploadId || string.IsNullOrWhiteSpace(binding.Url))
            return Conflict(new { message = "Ảnh của số nháp đã thay đổi. Đọc lại và chọn đúng ảnh." });
        var uploadRecord = await _context.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r =>
            r.Id == command.ExpectedUploadId && r.Kind == IssueCoverStore.UploadKind);
        var upload = uploadRecord == null ? null : JsonSerializer.Deserialize<IssueCoverStore.Upload>(uploadRecord.Payload);
        if (upload == null || upload.Url != binding.Url ||
            upload.FileName != command.ExpectedUploadId.ToString("N") + Path.GetExtension(upload.FileName) ||
            Path.GetExtension(upload.FileName) is not (".png" or ".jpg" or ".svg") ||
            !System.IO.File.Exists(Path.Combine(UploadStoragePaths.GetRoot(_env.ContentRootPath), "issue-covers", upload.FileName)))
            return Conflict(new { message = "Không tìm thấy file ảnh bìa đã lưu. Tải lại ảnh trong số nháp." });

        await IssueCoverStore.Set(_context, id, actor.Value, upload);
        var result = new { success = true, issueId = id, anhBiaUrl = upload.Url, repairId = command.RequestId };
        _context.WorkflowRecords.Add(new WorkflowRecord {
            Id = command.RequestId, UserId = actor, Kind = "PublishedIssueCoverRepair", State = "Completed",
            Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, IssueId = id, state.Title,
                PreviousRevision = state.Revision, SourceDraftIssueId = source.MaSoTapChi,
                UploadId = command.ExpectedUploadId, Note = command.Note.Trim(), Result = result })
        });
        await _context.SaveChangesAsync();
        await transaction.CommitAsync();
        return Ok(result);
    }

    private async Task<int?> CoverRepairChief()
    {
        if (!User.IsInRole("Tổng biên tập") || !int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out int actor)) return null;
        return await _context.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai &&
            u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Tổng biên tập")) ? actor : null;
    }

    private async Task<MissingCoverState?> MissingCoverSnapshot(int id)
    {
        var issue = await _context.SoTapChis.AsNoTracking().Where(s => s.MaSoTapChi == id)
            .Select(s => new { s.MaSoTapChi, s.TenSo, s.Tap, s.So, s.Nam, s.TrangThai, s.NgayPhatHanh }).SingleOrDefaultAsync();
        if (issue == null) return null;
        var current = await _context.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r =>
            r.Id == IssueCoverStore.BindingId(id) && r.Kind == IssueCoverStore.BindingKind);
        var cover = current == null ? null : JsonSerializer.Deserialize<IssueCoverStore.Binding>(current.Payload);
        bool published = issue.TrangThai is "Đã xuất bản" or "Đã phát hành";
        bool missing = string.IsNullOrWhiteSpace(cover?.Url);
        string revision = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
            Issue = issue, Cover = current?.Payload, UpdatedUtc = current?.UpdatedUtc
        }))));
        return new(id, issue.TenSo, revision, published && missing,
            !published ? "Chỉ bổ sung bìa còn thiếu cho số đã phát hành; số nháp dùng chức năng lưu hiện tại."
                : !missing ? "Số đã có ảnh bìa được lưu; không dùng thao tác này để thay bìa." : null);
    }
}
