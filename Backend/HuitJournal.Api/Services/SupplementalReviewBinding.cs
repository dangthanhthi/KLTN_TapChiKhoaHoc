using System.Text.Json;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

internal static class SupplementalReviewBinding
{
    internal const string Kind = "SupplementalReviewPlan";
    internal static SupplementalReviewPlan Read(WorkflowRecord row) => JsonSerializer.Deserialize<SupplementalReviewPlan>(row.Payload)! with { State = row.State };
    internal static async Task<SupplementalReviewPlan?> Latest(QLTapChiKhoaHocContext db, int articleId)
    {
        var row = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == Kind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync();
        return row == null ? null : Read(row);
    }
    internal static async Task<SupplementalReviewPlan?> Find(QLTapChiKhoaHocContext db, PhanCongPhanBien assignment)
    {
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == assignment.MaBaiBao && r.Kind == Kind
            && (r.State == "Invited" || r.State == "Completed" || r.State == "Cancelled")).ToListAsync();
        return rows.Select(Read).SingleOrDefault(p => p.AssignmentId == assignment.MaPhanCong && p.Draft.ReviewerId == assignment.MaNguoiDung);
    }
    internal static bool BlocksDecision(SupplementalReviewPlan? plan) => plan?.State is "PendingEic" or "Approved" or "Invited";
    internal static async Task<(string Path, string Name, Guid? WorkflowId)?> Resolve(QLTapChiKhoaHocContext db, string root, int articleId, SupplementalReviewFile file)
    {
        string? stored = null, name = null; Guid? workflowId = null;
        if (file.Key.StartsWith("source-", StringComparison.Ordinal) && int.TryParse(file.Key[7..], out int sourceId))
        {
            var source = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == articleId && f.MaThuMuc == sourceId
                && (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh"));
            stored = source?.DuongDan; name = source == null ? null : "BanThaoAnDanh" + Path.GetExtension(source.TenThuMuc).ToLowerInvariant();
        }
        else if (file.Key.StartsWith("workflow-", StringComparison.Ordinal) && Guid.TryParse(file.Key[9..], out Guid id))
        {
            var source = await db.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f => f.Id == id && f.ArticleId == articleId
                && (f.Kind == "RereviewManuscript" || f.Kind == "RereviewResponse"));
            stored = source?.Path; name = source?.Name; workflowId = source?.Id;
        }
        if (stored == null || await RereviewAssignmentBinding.Hash(root, stored) != file.Hash) return null;
        var path = UploadStoragePaths.ResolveExistingFile(root, stored);
        return path == null ? null : (path, name!, workflowId);
    }
    internal static async Task<bool> Valid(QLTapChiKhoaHocContext db, string root, SupplementalReviewPlan plan, bool current = true)
    {
        var basis = plan.Basis;
        foreach (var file in basis.Files) if (await Resolve(db, root, basis.ArticleId, file) == null) return false;
        var source = await db.ThuMucBaiBaos.AsNoTracking().SingleOrDefaultAsync(f => f.MaBaiBao == basis.ArticleId && f.MaThuMuc == basis.SourceFileId);
        if (source == null || await RereviewAssignmentBinding.Hash(root, source.DuongDan) != basis.SourceHash) return false;
        if (!current) return true;
        var parent = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == basis.ArticleId
            && (r.Kind == "InitialReviewProposal" || r.Kind == "RevisionProposal"))
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync();
        if (parent?.Id != basis.ProposalId || parent.Kind != basis.ProposalKind || Convert.ToBase64String(parent.RowVersion) != plan.ParentVersion
            || parent.State is not ("PendingEic" or "AdditionalReviewRequired")) return false;
        using var json = JsonDocument.Parse(parent.Payload);
        if (json.RootElement.GetProperty("BasisHash").GetString() != basis.ProposalBasisHash) return false;
        if (!await db.BaiBaos.AnyAsync(a => a.MaBaiBao == basis.ArticleId && a.TieuDe == basis.Title
                && (a.TrangThai == "Đang phản biện" || a.TrangThai == "Chờ quyết định" || a.TrangThai == "Đã gửi bản sửa"))
            || await db.WorkflowRecords.AnyAsync(r => r.ArticleId == basis.ArticleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))))) return false;
        var submission = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == basis.ArticleId && r.Kind == "AuthorRevision")
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).Select(r => (Guid?)r.Id).FirstOrDefaultAsync();
        if (submission != basis.SubmissionId || await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == basis.ArticleId && p.SoVong > basis.Round)) return false;
        var latestSource = await db.ThuMucBaiBaos.AsNoTracking().Where(f => f.MaBaiBao == basis.ArticleId
            && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa"))
            .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).Select(f => f.MaThuMuc).FirstOrDefaultAsync();
        if (latestSource != basis.SourceFileId) return false;
        if (basis.ProposalKind == "InitialReviewProposal")
        {
            var preparation = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == basis.ArticleId && r.Kind == "ReviewPreparation");
            var approval = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == basis.ArticleId && r.Kind == "ScreeningDossier");
            var recovered = await LegacyReviewRecoveryBinding.Current(db, root, basis.ArticleId);
            var parentEvidence = JsonSerializer.Deserialize<InitialReviewProposal>(parent.Payload)!.Evidence;
            if (parentEvidence.LegacyRecoveryId.HasValue)
            {
                if (recovered == null || recovered.Value.Record.Id != parentEvidence.LegacyRecoveryId || preparation == null
                    || Convert.ToBase64String(preparation.RowVersion) != basis.PreparationVersion
                    || Convert.ToBase64String(recovered.Value.Record.RowVersion) != basis.ApprovalVersion) return false;
            }
            else if (preparation == null || approval == null || preparation.State != "InvitationsQueued" || approval.State != "ApprovedForReview"
                || Convert.ToBase64String(preparation.RowVersion) != basis.PreparationVersion || Convert.ToBase64String(approval.RowVersion) != basis.ApprovalVersion) return false;
        }
        int[] ids = basis.SourceReviews.Select(r => r.AssignmentId).ToArray();
        var reports = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == basis.ArticleId && p.SoVong == basis.Round
            && ids.Contains(p.MaPhanCong) && p.TrangThai == "Đã đánh giá" && p.PhieuDanhGia != null)
            .OrderBy(p => p.MaPhanCong).Select(p => new RevisionSourceReview(p.MaPhanCong, p.MaNguoiDung, p.ChuyenGia.HoTen,
                p.PhieuDanhGia!.MaPhieu, p.PhieuDanhGia.KienNghi, p.PhieuDanhGia.NhanXetChoTacGia,
                p.PhieuDanhGia.NhanXetBaoMat, p.PhieuDanhGia.NgayDanhGia)).ToListAsync();
        if (!reports.SequenceEqual(basis.SourceReviews.OrderBy(r => r.AssignmentId))) return false;
        return !await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == basis.ArticleId && p.SoVong == basis.Round
            && !ids.Contains(p.MaPhanCong) && p.MaPhanCong != plan.AssignmentId
            && (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"));
    }
    internal static async Task<bool> ReviewerValid(QLTapChiKhoaHocContext db, string root, PhanCongPhanBien assignment, SupplementalReviewPlan plan)
        => plan.State == "Invited" && plan.ApprovedBy.HasValue && plan.ApprovedBy != assignment.MaNguoiDung
            && plan.EditorId != assignment.MaNguoiDung && plan.Basis.Round == assignment.SoVong
            && await RereviewAssignmentBinding.ReviewerEligible(db, assignment) && await Valid(db, root, plan);
    internal static async Task Complete(QLTapChiKhoaHocContext db, BaiBao article, PhanCongPhanBien assignment)
    {
        var plan = await Find(db, assignment);
        if (plan?.State != "Invited") return;
        var row = await db.WorkflowRecords.SingleAsync(r => r.Id == plan.Id);
        row.State = "Completed"; row.UpdatedUtc = DateTime.UtcNow;
        row.Payload = JsonSerializer.Serialize(plan with { State = row.State, CompletedAtUtc = DateTime.UtcNow });
        string old = article.TrangThai; article.TrangThai = "Chờ quyết định";
        db.LichSuTrangThais.Add(new() { MaBaiBao = article.MaBaiBao, TrangThaiCu = old, TrangThaiMoi = article.TrangThai,
            NgayChuyen = WorkflowTools.VietnamNow, GhiChu = "Đã nhận phiếu phản biện bổ sung. Biên tập viên tổng hợp lại hồ sơ để trình Tổng biên tập." });
        db.ThongBaos.Add(new() { MaNguoiDung = plan.EditorId, MaBaiBao = article.MaBaiBao, VaiTroScope = "Chung",
            LoaiSuKien = "SupplementalReviewCompleted", TieuDe = "Đã nhận phản biện bổ sung", NoiDung = "Biên tập viên tổng hợp lại toàn bộ phiếu và trình Tổng biên tập.",
            LienKetDieuHuong = "supplemental-review:" + article.MaBaiBao, NgayTaoUtc = DateTime.UtcNow });
        await db.SaveChangesAsync();
    }
}
