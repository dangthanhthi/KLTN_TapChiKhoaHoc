using Microsoft.EntityFrameworkCore;
using HuitJournal.Api.Data;
using HuitJournal.Api.DTOs;
using HuitJournal.Api.Models;
using HuitJournal.Api.Infrastructure;

namespace HuitJournal.Api.Services;

public partial class PhanBienService : IPhanBienService
{
    private readonly QLTapChiKhoaHocContext _context;
    private readonly IWebHostEnvironment _env;
    private readonly string _publicWebBaseUrl;
    private readonly string _editorialInbox;
    private readonly string? _responseBaseUrl;

    public PhanBienService(QLTapChiKhoaHocContext context, IWebHostEnvironment env, IConfiguration? configuration = null)
    {
        _context = context;
        _env = env;
        _responseBaseUrl = configuration?["EmailVerification:PublicApiBaseUrl"];
        _publicWebBaseUrl = configuration?["EmailVerification:PublicWebBaseUrl"] ?? "http://localhost:8088";
        _editorialInbox = configuration?["Workflow:EditorialInbox"]
            ?? configuration?["EmailVerification:SenderEmail"] ?? "journal@huit.edu.vn";
    }

    public async Task<(bool Success, string Message, int? MaPhanCong)> AssignReviewerAsync(int maNguoiThucHien, PhanCongRequestDto dto)
    {
        try
        {
            await using var transaction = _context.Database.CurrentTransaction == null ? await _context.Database.BeginTransactionAsync() : null;
            await WorkflowTools.LockAsync(_context, "Journal:Article:" + dto.MaBaiBao);
            var baiBao = await _context.BaiBaos.FindAsync(dto.MaBaiBao);
            if (baiBao == null)
            {
                return (false, "Không tìm thấy bài báo.", null);
            }

            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal")))
                return (false, "Hồ sơ đã có tờ trình bản sửa. Tái phản biện cần gói file và phân công gắn quyết định Tổng biên tập; không dùng phân công cũ.", null);

            if (baiBao.TrangThai != "Chờ sơ duyệt" &&
                baiBao.TrangThai != "Chờ quyết định" &&
                baiBao.TrangThai != "Đang phản biện")
            {
                return (false, $"Không thể phân công phản biện khi bài đang ở trạng thái '{baiBao.TrangThai}'.", null);
            }

            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active")))))
                return (false, "Có yêu cầu rút bài đang chờ tòa soạn xử lý.", null);
            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && r.Kind == "ScreeningDossier" && r.State != "ApprovedForReview"))
                return (false, "Hồ sơ cần Tổng biên tập duyệt chuyển phản biện trước khi phân công.", null);
            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && r.Kind == "Submission"))
            {
                var source = await _context.ThuMucBaiBaos.Where(f => f.MaBaiBao == dto.MaBaiBao && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa"))
                    .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).FirstOrDefaultAsync();
                var screening = await _context.WorkflowRecords.Where(r => r.ArticleId == dto.MaBaiBao && r.Kind == "Screening").OrderByDescending(r => r.CreatedUtc).FirstOrDefaultAsync();
                if (source == null || screening?.State != "Approved" || System.Text.Json.JsonDocument.Parse(screening.Payload).RootElement.GetProperty("FileId").GetInt32() != source.MaThuMuc)
                    return (false, "Cần lưu báo cáo sơ duyệt đạt cho bản thảo mới nhất trước khi phân công.", null);
            }

            var reviewer = await _context.NguoiDungs.FindAsync(dto.MaNguoiDungReviewer);
            if (reviewer == null)
            {
                return (false, "Không tìm thấy chuyên gia phản biện.", null);
            }
            if (!reviewer.TrangThai || !await _context.NguoiDungVaiTros.AnyAsync(r =>
                    r.MaNguoiDung == reviewer.MaNguoiDung && r.VaiTro.TenVaiTro == "Chuyên gia phản biện"))
            {
                return (false, "Tài khoản chưa hoạt động hoặc chưa có vai trò chuyên gia phản biện.", null);
            }

            var today = WorkflowTools.VietnamNow.Date;
            var responseDue = (dto.HanPhanHoi ?? today.AddDays(7)).Date;
            var completionDue = (dto.HanHoanThanh ?? today.AddDays(21)).Date;
            if (responseDue < today || completionDue < responseDue.AddDays(3))
            {
                return (false, "Hạn phản hồi phải từ hôm nay; hạn hoàn thành phải sau hạn phản hồi ít nhất 3 ngày.", null);
            }

            // Xác định số vòng phản biện mục tiêu:
            // Ưu tiên dto.SoVong nếu truyền vào
            int targetRound;
            var expectedRound = await CurrentReviewRoundAsync(dto.MaBaiBao);
            if (dto.SoVong.HasValue && dto.SoVong.Value > 0)
            {
                targetRound = dto.SoVong.Value;
            }
            else
            {
                // Kiểm tra vòng cao nhất của bản sửa hoặc bản thảo ẩn danh
                var maxRevisionRound = await _context.ThuMucBaiBaos
                    .Where(f => f.MaBaiBao == dto.MaBaiBao && (f.LoaiThuMuc == "Bản chỉnh sửa" || f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh"))
                    .Select(f => (int?)f.SoVong)
                    .MaxAsync() ?? 1;

                var maxAssignmentRound = await _context.PhanCongPhanBiens
                    .Where(p => p.MaBaiBao == dto.MaBaiBao)
                    .Select(p => (int?)p.SoVong)
                    .MaxAsync() ?? 1;

                targetRound = Math.Max(maxRevisionRound, maxAssignmentRound);
            }
            if (targetRound != expectedRound)
                return (false, $"Bản thảo hiện thuộc Vòng {expectedRound}. Không được phân công vào vòng cũ hoặc bỏ qua vòng hiện tại.", null);

            if (await RequiresInitialPreparation(dto.MaBaiBao, targetRound))
                return (false, "Dùng màn Chuẩn bị phản biện để lưu bản ẩn danh đúng phiên bản và tạo lời mời ban đầu.", null);

            // Ràng buộc quy chuẩn Phản biện kín hai chiều (COPE Double-Blind):
            // Tệp ẩn danh phải thuộc đúng vòng phân công.
            var hasAnonymous = await _context.ThuMucBaiBaos.AnyAsync(f =>
                f.MaBaiBao == dto.MaBaiBao &&
                (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh") &&
                f.SoVong == targetRound);

            if (!hasAnonymous)
            {
                return (false, $"Bài báo #{dto.MaBaiBao} chưa có file 'File ẩn danh' cho Vòng {targetRound}. Để đảm bảo tính khách quan và tuân thủ quy chuẩn phản biện kín hai chiều (Double-Blind), Ban biên tập cần tải lên bản thảo ẩn danh Vòng {targetRound} trước khi phân công chuyên gia.", null);
            }

            if (await _context.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == dto.MaBaiBao &&
                    p.MaNguoiDung == dto.MaNguoiDungReviewer && p.SoVong == targetRound))
            {
                return (false, "Chuyên gia này đã được phân công cho bài báo ở cùng vòng phản biện.", null);
            }

            var existingRoundAssignments = await _context.PhanCongPhanBiens.CountAsync(p =>
                p.MaBaiBao == dto.MaBaiBao && p.SoVong == targetRound && p.TrangThai != "Từ chối phản biện");

            var phanCong = new PhanCongPhanBien
            {
                MaBaiBao = dto.MaBaiBao,
                MaNguoiDung = dto.MaNguoiDungReviewer,
                SoVong = targetRound,
                NgayPhanCong = WorkflowTools.VietnamNow,
                HanPhanHoi = responseDue,
                HanHoanThanh = completionDue,
                TrangThai = "Chờ phản hồi"
            };

            _context.PhanCongPhanBiens.Add(phanCong);
            _context.EmailOutboxes.Add(await ReviewerMailResponse.Mail(_context, phanCong, await InvitationTemplateStore.Load(_context, targetRound > 1 ? "Rereview" : "Initial"), "MoiPhanBien", reviewer, baiBao, _publicWebBaseUrl, _responseBaseUrl));

            _context.ThongBaos.Add(new ThongBao
            {
                MaNguoiDung = dto.MaNguoiDungReviewer,
                VaiTroScope = "PhanBien",
                LoaiSuKien = "LoiMoiPhanBien",
                TieuDe = $"[Lời mời phản biện] Thư mời thẩm định bài #{baiBao.MaBaiBao}",
                NoiDung = $"Ban biên tập trân trọng kính mời Quý Thầy/Cô phản biện bài báo \"{baiBao.TieuDe}\" (Vòng {targetRound}). Hạn phản hồi: {responseDue:dd/MM/yyyy}.",
                LienKetDieuHuong = "reviewer.html",
                MaBaiBao = baiBao.MaBaiBao,
                DaDoc = false,
                NgayTaoUtc = DateTime.UtcNow
            });


            if (existingRoundAssignments >= 2 && !string.IsNullOrWhiteSpace(dto.LyDo))
            {
                _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
                {
                    MaBaiBao = baiBao.MaBaiBao,
                    TrangThaiCu = baiBao.TrangThai,
                    TrangThaiMoi = baiBao.TrangThai,
                    MaNguoiThucHien = maNguoiThucHien,
                    NgayChuyen = WorkflowTools.VietnamNow,
                    GhiChu = $"Ban biên tập mời phản biện bổ sung Vòng {targetRound}. Lý do: {dto.LyDo.Trim()}"
                });
            }

            // SQL Server Trigger TRG_PhanCongPhanBien_KiemTraChuyenMon sẽ tự động kiểm tra:
            // 1. Chuyên ngành chuyên gia có khớp chuyên ngành bài báo không.
            // 2. Chuyên gia có trùng với tác giả chính hoặc bất kỳ đồng tác giả nào (theo Id hoặc Email) không.
            await _context.SaveChangesAsync();

            if (transaction != null) await transaction.CommitAsync();

            return (true, $"Đã phân công chuyên gia {reviewer.HoTen} phản biện bài báo thành công!", phanCong.MaPhanCong);
        }
        catch (DbUpdateException ex)
        {
            var innerMsg = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Ràng buộc nghiệp vụ tòa soạn (Trigger SQL): {innerMsg}", null);
        }
        catch (Exception ex)
        {
            return (false, $"Lỗi: {ex.Message}", null);
        }
    }

    public async Task<(bool Success, string Message)> AssignPriorityQueueAsync(int maNguoiThucHien, PhanCongHangDoiRequestDto dto)
    {
        try
        {
            await using var transaction = _context.Database.CurrentTransaction == null ? await _context.Database.BeginTransactionAsync() : null;
            await WorkflowTools.LockAsync(_context, "Journal:Article:" + dto.MaBaiBao);
            var baiBao = await _context.BaiBaos.FindAsync(dto.MaBaiBao);
            if (baiBao == null) return (false, "Không tìm thấy bài báo.");
            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal")))
                return (false, "Dùng phân công tái phản biện gắn quyết định và gói file đã lưu.");

            if (baiBao.TrangThai != "Chờ sơ duyệt" &&
                baiBao.TrangThai != "Chờ quyết định" &&
                baiBao.TrangThai != "Đang phản biện")
            {
                return (false, $"Không thể phân công phản biện khi bài đang ở trạng thái '{baiBao.TrangThai}'.");
            }

            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active")))))
                return (false, "Có yêu cầu rút bài đang chờ tòa soạn xử lý.");

            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && r.Kind == "ScreeningDossier" && r.State != "ApprovedForReview"))
                return (false, "Hồ sơ cần Tổng biên tập duyệt chuyển phản biện trước khi phân công.");
            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && r.Kind == "Submission"))
            {
                var source = await _context.ThuMucBaiBaos.Where(f => f.MaBaiBao == dto.MaBaiBao && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa"))
                    .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).FirstOrDefaultAsync();
                var screening = await _context.WorkflowRecords.Where(r => r.ArticleId == dto.MaBaiBao && r.Kind == "Screening").OrderByDescending(r => r.CreatedUtc).FirstOrDefaultAsync();
                if (source == null || screening?.State != "Approved" || System.Text.Json.JsonDocument.Parse(screening.Payload).RootElement.GetProperty("FileId").GetInt32() != source.MaThuMuc)
                    return (false, "Cần lưu báo cáo sơ duyệt đạt cho bản thảo mới nhất trước khi phân công.");
            }

            if (dto.DanhSachPhanBien == null || dto.DanhSachPhanBien.Count != 4)
                return (false, "Danh sách phân công phải có đúng 4 chuyên gia theo thứ tự ưu tiên 1, 2, 3, 4.");

            var priorities = dto.DanhSachPhanBien.Select(x => x.ThuTuUuTien).OrderBy(x => x).ToList();
            if (priorities[0] != 1 || priorities[1] != 2 || priorities[2] != 3 || priorities[3] != 4)
                return (false, "Thứ tự ưu tiên của 4 chuyên gia phải lần lượt là 1, 2, 3, 4.");

            var reviewerIds = dto.DanhSachPhanBien.Select(x => x.MaNguoiDung).Distinct().ToList();
            if (reviewerIds.Count != 4)
                return (false, "4 chuyên gia trong hàng đợi phải là 4 tài khoản khác nhau.");

            var today = WorkflowTools.VietnamNow.Date;
            var responseDue = (dto.HanPhanHoi ?? today.AddDays(7)).Date;
            var completionDue = (dto.HanHoanThanh ?? today.AddDays(21)).Date;
            if (responseDue < today || completionDue < responseDue.AddDays(3))
                return (false, "Hạn phản hồi phải từ hôm nay; hạn hoàn thành phải sau hạn phản hồi ít nhất 3 ngày.");

            int targetRound = dto.SoVong ?? await CurrentReviewRoundAsync(dto.MaBaiBao);
            var expectedRound = await CurrentReviewRoundAsync(dto.MaBaiBao);
            if (targetRound != expectedRound)
                return (false, $"Bản thảo hiện thuộc Vòng {expectedRound}. Không được phân công vào vòng cũ hoặc bỏ qua vòng hiện tại.");

            if (await RequiresInitialPreparation(dto.MaBaiBao, targetRound, allowSupplemental: false))
                return (false, "Dùng màn Chuẩn bị phản biện để lưu bản ẩn danh đúng phiên bản và tạo lời mời ban đầu.");

            var hasAnonymous = await _context.ThuMucBaiBaos.AnyAsync(f =>
                f.MaBaiBao == dto.MaBaiBao &&
                (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh") &&
                f.SoVong == targetRound);
            if (!hasAnonymous)
                return (false, $"Bài báo #{dto.MaBaiBao} chưa có file 'File ẩn danh' cho Vòng {targetRound}. Cần tải lên bản thảo ẩn danh trước khi phân công.");

            var coAuthors = await _context.DongTacGias.Where(d => d.MaBaiBao == dto.MaBaiBao).ToListAsync();
            var mainAuthor = await _context.NguoiDungs.FindAsync(baiBao.MaNguoiDung);

            var reviewers = new Dictionary<int, NguoiDung>();
            foreach (var item in dto.DanhSachPhanBien)
            {
                var reviewer = await _context.NguoiDungs.FindAsync(item.MaNguoiDung);
                if (reviewer == null || !reviewer.TrangThai)
                    return (false, $"Chuyên gia #{item.MaNguoiDung} không tồn tại hoặc tài khoản chưa kích hoạt.");

                var hasRole = await _context.NguoiDungVaiTros.AnyAsync(r =>
                    r.MaNguoiDung == reviewer.MaNguoiDung && r.VaiTro.TenVaiTro == "Chuyên gia phản biện");
                if (!hasRole)
                    return (false, $"Tài khoản {reviewer.HoTen} (#{item.MaNguoiDung}) chưa có vai trò chuyên gia phản biện.");

                if (reviewer.MaNguoiDung == baiBao.MaNguoiDung || (mainAuthor != null && string.Equals(reviewer.HoTen, mainAuthor.HoTen, StringComparison.OrdinalIgnoreCase)))
                    return (false, $"Xung đột lợi ích (COI): Chuyên gia {reviewer.HoTen} là tác giả chính của bài báo.");

                if (coAuthors.Any(ca => ca.MaNguoiDung == reviewer.MaNguoiDung ||
                                        string.Equals(ca.HoTen, reviewer.HoTen, StringComparison.OrdinalIgnoreCase) ||
                                        (!string.IsNullOrEmpty(ca.Email) && string.Equals(ca.Email, reviewer.Email, StringComparison.OrdinalIgnoreCase))))
                    return (false, $"Xung đột lợi ích (COI): Chuyên gia {reviewer.HoTen} là đồng tác giả của bài báo.");

                if (await _context.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == dto.MaBaiBao && p.MaNguoiDung == item.MaNguoiDung && p.SoVong == targetRound && p.TrangThai != "Từ chối phản biện"))
                    return (false, $"Chuyên gia {reviewer.HoTen} đã được phân công cho bài báo ở Vòng {targetRound}.");

                reviewers[item.MaNguoiDung] = reviewer;
            }

            // A newly established round supersedes unresolved staffing tasks from earlier rounds.
            var priorAlerts = await _context.WorkflowRecords.Where(r => r.ArticleId == dto.MaBaiBao && r.Kind == "ReviewQueueExhausted" && r.State == "Exhausted").ToListAsync();
            foreach (var alert in priorAlerts) { alert.State = "Resolved"; alert.UpdatedUtc = DateTime.UtcNow; }
            var sortedItems = dto.DanhSachPhanBien.OrderBy(x => x.ThuTuUuTien).ToList();

            var invitationTemplate = await InvitationTemplateStore.Load(_context, targetRound > 1 ? "Rereview" : "Initial");
            foreach (var item in sortedItems)
            {
                var reviewer = reviewers[item.MaNguoiDung];
                bool isImmediateInvite = item.ThuTuUuTien <= 2;

                var phanCong = new PhanCongPhanBien
                {
                    MaBaiBao = dto.MaBaiBao,
                    MaNguoiDung = item.MaNguoiDung,
                    SoVong = targetRound,
                    NgayPhanCong = WorkflowTools.VietnamNow,
                    HanPhanHoi = isImmediateInvite ? responseDue : null,
                    HanHoanThanh = isImmediateInvite ? completionDue : null,
                    TrangThai = isImmediateInvite ? "Chờ phản hồi" : "Trong hàng đợi",
                    ThuTuUuTien = item.ThuTuUuTien,
                    LaChiDinhTrucTiep = false
                };

                _context.PhanCongPhanBiens.Add(phanCong);

                if (isImmediateInvite)
                {
                    _context.EmailOutboxes.Add(await ReviewerMailResponse.Mail(_context, phanCong, invitationTemplate, "MoiPhanBien", reviewer, baiBao, _publicWebBaseUrl, _responseBaseUrl));
                }
            }

            _context.WorkflowRecords.Add(new WorkflowRecord
            {
                ArticleId = dto.MaBaiBao,
                UserId = maNguoiThucHien,
                Kind = "ReviewPriorityQueue",
                State = "Active",
                Payload = System.Text.Json.JsonSerializer.Serialize(new
                {
                    ArticleId = dto.MaBaiBao,
                    Round = targetRound,
                    AssignedBy = maNguoiThucHien,
                    Reviewers = sortedItems.Select(x => new
                    {
                        UserId = x.MaNguoiDung,
                        Name = reviewers[x.MaNguoiDung].HoTen,
                        Priority = x.ThuTuUuTien,
                        InitialStatus = x.ThuTuUuTien <= 2 ? "Chờ phản hồi" : "Trong hàng đợi"
                    }),
                    CreatedAtUtc = DateTime.UtcNow
                })
            });

            _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
            {
                MaBaiBao = baiBao.MaBaiBao,
                TrangThaiCu = baiBao.TrangThai,
                TrangThaiMoi = baiBao.TrangThai,
                MaNguoiThucHien = maNguoiThucHien,
                NgayChuyen = WorkflowTools.VietnamNow,
                GhiChu = $"Ban biên tập đã thiết lập hàng đợi phản biện 4 chuyên gia (P1: #{sortedItems[0].MaNguoiDung}, P2: #{sortedItems[1].MaNguoiDung}, P3: #{sortedItems[2].MaNguoiDung}, P4: #{sortedItems[3].MaNguoiDung}) Vòng {targetRound}. Lời mời đã được gửi tới Chuyên gia ưu tiên 1 và 2."
            });

            await _context.SaveChangesAsync();
            var invited = await _context.PhanCongPhanBiens.Where(p => p.MaBaiBao == dto.MaBaiBao && p.SoVong == targetRound && p.TrangThai == "Chờ phản hồi").ToListAsync();
            foreach (var assignment in invited) await ReviewQueueCoordinator.NotifyInvitation(_context, assignment, baiBao);
            await _context.SaveChangesAsync();
            if (transaction != null) await transaction.CommitAsync();

            return (true, "Đã lưu hàng đợi. Lời mời ưu tiên 1 và 2 đã được xếp hàng gửi tự động.");
        }
        catch (DbUpdateException ex)
        {
            var innerMsg = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Ràng buộc nghiệp vụ tòa soạn (Trigger SQL): {innerMsg}");
        }
        catch (Exception ex)
        {
            return (false, "Lỗi phân công hàng đợi: " + ex.Message);
        }
    }

    public async Task<(bool Success, string Message, int? MaPhanCong)> AssignDirectReviewerAsync(int maNguoiThucHien, ChiDinhTrucTiepRequestDto dto)
    {
        try
        {
            await using var transaction = _context.Database.CurrentTransaction == null ? await _context.Database.BeginTransactionAsync() : null;
            await WorkflowTools.LockAsync(_context, "Journal:Article:" + dto.MaBaiBao);
            var baiBao = await _context.BaiBaos.FindAsync(dto.MaBaiBao);
            if (baiBao == null) return (false, "Không tìm thấy bài báo.", null);

            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal")))
                return (false, "Thay chuyên gia tái phản biện phải theo danh sách đã duyệt và gói file đã gắn.", null);

            if (baiBao.TrangThai != "Chờ sơ duyệt" &&
                baiBao.TrangThai != "Chờ quyết định" &&
                baiBao.TrangThai != "Đang phản biện")
            {
                return (false, $"Không thể phân công phản biện khi bài đang ở trạng thái '{baiBao.TrangThai}'.", null);
            }

            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active")))))
                return (false, "Có yêu cầu rút bài đang chờ tòa soạn xử lý.", null);

            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && r.Kind == "ScreeningDossier" && r.State != "ApprovedForReview"))
                return (false, "Hồ sơ cần Tổng biên tập duyệt chuyển phản biện trước khi phân công.", null);
            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && r.Kind == "Submission"))
            {
                var source = await _context.ThuMucBaiBaos.Where(f => f.MaBaiBao == dto.MaBaiBao && (f.LoaiThuMuc == "Bản thảo gốc" || f.LoaiThuMuc == "Bản chỉnh sửa"))
                    .OrderByDescending(f => f.NgayTaiLen).ThenByDescending(f => f.MaThuMuc).FirstOrDefaultAsync();
                var screening = await _context.WorkflowRecords.Where(r => r.ArticleId == dto.MaBaiBao && r.Kind == "Screening").OrderByDescending(r => r.CreatedUtc).FirstOrDefaultAsync();
                if (source == null || screening?.State != "Approved" || System.Text.Json.JsonDocument.Parse(screening.Payload).RootElement.GetProperty("FileId").GetInt32() != source.MaThuMuc)
                    return (false, "Cần lưu báo cáo sơ duyệt đạt cho bản thảo mới nhất trước khi phân công.", null);
            }

            var directRound = dto.SoVong ?? await CurrentReviewRoundAsync(dto.MaBaiBao);
            var roundAssignments = await _context.PhanCongPhanBiens.Where(p => p.MaBaiBao == dto.MaBaiBao && p.SoVong == directRound).ToListAsync();
            var activeCount = roundAssignments.Count(p => p.TrangThai is "Chờ phản hồi" or "Đồng ý phản biện" or "Đang đánh giá" or "Đã đánh giá");
            if (!roundAssignments.Any(p => p.ThuTuUuTien.HasValue) || activeCount >= 2 ||
                await _context.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == dto.MaBaiBao && p.SoVong == directRound && p.TrangThai == "Trong hàng đợi" && p.ChuyenGia.TrangThai &&
                    p.ChuyenGia.NguoiDungVaiTros.Any(r => r.VaiTro.TenVaiTro == "Chuyên gia phản biện") &&
                    p.ChuyenGia.NguoiDungChuyenMons.Any(c => c.MaChuyenNganh == baiBao.MaChuyenNganh) && p.MaNguoiDung != baiBao.MaNguoiDung &&
                    !_context.DongTacGias.Any(c => c.MaBaiBao == dto.MaBaiBao && (c.MaNguoiDung == p.MaNguoiDung || c.Email == p.ChuyenGia.Email))))
                return (false, "Chỉ định bổ sung chỉ áp dụng khi hàng đợi đã hết người dự phòng và còn thiếu chuyên gia.", null);
            var reviewer = await _context.NguoiDungs.FindAsync(dto.MaNguoiDungReviewer);
            if (reviewer == null || !reviewer.TrangThai)
                return (false, "Không tìm thấy chuyên gia phản biện hoặc tài khoản chưa kích hoạt.", null);

            var hasRole = await _context.NguoiDungVaiTros.AnyAsync(r =>
                r.MaNguoiDung == reviewer.MaNguoiDung && r.VaiTro.TenVaiTro == "Chuyên gia phản biện");
            if (!hasRole)
                return (false, "Tài khoản chưa có vai trò chuyên gia phản biện.", null);

            var mainAuthor = await _context.NguoiDungs.FindAsync(baiBao.MaNguoiDung);
            if (reviewer.MaNguoiDung == baiBao.MaNguoiDung || (mainAuthor != null && string.Equals(reviewer.HoTen, mainAuthor.HoTen, StringComparison.OrdinalIgnoreCase)))
                return (false, "Xung đột lợi ích (COI): Chuyên gia được chọn là tác giả chính của bài báo.", null);

            var coAuthors = await _context.DongTacGias.Where(d => d.MaBaiBao == dto.MaBaiBao).ToListAsync();
            if (coAuthors.Any(ca => ca.MaNguoiDung == reviewer.MaNguoiDung ||
                                    string.Equals(ca.HoTen, reviewer.HoTen, StringComparison.OrdinalIgnoreCase) ||
                                    (!string.IsNullOrEmpty(ca.Email) && string.Equals(ca.Email, reviewer.Email, StringComparison.OrdinalIgnoreCase))))
                return (false, "Xung đột lợi ích (COI): Chuyên gia được chọn là đồng tác giả của bài báo.", null);

            var today = WorkflowTools.VietnamNow.Date;
            
            var completionDue = (dto.HanHoanThanh ?? today.AddDays(21)).Date;
            if (completionDue <= today || completionDue > today.AddDays(365))
                return (false, "Hạn nộp phiếu phải sau hôm nay và trong vòng 365 ngày.", null);

            int targetRound = dto.SoVong ?? await CurrentReviewRoundAsync(dto.MaBaiBao);
            var expectedRound = await CurrentReviewRoundAsync(dto.MaBaiBao);
            if (targetRound != expectedRound)
                return (false, $"Bản thảo hiện thuộc Vòng {expectedRound}. Không được phân công vào vòng cũ hoặc bỏ qua vòng hiện tại.", null);

            if (await RequiresInitialPreparation(dto.MaBaiBao, targetRound))
                return (false, "Dùng màn Chuẩn bị phản biện để tạo lời mời ban đầu.", null);

            var hasAnonymous = await _context.ThuMucBaiBaos.AnyAsync(f =>
                f.MaBaiBao == dto.MaBaiBao &&
                (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh") &&
                f.SoVong == targetRound);
            if (!hasAnonymous)
                return (false, $"Bài báo #{dto.MaBaiBao} chưa có file 'File ẩn danh' cho Vòng {targetRound}.", null);

            if (await _context.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == dto.MaBaiBao && p.MaNguoiDung == dto.MaNguoiDungReviewer && p.SoVong == targetRound && p.TrangThai != "Từ chối phản biện"))
                return (false, "Chuyên gia này đã được phân công cho bài báo ở cùng vòng phản biện.", null);

            var phanCong = new PhanCongPhanBien
            {
                MaBaiBao = dto.MaBaiBao,
                MaNguoiDung = dto.MaNguoiDungReviewer,
                SoVong = targetRound,
                NgayPhanCong = WorkflowTools.VietnamNow,
                HanPhanHoi = null,
                HanHoanThanh = completionDue,
                TrangThai = "Đồng ý phản biện",
                ThuTuUuTien = null,
                LaChiDinhTrucTiep = true
            };

            _context.PhanCongPhanBiens.Add(phanCong);

            _context.EmailOutboxes.Add(await ReviewerMailResponse.Mail(_context, phanCong, await InvitationTemplateStore.Load(_context, targetRound > 1 ? "Rereview" : "Initial"), "MoiPhanBien", reviewer, baiBao, _publicWebBaseUrl, _responseBaseUrl));

            var cleanReason = string.IsNullOrWhiteSpace(dto.LyDoChiDinh) ? null : dto.LyDoChiDinh.Trim();

            _context.WorkflowRecords.Add(new WorkflowRecord
            {
                ArticleId = dto.MaBaiBao,
                UserId = maNguoiThucHien,
                Kind = "ReviewerDirectAssigned",
                State = "Assigned",
                Payload = System.Text.Json.JsonSerializer.Serialize(new
                {
                    ArticleId = dto.MaBaiBao,
                    Round = targetRound,
                    ReviewerId = dto.MaNguoiDungReviewer,
                    ReviewerName = reviewer.HoTen,
                    AssignedBy = maNguoiThucHien,
                    Reason = cleanReason ?? "Chỉ định trực tiếp chuyên gia phản biện",
                    AssignedAtUtc = DateTime.UtcNow
                })
            });

            _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
            {
                MaBaiBao = baiBao.MaBaiBao,
                TrangThaiCu = baiBao.TrangThai,
                TrangThaiMoi = baiBao.TrangThai,
                MaNguoiThucHien = maNguoiThucHien,
                NgayChuyen = WorkflowTools.VietnamNow,
                GhiChu = $"Biên tập viên chỉ định trực tiếp Chuyên gia #{reviewer.MaNguoiDung} ({reviewer.HoTen}) Vòng {targetRound}." +
                         (string.IsNullOrEmpty(cleanReason) ? "" : $" Lý do: {cleanReason}")
            });

            await _context.SaveChangesAsync();
            await ReviewQueueCoordinator.NotifyInvitation(_context, phanCong, baiBao);
            await ReviewQueueCoordinator.Advance(_context, baiBao, targetRound, _publicWebBaseUrl, _editorialInbox, responseBaseUrl: _responseBaseUrl);
            await DirectReviewAssignment.StartArticleIfReady(_context, baiBao, targetRound);
            await _context.SaveChangesAsync();
            if (transaction != null) await transaction.CommitAsync();

            return (true, "Đã chỉ định trực tiếp chuyên gia phản biện thành công. Nhiệm vụ có hiệu lực ngay; thông báo phân công đã được xếp hàng gửi.", phanCong.MaPhanCong);
        }
        catch (DbUpdateException ex)
        {
            var innerMsg = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Ràng buộc nghiệp vụ tòa soạn (Trigger SQL): {innerMsg}", null);
        }
        catch (Exception ex)
        {
            return (false, "Lỗi chỉ định trực tiếp chuyên gia: " + ex.Message, null);
        }
    }

    public Task<List<PhanCongListItemDto>> GetMyReviewAssignmentsAsync(int maReviewer) => LoadReviewAssignmentsAsync(maReviewer, null);

    private async Task<List<PhanCongListItemDto>> LoadReviewAssignmentsAsync(int maReviewer, int[]? ids)
    {
        var query = _context.PhanCongPhanBiens
            .AsNoTracking()
            .Where(p => p.MaNguoiDung == maReviewer && p.TrangThai != "Trong hàng đợi");
        if (ids != null) query = query.Where(p => ids.Contains(p.MaPhanCong));
        var assignments = await query
            .OrderByDescending(p => p.NgayPhanCong)
            .Select(p => new PhanCongListItemDto
            {
                MaPhanCong = p.MaPhanCong,
                MaBaiBao = p.MaBaiBao,
                TieuDeBaiBao = p.BaiBao.TieuDe,
                ChuyenNganh = p.BaiBao.ChuyenNganh.TenChuyenNganh,
                SoVong = p.SoVong,
                NgayPhanCong = p.NgayPhanCong,
                HanPhanHoi = p.HanPhanHoi,
                HanHoanThanh = p.HanHoanThanh,
                TrangThai = p.TrangThai,
                DaDanhGia = p.PhieuDanhGia != null,
                DiemTongKet = p.PhieuDanhGia != null ? p.PhieuDanhGia.DiemTongKet : null,
                KienNghi = p.PhieuDanhGia != null ? p.PhieuDanhGia.KienNghi : null,
                TomTat = p.BaiBao.TomTat,
                TomTatTiengAnh = p.BaiBao.TomTatTiengAnh,
                TuKhoa = p.BaiBao.TuKhoa,
                ThuTuUuTien = p.ThuTuUuTien,
                LaChiDinhTrucTiep = p.LaChiDinhTrucTiep,
                // Reports and server drafts are accepted only while the article is under review.
                VongDaBatDau = p.BaiBao.TrangThai == "Đang phản biện",
                TenFileAnDanh = p.BaiBao.ThuMucBaiBaos
                    .Where(f => (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh") && f.SoVong == p.SoVong)
                    .OrderByDescending(f => f.NgayTaiLen)
                    .Select(f => f.TenThuMuc)
                    .FirstOrDefault(),
                KichThuocFile = p.BaiBao.ThuMucBaiBaos
                    .Where(f => (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh") && f.SoVong == p.SoVong)
                    .OrderByDescending(f => f.NgayTaiLen)
                    .Select(f => (long?)f.KichThuoc)
                    .FirstOrDefault()
            })
            .ToListAsync();

        if (assignments.Any(a => a.TrangThai == "Từ chối phản biện"))
        {
            var declineRecords = await _context.WorkflowRecords.AsNoTracking()
                .Where(r => r.UserId == maReviewer && (r.Kind == "ReviewerDecline" || r.Kind == "ReviewerReplacement"))
                .ToListAsync();

            if (declineRecords.Count > 0)
            {
                foreach (var a in assignments.Where(x => x.TrangThai == "Từ chối phản biện"))
                {
                    var match = declineRecords.FirstOrDefault(r =>
                    {
                        try
                        {
                            using var doc = System.Text.Json.JsonDocument.Parse(r.Payload);
                            if (doc.RootElement.TryGetProperty("AssignmentId", out var aid) && aid.GetInt32() == a.MaPhanCong)
                                return true;
                            if (doc.RootElement.TryGetProperty("OldAssignment", out var oaid) && oaid.GetInt32() == a.MaPhanCong)
                                return true;
                        }
                        catch { }
                        return false;
                    });
                    if (match != null)
                    {
                        try
                        {
                            using var doc = System.Text.Json.JsonDocument.Parse(match.Payload);
                            if (doc.RootElement.TryGetProperty("Reason", out var rProp))
                                a.LyDoTuChoi = rProp.GetString();
                        }
                        catch { }
                    }
                }
            }
        }

        int[] articleIds = assignments.Select(a => a.MaBaiBao).Distinct().ToArray();
        var supplementalRows = await _context.WorkflowRecords.AsNoTracking().Where(r => r.Kind == SupplementalReviewBinding.Kind
            && r.ArticleId != null && articleIds.Contains(r.ArticleId.Value)).ToListAsync();
        var supplementalPlans = supplementalRows.Select(r => new { Row = r, Plan = SupplementalReviewBinding.Read(r) })
            .Where(p => p.Plan.AssignmentId.HasValue).GroupBy(p => p.Plan.AssignmentId!.Value)
            .ToDictionary(g => g.Key, g => g.ToArray());
        foreach (var a in assignments)
        {
            if (supplementalPlans.TryGetValue(a.MaPhanCong, out var matches))
            {
                a.TenFileAnDanh = null; a.KichThuocFile = null;
                if (matches.Length != 1) continue;
                var match = matches[0]; var supplemental = match.Plan;
                if (match.Row.Id != supplemental.Id || match.Row.ArticleId != a.MaBaiBao
                    || supplemental.Basis.ArticleId != a.MaBaiBao || supplemental.Basis.Round != a.SoVong
                    || supplemental.Draft.ReviewerId != maReviewer || supplemental.ApprovedBy is not > 0
                    || supplemental.ApprovedBy == maReviewer || supplemental.EditorId == maReviewer
                    || supplemental.ApprovedAtUtc == null || supplemental.State is not ("Invited" or "Completed")) continue;
                var manuscript = supplemental.Basis.Files.Where(f => f.Kind == "Manuscript").ToArray();
                if (manuscript.Length != 1) continue;
                var pinned = manuscript[0];
                var resolved = await SupplementalReviewBinding.Resolve(_context, _env.ContentRootPath, a.MaBaiBao, pinned);
                a.TenFileAnDanh = resolved?.Name; a.KichThuocFile = resolved == null ? null : pinned.Size;
                if (resolved != null) a.SupplementalScope = supplemental.Draft.Scope;
                continue;
            }
            if (a.SoVong <= 1) continue;
            var entity = await _context.PhanCongPhanBiens.AsNoTracking().SingleAsync(p => p.MaPhanCong == a.MaPhanCong);
            var plan = await RereviewAssignmentBinding.Find(_context, entity);
            if (plan == null) continue;
            var file = await _context.WorkflowFiles.AsNoTracking().SingleOrDefaultAsync(f => f.Id == plan.Package.ManuscriptFileId && f.RecordId == plan.Package.Id);
            a.TenFileAnDanh = file?.Name; a.KichThuocFile = file?.Size;
        }
        return assignments;
    }

    public Task<(bool Success, string Message)> RespondToAssignmentAsync(int maPhanCong, int maReviewer, bool accept, string? reason = null) =>
        RespondToAssignmentCoreAsync(maPhanCong, maReviewer, accept, reason);

    private async Task<(bool Success, string Message)> RespondToAssignmentCoreAsync(int maPhanCong, int maReviewer, bool accept, string? reason, Guid? mailTicket = null, string? secret = null)
    {
        var articleId = await _context.PhanCongPhanBiens.AsNoTracking()
            .Where(p => p.MaPhanCong == maPhanCong && p.MaNguoiDung == maReviewer)
            .Select(p => (int?)p.MaBaiBao)
            .FirstOrDefaultAsync();
        if (articleId == null) return (false, "Không tìm thấy lời mời phản biện của bạn.");

        await using var transaction = await _context.Database.BeginTransactionAsync();
        // Serialize responses for the same article so two simultaneous acceptances
        // cannot each see only one accepted reviewer and leave the article waiting.
        var lockName = $"Journal:Article:{articleId.Value}";
        await _context.Database.ExecuteSqlInterpolatedAsync($"""
            DECLARE @lockResult int;
            EXEC @lockResult = sys.sp_getapplock
                @Resource = {lockName}, @LockMode = 'Exclusive',
                @LockOwner = 'Transaction', @LockTimeout = 10000;
            IF @lockResult < 0 THROW 51000, 'Khong the khoa luot phan bien.', 1;
            """);

        (WorkflowRecord Record, ReviewerMailResponse.Ticket Data, PhanCongPhanBien Assignment)? responseTicket = null;
        if (mailTicket.HasValue)
        {
            responseTicket = await ReviewerMailResponse.Read(_context, mailTicket.Value, secret, tracking: true);
            if (responseTicket == null || responseTicket.Value.Assignment.MaPhanCong != maPhanCong)
                return (false, "Link không hợp lệ hoặc đã hết hạn.");
            if (responseTicket.Value.Record.State == "Consumed")
                return responseTicket.Value.Data.Accepted == accept
                    ? (true, "Phản hồi này đã được lưu trước đó.") : (false, "Lời mời đã được trả lời. Muốn đổi phản hồi, vui lòng liên hệ tòa soạn.");
            if (responseTicket.Value.Record.State != "Active") return (false, "Link này không còn sử dụng được.");
            if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId &&
                (((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "Withdrawal" && r.State == "Pending")) || ((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind == "ConcernHold" && r.State == "Active")))))
                return (false, "Bài đang tạm dừng xử lý. Vui lòng liên hệ tòa soạn.");
        }

        var assignment = await _context.PhanCongPhanBiens
            .Include(p => p.BaiBao)
            .Include(p => p.ChuyenGia)
            .FirstOrDefaultAsync(p => p.MaPhanCong == maPhanCong && p.MaNguoiDung == maReviewer);
        if (assignment == null) return (false, "Không tìm thấy lời mời phản biện của bạn.");
        if (!accept && assignment.LaChiDinhTrucTiep) return (false, DirectReviewAssignment.DeclineMessage);
        if (mailTicket.HasValue && assignment.HanPhanHoi == null) return (false, "Lời mời chưa có hạn trả lời. Vui lòng liên hệ tòa soạn.");
        if (assignment.TrangThai != "Chờ phản hồi") return (false, "Lời mời này đã được xử lý. Hãy làm mới danh sách.");
        if (!await BoundAssignmentValid(assignment)) return (false, "Phân công hoặc gói tái phản biện không còn hợp lệ.");
        if (assignment.HanPhanHoi?.Date < WorkflowTools.VietnamNow.Date) return (false, "Lời mời đã quá hạn phản hồi. Vui lòng liên hệ tòa soạn.");
        if (assignment.SoVong != await CurrentReviewRoundAsync(assignment.MaBaiBao))
            return (false, "Lời mời thuộc vòng phản biện cũ. Vui lòng chờ phân công cho bản sửa hiện tại.");
        if (assignment.BaiBao.TrangThai is not ("Chờ sơ duyệt" or "Chờ quyết định" or "Đang phản biện" or "Đã gửi bản sửa"))
            return (false, "Bản thảo không còn trong quy trình phản biện.");

        assignment.TrangThai = accept ? "Đồng ý phản biện" : "Từ chối phản biện";
        var cleanReason = string.IsNullOrWhiteSpace(reason) ? null : reason.Trim();

        if (!accept)
        {
            _context.WorkflowRecords.Add(new WorkflowRecord
            {
                ArticleId = assignment.MaBaiBao,
                UserId = maReviewer,
                Kind = "ReviewerDecline",
                State = "Declined",
                Payload = System.Text.Json.JsonSerializer.Serialize(new
                {
                    AssignmentId = maPhanCong,
                    ReviewerId = maReviewer,
                    ReviewerName = assignment.ChuyenGia?.HoTen ?? $"Chuyên gia #{maReviewer}",
                    ReviewerEmail = assignment.ChuyenGia?.Email ?? "",
                    Round = assignment.SoVong,
                    Reason = cleanReason ?? "Chuyên gia từ chối lời mời phản biện (không kèm lý do chi tiết).",
                    DeclinedAtUtc = DateTime.UtcNow
                })
            });

            _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
            {
                MaBaiBao = assignment.MaBaiBao,
                TrangThaiCu = assignment.BaiBao.TrangThai,
                TrangThaiMoi = assignment.BaiBao.TrangThai,
                MaNguoiThucHien = maReviewer,
                NgayChuyen = WorkflowTools.VietnamNow,
                GhiChu = $"Chuyên gia #{maReviewer} ({assignment.ChuyenGia?.HoTen}) từ chối lời mời phản biện Vòng {assignment.SoVong}." +
                         (string.IsNullOrEmpty(cleanReason) ? "" : $" Lý do: {cleanReason}")
            });

            if (!string.IsNullOrEmpty(assignment.ChuyenGia?.Email))
            {
                _context.EmailOutboxes.Add(WorkflowTools.Mail(
                    "TuChoiPhanBien",
                    _editorialInbox,
                    $"[HUIT Journal] Chuyên gia từ chối lời mời phản biện bài #{assignment.MaBaiBao}",
                    $"Chuyên gia {assignment.ChuyenGia.HoTen} ({assignment.ChuyenGia.Email}) đã từ chối lời mời phản biện bài báo #{assignment.MaBaiBao} (Vòng {assignment.SoVong})." +
                    (string.IsNullOrEmpty(cleanReason) ? "" : $" Lý do: {cleanReason}")
                ));
            }

        }

        await _context.SaveChangesAsync();
        await ReviewQueueCoordinator.Advance(_context, assignment.BaiBao, assignment.SoVong, _publicWebBaseUrl, _editorialInbox, _env.ContentRootPath, _responseBaseUrl);

        if (accept && assignment.BaiBao.TrangThai is "Chờ sơ duyệt" or "Chờ quyết định" or "Đã gửi bản sửa")
        {
            var acceptedCount = await _context.PhanCongPhanBiens.CountAsync(p =>
                p.MaBaiBao == articleId.Value && p.SoVong == assignment.SoVong &&
                (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"));

            if (acceptedCount >= 2)
            {
                var oldStatus = assignment.BaiBao.TrangThai;
                assignment.BaiBao.TrangThai = "Đang phản biện";
                assignment.BaiBao.NgayCapNhat = WorkflowTools.VietnamNow;
                _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
                {
                    MaBaiBao = articleId.Value,
                    TrangThaiCu = oldStatus,
                    TrangThaiMoi = "Đang phản biện",
                    MaNguoiThucHien = null,
                    NgayChuyen = WorkflowTools.VietnamNow,
                    GhiChu = $"Hệ thống ghi nhận đủ {acceptedCount} chuyên gia đã nhận lời phản biện kín Vòng {assignment.SoVong}."
                });
                await _context.SaveChangesAsync();
            }
        }

        if (responseTicket.HasValue)
        {
            responseTicket.Value.Record.State = "Consumed";
            responseTicket.Value.Record.UpdatedUtc = DateTime.UtcNow;
            responseTicket.Value.Record.Payload = System.Text.Json.JsonSerializer.Serialize(responseTicket.Value.Data with { Accepted = accept });
            await _context.SaveChangesAsync();
        }
        await transaction.CommitAsync();
        return (true, accept ? "Đã nhận lời phản biện." : "Đã từ chối lời mời phản biện.");
    }

    public Task<PhieuDanhGiaDetailDto?> GetMyEvaluationAsync(int maPhanCong, int maReviewer) =>
        _context.PhanCongPhanBiens.AsNoTracking()
            .Where(p => p.MaPhanCong == maPhanCong && p.MaNguoiDung == maReviewer && p.PhieuDanhGia != null)
            .Select(p => new PhieuDanhGiaDetailDto
            {
                MaPhanCong = p.MaPhanCong,
                DiemTinhMoi = p.PhieuDanhGia!.DiemTinhMoi,
                DiemPhuongPhap = p.PhieuDanhGia.DiemPhuongPhap,
                DiemKetQua = p.PhieuDanhGia.DiemKetQua,
                DiemTrinhBay = p.PhieuDanhGia.DiemTrinhBay,
                DiemTongKet = p.PhieuDanhGia.DiemTongKet,
                NhanXetChoTacGia = p.PhieuDanhGia.NhanXetChoTacGia,
                NhanXetBaoMat = p.PhieuDanhGia.NhanXetBaoMat,
                KienNghi = p.PhieuDanhGia.KienNghi,
                NgayDanhGia = p.PhieuDanhGia.NgayDanhGia
            }).FirstOrDefaultAsync();

    private IQueryable<PhanCongPhanBien> ActiveDraftAssignments(int maReviewer) =>
        _context.PhanCongPhanBiens.Where(p => p.MaNguoiDung == maReviewer &&
            p.BaiBao.TrangThai == "Đang phản biện" &&
            (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá") &&
            p.PhieuDanhGia == null);

    public Task<PhieuDanhGiaBanNhapDto?> GetMyEvaluationDraftAsync(int maPhanCong, int maReviewer) =>
        ActiveDraftAssignments(maReviewer)
            .Where(p => p.MaPhanCong == maPhanCong && p.PhieuDanhGiaBanNhap != null &&
                        ((p.PhieuDanhGiaBanNhap.NhanXetChoTacGia != null && p.PhieuDanhGiaBanNhap.NhanXetChoTacGia.Trim() != "") ||
                         (p.PhieuDanhGiaBanNhap.NhanXetBaoMat != null && p.PhieuDanhGiaBanNhap.NhanXetBaoMat.Trim() != "") ||
                         (p.PhieuDanhGiaBanNhap.KienNghi != null && p.PhieuDanhGiaBanNhap.KienNghi.Trim() != "")))
            .Select(p => new PhieuDanhGiaBanNhapDto
            {
                DiemTinhMoi = p.PhieuDanhGiaBanNhap!.DiemTinhMoi,
                DiemPhuongPhap = p.PhieuDanhGiaBanNhap.DiemPhuongPhap,
                DiemKetQua = p.PhieuDanhGiaBanNhap.DiemKetQua,
                DiemTrinhBay = p.PhieuDanhGiaBanNhap.DiemTrinhBay,
                NhanXetChoTacGia = p.PhieuDanhGiaBanNhap.NhanXetChoTacGia,
                NhanXetBaoMat = p.PhieuDanhGiaBanNhap.NhanXetBaoMat,
                KienNghi = p.PhieuDanhGiaBanNhap.KienNghi,
                NgayCapNhatUtc = p.PhieuDanhGiaBanNhap.NgayCapNhatUtc
            }).FirstOrDefaultAsync();

    public Task<List<PhieuDanhGiaBanNhapIndexDto>> GetMyEvaluationDraftsAsync(int maReviewer) =>
        ActiveDraftAssignments(maReviewer)
            .Where(p => p.PhieuDanhGiaBanNhap != null &&
                        ((p.PhieuDanhGiaBanNhap.NhanXetChoTacGia != null && p.PhieuDanhGiaBanNhap.NhanXetChoTacGia.Trim() != "") ||
                         (p.PhieuDanhGiaBanNhap.NhanXetBaoMat != null && p.PhieuDanhGiaBanNhap.NhanXetBaoMat.Trim() != "") ||
                         (p.PhieuDanhGiaBanNhap.KienNghi != null && p.PhieuDanhGiaBanNhap.KienNghi.Trim() != "")))
            .Select(p => new PhieuDanhGiaBanNhapIndexDto
            {
                MaPhanCong = p.MaPhanCong,
                NgayCapNhatUtc = p.PhieuDanhGiaBanNhap!.NgayCapNhatUtc
            }).ToListAsync();

    public async Task<(bool Success, string Message, DateTimeOffset? SavedAtUtc)> SaveMyEvaluationDraftAsync(
        int maPhanCong, int maReviewer, PhieuDanhGiaBanNhapDto dto)
    {
        var assignment = await ActiveDraftAssignments(maReviewer)
            .Include(p => p.PhieuDanhGiaBanNhap)
            .FirstOrDefaultAsync(p => p.MaPhanCong == maPhanCong);
        if (assignment == null)
            return (false, "Không tìm thấy phân công đang phản biện hoặc phiếu đã được gửi.", null);
        if (!await BoundAssignmentValid(assignment)) return (false, "Gói tái phản biện không còn hợp lệ.", null);

        var trimmedTacGia = dto.NhanXetChoTacGia?.Trim();
        var trimmedBaoMat = dto.NhanXetBaoMat?.Trim();
        var trimmedKienNghi = dto.KienNghi?.Trim();
        bool hasContent = !string.IsNullOrEmpty(trimmedTacGia) ||
                          !string.IsNullOrEmpty(trimmedBaoMat) ||
                          !string.IsNullOrEmpty(trimmedKienNghi);

        if (!hasContent)
        {
            if (assignment.PhieuDanhGiaBanNhap != null)
            {
                _context.PhieuDanhGiaBanNhaps.Remove(assignment.PhieuDanhGiaBanNhap);
                await _context.SaveChangesAsync();
            }
            return (true, "Bản nháp trống đã được xóa.", null);
        }

        var draftScores = new[] { dto.DiemTinhMoi, dto.DiemPhuongPhap, dto.DiemKetQua, dto.DiemTrinhBay };
        if (draftScores.Any(score => score.HasValue &&
            (score.Value < 0m || score.Value > 10m || score.Value != decimal.Round(score.Value, 1))))
            return (false, "Mỗi điểm trong bản nháp phải từ 0 đến 10, tối đa một chữ số thập phân.", null);

        var recommendations = new HashSet<string>(StringComparer.Ordinal)
            { "Chấp nhận đăng", "Chỉnh sửa nhỏ", "Chỉnh sửa lớn và phản biện lại", "Từ chối đăng" };
        if (trimmedKienNghi != null && !recommendations.Contains(trimmedKienNghi))
            return (false, "Kiến nghị trong bản nháp không hợp lệ.", null);

        var now = DateTimeOffset.UtcNow;
        var draft = assignment.PhieuDanhGiaBanNhap;
        if (draft == null)
        {
            draft = new PhieuDanhGiaBanNhap { MaPhanCong = maPhanCong };
            _context.PhieuDanhGiaBanNhaps.Add(draft);
        }
        draft.DiemTinhMoi = dto.DiemTinhMoi;
        draft.DiemPhuongPhap = dto.DiemPhuongPhap;
        draft.DiemKetQua = dto.DiemKetQua;
        draft.DiemTrinhBay = dto.DiemTrinhBay;
        draft.NhanXetChoTacGia = trimmedTacGia;
        draft.NhanXetBaoMat = trimmedBaoMat;
        draft.KienNghi = trimmedKienNghi;
        draft.NgayCapNhatUtc = now;
        try
        {
            await _context.SaveChangesAsync();
            return (true, "Đã đồng bộ bản nháp lên hệ thống.", now);
        }
        catch (DbUpdateConcurrencyException)
        {
            return (false, "Bản nháp vừa được cập nhật ở nơi khác. Hãy tải lại trước khi lưu tiếp.", null);
        }
    }

    public async Task<(bool Success, string Message)> DeleteMyEvaluationDraftAsync(int maPhanCong, int maReviewer)
    {
        var assignment = await ActiveDraftAssignments(maReviewer)
            .Include(p => p.PhieuDanhGiaBanNhap)
            .FirstOrDefaultAsync(p => p.MaPhanCong == maPhanCong);
        if (assignment == null)
            return (false, "Không tìm thấy phân công đang phản biện hoặc phiếu đã được gửi.");
        if (assignment.PhieuDanhGiaBanNhap != null)
        {
            _context.PhieuDanhGiaBanNhaps.Remove(assignment.PhieuDanhGiaBanNhap);
            await _context.SaveChangesAsync();
        }
        return (true, "Đã xóa bản nháp.");
    }

    public async Task<(bool Success, string Message)> SubmitEvaluationAsync(int maReviewer, PhieuDanhGiaDto dto)
    {
        try
        {
            var articleId = await _context.PhanCongPhanBiens.AsNoTracking()
                .Where(p => p.MaPhanCong == dto.MaPhanCong && p.MaNguoiDung == maReviewer)
                .Select(p => (int?)p.MaBaiBao).FirstOrDefaultAsync();
            if (articleId == null) return (false, "Không tìm thấy phân công phản biện của bạn.");
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await WorkflowTools.LockAsync(_context, "Journal:Article:" + articleId.Value);
            var phanCong = await _context.PhanCongPhanBiens
                .Include(p => p.PhieuDanhGia)
                .Include(p => p.PhieuDanhGiaBanNhap)
                .Include(p => p.BaiBao)
                .FirstOrDefaultAsync(p => p.MaPhanCong == dto.MaPhanCong);

            if (phanCong == null)
            {
                return (false, "Không tìm thấy phân công phản biện tương ứng.");
            }

            if (phanCong.MaNguoiDung != maReviewer)
            {
                return (false, "Bạn không có quyền đánh giá bài báo này.");
            }
            if (!await BoundAssignmentValid(phanCong)) return (false, "Phân công hoặc gói tái phản biện không còn hợp lệ.");
            if (phanCong.SoVong != await CurrentReviewRoundAsync(phanCong.MaBaiBao))
                return (false, "Phiếu này thuộc vòng phản biện cũ. Không được dùng để đánh giá bản sửa hiện tại.");

            if (phanCong.BaiBao.TrangThai != "Đang phản biện" ||
                phanCong.TrangThai is not ("Đồng ý phản biện" or "Đang đánh giá"))
            {
                return (false, "Cần nhận lời mời và chờ vòng phản biện bắt đầu trước khi gửi phiếu.");
            }

            if (phanCong.PhieuDanhGia != null)
            {
                return (false, "Phiếu BM-02 đã được gửi. Liên hệ Ban biên tập nếu cần đính chính.");
            }
            else
            {
                var recommendations = new HashSet<string>(StringComparer.Ordinal)
                { "Chấp nhận đăng", "Chỉnh sửa nhỏ", "Chỉnh sửa lớn và phản biện lại", "Từ chối đăng" };
                var scores = new[] { dto.DiemTinhMoi, dto.DiemPhuongPhap, dto.DiemKetQua, dto.DiemTrinhBay };
                var hasAnyScore = scores.Any(score => score.HasValue);
                var hasAllScores = scores.All(score => score.HasValue);
                if ((hasAnyScore && (!hasAllScores || scores.Any(score => !score.HasValue || score.Value < 0 || score.Value > 10 || score.Value != decimal.Round(score.Value, 1)))) ||
                    string.IsNullOrWhiteSpace(dto.NhanXetChoTacGia) || dto.NhanXetChoTacGia.Length > 20000 ||
                    dto.NhanXetBaoMat?.Length > 20000 || !recommendations.Contains(dto.KienNghi ?? ""))
                {
                    return (false, "Phiếu phản biện cần nhận xét, kiến nghị hợp lệ; nếu gửi điểm theo phiếu cũ thì phải đủ bốn điểm từ 0 đến 10.");
                }
                decimal? total = hasAllScores
                    ? Math.Round((dto.DiemTinhMoi!.Value + dto.DiemPhuongPhap!.Value + dto.DiemKetQua!.Value + dto.DiemTrinhBay!.Value) / 4m, 1, MidpointRounding.AwayFromZero)
                    : null;
                // Tạo mới phiếu đánh giá BM-02
                var phieu = new PhieuDanhGia
                {
                    MaPhanCong = dto.MaPhanCong,
                    DiemTinhMoi = dto.DiemTinhMoi,
                    DiemPhuongPhap = dto.DiemPhuongPhap,
                    DiemKetQua = dto.DiemKetQua,
                    DiemTrinhBay = dto.DiemTrinhBay,
                    DiemTongKet = total,
                    NhanXetChoTacGia = dto.NhanXetChoTacGia.Trim(),
                    NhanXetBaoMat = dto.NhanXetBaoMat,
                    KienNghi = dto.KienNghi,
                    NgayDanhGia = WorkflowTools.VietnamNow
                };
                _context.PhieuDanhGias.Add(phieu);
                var rubricPayload = System.Text.Json.JsonSerializer.Serialize(new
                {
                    RubricVersion = dto.RubricVersion ?? "BM04-2026",
                    AssignmentId = dto.MaPhanCong,
                    ReviewerId = maReviewer,
                    ArticleId = phanCong.MaBaiBao,
                    Round = phanCong.SoVong,
                    Scores = new
                    {
                        dto.DiemTinhMoi,
                        dto.DiemPhuongPhap,
                        dto.DiemKetQua,
                        dto.DiemTrinhBay,
                        DiemTongKet = total
                    },
                    dto.KienNghi,
                    SubmittedUtc = DateTime.UtcNow
                });
                _context.WorkflowRecords.Add(new WorkflowRecord
                {
                    UserId = maReviewer,
                    ArticleId = phanCong.MaBaiBao,
                    Kind = "EvaluationRubric",
                    State = "Completed",
                    Payload = rubricPayload
                });
                if (phanCong.PhieuDanhGiaBanNhap != null)
                    _context.PhieuDanhGiaBanNhaps.Remove(phanCong.PhieuDanhGiaBanNhap);
            }

            phanCong.TrangThai = "Đã đánh giá";
            phanCong.BaiBao.NgayCapNhat = WorkflowTools.VietnamNow;

            await _context.SaveChangesAsync();

            var rereviewPlan = await RereviewAssignmentBinding.Find(_context, phanCong);
            var supplementalPlan = await SupplementalReviewBinding.Find(_context, phanCong);
            await SupplementalReviewBinding.Complete(_context, phanCong.BaiBao, phanCong);
            if (rereviewPlan != null && supplementalPlan == null && await _context.PhanCongPhanBiens.CountAsync(p => p.MaBaiBao == phanCong.MaBaiBao
                && p.SoVong == phanCong.SoVong && p.TrangThai == "Đã đánh giá" && p.PhieuDanhGia != null) >= 2
                && !await _context.PhanCongPhanBiens.AnyAsync(p => p.MaBaiBao == phanCong.MaBaiBao && p.SoVong == phanCong.SoVong
                    && (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá")))
            {
                string old = phanCong.BaiBao.TrangThai; phanCong.BaiBao.TrangThai = "Chờ quyết định";
                _context.LichSuTrangThais.Add(new() { MaBaiBao = phanCong.MaBaiBao, TrangThaiCu = old, TrangThaiMoi = "Chờ quyết định",
                    NgayChuyen = WorkflowTools.VietnamNow, GhiChu = "Đã đủ phiếu tái phản biện vòng " + phanCong.SoVong + "; Biên tập viên tổng hợp trình Tổng biên tập." });
                await _context.SaveChangesAsync();
            }
            await transaction.CommitAsync();
            return (true, "Nộp phiếu nhận xét và đánh giá phản biện (BM-02) thành công!");
        }
        catch (Exception ex)
        {
            var innerMsg = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Lỗi khi nộp phiếu đánh giá: {innerMsg}");
        }
    }

    public async Task<(bool Success, string Message)> MakeEditorialDecisionAsync(int maEditor, QuyetDinhBienTapDto dto)
    {
        try
        {
            await using var transaction = await _context.Database.BeginTransactionAsync();
            await WorkflowTools.LockAsync(_context, "Journal:Article:" + dto.MaBaiBao);
            var baiBao = await _context.BaiBaos.FindAsync(dto.MaBaiBao);
            if (baiBao == null)
            {
                return (false, "Không tìm thấy bài báo.");
            }

            if(await _context.WorkflowRecords.AnyAsync(r=>r.ArticleId==dto.MaBaiBao&&(((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="Withdrawal"&&r.State=="Pending"))||((HuitJournal.Shared.EditorialFeatureScope.ExtendedEditorialWorkflows && r.Kind=="ConcernHold"&&r.State=="Active")))))return(false,"Bài tạm dừng do yêu cầu rút hoặc vụ việc cần thẩm tra.");
            var isAuthor = baiBao.MaNguoiDung == maEditor || await _context.DongTacGias.AnyAsync(d => d.MaBaiBao == dto.MaBaiBao && d.MaNguoiDung == maEditor);
            if (isAuthor)
            {
                var isAdmin = await _context.NguoiDungVaiTros.AnyAsync(r => r.MaNguoiDung == maEditor && r.VaiTro.TenVaiTro == "Quản trị hệ thống");
                if (!isAdmin)
                {
                    return (false, "Xung đột lợi ích: Tác giả hoặc đồng tác giả của bài báo không được phép đưa ra quyết định biên tập đối với bài báo của chính mình.");
                }

                _context.WorkflowRecords.Add(new WorkflowRecord
                {
                    UserId = maEditor,
                    ArticleId = dto.MaBaiBao,
                    Kind = "AdminConflictOverride",
                    State = "Approved",
                    Payload = System.Text.Json.JsonSerializer.Serialize(new
                    {
                        EditorId = maEditor,
                        Action = "MakeEditorialDecision",
                        Reason = "Quyền ngoại lệ Quản trị hệ thống đối với bài báo của chính mình",
                        TimestampUtc = DateTime.UtcNow
                    })
                });
            }

            var oldStatus = baiBao.TrangThai;
            var targetStatus = (dto.TrangThaiMoi ?? "").Trim();
            bool academicTransition = oldStatus is "Đang phản biện" or "Chờ quyết định" or "Đã gửi bản sửa" or "Chờ chỉnh sửa"
                || targetStatus is "Chờ chỉnh sửa" or "Yêu cầu chỉnh sửa" or "Đang phản biện" or "Đã chấp nhận" or "Từ chối";
            if (academicTransition && await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao
                && (r.Kind == "RevisionProposal" || r.Kind == "AuthorRevision" || r.Kind == "InitialReviewProposal" || r.Kind == "ReviewPreparation")))
                return (false, "Vui lòng xử lý bằng hồ sơ tờ trình sau phản biện để giữ đúng phiên bản và quyền Tổng biên tập.");
            if (oldStatus is "Chờ sơ duyệt" or "Chờ sửa hình thức" &&
                await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == dto.MaBaiBao && r.Kind == "ScreeningDossier"))
                return (false, "Vui lòng xử lý quyết định bằng hồ sơ sơ duyệt trình Tổng biên tập.");
            if (targetStatus.Equals("Yêu cầu chỉnh sửa", StringComparison.OrdinalIgnoreCase))
            {
                targetStatus = "Chờ chỉnh sửa";
            }

            var validStatuses = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "Chờ sơ duyệt", "Chờ sửa hình thức", "Đang phản biện", "Chờ chỉnh sửa",
                "Chờ quyết định", "Đã chấp nhận", "Đang chế bản", "Sẵn sàng xuất bản",
                "Đã xuất bản", "Từ chối"
            };

            if (!validStatuses.Contains(targetStatus))
            {
                return (false, $"Trạng thái '{dto.TrangThaiMoi}' không hợp lệ theo quy chế Tòa soạn.");
            }

            if (oldStatus == "Đã xuất bản")
            {
                return (false, "Bài đã công bố không thể đổi trạng thái bằng quyết định biên tập thông thường. Cần quy trình đính chính hoặc rút bài công khai.");
            }

            // Bảng chuyển đổi trạng thái hợp lệ (State Machine Transition Matrix)
            var allowedTransitions = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase)
            {
                ["Chờ sơ duyệt"] = new(StringComparer.OrdinalIgnoreCase) { "Chờ sửa hình thức", "Đang phản biện", "Từ chối" },
                ["Chờ sửa hình thức"] = new(StringComparer.OrdinalIgnoreCase) { "Chờ sơ duyệt", "Từ chối" },
                ["Đang phản biện"] = new(StringComparer.OrdinalIgnoreCase) { "Chờ chỉnh sửa", "Đã chấp nhận", "Từ chối" },
                ["Chờ chỉnh sửa"] = new(StringComparer.OrdinalIgnoreCase) { "Chờ quyết định", "Từ chối" },
                ["Chờ quyết định"] = new(StringComparer.OrdinalIgnoreCase) { "Đang phản biện", "Đã chấp nhận", "Chờ chỉnh sửa", "Từ chối" },
                ["Đã chấp nhận"] = new(StringComparer.OrdinalIgnoreCase) { "Đang chế bản", "Sẵn sàng xuất bản", "Đã xuất bản", "Từ chối" },
                ["Đang chế bản"] = new(StringComparer.OrdinalIgnoreCase) { "Sẵn sàng xuất bản", "Đã xuất bản", "Từ chối" },
                ["Sẵn sàng xuất bản"] = new(StringComparer.OrdinalIgnoreCase) { "Đã xuất bản", "Từ chối" },
                ["Đã xuất bản"] = new(StringComparer.OrdinalIgnoreCase) { },
                ["Từ chối"] = new(StringComparer.OrdinalIgnoreCase) { }
            };

            if (oldStatus != targetStatus)
            {
                if (!allowedTransitions.TryGetValue(oldStatus, out var nextAllowed) || !nextAllowed.Contains(targetStatus))
                {
                    return (false, $"Quy chế Tòa soạn không cho phép chuyển trạng thái từ '{oldStatus}' sang '{targetStatus}'.");
                }
            }

            // Kiểm soát điều kiện chuyển trạng thái (Workflow Guard Rules):
            // 1. Chuyển sang 'Đang phản biện': Bắt buộc đã có tệp ẩn danh và tối thiểu 2 chuyên gia phản biện
            if (targetStatus == "Đang phản biện")
            {
                var currentRound = await _context.PhanCongPhanBiens
                    .Where(p => p.MaBaiBao == baiBao.MaBaiBao)
                    .Select(p => (int?)p.SoVong)
                    .MaxAsync() ?? 1;
                var manuscriptRound = await _context.ThuMucBaiBaos
                    .Where(f => f.MaBaiBao == baiBao.MaBaiBao && (f.LoaiThuMuc == "Bản chỉnh sửa" || f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh"))
                    .Select(f => (int?)f.SoVong).MaxAsync() ?? 1;
                currentRound = Math.Max(currentRound, manuscriptRound);
                var hasAnonymous = await _context.ThuMucBaiBaos
                    .AnyAsync(f => f.MaBaiBao == baiBao.MaBaiBao &&
                                   (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh") &&
                                   f.SoVong == currentRound);
                if (!hasAnonymous)
                {
                    return (false, "Bài báo chưa có file bản thảo ẩn danh. Ban biên tập cần tải lên file ẩn danh trước khi chuyển sang vòng phản biện.");
                }

                var assignments = await _context.PhanCongPhanBiens
                    .Where(p => p.MaBaiBao == baiBao.MaBaiBao && p.SoVong == currentRound &&
                        (p.TrangThai == "Đồng ý phản biện" || p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"))
                    .ToListAsync();
                if (assignments.Count < 2)
                {
                    return (false, $"Bài báo mới có {assignments.Count}/2 chuyên gia nhận lời phản biện. Cần đủ hai người cùng vòng trước khi bắt đầu.");
                }
            }

            // 2. Chuyển sang 'Chờ chỉnh sửa' hoặc 'Đã chấp nhận' từ vòng phản biện:
            // Chỉ tính lời mời đang hoạt động; hàng đợi dự phòng và phân công đã hủy không chặn quyết định.
            if ((targetStatus == "Chờ chỉnh sửa" || targetStatus == "Đã chấp nhận") && oldStatus == "Đang phản biện")
            {
                var currentRound = await _context.PhanCongPhanBiens
                    .Where(p => p.MaBaiBao == baiBao.MaBaiBao)
                    .Select(p => (int?)p.SoVong)
                    .MaxAsync() ?? 1;

                var assignments = await _context.PhanCongPhanBiens
                    .Include(p => p.PhieuDanhGia)
                    .Where(p => p.MaBaiBao == baiBao.MaBaiBao && p.SoVong == currentRound &&
                        (p.TrangThai == "Chờ phản hồi" || p.TrangThai == "Đồng ý phản biện" ||
                         p.TrangThai == "Đang đánh giá" || p.TrangThai == "Đã đánh giá"))
                    .ToListAsync();

                if (assignments.Count < 2)
                {
                    return (false, $"Bài báo mới chỉ phân công {assignments.Count}/2 chuyên gia ở Vòng {currentRound}. Quy chế Tòa soạn yêu cầu tối thiểu 2 chuyên gia phản biện độc lập.");
                }

                var pendingCount = assignments.Count(p => p.PhieuDanhGia == null);
                if (pendingCount > 0)
                {
                    var completedCount = assignments.Count - pendingCount;
                    return (false, $"Chưa hoàn tất phản biện ({completedCount}/{assignments.Count} chuyên gia đã gửi phiếu BM-02). Toàn bộ chuyên gia được phân công phải hoàn thành đánh giá trước khi ra quyết định.");
                }

                // A09: Dissenting opinion check (Bất đồng ý kiến chuyên gia)
                var recommendations = assignments.Where(p => p.PhieuDanhGia != null)
                    .Select(p => p.PhieuDanhGia!.KienNghi ?? "").ToList();
                bool hasAccept = recommendations.Any(r => r.Contains("Chấp nhận", StringComparison.OrdinalIgnoreCase));
                bool hasReject = recommendations.Any(r => r.Contains("Từ chối", StringComparison.OrdinalIgnoreCase));
                if (hasAccept && hasReject && string.IsNullOrWhiteSpace(dto.GhiChu))
                {
                    return (false, "Các chuyên gia phản biện có ý kiến trái chiều (bất đồng kiến nghị). Ban biên tập vui lòng nêu rõ lý do quyết định trong phần Ghi chú.");
                }
            }

            // 3. Chuyển sang 'Sẵn sàng xuất bản' hoặc 'Đã xuất bản':
            // Bắt buộc bài báo đã xếp vào số báo, có đánh số trang, có PDF thành phẩm và số báo đã phát hành (đối với Đã xuất bản)
            if (targetStatus == "Sẵn sàng xuất bản" || targetStatus == "Đã xuất bản")
            {
                if (!await JournalWorkflowService.ProofApproved(_context, dto.MaBaiBao))
                    return (false, "Tác giả chưa duyệt PDF bản bông mới nhất.");

                if (baiBao.MaSoTapChi == null)
                {
                    return (false, "Bài báo chưa được xếp vào số tạp chí nào. Vui lòng xếp bài vào số phát hành trước khi xuất bản.");
                }

                var soTapChi = await _context.SoTapChis.FindAsync(baiBao.MaSoTapChi);
                if (soTapChi == null)
                {
                    return (false, "Không tìm thấy thông tin số tạp chí đã xếp cho bài báo.");
                }

                if (targetStatus == "Đã xuất bản" && soTapChi.TrangThai != "Đã xuất bản" && soTapChi.TrangThai != "Đã phát hành")
                {
                    return (false, $"Số tạp chí '{soTapChi.TenSo}' đang ở trạng thái '{soTapChi.TrangThai}'. Không thể xuất bản bài báo công khai khi số tạp chí chưa được phát hành.");
                }

                var hasPublishedPdf = await _context.ThuMucBaiBaos
                    .AnyAsync(f => f.MaBaiBao == baiBao.MaBaiBao && (f.LoaiThuMuc == "PDF thành phẩm" || f.LoaiThuMuc == "PDF Xuất bản")
                                && f.TenThuMuc.EndsWith(".pdf"));
                if (!hasPublishedPdf)
                {
                    return (false, "Bài báo chưa có file 'PDF thành phẩm'. Ban biên tập cần tải lên file PDF xuất bản trước khi công bố.");
                }

                if (baiBao.TrangBatDau == null || baiBao.TrangKetThuc == null)
                {
                    return (false, "Bài báo chưa được đánh số trang phát hành (TrangBatDau, TrangKetThuc) trong số tạp chí.");
                }
            }

            var authorNotice = dto.ThongBaoChoTacGia?.Trim();
            var releasedComments = "";
            // Keep the editorial notice within its existing 2,000-character column. Public reviews
            // remain in their original records and are released by decision/round in author queries.
            if (oldStatus == "Đang phản biện" && targetStatus is "Chờ chỉnh sửa" or "Đã chấp nhận" or "Từ chối")
            {
                var round = await _context.PhanCongPhanBiens.Where(p => p.MaBaiBao == baiBao.MaBaiBao)
                    .Select(p => (int?)p.SoVong).MaxAsync() ?? 1;
                var comments = await _context.PhanCongPhanBiens.Where(p => p.MaBaiBao == baiBao.MaBaiBao && p.SoVong == round && p.PhieuDanhGia != null)
                    .OrderBy(p => p.MaPhanCong).Select(p => p.PhieuDanhGia!.NhanXetChoTacGia).ToListAsync();
                releasedComments = string.Join("\n\n", comments.Select((text, index) => $"Nhận xét phản biện {index + 1} · Vòng {round}:\n{text}"));
                if (string.IsNullOrWhiteSpace(authorNotice) && !string.IsNullOrWhiteSpace(releasedComments))
                    authorNotice = $"Ban biên tập đã ra quyết định: {targetStatus}. Vui lòng xem nhận xét của chuyên gia trong hồ sơ.";
            }
            if (oldStatus != targetStatus && (targetStatus is "Chờ sửa hình thức" or "Chờ chỉnh sửa") && string.IsNullOrWhiteSpace(authorNotice))
                return (false, "Vui lòng nhập nội dung yêu cầu chỉnh sửa gửi tác giả. Ghi chú nội bộ không được dùng thay cho thông báo này.");

            baiBao.TrangThai = targetStatus;
            baiBao.NgayCapNhat = WorkflowTools.VietnamNow;

            var editor = await _context.NguoiDungs.FindAsync(maEditor);

            _context.LichSuTrangThais.Add(new LichSuTrangThaiBaiBao
            {
                MaBaiBao = baiBao.MaBaiBao,
                TrangThaiCu = oldStatus,
                TrangThaiMoi = targetStatus,
                MaNguoiThucHien = maEditor,
                NgayChuyen = WorkflowTools.VietnamNow,
                GhiChu = dto.GhiChu ?? $"Ban biên tập ({editor?.HoTen}) ra quyết định: {targetStatus}.",
                ThongBaoChoTacGia = authorNotice
            });

            if (oldStatus != targetStatus && (targetStatus is "Chờ sửa hình thức" or "Chờ chỉnh sửa" or "Đã chấp nhận" or "Từ chối"))
            {
                var author = await _context.NguoiDungs.FindAsync(baiBao.MaNguoiDung);
                if (author != null && !string.IsNullOrWhiteSpace(author.Email))
                    _context.EmailOutboxes.Add(AuthorWorkflowNotifications.Decision(author.Email, author.HoTen, baiBao,
                        string.Join("\n\n", new[] { authorNotice ?? $"Ban biên tập đã cập nhật quyết định: {targetStatus}.", releasedComments }
                            .Where(s => !string.IsNullOrWhiteSpace(s))), _publicWebBaseUrl));

                string eventType = targetStatus switch
                {
                    "Chờ chỉnh sửa" => "NhanXetPhanBien",
                    "Đã chấp nhận" => "DuyetDang",
                    "Từ chối" => "TuChoi",
                    _ => "ThongBaoChung"
                };
                string title = targetStatus switch
                {
                    "Chờ chỉnh sửa" => $"[Kết quả phản biện] Bài báo #{baiBao.MaBaiBao} có ý kiến phản biện cần chỉnh sửa",
                    "Đã chấp nhận" => $"[Chấp thuận đăng] Bài báo #{baiBao.MaBaiBao} đã được duyệt chấp nhận đăng",
                    "Từ chối" => $"[Thông báo] Bài báo #{baiBao.MaBaiBao} không được chấp nhận xuất bản",
                    _ => $"[Cập nhật trạng thái] Bài báo #{baiBao.MaBaiBao}: {targetStatus}"
                };
                string content = !string.IsNullOrWhiteSpace(authorNotice)
                    ? authorNotice
                    : $"Bài báo \"{baiBao.TieuDe}\" đã được chuyển sang trạng thái: {targetStatus}.";

                _context.ThongBaos.Add(new ThongBao
                {
                    MaNguoiDung = baiBao.MaNguoiDung,
                    VaiTroScope = "TacGia",
                    LoaiSuKien = eventType,
                    TieuDe = title,
                    NoiDung = content,
                    LienKetDieuHuong = $"author.html?articleId={baiBao.MaBaiBao}",
                    MaBaiBao = baiBao.MaBaiBao,
                    DaDoc = false,
                    NgayTaoUtc = DateTime.UtcNow
                });
            }

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();
            return (true, $"Đã cập nhật trạng thái bài báo thành: '{targetStatus}'.");
        }
        catch (Exception ex)
        {
            var innerMsg = ex.InnerException?.Message ?? ex.Message;
            return (false, $"Lỗi khi ra quyết định biên tập: {innerMsg}");
        }
    }

    private async Task<int> CurrentReviewRoundAsync(int articleId)
    {
        var assigned = await _context.PhanCongPhanBiens.Where(p => p.MaBaiBao == articleId)
            .Select(p => (int?)p.SoVong).MaxAsync() ?? 1;
        if (await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == articleId && r.Kind == RereviewAssignmentBinding.Kind && r.State == "Invited"))
            return assigned;
        var revised = await _context.ThuMucBaiBaos.Where(f => f.MaBaiBao == articleId &&
            (f.LoaiThuMuc == "Bản chỉnh sửa" || f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh"))
            .Select(f => (int?)f.SoVong).MaxAsync() ?? 1;
        return Math.Max(assigned, revised);
    }

    public async Task<(bool Success, string Message, string? PhysicalPath, string? FileName, string? ContentType)> GetManuscriptForReviewerAsync(int maPhanCong, int maReviewer, bool isEditorOrAdmin)
    {
        var phanCong = await _context.PhanCongPhanBiens
            .Include(p => p.BaiBao)
                .ThenInclude(b => b.ThuMucBaiBaos)
            .FirstOrDefaultAsync(p => p.MaPhanCong == maPhanCong);

        if (phanCong == null)
        {
            return (false, "Không tìm thấy thông tin phân công phản biện.", null, null, null);
        }

        if (!isEditorOrAdmin && phanCong.MaNguoiDung != maReviewer)
        {
            return (false, "Bạn không có quyền truy cập bản thảo của nhiệm vụ này.", null, null, null);
        }
        if (!isEditorOrAdmin && phanCong.TrangThai is not ("Đồng ý phản biện" or "Đang đánh giá" or "Đã đánh giá"))
        {
            return (false, "Chỉ được tải bản thảo sau khi đã nhận lời phản biện.", null, null, null);
        }
        var supplemental = await SupplementalReviewBinding.Find(_context, phanCong);
        if (supplemental != null)
        {
            if (phanCong.MaNguoiDung != maReviewer || phanCong.TrangThai is not ("Đồng ý phản biện" or "Đang đánh giá" or "Đã đánh giá")
                || supplemental.State is not ("Invited" or "Completed") || !await RereviewAssignmentBinding.ReviewerEligible(_context, phanCong))
                return (false, "Chỉ chuyên gia đã nhận lời được tải bộ file của nhiệm vụ bổ sung này.", null, null, null);
            var file = supplemental.Basis.Files.Single(f => f.Kind == "Manuscript");
            var resolved = await SupplementalReviewBinding.Resolve(_context, _env.ContentRootPath, phanCong.MaBaiBao, file);
            return resolved == null ? (false, "Bộ file đã thay đổi hoặc không đọc được.", null, null, null)
                : (true, "Thành công", resolved.Value.Path, resolved.Value.Name, Path.GetExtension(resolved.Value.Name) == ".pdf" ? "application/pdf" : "application/octet-stream");
        }
        if (await RereviewAssignmentBinding.Find(_context, phanCong) != null)
        {
            if (phanCong.MaNguoiDung != maReviewer || phanCong.TrangThai is not ("Đồng ý phản biện" or "Đang đánh giá" or "Đã đánh giá"))
                return (false, "Chỉ chuyên gia đã nhận lời được tải file của phân công này.", null, null, null);
            var pinned = await RereviewAssignmentBinding.FileFor(_context, _env.ContentRootPath, phanCong, false);
            var path = pinned == null ? null : UploadStoragePaths.ResolveExistingFile(_env.ContentRootPath, pinned.Path);
            return path == null ? (false, "Không đọc được gói file của phân công.", null, null, null)
                : (true, "Thành công", path, pinned!.Name, Path.GetExtension(pinned.Name) == ".pdf" ? "application/pdf" : "application/octet-stream");
        }
        if (phanCong.SoVong > 1 && await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == phanCong.MaBaiBao && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal")))
            return (false, "Phân công chưa gắn gói tái phản biện hợp lệ.", null, null, null);

        // Tiêu chuẩn Phản biện kín hai chiều (Double-Blind Peer Review - COPE):
        // Chuyên gia phản biện CHỈ được phép tải tệp loại 'File ẩn danh' (hoặc 'Bản thảo ẩn danh') đúng theo vòng phân công (SoVong)
        // Tuyệt đối không fallback về vòng 1 nếu đang phản biện vòng sau, và không trả về Bản thảo gốc hay Bản giải trình BM-03.
        var fileRecord = phanCong.BaiBao.ThuMucBaiBaos
            .Where(f => (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh")
                     && f.SoVong == phanCong.SoVong)
            .OrderByDescending(f => f.NgayTaiLen)
            .FirstOrDefault();

        if (phanCong.SoVong == 1)
        {
            var preparation = await _context.WorkflowRecords.AsNoTracking()
                .SingleOrDefaultAsync(r => r.ArticleId == phanCong.MaBaiBao && r.Kind == "ReviewPreparation");
            if (preparation != null)
            {
                var prepared = WorkflowTools.Read<ReviewPreparationState>(preparation);
                var recovered = await LegacyReviewRecoveryBinding.Current(_context, _env.ContentRootPath, phanCong.MaBaiBao);
                fileRecord = (preparation.State == "InvitationsQueued" || recovered != null) ? phanCong.BaiBao.ThuMucBaiBaos
                    .SingleOrDefault(f => f.MaThuMuc == prepared?.AnonymousFileId && f.SoVong == 1
                        && (f.LoaiThuMuc == "File ẩn danh" || f.LoaiThuMuc == "Bản thảo ẩn danh")) : null;
            }
        }

        if (fileRecord == null)
        {
            return (false, $"Bài báo chưa có file 'File ẩn danh' cho vòng {phanCong.SoVong}. Theo quy chuẩn bình duyệt kín hai chiều (Double-Blind), Ban biên tập cần loại bỏ thông tin tác giả và tải lên bản thảo ẩn danh Vòng {phanCong.SoVong} trước khi Chuyên gia thẩm định.", null, null, null);
        }

        var physicalPath = UploadStoragePaths.ResolveExistingFile(_env.ContentRootPath, fileRecord.DuongDan);

        if (physicalPath == null)
        {
            return (false, $"File bản thảo ẩn danh '{fileRecord.TenThuMuc}' không tồn tại trên hệ thống lưu trữ máy chủ.", null, null, null);
        }

        var ext = Path.GetExtension(fileRecord.TenThuMuc).ToLowerInvariant();
        var contentType = ext switch
        {
            ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".doc" => "application/msword",
            _ => "application/octet-stream"
        };

        return (true, "Thành công", physicalPath, fileRecord.TenThuMuc, contentType);
    }

    private async Task<bool> BoundAssignmentValid(PhanCongPhanBien assignment)
    {
        var supplemental = await SupplementalReviewBinding.Find(_context, assignment);
        if (supplemental != null) return await SupplementalReviewBinding.ReviewerValid(_context, _env.ContentRootPath, assignment, supplemental);
        if (assignment.SoVong <= 1 || !await _context.WorkflowRecords.AnyAsync(r => r.ArticleId == assignment.MaBaiBao && (r.Kind == "RevisionProposal" || r.Kind == "InitialReviewProposal"))) return true;
        var plan = await RereviewAssignmentBinding.Find(_context, assignment);
        return plan != null && await RereviewAssignmentBinding.ReviewerEligible(_context, assignment)
            && await RereviewAssignmentBinding.Valid(_context, _env.ContentRootPath, assignment.MaBaiBao, plan);
    }
}
