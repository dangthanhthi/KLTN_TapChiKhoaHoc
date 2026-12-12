using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    // Read-local evidence only. Never reused across requests or write transactions.
    private sealed class ProductionReadSet(string root, int actor,
        IReadOnlyList<BaiBao> articles, IReadOnlyList<WorkflowRecord> records,
        IReadOnlyList<ThuMucBaiBao> files, HashSet<int> conflicts, HashSet<int> active)
    {
        internal readonly Dictionary<int, BaiBao> Articles = articles.ToDictionary(a => a.MaBaiBao);
        private readonly ILookup<int, WorkflowRecord> _records = records.Where(r => r.ArticleId.HasValue)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => new System.Data.SqlTypes.SqlGuid(r.Id)).ToLookup(r => r.ArticleId!.Value);
        private readonly ILookup<int, ThuMucBaiBao> _files = files.OrderByDescending(f => f.NgayTaiLen)
            .ThenByDescending(f => f.MaThuMuc).ToLookup(f => f.MaBaiBao);
        private readonly Dictionary<int, Task<string?>> _hashes = new();
        internal WorkflowRecord[] Rows(int id, params string[] kinds) => _records[id].Where(r => kinds.Contains(r.Kind)).ToArray();
        internal WorkflowRecord? Latest(int id, params string[] kinds) => Rows(id, kinds).FirstOrDefault();
        internal ThuMucBaiBao? File(int id, int? file) => _files[id].SingleOrDefault(f => f.MaThuMuc == file);
        internal ThuMucBaiBao? Source(int id) => _files[id].FirstOrDefault(f => f.LoaiThuMuc is "Bản thảo gốc" or "Bản chỉnh sửa");
        internal ThuMucBaiBao? Pdf(int id) => _files[id].FirstOrDefault(f => f.LoaiThuMuc is "PDF thành phẩm" or "PDF Xuất bản");
        internal bool Conflict(int id) => !Articles.TryGetValue(id, out var article) || article.MaNguoiDung == actor || conflicts.Contains(id);
        internal bool Active(int id) => active.Contains(id);
        internal bool Held(int id) => HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows
            && _records[id].Any(r => r.Kind == "Withdrawal" && r.State == "Pending" || r.Kind == "ConcernHold" && r.State == "Active");
        internal SupplementalReviewPlan? Supplemental(int id) => Latest(id, SupplementalReviewBinding.Kind) is {} row ? SupplementalReviewBinding.Read(row) : null;
        internal Task<string?> Hash(int id, int? file)
        {
            var row = File(id, file);
            if (row == null) return Task.FromResult<string?>(null);
            if (!_hashes.TryGetValue(row.MaThuMuc, out var hash))
                _hashes[row.MaThuMuc] = hash = RereviewAssignmentBinding.Hash(root, row.DuongDan);
            return hash;
        }
    }

    private async Task<ProductionReadSet> LoadProductionReadSet(IReadOnlyList<BaiBao> articles, int actor, string email)
    {
        int[] ids = articles.Select(a => a.MaBaiBao).Distinct().ToArray();
        string[] kinds = [ProductionKind, "Proof", "InitialReviewProposal", "RevisionProposal", "AuthorRevision",
            "AcademicAcceptanceSource", "DOI", SupplementalReviewBinding.Kind, "Withdrawal", "ConcernHold"];
        var records = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId.HasValue && ids.Contains(r.ArticleId.Value) && kinds.Contains(r.Kind)).ToListAsync();
        var files = await db.ThuMucBaiBaos.AsNoTracking().Where(f => ids.Contains(f.MaBaiBao)).ToListAsync();
        var conflicts = await db.DongTacGias.AsNoTracking().Where(d => ids.Contains(d.MaBaiBao) && (d.MaNguoiDung == actor || d.Email == email))
            .Select(d => d.MaBaiBao).Distinct().ToListAsync();
        var active = await db.PhanCongPhanBiens.AsNoTracking().Where(p => ids.Contains(p.MaBaiBao)
            && (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá"))
            .Select(p => p.MaBaiBao).Distinct().ToListAsync();
        return new(env.ContentRootPath, actor, articles, records, files, conflicts.ToHashSet(), active.ToHashSet());
    }

    public async Task<IReadOnlyList<ProofProductionListSummary>> ReadProofProductionSummaries(int[] ids, int actor, string role)
    {
        if (ids.Length > 200 || ids.Any(id => id <= 0)) throw new ArgumentException("Yêu cầu tối đa 200 mã bài hợp lệ.");
        await IssuePreparationActor(actor, role);
        string email = (await db.NguoiDungs.AsNoTracking().SingleAsync(u => u.MaNguoiDung == actor)).Email;
        int[] unique = ids.Distinct().ToArray();
        var articles = await db.BaiBaos.AsNoTracking().Where(a => unique.Contains(a.MaBaiBao)).ToListAsync();
        var set = await LoadProductionReadSet(articles, actor, email);
        var result = new List<ProofProductionListSummary>();
        foreach (int id in unique)
        {
            if (set.Conflict(id)) { result.Add(new(id, "Unavailable", false, null, null, false)); continue; }
            var snapshot = await ReadProofProductionCore(id, actor, role, set);
            result.Add(new(id, snapshot.Stage, snapshot.BasisCurrent, snapshot.Proof?.Current, snapshot.Access.BlockReason, true)
            { VersionId=snapshot.Version?.Id, ProofId=snapshot.Proof?.Id, ProofState=snapshot.Proof?.State,
                RespondedAtUtc=snapshot.Proof?.RespondedAtUtc, CompletedAtUtc=snapshot.Version?.CompletedAtUtc });
        }
        return result;
    }
}
