using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private async Task<(SupplementalReviewBasis? Basis, string? Error)> SupplementalBasis(int articleId, int actor, string role)
    {
        var parent = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId
            && (r.Kind == InitialReviewProposalKind || r.Kind == RevisionProposalKind))
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync();
        if (parent == null || parent.State is not ("PendingEic" or "AdditionalReviewRequired"))
            return (null, "Cần tờ trình hiện hành đang chờ Tổng biên tập hoặc đang yêu cầu phản biện bổ sung.");
        var files = new List<SupplementalReviewFile>();
        IReadOnlyList<RevisionSourceReview> reviews;
        string code, title, summary, basisHash; int round, sourceId;
        Guid? submissionId = null; string? preparationVersion = null, approvalVersion = null;
        if (parent.Kind == InitialReviewProposalKind)
        {
            var s = await ReadInitialReviewDecision(articleId, actor, role);
            if (parent.State == "PendingEic" && !s.EvidenceCurrent) return (null, "Bằng chứng tờ trình đã đổi; cần trả Biên tập viên tổng hợp lại.");
            var p = s.Proposal!; var e = p.Evidence;
            code = e.ArticleCode; title = e.Title; summary = p.Draft.Summary; basisHash = p.BasisHash;
            round = 1; sourceId = e.SourceFileId; reviews = e.SourceReviews;
            preparationVersion = e.PreparationVersion; approvalVersion = e.ApprovalVersion;
            if (e.AnonymousFileId == null || e.AnonymousHash == null) return (null, "Chưa có bản thảo ẩn danh được xác minh.");
            var f = e.Files.Single(f => f.FileId == e.AnonymousFileId);
            files.Add(new("source-" + f.FileId, "BanThaoAnDanh_Vong1" + Path.GetExtension(f.Name).ToLowerInvariant(), "Manuscript", f.Size, e.AnonymousHash));
        }
        else
        {
            var s = await ReadRevisionDecision(articleId, actor, role);
            if (parent.State == "PendingEic" && !s.EvidenceCurrent) return (null, "Bằng chứng tờ trình đã đổi; cần trả Biên tập viên đối chiếu lại.");
            var p = s.Proposal!; var e = p.Evidence;
            code = e.ArticleCode; title = e.Title; summary = p.Draft.Summary; basisHash = p.BasisHash;
            round = e.SourceReviewRound; sourceId = e.CleanFileId ?? 0; reviews = e.SourceReviews; submissionId = e.SubmissionId;
            var plans = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == RereviewAssignmentBinding.Kind && r.State == "Invited")
                .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
            var bound = plans.Select(RereviewAssignmentBinding.Read).FirstOrDefault(p => p.Package.SubmissionId == submissionId
                && p.Package.TargetReviewRound == round && p.Package.CleanFileId == sourceId);
            if (bound == null || !await RereviewAssignmentBinding.Valid(db, env.ContentRootPath, articleId, bound, false))
                return (null, "Bản sửa chưa có gói ẩn danh đã được dùng ở vòng nguồn này. Cần tổ chức tái phản biện đúng bản sửa trước.");
            var stored = await db.WorkflowFiles.AsNoTracking().Where(f => f.RecordId == bound.Package.Id
                && (f.Id == bound.Package.ManuscriptFileId || f.Id == bound.Package.AnonymousResponseFileId)).OrderBy(f => f.Kind).ToListAsync();
            foreach (var f in stored) files.Add(new("workflow-" + f.Id.ToString("N"), f.Name,
                f.Id == bound.Package.ManuscriptFileId ? "Manuscript" : "Response", f.Size,
                f.Id == bound.Package.ManuscriptFileId ? bound.Package.ManuscriptHash : bound.Package.ResponseHash));
        }
        if (reviews.Count < 2 || reviews.Select(r => r.ReviewerId).Distinct().Count() != reviews.Count || files.Count == 0)
            return (null, "Cần ít nhất hai phiếu độc lập và đúng bộ file ẩn danh của vòng nguồn.");
        string? sourceHash = await RereviewSourceHash(articleId, sourceId);
        if (sourceHash == null) return (null, "Không đọc được bản thảo nguồn của tờ trình.");
        return (new(articleId, code, title, parent.Id, parent.Kind, basisHash, summary, submissionId, round, sourceId, sourceHash,
            preparationVersion, approvalVersion, reviews, files), null);
    }

    public async Task<SupplementalReviewSnapshot> ReadSupplementalReview(int articleId, int actor, string role)
    {
        var article = await ScreeningActor(articleId, actor, role);
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == SupplementalReviewBinding.Kind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var history = rows.Select(SupplementalReviewBinding.Read).ToArray();
        var context = await SupplementalBasis(articleId, actor, role);
        var basis = context.Basis;
        var latest = history.FirstOrDefault();
        var plan = latest != null && (latest.Basis.ProposalId == basis?.ProposalId || basis == null || SupplementalReviewBinding.BlocksDecision(latest)) ? latest : null;
        if (plan != null) basis = plan.Basis;
        SupplementalReviewAssignment? assignment = null;
        PhanCongPhanBien? actual = null;
        if (plan?.AssignmentId is int assignmentId)
        {
            actual = await db.PhanCongPhanBiens.AsNoTracking().Include(p => p.ChuyenGia).Include(p => p.PhieuDanhGia)
                .SingleOrDefaultAsync(p => p.MaPhanCong == assignmentId && p.MaBaiBao == articleId);
            if (actual != null) assignment = new(actual.MaPhanCong, actual.MaNguoiDung, actual.ChuyenGia.HoTen, actual.TrangThai,
                actual.HanPhanHoi, actual.HanHoanThanh, actual.PhieuDanhGia?.MaPhieu, actual.PhieuDanhGia?.NgayDanhGia, actual.PhieuDanhGia?.KienNghi);
        }
        var parent = basis == null ? null : await db.WorkflowRecords.AsNoTracking().SingleAsync(r => r.Id == basis.ProposalId);
        // A provisional, unsaved plan runs the same current-evidence check as stored plans.
        var probe = plan ?? (basis == null ? null : new SupplementalReviewPlan(Guid.Empty, "Preparing", basis, Convert.ToBase64String(parent!.RowVersion),
            new(0, DateTime.MinValue, DateTime.MinValue, "", ""), actor, "", DateTime.MinValue, null, null, null, null, null, null, null, null));
        bool current = probe != null && await SupplementalReviewBinding.Valid(db, env.ContentRootPath, probe);
        var assigned = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == articleId && p.SoVong == (basis == null ? 0 : basis.Round))
            .Select(p => new { p.MaNguoiDung, p.TrangThai }).ToListAsync();
        var baseIds = basis?.SourceReviews.Select(r => r.ReviewerId).ToHashSet() ?? [];
        var candidates = (await ReviewCandidates(article, plan?.EditorId ?? actor)).Select(c => {
            string? why = c.UnavailableReason ?? (baseIds.Contains(c.ReviewerId) ? "Đã nộp phiếu trong bộ nhận xét nguồn."
                : c.ReviewerId == actor ? "Là người đang xử lý hồ sơ."
                : assigned.Any(p => p.MaNguoiDung == c.ReviewerId && p.TrangThai != "Trong hàng đợi"
                    && c.ReviewerId != plan?.Draft.ReviewerId) ? "Đã có nhiệm vụ trong vòng này." : null);
            return new SupplementalReviewCandidate(c.ReviewerId, c.Name, c.Affiliation, c.Fields, c.ActiveWorkload, why == null, why);
        }).ToArray();
        bool eligible = plan != null && plan.Draft.ReviewerId != actor && candidates.Any(c => c.ReviewerId == plan.Draft.ReviewerId && c.CanSelect);
        bool waiting = plan?.State == "PendingEic", approved = plan?.State == "Approved", invited = plan?.State == "Invited";
        bool complete = plan?.State == "Completed";
        bool canPropose = role == "Editor" && current && parent?.State == "PendingEic"
            && (plan == null || plan.State is "Returned" or "Cancelled" or "Completed");
        bool canApprove = role == "EIC" && waiting && current && eligible;
        bool canInvite = role == "Editor" && approved && current && eligible && plan!.Draft.ResponseDue.Date >= WorkflowTools.VietnamNow.Date;
        bool canReturn = role == "EIC" && waiting;
        bool canCancel = role == "EIC" && (approved || invited) && actual?.PhieuDanhGia == null;
        string? block = plan?.State == "Cancelled" ? "Đã hủy yêu cầu bổ sung. Biên tập viên tổng hợp lại hồ sơ trước khi trình Tổng biên tập."
            : complete ? "Đã nhận phiếu bổ sung. Biên tập viên tổng hợp/đối chiếu lại rồi trình Tổng biên tập."
            : basis == null ? context.Error : !current ? "Tờ trình, bản thảo hoặc phiếu nguồn đã đổi. Trả/hủy yêu cầu và lập lại hồ sơ."
            : invited ? "Đã tạo lời mời; theo dõi nhiệm vụ bổ sung. Chưa có quyết định cuối gửi tác giả."
            : approved && !eligible ? "Chuyên gia không còn đủ điều kiện; Tổng biên tập cần hủy để Biên tập viên lập lại."
            : approved && !canInvite && role == "Editor" ? "Hạn trả lời đã qua; Tổng biên tập cần hủy để Biên tập viên lập lại hạn và trình duyệt."
            : waiting && role == "Editor" ? "Đang chờ Tổng biên tập duyệt yêu cầu bổ sung."
            : approved && role == "EIC" ? "Đã duyệt; chờ Biên tập viên gửi lời mời." : null;
        string stage = plan?.State == "Cancelled" ? "Cancelled" : complete ? "Completed" : basis != null && !current ? "Stale" : invited
            ? actual?.TrangThai == "Từ chối phản biện" ? "Declined" : actual?.TrangThai is "Đồng ý phản biện" or "Đang đánh giá" ? "Reviewing" : "Invited"
            : plan?.State ?? "Preparing";
        string revision = RevisionHash(new { articleId, article.TieuDe, article.TrangThai, role, basis, current, candidates, assignment,
            Parent = parent == null ? null : Convert.ToBase64String(parent.RowVersion), Today = WorkflowTools.VietnamNow.Date,
            Plans = rows.Select(r => new { r.Id, r.State, Version = Convert.ToBase64String(r.RowVersion) }) });
        return new(articleId, $"JST-{articleId:D4}", basis?.Title ?? article.TieuDe, article.TrangThai, basis?.Round ?? 0,
            stage, revision, current, basis, plan, history, candidates, assignment,
            new(true, canPropose, canApprove, canReturn, canInvite, canCancel, invited && current, basis != null, block));
    }

    public async Task<IReadOnlyList<SupplementalReviewQueueItem>> SupplementalReviewQueue(int actor)
    {
        if (!await db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai
            && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Tổng biên tập"))) throw new UnauthorizedAccessException();
        var ids = await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == SupplementalReviewBinding.Kind && r.State == "PendingEic")
            .Select(r => r.ArticleId!.Value).Distinct().ToListAsync();
        var result = new List<SupplementalReviewQueueItem>();
        foreach (int id in ids)
        {
            SupplementalReviewSnapshot s;
            try { s = await ReadSupplementalReview(id, actor, "EIC"); } catch (UnauthorizedAccessException) { continue; }
            if (s.Plan?.State == "PendingEic") result.Add(new(id, s.ArticleCode, s.Title, s.Plan.Id, s.Round, s.Stage));
        }
        return result;
    }

    public async Task<SupplementalReviewSnapshot> WriteSupplementalReview(int articleId, int actor, SupplementalReviewCommand command)
    {
        Validate(command);
        if (command.Action is not ("Propose" or "Approve" or "Return" or "Invite" or "Cancel") || command.RequestId == Guid.Empty || command.ProposalId == Guid.Empty)
            throw new ArgumentException("Thao tác không hợp lệ.");
        bool eic = command.Action is "Approve" or "Return" or "Cancel";
        if (command.WorkRole != (eic ? "EIC" : "Editor")) throw new UnauthorizedAccessException();
        if (command.Action != "Propose" && command.Draft != null || command.Action is "Propose" or "Invite" && !string.IsNullOrWhiteSpace(command.Reason))
            throw new ArgumentException("Chỉ đề xuất mang nội dung chọn chuyên gia/phạm vi; quyết định Tổng biên tập có căn cứ riêng.");
        string fingerprint = RevisionHash(new { articleId, actor, command });
        await using var tx = await db.Database.BeginTransactionAsync(); await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var article = await ScreeningActor(articleId, actor, command.WorkRole);
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == command.RequestId);
        if (receipt != null)
        {
            if (receipt.Kind != "SupplementalReviewCommand" || receipt.ArticleId != articleId || receipt.UserId != actor)
                throw new InvalidOperationException("Mã thao tác đã dùng cho hồ sơ khác.");
            using var json = JsonDocument.Parse(receipt.Payload);
            if (json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint) throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return json.RootElement.GetProperty("Document").Deserialize<SupplementalReviewSnapshot>()!;
        }
        var before = await ReadSupplementalReview(articleId, actor, command.WorkRole);
        if (before.Revision != command.ExpectedRevision || before.Basis?.ProposalId != command.ProposalId || before.Plan?.Id != command.PlanId)
            throw new DbUpdateConcurrencyException();
        bool allowed = command.Action switch { "Propose" => before.Access.CanPropose, "Approve" => before.Access.CanApprove,
            "Return" => before.Access.CanReturn, "Invite" => before.Access.CanInvite, _ => before.Access.CanCancel };
        if (!allowed) throw new InvalidOperationException(before.Access.BlockReason ?? "Không được thực hiện thao tác này.");
        string reason = (command.Reason ?? "").Trim();
        if (eic && reason.Length is < 10 or > 4000) throw new ArgumentException("Căn cứ xử lý của Tổng biên tập cần từ 10 đến 4000 ký tự.");
        var user = (await db.NguoiDungs.FindAsync(actor))!;
        var parent = await db.WorkflowRecords.SingleAsync(r => r.Id == command.ProposalId);
        var row = before.Plan == null ? null : await db.WorkflowRecords.SingleAsync(r => r.Id == before.Plan.Id);
        var plan = before.Plan;
        if (command.Action == "Propose")
        {
            var draft = command.Draft ?? throw new ArgumentException("Thiếu đề xuất.");
            draft = draft with { Reason = (draft.Reason ?? "").Trim(), Scope = (draft.Scope ?? "").Trim(), ResponseDue = draft.ResponseDue.Date, CompletionDue = draft.CompletionDue.Date };
            if (!before.Candidates.Any(c => c.ReviewerId == draft.ReviewerId && c.CanSelect) || draft.Reason.Length is < 10 or > 2000 || draft.Scope.Length is < 10 or > 4000)
                throw new ArgumentException("Chọn một chuyên gia đủ điều kiện, nêu lý do 10–2000 và phạm vi cần nhận xét 10–4000 ký tự.");
            if (draft.ResponseDue < WorkflowTools.VietnamNow.Date || draft.ResponseDue > WorkflowTools.VietnamNow.Date.AddDays(180)
                || draft.CompletionDue < draft.ResponseDue.AddDays(3) || draft.CompletionDue > WorkflowTools.VietnamNow.Date.AddDays(365))
                throw new ArgumentException("Hạn trả lời từ hôm nay trong 180 ngày; hạn nộp sau đó ít nhất 3 ngày và trong 365 ngày.");
            row = new() { ArticleId = articleId, UserId = actor, Kind = SupplementalReviewBinding.Kind, State = "PendingEic" };
            plan = new(row.Id, row.State, before.Basis!, Convert.ToBase64String(parent.RowVersion), draft, actor, user.HoTen, DateTime.UtcNow,
                null, null, null, null, null, null, null, null);
            db.WorkflowRecords.Add(row);
        }
        else if (command.Action == "Approve")
        {
            row!.State = "Approved";
            await SetSupplementalParent(parent, actor, user.HoTen, "AdditionalReviewRequired", "RequireAdditionalReview", reason);
            plan = plan! with { State = row.State, ApprovedBy = actor, ApprovedName = user.HoTen, ApprovedAtUtc = DateTime.UtcNow,
                ApprovalReason = reason, ParentVersion = Convert.ToBase64String(parent.RowVersion) };
        }
        else if (command.Action == "Return")
        { row!.State = "Returned"; plan = plan! with { State = row.State, ReturnReason = reason }; }
        else if (command.Action == "Cancel")
        {
            if (plan!.AssignmentId is int assignmentId)
            {
                var assignment = await db.PhanCongPhanBiens.SingleAsync(p => p.MaPhanCong == assignmentId && p.MaBaiBao == articleId);
                if (assignment.TrangThai is "Chờ phản hồi" or "Đồng ý phản biện" or "Đang đánh giá") assignment.TrangThai = "Đã hủy";
                var reviewer = (await db.NguoiDungs.FindAsync(assignment.MaNguoiDung))!;
                db.EmailOutboxes.Add(WorkflowTools.Mail("HuyPhanBienBoSung", reviewer.Email, "[HUIT Journal] Kết thúc nhiệm vụ phản biện bổ sung",
                    "Tòa soạn đã kết thúc nhiệm vụ phản biện bổ sung bài #" + articleId + ". Vui lòng liên hệ tòa soạn nếu cần trao đổi."));
            }
            row!.State = "Cancelled"; plan = plan with { State = row.State, CancellationReason = reason };
            var latestParentId = await db.WorkflowRecords.Where(r => r.ArticleId == articleId && (r.Kind == InitialReviewProposalKind || r.Kind == RevisionProposalKind))
                .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).Select(r => r.Id).FirstAsync();
            if (latestParentId == parent.Id && parent.State == "AdditionalReviewRequired")
                await SetSupplementalParent(parent, actor, user.HoTen, "Returned", "ReturnToEditor", reason);
        }
        else
        {
            if (plan == null) throw new InvalidOperationException("Không tìm thấy yêu cầu đã duyệt.");
            var assignment = await db.PhanCongPhanBiens.SingleOrDefaultAsync(p => p.MaBaiBao == articleId
                && p.SoVong == plan.Basis.Round && p.MaNguoiDung == plan.Draft.ReviewerId);
            if (assignment != null && (assignment.TrangThai != "Trong hàng đợi" || await db.PhieuDanhGias.AnyAsync(e => e.MaPhanCong == assignment.MaPhanCong)))
                throw new InvalidOperationException("Chuyên gia đã có nhiệm vụ khác trong vòng này.");
            if (assignment == null) { assignment = new() { MaBaiBao = articleId, MaNguoiDung = plan.Draft.ReviewerId, SoVong = plan.Basis.Round }; db.PhanCongPhanBiens.Add(assignment); }
            assignment.NgayPhanCong = WorkflowTools.VietnamNow; assignment.ThuTuUuTien = null; assignment.LaChiDinhTrucTiep = true;
            assignment.TrangThai = "Đồng ý phản biện"; assignment.HanPhanHoi = null; assignment.HanHoanThanh = plan.Draft.CompletionDue;
            await db.SaveChangesAsync();
            row!.State = "Invited"; plan = plan with { State = row.State, AssignmentId = assignment.MaPhanCong };
            var reviewer = (await db.NguoiDungs.FindAsync(assignment.MaNguoiDung))!;
            db.EmailOutboxes.Add(await ReviewerMailResponse.Mail(db, assignment, await InvitationTemplateStore.Load(db, "Supplemental"), "MoiPhanBienBoSung", reviewer, article,
                ReviewWebUrl(), config["EmailVerification:PublicApiBaseUrl"], plan.Draft.Scope));
            await ReviewQueueCoordinator.NotifyInvitation(db, assignment, article);
            await DirectReviewAssignment.StartArticleIfReady(db, article, assignment.SoVong);
        }
        row!.Payload = JsonSerializer.Serialize(plan); row.UpdatedUtc = DateTime.UtcNow;
        AddScreeningHistory(article, actor, article.TrangThai, "Xử lý yêu cầu phản biện bổ sung: " + command.Action + ". Căn cứ lưu trong hồ sơ nội bộ.", null);
        article.NgayCapNhat = WorkflowTools.VietnamNow;
        if (command.Action == "Propose")
        {
            var ids = await db.NguoiDungVaiTros.Where(r => r.VaiTro.TenVaiTro == "Tổng biên tập" && r.NguoiDung.TrangThai
                && r.MaNguoiDung != article.MaNguoiDung && !db.DongTacGias.Any(c => c.MaBaiBao == articleId
                    && (c.MaNguoiDung == r.MaNguoiDung || c.Email == r.NguoiDung.Email))).Select(r => r.MaNguoiDung).Distinct().ToListAsync();
            foreach (int id in ids) SupplementalNotice(id, articleId, "Biên tập viên đã trình yêu cầu phản biện bổ sung.");
        }
        else if (eic) SupplementalNotice(plan!.EditorId, articleId, "Tổng biên tập đã xử lý yêu cầu phản biện bổ sung. Mở hồ sơ để xem kết quả.");
        await db.SaveChangesAsync();
        var after = await ReadSupplementalReview(articleId, actor, command.WorkRole);
        db.WorkflowRecords.Add(new() { Id = command.RequestId, ArticleId = articleId, UserId = actor, Kind = "SupplementalReviewCommand", State = "Succeeded",
            Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = after }) });
        await db.SaveChangesAsync(); await tx.CommitAsync(); return after;
    }

    private void SupplementalNotice(int user, int articleId, string text) => db.ThongBaos.Add(new() { MaNguoiDung = user, MaBaiBao = articleId,
        VaiTroScope = "Chung", LoaiSuKien = "SupplementalReview", TieuDe = "Hồ sơ phản biện bổ sung", NoiDung = text,
        LienKetDieuHuong = "supplemental-review:" + articleId, NgayTaoUtc = DateTime.UtcNow });
    private async Task SetSupplementalParent(WorkflowRecord row, int actor, string name, string state, string decision, string reason)
    {
        var receipt = new RevisionDecisionReceipt(actor, name, DateTime.UtcNow, new(decision, reason, ""), null);
        if (row.Kind == InitialReviewProposalKind)
        {
            var p = JsonSerializer.Deserialize<InitialReviewProposal>(row.Payload)!;
            row.Payload = JsonSerializer.Serialize(p with { State = state, Decision = receipt });
        }
        else
        {
            var p = JsonSerializer.Deserialize<RevisionProposal>(row.Payload)!;
            row.Payload = JsonSerializer.Serialize(p with { State = state, Decision = receipt });
        }
        row.State = state; row.UpdatedUtc = DateTime.UtcNow; await db.SaveChangesAsync();
    }
    public async Task<(string Path, string Name)> DownloadSupplementalReviewFile(int articleId, int actor, string role, string key)
    {
        var snapshot = await ReadSupplementalReview(articleId, actor, role);
        var file = snapshot.Basis?.Files.SingleOrDefault(f => f.Key == key);
        if (file == null || !snapshot.Access.CanDownloadFile) throw new UnauthorizedAccessException();
        var resolved = await SupplementalReviewBinding.Resolve(db, env.ContentRootPath, articleId, file);
        return resolved == null ? throw new KeyNotFoundException() : (resolved.Value.Path, resolved.Value.Name);
    }
}
