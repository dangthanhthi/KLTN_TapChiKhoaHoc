using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private const string RevisionProposalKind = "RevisionProposal";
    private static string RevisionBasis(RevisionIntakeSnapshot intake) => RevisionHash(new {
        intake.ArticleId, intake.Title, intake.ArticleStatus, intake.SubmissionId, intake.SourceReviewRound, intake.RevisionNumber,
        intake.PreviousFileId, intake.CleanFileId, intake.ResponseFileId, intake.TrackedFileId,
        intake.ReceivedAt, intake.Summary, intake.MissingItems, intake.Files, intake.SourceReviews, intake.Decisions, intake.Checks });
    private static string RevisionHash(object value) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(value))));
    private static RevisionIntakeCheck? CurrentRevisionCheck(RevisionIntakeSnapshot intake) => intake.Checks
        .Where(c => c.SubmissionId == intake.SubmissionId).OrderByDescending(c => c.AtUtc).ThenByDescending(c => c.Id).FirstOrDefault();
    private static bool RevisionCheckComplete(RevisionIntakeCheck? check) => check != null && check.Draft.Outcome == "Complete"
        && check.Draft.FilesChecked && check.Draft.ResponseChecked && check.Draft.CommentsCompared;

    public async Task<RevisionDecisionSnapshot> ReadRevisionDecision(int articleId, int actor, string role)
    {
        var intake = await ReadRevisionIntake(articleId, actor, role);
        var reconsideration=await ConcernAcademicActor(articleId,actor,role);
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == RevisionProposalKind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).ToListAsync();
        var history = rows.Select(r => JsonSerializer.Deserialize<RevisionProposal>(r.Payload)! with { State = r.State }).ToArray();
        var latest = history.FirstOrDefault();
        var submissionRow = intake.SubmissionId == null ? null : await db.WorkflowRecords.AsNoTracking().SingleAsync(r => r.Id == intake.SubmissionId);
        var submitted = submissionRow == null ? null : JsonSerializer.Deserialize<RevisionSubmission>(submissionRow.Payload);
        var pinnedRow = submitted?.DecisionId is Guid decisionId ? await db.WorkflowRecords.AsNoTracking()
            .SingleOrDefaultAsync(r => r.Id == decisionId && r.ArticleId == articleId
                && (r.Kind == RevisionProposalKind || r.Kind == InitialReviewProposalKind)) : null;
        var pinned = pinnedRow == null ? null : ReadAcademicProposal(pinnedRow);
        bool rereviewRequired = pinned?.Decision?.Draft.Decision == "RequestRevision" && pinned.Decision.Draft.RereviewRequired == true;
        var completedRereview = await CompletedRereview(articleId, intake.SubmissionId);
        if (completedRereview != null) rereviewRequired = false;
        bool current = latest != null && latest.BasisHash == RevisionBasis(intake);
        bool pending = latest?.State == "PendingEic";
        bool withdrawal = await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))));
        bool active = intake.ArticleStatus is "Chờ quyết định" or "Đã gửi bản sửa";
        var check = CurrentRevisionCheck(intake);
        var supplemental = await SupplementalReviewBinding.Latest(db, articleId);
        bool supplementPending = SupplementalReviewBinding.BlocksDecision(supplemental);
        bool supplementNeedsCheck = supplemental?.State == "Completed" && supplemental.Basis.SubmissionId == intake.SubmissionId
            && supplemental.Basis.Round == intake.SourceReviewRound && (check == null || check.AtUtc <= supplemental.CompletedAtUtc);
        bool returnedEvidenceChanged = latest?.State == "Returned" && !current && latest.Decision != null
            && (check == null || check.AtUtc <= latest.Decision.AtUtc);
        var reviews = intake.SourceReviews;
        bool reviewersComplete = reviews.Count >= 2 && reviews.Select(r => r.ReviewerId).Distinct().Count() == reviews.Count
            && !await db.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == articleId &&
                (p.SoVong > intake.SourceReviewRound || p.SoVong == intake.SourceReviewRound &&
                 (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá")));
        string? evidenceBlock = !active ? "Bài không ở bước xử lý bản sửa sau phản biện."
            : withdrawal ? "Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra."
            : supplementPending ? "Có yêu cầu phản biện bổ sung đang chờ xử lý. Hoàn tất hoặc Tổng biên tập hủy yêu cầu trước khi quyết định."
            : supplementNeedsCheck ? "Đã nhận phiếu bổ sung. Biên tập viên cần lưu đối chiếu mới và tổng hợp lại toàn bộ phiếu."
            : intake.SubmissionId == null || intake.MissingItems.Count > 0 ? "Chưa xác minh đủ hồ sơ đúng lần tác giả nộp."
            : !reviewersComplete ? "Chưa đủ phiếu độc lập đã nộp của vòng nguồn hoặc đã mở vòng phản biện mới."
            : returnedEvidenceChanged ? "Bằng chứng đã đổi sau tờ trình bị trả. Biên tập viên cần lưu lại kết quả đối chiếu."
            : completedRereview != null && check?.Id == completedRereview.Package.CheckId ? "Đã nhận phiếu tái phản biện. Biên tập viên cần lưu đối chiếu và tổng hợp theo vòng mới."
            : check == null ? "Biên tập viên cần lưu kết quả đối chiếu cho bản sửa hiện tại."
            : null;
        bool priorTerminalSameSubmission = !(reconsideration?.SourceDecisionId==latest?.Id&&reconsideration?.DecisionKind==RevisionProposalKind) && latest != null && latest.Evidence.SubmissionId == intake.SubmissionId
            && latest.State is "Accepted" or "Rejected" or "RevisionRequested" or "RereviewRequired"
            && (completedRereview == null || latest.Evidence.SourceReviewRound >= completedRereview.Package.TargetReviewRound);
        bool edit = role == "Editor" && evidenceBlock == null && !pending && !priorTerminalSameSubmission;
        bool decide = role == "EIC" && evidenceBlock == null && pending && current;
        string stage = pending && !current ? "Stale" : latest == null || latest.Evidence.SubmissionId != intake.SubmissionId
            ? "Editing" : latest.State;
        string? block = evidenceBlock ?? (pending && !current ? "Bằng chứng đã thay đổi sau khi trình. Trả Biên tập viên để đối chiếu và trình lại."
            : role == "Editor" && pending ? "Đã trình Tổng biên tập; bản tờ trình này đang khóa chỉnh sửa."
            : priorTerminalSameSubmission ? "Tổng biên tập đã quyết định cho lần nộp này. Xử lý bước tiếp theo theo quyết định."
            : role == "EIC" && !pending ? "Chưa có tờ trình đang chờ quyết định." : null);
        var access = new RevisionDecisionAccess(true, edit, edit,
            role == "EIC" && pending && active && !withdrawal && !supplementPending,
            decide && RevisionCheckComplete(check) && !rereviewRequired, decide, decide, decide && RevisionCheckComplete(check), true, block);
        string revision = RevisionHash(new { Basis = RevisionBasis(intake), role, withdrawal, SupplementalId = supplemental?.Id, SupplementalState = supplemental?.State,
            Records = rows.Select(r => new { r.Id, r.State, Version = Convert.ToBase64String(r.RowVersion) }) });
        return new(articleId, intake.ArticleCode, intake.Title, intake.ArticleStatus, stage, revision, current, rereviewRequired, intake, latest, history, access);
    }

    public async Task<IReadOnlyList<RevisionDecisionQueueItem>> RevisionDecisionQueue(int actor)
    {
        var ids = await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == RevisionProposalKind && r.State == "PendingEic")
            .Select(r => r.ArticleId!.Value).Distinct().ToListAsync();
        // Author/co-author dossiers are omitted, including a dual-role account.
        var result = new List<RevisionDecisionQueueItem>();
        if (!await db.NguoiDungVaiTros.AnyAsync(r => r.MaNguoiDung == actor && r.VaiTro.TenVaiTro == "Tổng biên tập")
            || !await db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai)) throw new UnauthorizedAccessException();
        foreach (int id in ids)
        {
            RevisionDecisionSnapshot snapshot;
            try { snapshot = await ReadRevisionDecision(id, actor, "EIC"); } catch (UnauthorizedAccessException) { continue; }
            if (snapshot.Proposal?.State != "PendingEic" || !snapshot.Access.CanReturnToEditor) continue;
            result.Add(new(id, snapshot.ArticleCode, snapshot.Title, snapshot.Proposal.Id,
                snapshot.Proposal.Evidence.SubmissionId, snapshot.Proposal.AtUtc, snapshot.EvidenceCurrent));
        }
        return result.OrderBy(r => r.SubmittedAtUtc).ThenBy(r => r.ArticleId).ToArray();
    }

    public async Task<RevisionDecisionSnapshot> WriteRevisionDecision(int articleId, int actor, RevisionDecisionCommand command)
    {
        Validate(command);
        bool isDecision = command.Action == "Decide";
        if (command.RequestId == Guid.Empty || command.SubmissionId == Guid.Empty
            || command.Action is not ("SaveProposal" or "Submit" or "Decide")
            || command.WorkRole != (isDecision ? "EIC" : "Editor")) throw new UnauthorizedAccessException();
        if (isDecision && command.Proposal != null || !isDecision && command.Decision != null)
            throw new ArgumentException("Quyết định Tổng biên tập không được thay nội dung tờ trình của Biên tập viên.");
        string fingerprint = RevisionHash(new { articleId, actor, command });
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var article = await ScreeningActor(articleId, actor, command.WorkRole);
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == command.RequestId);
        if (receipt != null)
        {
            if (receipt.ArticleId != articleId || receipt.UserId != actor || receipt.Kind != "RevisionDecisionCommand")
                throw new InvalidOperationException("Mã thao tác đã dùng cho hồ sơ khác.");
            using var json = JsonDocument.Parse(receipt.Payload);
            if (json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint) throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return json.RootElement.GetProperty("Document").Deserialize<RevisionDecisionSnapshot>()!;
        }
        var before = await ReadRevisionDecision(articleId, actor, command.WorkRole);
        if (before.Revision != command.ExpectedRevision || before.Intake.SubmissionId != command.SubmissionId
            || before.Proposal?.Id != command.ProposalId) throw new DbUpdateConcurrencyException();
        var user = (await db.NguoiDungs.FindAsync(actor))!;
        if (!isDecision)
        {
            if (!before.Access.CanSaveProposal || command.Action == "Submit" && !before.Access.CanSubmit)
                throw new InvalidOperationException(before.Access.BlockReason ?? "Không được sửa hoặc trình tờ trình.");
            var draft = command.Proposal ?? throw new ArgumentException("Thiếu nội dung tờ trình.");
            draft = draft with { Summary = (draft.Summary ?? "").Trim() };
            if (draft.Recommendation is not ("Accept" or "Reject" or "RequestRevision" or "RequireRereview" or "SeekGuidance")
                || draft.Summary.Length is < 10 or > 4000) throw new ArgumentException("Chọn đề xuất và nhập tổng hợp từ 10 đến 4000 ký tự.");
            if (command.Action == "Submit" && draft.Recommendation is "Accept" or "RequireRereview" && !RevisionCheckComplete(CurrentRevisionCheck(before.Intake)))
                throw new ArgumentException("Cần kết quả đối chiếu đủ nội dung trước khi đề xuất chấp nhận hoặc tái phản biện.");
            if (command.Action == "Submit" && draft.Recommendation == "Accept" && before.RereviewRequired)
                throw new ArgumentException("Quyết định trước yêu cầu tái phản biện. Chưa thể đề xuất chấp nhận khi chưa hoàn tất vòng đó.");
            WorkflowRecord? row = before.Proposal?.State == "Editing"
                ? await db.WorkflowRecords.SingleAsync(r => r.Id == before.Proposal.Id) : null;
            if (row == null) { row = new() { ArticleId = articleId, UserId = actor, Kind = RevisionProposalKind }; db.WorkflowRecords.Add(row); }
            string state = command.Action == "Submit" ? "PendingEic" : "Editing";
            var proposal = new RevisionProposal(row.Id, state, RevisionBasis(before.Intake), actor, user.HoTen,
                DateTime.UtcNow, draft, before.Intake, null);
            row.State = state; row.Payload = JsonSerializer.Serialize(proposal); row.UpdatedUtc = DateTime.UtcNow;
            if (state == "PendingEic")
            {
                var independentGrant=await ConcernReconsiderationFor(articleId);
                var eics = await db.NguoiDungVaiTros.Where(r => r.VaiTro.TenVaiTro == "Tổng biên tập" && r.NguoiDung.TrangThai
                    && (independentGrant==null||r.MaNguoiDung==independentGrant.AuthorityId) && r.MaNguoiDung != article.MaNguoiDung && !db.DongTacGias.Any(d => d.MaBaiBao == articleId && (d.MaNguoiDung == r.MaNguoiDung || d.Email == r.NguoiDung.Email)))
                    .Select(r => r.MaNguoiDung).Distinct().ToListAsync();
                foreach (int eic in eics) db.ThongBaos.Add(new() { MaNguoiDung = eic, MaBaiBao = articleId,
                    VaiTroScope = "Chung", LoaiSuKien = "RevisionProposal", TieuDe = "Tờ trình bản sửa " + before.ArticleCode,
                    NoiDung = "Biên tập viên đã trình hồ sơ bản sửa để xem xét quyết định.", LienKetDieuHuong = "revision-decision:" + articleId, NgayTaoUtc = DateTime.UtcNow });
            }
        }
        else
        {
            var decision = command.Decision ?? throw new ArgumentException("Thiếu quyết định Tổng biên tập.");
            decision = decision with { InternalReason = (decision.InternalReason ?? "").Trim(), AuthorNotice = (decision.AuthorNotice ?? "").Trim(),
                RereviewInstructions = decision.RereviewInstructions?.Trim() };
            if (decision.InternalReason.Length is < 10 or > 4000 || decision.AuthorNotice.Length > 2000)
                throw new ArgumentException("Nhập căn cứ nội bộ 10–4000 ký tự; thông báo tác giả tối đa 2000 ký tự.");
            bool allowed = decision.Decision switch { "ReturnToEditor" => before.Access.CanReturnToEditor,
                "Accept" => before.Access.CanAccept, "Reject" => before.Access.CanReject, "RequestRevision" => before.Access.CanRequestRevision,
                "RequireRereview" => before.Access.CanRequireRereview, _ => false };
            if (!allowed || before.Proposal == null) throw new InvalidOperationException(before.Access.BlockReason ?? "Không được ra quyết định này.");
            bool authorDecision = decision.Decision is "Accept" or "Reject" or "RequestRevision";
            if (authorDecision && decision.AuthorNotice.Length < 10) throw new ArgumentException("Nhập nội dung quyết định gửi tác giả từ 10 đến 2000 ký tự.");
            if (!authorDecision && decision.AuthorNotice.Length > 0) throw new ArgumentException("Trả Biên tập viên/tổ chức tái phản biện là yêu cầu nội bộ; không dùng thông báo tác giả.");
            if (decision.Decision == "RequestRevision")
            {
                if (decision.RevisionScope is not ("Minor" or "Major") || decision.RereviewRequired == null
                    || decision.RevisionDue == null || decision.RevisionDue.Value.Date <= WorkflowTools.VietnamNow.Date
                    || decision.RevisionScope == "Major" && decision.RereviewRequired != true)
                    throw new ArgumentException("Yêu cầu sửa cần phạm vi nhỏ/lớn, hạn tương lai và chỉ định tái phản biện rõ; sửa lớn phải tái phản biện.");
            }
            else if (decision.RevisionScope != null || decision.RevisionDue != null || decision.RereviewRequired != null)
                throw new ArgumentException("Phạm vi và hạn sửa chỉ thuộc quyết định yêu cầu tác giả sửa.");
            if ((decision.Decision == "RequireRereview" || decision.RereviewRequired == true)
                && (decision.RereviewInstructions?.Length is not >= 10 or > 4000))
                throw new ArgumentException("Nêu phạm vi cần tái phản biện từ 10 đến 4000 ký tự.");
            if (decision.Decision != "RequireRereview" && decision.RereviewRequired != true && !string.IsNullOrEmpty(decision.RereviewInstructions))
                throw new ArgumentException("Không nhập yêu cầu tái phản biện cho quyết định không có tái phản biện.");
            int? target = decision.Decision == "RequireRereview" || decision.RereviewRequired == true ? before.Intake.SourceReviewRound + 1 : null;
            string state = decision.Decision switch { "ReturnToEditor" => "Returned", "Accept" => "Accepted", "Reject" => "Rejected",
                "RequestRevision" => "RevisionRequested", _ => "RereviewRequired" };
            var decided = before.Proposal with { State = state, Decision = new(actor, user.HoTen, DateTime.UtcNow, decision, target) };
            var row = await db.WorkflowRecords.SingleAsync(r => r.Id == decided.Id);
            row.State = state; row.Payload = JsonSerializer.Serialize(decided); row.UpdatedUtc = DateTime.UtcNow;
            string old = article.TrangThai;
            if (decision.Decision == "Accept") await SealAcademicAcceptance(articleId, row.Id, actor, before.Intake.CleanFileId ?? 0, before.Intake.SubmissionId);
            if (authorDecision)
            {
                string notice = decision.AuthorNotice;
                if (decision.Decision == "RequestRevision") notice += "\nPhạm vi: " + (decision.RevisionScope == "Major" ? "Sửa lớn" : "Sửa nhỏ")
                    + ". Hạn nộp: " + decision.RevisionDue!.Value.ToString("dd/MM/yyyy")
                    + (decision.RereviewRequired == true ? ". Cần tái phản biện sau khi sửa." : ". Không yêu cầu tái phản biện.");
                if (notice.Length > 2000) throw new ArgumentException("Rút gọn thông báo tác giả để tổng nội dung và phạm vi/hạn sửa không quá 2000 ký tự.");
                article.TrangThai = decision.Decision switch { "Accept" => "Đã chấp nhận", "Reject" => "Từ chối", _ => "Chờ chỉnh sửa" };
                article.NgayCapNhat = WorkflowTools.VietnamNow;
                db.LichSuTrangThais.Add(new() { MaBaiBao = articleId, MaNguoiThucHien = actor, TrangThaiCu = old,
                    TrangThaiMoi = article.TrangThai, NgayChuyen = article.NgayCapNhat,
                    GhiChu = "Tổng biên tập quyết định " + decision.Decision + " theo tờ trình " + decided.Id + ". Căn cứ đầy đủ lưu trong hồ sơ tờ trình.",
                    ThongBaoChoTacGia = notice });
                var author = (await db.NguoiDungs.FindAsync(article.MaNguoiDung))!;
                db.EmailOutboxes.Add(AuthorWorkflowNotifications.Decision(author.Email, author.HoTen, article, notice, settings.Value.PublicWebBaseUrl));
                NotifyAuthor(article, "RevisionDecision", "Quyết định bài " + before.ArticleCode,
                    "Tổng biên tập đã có quyết định cho bản sửa. Mở lịch sử hồ sơ để xem thông báo và yêu cầu đầy đủ.", $"author.html?articleId={articleId}");
            }
            db.ThongBaos.Add(new() { MaNguoiDung = before.Proposal.EditorId, MaBaiBao = articleId,
                VaiTroScope = "Chung", LoaiSuKien = "RevisionDecision", TieuDe = "Kết quả tờ trình " + before.ArticleCode,
                NoiDung = "Tổng biên tập đã xử lý tờ trình. Mở hồ sơ để xem quyết định và căn cứ đầy đủ.", LienKetDieuHuong = "revision-decision:" + articleId, NgayTaoUtc = DateTime.UtcNow });
        }
        await db.SaveChangesAsync();
        var after = await ReadRevisionDecision(articleId, actor, command.WorkRole);
        db.WorkflowRecords.Add(new() { Id = command.RequestId, ArticleId = articleId, UserId = actor, Kind = "RevisionDecisionCommand",
            State = "Succeeded", Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = after }) });
        await db.SaveChangesAsync(); await tx.CommitAsync(); return after;
    }
}
