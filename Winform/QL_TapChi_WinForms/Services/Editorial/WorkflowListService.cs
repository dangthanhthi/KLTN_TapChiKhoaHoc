using System.Text.Json;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class WorkflowListService
{
    private sealed record Entry(DateTime At, object Value);
    private sealed record ConcernRow(int Article, Guid Case, string Stage, DateTime At, bool Resolution);
    private sealed record AmendmentRow(int Article, string Stage);
    private sealed record Common(bool WithdrawalKnown, HashSet<int> WithdrawalArticles,
        bool ConcernsKnown, IReadOnlyList<ConcernRow> Concerns, bool AmendmentKnown,
        IReadOnlyList<AmendmentRow> Amendments);
    private sealed record InboxRow(Guid Id, int? ArticleId);
    private sealed record InboxPage(IReadOnlyList<InboxRow> Items, int Total, int Page, int PageSize);
    private static readonly SemaphoreSlim Gate = new(1, 1);
    private static readonly Dictionary<string, Entry> Cache = new();
    private static long _roles;
    private static readonly TimeSpan Lifetime = TimeSpan.FromSeconds(45);

    static WorkflowListService()
    {
        AuthService.OnRoleModeChanged += () => Interlocked.Increment(ref _roles);
        JournalApiClient.OnSessionExpired += () => Interlocked.Increment(ref _roles);
    }

    private static string Scope => JournalApiClient.CurrentSessionGeneration + "|" + AuthService.CurrentUser?.MaNguoiDung
        + "|" + AuthService.CurrentWorkRole + "|" + Interlocked.Read(ref _roles) + "|" + JournalApiClient.CurrentDataRevision;

    public static bool IsCurrent(WorkflowListState? state) => state != null && AuthService.IsLoggedIn
        && state.Session == JournalApiClient.CurrentSessionGeneration && state.Actor == AuthService.CurrentUser?.MaNguoiDung
        && state.Role == AuthService.CurrentWorkRole.ToString() && state.RoleEpoch == Interlocked.Read(ref _roles)
        && state.DataRevision == JournalApiClient.CurrentDataRevision && DateTime.UtcNow - state.ReadUtc < TimeSpan.FromSeconds(75);

    // A successful unchanged refresh must renew the states already referenced by grid rows.
    public static void RenewVerification(WorkflowListState? displayed, WorkflowListState? fresh)
    {
        if (displayed == null || !IsCurrent(fresh) || displayed.Signature != fresh!.Signature
            || displayed.Session != fresh.Session || displayed.Actor != fresh.Actor
            || displayed.Role != fresh.Role || displayed.RoleEpoch != fresh.RoleEpoch) return;
        displayed.DataRevision = fresh.DataRevision;
        displayed.ReadUtc = fresh.ReadUtc;
    }

    public static void EnrichArticles(IEnumerable<BaiBao> source)
    {
        var articles = source.Where(a => a.MaBaiBao > 0).DistinctBy(a => a.MaBaiBao).ToArray();
        if (articles.Length == 0 || !AuthService.IsLoggedIn || AuthService.CurrentWorkRole is not (JournalWorkRole.Editor or JournalWorkRole.EditorInChief)) return;
        Gate.Wait();
        string enteredScope = Scope;
        try
        {
            if (!AuthService.IsLoggedIn || AuthService.CurrentWorkRole is not (JournalWorkRole.Editor or JournalWorkRole.EditorInChief)) return;
            string scope = Scope;
            bool Current() => scope == Scope && AuthService.IsLoggedIn;
            var pending = articles.Where(a => !TryCached<WorkflowListState>(ArticleKey(scope, a), out _)).ToArray();
            if (pending.Length > 0)
            {
                var status = JournalApiClient.Get("/api/workflows/status");
                if (!Current()) return;
                if (status == null)
                {
                    foreach (var a in pending) a.WorkflowState = Stamp(new([WorkflowListCase.Unverified], Detail: "Chưa đọc được trạng thái xử lý."));
                    return;
                }
                using var batch = new JournalApiClient.ReadBatch(status.Value, Current);
                string role = AuthService.CurrentWorkRole == JournalWorkRole.Editor ? "Editor" : "EIC";
                var common = CommonData(scope, status.Value, role);
                Dictionary<int, ProofProductionListSummary>? proofSummaries = null;
                if (status.Value.TryGetProperty("proofProductionSummaryVersion", out var summaryVersion)
                    && summaryVersion.TryGetInt32(out int supported) && supported >= 1)
                {
                    proofSummaries = new();
                    foreach (var ids in pending.Where(Production).Select(a => a.MaBaiBao).Chunk(200))
                    {
                        if (!Current()) return;
                        var summaries = JournalApiClient.Read<List<ProofProductionListSummary>>(
                            $"/api/workflows/proof-production-summaries?workRole={role}&ids={string.Join(',', ids)}");
                        if (summaries == null || !Current()) continue;
                        var wanted = ids.ToHashSet();
                        if (summaries.Count != wanted.Count || summaries.Select(s => s.ArticleId).Distinct().Count() != wanted.Count
                            || summaries.Any(s => !wanted.Contains(s.ArticleId))) continue;
                        foreach (var summary in summaries) proofSummaries[summary.ArticleId] = summary;
                    }
                }
                var paths = new List<string>();
                foreach (var a in pending)
                {
                    if (common.WithdrawalArticles.Contains(a.MaBaiBao) && !Published(a)) paths.Add(Path(a, "withdrawal-dossier", role));
                    if (proofSummaries == null && Production(a) && Supports(status.Value, "proofProductionVersion")) paths.Add(Path(a, "proof-production", role));
                    if (a.HasRevisionSubmission && Revision(a) && Supports(status.Value, "revisionDecisionVersion")) paths.Add(Path(a, "revision-decision", role));
                    if (a.HasInitialReviewWorkflow && Review(a) && Supports(status.Value, "initialReviewDecisionVersion"))
                    {
                        paths.Add(Path(a, "initial-review-decision", role));
                        if (Supports(status.Value, "supplementalReviewVersion")) paths.Add(Path(a, "supplemental-review", role));
                    }
                    if (Published(a) && Supports(status.Value, "publicationAmendmentVersion")) paths.Add(Path(a, "publication-amendment", role));
                }
                batch.Prefetch(paths);
                foreach (var a in pending)
                {
                    if (!Current()) return;
                    var state = ReadArticle(a, common, status.Value, role, batch, proofSummaries);
                    if (!Current()) return;
                    state = Stamp(state);
                    a.WorkflowState = state;
                    Cache[ArticleKey(scope, a)] = new(DateTime.UtcNow, state);
                }
            }
            if (!Current()) return;
            foreach (var a in articles)
                if (TryCached<WorkflowListState>(ArticleKey(scope, a), out var value)) a.WorkflowState = value;
            if (Cache.Count > 2000)
                foreach (var key in Cache.Where(p => !p.Key.StartsWith(scope + "|", StringComparison.Ordinal)
                    || DateTime.UtcNow - p.Value.At >= Lifetime).Select(p => p.Key).ToArray()) Cache.Remove(key);
        }
        catch (Exception)
        {
            if (enteredScope != Scope) return;
            foreach (var a in articles)
                a.WorkflowState = Stamp(new([WorkflowListCase.Unverified], Detail: "Chưa tải được việc cần xử lý. Mở lại danh sách để cập nhật."));
        }
        finally { Gate.Release(); }
    }

    public static void EnrichIssues(IEnumerable<SoTapChi> source)
    {
        if (!AuthService.IsLoggedIn || AuthService.CurrentWorkRole is not (JournalWorkRole.Editor or JournalWorkRole.EditorInChief)) return;
        Gate.Wait();
        try
        {
            if (!AuthService.IsLoggedIn || AuthService.CurrentWorkRole is not (JournalWorkRole.Editor or JournalWorkRole.EditorInChief)) return;
            string scope = Scope;
            var issues = source.ToArray();
            var status = JournalApiClient.Get("/api/workflows/status");
            if (scope != Scope) return;
            if (status == null)
            {
                foreach (var issue in issues) issue.WorkflowState = new([WorkflowListCase.Unverified], 0, null, "Chưa tải được việc cần xử lý của số.");
                return;
            }
            string role = AuthService.CurrentWorkRole == JournalWorkRole.Editor ? "Editor" : "EIC";
            using var batch = new JournalApiClient.ReadBatch(status.Value, () => scope == Scope && AuthService.IsLoggedIn);
            var pending = issues.Where(i => IssueWorkflowPolicy.GetStage(i.TrangThai) != IssueWorkflowStage.Published
                && !TryCached<IssueListState>(scope + "|issue|" + i.MaSoTapChi + "|" + i.TrangThai, out _)).ToArray();
            batch.Prefetch(pending.SelectMany(i => new[] { $"/api/workflows/issue/{i.MaSoTapChi}/release?workRole={role}",
                $"/api/workflows/issue/{i.MaSoTapChi}/preparation?workRole={role}&selectedOnly=true" }));
            foreach (var issue in issues)
            {
                string key = scope + "|issue|" + issue.MaSoTapChi + "|" + issue.TrangThai;
                if (TryCached<IssueListState>(key, out var cached)) { issue.WorkflowState = cached; continue; }
                if (IssueWorkflowPolicy.GetStage(issue.TrangThai) == IssueWorkflowStage.Published) continue;
                var read = IssueReleaseService.Read(issue.MaSoTapChi);
                if (scope != Scope) return;
                var value = read.Success && read.Snapshot?.Access.CanView == true
                    ? WorkflowListProjection.Issue(read.Snapshot)
                    : new IssueListState([WorkflowListCase.Unverified], 0, null, read.Error ?? "Chưa đọc được hồ sơ số.");
                issue.WorkflowState = value;
                Cache[key] = new(DateTime.UtcNow, value);
                var preparation = IssuePreparationService.Read(issue.MaSoTapChi, selectedOnly: true);
                if (scope != Scope) return;
                if (preparation.Success && preparation.Snapshot?.Access.CanView == true)
                    Cache[scope + "|preparation|" + issue.MaSoTapChi] = new(DateTime.UtcNow, preparation.Snapshot);
            }
        }
        finally { Gate.Release(); }
    }

    public static void EnrichIssueArticles(IEnumerable<BaiBao> articles)
    {
        Gate.Wait();
        try
        {
            string scope = Scope;
            foreach (var article in articles.Where(a => a.MaSoTapChi.HasValue))
            {
                if (!TryCached<IssuePreparationSnapshot>(scope + "|preparation|" + article.MaSoTapChi, out var snapshot)) continue;
                var candidate = snapshot!.Candidates.FirstOrDefault(a => a.ArticleId == article.MaBaiBao);
                if (candidate == null) continue;
                var state = article.WorkflowState ?? Stamp(new([]));
                var cases = state.Cases.ToList();
                if (candidate.DoiState == "Pending") cases.Add(WorkflowListCase.DoiPending);
                if (candidate.DoiState == "Failed") cases.Add(WorkflowListCase.DoiFailed);
                var findings = snapshot.Findings.Where(f => f.ArticleId == article.MaBaiBao).ToArray();
                if (findings.Any(f => f.Code is "MissingPages" or "InvalidPages" or "PageSequence")) cases.Add(WorkflowListCase.PagesNeedChecking);
                article.WorkflowState = state with { Cases = cases.Distinct().ToArray(), Detail = string.Join(Environment.NewLine,
                    new[] { state.Detail }.Concat(findings.Select(f => f.Message)).Where(t => !string.IsNullOrEmpty(t))) };
            }
        }
        finally { Gate.Release(); }
    }

    private static string Path(BaiBao a, string kind, string role) => $"/api/workflows/article/{a.MaBaiBao}/{kind}?workRole={role}";
    private static string ArticleKey(string scope, BaiBao a) => scope + "|article|" + a.MaBaiBao + "|" + a.TrangThai + "|"
        + a.NgayCapNhat.Ticks + "|" + a.HasRevisionSubmission + "|" + a.HasInitialReviewWorkflow;
    private static bool Published(BaiBao a) => a.TrangThai is "Đã xuất bản" or "Đã phát hành";
    private static bool Production(BaiBao a) => WorkspacePolicy.GetArticleStatuses(WorkspaceSection.Copyediting).Contains(a.TrangThai);
    private static bool Revision(BaiBao a) => WorkspacePolicy.GetArticleStatuses(WorkspaceSection.Revisions).Contains(a.TrangThai);
    private static bool Review(BaiBao a) => a.TrangThai is "Chờ phản biện" or "Đang phản biện" or "Chờ quyết định";
    private static bool Supports(JsonElement status, string key) => DesktopFeatureScope.IncludesCapability(key) && status.TryGetProperty(key, out var v) && v.TryGetInt32(out int n) && n >= 1;
    private static bool TryCached<T>(string key, out T? value) where T : class
    {
        if (Cache.TryGetValue(key, out var entry) && DateTime.UtcNow - entry.At < Lifetime && entry.Value is T typed)
        { value = typed; return true; }
        value = null; return false;
    }
    private static WorkflowListState Stamp(WorkflowListState state) => state with
    {
        Session = JournalApiClient.CurrentSessionGeneration, Actor = AuthService.CurrentUser?.MaNguoiDung,
        Role = AuthService.CurrentWorkRole.ToString(), RoleEpoch = Interlocked.Read(ref _roles),
        DataRevision = JournalApiClient.CurrentDataRevision, ReadUtc = DateTime.UtcNow
    };

    private static Common CommonData(string scope, JsonElement status, string role)
    {
        if (!DesktopFeatureScope.ExtendedEditorialWorkflows) return new(false, [], false, [], false, []);
        string key = scope + "|common";
        if (TryCached<Common>(key, out var cached)) return cached!;
        var withdrawals = new HashSet<int>();
        bool withdrawalKnown = Supports(status, "withdrawalDossierVersion");
        if (withdrawalKnown)
        {
            var seen = new HashSet<Guid>();
            for (int page = 1; ; page++)
            {
                var data = JournalApiClient.Read<InboxPage>($"/api/workflows/inbox/page?kind=Withdrawal&state=Pending&page={page}&pageSize=100");
                if (data == null || data.Items == null || data.Page != page || data.PageSize != 100 || data.Total < 0 || page > 100)
                { withdrawalKnown = false; break; }
                foreach (var row in data.Items)
                {
                    if (!seen.Add(row.Id) || row.Id == Guid.Empty) { withdrawalKnown = false; break; }
                    if (row.ArticleId is > 0) withdrawals.Add(row.ArticleId.Value);
                }
                if (!withdrawalKnown || page * 100 >= data.Total)
                { withdrawalKnown &= seen.Count == data.Total; break; }
            }
        }
        var concerns = new List<ConcernRow>();
        bool concernsKnown = Supports(status, "concernIntakeVersion") && Supports(status, "concernResolutionVersion");
        if (concernsKnown)
        {
            if (role == "Editor")
            {
                var intake = ConcernService.GetInbox(); var resolution = ConcernResolutionService.GetInbox();
                concernsKnown = intake.Success && resolution.Success;
                if (intake.Success) concerns.AddRange(intake.Items.Select(r => new ConcernRow(r.ArticleId, r.CaseId, r.Stage, r.UpdatedUtc, false)));
                if (resolution.Success) concerns.AddRange(resolution.Items.Select(r => new ConcernRow(r.ArticleId, r.CaseId, r.Stage, r.UpdatedUtc, true)));
            }
            else
            {
                var intake = ConcernService.GetQueue(); var resolution = ConcernResolutionService.GetQueue();
                concernsKnown = intake.Success && resolution.Success;
                if (intake.Success) concerns.AddRange(intake.Items.Select(r => new ConcernRow(r.ArticleId, r.CaseId, r.Stage, r.SubmittedUtc, false)));
                if (resolution.Success) concerns.AddRange(resolution.Items.Select(r => new ConcernRow(r.ArticleId, r.CaseId, "PendingAuthority", r.SubmittedUtc, true)));
            }
        }
        var amendments = new List<AmendmentRow>();
        bool amendmentKnown = Supports(status, "publicationAmendmentVersion");
        if (amendmentKnown)
        {
            if (role == "Editor")
            {
                var inbox = PublicationAmendmentService.GetInbox(); amendmentKnown = inbox.Success;
                if (inbox.Success) amendments.AddRange(inbox.Items.Select(r => new AmendmentRow(r.ArticleId, r.Stage)));
            }
            else
            {
                var queue = PublicationAmendmentService.GetQueue(); amendmentKnown = queue.Success;
                if (queue.Success) amendments.AddRange(queue.Items.Select(r => new AmendmentRow(r.ArticleId, r.Stage)));
            }
        }
        var result = new Common(withdrawalKnown, withdrawals, concernsKnown, concerns, amendmentKnown, amendments);
        if (withdrawalKnown && concernsKnown && amendmentKnown) Cache[key] = new(DateTime.UtcNow, result);
        return result;
    }

    private static WorkflowListState ReadArticle(BaiBao a, Common common, JsonElement status, string role, JournalApiClient.ReadBatch batch,
        IReadOnlyDictionary<int, ProofProductionListSummary>? proofSummaries = null)
    {
        var cases = new List<WorkflowListCase>(); var details = new List<string>();
        bool hasWithdrawal = false;
        if (!Published(a) && common.WithdrawalArticles.Contains(a.MaBaiBao))
        {
            var read = WithdrawalService.Read(a.MaBaiBao);
            if (read.Success && read.Snapshot?.Access.CanView == true)
            {
                var s = read.Snapshot;
                hasWithdrawal = s.Requests.Any(r => r.State == "Pending");
                if (hasWithdrawal) cases.Add(s.Stage switch
                {
                    "PendingEic" => WorkflowListCase.WithdrawalPending,
                    "Returned" => WorkflowListCase.WithdrawalReturned,
                    _ => WorkflowListCase.WithdrawalCheck
                });
            }
            else cases.Add(WorkflowListCase.Unverified);
        }
        var open = common.Concerns.Where(c => c.Article == a.MaBaiBao).GroupBy(c => c.Case)
            .Select(g => g.OrderByDescending(c => c.At).ThenByDescending(c => c.Resolution).First())
            .Where(c => c.Stage is not ("Resolved" or "Closed" or "Rejected" or "Published")).ToArray();
        bool hasResolution = open.Any(c => c.Resolution || c.Stage == "AwaitingIndependentResolution");
        if (open.Length > 0)
        {
            var current = open.OrderByDescending(c => c.Resolution).ThenByDescending(c => c.At).First();
            cases.Add(current.Stage switch
            {
                "PendingAuthority" => current.Resolution ? WorkflowListCase.ConcernDecision : WorkflowListCase.ConcernPending,
                "FollowUp" => WorkflowListCase.ConcernFollowUp,
                _ => hasResolution ? WorkflowListCase.ConcernResolve : WorkflowListCase.ConcernCheck
            });
        }
        if (DesktopFeatureScope.ExtendedEditorialWorkflows && (!common.WithdrawalKnown || !common.ConcernsKnown)) cases.Add(WorkflowListCase.Unverified);
        if (Production(a) && Supports(status, "proofProductionVersion"))
        {
            if (proofSummaries != null)
            {
                if (proofSummaries.TryGetValue(a.MaBaiBao, out var summary) && summary.CanView)
                {
                    cases.AddRange(WorkflowListProjection.Proof(summary.Stage, summary.BasisCurrent, summary.ProofCurrent));
                    if (summary.BlockReason is {} reason) details.Add(reason);
                }
                else cases.Add(WorkflowListCase.Unverified);
            }
            else
            {
            var read = ProofProductionService.Read(a.MaBaiBao);
            if (read.Success && read.Snapshot?.Access.CanView == true)
            { cases.AddRange(WorkflowListProjection.Proof(read.Snapshot)); if (read.Snapshot.Access.BlockReason is {} reason) details.Add(reason); }
            else cases.Add(WorkflowListCase.Unverified);
            }
        }
        if (a.HasRevisionSubmission && Revision(a) && Supports(status, "revisionDecisionVersion"))
        {
            var read = RevisionDecisionService.Read(a.MaBaiBao);
            if (read.Success && read.Snapshot?.Access.CanView == true)
            {
                var s = read.Snapshot; RereviewPackageSnapshot? package = null; RereviewAssignmentSnapshot? roster = null;
                if (s.RereviewRequired)
                {
                    batch.Prefetch([Path(a, "rereview-package", role), Path(a, "rereview-assignment", role)]);
                    var p = RereviewPackageService.Read(a.MaBaiBao); var r = RereviewAssignmentService.Read(a.MaBaiBao);
                    if (p.Success) package = p.Snapshot; if (r.Success) roster = r.Snapshot;
                }
                cases.AddRange(WorkflowListProjection.Revision(s, package, roster));
                if (s.Intake.MissingItems.Count > 0) details.AddRange(s.Intake.MissingItems);
            }
            else cases.Add(WorkflowListCase.Unverified);
        }
        if (a.HasInitialReviewWorkflow && Review(a) && Supports(status, "initialReviewDecisionVersion"))
        {
            var read = InitialReviewDecisionService.Read(a.MaBaiBao);
            if (read.Success && read.Snapshot?.Access.CanView == true)
            {
                SupplementalReviewSnapshot? supplemental = null;
                if (Supports(status, "supplementalReviewVersion"))
                { var extra = SupplementalReviewService.Read(a.MaBaiBao); if (extra.Success) supplemental = extra.Snapshot; }
                cases.AddRange(WorkflowListProjection.Initial(read.Snapshot, supplemental));
            }
            else cases.Add(WorkflowListCase.Unverified);
        }
        if (Published(a) && Supports(status, "publicationAmendmentVersion"))
        {
            var read = PublicationAmendmentService.Read(a.MaBaiBao);
            if (read.Success && read.Snapshot?.Access.CanView == true)
            {
                var s = read.Snapshot;
                foreach (var v in s.History.Where(v => v.State == "Published" && v.PublishedUtc != null))
                    cases.Add(v.Kind == "Retraction" ? WorkflowListCase.Retracted : WorkflowListCase.Corrected);
                var stage = s.Stage;
                var next = stage switch
                {
                    "Editing" => WorkflowListCase.AmendmentDraft,
                    "PendingAuthority" => WorkflowListCase.AmendmentPending,
                    "Returned" => WorkflowListCase.AmendmentReturned,
                    "Approved" => WorkflowListCase.AmendmentApproved,
                    _ => (WorkflowListCase?)null
                };
                if (next.HasValue) cases.Add(next.Value);
            }
            else cases.Add(WorkflowListCase.Unverified);
        }
        return new(cases.Distinct().ToArray(), common.WithdrawalKnown, hasWithdrawal, common.ConcernsKnown,
            open.Length > 0, hasResolution, common.ConcernsKnown && role == "Editor" ? open.Length : null,
            string.Join(Environment.NewLine, details));
    }
}
