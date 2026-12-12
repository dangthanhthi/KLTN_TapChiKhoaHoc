using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public static partial class EicDashboardService
    {
        public static bool MatchesRequestType(string requestType, string filter) => filter == "ALL"
            || requestType == filter
            // "Phản biện bất đồng" covers conflicting reports and the requests for an additional reviewer they lead to.
            || (filter == "Dispute" && requestType is "SupplementalReview" or "InitialReviewDispute")
            || (filter == "Decision" && requestType is "Screening" or "RevisionDecision" or "RereviewRoster" or "InitialReviewDecision" or "WithdrawalDossier" or "ConcernIntake" or "ConcernResolution" or "PublicationAmendment");

        public static (EicDashboardMetrics Metrics, List<EicApprovalItem> Items, string? ErrorMessage) GetDashboardData()
        {
            var items = new List<EicApprovalItem>();
            bool isEn = LanguageService.CurrentLanguage == "en";
            string? errorMessage = null;

            if (AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief)
                return (new EicDashboardMetrics(), items,
                    isEn ? "Only the active Editor-in-Chief role can open the approval queue." : "Chỉ vai trò Tổng biên tập đang hoạt động được mở hàng đợi duyệt.");
            var userId = AuthService.CurrentUser?.MaNguoiDung;
            long generation = JournalApiClient.CurrentSessionGeneration, revision = JournalApiClient.CurrentDataRevision;

            try
            {
                var articleRead = Task.Run(() => BaiBaoService.GetAllBaiBao(requireSuccess: true));
                var issueRead = Task.Run(() => SoTapChiService.GetAllSoTapChi(requireSuccess: true));
                var assignmentRead = Task.Run(() => PhanBienService.GetAllPhanCong(requireSuccess: true));
                Task.WhenAll(articleRead, issueRead, assignmentRead).GetAwaiter().GetResult();
                var allArticles = articleRead.Result;
                var allIssues = issueRead.Result;
                var allAssignments = assignmentRead.Result;
                bool Current() => AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief
                    && AuthService.CurrentUser?.MaNguoiDung == userId && JournalApiClient.CurrentSessionGeneration == generation
                    && JournalApiClient.CurrentDataRevision == revision;
                if (!Current()) throw new InvalidOperationException("Phiên làm việc đã thay đổi.");
                var readCapabilities = JournalApiClient.Get("/api/workflows/status")
                    ?? throw new InvalidOperationException(JournalApiClient.LastError ?? "Chưa đọc được chức năng máy chủ.");
                using var readBatch = new JournalApiClient.ReadBatch(readCapabilities, Current);
                var queueReads = new List<string> { "/api/workflows/screening-queue" };
                foreach (var capability in new[] {
                    ("revisionDecisionVersion", "/api/workflows/revision-decision-queue"),
                    ("rereviewAssignmentVersion", "/api/workflows/rereview-assignment-queue"),
                    ("initialReviewDecisionVersion", "/api/workflows/initial-review-decision-queue"),
                    ("supplementalReviewVersion", "/api/workflows/supplemental-review-queue"),
                    ("issueReleaseVersion", "/api/workflows/issue/release-queue") })
                    if (readCapabilities.TryGetProperty(capability.Item1, out var v) && v.GetInt32() >= 1) queueReads.Add(capability.Item2);
                readBatch.Prefetch(queueReads);

                int? screeningVersion = ScreeningServerService.GetSupportedFlowVersion(out var capabilityError);
                if (!screeningVersion.HasValue) throw new InvalidOperationException(capabilityError);
                if (screeningVersion >= 1)
                {
                    var screeningQueue = ScreeningServerService.GetEicQueue(out var screeningError)
                        ?? throw new InvalidOperationException(screeningError);
                    foreach (var row in screeningQueue)
                    {
                        items.Add(new EicApprovalItem
                        {
                            Id = row.MaBaiBao, Code = $"JST-{row.MaBaiBao:D4}", Title = row.TieuDe,
                            RequestTypeKey = "Screening", RequestType = isEn ? "Approve initial screening" : "Phê duyệt sơ duyệt",
                            // The queue's UpdatedUtc is not evidence of the initial submission date.
                            ActualSubmitDate = null,
                            DossierStatus = row.State == "HeldForVerification"
                                ? (isEn ? "Paused for further checks" : "Tạm dừng để kiểm tra thêm")
                                : (isEn ? "Awaiting initial screening approval" : "Chờ Tổng biên tập duyệt sơ bộ"),
                            RawStatus = row.State, IsIssue = false, IsEligible = true, Tag = row
                        });
                    }
                }

                var revisionCapability = JournalApiClient.Get("/api/workflows/status")
                    ?? throw new InvalidOperationException(JournalApiClient.LastError ?? "Chưa kiểm tra được quyền xem tờ trình bản sửa.");
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && revisionCapability.TryGetProperty("publicationAmendmentVersion",out var amendmentVersion)&&amendmentVersion.GetInt32()>=1){var q=PublicationAmendmentService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items)items.Add(new EicApprovalItem{Id=row.ArticleId,Code=row.ArticleCode,Title=row.Title,RequestTypeKey="PublicationAmendment",RequestType=isEn?"Correction / retraction":"Đính chính / thu hồi",ActualSubmitDate=row.SubmittedUtc.UtcToVietnamTime(),DossierStatus=row.Stage=="Approved"?(isEn?"Approved; not published":"Đã duyệt; chưa công bố"):(isEn?"Assigned independent Editor-in-Chief":"Chờ Tổng biên tập duyệt"),RawStatus=row.Stage,IsIssue=false,IsEligible=true,Tag=row});}
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && revisionCapability.TryGetProperty("concernResolutionVersion",out var resolutionVersion)&&resolutionVersion.GetInt32()>=1){var q=ConcernResolutionService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items)items.Add(new EicApprovalItem{Id=row.ArticleId,Code=row.ArticleCode,Title=row.Title,RequestTypeKey="ConcernResolution",RequestType=isEn?"Independent resolution":"Giải quyết phản ánh",ActualSubmitDate=row.SubmittedUtc.UtcToVietnamTime(),DossierStatus=isEn?"Assigned independent Editor-in-Chief decision":"Chờ Tổng biên tập duyệt",RawStatus="PendingAuthority",IsIssue=false,IsEligible=true,Tag=row});}
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && revisionCapability.TryGetProperty("concernIntakeVersion",out var concernVersion)&&concernVersion.GetInt32()>=1){var q=ConcernService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items)items.Add(new EicApprovalItem{Id=row.ArticleId,Code=row.ArticleCode,Title=row.Title,RequestTypeKey="ConcernIntake",RequestType=isEn?"Independent triage":"Thẩm tra phản ánh",ActualSubmitDate=row.SubmittedUtc.UtcToVietnamTime(),DossierStatus=isEn?"Assigned independent Editor-in-Chief assessment":"Chờ Tổng biên tập duyệt",RawStatus=row.Stage,IsIssue=false,IsEligible=true,Tag=row});}
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && revisionCapability.TryGetProperty("withdrawalDossierVersion",out var withdrawalVersion)&&withdrawalVersion.GetInt32()>=1){var q=WithdrawalService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items)items.Add(new EicApprovalItem{Id=row.ArticleId,Code=row.ArticleCode,Title=row.Title,RequestTypeKey="WithdrawalDossier",RequestType=isEn?"Approve a withdrawal request":"Duyệt yêu cầu rút bài",ActualSubmitDate=row.SubmittedUtc.UtcToVietnamTime(),DossierStatus=row.EvidenceCurrent?(isEn?"Pending Editor-in-Chief decision":"Chờ Tổng biên tập quyết định"):(isEn?"Source changed; return to editor":"Tài liệu đã thay đổi; cần trả Biên tập viên kiểm tra lại"),RawStatus="PendingEic",IsIssue=false,IsEligible=true,Tag=row});}
                if (revisionCapability.TryGetProperty("revisionDecisionVersion", out var revisionVersion) && revisionVersion.GetInt32() >= 1)
                {
                    var queue = RevisionDecisionService.GetQueue();
                    if (!queue.Success) throw new InvalidOperationException(queue.Error);
                    foreach (var row in queue.Items) items.Add(new EicApprovalItem {
                        Id = row.ArticleId, Code = row.ArticleCode, Title = row.Title,
                        RequestTypeKey = "RevisionDecision", RequestType = isEn ? "Approve the revised article" : "Phê duyệt bản sửa đổi",
                        ActualSubmitDate = row.SubmittedAtUtc.UtcToVietnamTime(),
                        DossierStatus = row.EvidenceCurrent ? (isEn ? "Pending decision" : "Chờ Tổng biên tập quyết định")
                            : (isEn ? "Evidence changed — return to editor" : "Hồ sơ đã đổi, cần trả Biên tập viên"),
                        RawStatus = row.EvidenceCurrent ? "PendingEic" : "Stale", IsIssue = false, IsEligible = true, Tag = row });
                }

                if (revisionCapability.TryGetProperty("rereviewAssignmentVersion", out var rosterVersion) && rosterVersion.GetInt32() >= 1)
                {
                    var queue = RereviewAssignmentService.GetQueue();
                    if (!queue.Success) throw new InvalidOperationException(queue.Error);
                    foreach (var row in queue.Items) items.Add(new EicApprovalItem {
                        Id = row.ArticleId, Code = row.ArticleCode, Title = row.Title, RequestTypeKey = "RereviewRoster",
                        RequestType = isEn ? "Approve reviewers for re-review" : "Duyệt người phản biện lại", ActualSubmitDate = null,
                        DossierStatus = isEn ? $"Awaiting approval of reviewers for round {row.TargetReviewRound}" : $"Chờ duyệt người phản biện vòng {row.TargetReviewRound}",
                        RawStatus = row.Stage, IsIssue = false, IsEligible = true, Tag = row });
                }

                if (revisionCapability.TryGetProperty("initialReviewDecisionVersion", out var initialVersion) && initialVersion.GetInt32() >= 1)
                {
                    var queue = InitialReviewDecisionService.GetQueue();
                    if (!queue.Success) throw new InvalidOperationException(queue.Error);
                    foreach (var row in queue.Items) items.Add(new EicApprovalItem {
                        Id = row.ArticleId, Code = row.ArticleCode, Title = row.Title, RequestTypeKey = "InitialReviewDecision",
                        RequestType = isEn ? "Decide after peer review" : "Quyết định sau phản biện",
                        ActualSubmitDate = row.SubmittedAtUtc.UtcToVietnamTime(),
                        DossierStatus = row.EvidenceCurrent ? (isEn ? "Pending decision" : "Chờ Tổng biên tập quyết định")
                            : (isEn ? "Evidence changed; return to editor" : "Hồ sơ đã đổi, cần trả Biên tập viên"),
                        RawStatus = row.EvidenceCurrent ? "PendingEic" : "Stale", IsIssue = false, IsEligible = true, Tag = row });
                }

                if (revisionCapability.TryGetProperty("supplementalReviewVersion", out var supplementVersion) && supplementVersion.GetInt32() >= 1)
                {
                    var queue = SupplementalReviewService.GetQueue();
                    if (!queue.Success) throw new InvalidOperationException(queue.Error);
                    foreach (var row in queue.Items) items.Add(new EicApprovalItem {
                        Id = row.ArticleId, Code = row.ArticleCode, Title = row.Title, RequestTypeKey = "SupplementalReview",
                        RequestType = isEn ? "Approve additional reviewers" : "Duyệt thêm người phản biện", ActualSubmitDate = null,
                        DossierStatus = row.Stage == "Stale" ? (isEn ? "Evidence changed; return to editor" : "Hồ sơ đổi, cần trả Biên tập viên")
                            : (isEn ? $"Awaiting approval of additional reviewers for round {row.Round}" : $"Chờ duyệt thêm người phản biện vòng {row.Round}"),
                        RawStatus = row.Stage, IsIssue = false, IsEligible = true, Tag = row });
                }

                // Nhóm danh sách phân công phản biện theo MaBaiBao từ Cloud API (100% không dùng SQL)
                var reviewsLookup = allAssignments
                    .GroupBy(a => a.MaBaiBao)
                    .ToDictionary(g => g.Key, g => g.ToList());

                // Post-review proposals whose current-round reports disagree (accept vs reject) belong to "Phản biện bất đồng".
                foreach (var proposal in items.Where(x => x.RequestTypeKey == "InitialReviewDecision"))
                {
                    if (!reviewsLookup.TryGetValue(proposal.Id, out var proposalReviews) || proposalReviews.Count == 0) continue;
                    int proposalRound = proposalReviews.Max(r => r.SoVong);
                    var submitted = proposalReviews.Where(r => r.SoVong == proposalRound && r.MaNguoiDung > 0
                            && PhanBienService.IsReviewCompleted(r) && r.TrangThai is not ("Từ chối phản biện" or "Đã hủy" or "Trong hàng đợi"))
                        .DistinctBy(r => r.MaNguoiDung).ToList();
                    bool accepts = submitted.Any(r => r.KienNghi?.Contains("Chấp nhận") == true || r.KienNghi?.Contains("Được đăng") == true);
                    bool rejects = submitted.Any(r => r.KienNghi?.Contains("Từ chối") == true || r.KienNghi?.Contains("Không được đăng") == true);
                    if (!accepts || !rejects) continue;
                    proposal.RequestTypeKey = "InitialReviewDispute";
                    proposal.RequestType = isEn ? "Conflicting reviews" : "Phản biện bất đồng";
                }

                // Đủ phiếu không thay thế việc BTV trình hồ sơ lên TBT.
                var decisionArticles = allArticles.Where(b => !b.HasRevisionSubmission && !b.HasInitialReviewWorkflow
                    && WorkspacePolicy.GetArticleStatuses(WorkspaceSection.Decisions).Contains(b.TrangThai)).ToList();
                foreach (var art in decisionArticles)
                {
                    reviewsLookup.TryGetValue(art.MaBaiBao, out var artReviews);
                    artReviews ??= new List<PhanCongPhanBien>();

                    int currentRound = artReviews.Count > 0 ? artReviews.Max(r => r.SoVong) : 1;
                    var roundReviews = artReviews.Where(r => r.SoVong == currentRound).ToList();

                    // Phiếu hoàn tất hợp lệ: Chỉ tính phiếu từ 2 chuyên gia KHÁC NHAU, đã nộp kết quả chính thức ở vòng hiện hành
                    // Không tính điểm nháp, lời mời chờ phản hồi, người dự phòng, hoặc phân công đã hủy
                    var completed = roundReviews.Where(r =>
                        PhanBienService.IsReviewCompleted(r)
                        && r.TrangThai != "Từ chối phản biện"
                        && r.TrangThai != "Đã hủy"
                        && r.TrangThai != "Trong hàng đợi"
                        && r.MaNguoiDung > 0
                    ).DistinctBy(r => r.MaNguoiDung).ToList();

                    var histList = ReadHistory(art.MaBaiBao);
                    var lastTrans = histList.Where(h => h.TrangThaiMoi == "Chờ quyết định").OrderByDescending(h => h.NgayChuyen).FirstOrDefault();
                    DateTime? submitDate = lastTrans?.NgayChuyen;
                    string submitter = !string.IsNullOrWhiteSpace(lastTrans?.TenNguoiThucHien) && lastTrans.TenNguoiThucHien != "Hệ thống"
                        ? lastTrans.TenNguoiThucHien
                        : (!string.IsNullOrWhiteSpace(art.TenBienTapVien) ? art.TenBienTapVien : (isEn ? "Editorial Board" : "Ban biên tập"));

                    string note = lastTrans?.GhiChu ?? "";

                    bool isEligible = true;
                    bool hasInconsistent = false;
                    string ineligibleReason = string.Empty;
                    string dossierStatus;

                    if (completed.Count < 2)
                    {
                        // Quy tắc: Tối thiểu hai phiếu hợp lệ đã nộp cuối cùng mới đủ điều kiện cơ bản
                        // Trường hợp như JST-0250 (mới có 1/2 kết quả): Đánh dấu bất thường, không tính là hồ sơ sẵn sàng ra quyết định
                        isEligible = false;
                        hasInconsistent = true;
                        ineligibleReason = isEn
                            ? $"Insufficient reviews: only {completed.Count}/2 valid review(s) completed in Round {currentRound}."
                            : $"Chưa đủ nhận xét: mới có {completed.Count}/2 phiếu nhận xét ở vòng {currentRound}.";

                        dossierStatus = isEn
                            ? $"Missing {2 - completed.Count} review(s) — Editor action required"
                            : $"Thiếu {2 - completed.Count} kết quả phản biện — cần Biên tập viên xử lý";
                    }
                    else
                    {
                        // Kiểm tra bất đồng ý kiến
                        bool hasAccept = completed.Any(r => (!string.IsNullOrWhiteSpace(r.KienNghi) && r.KienNghi.Contains("Chấp nhận")) || (r.DiemTongKet.HasValue && r.DiemTongKet >= 7.0m));
                        bool hasReject = completed.Any(r => (!string.IsNullOrWhiteSpace(r.KienNghi) && r.KienNghi.Contains("Từ chối")) || (r.DiemTongKet.HasValue && r.DiemTongKet < 5.0m));

                        // Kiểm tra xem đã có PB 3 hoàn tất chưa
                        bool hasPb3Completed = completed.Count >= 3;

                        if (hasAccept && hasReject && !hasPb3Completed)
                        {
                            // Bài bị bất đồng chặn: chuyển sang Nhóm 2 (Bất đồng phản biện) để EIC chỉ định PB3, không coi là sẵn sàng chấp nhận đăng
                            var r1 = completed[0];
                            var r2 = completed[1];

                            var pb3 = roundReviews.FirstOrDefault(r => r.MaNguoiDung != r1.MaNguoiDung && r.MaNguoiDung != r2.MaNguoiDung
                                && r.TrangThai != "Từ chối phản biện" && r.TrangThai != "Đã hủy" && r.TrangThai != "Trong hàng đợi");

                            string disputeDossier;
                            if (pb3 != null)
                            {
                                disputeDossier = isEn
                                    ? $"Dispute: {r1.TenPhanBien} vs {r2.TenPhanBien} · Supplemental reviewer ({pb3.TenPhanBien}) reviewing"
                                    : $"Ý kiến trái chiều: {r1.TenPhanBien} ({r1.KienNghi ?? $"{r1.DiemTongKet:F1}đ"}) vs {r2.TenPhanBien} ({r2.KienNghi ?? $"{r2.DiemTongKet:F1}đ"}) · Đang chờ phản biện bổ sung ({pb3.TenPhanBien}) thẩm định";
                            }
                            else
                            {
                                disputeDossier = isEn
                                    ? $"Dispute: {r1.TenPhanBien} ({r1.KienNghi ?? $"{r1.DiemTongKet:F1} pts"}) vs {r2.TenPhanBien} ({r2.KienNghi ?? $"{r2.DiemTongKet:F1} pts"}) · Supplemental review dossier needs verification"
                                    : $"Ý kiến trái chiều: {r1.TenPhanBien} ({r1.KienNghi ?? $"{r1.DiemTongKet:F1}đ"}) vs {r2.TenPhanBien} ({r2.KienNghi ?? $"{r2.DiemTongKet:F1}đ"}) · Cần kiểm tra hồ sơ phản biện bổ sung";
                            }

                            items.Add(new EicApprovalItem
                            {
                                Id = art.MaBaiBao,
                                Code = art.MaDinhDanh,
                                Title = art.TieuDe,
                                RequestType = isEn ? "Review Dispute" : "Phản biện bất đồng",
                                RequestTypeKey = "Dispute",
                                Submitter = isEn ? "Review Evaluation Panel" : "Tổ thẩm định chuyên môn",
                                ActualSubmitDate = submitDate,
                                DossierStatus = disputeDossier,
                                RawStatus = art.TrangThai,
                                IsIssue = false,
                                IsEligible = true,
                                Tag = art
                            });
                            continue;
                        }

                        decimal avg = completed.Average(r => r.DiemTongKet ?? 0);
                        string proposalText = ExtractProposalNote(note, isEn);
                        dossierStatus = isEn
                            ? $"{completed.Count} review(s) completed (Avg: {avg:F1} pts) · {proposalText}"
                            : $"{completed.Count} phiếu đánh giá hoàn thành (Trung bình: {avg:F1}đ) · {proposalText}";
                    }

                    items.Add(new EicApprovalItem
                    {
                        Id = art.MaBaiBao,
                        Code = art.MaDinhDanh,
                        Title = art.TieuDe,
                        RequestType = isEn ? "Manuscript Decision" : "Bản thảo chờ quyết định",
                        RequestTypeKey = "Decision",
                        Submitter = submitter,
                        ActualSubmitDate = submitDate,
                        DossierStatus = dossierStatus,
                        RawStatus = art.TrangThai,
                        IsIssue = false,
                        IsEligible = isEligible,
                        IneligibleReason = ineligibleReason,
                        HasInconsistentStatus = hasInconsistent,
                        Tag = art
                    });
                }

                // 2. NHÓM 2: BẤT ĐỒNG PHẢN BIỆN (Các bài đang phản biện có bất đồng nhưng chưa chuyển sang Chờ quyết định)
                var reviewArticles = allArticles.Where(b => b.TrangThai == "Đang phản biện" && !b.HasInitialReviewWorkflow).ToList();
                foreach (var art in reviewArticles)
                {
                    reviewsLookup.TryGetValue(art.MaBaiBao, out var artReviews);
                    if (artReviews == null || artReviews.Count == 0) continue;

                    int currentRound = artReviews.Max(r => r.SoVong);
                    var roundReviews = artReviews.Where(r => r.SoVong == currentRound).ToList();

                    var completed = roundReviews.Where(r =>
                        PhanBienService.IsReviewCompleted(r)
                        && r.TrangThai != "Từ chối phản biện"
                        && r.TrangThai != "Đã hủy"
                        && r.TrangThai != "Trong hàng đợi"
                        && r.MaNguoiDung > 0
                    ).DistinctBy(r => r.MaNguoiDung).ToList();

                    if (completed.Count >= 2 && !items.Any(x => x.Id == art.MaBaiBao && x.RequestTypeKey == "Dispute"))
                    {
                        bool hasAccept = completed.Any(r => (!string.IsNullOrWhiteSpace(r.KienNghi) && r.KienNghi.Contains("Chấp nhận")) || (r.DiemTongKet.HasValue && r.DiemTongKet >= 7.0m));
                        bool hasReject = completed.Any(r => (!string.IsNullOrWhiteSpace(r.KienNghi) && r.KienNghi.Contains("Từ chối")) || (r.DiemTongKet.HasValue && r.DiemTongKet < 5.0m));

                        if (hasAccept && hasReject && completed.Count < 3)
                        {
                            var r1 = completed[0];
                            var r2 = completed[1];

                            var pb3 = roundReviews.FirstOrDefault(r => r.MaNguoiDung != r1.MaNguoiDung && r.MaNguoiDung != r2.MaNguoiDung
                                && r.TrangThai != "Từ chối phản biện" && r.TrangThai != "Đã hủy" && r.TrangThai != "Trong hàng đợi");

                            string disputeDossier;
                            if (pb3 != null)
                            {
                                disputeDossier = isEn
                                    ? $"Dispute: {r1.TenPhanBien} vs {r2.TenPhanBien} · Supplemental reviewer ({pb3.TenPhanBien}) reviewing"
                                    : $"Ý kiến trái chiều: {r1.TenPhanBien} ({r1.KienNghi ?? $"{r1.DiemTongKet:F1}đ"}) vs {r2.TenPhanBien} ({r2.KienNghi ?? $"{r2.DiemTongKet:F1}đ"}) · Đang chờ phản biện bổ sung ({pb3.TenPhanBien}) thẩm định";
                            }
                            else
                            {
                                disputeDossier = isEn
                                    ? $"Dispute: {r1.TenPhanBien} ({r1.KienNghi ?? $"{r1.DiemTongKet:F1} pts"}) vs {r2.TenPhanBien} ({r2.KienNghi ?? $"{r2.DiemTongKet:F1} pts"}) · Supplemental review dossier needs verification"
                                    : $"Ý kiến trái chiều: {r1.TenPhanBien} ({r1.KienNghi ?? $"{r1.DiemTongKet:F1}đ"}) vs {r2.TenPhanBien} ({r2.KienNghi ?? $"{r2.DiemTongKet:F1}đ"}) · Cần kiểm tra hồ sơ phản biện bổ sung";
                            }

                            items.Add(new EicApprovalItem
                            {
                                Id = art.MaBaiBao,
                                Code = art.MaDinhDanh,
                                Title = art.TieuDe,
                                RequestType = isEn ? "Review Dispute" : "Phản biện bất đồng",
                                RequestTypeKey = "Dispute",
                                Submitter = isEn ? "Review Evaluation Panel" : "Tổ thẩm định chuyên môn",
                                ActualSubmitDate = null,
                                DossierStatus = disputeDossier,
                                RawStatus = art.TrangThai,
                                IsIssue = false,
                                IsEligible = true,
                                Tag = art
                            });
                        }
                    }
                }

                // 3. NHÓM 3: HỒ SƠ CHỜ DUYỆT XUẤT BẢN
                var pubArticles = allArticles.Where(b => WorkspacePolicy.GetArticleStatuses(WorkspaceSection.ProductionDossiers).Contains(b.TrangThai)).ToList();
                WorkflowListService.EnrichArticles(pubArticles);
                foreach (var art in pubArticles)
                {
                    if (revisionCapability.TryGetProperty("proofProductionVersion", out var productionVersion) && productionVersion.GetInt32() >= 1)
                    {
                        items.Add(new EicApprovalItem { Id = art.MaBaiBao, Code = art.MaDinhDanh, Title = art.TieuDe,
                            RequestTypeKey = "PublishApproval", RequestType = isEn ? "Production dossier" : "Hồ sơ chế bản",
                            ActualSubmitDate = null, DossierStatus = WorkflowListText.Append(LanguageService.TranslateStatus(art.TrangThai), art.WorkflowState, isEn),
                            RawStatus = art.TrangThai, IsIssue = false, IsEligible = true, Tag = art });
                        continue;
                    }
                    if (art.TrangThai != "Chờ duyệt xuất bản") continue;

                    var histList = ReadHistory(art.MaBaiBao);
                    var lastTrans = histList.Where(h => h.TrangThaiMoi == "Chờ duyệt xuất bản")
                        .OrderByDescending(h => h.NgayChuyen).FirstOrDefault();

                    DateTime? submitDate = lastTrans?.NgayChuyen;
                    string submitter = !string.IsNullOrWhiteSpace(lastTrans?.TenNguoiThucHien) && lastTrans.TenNguoiThucHien != "Hệ thống"
                        ? lastTrans.TenNguoiThucHien
                        : (!string.IsNullOrWhiteSpace(art.TenBienTapVien) ? art.TenBienTapVien : (isEn ? "Typesetting Editor" : "Biên tập viên chế bản"));

                    string proofStatusText = isEn ? "Proof: Awaiting author response" : "Bản in thử: Chờ tác giả phản hồi";

                    string issueInfo = art.MaSoTapChi.HasValue
                        ? (isEn ? $"Issue #{art.MaSoTapChi} (Pp. {art.TrangBatDau}-{art.TrangKetThuc}, DOI: {art.MaDOI})" : $"Số #{art.MaSoTapChi} (Trang {art.TrangBatDau}-{art.TrangKetThuc}, DOI: {art.MaDOI})")
                        : (isEn ? "Issue not assigned" : "Chưa phân bổ số báo");

                    items.Add(new EicApprovalItem
                    {
                        Id = art.MaBaiBao,
                        Code = art.MaDinhDanh,
                        Title = art.TieuDe,
                        RequestType = isEn ? "Publishing Approval" : "Hồ sơ chờ duyệt xuất bản",
                        RequestTypeKey = "PublishApproval",
                        Submitter = submitter,
                        ActualSubmitDate = submitDate,
                        DossierStatus = $"{issueInfo} · {proofStatusText}",
                        RawStatus = art.TrangThai,
                        IsIssue = false,
                        IsEligible = false,
                        IneligibleReason = isEn ? "Versioned author proof evidence is not available yet." : "Chưa có phản hồi của tác giả cho bản in thử này.",
                        Tag = art
                    });
                }

                // 4. NHÓM 4: SỐ BÁO CHỜ PHÁT HÀNH
                // Chỉ lấy số báo ĐÃ TRÌNH DUYỆT PHÁT HÀNH theo workflow (không coi mọi số đang chuẩn bị/đang biên tập là đã trình TBT)
                if(revisionCapability.TryGetProperty("issueReleaseVersion",out var releaseVersion)&&releaseVersion.GetInt32()>=1)
                {
                    var queue=IssueReleaseService.GetQueue();if(!queue.Success)throw new InvalidOperationException(queue.Error);
                    foreach(var row in queue.Items)items.Add(new EicApprovalItem{Id=row.IssueId,Code=$"SỐ-{row.IssueId:D2}",Title=row.Title,RequestTypeKey="IssueRelease",RequestType=isEn?"Issue release dossier":"Hồ sơ phát hành số",IsIssue=true,IsEligible=true,Submitter=row.EditorName,ActualSubmitDate=row.SubmittedUtc.UtcToVietnamTime(),RawStatus=row.Stage,DossierStatus=row.BlockReason??(row.Stage=="Approved"?(isEn?"Approved; not published":"Đã duyệt, chưa công bố"):(isEn?"Pending Editor-in-Chief review":"Chờ Tổng biên tập duyệt")),Tag=row});
                }
                {
                var submittedIssues = allIssues.Where(s => !s.HasIssuePreparationWorkflow && IssueWorkflowPolicy.GetStage(s.TrangThai) == IssueWorkflowStage.PendingApproval).ToList();

                foreach (var so in submittedIssues)
                {
                    bool isReady = SoTapChiService.CheckReleaseReadiness(so,
                        allArticles.Where(article => article.MaSoTapChi == so.MaSoTapChi).ToList(), out string? conditionErr);
                    string coverStatus = !string.IsNullOrEmpty(so.HinhAnhBia)
                        ? (isEn ? "Cover: Ready" : "Bìa: Đã có")
                        : (isEn ? "Cover: Missing" : "Bìa: Chưa tải");

                    string dossierStatus;
                    if (isReady)
                    {
                        dossierStatus = isEn
                            ? $"{so.SoLuongBai} articles · {coverStatus} · Ready to release (100%)"
                            : $"{so.SoLuongBai} bài báo · {coverStatus} · Đủ điều kiện phát hành (100%)";
                    }
                    else
                    {
                        dossierStatus = isEn
                            ? $"{so.SoLuongBai} articles · {coverStatus} · Incomplete: {conditionErr}"
                            : $"{so.SoLuongBai} bài báo · {coverStatus} · Chưa đủ điều kiện: {conditionErr}";
                    }

                    // Ngày phát hành/ngày sửa bài không phải ngày trình số.
                    DateTime? issueSubmitDate = null;

                    items.Add(new EicApprovalItem
                    {
                        Id = so.MaSoTapChi,
                        Code = isEn ? $"ISSUE-{so.MaSoTapChi:D2}" : $"SỐ-{so.MaSoTapChi:D2}",
                        Title = so.HienThiTenSo,
                        RequestType = isEn ? "Issue Release" : "Số báo chờ phát hành",
                        RequestTypeKey = "IssueRelease",
                        Submitter = isEn ? "Editorial Secretariat" : "Ban Thư ký tòa soạn",
                        ActualSubmitDate = issueSubmitDate,
                        DossierStatus = dossierStatus,
                        RawStatus = so.TrangThai,
                        IsIssue = true,
                        IsEligible = isReady,
                        Tag = so
                    });
                }

                }

                var metadataPaths = items.Select(item => item.Tag switch {
                    ScreeningQueueEntry => $"/api/workflows/article/{item.Id}/screening-dossier?workRole=EIC",
                    RevisionDecisionQueueItem => $"/api/workflows/article/{item.Id}/revision-decision?workRole=EIC",
                    InitialReviewDecisionQueueItem => $"/api/workflows/article/{item.Id}/initial-review-decision?workRole=EIC",
                    RereviewAssignmentQueueItem => $"/api/workflows/article/{item.Id}/rereview-assignment?workRole=EIC",
                    SupplementalReviewQueueItem => $"/api/workflows/article/{item.Id}/supplemental-review?workRole=EIC",
                    _ => null }).Where(path => path != null).Select(path => path!);
                readBatch.Prefetch(metadataPaths);
                FillSubmissionMetadata(items);
                items = NewestSubmissions(items);
                if (!Current())
                    throw new InvalidOperationException(isEn ? "The session or work role changed. Reload the queue." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng tải lại hàng đợi.");
            }
            catch (Exception ex)
            {
                items.Clear();
                errorMessage = isEn
                    ? $"Failed to load approval data: {ex.Message}"
                    : $"Chưa tải được dữ liệu chờ duyệt: {ex.Message}";
            }

            // Metrics tổng hợp toàn bộ các hồ sơ đang trong hàng đợi phê duyệt của Tổng biên tập
            var metrics = new EicDashboardMetrics
            {
                BanThaoChoQuyetDinh = items.Count(x => MatchesRequestType(x.RequestTypeKey, "Decision")),
                PhanBienCanQuyetDinh = items.Count(x => MatchesRequestType(x.RequestTypeKey, "Dispute")),
                ChoDuyetXuatBan = items.Count(x => x.RequestTypeKey == "PublishApproval"),
                SoBaoChoPhatHanh = items.Count(x => x.RequestTypeKey == "IssueRelease")
            };

            return (metrics, items, errorMessage);
        }

        private static List<LichSuTrangThai> ReadHistory(int articleId) =>
            JournalApiClient.Read<List<LichSuTrangThai>>($"/api/desktop-editorial/articles/{articleId}/history")
            ?? throw new InvalidOperationException(JournalApiClient.LastError ?? "Không tải được lịch sử trình duyệt.");

        private static string ExtractProposalNote(string note, bool isEn)
        {
            if (string.IsNullOrWhiteSpace(note))
                return isEn ? "Awaiting Editor-in-Chief decision" : "Chờ Tổng biên tập quyết định";

            string clean = note.Replace("[Đề xuất Biên tập]", "").Replace("[Phê duyệt Hội đồng Điều 15]", "").Trim();
            if (clean.Length > 60)
            {
                clean = clean.Substring(0, 57) + "...";
            }
            return clean;
        }
    }
}
