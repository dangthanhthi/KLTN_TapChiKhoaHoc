using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcQuanLyPhanBien : UserControl
    {
        private CancellationTokenSource? _loadCts;
        private long _loadGeneration;
        private bool _isLoading;
        private string? _loadError;
        private ReviewWorkspaceSnapshot? _snapshot;
        private (int? MaPhanCong, int MaBaiBao, bool OpenScoreDialog)? _pendingHighlight;
        private long _pendingHighlightSession;

        private string _searchText = string.Empty;
        private int _statusFilterIndex;
        private bool _includeClosed;
        private bool _isUpdatingStatusFilter;
        private bool _updatingReviewGrid;

        private enum DeadlineFilterMode { All, Upcoming, Overdue }
        private DeadlineFilterMode _deadlineFilter = DeadlineFilterMode.All;

        private ModernButton btnBatchRemind = null!;
        private ToolStripMenuItem menuItemBatchRemind = null!;
        private ModernButton btnExportCsv = null!;
        private ToolStripMenuItem menuItemExportCsv = null!;
        private ToolStripMenuItem menuItemDirectAssign = null!;

        private ContextMenuStrip ctxMoreActions = null!;
        private ToolStripMenuItem menuItemOpenArticle = null!;
        private ToolStripMenuItem menuItemViewScore = null!;
        private ToolStripMenuItem menuItemCompareReviews = null!;
        private ToolStripMenuItem menuItemExtend = null!;
        private ToolStripMenuItem menuItemRemind = null!;
        private ToolStripMenuItem menuItemDownloadBlind = null!;
        private ToolStripMenuItem menuItemInviteReviewer3 = null!;
        private ToolStripMenuItem menuItemAcceptReview = null!;
        private ToolStripMenuItem menuItemReassignRound2 = null!;
        private ToolStripMenuItem menuItemCancel = null!;

        public UcQuanLyPhanBien()
        {
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            ConfigureWorkspaceLayout();
            SetupCustomEvents();
            SetupMoreActionsMenu();
            SetupMonitoringAction();
            SetupInitialReviewAction();
            SetupSupplementalReviewAction();
            ConfigureReceivedLayout();
            ConfigureInvitationQueue();
            ConfigureReviewScopeNotice();

            if (!DesignMode)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
                AuthService.OnRoleModeChanged += ApplyPermissions;


            }
        }

        private void SetupCustomEvents()
        {
            lblTitle.UseMnemonic = false;

            btnRefresh.Click += (_, _) => LoadData();
            btnAssignNew.Click += async (_, _) => await OpenSelectedAssignmentActionAsync();

            btnModeByArticle.Click += (_, _) => { if(_viewMode!=ReviewViewMode.ByArticle)SetViewMode(ReviewViewMode.ByArticle); };
            btnModeByReviewer.Click += (_, _) => { if(_viewMode!=ReviewViewMode.ByReviewer)SetViewMode(ReviewViewMode.ByReviewer); };
            btnBackToReviewers.Click += (_, _) => SetViewMode(ReviewViewMode.ByReviewer);

            txtSearch.TextChanged += (_, _) =>
            {
                _reviewNavigationNotice = null;
                _searchText = txtSearch.Text;
                RefreshActiveGrid();
            };

            cboStatus.SelectedIndexChanged += (_, _) =>
            {
                if (!_isUpdatingStatusFilter)
                {
                    _statusFilterIndex = ReviewFilterKey(cboStatus.SelectedIndex);
                    RefreshActiveGrid();
                }
            };

            btnFilterAll.Click += (_, _) => SetDeadlineFilter(DeadlineFilterMode.All);
            btnFilterUpcoming.Click += (_, _) => SetDeadlineFilter(DeadlineFilterMode.Upcoming);
            btnFilterOverdue.Click += (_, _) => SetDeadlineFilter(DeadlineFilterMode.Overdue);

            chkIncludeClosed.CheckedChanged += (_, _) =>
            {
                _includeClosed = chkIncludeClosed.Checked;
                RefreshActiveGrid();
            };

            btnResetFilter.Click += (_, _) => ResetFilters();

            btnViewReviewerAssignments.Click += (_, _) =>
            {
                if (dgvReviewers.CurrentRow?.Tag is ReviewWorkspaceReviewer rev)
                {
                    OpenReviewerDetail(rev);
                }
            };

            btnOpenArticle.Click += (_, _) => OpenSelectedArticle();
            btnViewScore.Click += BtnViewScore_Click;

            // Grid 1 events: dgvArticles
            dgvArticles.SelectionChanged += DgvArticles_SelectionChanged;
            dgvArticles.CurrentCellChanged += DgvArticles_SelectionChanged;
            dgvArticles.CellDoubleClick += DgvArticles_CellDoubleClick;
            dgvArticles.KeyDown += DgvArticles_KeyDown;

            dgvArticles.CellClick += async (s, e) =>
            {
                if (UsableReviewSource && e.RowIndex >= 0 && e.RowIndex < dgvArticles.Rows.Count
                    && e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex].Name == "colAction")
                {
                    dgvArticles.ClearSelection();
                    dgvArticles.Rows[e.RowIndex].Selected = true;
                    dgvArticles.CurrentCell = dgvArticles.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    await OpenSelectedListWorkAsync();
                }
            };

            dgvArticles.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex].Name == "colAction")
                    dgvArticles.Cursor = Cursors.Hand;
                else
                    dgvArticles.Cursor = Cursors.Default;
            };
            dgvArticles.CellMouseLeave += (s, e) => dgvArticles.Cursor = Cursors.Default;

            // Grid 2 events: dgvReviewers
            dgvReviewers.SelectionChanged += DgvReviewers_SelectionChanged;
            dgvReviewers.CurrentCellChanged += DgvReviewers_SelectionChanged;
            dgvReviewers.CellDoubleClick += DgvReviewers_CellDoubleClick;
            dgvReviewers.KeyDown += DgvReviewers_KeyDown;

            // Grid 3 events: dgvReviews
            dgvReviews.SelectionChanged += DgvReviews_SelectionChanged;
            dgvReviews.CurrentCellChanged += DgvReviews_SelectionChanged;
            dgvReviews.CellDoubleClick += DgvReviews_CellDoubleClick;
            dgvReviews.CellMouseDown += DgvReviews_CellMouseDown;

            // Legacy buttons events
            btnDirectAssign.Click += BtnDirectAssign_Click;
            btnInviteReviewer3.Click += BtnInviteReviewer3_Click;
            btnRemind.Click += BtnRemind_Click;
            btnExtend.Click += BtnExtend_Click;
            btnDownloadBlind.Click += BtnDownloadBlind_Click;
            btnAcceptReview.Click += BtnAcceptReview_Click;
            btnCancel.Click += BtnCancel_Click;
        }

        private void SetupMoreActionsMenu()
        {
            ctxMoreActions = new QL_TapChi_WinForms.UI.Components.JournalContextMenu
            {
                RenderMode = ToolStripRenderMode.System,
                Font = UITheme.FontBody
            };

            menuItemOpenArticle = new ToolStripMenuItem("Xem chi tiết bài báo", null, (_, _) => OpenSelectedArticle());
            menuItemViewScore = new ToolStripMenuItem("Xem phiếu phản biện", null, BtnViewScore_Click);
            menuItemCompareReviews = new ToolStripMenuItem("So sánh hai phiếu phản biện", null, (_, _) =>
            {
                if (!CanViewSelectedReviewEvaluation() || !_reviewCanCompare) return;
                if (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien pc && pc.MaBaiBao > 0)
                {
                    using var frm = new FrmSoSanhPhanBienDialog(pc.MaBaiBao, pc.SoVong);
                    frm.ShowDialog(this.FindForm());
                }
            });
            var sep1 = new ToolStripSeparator();
            menuItemAcceptReview = new ToolStripMenuItem("Ghi nhận đồng ý phản biện", null, BtnAcceptReview_Click);
            menuItemRemind = new ToolStripMenuItem("Gửi nhắc hạn phản biện", null, BtnRemind_Click);
            menuItemBatchRemind = new ToolStripMenuItem("Gửi nhắc hạn cho tất cả người phản biện quá hạn", null, BtnBatchRemind_Click);
            menuItemExtend = new ToolStripMenuItem("Gia hạn thời gian thẩm định...", null, BtnExtend_Click);
            menuItemDownloadBlind = new ToolStripMenuItem("Tải bản thảo ẩn danh (PDF)", null, BtnDownloadBlind_Click);
            menuItemReassignRound2 = new ToolStripMenuItem("Đánh giá lại vòng 2 (mời lại người phản biện vòng 1)", null, BtnReassignRound2_Click);
            menuItemReassignRound2.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            menuItemDirectAssign = new ToolStripMenuItem("Chọn và mời phản biện", null, (_, _) => btnAssignNew.PerformClick()) { Name = "menuSelectedReviewAction" };
            menuItemInviteReviewer3 = new ToolStripMenuItem("Mời phản biện bổ sung khi có ý kiến bất đồng…", null, BtnInviteReviewer3_Click);
            var sep2 = new ToolStripSeparator();
            menuItemExportCsv = new ToolStripMenuItem("Xuất danh sách phản biện (Excel / CSV)…", null, (_, _) =>
            {
                var grid = _viewMode == ReviewViewMode.ByArticle ? dgvArticles
                    : _viewMode == ReviewViewMode.ByReviewer ? dgvReviewers : dgvReviews;
                DataExportHelper.ExportToCsv(grid, "JST_TienDoPhanBien", "TIẾN ĐỘ THẨM ĐỊNH PHẢN BIỆN - TÒA SOẠN JST");
            });
            menuItemCancel = new ToolStripMenuItem("Hủy phân công chuyên gia", null, BtnCancel_Click);
            menuItemCancel.ForeColor = Color.FromArgb(220, 38, 38);

            ctxMoreActions.Items.AddRange(new ToolStripItem[]
            {
                menuItemOpenArticle,
                menuItemViewScore,
                menuItemCompareReviews,
                sep1,
                menuItemDirectAssign,
                menuItemInviteReviewer3,
                menuItemReassignRound2,
                sep2,
                menuItemAcceptReview,
                menuItemRemind,
                menuItemBatchRemind,
                menuItemExtend,
                menuItemDownloadBlind,
                new ToolStripSeparator(),
                menuItemExportCsv,
                menuItemCancel
            });

            var openWork = new ToolStripMenuItem("Mở việc cần xử lý", null, async (_, _) => await OpenSelectedListWorkAsync());
            ctxMoreActions.Items.Add(openWork);
            ctxMoreActions.Opening += (_, _) =>
            {
                openWork.Text = LanguageService.CurrentLanguage == "en" ? "Open pending work" : "Mở việc cần xử lý";
                openWork.Visible = _viewMode == ReviewViewMode.ByArticle && UsableReviewSource
                    && dgvArticles.CurrentRow?.Tag is ReviewWorkspaceArticle { Work.Cases.Count: > 0 };
                openWork.Enabled = openWork.Visible;
                bool hasReviewSelection = UsableReviewSource && _viewMode==ReviewViewMode.ReviewerDetail && dgvReviews.CurrentRow is {Selected:true,Tag:PhanCongPhanBien};
                bool hasArticleSelection = UsableReviewSource && SelectedMonitoringArticleId() is > 0;
                bool canManage = AuthService.CanUseEditorialWorkspace();
                bool isEIC = AuthService.IsActingAsEIC();

                menuItemOpenArticle.Enabled = hasArticleSelection;
                menuItemViewScore.Enabled = hasReviewSelection;
                menuItemCompareReviews.Enabled = hasReviewSelection;
                menuItemDirectAssign.Enabled = hasReviewSelection && canManage;
                menuItemAcceptReview.Enabled = EditorialAccess.OwnsReview(dgvReviews.CurrentRow?.Tag as PhanCongPhanBien);
                menuItemExtend.Enabled = hasReviewSelection;
                menuItemRemind.Enabled = hasReviewSelection;
                menuItemBatchRemind.Enabled = false;
                menuItemDownloadBlind.Enabled = hasReviewSelection;
                menuItemReassignRound2.Enabled = hasReviewSelection && canManage;
                menuItemInviteReviewer3.Enabled = hasReviewSelection;
                menuItemExportCsv.Enabled = UsableReviewSource && (_viewMode == ReviewViewMode.ByArticle ? dgvArticles.Rows.Count :
                    _viewMode == ReviewViewMode.ByReviewer ? dgvReviewers.Rows.Count : dgvReviews.Rows.Count) > 0;
                menuItemCancel.Enabled = hasReviewSelection;

                menuItemDirectAssign.Visible = canManage && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemReassignRound2.Visible = canManage && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemInviteReviewer3.Visible = isEIC && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemAcceptReview.Visible = EditorialAccess.CanRespondToReview && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemExtend.Visible = canManage && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemRemind.Visible = canManage && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemBatchRemind.Visible = canManage && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemCancel.Visible = canManage && _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemDownloadBlind.Visible = _viewMode == ReviewViewMode.ReviewerDetail;
                menuItemViewScore.Visible = menuItemCompareReviews.Visible = _viewMode == ReviewViewMode.ReviewerDetail;
                if(ReviewMonitoringService.CanOpen)
                    foreach(var item in new[]{menuItemDirectAssign,menuItemReassignRound2,menuItemInviteReviewer3,menuItemAcceptReview,menuItemExtend,menuItemRemind,menuItemBatchRemind,menuItemCancel})
                        item.Visible=false;
            };

            dgvReviews.ContextMenuStrip = ctxMoreActions;
            dgvArticles.ContextMenuStrip = ctxMoreActions;
        }

        private void SetDeadlineFilter(DeadlineFilterMode mode)
        {
            if (_deadlineFilter == mode) return;
            _deadlineFilter = mode;
            UpdateDeadlineFilterStyles();
            RefreshActiveGrid();
        }

        private void UpdateDeadlineFilterStyles()
        {
            if (btnFilterAll == null || btnFilterUpcoming == null || btnFilterOverdue == null) return;
            ApplyFilterButtonActiveState(btnFilterAll, _deadlineFilter == DeadlineFilterMode.All);
            ApplyFilterButtonActiveState(btnFilterUpcoming, _deadlineFilter == DeadlineFilterMode.Upcoming);
            ApplyFilterButtonActiveState(btnFilterOverdue, _deadlineFilter == DeadlineFilterMode.Overdue);
        }

        private void ApplyFilterButtonActiveState(ModernButton btn, bool active)
        {
            QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(btn, active);
            btn.UseConfiguredColors = true;
            if (active)
            {
                btn.NormalColor = Color.FromArgb(228, 239, 250); // #E4EFFA
                btn.BorderColor = Color.FromArgb(29, 161, 242);  // #1DA1F2
                btn.ForeColor = Color.FromArgb(15, 23, 42);     // #0F172A
                btn.Font = UITheme.FontSmallBold;
            }
            else
            {
                btn.NormalColor = Color.White;
                btn.BorderColor = Color.FromArgb(209, 213, 219);
                btn.ForeColor = Color.FromArgb(51, 65, 85);
                btn.Font = UITheme.FontSmall;
            }
            btn.Invalidate();
        }

        private void ResetFilters()
        {
            _restoringReviewFilters=true;
            try
            {
            _reviewNavigationNotice=null;_pendingHighlight=null;
            _reviewFiltersExpanded=false;pnlFilterRow.Visible=false;
            _searchText = string.Empty;
            txtSearch.Text = string.Empty;
            _statusFilterIndex = 0;
            cboStatus.SelectedIndex = 0;
            _deadlineFilter = DeadlineFilterMode.All;
            UpdateDeadlineFilterStyles();
            _includeClosed = false;
            chkIncludeClosed.Checked = false;
            }
            finally { _restoringReviewFilters=false; }
            UpdateCompactReviewFilters();ArrangeReceivedLayout();
            RefreshActiveGrid();
        }

        public void EnsureLoaded()
        {
            // The recent-result pin belongs only to the return from an invitation.
            // Re-entering this workspace restores the normal business priorities.
            if (_recentlyInvitedArticleId.HasValue)
            {
                dgvArticles.ClearSelection();
                dgvArticles.CurrentCell = null;
                _refreshArticleId = null;
            }
            _recentlyInvitedArticleId = null;
            _focusInvitedArticlePending = false;
            // Returning from screening must include newly transferred manuscripts,
            // including changes made in another client.
            if (!_isLoading && (_snapshot == null || !ReviewWorkspaceService.IsCurrent(_snapshot))) LoadData();
            else if (!_isLoading) _ = RefreshFromServerAsync();
        }

        public void LoadData()
        {
            if (IsDisposed) return;
            if (_snapshot != null && ReviewWorkspaceService.IsCurrent(_snapshot))
            { _ = _reviewReads.RunAsync(true, RefreshReviewSourceAsync); return; }
            if (_isLoading) return;
            using var fresh = JournalApiClient.FreshCollectionReads();
            ResetReviewActionContext();
            ApplyPermissions();
            if(!ReviewWorkspaceService.CanOpen)return;
            CancelReviewLoad();
            _loadCts = new CancellationTokenSource();
            var ct = _loadCts.Token;
            long generation = Interlocked.Increment(ref _loadGeneration);
            long session = JournalApiClient.CurrentSessionGeneration;
            long dataRevision = JournalApiClient.CurrentDataRevision;
            int? actor = AuthService.CurrentUser?.MaNguoiDung;

            SetReviewOverviewSelection(null, null);

            _isLoading = true;
            _loadError = null;
            _refreshArticleId=(dgvArticles.CurrentRow?.Tag as ReviewWorkspaceArticle)?.ArticleId;
            _refreshReviewerId=(dgvReviewers.CurrentRow?.Tag as ReviewWorkspaceReviewer)?.ReviewerId;
            _refreshAssignmentId=(dgvReviews.CurrentRow?.Tag as PhanCongPhanBien)?.MaPhanCong;
            dgvArticles.Rows.Clear();dgvReviewers.Rows.Clear();dgvReviews.Rows.Clear();
            btnRefresh.Enabled = false;
            ApplyPermissions();
            RefreshActiveGrid();

            Task.Run(() =>
            {
                if (ct.IsCancellationRequested) return;
                var result = session==JournalApiClient.CurrentSessionGeneration && actor==AuthService.CurrentUser?.MaNguoiDung
                    ? ReviewWorkspaceService.Read() : new ReviewWorkspaceResult(false,"Thông tin đăng nhập đã thay đổi. Hãy tải lại.",null);
                if (ct.IsCancellationRequested) return;

                try
                {
                    if (IsDisposed || !IsHandleCreated) return;
                    BeginInvoke(new Action(() =>
                    {
                        if (IsDisposed || ct.IsCancellationRequested || generation != Interlocked.Read(ref _loadGeneration))
                            return;

                        _isLoading = false;
                        btnRefresh.Enabled = true;

                        if (session!=JournalApiClient.CurrentSessionGeneration || actor!=AuthService.CurrentUser?.MaNguoiDung
                            || dataRevision != JournalApiClient.CurrentDataRevision || !result.Success || result.Snapshot == null || !ReviewWorkspaceService.IsCurrent(result.Snapshot))
                        {
                            _snapshot = null;
                            _loadError = result.Error ?? (LanguageService.CurrentLanguage == "en" ? "Failed to synchronize review data" : "Chưa đồng bộ được dữ liệu phản biện");
                            RefreshActiveGrid();
                            return;
                        }

                        _snapshot = result.Snapshot;
                        _reviewDataRevision = dataRevision;
                        _loadError = null;
                        _reviewReads.Confirm();
                        RefreshActiveGrid();

                        if (_pendingHighlight.HasValue && _pendingHighlightSession==session)
                        {
                            var (pcId, artId, openScore) = _pendingHighlight.Value;
                            _pendingHighlight = null;
                            ApplyHighlightInternal(pcId, artId, openScore);
                        }
                    }));
                }
                catch (InvalidOperationException) { }
            }, ct);
        }

        private void RefreshActiveGrid()
        {
            if(_restoringReviewFilters||_updatingReviewGrid)return;
            _updatingReviewGrid=true;
            var grid=_viewMode==ReviewViewMode.ByArticle?dgvArticles:_viewMode==ReviewViewMode.ByReviewer?dgvReviewers:dgvReviews;
            pnlToolbar.SuspendLayout();pnlHeaderActions.SuspendLayout();flpActions.SuspendLayout();grid.SuspendLayout();
            try
            {
            UpdateCompactReviewFilters();
            switch (_viewMode)
            {
                case ReviewViewMode.ByArticle:
                    PopulateArticlesGrid();
                    break;
                case ReviewViewMode.ByReviewer:
                    PopulateReviewersGrid();
                    break;
                case ReviewViewMode.ReviewerDetail:
                    PopulateReviewerDetailGrid();
                    break;
            }
            ApplyArticleSort();
            UpdateReviewFilterCounts();
            }
            finally
            {
                grid.ResumeLayout();flpActions.ResumeLayout();pnlHeaderActions.ResumeLayout();pnlToolbar.ResumeLayout();
                _updatingReviewGrid=false;
            }
            UpdateActionsState();
        }

        private void UpdateActionsState()
        {
            if(_updatingReviewGrid)return;
            bool isArticle = _viewMode == ReviewViewMode.ByArticle;
            bool isReviewer = _viewMode == ReviewViewMode.ByReviewer;
            bool isDetail = _viewMode == ReviewViewMode.ReviewerDetail;

            btnViewReviewerAssignments.Visible = isReviewer && dgvReviewers.CurrentRow is {Selected:true,Tag:ReviewWorkspaceReviewer};
            btnViewReviewerAssignments.Enabled = isReviewer && dgvReviewers.CurrentRow is {Selected:true,Tag:ReviewWorkspaceReviewer};

            btnOpenArticle.Visible = isDetail;
            btnOpenArticle.Enabled = SelectedMonitoringArticleId() is > 0;

            btnViewScore.Visible = isDetail;
            btnViewScore.Enabled = isDetail && dgvReviews.CurrentRow is {Selected:true,Tag:PhanCongPhanBien};

            UpdateMonitoringAction();
            if (_monitoringButton != null) _monitoringButton.Visible = !isReviewer && ReviewMonitoringService.CanOpen;
            if (_initialReviewButton != null) _initialReviewButton.Visible = isDetail && InitialReviewDecisionService.CanOpen;
            if (!UsableReviewSource)
                foreach (var button in new Button?[] { btnViewReviewerAssignments, btnOpenArticle, btnViewScore, _monitoringButton, _initialReviewButton })
                    if (button != null) button.Enabled = false;
            ApplyReviewContextActionState(startRead: true);
            ArrangeReceivedLayout();
        }

        public void ApplyPermissions()
        {
            if (!ReviewWorkspaceService.CanOpen || _snapshot != null && !ReviewWorkspaceService.IsCurrent(_snapshot))
            {
                _snapshot = null;
                _selectedReviewer = null;
                _pendingHighlight = null;
                _refreshArticleId=_refreshReviewerId=_refreshAssignmentId=null;
                _recentlyInvitedArticleId = null;
                _focusInvitedArticlePending = false;
                Interlocked.Increment(ref _loadGeneration);
                _isLoading = false;
                dgvArticles.Rows.Clear(); dgvReviewers.Rows.Clear(); dgvReviews.Rows.Clear();
                SetReviewOverviewSelection(null, null);
            }
            btnAssignNew.Visible = false;
            btnRefresh.Visible = false;
            btnRefresh.TabStop = false;

            if (btnBatchRemind != null) btnBatchRemind.Visible = false;
            if (btnDirectAssign != null) btnDirectAssign.Visible = false;
            if (btnInviteReviewer3 != null) btnInviteReviewer3.Visible = false;
            if (btnRemind != null) btnRemind.Visible = false;
            if (btnExtend != null) btnExtend.Visible = false;
            if (btnCancel != null) btnCancel.Visible = false;
            if (btnAcceptReview != null) btnAcceptReview.Visible = false;
            if (btnDownloadBlind != null) btnDownloadBlind.Visible = false;
            if (btnExportCsv != null) btnExportCsv.Visible = false;

            UpdateReviewFilterCounts();
            UpdateActionsState();
        }

        private void PopulateArticlesGrid()
        {
            int? prevSelectedArticleId = _focusInvitedArticlePending ? _recentlyInvitedArticleId
                : (dgvArticles.CurrentRow?.Tag as ReviewWorkspaceArticle)?.ArticleId ?? _refreshArticleId;
            using var delta = new GridDeltaUpdate(dgvArticles, _refreshingReviewSource || UsableReviewSource && !_focusInvitedArticlePending, r => (r.Tag as ReviewWorkspaceArticle)?.ArticleId.ToString());

            if (!UsableReviewSource)
            {
                SetReviewOverviewSelection(_snapshot, null);
                return;
            }

            UpdateInvitationQueueActions();
            var articleCases = _snapshot.Articles.ToDictionary(a => a.ArticleId, EvaluateReviewCases);
            _refreshArticleId = null;
            var list = ReviewArticleScope().Where(a => MatchesReviewArticle(a, _statusFilterIndex, articleCases[a.ArticleId]));

            var sorted = list.OrderByDescending(a => a.UpdatedAt ?? DateTime.MinValue)
                             .ThenByDescending(a => a.ArticleId)
                             .ToList();

            bool isEn = LanguageService.CurrentLanguage == "en";
            DataGridViewRow? rowToSelect = null;

            foreach (var art in sorted)
            {
                string roundText = art.HighestObservedRound.HasValue
                    ? (isEn ? $"Round {art.HighestObservedRound}" : $"Vòng {art.HighestObservedRound}")
                    : "—";

                string progressText;
                if (art.AwaitingInvitation) progressText = isEn ? "Not assigned (0/2)" : "Chưa phân công (0/2)";
                else if (art.Assignments.Count == 0)
                {
                    progressText = isEn ? "(No assignments)" : "(Chưa có phân công)";
                }
                else
                {
                    var parts = new List<string>();
                    if (art.CompletedStates >= 2)
                    {
                        parts.Add(isEn ? $"Completed: {art.CompletedStates}/2" : $"Đã đánh giá: {art.CompletedStates}/2");
                        if (art.Reserves > 0) parts.Add(isEn ? $"Reserve: {art.Reserves}" : $"Dự phòng: {art.Reserves}");
                    }
                    else if (art.CompletedStates == 1)
                    {
                        parts.Add(isEn ? "Submitted: 1/2" : "Đã nộp: 1/2 phiếu");
                        if (art.Reviewing > 0) parts.Add(isEn ? $"Evaluating: {art.Reviewing}" : $"Đang chấm: {art.Reviewing}");
                        if (art.WaitingResponses > 0) parts.Add(isEn ? $"Pending: {art.WaitingResponses}" : $"Chờ phản hồi: {art.WaitingResponses}");
                        if (art.Reserves > 0) parts.Add(isEn ? $"Reserve: {art.Reserves}" : $"Dự phòng: {art.Reserves}");
                    }
                    else
                    {
                        if (art.Reviewing > 0) parts.Add(isEn ? $"Under review: {art.Reviewing}/2" : $"Đang đánh giá: {art.Reviewing}/2");
                        if (art.WaitingResponses > 0 || art.Reserves > 0)
                        {
                            string p = "";
                            if (art.WaitingResponses > 0) p += isEn ? $"Pending: {art.WaitingResponses}" : $"Chờ: {art.WaitingResponses}";
                            if (art.Reserves > 0)
                            {
                                if (p.Length > 0) p += " · ";
                                p += isEn ? $"Reserve: {art.Reserves}" : $"Dự phòng: {art.Reserves}";
                            }
                            parts.Add(p);
                        }
                        if (art.UnknownAssignments > 0) parts.Add(isEn ? $"Unknown status: {art.UnknownAssignments}" : $"Chưa rõ trạng thái: {art.UnknownAssignments}");
                    }
                    progressText = parts.Count > 0 ? string.Join("\r\n", parts) : "—";
                }

                string attentionText = ArticlePriorityText(art, isEn);
                var nearestDue=art.Assignments.Where(p=>p.Round==art.HighestObservedRound && p.RelevantDue.HasValue).OrderBy(p=>p.RelevantDue).FirstOrDefault();
                if(nearestDue!=null)
                {
                    string kind=nearestDue.Kind==ReviewWorkKind.WaitingResponse?(isEn?"Response":"Trả lời"):(isEn?"Evaluation":"Nộp đánh giá");
                    attentionText=(attentionText=="—"?"":attentionText+"\r\n")+$"{kind}: {nearestDue.RelevantDue:dd/MM/yyyy}";
                }

                string titleCellText = $"{art.Code}\r\n{art.Title}";
                if (art.IsClosed) titleCellText += isEn ? " [Closed]" : " [Đã đóng]";

                var cases = articleCases[art.ArticleId];
                string handlerRole = WorkflowHandlerText.Resolve(art, cases, isEn);
                string casesSummary = string.Join(" · ", cases.Select(value => ArticleWorkCases.Caption(value, isEn, art.Work)));
                int idx = delta.Row(art.ArticleId.ToString(), art, titleCellText, roundText, progressText, attentionText,
                    handlerRole,
                    string.Empty);
                var row = dgvArticles.Rows[idx];
                row.Tag = art;
                row.Cells["CanXuLy"].Tag = cases;
                row.Cells["CanXuLy"].ToolTipText = !string.IsNullOrWhiteSpace(casesSummary)
                    ? casesSummary
                    : (string.IsNullOrWhiteSpace(art.Status) ? string.Empty : LanguageService.TranslateStatus(art.Status));
                if (art.AwaitingInvitation) {row.Cells["TienDo"].Style.ForeColor=UITheme.TextPrimary;row.Cells["TienDo"].Style.SelectionForeColor=UITheme.TextPrimary;}
                FitReviewCaseRow(row);

                row.Cells[0].ToolTipText = $"{art.Code}: {art.Title}";

                if (prevSelectedArticleId.HasValue && art.ArticleId == prevSelectedArticleId.Value)
                {
                    rowToSelect = row;
                }
            }

            delta.Complete();
            dgvArticles.Invalidate();
            if (rowToSelect?.Tag is ReviewWorkspaceArticle artSel)
            {
                dgvArticles.ClearSelection();
                rowToSelect.Selected = true;
                dgvArticles.CurrentCell = rowToSelect.Cells[0];
                if (_focusInvitedArticlePending && artSel.ArticleId == _recentlyInvitedArticleId)
                {
                    dgvArticles.FirstDisplayedScrollingRowIndex = rowToSelect.Index;
                    _focusInvitedArticlePending = false;
                }
                SetReviewOverviewSelection(_snapshot, artSel.ArticleId);
            }
            else
            {
                dgvArticles.ClearSelection();
                dgvArticles.CurrentCell = null;
                SetReviewOverviewSelection(_snapshot, null);
            }
        }

        private void PopulateReviewersGrid()
        {
            int? prevSelectedReviewerId = (dgvReviewers.CurrentRow?.Tag as ReviewWorkspaceReviewer)?.ReviewerId ?? _refreshReviewerId ?? _selectedReviewer?.ReviewerId;
            using var delta = new GridDeltaUpdate(dgvReviewers, _refreshingReviewSource || UsableReviewSource, r => (r.Tag as ReviewWorkspaceReviewer)?.ReviewerId.ToString());

            if (!UsableReviewSource)
            {
                SetReviewOverviewSelection(_snapshot, null);
                return;
            }

            _refreshReviewerId = null;
            var list = ReviewReviewerScope().Where(r => MatchesReviewReviewer(r, _statusFilterIndex));

            var sorted = list.OrderByDescending(r => r.Assignments.Select(p => p.Source.HasAssignedDate && p.Source.NgayPhanCong.Year > 1900 ? (DateTime?)p.Source.NgayPhanCong : null).Max())
                             .ThenByDescending(r => r.ReviewerId)
                             .ToList();

            bool isEn = LanguageService.CurrentLanguage == "en";
            DataGridViewRow? rowToSelect = null;

            foreach (var rev in sorted)
            {
                string nameAffil = $"{rev.Name}\r\n{rev.Affiliation}";
                string activeText = isEn
                    ? $"{rev.ReviewingArticles} paper(s)\r\n{rev.ReviewingAssignments} active review task(s)"
                    : $"{rev.ReviewingArticles} bài đang đánh giá\r\n{rev.ReviewingAssignments} lượt phản biện đang làm";
                if (_includeClosed) activeText = isEn
                    ? $"{rev.ReviewingArticles} paper(s)\r\n{rev.ReviewingAssignments} assignments marked as reviewing in this scope"
                    : $"{rev.ReviewingArticles} bài trong phạm vi\r\n{rev.ReviewingAssignments} lượt có trạng thái đang đánh giá";
                if(rev.UnknownActiveAssignments>0)activeText+=isEn?$"\r\n{rev.UnknownActiveAssignments} unknown status":$"\r\n{rev.UnknownActiveAssignments} trạng thái chưa rõ";

                string waitingReserveText = isEn
                    ? $"{rev.WaitingResponses} pending · {rev.ReserveAssignments} reserve"
                    : $"{rev.WaitingResponses} chờ trả lời · {rev.ReserveAssignments} dự phòng";

                string overdueText;
                if (rev.OverdueAssignments > 0)
                {
                    overdueText = isEn ? $"{rev.OverdueAssignments} overdue" : $"{rev.OverdueAssignments} quá hạn";
                }
                else if (rev.UnknownActiveAssignments > 0)
                {
                    overdueText = isEn ? $"{rev.UnknownActiveAssignments} unknown" : $"{rev.UnknownActiveAssignments} chưa rõ";
                }
                else
                {
                    overdueText = "—";
                }

                int idx = delta.Row(rev.ReviewerId.ToString(), rev, nameAffil, activeText, waitingReserveText, overdueText);
                var row = dgvReviewers.Rows[idx];
                row.Tag = rev;
                FitReadableReviewRow(dgvReviewers, row);

                row.Cells[0].ToolTipText = $"{rev.Name}\n{rev.Affiliation}";

                if (prevSelectedReviewerId.HasValue && rev.ReviewerId == prevSelectedReviewerId.Value)
                {
                    rowToSelect = row;
                }
            }

            delta.Complete();
            if (rowToSelect != null)
            {
                rowToSelect.Selected = true;
                dgvReviewers.CurrentCell = rowToSelect.Cells[0];
            }
            else
            {
                dgvReviewers.ClearSelection();
                dgvReviewers.CurrentCell = null;
            }

            SetReviewOverviewSelection(_snapshot, null);
        }

        private void PopulateReviewerDetailGrid()
        {
            int? prevSelectedAssignmentId = (dgvReviews.CurrentRow?.Tag as PhanCongPhanBien)?.MaPhanCong ?? _refreshAssignmentId;
            using var delta = new GridDeltaUpdate(dgvReviews, _refreshingReviewSource || UsableReviewSource, r => (r.Tag as PhanCongPhanBien)?.MaPhanCong.ToString());

            if (!UsableReviewSource || _selectedReviewer == null)
            {
                SetReviewOverviewSelection(_snapshot, null);
                return;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            _refreshAssignmentId=null;
            _selectedReviewer = _snapshot.Reviewers.FirstOrDefault(r => r.ReviewerId == _selectedReviewer.ReviewerId);
            if (_selectedReviewer == null) { lblReviewerDetailTitle.Text="";SetReviewOverviewSelection(_snapshot,null);return; }
            lblReviewerDetailTitle.Text = _selectedReviewer.Name;

            var assignments = ReviewAssignmentScope().Where(p => MatchesReviewAssignment(p, _statusFilterIndex));

            var sorted = assignments.OrderByDescending(p => p.Source.HasAssignedDate && p.Source.NgayPhanCong.Year > 1900 ? (DateTime?)p.Source.NgayPhanCong : null)
                                    .ThenByDescending(p => p.AssignmentId)
                                    .ToList();

            var articleMap = _snapshot.Articles.ToDictionary(a => a.ArticleId);
            DataGridViewRow? rowToSelect = null;

            foreach (var p in sorted)
            {
                articleMap.TryGetValue(p.ArticleId, out var art);
                string code = art?.Code ?? $"JST-{p.ArticleId:D4}";
                string title = art?.Title ?? p.Source.TieuDeBaiBao ?? "";
                string articleCellText = $"{code}\r\n{title}";
                string roundText = isEn ? $"Round {p.Round}" : $"Vòng {p.Round}";
                string statusText = FormatDisplayStatus(p.Status);

                string responseDueText = FormatDueString(p.ResponseDue, p.Kind == ReviewWorkKind.WaitingResponse && (p.IsOverdue || p.IsDueSoon), isEn);
                string completionDueText = FormatDueString(p.CompletionDue, p.Kind == ReviewWorkKind.Reviewing && (p.IsOverdue || p.IsDueSoon), isEn);

                string scoreText = p.Source.DiemTongKet.HasValue
                    ? p.Source.DiemTongKet.Value.ToString("F1")
                    : (p.Kind == ReviewWorkKind.CompletedState ? (isEn ? "Qualitative" : "Định tính") : "—");

                string recommendationText = LanguageService.TranslateRecommendation(p.Source.KienNghi);

                int idx = delta.Row(p.AssignmentId.ToString(), p.Source, articleCellText, roundText, statusText, responseDueText, completionDueText, scoreText, recommendationText);
                var row = dgvReviews.Rows[idx];
                row.Tag = p.Source;
                FitReadableReviewRow(dgvReviews, row);

                row.Cells[0].ToolTipText = $"{code}: {title}";

                if (prevSelectedAssignmentId.HasValue && p.AssignmentId == prevSelectedAssignmentId.Value)
                {
                    rowToSelect = row;
                }
            }

            delta.Complete();
            if (rowToSelect?.Tag is PhanCongPhanBien pcSel)
            {
                rowToSelect.Selected = true;
                dgvReviews.CurrentCell = rowToSelect.Cells[0];
                SetReviewOverviewSelection(_snapshot, pcSel.MaBaiBao);
            }
            else
            {
                dgvReviews.ClearSelection();
                dgvReviews.CurrentCell = null;
                SetReviewOverviewSelection(_snapshot, null);
            }
        }

        private string FormatDueString(DateTime? due, bool isActiveStage, bool isEn)
        {
            if (!due.HasValue) return "—";
            string s = due.Value.ToString("dd/MM/yyyy");
            if (!isActiveStage || _snapshot == null) return s;

            int days = (due.Value.Date - _snapshot.AsOfDate).Days;
            if (days < 0) return $"{s}\r\n" + (isEn ? $"(Overdue {Math.Abs(days)}d)" : $"(Quá hạn {Math.Abs(days)} ngày)");
            if (days == 0) return $"{s}\r\n" + (isEn ? "(Due today)" : "(Hôm nay)");
            if (days <= 3) return $"{s}\r\n" + (isEn ? $"({days}d left)" : $"(Còn {days} ngày)");
            return s;
        }

        private void DgvArticles_SelectionChanged(object? sender, EventArgs e)
        {
            if(_updatingReviewGrid)return;
            if (_viewMode==ReviewViewMode.ByArticle && dgvArticles.CurrentRow is {Selected:true,Tag:ReviewWorkspaceArticle art})
            {
                SetReviewOverviewSelection(_snapshot, art.ArticleId);
            }
            else
            {
                SetReviewOverviewSelection(_snapshot, null);
            }
            UpdateActionsState();
            UpdateInvitationQueueActions();
        }

        private async void DgvArticles_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (UsableReviewSource && e.RowIndex >= 0 && e.RowIndex<dgvArticles.Rows.Count)
            {
                dgvArticles.ClearSelection();dgvArticles.CurrentCell=dgvArticles.Rows[e.RowIndex].Cells[0];dgvArticles.Rows[e.RowIndex].Selected=true;
                if (e.ColumnIndex >= 0 && (dgvArticles.Columns[e.ColumnIndex].Name == "CanXuLy" || dgvArticles.Columns[e.ColumnIndex].Name == "colAction")) await OpenSelectedListWorkAsync();
                else OpenDefaultSelectedReviewArticle();
            }
        }

        private void DgvArticles_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.Handled = e.SuppressKeyPress = true;
            OpenDefaultSelectedReviewArticle();
        }

        private void OpenDefaultSelectedReviewArticle(bool useWorkflow = true)
        {
            if (!UsableReviewSource || dgvArticles.CurrentRow is not { Selected: true, Tag: ReviewWorkspaceArticle article }) return;
            if (useWorkflow && article.Work != null && WorkflowListService.IsCurrent(article.Work))
            {
                _ = OpenSelectedListWorkAsync();
                return;
            }
            if (article.AwaitingInvitation && !article.IsClosed && ReviewPreparationService.CanOpen)
                _ = OpenPreparationQueueAsync(article.ArticleId);
            else if (ReviewMonitoringService.CanOpen) OpenSelectedMonitoring();
            else OpenSelectedArticle();
        }

        private void DgvReviewers_SelectionChanged(object? sender, EventArgs e)
        {
            if(_updatingReviewGrid)return;
            SetReviewOverviewSelection(_snapshot, null);
            UpdateActionsState();
        }

        private void DgvReviewers_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvReviewers.Rows[e.RowIndex].Tag is ReviewWorkspaceReviewer rev)
            {
                OpenReviewerDetail(rev);
            }
        }

        private void DgvReviewers_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            if (dgvReviewers.CurrentRow?.Tag is ReviewWorkspaceReviewer rev)
            {
                e.Handled = e.SuppressKeyPress = true;
                OpenReviewerDetail(rev);
            }
        }

        private void DgvReviews_SelectionChanged(object? sender, EventArgs e)
        {
            if(_updatingReviewGrid)return;
            if (_viewMode==ReviewViewMode.ReviewerDetail && dgvReviews.CurrentRow is {Selected:true,Tag:PhanCongPhanBien pc} && pc.MaBaiBao > 0)
            {
                SetReviewOverviewSelection(_snapshot, pc.MaBaiBao);
            }
            else
            {
                SetReviewOverviewSelection(_snapshot, null);
            }
            UpdateActionsState();
        }

        private void DgvReviews_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (UsableReviewSource && e.RowIndex >= 0 && e.RowIndex<dgvReviews.Rows.Count)
            {
                dgvReviews.ClearSelection();dgvReviews.CurrentCell=dgvReviews.Rows[e.RowIndex].Cells[0];dgvReviews.Rows[e.RowIndex].Selected=true;
                if (ReviewMonitoringService.CanOpen) OpenSelectedMonitoring();
                else BtnViewScore_Click(sender, e);
            }
        }

        private void DgvReviews_CellMouseDown(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                dgvReviews.ClearSelection();
                dgvReviews.Rows[e.RowIndex].Selected = true;
                dgvReviews.CurrentCell = dgvReviews.Rows[e.RowIndex].Cells[e.ColumnIndex >= 0 ? e.ColumnIndex : 0];
            }
        }

        private void OpenReviewerDetail(ReviewWorkspaceReviewer rev)
        {
            if (!UsableReviewSource) return;
            var current = _snapshot!.Reviewers.FirstOrDefault(r => r.ReviewerId == rev.ReviewerId);
            if (current == null) return;
            _selectedReviewer = current;
            SetViewMode(ReviewViewMode.ReviewerDetail);
        }

        private void OpenSelectedArticle()
        {
            if (!UsableReviewSource) return;
            int? articleId = SelectedMonitoringArticleId();
            if (articleId is > 0)
            {
                using var frm = new FrmChiTietBaiBao(articleId.Value, 1);
                var dr = frm.ShowDialog(this.FindForm());
                if (dr == DialogResult.OK || frm.ParentRefreshRequired)
                {
                    LoadData();
                }
            }
            else
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                MessageBox.Show(
                    isEn ? "Please select a manuscript to view details." : "Vui lòng chọn một bản thảo để mở chi tiết.",
                    isEn ? "Notification" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        public void SelectAndHighlightReview(int? maPhanCong, int maBaiBao = 0, bool openScoreDialog = true)
        {
            if (!UsableReviewSource)
            {
                _pendingHighlight = (maPhanCong, maBaiBao, openScoreDialog);
                _pendingHighlightSession=JournalApiClient.CurrentSessionGeneration;
                LoadData();
                return;
            }

            ApplyHighlightInternal(maPhanCong, maBaiBao, openScoreDialog);
        }

        public void SetStatusFilter(string filterName)
        {
            if (TryResolveReviewFilter(filterName, out var filter)) SetArticleFilter(filter);
            else
            {
                ClearReviewNavigationSelection();
                _reviewNavigationNotice = LanguageService.CurrentLanguage == "en"
                    ? "The requested filter is not supported. Choose a filter from this screen."
                    : "Chưa nhận diện được bộ lọc yêu cầu. Hãy chọn bộ lọc trên màn hình này.";
                UpdateReviewFilterCounts();
            }
        }

        private static string FormatDisplayStatus(string status)
        {
            if (string.Equals(status, "HangDoiCanKiet", StringComparison.OrdinalIgnoreCase) ||
                string.Equals(status, "Cạn kiệt hàng đợi", StringComparison.OrdinalIgnoreCase))
            {
                return "" + (LanguageService.CurrentLanguage == "en" ? "Queue Exhausted" : "Hết người phản biện dự phòng");
            }
            return EditorialUiText.ReviewStatus(status, LanguageService.CurrentLanguage == "en");
        }

        public static bool HasRoundReviewerShortage(int maBaiBao, int soVong, List<PhanCongPhanBien>? allReviews = null)
        {
            if (allReviews == null) return false;

            var sameRound = allReviews.Where(r => r.MaBaiBao == maBaiBao && r.SoVong == soVong).ToList();
            if (sameRound.Count == 0) return true;

            bool hasExplicitFlag = sameRound.Any(r => string.Equals(r.TrangThai, "HangDoiCanKiet", StringComparison.OrdinalIgnoreCase) ||
                                                      string.Equals(r.TrangThai, "Cạn kiệt hàng đợi", StringComparison.OrdinalIgnoreCase));
            if (hasExplicitFlag) return true;

            int activeCount = sameRound.Count(r => r.TrangThai == "Đồng ý phản biện" || r.TrangThai == "Đang đánh giá" || r.TrangThai == "Accepted" || r.TrangThai == "InProgress" || PhanBienService.IsReviewCompleted(r));
            int inQueueCount = sameRound.Count(r => r.TrangThai == "Trong hàng đợi" || r.TrangThai == "Queued");
            int pendingCount = sameRound.Count(r => r.TrangThai == "Chờ phản hồi" || r.TrangThai == "Pending");
            int declinedCount = sameRound.Count(r => r.TrangThai == "Từ chối phản biện" || r.TrangThai == "Declined" || r.TrangThai == "Cancelled" || r.TrangThai == "Đã hủy");

            return (activeCount + pendingCount + inQueueCount < 2) || (declinedCount > 0 && inQueueCount == 0 && pendingCount == 0 && activeCount < 2);
        }

        private bool _openingReserves;
        public void OpenReviewReservesDossier(int articleId, int round = 1)
        {
            if (_openingReserves || IsDisposed || articleId <= 0 || !AuthService.IsLoggedIn || !AuthService.IsActingAsEditor()) return;
            var pin = new NguoiDungService.SelfProfilePin();
            _openingReserves = true;
            try
            {
                using var form = new FrmChiDinhTrucTiepDialog(articleId, round);
                form.ShowDialog(FindForm());
                if (form.ParentRefreshRequired && pin.IsCurrent && !IsDisposed) LoadData();
            }
            finally { _openingReserves = false; }
        }
        private void BtnDirectAssign_Click(object? sender, EventArgs e)
        {
            var key = SelectedReviewContextKey();
            if (key.HasValue) OpenReviewReservesDossier(key.Value.Article, key.Value.Round ?? 1);
        }
        private async void BtnInviteReviewer3_Click(object? sender, EventArgs e)
        {
            var key = SelectedReviewContextKey();
            if (key.HasValue && SupplementalReviewService.CanOpen)
                await OpenSupplementalReviewDossierAsync(key.Value.Article);
        }

        private void BtnViewScore_Click(object? sender, EventArgs e)
        {
            if(!UsableReviewSource || _viewMode!=ReviewViewMode.ReviewerDetail || dgvReviews.SelectedRows.Count!=1)return;
            if (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien pc)
            {
                if (!CanViewSelectedReviewEvaluation()) return;

                using var frm = new FrmPhieuDanhGiaDialog(pc.MaPhanCong, pc);
                if (frm.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    LoadData();
                }
            }
            else
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                MessageBox.Show(
                    isEn ? "Please select a completed review row to view the evaluation form." : "Vui lòng chọn một dòng phản biện để xem phiếu đánh giá.",
                    isEn ? "Notification" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void BtnRemind_Click(object? sender, EventArgs e)
        {
            if (ReviewMonitoringService.CanOpen)
            {
                OpenSelectedMonitoringShortcut(remind: true);
                return;
            }
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien pc)
            {
                if (pc.TrangThai == "Đã đánh giá" || pc.TrangThai == "Hoàn thành")
                {
                    MessageBox.Show(
                        isEn ? $"Reviewer {pc.TenPhanBien} has completed evaluation and submitted the review form for this manuscript." : $"Chuyên gia {pc.TenPhanBien} đã hoàn thành thẩm định và nộp phiếu đánh giá bài báo này.",
                        isEn ? "Notification" : "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (pc.TrangThai == "Đã hủy" || pc.TrangThai == "Từ chối phản biện")
                {
                    string statusDisp = LanguageService.TranslateStatus(pc.TrangThai);
                    MessageBox.Show(
                        isEn ? $"This assignment is in status [{statusDisp}], reminders cannot be sent." : $"Phân công này đã ở trạng thái [{pc.TrangThai}], không thể tiếp tục gửi thông báo nhắc hạn.",
                        isEn ? "Warning" : "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                DateTime targetDeadline = (pc.TrangThai == "Chờ phản hồi" && pc.HanPhanHoi.HasValue)
                    ? pc.HanPhanHoi.Value.Date
                    : (pc.HanHoanThanh?.Date ?? TimeZoneHelper.VietnamToday);

                bool isOverdue = targetDeadline < TimeZoneHelper.VietnamToday;
                int daysDiff = Math.Abs((TimeZoneHelper.VietnamToday - targetDeadline).Days);

                var emailMsg = EmailTemplateHelper.BuildReviewerReminder(
                    pc,
                    daysDiff,
                    isOverdue,
                    AuthService.CurrentUser?.HoTen);

                using var previewDlg = new FrmEmailPreviewDialog(emailMsg);
                if (previewDlg.ShowDialog(this.FindForm()) == DialogResult.OK)
                {
                    bool saved = PhanBienService.NhacPhanBien(pc.MaPhanCong);
                    MessageBox.Show(saved
                        ? (isEn ? "Reminder request recorded. System will dispatch via automated queue; no duplicate emails will be sent within the same day." : "Đã ghi nhận yêu cầu nhắc hạn. Hệ thống sẽ gửi email tự động, không tạo thư trùng trong ngày.")
                        : JournalApiClient.LastError ?? (isEn ? "Failed to record reminder request." : "Không thể ghi nhận yêu cầu nhắc hạn."),
                        saved ? (isEn ? "Recorded" : "Đã ghi nhận") : (isEn ? "Error" : "Lỗi"),
                        MessageBoxButtons.OK,
                        saved ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
                }
            }
            else
            {
                MessageBox.Show(
                    isEn ? "Please select a reviewer row from the list." : "Vui lòng chọn một dòng chuyên gia phản biện trong danh sách.",
                    isEn ? "Notification" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void BtnBatchRemind_Click(object? sender, EventArgs e)
        {
            var allReviews = PhanBienService.GetAllPhanCong(null) ?? new();
            var overdueList = allReviews.Where(pc =>
                pc.TrangThai != "Đã đánh giá" && pc.TrangThai != "Hoàn thành" && pc.TrangThai != "Từ chối phản biện" && pc.TrangThai != "Đã hủy" &&
                (pc.TrangThai == "Quá hạn" ||
                 (pc.TrangThai == "Chờ phản hồi" && pc.HanPhanHoi.HasValue && pc.HanPhanHoi.Value.Date < TimeZoneHelper.VietnamToday) ||
                 (pc.HanHoanThanh.HasValue && pc.HanHoanThanh.Value.Date < TimeZoneHelper.VietnamToday))
            ).ToList();

            if (overdueList.Count == 0)
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en"
                        ? "There are currently no overdue reviews in the system."
                        : "Hiện tại không có chuyên gia nào bị quá hạn phản biện hoặc phản hồi lời mời.",
                    "JST HUIT",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            var previewLines = overdueList.Take(8).Select(pc =>
            {
                var days = (pc.TrangThai == "Chờ phản hồi" && pc.HanPhanHoi.HasValue)
                    ? Math.Abs((TimeZoneHelper.VietnamToday - pc.HanPhanHoi.Value.Date).Days)
                    : (pc.HanHoanThanh.HasValue ? Math.Abs((TimeZoneHelper.VietnamToday - pc.HanHoanThanh.Value.Date).Days) : 0);
                string stage = pc.TrangThai == "Chờ phản hồi"
                    ? (LanguageService.CurrentLanguage == "en" ? "awaiting response" : "chờ trả lời")
                    : (LanguageService.CurrentLanguage == "en" ? "pending evaluation" : "chưa nộp bài");
                string overdueText = LanguageService.CurrentLanguage == "en" ? $"overdue by {days} days" : $"quá hạn {days} ngày";
                return LanguageService.CurrentLanguage == "en"
                    ? $"• {pc.TenPhanBien} - Paper: JST-{pc.MaBaiBao:D4} ({stage}, {overdueText})"
                    : $"• {pc.TenPhanBien} - Bài: JST-{pc.MaBaiBao:D4} ({stage}, {overdueText})";
            }).ToList();

            if (overdueList.Count > 8)
            {
                previewLines.Add(LanguageService.CurrentLanguage == "en"
                    ? $"... and {overdueList.Count - 8} other overdue assignments."
                    : $"... và còn {overdueList.Count - 8} phân công quá hạn khác.");
            }

            string confirmMsg = (LanguageService.CurrentLanguage == "en")
                ? $"Found {overdueList.Count} overdue review assignment(s):\n\n{string.Join("\n", previewLines)}\n\nDo you want to send automated reminder notifications/emails to all {overdueList.Count} reviewers?"
                : $"Hệ thống phát hiện {overdueList.Count} phân công phản biện đã quá hạn:\n\n{string.Join("\n", previewLines)}\n\nBạn có muốn gửi email nhắc hạn phản biện đến tất cả {overdueList.Count} chuyên gia này không?";

            if (MessageBox.Show(confirmMsg, LanguageService.CurrentLanguage == "en" ? "Batch Reviewer Reminder · JST HUIT" : "Gửi thư nhắc hạn phản biện đồng loạt · JST HUIT", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            int successCount = 0;
            var oldCursor = Cursor.Current;
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                foreach (var pc in overdueList)
                {
                    try
                    {
                        var res = JournalApiClient.Post($"/api/editorial-articles/assignments/{pc.MaPhanCong}/remind", new { });
                        if (res.HasValue && res.Value.ValueKind == System.Text.Json.JsonValueKind.Object)
                        {
                            bool isSuccess = false;
                            if (res.Value.TryGetProperty("success", out var propSuccess))
                            {
                                isSuccess = propSuccess.ValueKind == System.Text.Json.JsonValueKind.True;
                            }
                            else if (res.Value.TryGetProperty("status", out var propStatus))
                            {
                                isSuccess = string.Equals(propStatus.GetString(), "success", StringComparison.OrdinalIgnoreCase) ||
                                            string.Equals(propStatus.GetString(), "ok", StringComparison.OrdinalIgnoreCase);
                            }
                            if (isSuccess)
                            {
                                successCount++;
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            }
            finally
            {
                Cursor.Current = oldCursor;
            }

            MessageBox.Show(
                LanguageService.CurrentLanguage == "en"
                    ? $"Successfully dispatched reminders to {successCount}/{overdueList.Count} overdue reviewers."
                    : $"Đã gửi thông báo nhắc hạn thành công đến {successCount}/{overdueList.Count} chuyên gia phản biện quá hạn.",
                LanguageService.CurrentLanguage == "en" ? "Notification" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void BtnExtend_Click(object? sender, EventArgs e)
        {
            if (ReviewMonitoringService.CanOpen)
            {
                OpenSelectedMonitoringShortcut(remind: false);
                return;
            }
            if (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien pc)
            {
                if (pc.TrangThai == "Đã hủy" || pc.TrangThai == "Từ chối phản biện" || PhanBienService.IsReviewCompleted(pc))
                {
                    string statusDisp = LanguageService.TranslateStatus(pc.TrangThai);
                    MessageBox.Show(
                        LanguageService.CurrentLanguage == "en" ? $"This assignment is in status [{statusDisp}], extension cannot be granted." : $"Phân công này đã ở trạng thái [{pc.TrangThai}], không thể gia hạn.",
                        LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var frmExtend = new FrmGiaHanPhanBienDialog(pc, pc.TieuDeBaiBao);
                if (frmExtend.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    LoadData();
                }
            }
            else
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Please select a review assignment to extend." : "Vui lòng chọn một dòng phân công cần gia hạn.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnDownloadBlind_Click(object? sender, EventArgs e)
        {
            if (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien pc)
            {
                int currentUserId = AuthService.CurrentUser?.MaNguoiDung ?? 0;
                if (!BaiBaoService.KiemTraQuyenTruyCapTapTin(pc.MaBaiBao, currentUserId, out string? denyReason))
                {
                    MessageBox.Show(
                        denyReason ?? (LanguageService.CurrentLanguage == "en" ? "You do not have permission to access this manuscript." : "Bạn không có quyền truy cập bản thảo này."),
                        LanguageService.CurrentLanguage == "en" ? "Access Denied" : "Từ chối truy cập",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                var baiBao = BaiBaoService.GetBaiBaoById(pc.MaBaiBao);
                var files = PhanBienService.GetTapTinChoPhanBien(pc.MaBaiBao, pc.SoVong);
                var blindFile = files.Find(f => f.LoaiTapTin.Contains("ẩn danh", StringComparison.OrdinalIgnoreCase))
                                ?? (files.Count > 0 ? files[0] : null);

                bool isEnBlind = LanguageService.CurrentLanguage == "en";
                using var sfd = new SaveFileDialog
                {
                    Title = isEnBlind ? "Save Anonymized Manuscript (Double-Blind Peer Review) · JST" : "Lưu file bản thảo ẩn danh (Quy chế Phản biện kín hai chiều) · JST",
                    FileName = $"BanThao_AnDanh_JST_{pc.MaBaiBao:D4}_Vong{pc.SoVong}.html",
                    Filter = isEnBlind ? "HTML Document (*.html)|*.html|All files (*.*)|*.*" : "Tài liệu HTML (*.html)|*.html|Tất cả file (*.*)|*.*"
                };

                if (sfd.ShowDialog(FindForm()) == DialogResult.OK)
                {
                    try
                    {
                        if (blindFile != null && !string.IsNullOrWhiteSpace(blindFile.DuongDan) && System.IO.File.Exists(blindFile.DuongDan) && System.IO.Path.GetExtension(sfd.FileName).Equals(System.IO.Path.GetExtension(blindFile.DuongDan), StringComparison.OrdinalIgnoreCase))
                        {
                            System.IO.File.Copy(blindFile.DuongDan, sfd.FileName, true);
                        }
                        else
                        {
                            string html = GenerateBlindManuscriptHtml(baiBao, pc, blindFile);
                            System.IO.File.WriteAllText(sfd.FileName, html, System.Text.Encoding.UTF8);
                        }

                        string askMsg = isEnBlind
                            ? $"Anonymized manuscript successfully saved to:\n{sfd.FileName}\n\n• Status: Author identification and affiliation details have been fully removed according to double-blind peer review standards.\n\nDo you want to open this manuscript file now?"
                            : $"Đã lưu bản thảo ẩn danh thành công tại:\n{sfd.FileName}\n\n• Tình trạng: Đã ẩn thông tin tác giả và đơn vị công tác.\n\nBạn muốn mở file này?";
                        string askTitle = isEnBlind ? "Anonymized Manuscript Exported" : "Xuất bản thảo ẩn danh thành công";

                        var ask = MessageBox.Show(askMsg, askTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Information);

                        if (ask == DialogResult.Yes)
                        {
                            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = sfd.FileName,
                                UseShellExecute = true
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        string errSaveMsg = (isEnBlind ? "Error saving manuscript file: " : "Lỗi khi lưu file bản thảo: ") + ex.Message;
                        string errSaveTitle = isEnBlind ? "File Save Error" : "Lỗi lưu file";
                        MessageBox.Show(errSaveMsg, errSaveTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Please select a review assignment from the list to download the anonymized manuscript." : "Vui lòng chọn một dòng phân công phản biện từ danh sách để tải bản thảo ẩn danh.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string GenerateBlindManuscriptHtml(BaiBao? baiBao, PhanCongPhanBien pc, TapTinBaiBao? file)
        {
            string tieuDeVn = System.Net.WebUtility.HtmlEncode(baiBao?.TieuDe ?? pc.TieuDeBaiBao ?? "BẢN THẢO BÀI BÁO KHOA HỌC");
            string tieuDeEn = System.Net.WebUtility.HtmlEncode(baiBao?.TieuDeTiengAnh ?? "ANONYMIZED MANUSCRIPT FOR DOUBLE-BLIND REVIEW");
            string chuyenNganh = System.Net.WebUtility.HtmlEncode(baiBao?.TenChuyenNganh ?? "Khoa học và Công nghệ");
            string tomTat = System.Net.WebUtility.HtmlEncode(baiBao?.TomTat ?? "Bản thảo nghiên cứu khoa học.");
            string tuKhoa = System.Net.WebUtility.HtmlEncode(baiBao?.TuKhoa ?? "Nghiên cứu, Thực nghiệm, Khoa học");
            string hanReview = pc.HanHoanThanh.HasValue ? pc.HanHoanThanh.Value.ToString("dd/MM/yyyy") : "Theo quy chế chung";
            string tenFile = file != null ? System.Net.WebUtility.HtmlEncode(file.TenTapTin) : "BanThao_Goc.docx";

            return $@"<!DOCTYPE html>
<html lang='vi'>
<head>
    <meta charset='UTF-8'>
    <title>Bản thảo ẩn danh - JST-{pc.MaBaiBao:D4} (Vòng {pc.SoVong})</title>
    <style>
        body {{
            font-family: 'Times New Roman', Times, serif;
            line-height: 1.6;
            margin: 0;
            padding: 40px 20px;
            background-color: #f8fafc;
            color: #0f172a;
        }}
        .container {{
            max-width: 840px;
            margin: 0 auto;
            background: #ffffff;
            padding: 50px 60px;
            box-shadow: 0 4px 16px rgba(0,0,0,0.06);
            border: 1px solid #e2e8f0;
        }}
        .blind-banner {{
            background: #fef3c7;
            border-left: 5px solid #f59e0b;
            padding: 12px 18px;
            margin-bottom: 30px;
            font-size: 10pt;
            color: #92400e;
        }}
        .header {{
            text-align: center;
            border-bottom: 2px solid #0f172a;
            padding-bottom: 15px;
            margin-bottom: 25px;
        }}
        .journal-name {{
            font-size: 13pt;
            font-weight: bold;
            text-transform: uppercase;
        }}
        .meta-line {{
            font-size: 10pt;
            color: #64748b;
            margin-top: 5px;
        }}
        h1.title {{
            font-size: 17pt;
            text-align: center;
            margin: 25px 0 10px 0;
            line-height: 1.35;
        }}
        h2.title-en {{
            font-size: 12.5pt;
            text-align: center;
            font-style: italic;
            color: #475569;
            margin: 0 0 25px 0;
        }}
        .blind-authors {{
            text-align: center;
            background: #f1f5f9;
            padding: 10px;
            border-radius: 4px;
            font-style: italic;
            color: #64748b;
            font-size: 10pt;
            margin-bottom: 25px;
        }}
        .section {{
            margin-top: 20px;
        }}
        .sec-head {{
            font-weight: bold;
            font-size: 11pt;
            text-transform: uppercase;
            border-bottom: 1px solid #cbd5e1;
            padding-bottom: 4px;
            margin-bottom: 8px;
        }}
        .content {{
            font-size: 11pt;
            text-align: justify;
        }}
        .footer-note {{
            margin-top: 40px;
            padding-top: 15px;
            border-top: 1px solid #e2e8f0;
            font-size: 9.5pt;
            color: #64748b;
            text-align: center;
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='blind-banner'>
            <strong>PHẢN BIỆN ẨN DANH TÁC GIẢ VÀ NGƯỜI PHẢN BIỆN:</strong><br>
            Tài liệu đã ẩn thông tin tác giả và đơn vị công tác để phản biện độc lập. Người phản biện cần giữ kín nội dung bài.
        </div>
        <div class='header'>
            <div class='journal-name'>TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ - TRƯỜNG ĐẠI HỌC CÔNG THƯƠNG THÀNH PHỐ HỒ CHÍ MINH</div>
            <div class='meta-line'>Bản thảo thẩm định khoa học · Mã hồ sơ: <strong>JST-{pc.MaBaiBao:D4}</strong> · Vòng đánh giá: <strong>Vòng {pc.SoVong}</strong></div>
        </div>

        <h1 class='title'>{tieuDeVn}</h1>
        <h2 class='title-en'>{tieuDeEn}</h2>

        <div class='blind-authors'>
            [Danh tính tác giả và đơn vị công tác đã được ẩn danh theo quy chế tòa soạn]
        </div>

        <div class='section'>
            <div class='sec-head'>1. TÓM TẮT BẢN THẢO</div>
            <div class='content'>{tomTat}</div>
        </div>

        <div class='section'>
            <div class='sec-head'>2. TỪ KHÓA</div>
            <div class='content'>{tuKhoa}</div>
        </div>

        <div class='section'>
            <div class='sec-head'>3. THÔNG TIN HỒ SƠ PHẢN BIỆN</div>
            <div class='content'>
                • Chuyên ngành phù hợp: <strong>{chuyenNganh}</strong><br>
                • File nguồn đối chiếu: <strong>{tenFile}</strong><br>
                • Thời hạn hoàn thành thẩm định: <strong>{hanReview}</strong>
            </div>
        </div>

        <div class='footer-note'>
            © Tạp chí Khoa học và Công nghệ - HUIT · Bản in phục vụ công tác phản biện kín nội bộ.
        </div>
    </div>
</body>
</html>";
        }

        private void BtnAcceptReview_Click(object? sender, EventArgs e)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien pc)
            {
                if (pc.TrangThai == "Đã đánh giá" || pc.TrangThai == "Hoàn thành")
                {
                    MessageBox.Show(
                        isEn ? "This assignment evaluation has already been completed." : "Phân công này đã được đánh giá hoàn tất.",
                        isEn ? "Notification" : "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                if (pc.TrangThai == "Đang phản biện" || pc.TrangThai == "Đồng ý phản biện")
                {
                    MessageBox.Show(
                        isEn ? $"Reviewer {pc.TenPhanBien} is currently reviewing this manuscript." : $"Chuyên gia {pc.TenPhanBien} hiện đang trong tiến trình thẩm định bài báo này.",
                        isEn ? "Notification" : "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    return;
                }

                string confirmPrompt = isEn
                    ? $"CONFIRM REVIEW INVITATION ACCEPTANCE\n\n" +
                      $"• Reviewer: {pc.TenPhanBien}\n" +
                      $"• Manuscript: JST-{pc.MaBaiBao:D4} - {pc.TieuDeBaiBao}\n" +
                      $"• Review Round: Round {pc.SoVong}\n\n" +
                      $"Record that the reviewer has AGREED to accept the invitation to review this manuscript?\nThe assignment status will transition to 'Under Review'."
                    : $"XÁC NHẬN CHẤP NHẬN PHẢN BIỆN\n\n" +
                      $"• Chuyên gia: {pc.TenPhanBien}\n" +
                      $"• Bản thảo: JST-{pc.MaBaiBao:D4} - {pc.TieuDeBaiBao}\n" +
                      $"• Vòng thẩm định: Vòng {pc.SoVong}\n\n" +
                      $"Ghi nhận chuyên gia ĐỒNG Ý nhận lời mời thẩm định bài báo này?\nTrạng thái phân công sẽ chuyển sang 'Đang phản biện'.";

                var dr = MessageBox.Show(
                    confirmPrompt,
                    isEn ? "Record Reviewer Accepted · JST HUIT" : "Ghi nhận chấp nhận phản biện · JST HUIT",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (dr == DialogResult.Yes)
                {
                    bool ok = PhanBienService.ChapNhanPhanBien(pc.MaPhanCong);
                    if (ok)
                    {
                        MessageBox.Show(
                            isEn ? $"Recorded reviewer {pc.TenPhanBien} acceptance successfully!\nAssignment status updated to 'Under Review'." : $"Đã ghi nhận chuyên gia {pc.TenPhanBien} chấp nhận phản biện thành công!\nTrạng thái hồ sơ đã chuyển sang 'Đang phản biện'.",
                            isEn ? "Success" : "Thành công",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show(
                            isEn ? "An error occurred while updating review status." : "Có lỗi xảy ra khi cập nhật trạng thái phản biện.",
                            isEn ? "Error" : "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show(
                    isEn ? "Please select a review assignment row to confirm acceptance." : "Vui lòng chọn một dòng phân công cần xác nhận chấp nhận phản biện.",
                    isEn ? "Notification" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void BtnReassignRound2_Click(object? sender, EventArgs e)
        {
            if (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien pc && pc.MaPhanCong > 0)
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                string prompt = isEn
                    ? $"REASSIGN REVIEWER FOR ROUND 2\n\n" +
                      $"• Reviewer: {pc.TenPhanBien}\n" +
                      $"• Manuscript: JST-{pc.MaBaiBao:D4}\n\n" +
                      $"Create a Round 2 review assignment for this reviewer?"
                    : $"TÁI THẨM ĐỊNH VÒNG 2\n\n" +
                      $"• Chuyên gia: {pc.TenPhanBien}\n" +
                      $"• Bản thảo: JST-{pc.MaBaiBao:D4}\n\n" +
                      $"Tạo phân công thẩm định Vòng 2 cho chuyên gia này?";

                if (MessageBox.Show(prompt, isEn ? "Confirm Round 2 Reassignment" : "Xác nhận tái thẩm định Vòng 2", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    try
                    {
                        var res = JournalApiClient.Post($"/api/editorial-articles/assignments/{pc.MaPhanCong}/reassign-round2", new { });
                        if (res.HasValue)
                        {
                            MessageBox.Show(
                                isEn ? "Round 2 review assignment created successfully." : "Đã tạo phân công thẩm định Vòng 2 thành công.",
                                isEn ? "Success" : "Thành công",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Information);
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show(JournalApiClient.LastError ?? (isEn ? "Failed to create Round 2 assignment." : "Không thể tạo phân công Vòng 2."), isEn ? "Error" : "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, isEn ? "Error" : "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void BtnCancel_Click(object? sender, EventArgs e)
        {
            if (dgvReviews.CurrentRow?.Tag is not PhanCongPhanBien pc) return;
            bool isEn = LanguageService.CurrentLanguage == "en";
            string prompt = isEn
                ? $"Cancel the assignment for {pc.TenPhanBien}? This does not record a decline on behalf of the reviewer."
                : $"Hủy phân công của {pc.TenPhanBien}? Thao tác này không ghi nhận từ chối thay chuyên gia.";
            if (MessageBox.Show(prompt, isEn ? "Cancel assignment" : "Hủy phân công", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            if (PhanBienService.XoaPhanCong(pc.MaPhanCong)) { QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, isEn ? "Review assignment cancelled." : "Đã hủy phân công phản biện."); LoadData(); }
            else MessageBox.Show(PhanBienService.LastError, isEn ? "Error" : "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
