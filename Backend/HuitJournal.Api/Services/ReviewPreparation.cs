using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Infrastructure;
using HuitJournal.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HuitJournal.Api.Services;

public partial class JournalWorkflowService
{
    private const string PreparationKind = "ReviewPreparation";

    public async Task<object> ReviewPreparationQueue(int actor)
    {
        string? email = await db.NguoiDungs.Where(u => u.MaNguoiDung == actor && u.TrangThai
            && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Ban biên tập")).Select(u => u.Email).SingleOrDefaultAsync();
        if (email == null) throw new UnauthorizedAccessException();
        return await db.BaiBaos.AsNoTracking().Where(b => b.TrangThai == "Đang phản biện" && b.MaNguoiDung != actor
            && !b.DongTacGias.Any(c => c.MaNguoiDung == actor || c.Email == email)
            && !b.PhanCongPhanBiens.Any() && !b.ThuMucBaiBaos.Any(f => f.SoVong > 1)
            && db.WorkflowRecords.Any(r => r.ArticleId == b.MaBaiBao && r.Kind == DossierKind && r.State == "ApprovedForReview")
            && !db.WorkflowRecords.Any(r => r.ArticleId == b.MaBaiBao && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active")))))
            .OrderBy(b => b.NgayCapNhat).ThenBy(b => b.MaBaiBao)
            .Select(b => new { ArticleId = b.MaBaiBao, ArticleCode = "JST-" + b.MaBaiBao,
                Title = b.TieuDe, Field = b.ChuyenNganh.TenChuyenNganh }).ToListAsync();
    }

    public async Task<ReviewPreparationDocument> ReadReviewPreparation(int articleId, int actor)
    {
        var article = await ScreeningActor(articleId, actor, "Editor");
        var source = await ScreeningSource(articleId);
        var approval = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == DossierKind);
        var preparation = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == PreparationKind);
        var state = WorkflowTools.Read<ReviewPreparationState>(preparation);
        var files = await db.ThuMucBaiBaos.AsNoTracking().Where(f => f.MaBaiBao == articleId)
            .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).ToListAsync();
        var assignments = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.MaBaiBao == articleId)
            .OrderBy(p => p.ThuTuUuTien).ThenBy(p => p.MaPhanCong)
            .Select(p => new ReviewPreparationAssignment(p.MaPhanCong, p.MaNguoiDung, p.ChuyenGia.HoTen,
                p.ThuTuUuTien, p.TrangThai, p.HanPhanHoi, p.HanHoanThanh)).ToListAsync();
        bool withdrawal = await db.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active"))));
        string? approvalRevision = approval == null ? null : Convert.ToBase64String(approval.RowVersion);
        bool approved = approval?.State == "ApprovedForReview" && source != null
            && FlowDraft(approval, source.MaThuMuc).SourceFileId == source.MaThuMuc && article.TrangThai == "Đang phản biện";
        var recovered = await LegacyReviewRecoveryBinding.Current(db, env.ContentRootPath, articleId);
        approved = approved || recovered != null && article.TrangThai == "Đang phản biện";
        bool firstRound = (source?.SoVong ?? 1) == 1 && !files.Any(f => f.SoVong > 1);
        bool bound = state != null && state.SourceFileId == source?.MaThuMuc && (state.ApprovalRevision == approvalRevision || recovered != null);
        var anonymous = bound ? files.SingleOrDefault(f => f.MaThuMuc == state!.AnonymousFileId
            && f.SoVong == 1 && f.LoaiThuMuc is "File ẩn danh" or "Bản thảo ẩn danh") : null;
        bool anonymousReady = anonymous != null && state!.AuthorsRemoved && state.MetadataRemoved && state.ManuscriptChecked
            && UploadStoragePaths.ResolveExistingFile(env.ContentRootPath, anonymous.DuongDan) != null;
        bool editable = approved && firstRound && !withdrawal && assignments.Count == 0;
        string? block = !approved ? "Cần Tổng biên tập duyệt đúng bản thảo hiện tại trước khi chuẩn bị phản biện."
            : !firstRound ? "Màn này chỉ chuẩn bị lời mời ban đầu Vòng 1."
            : withdrawal ? "Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra."
            : assignments.Count > 0 ? "Đã có phân công; tiếp tục tại Theo dõi phản biện." : null;
        string revision = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
            Source = source?.MaThuMuc, Approval = approvalRevision, article.TrangThai, withdrawal,
            Preparation = preparation == null ? null : Convert.ToBase64String(preparation.RowVersion),
            AnonymousReady = anonymousReady, Assignments = assignments }))));
        var candidates = await ReviewCandidates(article, actor);
        string field = await db.ChuyenNganhs.Where(f => f.MaChuyenNganh == article.MaChuyenNganh).Select(f => f.TenChuyenNganh).SingleAsync();
        return new(articleId, $"JST-{articleId:D4}", article.TieuDe, field, 1, source?.MaThuMuc ?? 0,
            anonymousReady ? anonymous!.MaThuMuc : null, assignments.Count > 0 ? "InvitationsQueued" : "Preparing", revision,
            files.Select(f => new ReviewPreparationFile(f.MaThuMuc, f.TenThuMuc, f.LoaiThuMuc, f.KichThuoc, f.SoVong)).ToArray(),
            candidates, assignments, new(true, editable, editable && anonymousReady, files.Count > 0, block));
    }

    private async Task<IReadOnlyList<ReviewCandidate>> ReviewCandidates(BaiBao article, int actor)
    {
        var users = await db.NguoiDungs.AsNoTracking().Where(u => u.TrangThai
            && u.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Chuyên gia phản biện"))
            .Include(u => u.NguoiDungChuyenMons).ThenInclude(c => c.ChuyenNganh).OrderBy(u => u.HoTen).ToListAsync();
        var coauthors = await db.DongTacGias.AsNoTracking().Where(c => c.MaBaiBao == article.MaBaiBao).ToListAsync();
        var author = await db.NguoiDungs.AsNoTracking().SingleAsync(u => u.MaNguoiDung == article.MaNguoiDung);
        var loads = await db.PhanCongPhanBiens.AsNoTracking().Where(p => p.TrangThai == "Chờ phản hồi"
            || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá")
            .GroupBy(p => p.MaNguoiDung).Select(g => new { Id = g.Key, Count = g.Count() }).ToDictionaryAsync(x => x.Id, x => x.Count);
        return users.Select(u =>
        {
            string? reason = u.MaNguoiDung == article.MaNguoiDung || string.Equals(u.Email, author.Email, StringComparison.OrdinalIgnoreCase)
                || string.Equals(u.HoTen, author.HoTen, StringComparison.OrdinalIgnoreCase) ? "Là tác giả bản thảo."
                : coauthors.Any(c => c.MaNguoiDung == u.MaNguoiDung || string.Equals(c.Email, u.Email, StringComparison.OrdinalIgnoreCase)
                    || string.Equals(c.HoTen, u.HoTen, StringComparison.OrdinalIgnoreCase)) ? "Là đồng tác giả bản thảo."
                : u.MaNguoiDung == actor ? "Là Biên tập viên đang thực hiện phân công."
                : !u.NguoiDungChuyenMons.Any(c => c.MaChuyenNganh == article.MaChuyenNganh) ? "Không đúng chuyên ngành." : null;
            return new ReviewCandidate(u.MaNguoiDung, u.HoTen, u.DonVi,
                string.Join(", ", u.NguoiDungChuyenMons.Select(c => c.ChuyenNganh.TenChuyenNganh)),
                loads.GetValueOrDefault(u.MaNguoiDung), reason == null, reason);
        }).ToArray();
    }

    public async Task<ReviewPreparationDocument> WriteReviewPreparation(int articleId, int actor, ReviewPreparationCommand dto)
    {
        Validate(dto);
        if (dto.WorkRole != "Editor") throw new UnauthorizedAccessException();
        if (dto.RequestId == Guid.Empty || dto.Action is not ("UploadAnonymous" or "Invite")) throw new ArgumentException("Thao tác không hợp lệ.");
        if (dto.AnonymousFile != null) await WorkflowFileStorage.ValidateAsync(dto.AnonymousFile);
        string? fileHash = null;
        if (dto.AnonymousFile != null)
        { await using var stream = dto.AnonymousFile.OpenReadStream(); fileHash = Convert.ToHexString(await SHA256.HashDataAsync(stream)); }
        string fingerprint = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(new {
            articleId, actor, dto.ExpectedRevision, dto.SourceFileId, dto.WorkRole, dto.Action, dto.AuthorsRemoved,
            dto.MetadataRemoved, dto.ManuscriptChecked, dto.ReviewersJson, dto.ResponseDue, dto.CompletionDue, fileHash }))));
        await using var tx = await db.Database.BeginTransactionAsync();
        await WorkflowTools.LockAsync(db, "Journal:Article:" + articleId);
        var article = await ScreeningActor(articleId, actor, "Editor");
        var receipt = await db.WorkflowRecords.AsNoTracking().SingleOrDefaultAsync(r => r.Id == dto.RequestId);
        if (receipt != null)
        {
            using var previous = JsonDocument.Parse(receipt.Payload);
            if (receipt.Kind != "ReviewPreparationCommand" || receipt.ArticleId != articleId || receipt.UserId != actor
                || previous.RootElement.GetProperty("Fingerprint").GetString() != fingerprint)
                throw new InvalidOperationException("Mã thao tác đã dùng cho nội dung khác.");
            return previous.RootElement.GetProperty("Document").Deserialize<ReviewPreparationDocument>()!;
        }
        var before = await ReadReviewPreparation(articleId, actor);
        if (dto.ExpectedRevision != before.Revision || dto.SourceFileId != before.SourceFileId) throw new DbUpdateConcurrencyException();
        if (dto.Action == "UploadAnonymous" ? !before.Access.CanUploadAnonymous : !before.Access.CanInvite)
            throw new InvalidOperationException(before.Access.BlockReason ?? "Cần lưu bản ẩn danh trước khi tạo lời mời.");
        var record = await db.WorkflowRecords.SingleOrDefaultAsync(r => r.ArticleId == articleId && r.Kind == PreparationKind);
        record ??= new WorkflowRecord { ArticleId = articleId, UserId = actor, Kind = PreparationKind, State = "Preparing" };
        if (db.Entry(record).State == EntityState.Detached) db.WorkflowRecords.Add(record);
        string? newPhysical = null;
        try
        {
            if (dto.Action == "UploadAnonymous")
            {
                if (dto.AnonymousFile == null || !dto.AuthorsRemoved || !dto.MetadataRemoved || !dto.ManuscriptChecked)
                    throw new ArgumentException("Chọn file và xác nhận đã rà tác giả, thuộc tính/chú thích và nội dung bản thảo.");
                string extension = Path.GetExtension(dto.AnonymousFile.FileName).ToLowerInvariant();
                string relative = "Submissions/Anonymous_R1_" + Guid.NewGuid().ToString("N") + extension;
                newPhysical = Path.Combine(UploadStoragePaths.GetRoot(env.ContentRootPath), relative.Replace('/', Path.DirectorySeparatorChar));
                Directory.CreateDirectory(Path.GetDirectoryName(newPhysical)!);
                await using (var target = new FileStream(newPhysical, FileMode.CreateNew)) await dto.AnonymousFile.CopyToAsync(target);
                var file = new ThuMucBaiBao { MaBaiBao = articleId, TenThuMuc = "BanThaoAnDanh_Vong1" + extension,
                    DuongDan = "/Uploads/" + relative, LoaiThuMuc = "File ẩn danh", KichThuoc = dto.AnonymousFile.Length,
                    SoVong = 1, NgayTaiLen = WorkflowTools.VietnamNow };
                db.ThuMucBaiBaos.Add(file); await db.SaveChangesAsync();
                var approval = await db.WorkflowRecords.SingleAsync(r => r.ArticleId == articleId && r.Kind == DossierKind);
                record.Payload = JsonSerializer.Serialize(new ReviewPreparationState { SourceFileId = before.SourceFileId,
                    ApprovalRevision = Convert.ToBase64String(approval.RowVersion), AnonymousFileId = file.MaThuMuc,
                    AuthorsRemoved = true, MetadataRemoved = true, ManuscriptChecked = true });
                AddScreeningHistory(article, actor, article.TrangThai, "Biên tập viên lưu bản ẩn danh Vòng 1 theo bản thảo đã duyệt", null);
            }
            else
            {
                if (dto.AnonymousFile != null) throw new ArgumentException("Lưu bản ẩn danh trước, sau đó tạo lời mời.");
                int[] ids = JsonSerializer.Deserialize<int[]>(dto.ReviewersJson ?? "[]") ?? [];
                if (ids.Length != 4 || ids.Any(i => i <= 0) || ids.Distinct().Count() != 4)
                    throw new ArgumentException("Chọn đúng 4 chuyên gia khác nhau: 2 mời trước, 2 dự phòng.");
                foreach (int id in ids)
                {
                    var candidate = before.Candidates.SingleOrDefault(c => c.ReviewerId == id);
                    if (candidate?.CanSelect != true) throw new ArgumentException(candidate?.UnavailableReason ?? "Chuyên gia không còn đủ điều kiện.");
                }
                var today = WorkflowTools.VietnamNow.Date;
                if (!dto.ResponseDue.HasValue || !dto.CompletionDue.HasValue || dto.ResponseDue.Value.Date < today
                    || dto.ResponseDue.Value.Date > today.AddDays(180) || dto.CompletionDue.Value.Date < dto.ResponseDue.Value.Date.AddDays(3)
                    || dto.CompletionDue.Value.Date > today.AddDays(365))
                    throw new ArgumentException("Hạn trả lời từ hôm nay, trong 180 ngày; hạn nộp sau đó ít nhất 3 ngày và trong 365 ngày.");
                var invitationTemplate = await InvitationTemplateStore.Load(db, "Initial");
                var rows = new List<PhanCongPhanBien>();
                for (int i = 0; i < ids.Length; i++)
                {
                    var row = new PhanCongPhanBien { MaBaiBao = articleId, MaNguoiDung = ids[i], SoVong = 1,
                        NgayPhanCong = WorkflowTools.VietnamNow, ThuTuUuTien = i + 1, LaChiDinhTrucTiep = false,
                        TrangThai = i < 2 ? "Chờ phản hồi" : "Trong hàng đợi",
                        HanPhanHoi = i < 2 ? dto.ResponseDue.Value.Date : null, HanHoanThanh = i < 2 ? dto.CompletionDue.Value.Date : null };
                    db.PhanCongPhanBiens.Add(row); rows.Add(row);
                    if (i < 2)
                    {
                        var reviewer = await db.NguoiDungs.SingleAsync(u => u.MaNguoiDung == ids[i]);
                        db.EmailOutboxes.Add(await ReviewerMailResponse.Mail(db, row, invitationTemplate, "MoiPhanBien", reviewer, article,
                            config["EmailVerification:PublicWebBaseUrl"] ?? "http://localhost:8088", config["EmailVerification:PublicApiBaseUrl"]));
                    }
                }
                record.State = "InvitationsQueued";
                var invitationState = WorkflowTools.Read<ReviewPreparationState>(record)!;
                invitationState.ResponseWindowDays = Math.Max(1, (dto.ResponseDue.Value.Date - today).Days);
                invitationState.CompletionWindowDays = Math.Max(invitationState.ResponseWindowDays.Value + 3, (dto.CompletionDue.Value.Date - today).Days);
                record.Payload = JsonSerializer.Serialize(invitationState);
                db.WorkflowRecords.Add(new() { ArticleId = articleId, UserId = actor, Kind = "ReviewPriorityQueue", State = "Active",
                    Payload = JsonSerializer.Serialize(new { ArticleId = articleId, Round = 1, AssignedBy = actor,
                        Reviewers = ids.Select((id, index) => new { UserId = id, Priority = index + 1 }), CreatedAtUtc = DateTime.UtcNow }) });
                AddScreeningHistory(article, actor, article.TrangThai, "Biên tập viên tạo lời mời Vòng 1: 2 chuyên gia mời trước, 2 dự phòng", null);
                await db.SaveChangesAsync();
                foreach (var row in rows.Take(2)) await ReviewQueueCoordinator.NotifyInvitation(db, row, article);
            }
            record.UpdatedUtc = DateTime.UtcNow; article.NgayCapNhat = WorkflowTools.VietnamNow;
            await db.SaveChangesAsync();
            var document = await ReadReviewPreparation(articleId, actor);
            db.WorkflowRecords.Add(new() { Id = dto.RequestId, ArticleId = articleId, UserId = actor,
                Kind = "ReviewPreparationCommand", State = "Applied", Payload = JsonSerializer.Serialize(new { Fingerprint = fingerprint, Document = document }) });
            await db.SaveChangesAsync(); await tx.CommitAsync();
            return document;
        }
        catch
        {
            if (newPhysical != null && File.Exists(newPhysical)) File.Delete(newPhysical);
            throw;
        }
    }
}

public partial class PhanBienService
{
    private async Task<bool> RequiresInitialPreparation(int articleId, int round, bool allowSupplemental = true) => round == 1
        && await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && r.Kind == "ScreeningDossier")
        && (!allowSupplemental || !await _context.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == articleId && p.SoVong == 1));
}
