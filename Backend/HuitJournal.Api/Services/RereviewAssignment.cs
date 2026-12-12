using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    public async Task<RereviewAssignmentSnapshot> ReadRereviewAssignment(int articleId, int actor, string role)
    {
        var article = await ScreeningActor(articleId, actor, role);
        var package = await ReadRereviewPackage(articleId, actor, role);
        var intake = await ReadRevisionIntake(articleId, actor, role);
        var row = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == RereviewAssignmentBinding.Kind)
            .OrderByDescending(r => r.CreatedUtc).ThenByDescending(r => r.Id).FirstOrDefaultAsync();
        var plan = row == null ? null : RereviewAssignmentBinding.Read(row);
        bool matches = plan != null && plan.Package.Id == package.Package?.Id && plan.Package.DecisionId == package.DecisionId
            && plan.Package.SubmissionId == package.SubmissionId;
        bool invited = matches && plan!.State == "Invited";
        bool valid = invited ? await RereviewAssignmentBinding.Valid(db, env.ContentRootPath, articleId, plan!) : package.PackageCurrent && package.Access.CanUpload;
        // CanUpload is editor-only; EIC still validates exactly the same pre-invitation package.
        if (role == "EIC" && !invited) valid = package.PackageCurrent && package.Stage == "Ready";
        var sourceIds = intake.SourceReviews.Select(r => r.ReviewerId).ToHashSet();
        var candidates = (await ReviewCandidates(article, actor)).Select(c => new RereviewAssignmentCandidate(c.ReviewerId, c.Name, c.Affiliation,
            c.Fields, c.ActiveWorkload, sourceIds.Contains(c.ReviewerId), c.CanSelect, c.UnavailableReason)).OrderByDescending(c => c.PreviousReviewer).ThenBy(c => c.Name).ToArray();
        var assignments = invited ? await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == articleId && p.SoVong == package.TargetReviewRound)
            .OrderBy(p => p.ThuTuUuTien).ThenBy(p => p.MaPhanCong).Select(p => new ReviewPreparationAssignment(p.MaPhanCong, p.MaNguoiDung,
                p.ChuyenGia.HoTen, p.ThuTuUuTien, p.TrangThai, p.HanPhanHoi, p.HanHoanThanh)).ToListAsync() : [];
        bool rosterEligible = matches && plan!.ReviewerIds.All(id => candidates.Any(c => c.ReviewerId == id && c.CanSelect));
        string? block = !valid ? package.Access.BlockReason ?? "Gói file hoặc bằng chứng đã thay đổi. Cần tải lại hồ sơ."
            : invited ? "Đã tạo phân công; tiếp tục tại Theo dõi phản biện."
            : matches && !rosterEligible ? "Danh sách có chuyên gia không còn đủ điều kiện. Biên tập viên cần lập lại danh sách." : null;
        bool editable = valid && !invited;
        string stage = !valid ? "Blocked" : invited ? "Invited" : matches ? plan!.State : "Preparing";
        string revision = RevisionHash(new { PackageRevision = package.Revision, valid, role,
            Plan = row == null ? null : Convert.ToBase64String(row.RowVersion), candidates, assignments });
        return new(articleId, package.ArticleCode, package.Title, article.TrangThai, invited ? plan!.Package.SourceReviewRound : package.SourceReviewRound,
            invited ? plan!.Package.TargetReviewRound : package.TargetReviewRound,
            package.Instructions, stage, revision, package.DecisionId, package.SubmissionId, package.Package?.Id, valid, matches ? plan : null,
            candidates, assignments, new(true, role == "Editor" && editable, role == "EIC" && editable && matches && rosterEligible && plan!.State == "PendingEic",
                role == "EIC" && editable && matches && plan!.State == "PendingEic", role == "Editor" && editable && matches && rosterEligible && plan!.State == "Approved",
                invited && valid, block));
    }

    public async Task<object> RereviewAssignmentQueue(int actor)
    {
        if (!await db.NguoiDungs.AnyAsync(u => u.MaNguoiDung == actor && u.TrangThai && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Tổng biên tập"))) throw new UnauthorizedAccessException();
        var rows = await db.WorkflowRecords.AsNoTracking().Where(r => r.Kind == RereviewAssignmentBinding.Kind && r.State == "PendingEic").ToListAsync();
        var result = new List<object>();
        foreach (int id in rows.Select(r => r.ArticleId!.Value).Distinct())
        {
            try { var s = await ReadRereviewAssignment(id, actor, "EIC"); if (s.Access.CanApprove || s.Access.CanReturn)
                result.Add(new { s.ArticleId, s.ArticleCode, s.Title, PlanId = s.Plan!.Id, s.TargetReviewRound, s.Stage }); }
            catch (UnauthorizedAccessException) { }
        }
        return result;
    }

    public async Task<RereviewAssignmentSnapshot> WriteRereviewAssignment(int articleId, int actor, RereviewAssignmentCommand command)
    {
        Validate(command);
        if (command.RequestId == Guid.Empty || command.PackageId == Guid.Empty || command.Action is not ("Propose" or "Approve" or "Return" or "Invite")) throw new ArgumentException("Thao tác không hợp lệ.");
        if (command.WorkRole != (command.Action is "Approve" or "Return" ? "EIC" : "Editor")) throw new UnauthorizedAccessException();
        string fingerprint = RevisionHash(new { articleId, actor, command });
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var article = await ScreeningActor(articleId, actor, command.WorkRole);
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == command.RequestId);
        if (receipt != null)
        {
            using var json = JsonDocument.Parse(receipt.Payload);
            if (receipt.ArticleId != articleId || receipt.UserId != actor || receipt.Kind != "RereviewAssignmentCommand"
                || json.RootElement.GetProperty("Fingerprint").GetString() != fingerprint) throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return json.RootElement.GetProperty("Document").Deserialize<RereviewAssignmentSnapshot>()!;
        }
        var before = await ReadRereviewAssignment(articleId, actor, command.WorkRole);
        if (before.Revision != command.ExpectedRevision || before.PackageId != command.PackageId || before.Plan?.Id != command.PlanId) throw new DbUpdateConcurrencyException();
        bool allowed = command.Action switch { "Propose" => before.Access.CanPropose, "Approve" => before.Access.CanApprove,
            "Return" => before.Access.CanReturn, _ => before.Access.CanInvite };
        if (!allowed) throw new InvalidOperationException(before.Access.BlockReason ?? "Không được thực hiện thao tác này.");
        var row = before.Plan == null ? null : await db.WorkflowRecords.SingleAsync(r => r.Id == before.Plan.Id);
        var plan = before.Plan;
        if (command.Action == "Propose")
        {
            int[] ids = command.ReviewerIds ?? [];
            if (ids.Length is < 2 or > 4 || ids.Any(i => i <= 0) || ids.Distinct().Count() != ids.Length) throw new ArgumentException("Chọn 2 chuyên gia mời trước và tối đa 2 dự phòng, không trùng người.");
            if (ids.Any(id => !before.Candidates.Any(c => c.ReviewerId == id && c.CanSelect))) throw new ArgumentException("Chuyên gia không còn đủ điều kiện.");
            var today = WorkflowTools.VietnamNow.Date;
            if (!command.ResponseDue.HasValue || !command.CompletionDue.HasValue || command.ResponseDue.Value.Date < today
                || command.ResponseDue.Value.Date > today.AddDays(180) || command.CompletionDue.Value.Date < command.ResponseDue.Value.Date.AddDays(3)
                || command.CompletionDue.Value.Date > today.AddDays(365)) throw new ArgumentException("Hạn trả lời từ hôm nay, trong 180 ngày; hạn nộp sau đó ít nhất 3 ngày và trong 365 ngày.");
            bool needsApproval = ids.Any(id => !before.Candidates.Single(c => c.ReviewerId == id).PreviousReviewer);
            if (needsApproval && (command.Reason?.Trim().Length ?? 0) < 10) throw new ArgumentException("Nêu lý do chọn chuyên gia mới từ 10 đến 2000 ký tự để trình Tổng biên tập.");
            if (row != null) { row.State = "Superseded"; row.UpdatedUtc = DateTime.UtcNow; }
            var package = (await ReadRereviewPackage(articleId, actor, "Editor")).Package!;
            var decision = await db.WorkflowRecords.AsNoTracking().SingleAsync(r => r.Id == package.DecisionId);
            var submission = await db.WorkflowRecords.AsNoTracking().SingleAsync(r => r.Id == package.SubmissionId);
            row = new() { ArticleId = articleId, UserId = actor, Kind = RereviewAssignmentBinding.Kind, State = needsApproval ? "PendingEic" : "Approved" };
            plan = new(row.Id, row.State, package, ids, command.ResponseDue.Value.Date, command.CompletionDue.Value.Date, command.Reason?.Trim() ?? "", actor,
                DateTime.UtcNow, null, null, null, [], (await RereviewSourceHash(articleId, package.CleanFileId))!,
                (await RereviewSourceHash(articleId, package.ResponseFileId))!, Convert.ToBase64String(decision.RowVersion), Convert.ToBase64String(submission.RowVersion));
            db.WorkflowRecords.Add(row);
        }
        else if (command.Action is "Approve" or "Return")
        {
            if (command.Action == "Return" && (command.Reason?.Trim().Length ?? 0) < 10) throw new ArgumentException("Nhập lý do trả danh sách từ 10 đến 2000 ký tự.");
            row!.State = command.Action == "Approve" ? "Approved" : "Returned";
            plan = plan! with { State = row.State, ApprovedBy = command.Action == "Approve" ? actor : null,
                ApprovedAtUtc = command.Action == "Approve" ? DateTime.UtcNow : null, ReturnReason = command.Action == "Return" ? command.Reason?.Trim() : null };
            db.ThongBaos.Add(new() { MaNguoiDung = plan.EditorId, MaBaiBao = articleId, VaiTroScope = "BienTap",
                LoaiSuKien = "RereviewRoster", TieuDe = command.Action == "Approve"
                    ? "Tổng biên tập đã duyệt danh sách tái phản biện" : "Tổng biên tập yêu cầu sửa danh sách tái phản biện",
                NoiDung = ReviewNotificationFactory.Summary(command.Action == "Approve" ? "Mở hồ sơ để gửi lời mời cho các chuyên gia đã được duyệt."
                    : command.Reason?.Trim() ?? "Mở hồ sơ để xem yêu cầu sửa."),
                LienKetDieuHuong = "rereview-assignment:" + articleId, NgayTaoUtc = DateTime.UtcNow });
        }
        else
        {
            if (plan!.ResponseDue < WorkflowTools.VietnamNow.Date) throw new ArgumentException("Hạn đã qua; Biên tập viên cần lập lại danh sách và hạn.");
            if (!await RereviewAssignmentBinding.Valid(db, env.ContentRootPath, articleId, plan)) throw new DbUpdateConcurrencyException();
            var invitationTemplate = await InvitationTemplateStore.Load(db, "Rereview");
            var rows = new List<PhanCongPhanBien>();
            for (int i = 0; i < plan.ReviewerIds.Count; i++)
            {
                var assignment = new PhanCongPhanBien { MaBaiBao = articleId, MaNguoiDung = plan.ReviewerIds[i], SoVong = plan.Package.TargetReviewRound,
                    NgayPhanCong = WorkflowTools.VietnamNow, ThuTuUuTien = i + 1, TrangThai = i < 2 ? "Chờ phản hồi" : "Trong hàng đợi",
                    HanPhanHoi = i < 2 ? plan.ResponseDue : null, HanHoanThanh = i < 2 ? plan.CompletionDue : null };
                db.PhanCongPhanBiens.Add(assignment); rows.Add(assignment);
                if (i < 2) db.EmailOutboxes.Add(await ReviewerMailResponse.Mail(db, assignment, invitationTemplate, "MoiTaiPhanBien", (await db.NguoiDungs.FindAsync(assignment.MaNguoiDung))!, article,
                    ReviewWebUrl(), config["EmailVerification:PublicApiBaseUrl"]));
            }
            await db.SaveChangesAsync();
            foreach (var assignment in rows.Take(2)) await ReviewQueueCoordinator.NotifyInvitation(db, assignment, article);
            row!.State = "Invited"; plan = plan with { State = row.State, Assignments = rows.Select(p => new RereviewBoundAssignment(p.MaPhanCong, p.MaNguoiDung, p.ThuTuUuTien!.Value)).ToArray() };
            // Invitation creation is not acceptance; article changes only when two reviewers actually accept.
        }
        row!.Payload = JsonSerializer.Serialize(plan); row.UpdatedUtc = DateTime.UtcNow;
        AddScreeningHistory(article, actor, article.TrangThai, "Tái phản biện vòng " + before.TargetReviewRound + ": " + command.Action, null);
        article.NgayCapNhat = WorkflowTools.VietnamNow;
        await db.SaveChangesAsync();
        var after = await ReadRereviewAssignment(articleId, actor, command.WorkRole);
        db.WorkflowRecords.Add(new() { Id = command.RequestId, ArticleId = articleId, UserId = actor, Kind = "RereviewAssignmentCommand", State = "Succeeded",
            Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = after }) });
        await db.SaveChangesAsync(); await tx.CommitAsync(); return after;
    }

    private async Task<RereviewAssignmentPlan?> CompletedRereview(int articleId, Guid? submissionId)
    {
        if (submissionId == null) return null;
        var supplemental = await SupplementalReviewBinding.Latest(db, articleId);
        var plans = await db.WorkflowRecords.AsNoTracking().Where(r => r.ArticleId == articleId && r.Kind == RereviewAssignmentBinding.Kind && r.State == "Invited").ToListAsync();
        foreach (var plan in plans.Select(RereviewAssignmentBinding.Read).Where(p => p.Package.SubmissionId == submissionId).OrderByDescending(p => p.Package.TargetReviewRound))
        {
            var rows = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == articleId && p.SoVong == plan.Package.TargetReviewRound)
                .Select(p => new { p.MaPhanCong, p.MaNguoiDung, p.TrangThai, HasReport = p.PhieuDanhGia != null }).ToListAsync();
            if (rows.Any(p => p.TrangThai is "Chờ phản hồi" or "Đồng ý phản biện" or "Đang đánh giá"
                && !(supplemental?.State == "Invited" && supplemental.Basis.SubmissionId == submissionId
                    && supplemental.Basis.Round == plan.Package.TargetReviewRound && supplemental.AssignmentId == p.MaPhanCong))) continue;
            var done = rows.Where(p => p.TrangThai == "Đã đánh giá" && p.HasReport && plan.Assignments.Any(a => a.AssignmentId == p.MaPhanCong && a.ReviewerId == p.MaNguoiDung)).ToArray();
            if (done.Select(p => p.MaNguoiDung).Distinct().Count() >= 2 && await RereviewAssignmentBinding.Valid(db, env.ContentRootPath, articleId, plan, false)) return plan;
        }
        return null;
    }
}
