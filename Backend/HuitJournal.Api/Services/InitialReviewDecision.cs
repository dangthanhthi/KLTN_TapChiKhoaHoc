using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private const string InitialReviewProposalKind = "InitialReviewProposal";

    public async Task<InitialReviewDecisionSnapshot> ReadInitialReviewDecision(int articleId, int actor, string role)
    {
        var article = await ScreeningActor(articleId, actor, role);
        var reconsideration=await ConcernAcademicActor(articleId,actor,role);
        var preparation = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == PreparationKind);
        var approval = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == DossierKind);
        var state = WorkflowTools.Read<ReviewPreparationState>(preparation) ?? new();
        var source = await ScreeningSource(articleId);
        var files = await db.ThuMucBaiBaos.AsNoTracking().Where(f => f.MaBaiBao == articleId).ToListAsync();
        var anonymous = files.SingleOrDefault(f => f.MaThuMuc == state.AnonymousFileId && f.SoVong == 1
            && (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh"));
        var assignments = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == articleId)
            .Include(p => p.ChuyenGia).Include(p => p.PhieuDanhGia).OrderBy(p => p.MaPhanCong).ToListAsync();
        var completed = assignments.Where(p => p.SoVong == 1 && p.TrangThai == "Đã đánh giá" && p.PhieuDanhGia != null).ToArray();
        var reviews = completed.Select(p => new RevisionSourceReview(p.MaPhanCong, p.MaNguoiDung, p.ChuyenGia.HoTen,
            p.PhieuDanhGia!.MaPhieu, p.PhieuDanhGia.KienNghi, p.PhieuDanhGia.NhanXetChoTacGia,
            p.PhieuDanhGia.NhanXetBaoMat, p.PhieuDanhGia.NgayDanhGia)).ToArray();
        var scores = completed.Select(p => new InitialReviewScore(p.PhieuDanhGia!.MaPhieu, p.PhieuDanhGia.DiemTinhMoi,
            p.PhieuDanhGia.DiemPhuongPhap, p.PhieuDanhGia.DiemKetQua, p.PhieuDanhGia.DiemTrinhBay, p.PhieuDanhGia.DiemTongKet)).ToArray();
        var recovered = await LegacyReviewRecoveryBinding.Current(db, env.ContentRootPath, articleId);
        string? approvalVersion = recovered != null ? Convert.ToBase64String(recovered.Value.Record.RowVersion) : approval == null ? null : Convert.ToBase64String(approval.RowVersion);
        string? sourceHash = await RereviewSourceHash(articleId, state.SourceFileId);
        string? anonymousHash = await RereviewSourceHash(articleId, anonymous?.MaThuMuc);
        bool newer = files.Any(f => f.SoVong > 1) || assignments.Any(p => p.SoVong > 1)
            || await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && r.Kind == "AuthorRevision");
        bool waiting = assignments.Any(p => p.SoVong == 1 && p.TrangThai is "Chờ phản hồi" or "Đồng ý phản biện" or "Đang đánh giá");
        var missing = new List<string>();
        if (recovered == null && (preparation?.State != "InvitationsQueued" || approval?.State != "ApprovedForReview" || source == null
            || state.SourceFileId != source.MaThuMuc || state.ApprovalRevision != approvalVersion
            || FlowDraft(approval, state.SourceFileId).SourceFileId != state.SourceFileId
            || !state.AuthorsRemoved || !state.MetadataRemoved || !state.ManuscriptChecked || sourceHash == null || anonymousHash == null))
            missing.Add("Chưa xác minh bộ bản thảo và bản ẩn danh đã được duyệt cho vòng đầu.");
        if (reviews.Length < 2 || reviews.Select(r => r.ReviewerId).Distinct().Count() != reviews.Length)
            missing.Add("Cần ít nhất hai phiếu độc lập đã nộp của vòng đầu.");
        if (reviews.Any(r => string.IsNullOrWhiteSpace(r.Recommendation) || string.IsNullOrWhiteSpace(r.AuthorComments)))
            missing.Add("Phiếu đã nộp còn thiếu kiến nghị hoặc nhận xét cho tác giả; cần xác minh hồ sơ.");
        if (waiting) missing.Add("Vòng đầu còn nhiệm vụ phản biện chưa hoàn tất.");
        if (newer) missing.Add("Đã có bản sửa hoặc vòng mới; tiếp tục tại hồ sơ bản sửa.");
        // A difference calls for a human explanation, never a score/majority decision.
        bool disagreement = reviews.Select(r => (r.Recommendation ?? "").Trim()).Distinct(StringComparer.OrdinalIgnoreCase).Count() > 1;
        var evidence = new InitialReviewEvidence(articleId, $"JST-{articleId:D4}", article.TieuDe, article.TrangThai,
            preparation?.Id, state.SourceFileId, anonymous?.MaThuMuc, sourceHash, anonymousHash,
            preparation == null ? null : Convert.ToBase64String(preparation.RowVersion), approvalVersion,
            files.Where(f => f.MaThuMuc == state.SourceFileId || f.MaThuMuc == anonymous?.MaThuMuc).OrderBy(f => f.MaThuMuc)
                .Select(f => new RevisionIntakeFile(f.MaThuMuc, f.TenThuMuc, f.LoaiThuMuc, f.SoVong, f.KichThuoc,
                    f.MaThuMuc == state.SourceFileId ? "Original" : "Anonymous")).ToArray(), reviews, scores, missing, disagreement) { LegacyRecoveryId = recovered?.Record.Id };
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == InitialReviewProposalKind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var history = rows.Select(r => JsonSerializer.Deserialize<InitialReviewProposal>(r.Payload)! with { State = r.State }).ToArray();
        var latest = history.FirstOrDefault();
        bool current = latest?.BasisHash == RevisionHash(evidence), pending = latest?.State == "PendingEic";
        bool withdrawal = await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))));
        bool active = article.TrangThai is "Đang phản biện" or "Chờ quyết định";
        var supplemental = await SupplementalReviewBinding.Latest(db, articleId);
        bool supplementPending = SupplementalReviewBinding.BlocksDecision(supplemental);
        bool terminal = (latest?.State is "Accepted" or "Rejected" or "RevisionRequested") && !(reconsideration?.SourceDecisionId==latest?.Id&&reconsideration?.DecisionKind==InitialReviewProposalKind);
        string? block = !active ? "Bài không ở bước tổng hợp phản biện vòng đầu."
            : withdrawal ? "Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra."
            : supplementPending ? "Có yêu cầu phản biện bổ sung đang chờ xử lý. Hoàn tất hoặc Tổng biên tập hủy yêu cầu trước khi tổng hợp/quyết định."
            : missing.FirstOrDefault() ?? (terminal ? "Tổng biên tập đã quyết định; tiếp tục theo quyết định đã lưu."
            : pending && !current ? "Hồ sơ đã đổi sau khi trình. Tổng biên tập trả Biên tập viên để rà và trình lại."
            : pending && role == "Editor" ? "Đã trình Tổng biên tập; nội dung tờ trình đang khóa."
            : !pending && role == "EIC" ? "Chưa có tờ trình đang chờ quyết định." : null);
        bool edit = role == "Editor" && active && !withdrawal && !supplementPending && missing.Count == 0 && !pending && !terminal;
        bool decide = role == "EIC" && active && !withdrawal && !supplementPending && missing.Count == 0 && pending && current;
        var access = new InitialReviewDecisionAccess(true, edit, edit, role == "EIC" && pending && active && !withdrawal && !supplementPending,
            decide, decide, decide, true, block);
        string revision = RevisionHash(new { Evidence = evidence, role, withdrawal, SupplementalId = supplemental?.Id, SupplementalState = supplemental?.State,
            Records = rows.Select(r => new { r.Id, r.State, Version = Convert.ToBase64String(r.RowVersion) }) });
        return new(articleId, evidence.ArticleCode, article.TieuDe, article.TrangThai,
            pending && !current ? "Stale" : latest?.State ?? "Editing", revision, current, evidence, latest, history, access);
    }

    public async Task<IReadOnlyList<InitialReviewDecisionQueueItem>> InitialReviewDecisionQueue(int actor)
    {
        if (!await db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai
            && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Tổng biên tập"))) throw new UnauthorizedAccessException();
        var ids = await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == InitialReviewProposalKind && r.State == "PendingEic")
            .Select(r => r.ArticleId!.Value).Distinct().ToListAsync();
        var result = new List<InitialReviewDecisionQueueItem>();
        foreach (int id in ids)
        {
            InitialReviewDecisionSnapshot s;
            try { s = await ReadInitialReviewDecision(id, actor, "EIC"); } catch (UnauthorizedAccessException) { continue; }
            if (s.Proposal?.State == "PendingEic" && s.Access.CanReturnToEditor) result.Add(new(id, s.ArticleCode, s.Title, s.Proposal.Id, s.Proposal.AtUtc, s.EvidenceCurrent));
        }
        return result.OrderBy(r => r.SubmittedAtUtc).ThenBy(r => r.ArticleId).ToArray();
    }

    public async Task<InitialReviewDecisionSnapshot> WriteInitialReviewDecision(int articleId, int actor, InitialReviewDecisionCommand command)
    {
        Validate(command);
        bool deciding = command.Action == "Decide";
        if (command.RequestId == Guid.Empty || command.Action is not ("SaveProposal" or "Submit" or "Decide"))
            throw new ArgumentException("Thao tác không hợp lệ.");
        if (command.WorkRole != (deciding ? "EIC" : "Editor")) throw new UnauthorizedAccessException();
        if (deciding && command.Proposal != null || !deciding && command.Decision != null)
            throw new ArgumentException("Không được sửa nội dung thuộc vai trò khác.");
        string fingerprint = RevisionHash(new { articleId, actor, command });
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var article = await ScreeningActor(articleId, actor, command.WorkRole);
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == command.RequestId);
        if (receipt != null)
        {
            if (receipt.ArticleId != articleId || receipt.UserId != actor || receipt.Kind != "InitialReviewDecisionCommand")
                throw new InvalidOperationException("Mã thao tác đã dùng cho hồ sơ khác.");
            using var json = JsonDocument.Parse(receipt.Payload);
            if (json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint) throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return json.RootElement.GetProperty("Document").Deserialize<InitialReviewDecisionSnapshot>()!;
        }
        var before = await ReadInitialReviewDecision(articleId, actor, command.WorkRole);
        if (before.Revision != command.ExpectedRevision || before.Proposal?.Id != command.ProposalId) throw new DbUpdateConcurrencyException();
        var user = (await db.NguoiDungs.FindAsync(actor))!;
        if (!deciding)
        {
            if (!before.Access.CanSaveProposal || command.Action == "Submit" && !before.Access.CanSubmit)
                throw new InvalidOperationException(before.Access.BlockReason);
            var draft = command.Proposal ?? throw new ArgumentException("Thiếu tờ trình.");
            draft = draft with { Summary = (draft.Summary ?? "").Trim(), DisagreementSummary = (draft.DisagreementSummary ?? "").Trim() };
            if (draft.Recommendation is not ("Accept" or "Reject" or "RequestRevision" or "SeekGuidance")
                || draft.Summary.Length is < 10 or > 4000 || draft.DisagreementSummary.Length > 4000)
                throw new ArgumentException("Chọn đề xuất, nhập tổng hợp 10–4000 ký tự; phần khác biệt tối đa 4000 ký tự.");
            if (command.Action == "Submit" && (!draft.ManuscriptChecked || !draft.ReviewsCompared
                || before.Evidence.HasDisagreement && draft.DisagreementSummary.Length < 10))
                throw new ArgumentException("Xác nhận đã đọc bản thảo, đối chiếu các phiếu và giải trình kiến nghị khác nhau trước khi trình.");
            WorkflowRecord? row = before.Proposal?.State == "Editing" ? await db.WorkflowRecords.SingleAsync(r => r.Id == before.Proposal.Id) : null;
            if (row == null) { row = new() { ArticleId = articleId, UserId = actor, Kind = InitialReviewProposalKind }; db.WorkflowRecords.Add(row); }
            string stateName = command.Action == "Submit" ? "PendingEic" : "Editing";
            var proposal = new InitialReviewProposal(row.Id, stateName, RevisionHash(before.Evidence), actor, user.HoTen,
                DateTime.UtcNow, draft, before.Evidence, null, "");
            row.State = stateName; row.Payload = JsonSerializer.Serialize(proposal); row.UpdatedUtc = DateTime.UtcNow;
            if (stateName == "PendingEic")
            {
                var independentGrant=await ConcernReconsiderationFor(articleId);
                var eics = await db.NguoiDungVaiTros.Where(r => r.VaiTro.TenVaiTro == "Tổng biên tập" && r.NguoiDung.TrangThai
                    && (independentGrant==null||r.MaNguoiDung==independentGrant.AuthorityId) && r.MaNguoiDung != article.MaNguoiDung && !db.DongTacGias.Any(c => c.MaBaiBao == articleId
                        && (c.MaNguoiDung == r.MaNguoiDung || c.Email == r.NguoiDung.Email))).Select(r => r.MaNguoiDung).Distinct().ToListAsync();
                foreach (int eic in eics) db.ThongBaos.Add(new() { MaNguoiDung = eic, MaBaiBao = articleId,
                    VaiTroScope = "Chung", LoaiSuKien = "InitialReviewProposal", TieuDe = "Tờ trình sau phản biện " + before.ArticleCode,
                    NoiDung = "Biên tập viên đã trình hồ sơ phản biện vòng đầu để xem xét quyết định.",
                    LienKetDieuHuong = "initial-review-decision:" + articleId, NgayTaoUtc = DateTime.UtcNow });
            }
        }
        else
        {
            var wrapper = command.Decision ?? throw new ArgumentException("Thiếu quyết định Tổng biên tập.");
            var decision = wrapper.Decision ?? throw new ArgumentException("Thiếu nội dung quyết định.");
            decision = decision with { InternalReason = (decision.InternalReason ?? "").Trim(), AuthorNotice = (decision.AuthorNotice ?? "").Trim(),
                RereviewInstructions = decision.RereviewInstructions?.Trim() };
            string resolution = (wrapper.DisagreementResolution ?? "").Trim();
            bool allowed = decision.Decision switch { "ReturnToEditor" => before.Access.CanReturnToEditor, "Accept" => before.Access.CanAccept,
                "Reject" => before.Access.CanReject, "RequestRevision" => before.Access.CanRequestRevision, _ => false };
            if (!allowed || before.Proposal == null) throw new InvalidOperationException(before.Access.BlockReason ?? "Không được ra quyết định này.");
            bool authorDecision = decision.Decision != "ReturnToEditor";
            if (decision.InternalReason.Length is < 10 or > 4000 || decision.AuthorNotice.Length > 2000 || resolution.Length > 4000
                || authorDecision && (decision.AuthorNotice.Length < 10 || before.Proposal.Evidence.HasDisagreement && resolution.Length < 10)
                || !authorDecision && decision.AuthorNotice.Length != 0)
                throw new ArgumentException("Nhập căn cứ nội bộ 10–4000 ký tự; quyết định gửi tác giả cần thông báo riêng 10–2000 ký tự và giải trình kiến nghị khác nhau. Trả Biên tập viên không gửi tác giả.");
            if (decision.Decision == "RequestRevision")
            {
                if (decision.RevisionScope is not ("Minor" or "Major") || decision.RevisionDue == null
                    || decision.RevisionDue.Value.Date <= WorkflowTools.VietnamNow.Date || decision.RereviewRequired == null
                    || decision.RevisionScope == "Major" && decision.RereviewRequired != true)
                    throw new ArgumentException("Chọn sửa nhỏ/lớn, hạn tương lai và chỉ định tái phản biện; sửa lớn phải tái phản biện.");
            }
            else if (decision.RevisionScope != null || decision.RevisionDue != null || decision.RereviewRequired != null)
                throw new ArgumentException("Phạm vi và hạn sửa chỉ thuộc yêu cầu tác giả sửa.");
            if (decision.RereviewRequired == true && (decision.RereviewInstructions?.Length is not >= 10 or > 4000)
                || decision.RereviewRequired != true && !string.IsNullOrEmpty(decision.RereviewInstructions))
                throw new ArgumentException("Yêu cầu tái phản biện cần phạm vi 10–4000 ký tự; quyết định khác không có phạm vi này.");
            string stateName = decision.Decision switch { "Accept" => "Accepted", "Reject" => "Rejected", "RequestRevision" => "RevisionRequested", _ => "Returned" };
            var decided = before.Proposal with { State = stateName, Decision = new(actor, user.HoTen, DateTime.UtcNow, decision,
                decision.RereviewRequired == true ? 2 : null), DisagreementResolution = resolution };
            var row = await db.WorkflowRecords.SingleAsync(r => r.Id == decided.Id);
            row.State = stateName; row.Payload = JsonSerializer.Serialize(decided); row.UpdatedUtc = DateTime.UtcNow;
            if (decision.Decision == "Accept") await SealAcademicAcceptance(articleId, row.Id, actor, before.Evidence.SourceFileId, null);
            if (authorDecision)
            {
                string notice = decision.AuthorNotice;
                if (decision.Decision == "RequestRevision") notice += "\nPhạm vi: " + (decision.RevisionScope == "Major" ? "Sửa lớn" : "Sửa nhỏ")
                    + ". Hạn nộp: " + decision.RevisionDue!.Value.ToString("dd/MM/yyyy")
                    + (decision.RereviewRequired == true ? ". Cần tái phản biện sau khi sửa." : ". Không yêu cầu tái phản biện.");
                if (notice.Length > 2000) throw new ArgumentException("Rút gọn thông báo để gồm cả phạm vi và hạn sửa trong 2000 ký tự.");
                string old = article.TrangThai;
                article.TrangThai = decision.Decision switch { "Accept" => "Đã chấp nhận", "Reject" => "Từ chối", _ => "Chờ chỉnh sửa" };
                article.NgayCapNhat = WorkflowTools.VietnamNow;
                db.LichSuTrangThais.Add(new() { MaBaiBao = articleId, MaNguoiThucHien = actor, TrangThaiCu = old,
                    TrangThaiMoi = article.TrangThai, NgayChuyen = article.NgayCapNhat,
                    GhiChu = "Tổng biên tập quyết định " + decision.Decision + " theo tờ trình vòng đầu " + decided.Id + ". Căn cứ nội bộ lưu trong tờ trình.",
                    ThongBaoChoTacGia = notice });
                var author = (await db.NguoiDungs.FindAsync(article.MaNguoiDung))!;
                db.EmailOutboxes.Add(AuthorWorkflowNotifications.Decision(author.Email, author.HoTen, article, notice, settings.Value.PublicWebBaseUrl));
                NotifyAuthor(article, "InitialReviewDecision", "Quyết định bài " + before.ArticleCode,
                    "Tổng biên tập đã có quyết định sau phản biện. Mở hồ sơ để xem thông báo và yêu cầu.", $"author.html?articleId={articleId}");
            }
            db.ThongBaos.Add(new() { MaNguoiDung = before.Proposal.EditorId, MaBaiBao = articleId, VaiTroScope = "Chung",
                LoaiSuKien = "InitialReviewDecision", TieuDe = "Kết quả tờ trình " + before.ArticleCode,
                NoiDung = "Tổng biên tập đã xử lý tờ trình sau phản biện. Mở hồ sơ để xem kết quả.",
                LienKetDieuHuong = "initial-review-decision:" + articleId, NgayTaoUtc = DateTime.UtcNow });
        }
        await db.SaveChangesAsync();
        var after = await ReadInitialReviewDecision(articleId, actor, command.WorkRole);
        db.WorkflowRecords.Add(new() { Id = command.RequestId, ArticleId = articleId, UserId = actor,
            Kind = "InitialReviewDecisionCommand", State = "Succeeded", Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = after }) });
        await db.SaveChangesAsync(); await tx.CommitAsync(); return after;
    }

    // Read-only adapter for downstream author revision/package code. It creates no submission or check.
    private static RevisionProposal ReadAcademicProposal(WorkflowRecord row)
    {
        if (row.Kind == RevisionProposalKind) return JsonSerializer.Deserialize<RevisionProposal>(row.Payload)! with { State = row.State };
        if (row.Kind != InitialReviewProposalKind) throw new InvalidOperationException("Không phải tờ trình học thuật.");
        var p = JsonSerializer.Deserialize<InitialReviewProposal>(row.Payload)!;
        var e = p.Evidence;
        var intake = new RevisionIntakeSnapshot(e.ArticleId, e.ArticleCode, e.Title, e.ArticleStatus, "InitialReview", p.BasisHash,
            null, 1, 0, e.SourceFileId, null, null, null, null, "", e.MissingItems, e.Files, e.SourceReviews,
            Array.Empty<RevisionIntakeDecision>(), Array.Empty<RevisionIntakeCheck>(), new(true, false, true, false, false, false, null, ""));
        return new(p.Id, row.State, p.BasisHash, p.EditorId, p.EditorName, p.AtUtc,
            new(p.Draft.Recommendation, p.Draft.Summary), intake, p.Decision);
    }
}
