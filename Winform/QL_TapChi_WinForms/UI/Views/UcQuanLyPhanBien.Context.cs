using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _reviewContextConfigured, _reviewContextLoading;
    private int _reviewContextVersion;
    private (int Article, int? Assignment, int? Round)? _reviewContextKey;
    private ReviewWorkspaceSnapshot? _reviewContextSource;
    private CancellationTokenSource? _reviewContextCts;
    private Task _reviewContextTask = Task.CompletedTask;
    private InitialReviewDecisionSnapshot? _reviewInitialContext;
    private SupplementalReviewSnapshot? _reviewSupplementalContext;
    private ReviewMonitoringSnapshot? _reviewMonitoringContext;
    private ReviewReservesService.Source? _reviewReservesContext;
    private PhieuDanhGia? _reviewEvaluation;
    private bool _reviewCanCompare;
    private string? _reviewContextError;
    private Label? _reviewContextNotice;

    private (int Article, int? Assignment, int? Round)? SelectedReviewContextKey()
    {
        if (!UsableReviewSource || string.IsNullOrWhiteSpace(JournalApiClient.Token)) return null;
        if (_viewMode == ReviewViewMode.ByArticle && dgvArticles.CurrentRow is { Selected: true, Tag: ReviewWorkspaceArticle a })
            return (a.ArticleId, null, null);
        if (_viewMode == ReviewViewMode.ReviewerDetail && dgvReviews.CurrentRow is { Selected: true, Tag: PhanCongPhanBien p })
            return (p.MaBaiBao, p.MaPhanCong, p.SoVong);
        return null;
    }

    private void ResetReviewActionContext()
    {
        _reviewContextVersion++;
        var previous = _reviewContextCts; _reviewContextCts = null;
        previous?.Cancel(); previous?.Dispose();
        _reviewContextKey = null; _reviewContextSource = null;
        _reviewInitialContext = null; _reviewSupplementalContext = null; _reviewEvaluation = null;
        _reviewMonitoringContext = null; _reviewReservesContext = null;
        _reviewCanCompare = false; _reviewContextLoading = false; _reviewContextError = null;
    }

    private bool HasCurrentReviewContext => _reviewContextConfigured && UsableReviewSource
        && ReferenceEquals(_reviewContextSource, _snapshot) && _reviewContextKey != null
        && _reviewContextKey == SelectedReviewContextKey();

    private bool CanViewSelectedReviewEvaluation() => HasCurrentReviewContext
        && _reviewEvaluation is { MaPhieu: > 0 } e && e.MaPhanCong == _reviewContextKey?.Assignment;

    private async Task OpenSelectedEvaluationWhenReadyAsync(int assignmentId)
    {
        await _reviewContextTask;
        if (!IsDisposed && CanViewSelectedReviewEvaluation() && _reviewContextKey?.Assignment == assignmentId)
            BtnViewScore_Click(this, EventArgs.Empty);
    }

    private void ApplyReviewContextActionState(bool startRead = false)
    {
        if (!_reviewContextConfigured || IsDisposed || _updatingReviewGrid) return;
        var key = SelectedReviewContextKey();
        if (_reviewContextKey != key || !ReferenceEquals(_reviewContextSource, _snapshot))
        {
            ResetReviewActionContext();
            if (startRead && key != null)
            {
                _reviewContextKey = key; _reviewContextSource = _snapshot;
                _reviewContextCts = new();
                _reviewContextTask = ReadReviewActionContextAsync(key.Value, _reviewContextCts.Token);
            }
        }
        var initial = HasCurrentReviewContext && _reviewInitialContext is {} i && InitialReviewDecisionService.IsCurrent(i) ? i : null;
        var supplemental = HasCurrentReviewContext && _reviewSupplementalContext is {} s && SupplementalReviewService.IsCurrent(s) ? s : null;
        var initialAccess = InitialReviewDecisionService.GetPermissions(initial);
        var supplementAccess = SupplementalReviewService.GetPermissions(supplemental);
        bool showInitial = initialAccess.CanView && (initialAccess.CanSaveProposal || initialAccess.CanSubmit || initial!.Proposal != null || initial.History.Count > 0);
        bool sameRound = key?.Round == null || supplemental?.Round == key.Value.Round || supplemental?.History.Any(h => h.Basis.Round == key.Value.Round) == true;
        bool showSupplemental = sameRound && supplementAccess.CanView && (supplementAccess.CanPropose || supplementAccess.CanInvite
            || supplementAccess.CanMonitor || supplemental!.Plan != null || supplemental.History.Count > 0);
        bool en = LanguageService.CurrentLanguage == "en";
        if (_initialReviewButton != null)
        {
            _initialReviewButton.Visible = _viewMode != ReviewViewMode.ByArticle && showInitial;
            _initialReviewButton.Enabled = showInitial && !_openingInitialReview;
            _initialReviewButton.Text = showInitial && !initialAccess.CanSaveProposal && !initialAccess.CanSubmit
                ? (en ? "View post-review proposal" : "Xem tờ trình sau phản biện")
                : (en ? "Post-review proposal" : "Tờ trình sau phản biện");
        }
        if (_initialReviewMenu != null)
        {
            _initialReviewMenu.Visible = showInitial; _initialReviewMenu.Enabled = _initialReviewButton?.Enabled == true;
            _initialReviewMenu.Text = _initialReviewButton?.Text;
        }
        if (_supplementalMenu != null)
        {
            _supplementalMenu.Visible = showSupplemental; _supplementalMenu.Enabled = showSupplemental && !_openingSupplemental;
            _supplementalMenu.Text = showSupplemental && !supplementAccess.CanPropose && !supplementAccess.CanInvite
                ? (en ? "View supplemental review" : "Xem hồ sơ phản biện bổ sung")
                : (en ? "Supplemental review" : "Phản biện bổ sung");
        }
        if (_supplementalButton != null && _supplementalMenu != null)
        {
            _supplementalButton.Text = _supplementalMenu.Text;
            _supplementalButton.Visible = _viewMode != ReviewViewMode.ByArticle && showSupplemental;
            _supplementalButton.Enabled = _supplementalMenu.Enabled;
        }
        bool evaluation = CanViewSelectedReviewEvaluation();
        btnViewScore.Text = en ? "View review report" : "Xem phiếu phản biện";
        menuItemViewScore.Text = en ? "View review report" : "Xem phiếu phản biện";
        menuItemCompareReviews.Text = en ? "Compare review reports" : "So sánh phiếu phản biện";
        menuItemExportCsv.Text = en ? "Export review list (Excel / CSV)…" : "Xuất danh sách phản biện (Excel / CSV)…";
        btnViewScore.Visible = evaluation; btnViewScore.Enabled = evaluation;
        menuItemViewScore.Visible = evaluation; menuItemViewScore.Enabled = evaluation;
        menuItemCompareReviews.Visible = evaluation && _reviewCanCompare;
        menuItemCompareReviews.Enabled = evaluation && _reviewCanCompare;
        bool hasTarget = key != null;
        btnOpenArticle.Visible = _viewMode != ReviewViewMode.ByArticle && ReviewWorkspaceService.CanOpen; btnOpenArticle.Enabled = hasTarget;
        var article = key == null ? null : _snapshot!.Articles.SingleOrDefault(a => a.ArticleId == key.Value.Article);
        bool prepare = article is { AwaitingInvitation: true, IsClosed: false } && ReviewPreparationService.CanOpen && AuthService.IsActingAsEditor();
        var monitoring = HasCurrentReviewContext && _reviewMonitoringContext is {} m && ReviewMonitoringService.IsCurrent(m)
            && m.ArticleId == key?.Article && (key?.Round == null || m.Round == key.Value.Round) ? m : null;
        bool shortage = monitoring?.Stage == "NeedsReviewer" && ReviewMonitoringService.GetPermissions(monitoring).CanManage;
        bool replace = shortage && monitoring!.Assignments.Any(a => ReviewMonitoringService.GetAssignmentPermissions(monitoring, a.AssignmentId).CanReplaceWithReserve);
        bool add = shortage && !replace && _reviewReservesContext is {} reserves && ReviewReservesService.CanAdd(reserves);
        bool preparationEntry = !hasTarget && ReviewPreparationService.CanOpen && AuthService.IsActingAsEditor();
        btnAssignNew.Text = prepare || preparationEntry ? (en ? "Choose and invite reviewers" : "Chọn và mời phản biện")
            : replace ? (en ? "Replace reviewer" : "Thay phản biện") : (en ? "Add reviewers" : "Bổ sung phản biện");
        btnAssignNew.Visible = preparationEntry || prepare || replace || add;
        btnAssignNew.Enabled = (prepare || replace || add) && !_openingPreparation && !_openingReserves && !_openingMonitoring;
        menuItemDirectAssign.Text = btnAssignNew.Text;
        menuItemDirectAssign.Visible = prepare || replace || add;
        menuItemDirectAssign.Enabled = btnAssignNew.Enabled;
        if (_monitoringButton != null) _monitoringButton.Visible = _viewMode != ReviewViewMode.ByArticle && hasTarget && article?.Assignments.Count > 0
            && ReviewMonitoringService.CanOpen;
        if (_monitoringMenu != null) { _monitoringMenu.Visible = _monitoringButton?.Visible == true; _monitoringMenu.Enabled = _monitoringButton?.Enabled == true; }
        if (_reviewContextNotice != null)
        {
            _reviewContextNotice.Text = _reviewContextLoading ? (en ? "Loading available actions…" : "Đang tải thao tác cho bài đã chọn…")
                : _reviewContextError != null ? (en ? "Some actions could not be checked. Refresh to retry." : "Chưa kiểm tra được quyền thực hiện một số thao tác. Bấm Tải lại để thử lại.") : "";
            if (!hasTarget && ReviewWorkspaceService.CanOpen)
                _reviewContextNotice.Text = _isLoading ? (en ? "Loading available actions…" : "Đang tải thao tác cho bài đã chọn…")
                    : "";
            else if (!_reviewContextLoading && _reviewContextError == null)
            {
                if (shortage && !replace && !add)
                    _reviewContextNotice.Text = monitoring?.Access.BlockReason ?? (en ? "No eligible new reviewers are available." : "Chưa có chuyên gia mới đủ điều kiện.");
                else if (article?.IsClosed == true)
                    _reviewContextNotice.Text = en ? "This dossier is read-only." : "Hiện bạn chỉ có thể xem hồ sơ này.";
            }
            _reviewContextNotice.Visible = !string.IsNullOrWhiteSpace(_reviewContextNotice.Text);
        }
        SyncReviewContextShortcuts();
        UpdateReviewScopeNotice();
    }

    private async Task OpenSelectedAssignmentActionAsync()
    {
        var key = SelectedReviewContextKey();
        if (key == null || !AuthService.IsActingAsEditor() || !btnAssignNew.Enabled) return;
        var article = _snapshot!.Articles.SingleOrDefault(a => a.ArticleId == key.Value.Article);
        if (article is { AwaitingInvitation: true, IsClosed: false })
        {
            await OpenPreparationQueueAsync(article.ArticleId);
            return;
        }
        if (!HasCurrentReviewContext || _reviewMonitoringContext is not {} monitoring
            || monitoring.ArticleId != key.Value.Article || monitoring.Stage != "NeedsReviewer"
            || !ReviewMonitoringService.GetPermissions(monitoring).CanManage
            || key.Value.Round.HasValue && monitoring.Round != key.Value.Round.Value) return;
        var replace = monitoring.Assignments.FirstOrDefault(a => ReviewMonitoringService.GetAssignmentPermissions(monitoring, a.AssignmentId).CanReplaceWithReserve);
        if (replace != null) OpenSelectedMonitoring(replace.AssignmentId);
        else if (_reviewReservesContext is {} source && ReviewReservesService.CanAdd(source))
            OpenReviewReservesDossier(article!.ArticleId, monitoring.Round);
    }

    private async Task ReadReviewActionContextAsync((int Article, int? Assignment, int? Round) key, CancellationToken token)
    {
        int version = _reviewContextVersion; long session = JournalApiClient.CurrentSessionGeneration;
        int? actor = AuthService.CurrentUser?.MaNguoiDung; var role = AuthService.CurrentWorkRole;
        var selectedArticle = _snapshot?.Articles.SingleOrDefault(a => a.ArticleId == key.Article);
        bool readAssignment = AuthService.IsActingAsEditor() && selectedArticle is { IsClosed: false, AwaitingInvitation: false }
            && selectedArticle.Assignments.Count > 0 && (key.Round == null || key.Round == selectedArticle.HighestObservedRound);
        bool Current() => !IsDisposed && !token.IsCancellationRequested && version == _reviewContextVersion
            && session == JournalApiClient.CurrentSessionGeneration && role == AuthService.CurrentWorkRole && actor == AuthService.CurrentUser?.MaNguoiDung
            && HasCurrentReviewContext;
        async Task<bool> ApplyOnUiAsync(Action action)
        {
            bool current=false;
            await QL_TapChi_WinForms.UI.Workflow.RereviewPackageHost.OnUiAsync(this,()=>{
                current=Current();if(current)action();
            }).ConfigureAwait(false);
            return current;
        }
        _reviewContextLoading = true;
        try
        {
            await Task.Delay(150, token).ConfigureAwait(false);
            if (!await ApplyOnUiAsync(()=>{})) return;
            if (readAssignment)
            {
                var monitor = await Task.Run(() => ReviewMonitoringService.Read(key.Article), token).ConfigureAwait(false);
                if (!await ApplyOnUiAsync(() => { if (monitor.Success) _reviewMonitoringContext = monitor.Snapshot;
                    else _reviewContextError = monitor.Error ?? "Monitoring unavailable"; })) return;
                if (monitor.Snapshot is { Stage: "NeedsReviewer", Round: 1 } current
                    && ReviewMonitoringService.GetPermissions(current).CanManage
                    && !current.Assignments.Any(a => ReviewMonitoringService.GetAssignmentPermissions(current, a.AssignmentId).CanReplaceWithReserve))
                {
                    var preparation = await Task.Run(() => ReviewPreparationService.Read(key.Article), token).ConfigureAwait(false);
                    if (!await ApplyOnUiAsync(() => {
                        if (preparation.Success) _reviewReservesContext = new(current, preparation.Snapshot!);
                        else _reviewContextError = preparation.Error ?? "Preparation unavailable";
                    })) return;
                }
            }
            if (key.Round is null or 1)
            {
                var result = await Task.Run(() => InitialReviewDecisionService.Read(key.Article), token).ConfigureAwait(false);
                if (!await ApplyOnUiAsync(()=>{
                    if(result.Success)_reviewInitialContext=result.Snapshot;else _reviewContextError="Initial dossier unavailable";
                })) return;
            }
            var supplement = await Task.Run(() => SupplementalReviewService.Read(key.Article), token).ConfigureAwait(false);
            if (!await ApplyOnUiAsync(()=>{
                if(supplement.Success)_reviewSupplementalContext=supplement.Snapshot;else _reviewContextError="Supplemental dossier unavailable";
            })) return;
            if (key.Assignment is not > 0) return;
            var evaluation = await ReadEvaluation(key.Assignment.Value, token).ConfigureAwait(false);
            ReviewWorkspaceAssignment[] peers=[];
            if(!await ApplyOnUiAsync(()=>{
                if(evaluation.Error)_reviewContextError="Evaluation unavailable";
                _reviewEvaluation=evaluation.Value;
                if(_reviewEvaluation==null)return;
                var row=dgvReviews.CurrentRow!.Tag as PhanCongPhanBien;
                peers=_reviewContextSource!.Articles.Single(a=>a.ArticleId==key.Article).Assignments
                    .Where(a=>a.Round==key.Round && a.ReviewerId!=row!.MaNguoiDung && a.AssignmentId!=key.Assignment).ToArray();
            }))return;
            foreach(var peer in peers)
            {
                var other=await ReadEvaluation(peer.AssignmentId,token).ConfigureAwait(false);
                if(!await ApplyOnUiAsync(()=>{
                    if(other.Error)_reviewContextError="Peer evaluation unavailable";
                    if(other.Value!=null)_reviewCanCompare=true;
                }))return;
                if(other.Value!=null)break;
            }
        }
        catch(OperationCanceledException){}
        catch(Exception){await ApplyOnUiAsync(()=>_reviewContextError="Actions unavailable");}
        finally
        {
            await ApplyOnUiAsync(()=>{
                _reviewContextLoading=false;ApplyReviewContextActionState();ArrangeReceivedLayout();
            });
        }
    }

    private static async Task<(PhieuDanhGia? Value, bool Error)> ReadEvaluation(int assignment, CancellationToken token)
    {
        var result = await JournalApiClient.GetReadAsync($"/api/desktop-editorial/assignments/{assignment}/evaluation", token);
        if (result.StatusCode == 404) return (null, false);
        if (result.Error != null || result.Value == null) return (null, true);
        try
        {
            var value = result.Value.Value.Deserialize<PhieuDanhGia>(new JsonSerializerOptions(JsonSerializerDefaults.Web));
            return value is { MaPhieu: > 0 } && value.MaPhanCong == assignment ? (value, false) : (null, true);
        }
        catch (JsonException) { return (null, true); }
    }

    private void ConfigureReviewActionContext()
    {
        _reviewContextNotice = new Label { Name = "lblReviewActionRead", AutoSize = false, Dock = DockStyle.None,
            Font = UITheme.FontBody, ForeColor = UITheme.TextSecondary, Visible = false };
        pnlFooter.Controls.Add(_reviewContextNotice);
        foreach (var grid in new[] { dgvArticles, dgvReviewers, dgvReviews })
        {
            grid.SelectionChanged += (_, _) => UpdateActionsState();
            grid.CurrentCellChanged += (_, _) => UpdateActionsState();
        }
        Disposed += (_, _) => ResetReviewActionContext();
        _reviewContextConfigured = true;
    }
}
