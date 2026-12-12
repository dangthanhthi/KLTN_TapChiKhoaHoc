using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services
{
    public static partial class NotificationService
    {
        private static readonly HashSet<string> _readIds = new();
        private static readonly object _syncLock = new();
        private static readonly object _scanGate = new();
        private static int _lastUserId = -1;
        private static long _cachedSession = -1, _scanVersion;
        private static NguoiDungService.SelfProfilePin? _cachedPin;
        internal static string? StoreDirectoryForTesting;

        public static event Action? OnNotificationsChanged;
        internal static event Action? OnSnapshotChanged;

        static NotificationService()
        {
            LoadReadIds();
        }

        private static string GetStorePath(int? pinnedUserId = null)
        {
            int userId = pinnedUserId ?? AuthService.CurrentUser?.MaNguoiDung ?? 0;
            return Path.Combine(StoreDirectoryForTesting ?? AppDomain.CurrentDomain.BaseDirectory, $"read_notifications_u{userId}.json");
        }

        private static void LoadReadIds()
        {
            lock (_syncLock)
            {
                try
                {
                    int currentUserId = AuthService.CurrentUser?.MaNguoiDung ?? 0;
                    if (_lastUserId != currentUserId)
                    {
                        _readIds.Clear();
                        _lastUserId = currentUserId;
                    }

                    string path = GetStorePath();
                    if (File.Exists(path))
                    {
                        string json = File.ReadAllText(path);
                        var list = JsonSerializer.Deserialize<List<string>>(json);
                        if (list != null)
                        {
                            foreach (var id in list) _readIds.Add(id);
                        }
                    }
                }
                catch { }
            }
        }

        private static bool IsNotificationRead(string id)
        {
            lock(_syncLock)return _readIds.Contains(id);
        }

        private static bool SaveReadIds(int pinnedUserId)
        {
            lock (_syncLock)
            {
                string path = GetStorePath(pinnedUserId);
                string temporary = path + "." + Guid.NewGuid().ToString("N") + ".tmp";
                try
                {
                    string json = JsonSerializer.Serialize(_readIds.ToList());
                    File.WriteAllText(temporary, json);
                    File.Move(temporary, path, true);
                    return true;
                }
                catch { return false; }
                finally { try { if (File.Exists(temporary)) File.Delete(temporary); } catch { } }
            }
        }

        private static List<NotificationItem>? _cachedNotifications;
        private static List<NotificationItem>? _lastGoodSnapshot;
        private static bool _hasValidSnapshot;
        private static int? _cachedUserId;
        private static string? _cachedRoleMode;
        private static string? _lastStatusFingerprint;
        private static string? _cachedScanError;
        private static DateTime _lastFullScanTime = DateTime.MinValue;
        private static long _snapshotPublication;
        public static string? LastError { get; set; }

        public static void ClearCache()
        {
            lock (_syncLock)
            {
                _cachedNotifications = null;
                _lastGoodSnapshot = null;
                _hasValidSnapshot = false;
                _cachedUserId = null;
                _cachedRoleMode = null;
                _lastStatusFingerprint = null; _cachedScanError = null; _notificationPulseSupported=false; _notificationPulseRevision=null;
                _lastUserId = -1;
                _lastFullScanTime = DateTime.MinValue;
                _cachedSession = -1; _cachedPin = null; Interlocked.Increment(ref _scanVersion);
                try { _readIds.Clear(); } catch { }
            }
        }

        public static void InvalidateCache()
        {
            lock(_syncLock)
            {
                Interlocked.Increment(ref _scanVersion);
                _cachedNotifications = null;
            }
        }

        internal sealed record NotificationSnapshot(List<NotificationItem> Items, string? Error);
        internal static bool TryReadCachedSnapshot(out NotificationSnapshot snapshot)
        {
            var pin = new NguoiDungService.SelfProfilePin();
            lock (_syncLock)
            {
                bool current = pin.IsCurrent && _cachedPin?.IsCurrent == true && _cachedUserId == pin.Id
                    && _cachedRoleMode == AuthService.ActiveRoleMode && _cachedSession == JournalApiClient.CurrentSessionGeneration;
                var items = _cachedNotifications ?? (_hasValidSnapshot ? _lastGoodSnapshot : null);
                if (current && items != null)
                { snapshot = new(OrderForDisplay(items), _cachedScanError); return true; }
            }
            snapshot = new([], null);
            return false;
        }

        internal static List<NotificationItem> OrderForDisplay(IEnumerable<NotificationItem> items) => items
            .OrderBy(item => item.DaDoc)
            .ThenByDescending(item => item.ThoiGian)
            .ToList();

        internal static NotificationSnapshot ReadSnapshot(bool forceRefresh = true)
        {
            var items = GetAllNotificationsCore(forceRefresh, out var error);
            return new(OrderForDisplay(items), error);
        }
        internal static NotificationSnapshot ReadUnreadSnapshot(bool forceRefresh = true)
        {
            var items = GetAllNotificationsCore(forceRefresh, out var error);
            return new(OrderForDisplay(items.Where(n => !n.DaDoc)), error);
        }
        public static List<NotificationItem> GetAllNotifications(bool forceRefresh = true)
        {
            var items = GetAllNotificationsCore(forceRefresh, out var error);
            LastError = error;
            return items;
        }
        private static List<NotificationItem> GetAllNotificationsCore(bool forceRefresh, out string? scanError)
        {
            DateTime requested = DateTime.UtcNow;
            // The badge and popup can request the same queue together. Share a completed
            // scan instead of competing scan generations and repeating every HTTP read.
            List<NotificationItem> items;
            bool changed;
            lock (_scanGate)
            {
                long publication = _snapshotPublication;
                if (_lastFullScanTime >= requested) forceRefresh = false;
                items = ScanNotifications(forceRefresh, out scanError);
                changed = publication != _snapshotPublication;
            }
            // Subscribers only read the shared snapshot; never run them under the scan lock.
            if (changed) OnSnapshotChanged?.Invoke();
            return items;
        }

        private static List<NotificationItem> ScanNotifications(bool forceRefresh, out string? scanError)
        {
            using var fresh = forceRefresh ? JournalApiClient.FreshCollectionReads() : null;
            scanError = null;
            var pin = new NguoiDungService.SelfProfilePin();
            if (!pin.IsCurrent) { scanError = "Vui lòng đăng nhập lại để xem thông báo."; return new(); }
            int? currentUid = AuthService.CurrentUser?.MaNguoiDung;
            string currentRole = AuthService.ActiveRoleMode ?? "Editor";
            if (currentRole == "Admin") return new();
            if ((currentRole == "Editor" && !AuthService.IsActingAsEditor()) || (currentRole == "EIC" && !AuthService.IsActingAsEIC()) || currentRole is not ("Editor" or "EIC"))
            { scanError = "Vai trò hiện tại không có quyền xem hàng đợi thông báo này."; return new(); }
            if (_cachedUserId != currentUid || _cachedRoleMode != currentRole || _cachedSession != JournalApiClient.CurrentSessionGeneration)
            {
                _cachedNotifications = null;
                _lastGoodSnapshot = null;
                _hasValidSnapshot = false;
                _cachedUserId = currentUid;
                _cachedRoleMode = currentRole;
                _cachedSession = JournalApiClient.CurrentSessionGeneration;
            }

            lock(_syncLock)
            {
                if (!forceRefresh && _cachedNotifications != null && _cachedPin?.IsCurrent == true && pin.IsCurrent)
                {
                    scanError = _cachedScanError;
                    return _cachedNotifications;
                }
            }

            long scan = Interlocked.Increment(ref _scanVersion);
            var list = new List<NotificationItem>();
            scanError = null;
            bool isEIC = (currentRole == "EIC");

            try
            {
                LoadReadIds();

                // 1. Quét các bài báo mới hoặc chờ tác giả chỉnh sửa từ Cổng Web
                // The work status does not depend on the article list, so read both at the same time.
                // GetReadAsync reports its own error and never touches the shared LastError.
                var statusRead = JournalApiClient.GetReadAsync("/api/workflows/status");
                var articles = BaiBaoService.GetAllBaiBao();
                if (!string.IsNullOrWhiteSpace(JournalApiClient.LastError))
                    throw new InvalidOperationException(JournalApiClient.LastError);
                var articleMap = articles.ToDictionary(a => a.MaBaiBao);
                var statusResponse = statusRead.GetAwaiter().GetResult();
                var workflowStatus = statusResponse.Value ?? throw new InvalidOperationException(statusResponse.Error ?? "Chưa đọc được trạng thái công việc.");
                using var sources = new JournalApiClient.ReadBatch(workflowStatus,
                    () => pin.IsCurrent && scan == Interlocked.Read(ref _scanVersion));
                Dictionary<int,ProofProductionListSummary>? productionSummaries = null;
                if (!isEIC && Supports(workflowStatus,"proofProductionNoticeSummaryVersion"))
                {
                    productionSummaries = new();
                    foreach (var ids in articles.Where(a=>a.TrangThai is "Đã chấp nhận" or "Đang chế bản" or "Chờ phản hồi bản in" or "Sẵn sàng xuất bản").Select(a=>a.MaBaiBao).Distinct().Chunk(200))
                    {
                        if (!pin.IsCurrent || scan != Interlocked.Read(ref _scanVersion)) throw new InvalidOperationException("Phiên đã thay đổi.");
                        var summaries=JournalApiClient.Read<List<ProofProductionListSummary>>($"/api/workflows/proof-production-summaries?workRole=Editor&ids={string.Join(',',ids)}")
                            ?? throw new InvalidOperationException(JournalApiClient.LastError??"Chưa đọc được trạng thái chế bản.");
                        if(summaries.Count!=ids.Length || summaries.Select(a=>a.ArticleId).Distinct().Count()!=ids.Length || summaries.Any(a=>!ids.Contains(a.ArticleId)))
                            throw new InvalidOperationException("Trạng thái chế bản chưa đầy đủ.");
                        foreach(var summary in summaries)productionSummaries.Add(summary.ArticleId,summary);
                    }
                }
                lock(_syncLock)if(pin.IsCurrent)_notificationPulseSupported=Supports(workflowStatus,"notificationPulseVersion");
                var paths = new List<string> { "/api/desktop-editorial/assignments" };
                // Queues read later one after another are fetched here together with everything else.
                if (isEIC)
                {
                    foreach (var (capability, queuePath) in new[] { ("supplementalReviewVersion", "/api/workflows/supplemental-review-queue"),
                        ("initialReviewDecisionVersion", "/api/workflows/initial-review-decision-queue"),
                        ("revisionDecisionVersion", "/api/workflows/revision-decision-queue"),
                        ("rereviewAssignmentVersion", "/api/workflows/rereview-assignment-queue"),
                        ("screeningFlowVersion", "/api/workflows/screening-queue"),
                        ("issueReleaseVersion", "/api/workflows/issue/release-queue") })
                        if (Supports(workflowStatus, capability)) paths.Add(queuePath);
                }
                if (!isEIC)
                {
                    paths.Add("/api/Notification?scope=BienTap&limit=50");
                    if (Supports(workflowStatus, "reviewPreparationVersion")) paths.Add("/api/workflows/review-preparation-queue");
                    foreach (var (capability, inbox) in new[] { ("publicationAmendmentVersion", "publication-amendment"),
                        ("concernResolutionVersion", "concern-resolution"), ("concernIntakeVersion", "concern-intake"),
                        ("withdrawalDossierVersion", "withdrawal-dossier") })
                        if (DesktopFeatureScope.IncludesCapability(capability) && Supports(workflowStatus, capability)) paths.Add("/api/workflows/" + inbox + "-inbox");
                    if (Supports(workflowStatus, "issueReleaseVersion")) paths.Add("/api/desktop-editorial/issues");
                    if (Supports(workflowStatus, "revisionIntakeVersion"))
                        paths.AddRange(articles.Where(a => a.HasRevisionSubmission).Select(a => $"/api/workflows/article/{a.MaBaiBao}/revision-intake?workRole=Editor"));
                    if (productionSummaries == null && Supports(workflowStatus, "proofProductionVersion"))
                        paths.AddRange(articles.Where(a => a.TrangThai is "Đã chấp nhận" or "Đang chế bản" or "Chờ phản hồi bản in" or "Sẵn sàng xuất bản")
                            .Select(a => $"/api/workflows/article/{a.MaBaiBao}/proof-production?workRole=Editor"));
                }
                sources.Prefetch(paths);
                if (Supports(workflowStatus, "issueReleaseVersion"))
                    sources.Prefetch(IssueReleasePaths(sources.Responses, isEIC));
                if (!isEIC && Supports(workflowStatus, "revisionDecisionVersion"))
                {
                    var decisions = new List<string>();
                    foreach (var article in articles.Where(a => a.HasRevisionSubmission))
                    {
                        string path = $"/api/workflows/article/{article.MaBaiBao}/revision-intake?workRole=Editor";
                        if (sources.Responses.TryGetValue(path, out var response) && response.StatusCode == 200 && response.Value.HasValue)
                        {
                            var intake = response.Value.Value.Deserialize<RevisionIntakeSnapshot>(new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web));
                            if (intake is { SubmissionId: not null, Access.CanView: true, MissingItems.Count: 0 }
                                && intake.Stage != "Paused" && intake.ArticleStatus is "Chờ quyết định" or "Đã gửi bản sửa"
                                && intake.Checks.Any(c => c.SubmissionId == intake.SubmissionId))
                                decisions.Add($"/api/workflows/article/{article.MaBaiBao}/revision-decision?workRole=Editor");
                        }
                    }
                    sources.Prefetch(decisions);
                }
                if (isEIC)
                {
                    var status = workflowStatus;
                    if (status.TryGetProperty("supplementalReviewVersion", out var supplementVersion) && supplementVersion.GetInt32() >= 1)
                    {
                        var queue = SupplementalReviewService.GetQueue();
                        if (!queue.Success) throw new InvalidOperationException(queue.Error);
                        foreach (var row in queue.Items)
                        {
                            string key = $"SUPPLEMENTAL_REVIEW_{row.PlanId:N}";
                            list.Add(new NotificationItem { Id = key, MaBaiBao = row.ArticleId, LoaiThongBao = "SupplementalReview", IsActionRequired = true,
                                TieuDeVi = row.ArticleCode + " · Duyệt phản biện bổ sung", TieuDeEn = row.ArticleCode + " · Approve supplemental review",
                                NoiDungVi = row.Stage == "Stale" ? "Hồ sơ đã đổi; cần trả Biên tập viên rà lại." : $"Xem và duyệt phản biện bổ sung vòng {row.Round}.",
                                NoiDungEn = row.Stage == "Stale" ? "Evidence changed; return to the editor." : $"The editor submitted a supplemental reviewer for round {row.Round}.",
                                ThoiGian = articleMap.TryGetValue(row.ArticleId, out var source) ? source.NgayCapNhat : DateTime.MinValue,
                                DaDoc = IsNotificationRead(key) });
                        }
                    }
                    if (status.TryGetProperty("initialReviewDecisionVersion", out var initialVersion) && initialVersion.GetInt32() >= 1)
                    {
                        var queue = InitialReviewDecisionService.GetQueue();
                        if (!queue.Success) throw new InvalidOperationException(queue.Error);
                        foreach (var row in queue.Items)
                        {
                            string key = $"INITIAL_REVIEW_{row.ProposalId:N}";
                            list.Add(new NotificationItem { Id = key, MaBaiBao = row.ArticleId, LoaiThongBao = "InitialReviewDecision", IsActionRequired = true,
                                TieuDeVi = row.ArticleCode + " · Tờ trình sau phản biện", TieuDeEn = row.ArticleCode + " · Post-review proposal",
                                NoiDungVi = row.EvidenceCurrent ? "Xem tờ trình và ra quyết định." : "Hồ sơ đã đổi. Trả Biên tập viên rà lại.",
                                NoiDungEn = row.EvidenceCurrent ? "The editor submitted the first-round dossier for a decision." : "Evidence changed; return to the editor.",
                                ThoiGian = row.SubmittedAtUtc.UtcToVietnamTime(), DaDoc = IsNotificationRead(key) });
                        }
                    }
                }
                if(isEIC)
                {
                    var capability=workflowStatus;
                    if(Supports(capability,"revisionDecisionVersion"))
                    {
                        var queue=RevisionDecisionService.GetQueue();if(!queue.Success)throw new InvalidOperationException(queue.Error);
                        foreach(var row in queue.Items)
                        {
                            string key=$"REVISION_DECISION_{row.ProposalId:N}_{row.EvidenceCurrent}";
                            list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="RevisionProposal",IsActionRequired=true,
                                TieuDeVi=row.ArticleCode+" · Duyệt tờ trình bản sửa",TieuDeEn=row.ArticleCode+" · Revision decision",
                                NoiDungVi=row.EvidenceCurrent?"Xem tờ trình bản sửa và ra quyết định.":"Hồ sơ đã đổi. Trả Biên tập viên rà lại.",
                                NoiDungEn=row.EvidenceCurrent?"Review the revision proposal and decide.":"The source changed. Return it to the editor.",ThoiGian = row.SubmittedAtUtc.UtcToVietnamTime(),DaDoc=IsNotificationRead(key)});
                        }
                    }
                    if (capability.TryGetProperty("rereviewAssignmentVersion", out var rosterVersion) && rosterVersion.GetInt32() >= 1)
                    {
                        var rosterQueue = RereviewAssignmentService.GetQueue();
                        if (!rosterQueue.Success) throw new InvalidOperationException(rosterQueue.Error);
                        foreach (var row in rosterQueue.Items)
                        {
                            string key = $"REREVIEW_ROSTER_{row.PlanId:N}";
                            list.Add(new NotificationItem {
                                Id = key, MaBaiBao = row.ArticleId, LoaiThongBao = "RereviewRoster", IsActionRequired = true,
                                TieuDeVi = row.ArticleCode + " · Duyệt danh sách tái phản biện", TieuDeEn = row.ArticleCode + " · Approve re-review roster",
                                NoiDungVi = $"Xem và duyệt danh sách vòng {row.TargetReviewRound}.",
                                NoiDungEn = $"The editor submitted reviewers for round {row.TargetReviewRound}.",
                                ThoiGian = articleMap.TryGetValue(row.ArticleId, out var article) ? article.NgayCapNhat : DateTime.MinValue, DaDoc = IsNotificationRead(key) });
                        }
                    }
                }

                foreach (var b in articles)
                {
                    if(!isEIC&&(b.ScreeningStage=="Returned" || b.ScreeningStage=="Editing" && b.ScreeningDecision=="ReturnToEditor")
                        && b.ScreeningEditorId==currentUid)
                    {
                        string key=$"SCREENING_RETURNED_{b.MaBaiBao}_{b.NgayCapNhat.Ticks}";
                        list.Add(new NotificationItem{Id=key,MaBaiBao=b.MaBaiBao,LoaiThongBao="BaiBaoMoi",IsActionRequired=true,
                            TieuDeVi=b.MaDinhDanh+" · Tổng biên tập yêu cầu kiểm tra lại",NoiDungVi="Tổng biên tập đã trả hồ sơ. " + (b.ScreeningDecisionReason ?? "Mở hồ sơ để xem yêu cầu kiểm tra lại."),
                            TieuDeEn=b.MaDinhDanh+" · Revise screening dossier",NoiDungEn="The Editor-in-Chief returned the dossier. Make the requested changes.",ThoiGian=b.NgayCapNhat,DaDoc=IsNotificationRead(key)});
                    }
                    else if (!isEIC && b.TrangThai == "Chờ sơ duyệt" && b.ScreeningStage is not ("PendingEic" or "HeldForVerification"))
                    {
                        list.Add(new NotificationItem
                        {
                            Id = $"NEW_ART_{b.MaBaiBao}",
                            TieuDeVi = $"{b.MaDinhDanh} · Tác giả gửi bài mới",
                            TieuDeEn = $"{b.MaDinhDanh} · New manuscript submitted",
                            NoiDungVi = "Kiểm tra bài mới để trình Tổng biên tập duyệt.",
                            NoiDungEn = "Check the new manuscript and prepare screening.",
                            ThoiGian = b.NgayGui,
                            LoaiThongBao = "BaiBaoMoi",
                            MaBaiBao = b.MaBaiBao,
                            IsActionRequired = true,
                            DaDoc = IsNotificationRead($"NEW_ART_{b.MaBaiBao}")
                        });
                    }
                    else if (isEIC && b.TrangThai == "Chờ quyết định" && (!b.HasInitialReviewWorkflow || b.HasRevisionSubmission)
                        && !b.HasRevisionSubmission)
                    {
                        // THÔNG BÁO CẦN PHÊ DUYỆT QUYẾT ĐỊNH DÀNH CHO TỔNG BIÊN TẬP
                        list.Add(new NotificationItem
                        {
                            Id = $"ACTION_DECISION_{b.MaBaiBao}",
                            TieuDeVi = $"{b.MaDinhDanh} · Duyệt tờ trình bản thảo",
                            TieuDeEn = $"{b.MaDinhDanh} · Manuscript decision approval required",
                            NoiDungVi = b.HasRevisionSubmission ? "Xem tờ trình bản sửa và ra quyết định." : "Xem hồ sơ phản biện để quyết định.",
                            NoiDungEn = b.HasRevisionSubmission ? "The editor submitted the revision dossier for a decision." : $"{b.TenTacGia ?? "Author"} · Review completed, awaiting final decision",
                            ThoiGian = b.NgayCapNhat,
                            LoaiThongBao = b.HasRevisionSubmission ? "RevisionProposal" : "PheDuyetQuyetDinh",
                            MaBaiBao = b.MaBaiBao,
                            IsActionRequired = true,
                            DaDoc = IsNotificationRead($"ACTION_DECISION_{b.MaBaiBao}")
                        });
                    }
                    else if (!isEIC && b.TrangThai == "Chờ phản hồi tác giả")
                    {
                        list.Add(new NotificationItem
                        {
                            Id = $"AWAIT_AUTHOR_{b.MaBaiBao}",
                            TieuDeVi = $"{b.MaDinhDanh} · Chờ tác giả chỉnh sửa",
                            TieuDeEn = $"{b.MaDinhDanh} · Awaiting author revision",
                            NoiDungVi = "Đang chờ tác giả nộp bản sửa.",
                            NoiDungEn = $"{b.TenTacGia ?? "Author"} · Waiting for author to submit revised manuscript",
                            ThoiGian = b.NgayCapNhat,
                            LoaiThongBao = "ChoPhanHoiTacGia",
                            MaBaiBao = b.MaBaiBao,
                            IsActionRequired = false,
                            DaDoc = IsNotificationRead($"AWAIT_AUTHOR_{b.MaBaiBao}")
                        });
                    }
                }

                JsonElement? releaseStatus=workflowStatus;
                if(releaseStatus.HasValue)AddRoleWorkNotifications(list,articles,releaseStatus.Value,isEIC,productionSummaries);
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && releaseStatus.HasValue&&releaseStatus.Value.TryGetProperty("publicationAmendmentVersion",out var amendmentVersion)&&amendmentVersion.GetInt32()>=1&&PublicationAmendmentService.CanOpen){
                 if(isEIC){var q=PublicationAmendmentService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){string key=$"AMENDMENT_{row.VersionId:N}_{row.Stage}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="PublicationAmendment",TieuDeVi=row.ArticleCode+" · Bài đã đăng cần xử lý",TieuDeEn=row.ArticleCode+" · Post-publication amendment",NoiDungVi=row.Stage=="Approved"?"Đã duyệt. Công bố thông báo.":"Xem đề nghị sửa thông tin hoặc thu hồi bài đã đăng.",NoiDungEn=row.Stage=="Approved"?"Approved. Publish the notice.":"Review the dossier and decide on correction or retraction.",ThoiGian = row.SubmittedUtc.UtcToVietnamTime(),IsActionRequired=true,DaDoc=IsNotificationRead(key)});}}
                 else{var q=PublicationAmendmentService.GetInbox();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){string key=$"AMENDMENT_{row.VersionId:N}_{row.Stage}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="PublicationAmendment",TieuDeVi=row.ArticleCode+" · Bài đã đăng cần xử lý",TieuDeEn=row.ArticleCode+" · Post-publication dossier",NoiDungVi=WorkStageCopy("Amendment",row.Stage,false),NoiDungEn=WorkStageCopy("Amendment",row.Stage,true),ThoiGian = row.UpdatedUtc.UtcToVietnamTime(),IsActionRequired=row.Stage is "Editing" or "Returned",DaDoc=IsNotificationRead(key)});}}
                }
                var resolutionCases = new HashSet<(int ArticleId, Guid CaseId)>();
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && releaseStatus.HasValue&&releaseStatus.Value.TryGetProperty("concernResolutionVersion",out var concernResolutionVersion)&&concernResolutionVersion.GetInt32()>=1&&ConcernResolutionService.CanOpen){
                 if(isEIC){var q=ConcernResolutionService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){string key=$"RESOLUTION_{row.VersionId:N}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="ConcernResolution",TieuDeVi=row.ArticleCode+" · Xử lý phản ánh",TieuDeEn=row.ArticleCode+" · Independent resolution",NoiDungVi="Xem phản ánh và quyết định cách xử lý.",NoiDungEn="An assigned dossier requires independent resolution.",ThoiGian = row.SubmittedUtc.UtcToVietnamTime(),IsActionRequired=true,DaDoc=IsNotificationRead(key)});}}
                 else{var q=ConcernResolutionService.GetInbox();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){resolutionCases.Add((row.ArticleId,row.CaseId));string key=$"RESOLUTION_{row.VersionId:N}_{row.Stage}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="ConcernResolution",TieuDeVi=row.ArticleCode+" · Xử lý phản ánh",TieuDeEn=row.ArticleCode+" · Resolution dossier",NoiDungVi=WorkStageCopy("Resolution",row.Stage,false),NoiDungEn=WorkStageCopy("Resolution",row.Stage,true),ThoiGian = row.UpdatedUtc.UtcToVietnamTime(),IsActionRequired=row.Stage is "Preparing" or "Editing" or "Returned" or "FollowUp",DaDoc=IsNotificationRead(key)});}}
                }
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && releaseStatus.HasValue&&releaseStatus.Value.TryGetProperty("concernIntakeVersion",out var cv)&&cv.GetInt32()>=1&&ConcernService.CanOpen){
                 if(isEIC){var q=ConcernService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){string key=$"CONCERN_{row.VersionId:N}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="ConcernIntake",TieuDeVi=row.ArticleCode+" · Kiểm tra phản ánh",TieuDeEn=row.ArticleCode+" · Independent triage",NoiDungVi="Xem phản ánh được giao và kiểm tra thông tin.",NoiDungEn="An assigned dossier requires independent triage.",ThoiGian = row.SubmittedUtc.UtcToVietnamTime(),IsActionRequired=true,DaDoc=IsNotificationRead(key)});}}
                 else{var q=ConcernService.GetInbox();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){if(row.Stage is "AwaitingIndependentResolution" or "Resolved" && resolutionCases.Contains((row.ArticleId,row.CaseId)))continue;string key=$"CONCERN_{row.VersionId:N}_{row.Stage}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="ConcernIntake",TieuDeVi=row.ArticleCode+" · Kiểm tra phản ánh",TieuDeEn=row.ArticleCode+" · Triage dossier",NoiDungVi=WorkStageCopy("Concern",row.Stage,false),NoiDungEn=WorkStageCopy("Concern",row.Stage,true),ThoiGian = row.UpdatedUtc.UtcToVietnamTime(),IsActionRequired=row.Stage is "Editing" or "Returned",DaDoc=IsNotificationRead(key)});}}
                }
                if(DesktopFeatureScope.ExtendedEditorialWorkflows && releaseStatus.HasValue&&releaseStatus.Value.TryGetProperty("withdrawalDossierVersion",out var wv)&&wv.GetInt32()>=1&&WithdrawalService.CanOpen){
                 if(isEIC){var q=WithdrawalService.GetQueue();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){string key=$"WITHDRAWAL_{row.VersionId:N}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="WithdrawalDossier",TieuDeVi=row.ArticleCode+" · Yêu cầu rút bài",TieuDeEn=row.ArticleCode+" · Withdrawal request",NoiDungVi="Xem bằng chứng và quyết định yêu cầu rút bài.",NoiDungEn="The editor submitted withdrawal evidence for your decision.",ThoiGian = row.SubmittedUtc.UtcToVietnamTime(),IsActionRequired=true,DaDoc=IsNotificationRead(key)});}}
                 else{var q=WithdrawalService.GetInbox();if(!q.Success)throw new InvalidOperationException(q.Error);foreach(var row in q.Items){string key=$"WITHDRAWAL_{row.RequestId:N}_{row.Stage}_{row.AtUtc.Ticks}";list.Add(new NotificationItem{Id=key,MaBaiBao=row.ArticleId,LoaiThongBao="WithdrawalDossier",TieuDeVi=row.ArticleCode+" · Yêu cầu rút bài",TieuDeEn=row.ArticleCode+" · Withdrawal request",NoiDungVi=WorkStageCopy("Withdrawal",row.Stage,false),NoiDungEn=WorkStageCopy("Withdrawal",row.Stage,true),ThoiGian = row.AtUtc.UtcToVietnamTime(),IsActionRequired=row.Stage is "Preparing" or "Editing" or "Returned",DaDoc=IsNotificationRead(key)});}}
                }
                bool releaseSupported=releaseStatus.HasValue&&releaseStatus.Value.TryGetProperty("issueReleaseVersion",out var rv)&&rv.GetInt32()>=1;
                if(releaseSupported)AddIssueReleaseNotifications(list,isEIC,currentUid);
                if(!releaseSupported)
                {
                // 1.1 Quét số tạp chí cần phê duyệt xuất bản (chỉ dành cho Tổng biên tập hoặc Admin)
                if (isEIC || currentRole == "Admin")
                {
                    try
                    {
                        var issues = SoTapChiService.GetAllSoTapChi();
                        if (!string.IsNullOrWhiteSpace(JournalApiClient.LastError))
                            throw new InvalidOperationException(JournalApiClient.LastError);
                        foreach (var issue in issues)
                        {
                            if (issue.TrangThai == "Sẵn sàng xuất bản" || issue.TrangThai == "Chờ xuất bản" || issue.TrangThai == "Chờ duyệt phát hành")
                            {
                                list.Add(new NotificationItem
                                {
                                    Id = $"ACTION_ISSUE_PUB_{issue.MaSoTapChi}",
                                    TieuDeVi = $"{issue.TenSo} · Cần phê duyệt phát hành số báo",
                                    TieuDeEn = $"{issue.TenSo} · Issue publication approval required",
                                    NoiDungVi = $"Tập {issue.Tap}, Số {issue.So} ({issue.Nam}) đã sẵn sàng · Cần Tổng biên tập duyệt phát hành",
                                    NoiDungEn = $"Vol {issue.Tap}, Issue {issue.So} ({issue.Nam}) ready · Awaiting Editor-in-Chief approval",
                                    ThoiGian = issue.NgayPhatHanh ?? DateTime.Now,
                                    LoaiThongBao = "PheDuyetXuatBanSo",
                                    MaBaiBao = 0,
                                    IsActionRequired = true,
                                    DaDoc = IsNotificationRead($"ACTION_ISSUE_PUB_{issue.MaSoTapChi}")
                                });
                            }
                        }
            }
                    catch (Exception ex) { scanError = ex.Message; }
                }

                }

                // 2. Quét các sự kiện phản biện từ chuyên gia trên Web
                const int REQUIRED_REVIEWERS = 2;
                var reviews = PhanBienService.GetAllPhanCong();
                if (!string.IsNullOrWhiteSpace(JournalApiClient.LastError))
                    throw new InvalidOperationException(JournalApiClient.LastError);
                var evaluations=new Dictionary<int,PhieuDanhGia>();
                foreach(var assignment in reviews.Where(HasSubmittedReview))
                {
                    // New servers return only the submitted evaluation's identity, date
                    // and recommendation here. The bell does not need its full comments.
                    var evaluation=assignment.MaPhieuDaNop is > 0 && assignment.NgayDanhGiaDaNop.HasValue
                        ? new PhieuDanhGia { MaPhieu=assignment.MaPhieuDaNop.Value, MaPhanCong=assignment.MaPhanCong,
                            KienNghi=assignment.KienNghi, NgayDanhGia=assignment.NgayDanhGiaDaNop.Value }
                        : PhanBienService.GetPhieuDanhGiaByPhanCong(assignment.MaPhanCong);
                    if(evaluation is {MaPhieu:>0}&&evaluation.MaPhanCong==assignment.MaPhanCong)evaluations[assignment.MaPhanCong]=evaluation;
                }
                var roundGroups = reviews.GroupBy(r => (r.MaBaiBao, r.SoVong)).ToDictionary(g => g.Key, g => g.ToList());

                bool isDeclined(PhanCongPhanBien x) =>
                    x.TrangThai == "Từ chối phản biện" ||
                    x.TrangThai == "Từ chối" ||
                    x.TrangThai == "Review Declined";

                bool isCancelled(PhanCongPhanBien x) =>
                    x.TrangThai == "Đã hủy" ||
                    x.TrangThai == "Cancelled";

                bool isActive(PhanCongPhanBien x) =>
                    !isDeclined(x) && !isCancelled(x) && (
                        x.TrangThai == "Đồng ý" ||
                        x.TrangThai == "Đồng ý phản biện" ||
                        x.TrangThai == "Đang phản biện" ||
                        x.TrangThai == "Đang đánh giá" ||
                        x.TrangThai == "Đã đánh giá"
                    );

                bool isQueue(PhanCongPhanBien x) =>
                    x.TrangThai == "Trong hàng đợi" ||
                    x.TrangThai == "In Queue";

                bool isPending(PhanCongPhanBien x) =>
                    x.TrangThai == "Chờ phản hồi" ||
                    x.TrangThai == "Pending";

                foreach (var kvp in roundGroups)
                {
                    var (artId, round) = kvp.Key;
                    var roundList = kvp.Value;

                    int maxRoundInReviews = reviews.Where(r => r.MaBaiBao == artId).Select(r => r.SoVong).DefaultIfEmpty(1).Max();
                    bool isPriorRound = round < maxRoundInReviews;

                    bool isArticleFinished = false;
                    if (articleMap.TryGetValue(artId, out var art))
                    {
                        if (art.TrangThai == "Đã xuất bản" || art.TrangThai == "Từ chối" || art.TrangThai == "Đã từ chối" ||
                            art.TrangThai == "Đã chấp nhận" || art.TrangThai == "Đã rút" || art.TrangThai == "Đã phát hành" ||
                            art.TrangThai is "Đang chế bản" or "Chờ phản hồi bản in" or "Sẵn sàng xuất bản")
                        {
                            isArticleFinished = true;
                        }
                    }

                    var activeReviewers = roundList.Where(isActive).ToList();
                    int activeCount = activeReviewers.Count;

                    var queuedReviewers = roundList.Where(isQueue).ToList();
                    int queuedCount = queuedReviewers.Count;

                    var pendingReviewers = roundList.Where(isPending).ToList();
                    int pendingCount = pendingReviewers.Count;

                    var declinedReviewers = roundList.Where(isDeclined).ToList();
                    int declinedCount = declinedReviewers.Count;

                    bool hasExplicitExhausted = roundList.Any(x =>
                        string.Equals(x.TrangThai, "HangDoiCanKiet", StringComparison.OrdinalIgnoreCase) ||
                        string.Equals(x.TrangThai, "Cạn kiệt hàng đợi", StringComparison.OrdinalIgnoreCase));

                    if(!isEIC&&!isPriorRound&&!isArticleFinished&&articleMap.ContainsKey(artId))AddReviewerWorkNotifications(list,artId,round,roundList);
                    var qState = ReviewQueueHelper.Evaluate(artId, round, roundList);

                    if(!isEIC&&!isPriorRound&&!isArticleFinished&&articleMap.ContainsKey(artId))
                        AddReviewStaffingNotification(list,artId,round,roundList,qState);

                    // 2. Ghi nhận các sự kiện từ chối riêng lẻ vào lịch sử hoạt động (chỉ gửi cho Biên tập viên tác nghiệp)
                    if (!isEIC)
                    {
                        foreach (var pc in declinedReviewers)
                        {
                            string viDesc;
                            string enDesc;
                            if (queuedCount > 0)
                            {
                                viDesc = $"{pc.TenPhanBien} từ chối. Còn {queuedCount} người dự phòng.";
                                enDesc = $"{pc.TenPhanBien} declined · {queuedCount} reserve reviewer(s) in queue";
                            }
                            else if (activeCount >= REQUIRED_REVIEWERS)
                            {
                                viDesc = $"{pc.TenPhanBien} từ chối. Đã đủ người tham gia.";
                                enDesc = $"{pc.TenPhanBien} declined review (Round {round} already has 2 participating reviewers)";
                            }
                            else
                            {
                                viDesc = $"{pc.TenPhanBien} từ chối. Hết người dự phòng.";
                                enDesc = $"{pc.TenPhanBien} declined review (No reserve reviewers left in queue)";
                            }

                            list.Add(new NotificationItem
                            {
                                Id = $"REJECT_REV_{pc.MaPhanCong}",
                                TieuDeVi = $"JST-{pc.MaBaiBao:D4} · Phản biện từ chối · Vòng {pc.SoVong}",
                                TieuDeEn = $"JST-{pc.MaBaiBao:D4} · Review invitation declined (Round {pc.SoVong})",
                                NoiDungVi = viDesc,
                                NoiDungEn = enDesc,
                                ThoiGian = DateTime.MinValue,
                                LoaiThongBao = "PhanBienTuChoi",
                                MaBaiBao = pc.MaBaiBao,
                                MaPhanCong = pc.MaPhanCong,
                                IsActionRequired = false,
                                DaDoc = IsNotificationRead($"REJECT_REV_{pc.MaPhanCong}")
                            });
                        }
                    }

                    // 3. Ghi nhận các đánh giá đã hoàn thành (chỉ gửi cho Biên tập viên tác nghiệp)
                    if (!isEIC)
                    {
                        foreach (var pc in roundList.Where(x => evaluations.ContainsKey(x.MaPhanCong)
                                                            && x.TrangThai != "Trong hàng đợi" && x.TrangThai != "In Queue" && x.TrangThai != "Đã hủy"))
                        {
                            var evaluation=evaluations[pc.MaPhanCong];
                            string recommendation=evaluation.KienNghi??"";
                            string loaiTb=recommendation.Contains("Từ chối")?"PhanBienTuChoiDang":recommendation.Contains("Chỉnh sửa")?"KienNghiChinhSua":"DanhGiaMoi";
                            list.Add(new NotificationItem
                            {
                                Id = $"EVAL_REV_{pc.MaPhanCong}",
                                TieuDeVi = $"JST-{pc.MaBaiBao:D4} · Có phiếu phản biện · Vòng {pc.SoVong}",
                                TieuDeEn = $"JST-{pc.MaBaiBao:D4} · Review evaluation received (Round {pc.SoVong})",
                                NoiDungVi = $"{pc.TenPhanBien} đã nộp phiếu. Xem kết quả đánh giá.",
                                NoiDungEn = $"{pc.TenPhanBien} submitted a review. Check the evaluation.",
                                ThoiGian = evaluation.NgayDanhGia,
                                LoaiThongBao = loaiTb,
                                MaBaiBao = pc.MaBaiBao,
                                MaPhanCong = pc.MaPhanCong,
                                IsActionRequired = false,
                                DaDoc = IsNotificationRead($"EVAL_REV_{pc.MaPhanCong}")
                            });
                        }
                    }

                    // 4. Phát hiện bất đồng ý kiến đánh giá trong vòng này
                    var evaluatedList = roundList
                        .Where(r => evaluations.ContainsKey(r.MaPhanCong)
                                    && r.TrangThai != "Từ chối phản biện" && r.TrangThai != "Đã hủy"
                                    && r.TrangThai != "Trong hàng đợi" && r.TrangThai != "In Queue")
                        .ToList();

                    var independentReports = evaluatedList.GroupBy(r => r.MaNguoiDung).Select(g => g.First()).ToArray();
                    if (!isEIC && !isPriorRound && !isArticleFinished && independentReports.Length >= REQUIRED_REVIEWERS)
                    {
                        string key = $"REVIEW_READY_{artId}_R{round}_" + string.Join("_", independentReports.Select(r => evaluations[r.MaPhanCong].MaPhieu).Order());
                        list.Add(new NotificationItem { Id = key, MaBaiBao = artId, SoVong = round,
                            LoaiThongBao = "ReviewProgress", IsActionRequired = true,
                            TieuDeVi = $"JST-{artId:D4} · Đã đủ phiếu phản biện",
                            TieuDeEn = $"JST-{artId:D4} · Review reports are ready",
                            NoiDungVi = "Đã có đủ phiếu của các chuyên gia độc lập. Mở hồ sơ để đối chiếu kết quả và lập tờ trình.",
                            NoiDungEn = "Reports from independent reviewers are available. Compare the results and prepare the editorial proposal.",
                            ThoiGian = independentReports.Max(r => evaluations[r.MaPhanCong].NgayDanhGia), DaDoc = IsNotificationRead(key) });
                    }

                    int activeOrCompletedCount = roundList.Count(x =>
                        x.TrangThai != "Từ chối phản biện" &&
                        x.TrangThai != "Đã hủy" &&
                        x.TrangThai != "Trong hàng đợi" &&
                        x.TrangThai != "In Queue");

                    bool hasPb3 = activeOrCompletedCount >= 3;

                    if (isEIC && evaluatedList.Count >= 2 && !hasPb3 && !isPriorRound && !isArticleFinished)
                    {
                        bool hasAccept = evaluatedList.Any(r => (!string.IsNullOrWhiteSpace(evaluations[r.MaPhanCong].KienNghi) && evaluations[r.MaPhanCong].KienNghi!.Contains("Chấp nhận")));
                        bool hasReject = evaluatedList.Any(r => (!string.IsNullOrWhiteSpace(evaluations[r.MaPhanCong].KienNghi) && evaluations[r.MaPhanCong].KienNghi!.Contains("Từ chối")));
                        if (hasAccept && hasReject)
                        {
                            list.Add(new NotificationItem
                            {
                                Id = $"ACTION_CONFLICT_ART_{artId}_R{round}",
                                TieuDeVi = $"JST-{artId:D4} · Nhận xét phản biện trái chiều (Vòng {round})",
                                TieuDeEn = $"JST-{artId:D4} · Conflicting review opinions (Round {round})",
                                NoiDungVi = "Xem các nhận xét khác nhau và phương án xử lý.",
                                NoiDungEn = "View the conflicting reviews and the supplemental review proposal status.",
                                ThoiGian = evaluatedList.Max(r=>evaluations[r.MaPhanCong].NgayDanhGia),
                                LoaiThongBao = "BatDongYKien",
                                MaBaiBao = artId,
                                IsActionRequired = true,
                                DaDoc = IsNotificationRead($"ACTION_CONFLICT_ART_{artId}_R{round}")
                            });
                        }
                    }
                }
                if (!isEIC) AddServerEditorialNotifications(list);
            }
            catch (Exception ex)
            {
                lock(_syncLock)
                {
                if (!pin.IsCurrent || scan != Interlocked.Read(ref _scanVersion)) { scanError = "Thông tin đăng nhập hoặc nội dung thông báo đã thay đổi. Thử tải lại."; return new(); }
                scanError = ex.Message;
                _cachedScanError = scanError;
                // Nếu gặp lỗi mạng mà đã có snapshot hợp lệ trước đó (kể cả snapshot rỗng hợp lệ), bảo toàn dữ liệu tránh lỗi sai lệch
                if (_hasValidSnapshot && _lastGoodSnapshot != null)
                {
                    _cachedNotifications = _lastGoodSnapshot;
                    return _cachedNotifications;
                }
                if (_cachedNotifications != null)
                {
                    return _cachedNotifications;
                }
                return new List<NotificationItem>();
                }
            }

            lock (_syncLock)
            {
            if (!pin.IsCurrent || currentRole != AuthService.ActiveRoleMode || scan != Interlocked.Read(ref _scanVersion)) { scanError = "Thông tin đăng nhập hoặc nội dung thông báo đã thay đổi. Thử tải lại."; return new(); }
            _cachedPin = pin;
            bool recovering = _cachedScanError != null;
            _cachedScanError = null;
            _lastFullScanTime = DateTime.UtcNow;

            // Chưa xem trước, đã xem sau; trong mỗi nhóm, thông báo mới nhất ở đầu.
            foreach (var item in list) item.DaDoc |= IsNotificationRead(item.Id);
            var next = OrderForDisplay(list);
            bool changed = recovering || !_hasValidSnapshot || _lastGoodSnapshot == null
                || next.Count != _lastGoodSnapshot.Count
                || next.Zip(_lastGoodSnapshot).Any(pair => pair.First.DaDoc != pair.Second.DaDoc
                    || !SameNotificationContent(pair.First, pair.Second));
            _cachedNotifications = next;

            _lastGoodSnapshot = _cachedNotifications;
            _hasValidSnapshot = true;
            if (changed) Interlocked.Increment(ref _snapshotPublication);

            return _cachedNotifications;
            }
        }

        public static List<NotificationItem> GetUnreadNotifications(bool forceRefresh = true)
        {
            return GetAllNotifications(forceRefresh)
                .Where(n => !n.DaDoc)
                .ToList();
        }

        public static int GetUnreadCount(bool forceRefresh = true)
        {
            return GetUnreadNotifications(forceRefresh).Count;
        }

        public static void MarkAsRead(string notificationId)
        {
            var found = _cachedNotifications?.Where(x => x.Id == notificationId).ToArray() ?? [];
            if (found.Length == 1) TryMarkSnapshotRead(new NguoiDungService.SelfProfilePin(), found, out _);
        }

        public static void MarkAllAsRead()
        {
            var unread = _cachedNotifications?.Where(n => !n.DaDoc).ToArray() ?? [];
            TryMarkSnapshotRead(new NguoiDungService.SelfProfilePin(), unread, out _);
        }

        private static bool SameNotificationContent(NotificationItem a,NotificationItem b)=>
            a.Id==b.Id&&a.LoaiThongBao==b.LoaiThongBao&&a.MaBaiBao==b.MaBaiBao&&a.MaSoTapChi==b.MaSoTapChi
            &&a.MaPhanCong==b.MaPhanCong&&a.SoVong==b.SoVong&&a.ThoiGian==b.ThoiGian
            &&a.TieuDeVi==b.TieuDeVi&&a.TieuDeEn==b.TieuDeEn&&a.NoiDungVi==b.NoiDungVi&&a.NoiDungEn==b.NoiDungEn
            &&a.IsActionRequired==b.IsActionRequired&&a.IsResolved==b.IsResolved;
        private static bool MatchesCurrentNotification(NotificationItem item)
        {
            var current=_cachedNotifications?.Where(n=>n.Id==item.Id).ToArray();
            return current is {Length:1}&&SameNotificationContent(item,current[0]);
        }

        internal static bool TryMarkSnapshotRead(NguoiDungService.SelfProfilePin pin, IReadOnlyList<NotificationItem> items, out string? error)
        {
            error = null;
            lock (_syncLock)
            {
                if (!pin.IsCurrent || _cachedPin?.IsCurrent != true || _cachedUserId != pin.Id || _cachedRoleMode != AuthService.ActiveRoleMode
                    || _cachedSession != JournalApiClient.CurrentSessionGeneration || _cachedNotifications == null || _cachedScanError != null || items.Count == 0
                    || items.Any(item => string.IsNullOrWhiteSpace(item.Id) || !MatchesCurrentNotification(item))
                    || items.Select(item => item.Id).Distinct().Count() != items.Count)
                { error = "Nguồn thông báo đã thay đổi. Tải lại trước khi đánh dấu đã đọc."; return false; }
                var added = items.Where(item => !IsNotificationRead(item.Id)).Select(item => item.Id).ToArray();
                foreach (var id in added) _readIds.Add(id);
                if (!SaveReadIds(pin.Id))
                {
                    foreach (var id in added) _readIds.Remove(id);
                    error = "Chưa lưu được trạng thái đã đọc trên máy này."; return false;
                }
                foreach (var item in items)
                {
                    item.DaDoc = true;
                    foreach(var current in _cachedNotifications.Where(n=>n.Id==item.Id))current.DaDoc=true;
                }
            }
            OnNotificationsChanged?.Invoke(); return true;
        }

        public static void TriggerRefresh()
        {
            InvalidateCache();
            OnNotificationsChanged?.Invoke();
        }
    }
}
