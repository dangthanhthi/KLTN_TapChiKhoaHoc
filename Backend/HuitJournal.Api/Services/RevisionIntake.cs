using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private sealed record RevisionSubmission(int SourceReviewRound, int RevisionRound, int ResponseFileId,
        string Summary, int? PreviousFileId = null, int? CleanFileId = null, int? TrackedFileId = null, Guid? DecisionId = null);

    public async Task<RevisionIntakeSnapshot> ReadRevisionIntake(int articleId, int actor, string workRole)
    {
        var article = await ScreeningActor(articleId, actor, workRole);
        var submissions = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AuthorRevision")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var receipt = submissions.FirstOrDefault();
        var files = await db.ThuMucBaiBaos.AsNoTracking().Where(f => f.MaBaiBao == articleId)
            .OrderBy(f => f.SoVong).ThenBy(f => f.MaThuMuc).ToListAsync();
        var missing = new List<string>();
        RevisionSubmission? submission = null;
        try { if (receipt != null && receipt.UserId == article.MaNguoiDung && receipt.State == "Submitted") submission = JsonSerializer.Deserialize<RevisionSubmission>(receipt.Payload); }
        catch (JsonException) { }
        if (submission == null) missing.Add("Chưa có lần nộp bản sửa được xác minh.");
        bool validRound = submission != null && submission.SourceReviewRound >= 1 && submission.RevisionRound > submission.SourceReviewRound;
        if (submission != null && !validRound) missing.Add("Vòng nhận xét nguồn và số bản sửa chưa khớp.");
        bool FileValid(int? id, string kind, bool previous = false) => id.HasValue && files.Any(f =>
            f.MaThuMuc == id && (previous ? f.LoaiThuMuc is "Bản thảo gốc" or "Bản chỉnh sửa" : f.LoaiThuMuc == kind)
            && (previous ? f.SoVong < submission!.RevisionRound : f.SoVong == submission!.RevisionRound)
            && f.KichThuoc > 0 && UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, f.DuongDan) != null);
        if (submission != null)
        {
            if (!FileValid(submission.PreviousFileId, "", true)) missing.Add("Chưa xác minh được file nguồn trước lần sửa này.");
            if (!FileValid(submission.CleanFileId, "Bản chỉnh sửa")) missing.Add("Chưa xác minh được bản sửa sạch thuộc lần nộp.");
            if (!FileValid(submission.ResponseFileId, "Bản giải trình BM-03")) missing.Add("Thiếu hoặc không đọc được giải trình BM-03 của lần nộp.");
            if (submission.TrackedFileId.HasValue && !FileValid(submission.TrackedFileId, "Bản đánh dấu sửa đổi")) missing.Add("Bản đánh dấu sửa đổi không khớp lần nộp.");
        }
        var completedRereview = await CompletedRereview(articleId, receipt?.Id);
        int sourceRound = completedRereview?.Package.TargetReviewRound ?? submission?.SourceReviewRound ?? 0;
        var reviews = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == articleId
            && p.SoVong == sourceRound && p.TrangThai == "Đã đánh giá" && p.PhieuDanhGia != null)
            .OrderBy(p => p.MaPhanCong).Select(p => new RevisionSourceReview(p.MaPhanCong, p.MaNguoiDung, p.ChuyenGia.HoTen,
                p.PhieuDanhGia!.MaPhieu, p.PhieuDanhGia.KienNghi, p.PhieuDanhGia.NhanXetChoTacGia,
                p.PhieuDanhGia.NhanXetBaoMat, p.PhieuDanhGia.NgayDanhGia)).ToListAsync();
        if (validRound && reviews.Count == 0) missing.Add("Chưa có phiếu đã nộp của vòng nhận xét nguồn.");
        var decisions = await db.LichSuTrangThais.AsNoTracking().Where(h => h.MaBaiBao == articleId && h.TrangThaiMoi == "Chờ chỉnh sửa")
            .OrderBy(h => h.NgayChuyen).ThenBy(h => h.MaLichSu).Select(h => new RevisionIntakeDecision(h.MaLichSu,
                h.MaNguoiThucHien, h.NguoiThucHien == null ? null : h.NguoiThucHien.HoTen,
                h.TrangThaiCu ?? "", h.TrangThaiMoi, h.ThongBaoChoTacGia, h.NgayChuyen)).ToListAsync();
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "RevisionIntakeCheck")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var checks = rows.Select(r => JsonSerializer.Deserialize<RevisionIntakeCheck>(r.Payload)!).ToArray();
        bool withdrawal = await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))));
        bool proposalLocked = await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && r.Kind == RevisionProposalKind
            && (r.State == "PendingEic" || r.State == "RereviewRequired" && completedRereview == null));
        var supplemental = await SupplementalReviewBinding.Latest(db, articleId);
        proposalLocked |= SupplementalReviewBinding.BlocksDecision(supplemental);
        string? block = workRole != "Editor" ? "Tổng biên tập chỉ xem kết quả kiểm tra bản sửa."
            : withdrawal ? "Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra."
            : proposalLocked ? "Tờ trình đang chờ Tổng biên tập hoặc chờ tổ chức tái phản biện. Kết quả đối chiếu đã khóa."
            : article.TrangThai is not ("Chờ quyết định" or "Đã gửi bản sửa") ? "Bài không ở bước kiểm tra bản sửa đã nhận."
            : missing.Count > 0 ? "Hồ sơ chưa đủ bằng chứng đúng lần nộp. Chỉ xem và đối soát."
            : null;
        var fileRows = files.Select(f => new RevisionIntakeFile(f.MaThuMuc, f.TenThuMuc, f.LoaiThuMuc, f.SoVong, f.KichThuoc,
            f.MaThuMuc == submission?.PreviousFileId ? "Previous" : f.MaThuMuc == submission?.CleanFileId ? "Clean"
            : f.MaThuMuc == submission?.ResponseFileId ? "Response" : f.MaThuMuc == submission?.TrackedFileId ? "Tracked" : "History")).ToArray();
        string revision = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
            article.TrangThai, Receipt = receipt == null ? null : Convert.ToBase64String(receipt.RowVersion),
            Files = fileRows, Missing = missing, Reviews = reviews, Decisions = decisions, Checks = checks, withdrawal, workRole,
            SupplementalId = supplemental?.Id, SupplementalState = supplemental?.State }))));
        string stage = receipt == null ? "NoSubmission" : withdrawal ? "Paused" : missing.Count > 0 ? "Unverified"
            : checks.Any(c => c.SubmissionId == receipt.Id) ? "Checked" : "Received";
        return new(articleId, $"JST-{articleId:D4}", article.TieuDe, article.TrangThai, stage, revision,
            receipt?.Id, sourceRound, submission?.RevisionRound ?? 0,
            submission?.PreviousFileId, submission?.CleanFileId, submission?.ResponseFileId, submission?.TrackedFileId,
            receipt == null ? null : DateTime.SpecifyKind(receipt.CreatedUtc, DateTimeKind.Utc), submission?.Summary ?? "", missing, fileRows, reviews, decisions, checks,
            new(true, block == null, true, false, false, false, block,
                "Lưu đối chiếu nội bộ trước khi lập tờ trình bản sửa. Tái phản biện cần quyết định Tổng biên tập và gói file riêng."));
    }

    public async Task<RevisionIntakeSnapshot> WriteRevisionIntake(int articleId, int actor, RevisionIntakeCommand dto)
    {
        Validate(dto);
        if (dto.WorkRole != "Editor") throw new UnauthorizedAccessException();
        if (dto.RequestId == Guid.Empty || dto.SubmissionId == Guid.Empty || dto.Action != "SaveCheck"
            || dto.Outcome is not ("Complete" or "NeedsSupplement" or "NeedsEicClarification"))
            throw new ArgumentException("Thao tác hoặc kết luận kiểm tra bản sửa không hợp lệ.");
        string fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new { articleId, actor, dto }))));
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        await ScreeningActor(articleId, actor, dto.WorkRole);
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == dto.RequestId);
        if (receipt != null)
        {
            using var json = JsonDocument.Parse(receipt.Payload);
            if (receipt.ArticleId != articleId || receipt.UserId != actor || receipt.Kind != "RevisionIntakeCommand"
                || json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return json.RootElement.GetProperty("Document").Deserialize<RevisionIntakeSnapshot>()!;
        }
        var before = await ReadRevisionIntake(articleId, actor, dto.WorkRole);
        if (dto.ExpectedRevision != before.Revision || dto.SubmissionId != before.SubmissionId) throw new DbUpdateConcurrencyException();
        if (!before.Access.CanSaveCheck) throw new InvalidOperationException(before.Access.BlockReason);
        string findings = dto.Findings.Trim();
        if (findings.Length < 10) throw new ArgumentException("Nhập nhận xét đối chiếu từ 10 đến 4000 ký tự.");
        if (dto.Outcome == "Complete" && (!dto.FilesChecked || !dto.ResponseChecked || !dto.CommentsCompared))
            throw new ArgumentException("Kiểm tra bản sửa, giải trình và đối chiếu nhận xét trước khi ghi nhận đủ nội dung.");
        var checkId = Guid.NewGuid();
        var check = new RevisionIntakeCheck(checkId, dto.SubmissionId, actor,
            (await db.NguoiDungs.FindAsync(actor))!.HoTen, DateTime.UtcNow,
            new(dto.FilesChecked, dto.ResponseChecked, dto.CommentsCompared, dto.Outcome, findings));
        db.WorkflowRecords.Add(new() { Id = checkId, ArticleId = articleId, UserId = actor, Kind = "RevisionIntakeCheck",
            State = "Saved", Payload = JsonSerializer.Serialize(check) });
        await db.SaveChangesAsync();
        var after = await ReadRevisionIntake(articleId, actor, dto.WorkRole);
        db.WorkflowRecords.Add(new() { Id = dto.RequestId, ArticleId = articleId, UserId = actor, Kind = "RevisionIntakeCommand",
            State = "Succeeded", Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = after }) });
        await db.SaveChangesAsync(); await tx.CommitAsync();
        return after;
    }
}
