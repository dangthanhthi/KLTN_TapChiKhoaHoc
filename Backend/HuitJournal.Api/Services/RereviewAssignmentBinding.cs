using System.Security.Cryptography;
using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

// A reviewer receives only the two files pinned when their assignment was created.
internal static class RereviewAssignmentBinding
{
    internal const string Kind = "RereviewAssignmentPlan";
    internal static RereviewAssignmentPlan Read(WorkflowRecord row) => JsonSerializer.Deserialize<RereviewAssignmentPlan>(row.Payload)! with { State = row.State };
    internal static async Task<RereviewAssignmentPlan?> Find(QLTapChiKhoaHocContext db, PhanCongPhanBien assignment)
    {
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == assignment.MaBaiBao && r.Kind == Kind && r.State == "Invited").ToListAsync();
        return rows.Select(Read).SingleOrDefault(p => p.Package.TargetReviewRound == assignment.SoVong
            && p.Assignments.Any(a => a.AssignmentId == assignment.MaPhanCong && a.ReviewerId == assignment.MaNguoiDung));
    }
    internal static async Task<string?> Hash(string root, string? storedPath)
    {
        var path = storedPath == null ? null : UploadStoragePaths.ResolveExistingFile(root, storedPath);
        if (path == null) return null;
        await using var stream = File.OpenRead(path); return Convert.ToHexString(await SHA256.HashDataAsync(stream));
    }
    internal static async Task<bool> Valid(QLTapChiKhoaHocContext db, string root, int articleId, RereviewAssignmentPlan plan, bool current = true)
    {
        var package = plan.Package;
        var files = await db.WorkflowFiles.AsNoTracking().Where(f => f.ArticleId == articleId && f.RecordId == package.Id).ToListAsync();
        var manuscript = files.SingleOrDefault(f => f.Id == package.ManuscriptFileId && f.Kind == "RereviewManuscript");
        var response = files.SingleOrDefault(f => f.Id == package.AnonymousResponseFileId && f.Kind == "RereviewResponse");
        if (manuscript == null || response == null || await Hash(root, manuscript.Path) != package.ManuscriptHash
            || await Hash(root, response.Path) != package.ResponseHash) return false;
        if (!current) return true;
        if (plan.Assignments.Count > 0)
        {
            int[] assignmentIds = plan.Assignments.Select(a => a.AssignmentId).ToArray();
            if (await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == articleId && p.SoVong == package.TargetReviewRound && !assignmentIds.Contains(p.MaPhanCong))) return false;
        }
        if (await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))))) return false;
        var submission = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == "AuthorRevision")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync();
        var decision = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal"))
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync();
        if (submission?.Id != package.SubmissionId || decision?.Id != package.DecisionId
            || Convert.ToBase64String(submission.RowVersion) != plan.SubmissionVersion || Convert.ToBase64String(decision.RowVersion) != plan.DecisionVersion) return false;
        var clean = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == articleId && f.MaThuMuc == package.CleanFileId);
        var originalResponse = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == articleId && f.MaThuMuc == package.ResponseFileId);
        return await Hash(root, clean?.DuongDan) == plan.CleanHash && await Hash(root, originalResponse?.DuongDan) == plan.SourceResponseHash;
    }
    internal static async Task<bool> ReviewerEligible(QLTapChiKhoaHocContext db, PhanCongPhanBien assignment)
    {
        var user = await db.NguoiDungs.AsNoTracking().SingleAsync(u => u.MaNguoiDung == assignment.MaNguoiDung);
        return user.TrangThai && await db.NguoiDungVaiTros.AnyAsync(r => r.MaNguoiDung == user.MaNguoiDung && r.VaiTro.TenVaiTro == "Chuyên gia phản biện")
            && await db.NguoiDungChuyenMons.AnyAsync(c => c.MaNguoiDung == user.MaNguoiDung
                && db.BaiBaos.Any(b => b.MaBaiBao == assignment.MaBaiBao && b.MaChuyenNganh == c.MaChuyenNganh))
            && !await db.BaiBaos.AnyAsync(b => b.MaBaiBao == assignment.MaBaiBao && (b.MaNguoiDung == user.MaNguoiDung
                || db.NguoiDungs.Any(a => a.MaNguoiDung == b.MaNguoiDung && (a.Email == user.Email || a.HoTen == user.HoTen))))
            && !await db.DongTacGias.AnyAsync(c => c.MaBaiBao == assignment.MaBaiBao && (c.MaNguoiDung == user.MaNguoiDung || c.Email == user.Email || c.HoTen == user.HoTen));
    }
    internal static async Task<WorkflowFile?> FileFor(QLTapChiKhoaHocContext db, string root, PhanCongPhanBien assignment, bool response)
    {
        var plan = await Find(db, assignment);
        if (plan == null || !await ReviewerEligible(db, assignment) || !await Valid(db, root, assignment.MaBaiBao, plan, false)) return null;
        Guid id = response ? plan.Package.AnonymousResponseFileId : plan.Package.ManuscriptFileId;
        return await db.WorkflowFiles.AsNoTracking().SingleAsync(f => f.Id == id && f.RecordId == plan.Package.Id);
    }
}
