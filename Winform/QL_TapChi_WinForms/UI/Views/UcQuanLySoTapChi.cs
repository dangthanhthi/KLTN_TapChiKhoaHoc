using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public enum IssueTabMode
    {
        AllIssues,
        PendingPublish
    }

    public partial class UcQuanLySoTapChi : UserControl
    {
        private IssueTabMode _currentTab = IssueTabMode.AllIssues;
        private List<SoTapChi> _allIssuesCache = new();
        private int _targetIssueId = 0;
        private List<BaiBao> _articlesCache = new();
        private int _loadVersion;
        private bool _isLoadingIssues;
        private bool _deleteIssueInProgress;
        private string? _issueLoadError;
        public Task<bool> OpenIssueReleaseAsync(int id) => QL_TapChi_WinForms.UI.Workflow.IssueReleaseHost.OpenAsync(this, id, () => { if(!IsDisposed)LoadIssues(); });
        private ModernButton _btnPreparation = null!;
        public Task<bool> OpenIssuePreparationAsync(int id, int? articleId = null) => QL_TapChi_WinForms.UI.Workflow.IssuePreparationHost.OpenAsync(this, id, articleId, () => { if (!IsDisposed) LoadIssues(); });
        private readonly ToolTip _toolTip = new ToolTip();

        public UcQuanLySoTapChi()
        {
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            _btnPreparation = btnPreparation;
            SetupCustomEvents();
            ConfigureLayout();
            ConfigureReceivedIssueLayout();

            if (!DesignMode)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
                AuthService.OnRoleModeChanged += ApplyPermissions;
            }
        }

        private void SetupCustomEvents()
        {
            pnlToolbar.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
            };

            pnlTopGrid.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlTopGrid.Width - 1, pnlTopGrid.Height - 1);
            };

            pnlBottomGrid.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawRectangle(p, 0, 0, pnlBottomGrid.Width - 1, pnlBottomGrid.Height - 1);
            };

            pnlSubHeader.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor);
                e.Graphics.DrawLine(p, 0, pnlSubHeader.Height - 1, pnlSubHeader.Width, pnlSubHeader.Height - 1);
            };

            btnAdd.Click += async (s, e) =>
            {
                if (_isLoadingIssues || AuthService.CurrentWorkRole != JournalWorkRole.Editor) return;
                var pin = new NguoiDungService.SelfProfilePin();
                using var frm = new FrmSoTapChiDialog();
                if (frm.ShowDialog(FindForm()) != DialogResult.OK || !pin.IsCurrent) return;
                if (frm.SavedIssueId is int createdId && createdId > 0)
                {
                    _targetIssueId = createdId;
                    LoadIssues();
                    await OpenIssuePreparationAsync(createdId);
                }
                else LoadIssues();
            };

            btnTabAllIssues.Click += (s, e) => SwitchTab(IssueTabMode.AllIssues);
            btnTabPendingPublish.Click += (s, e) => SwitchTab(IssueTabMode.PendingPublish);
            btnRefresh.Click += (s, e) => LoadIssues();

            // Search and Filters
            txtSearch.TextChanged += (s, e) => { PopulateIssuesGrid(); UpdateFilterToggleState(); };
            btnToggleFilters.Click += (s, e) => ToggleAdvancedFilters();
            btnResetFilter.Click += (s, e) => ResetFilters();
            cboYear.SelectedIndexChanged += (s, e) => { if (!_syncingIssueFilters) { PopulateIssuesGrid(); UpdateFilterToggleState(); } };
            cboStatus.SelectedIndexChanged += (s, e) => { if (!_syncingIssueFilters) { PopulateIssuesGrid(); UpdateFilterToggleState(); } };

            // Issue actions
            btnEdit.Click += BtnEdit_Click;
            btnSubmitApproval.Click += BtnSubmitApproval_Click;
            btnPublish.Click += BtnPublishIssue_Click;
            btnDelete.Click += BtnDeleteIssue_Click;
            btnViewTOC.Click += BtnViewTOC_Click;
            btnExportCsv.Click += (s, e) => DataExportHelper.ExportToCsv(dgvIssues, "JST_DanhSachSoTapChi", "DANH SÁCH SỐ TẠP CHÍ - TÒA SOẠN JST");
            _btnPreparation.Click += async (s, e) =>
            {
                if (CanUseSelectedIssue() && AuthService.CurrentWorkRole == JournalWorkRole.Editor
                    && dgvIssues.CurrentRow?.Tag is SoTapChi issue)
                {
                    await OpenIssuePreparationAsync(issue.MaSoTapChi);
                }
            };

            // Article actions
            btnArticleAdd.Click += BtnArticleAdd_Click;
            btnArticleEdit.Click += BtnArticleEdit_Click;
            btnArticleRemove.Click += BtnArticleRemove_Click;
            btnArticleDetail.Click += BtnArticleDetail_Click;
            btnArticleExportCsv.Click += (s, e) => DataExportHelper.ExportToCsv(dgvArticlesInIssue, "JST_BaiBaoTheoSo", "DANH SÁCH BÀI BÁO THEO SỐ TẠP CHÍ - TÒA SOẠN JST");

            // Grid events
            dgvIssues.SelectionChanged += DgvIssues_SelectionChanged;
            dgvIssues.CurrentCellChanged += DgvIssues_SelectionChanged;
            dgvIssues.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OpenDefaultSelectedIssue();
            };
            dgvIssues.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = e.SuppressKeyPress = true;
                    OpenDefaultSelectedIssue();
                }
            };
            dgvIssues.CellClick += async (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvIssues.Columns[e.ColumnIndex].Name == "colAction")
                {
                    if (dgvIssues.Rows[e.RowIndex].Tag is SoTapChi so)
                    {
                        await ExecuteIssueActionAsync(so);
                    }
                }
            };
            dgvIssues.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvIssues.Columns[e.ColumnIndex].Name == "colAction")
                    dgvIssues.Cursor = Cursors.Hand;
                else
                    dgvIssues.Cursor = Cursors.Default;
            };

            dgvArticlesInIssue.SelectionChanged += (s, e) => UpdateControlsStateForCurrentRow();
            dgvArticlesInIssue.CurrentCellChanged += (s, e) => UpdateControlsStateForCurrentRow();
            dgvArticlesInIssue.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (e.ColumnIndex >= 0 && dgvArticlesInIssue.Columns[e.ColumnIndex].Name == "TinhTrang")
                    await OpenSelectedIssueArticleWorkAsync();
                else BtnArticleDetail_Click(s, e);
            };
            dgvArticlesInIssue.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = e.SuppressKeyPress = true;
                    BtnArticleDetail_Click(s, e);
                }
            };
            dgvArticlesInIssue.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvArticlesInIssue.Columns[e.ColumnIndex].Name == "colAction")
                {
                    BtnArticleDetail_Click(s, e);
                }
            };
            dgvArticlesInIssue.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvArticlesInIssue.Columns[e.ColumnIndex].Name == "colAction")
                    dgvArticlesInIssue.Cursor = Cursors.Hand;
                else
                    dgvArticlesInIssue.Cursor = Cursors.Default;
            };
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (!RecreatingHandle) ReleaseIssueSubscriptions();
            base.OnHandleDestroyed(e);
        }

        private void ApplyLanguage()
        {
            if (IsDisposed) return;
            bool isEn = LanguageService.CurrentLanguage == "en";
            lblTitle.Text = (_currentTab == IssueTabMode.PendingPublish)
                ? (isEn ? "Issues awaiting approval / release" : "Số tạp chí chờ duyệt / phát hành")
                : (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief
                    ? (isEn ? "Issue Release Approval" : "Duyệt phát hành số")
                    : (LanguageService.Get("Issues_Title") ?? (isEn ? "Journal Issue Management" : "Số tạp chí")));

            lblYear.Text = isEn ? "Year:" : "Năm:";
            lblStatus.Text = isEn ? "Status:" : "Trạng thái:";

            btnAdd.Text = LanguageService.Get("Issues_BtnAdd") ?? (isEn ? "Prepare New Issue" : "Tạo số mới");
            btnRefresh.Text = LanguageService.Get("Refresh") ?? (isEn ? "Refresh" : "Làm mới");
            btnResetFilter.Text = isEn ? "Clear filters" : "Bỏ lọc";
            FilterButtonStyle.Apply(btnResetFilter);

            btnEdit.Text = isEn
                ? (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? "View Details" : "Edit Issue")
                : (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? "Xem thông tin" : "Sửa thông tin số");
            btnSubmitApproval.Text = isEn ? "Release dossier" : "Hồ sơ phát hành";
            btnPublish.Text = isEn ? "Review release dossier" : "Duyệt hồ sơ phát hành";
            btnDelete.Text = isEn ? "Delete draft issue" : "Xóa số nháp";
            btnViewTOC.Text = isEn ? "Table of contents" : "Mục lục số báo";
            btnExportCsv.Text = isEn ? "Export Excel / CSV" : "Xuất Excel / CSV";

            btnArticleAdd.Text = LanguageService.Get("Issues_BtnAddArticle") ?? (isEn ? "+ Add Manuscript" : "+ Thêm bài vào số");
            btnArticleEdit.Text = LanguageService.Get("Issues_BtnEditPage") ?? (isEn ? "Edit Pages and DOI" : "Sửa trang và DOI");
            btnArticleRemove.Text = LanguageService.Get("Issues_BtnRemoveArticle") ?? (isEn ? "Remove Manuscript" : "Gỡ bài khỏi số");
            btnArticleDetail.Text = LanguageService.Get("Issues_BtnViewDetail") ?? (isEn ? "View Details" : "Xem hồ sơ bài");
            btnArticleExportCsv.Text = isEn ? "Export Excel / CSV" : "Xuất Excel / CSV";

            UpdateTabCounts();
            UpdateTabStyles();
            UpdateReceivedIssueColumnLabels();
            UpdateFilterToggleState();
            ApplyPermissions();
            UpdateGridLocalizedText();
            UpdateIssueNotice();
            UpdateReceivedIssueColumnLabels();
            PopulateFilterDropdowns();
            ArrangeReceivedIssueLayout();
        }

        private void UpdateGridLocalizedText()
        {
            if (dgvIssues.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvIssues.Rows)
                {
                    if (row.Tag is SoTapChi so)
                    {
                        if (dgvIssues.Columns["TenSo"] != null) row.Cells["TenSo"].Value = so.TenSoSach;
                        if (dgvIssues.Columns["TrangThai"] != null) row.Cells["TrangThai"].Value = LanguageService.TranslateStatus(so.TrangThai);
                        if (dgvIssues.Columns["SoLuongBai"] != null)
                        {
                            row.Cells["SoLuongBai"].Value = so.SoLuongBai > 0
                                ? (LanguageService.CurrentLanguage == "vi" ? $"{so.SoLuongBai} bài" : $"{so.SoLuongBai} articles")
                                : (LanguageService.CurrentLanguage == "vi" ? "0 bài" : "0");
                        }
                    }
                }
            }

            if (dgvArticlesInIssue.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvArticlesInIssue.Rows)
                {
                    if (row.Tag is BaiBao b)
                    {
                        if (dgvArticlesInIssue.Columns["ChuyenNganh"] != null)
                            row.Cells["ChuyenNganh"].Value = LanguageService.TranslateField(b.TenChuyenNganh);
                    }
                }
            }
        }

        public void ApplyPermissions()
        {
            if (_issueSourceGeneration >= 0 && (!IssueActorCurrent || !_issueReads.HasSource))
            {
                ++_loadVersion; _isLoadingIssues=false; _issueSourceGeneration=-1;
                _allIssuesCache=new();_articlesCache=new();
                dgvIssues.Rows.Clear();dgvIssues.CurrentCell=null;
                dgvArticlesInIssue.Rows.Clear();dgvArticlesInIssue.CurrentCell=null;
                _targetIssueId=0;_selectedArticleId=null;
            }
            UpdateControlsStateForCurrentRow();
        }

        private void AdjustIssueColumns() => dgvIssues.PerformLayout();

        private void AdjustArticleInIssueColumns() => dgvArticlesInIssue.PerformLayout();

        private string GetIssueEmptyMessage()
        {
            bool en = LanguageService.CurrentLanguage == "en";
            if (_isLoadingIssues) return en ? "Loading journal issues…" : "Đang tải số tạp chí…";
            if (_issueLoadError != null) return _issueLoadError;
            if (_allIssuesCache.Count == 0)
                return en ? "No journal issues yet. An editor needs to create an issue and submit its release dossier."
                    : "Chưa có số tạp chí. Biên tập viên cần tạo số và trình hồ sơ phát hành.";
            if (_currentTab == IssueTabMode.PendingPublish && !_allIssuesCache.Any(IsPendingIssueState))
                return en ? "No issues awaiting approval / release. An editor needs to prepare an issue and submit its release dossier. Select All issues to view other issues."
                    : "Chưa có số chờ duyệt / phát hành. Biên tập viên cần chuẩn bị số và trình hồ sơ phát hành. Chọn Tất cả số để xem các số khác.";
            return en ? "No issues match the current filters. Check the search text and the year / status filters."
                : "Không có số phù hợp với bộ lọc. Kiểm tra từ khóa tìm kiếm và bộ lọc năm / trạng thái.";
        }

        private void UpdateIssueNotice()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            string? message = _isLoadingIssues ? (isEn ? "Loading issues…" : "Đang tải số tạp chí…")
                : _issueLoadError != null ? _issueLoadError
                : dgvIssues.Rows.Count == 0 ? GetIssueEmptyMessage()
                : dgvIssues.CurrentRow?.Tag is not SoTapChi ? (isEn ? "Select an issue above to view articles." : "Chọn số tạp chí ở bảng trên để xem bài báo.")
                : dgvArticlesInIssue.Rows.Count == 0 ? LanguageService.Get("Issues_EmptyNotice")
                : null;
            lblEmptyNotice.Text = message ?? "";
            lblEmptyNotice.Visible = false;
            dgvArticlesInIssue.Invalidate();
        }

        private static bool IsPendingIssueState(SoTapChi issue) =>
            IssueWorkflowPolicy.GetStage(issue.TrangThai) == IssueWorkflowStage.PendingApproval;

        private static (List<SoTapChi> Issues, List<BaiBao> Articles) ReadIssueData() => ReadIssueDataAsync().GetAwaiter().GetResult();

        private static async Task<(List<SoTapChi> Issues, List<BaiBao> Articles)> ReadIssueDataAsync(bool enrich = true)
        {
            if (AuthService.CurrentWorkRole is not (JournalWorkRole.Editor or JournalWorkRole.EditorInChief))
                throw new InvalidOperationException("Không được mở danh sách số tạp chí.");
            var issueRead = JournalApiClient.GetReadAsync("/api/desktop-editorial/issues");
            var articleRead = JournalApiClient.GetReadAsync("/api/desktop-editorial/articles?inIssueOnly=true");
            await Task.WhenAll(issueRead, articleRead).ConfigureAwait(false);
            var options = new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web);
            T Read<T>(JournalApiClient.ReadResponse result) where T : class => result.Value.HasValue && result.Error == null
                ? System.Text.Json.JsonSerializer.Deserialize<T>(result.Value.Value.GetRawText(), options)
                    ?? throw new InvalidOperationException("Chưa tải được dữ liệu số tạp chí.")
                : throw new InvalidOperationException(result.Error ?? "Chưa tải được dữ liệu số tạp chí.");
            var issues = Read<List<SoTapChi>>(issueRead.Result);
            var articles = Read<List<BaiBao>>(articleRead.Result);
            if (enrich) await Task.Run(() => EnrichIssueWork(issues, articles)).ConfigureAwait(false);
            return (issues, articles);
        }

        private static void EnrichIssueWork(List<SoTapChi> issues, List<BaiBao> articles)
        {
            WorkflowListService.EnrichArticles(articles);
            WorkflowListService.EnrichIssues(issues);
            WorkflowListService.EnrichIssueArticles(articles);
        }

        // The first load shows the lists as soon as they arrive; the "needs attention" text is added
        // once the per-item work states have been read.
        private async Task ApplyIssueWorkStatesAsync(List<SoTapChi> issues, List<BaiBao> articles, Func<bool> current)
        {
            try
            {
                await Task.Run(() => EnrichIssueWork(issues, articles));
                if (!current() || !ReferenceEquals(_allIssuesCache, issues)) return;
                QueueIssueRowSizing();
                DgvIssues_SelectionChanged(null, EventArgs.Empty);
                dgvIssues.Invalidate();
                UpdateIssueNotice();
            }
            catch (Exception) { }
        }

        private Task? _issueLoadTask;
        private NguoiDungService.SelfProfilePin? _issueLoadPin;
        private (long Session, long Revision, JournalWorkRole Role, int? Actor) _issueLoadIdentity;
        public Task LoadIssuesAsync()
        {
            if (_issueReads.HasSource && IssueActorCurrent)
                return _issueReads.RunAsync(true, RefreshIssueSourceAsync);
            var identity = (JournalApiClient.CurrentSessionGeneration, JournalApiClient.CurrentDataRevision,
                AuthService.CurrentWorkRole, AuthService.CurrentUser?.MaNguoiDung);
            if (_issueLoadTask is { IsCompleted: false } && _issueLoadPin?.IsCurrent == true && _issueLoadIdentity == identity) return _issueLoadTask;
            _issueLoadIdentity = identity;
            _issueLoadPin = new NguoiDungService.SelfProfilePin();
            return _issueLoadTask = LoadIssuesCoreAsync();
        }

        private async Task LoadIssuesCoreAsync()
        {
            using var fresh = JournalApiClient.FreshCollectionReads();
            int version = ++_loadVersion;
            if(_issueSourceGeneration>=0&&!IssueSourceIdentityCurrent)_targetIssueId=0;
            long session = JournalApiClient.CurrentSessionGeneration;
            long dataRevision=JournalApiClient.CurrentDataRevision;
            var role = AuthService.CurrentWorkRole;
            var pin = new NguoiDungService.SelfProfilePin();
            int? actor = AuthService.CurrentUser?.MaNguoiDung;
            bool Current() => !IsDisposed && pin.IsCurrent && version == _loadVersion && session == JournalApiClient.CurrentSessionGeneration
                && role == AuthService.CurrentWorkRole && actor == AuthService.CurrentUser?.MaNguoiDung
                && dataRevision==JournalApiClient.CurrentDataRevision;
            if (_targetIssueId <= 0 && dgvIssues.CurrentRow?.Tag is SoTapChi selected) _targetIssueId = selected.MaSoTapChi;
            _restoreIssueId=(dgvIssues.CurrentRow?.Tag as SoTapChi)?.MaSoTapChi;
            _restoreIssueArticleId=(dgvArticlesInIssue.CurrentRow?.Tag as BaiBao)?.MaBaiBao;
            _selectedArticleId=_restoreIssueArticleId ?? _selectedArticleId;
            _allIssuesCache = new(); _articlesCache = new();
            dgvIssues.Rows.Clear(); dgvIssues.CurrentCell = null;
            dgvArticlesInIssue.Rows.Clear(); dgvArticlesInIssue.CurrentCell = null;
            _selectedArticleId=(dgvArticlesInIssue.CurrentRow?.Tag as BaiBao)?.MaBaiBao ?? _selectedArticleId;
            UpdateControlsStateForCurrentRow();
            btnRefresh.Enabled = false;
            UseWaitCursor = true;
            _isLoadingIssues = true;
            _issueLoadError = null;
            UpdateIssueNotice();
            try
            {
                await System.Threading.Tasks.Task.Yield();
                var data = await ReadIssueDataAsync(enrich: false);
                if (!Current()) return;
                _issueDataRevision=dataRevision;_issueSourceGeneration=session;_issueSourceRole=role;_issueSourceActor=actor;
                _allIssuesCache = data.Issues;
                _articlesCache = data.Articles;
                _issueReads.Confirm();
                _ = ApplyIssueWorkStatesAsync(data.Issues, data.Articles, Current);

                PopulateFilterDropdowns();
                UpdateTabCounts();
                UpdateTabStyles();
                PopulateIssuesGrid();
                ApplyPermissions();
            }
            catch (Exception)
            {
                if (Current())
                {
                    _issueLoadError = LanguageService.CurrentLanguage == "en" ? "Unable to load issues. Please refresh." : "Chưa tải được số tạp chí. Vui lòng làm mới.";
                }
            }
            finally
            {
                if (!IsDisposed && version == _loadVersion)
                {
                    _isLoadingIssues = false;
                    UpdateIssueNotice();
                    btnRefresh.Enabled = true;
                    UseWaitCursor = false;
                    UpdateControlsStateForCurrentRow();
                }
            }
        }

        public void LoadIssues()
        {
            _ = LoadIssuesAsync();
        }

        public void LoadIssuesSync()
        {
            int version = ++_loadVersion;
            if(_issueSourceGeneration>=0&&!IssueSourceIdentityCurrent)_targetIssueId=0;
            long session = JournalApiClient.CurrentSessionGeneration;
            long dataRevision=JournalApiClient.CurrentDataRevision;
            var role = AuthService.CurrentWorkRole;
            int? actor = AuthService.CurrentUser?.MaNguoiDung;
            bool Current() => !IsDisposed && version == _loadVersion && session == JournalApiClient.CurrentSessionGeneration
                && role == AuthService.CurrentWorkRole && actor == AuthService.CurrentUser?.MaNguoiDung
                && dataRevision==JournalApiClient.CurrentDataRevision;
            if (_targetIssueId <= 0 && dgvIssues.CurrentRow?.Tag is SoTapChi selected) _targetIssueId = selected.MaSoTapChi;
            _selectedArticleId=(dgvArticlesInIssue.CurrentRow?.Tag as BaiBao)?.MaBaiBao ?? _selectedArticleId;
            _allIssuesCache = new(); _articlesCache = new();
            dgvIssues.Rows.Clear(); dgvIssues.CurrentCell = null;
            dgvArticlesInIssue.Rows.Clear(); dgvArticlesInIssue.CurrentCell = null;
            _selectedArticleId=(dgvArticlesInIssue.CurrentRow?.Tag as BaiBao)?.MaBaiBao ?? _selectedArticleId;
            UpdateControlsStateForCurrentRow();
            btnRefresh.Enabled = false;
            _isLoadingIssues = true;
            _issueLoadError = null;
            UpdateIssueNotice();
            try
            {
                var data = ReadIssueData();
                if (!Current()) return;
                _issueDataRevision=dataRevision;_issueSourceGeneration=session;_issueSourceRole=role;_issueSourceActor=actor;
                _allIssuesCache = data.Issues;
                _articlesCache = data.Articles;

                PopulateFilterDropdowns();
                UpdateTabCounts();
                UpdateTabStyles();
                PopulateIssuesGrid();
                ApplyPermissions();
            }
            finally
            {
                _isLoadingIssues = false;
                UpdateIssueNotice();
                btnRefresh.Enabled = true;
                UpdateControlsStateForCurrentRow();
            }
        }

        private void UpdateTabCounts()
        {
            int allCount = _allIssuesCache.Count;
            int pendingCount = _allIssuesCache.Count(s => IsPendingIssueState(s));

            btnTabAllIssues.Text = LanguageService.CurrentLanguage == "en"
                ? $"All Issues ({allCount})"
                : $"Quản lý số tạp chí ({allCount})";

            btnTabPendingPublish.Text = LanguageService.CurrentLanguage == "en"
                ? $"Awaiting approval / release ({pendingCount})"
                : $"Chờ duyệt / phát hành ({pendingCount})";
        }

        private void UpdateTabStyles()
        {
            bool isAll = (_currentTab == IssueTabMode.AllIssues);

            btnTabAllIssues.NormalColor = isAll ? UITheme.PrimaryDark : Color.White;
            btnTabAllIssues.HoverColor = isAll ? Color.FromArgb(45, 80, 125) : Color.FromArgb(243, 248, 253);
            btnTabAllIssues.PressedColor = isAll ? Color.FromArgb(30, 60, 100) : Color.FromArgb(228, 239, 250);
            btnTabAllIssues.ForeColor = isAll ? Color.White : UITheme.TextPrimary;
            btnTabAllIssues.BorderColor = isAll ? Color.Transparent : Color.FromArgb(203, 213, 225);
            btnTabAllIssues.Font = isAll ? UITheme.FontBodyBold : UITheme.FontBody;

            btnTabPendingPublish.NormalColor = !isAll ? UITheme.PrimaryDark : Color.White;
            btnTabPendingPublish.HoverColor = !isAll ? Color.FromArgb(45, 80, 125) : Color.FromArgb(243, 248, 253);
            btnTabPendingPublish.PressedColor = !isAll ? Color.FromArgb(30, 60, 100) : Color.FromArgb(228, 239, 250);
            btnTabPendingPublish.ForeColor = !isAll ? Color.White : UITheme.TextPrimary;
            btnTabPendingPublish.BorderColor = !isAll ? Color.Transparent : Color.FromArgb(203, 213, 225);
            btnTabPendingPublish.Font = !isAll ? UITheme.FontBodyBold : UITheme.FontBody;
        }

        public void SwitchTab(IssueTabMode mode)
        {
            if (_currentTab == mode && _targetIssueId <= 0 && IssueActorCurrent)
            { ApplyPermissions(); UpdateFilterToggleState(); return; }
            _currentTab = mode;
            UpdateTabStyles();
            PopulateFilterDropdowns();
            PopulateIssuesGrid();
            ApplyPermissions();
            UpdateFilterToggleState();
        }

        public void SetFilterMode(string filter)
        {
            if (string.IsNullOrWhiteSpace(filter))
            {
                SwitchTab(IssueTabMode.AllIssues);
                return;
            }

            if (filter.Equals("PendingPublish", StringComparison.OrdinalIgnoreCase) || filter.Equals("Pending", StringComparison.OrdinalIgnoreCase))
            {
                SwitchTab(IssueTabMode.PendingPublish);
            }
            else
            {
                if (filter.StartsWith("ISSUE-", StringComparison.OrdinalIgnoreCase))
                {
                    int.TryParse(filter.Substring(6), out _targetIssueId);
                }
                else if (int.TryParse(filter, out int id))
                {
                    _targetIssueId = id;
                }
                SwitchTab(IssueTabMode.AllIssues);
            }
        }

        private void PopulateIssuesGrid()
        {
            if (_syncingIssueFilters) return;
            int selectedId = _targetIssueId > 0 ? _targetIssueId : 0;
            _targetIssueId = 0;
            if (selectedId == 0 && dgvIssues.CurrentRow?.Tag is SoTapChi curSo)
            {
                selectedId = curSo.MaSoTapChi;
            }


            var query = _allIssuesCache.AsEnumerable();

            if (_currentTab == IssueTabMode.PendingPublish)
            {
                query = query.Where(s => IsPendingIssueState(s));
                lblTitle.Text = LanguageService.CurrentLanguage == "en"
                    ? "Issues awaiting approval / release"
                    : "Số tạp chí chờ duyệt / phát hành";
            }
            else
            {
                if (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief)
                {
                    lblTitle.Text = LanguageService.CurrentLanguage == "en"
                        ? "Issue Release Approval"
                        : "Duyệt phát hành số";
                }
                else
                {
                    lblTitle.Text = LanguageService.CurrentLanguage == "en"
                        ? "Journal Issue Management"
                        : (LanguageService.Get("Issues_Title") ?? "Số tạp chí");
                }
            }

            // Keyword filter
            string kw = txtSearch?.Text?.Trim() ?? string.Empty;
            if (!string.IsNullOrEmpty(kw))
            {
                query = query.Where(s =>
                    (!string.IsNullOrEmpty(s.TenSoSach) && s.TenSoSach.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (!string.IsNullOrEmpty(s.TenSo) && s.TenSo.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    s.MaSoTapChi.ToString().Contains(kw) ||
                    s.Tap.ToString().Contains(kw) ||
                    s.So.ToString().Contains(kw) ||
                    s.Nam.ToString().Contains(kw) ||
                    (!string.IsNullOrEmpty(s.TrangThai) && s.TrangThai.IndexOf(kw, StringComparison.OrdinalIgnoreCase) >= 0)
                );
            }

            // Year filter
            if (cboYear != null && cboYear.SelectedIndex > 0)
            {
                if (cboYear.SelectedItem is int yr)
                {
                    query = query.Where(s => s.Nam == yr);
                }
                else if (int.TryParse(cboYear.SelectedItem?.ToString(), out int parsedYr))
                {
                    query = query.Where(s => s.Nam == parsedYr);
                }
            }

            // Status filter
            if (cboStatus != null && cboStatus.SelectedIndex > 0)
            {
                if (cboStatus.SelectedItem is IssueStatusFilter selectedStatus)
                {
                    query = query.Where(s => selectedStatus.Matches(s.TrangThai));
                }
            }

            var listToDisplay = query.OrderByDescending(s => s.MaSoTapChi)
                .ToList();

            using var delta = new QL_TapChi_WinForms.UI.Components.GridDeltaUpdate(dgvIssues, _refreshingIssueSource, r => (r.Tag as SoTapChi)?.MaSoTapChi.ToString());

            int selectIndex = -1;
            for (int i = 0; i < listToDisplay.Count; i++)
            {
                var so = listToDisplay[i];
                string countText = so.SoLuongBai > 0
                    ? (LanguageService.CurrentLanguage == "vi" ? $"{so.SoLuongBai} bài" : $"{so.SoLuongBai} articles")
                    : (LanguageService.CurrentLanguage == "vi" ? "0 bài" : "0");

                int idx = delta.Row(so.MaSoTapChi.ToString(), so,
                    $"#STC-{so.MaSoTapChi:D2}",
                    so.TenSoSach,
                    so.Tap,
                    so.So,
                    so.Nam,
                    countText,
                    so.NgayPhatHanh?.ToString("dd/MM/yyyy") ?? "—",
                    WorkflowHandlerText.Resolve(so, LanguageService.CurrentLanguage == "en"),
                    string.Empty
                );
                dgvIssues.Rows[idx].Tag = so;
                dgvIssues.Rows[idx].Cells["TrangThai"].ToolTipText = LanguageService.TranslateStatus(so.TrangThai);
                dgvIssues.Rows[idx].Height = Px(70);

                if (so.MaSoTapChi == selectedId)
                {
                    selectIndex = idx;
                }
            }

            delta.Complete();
            if (_refreshingIssueSource) selectIndex = dgvIssues.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as SoTapChi)?.MaSoTapChi == selectedId)?.Index ?? -1;
            if (selectIndex >= 0 && dgvIssues.Rows.Count > selectIndex)
            {
                dgvIssues.CurrentCell = dgvIssues.Rows[selectIndex].Cells["TenSo"];
                dgvIssues.Rows[selectIndex].Selected = true;
                DgvIssues_SelectionChanged(null, EventArgs.Empty);
            }
            else
            {
                dgvIssues.ClearSelection();
                dgvIssues.CurrentCell = null;
                dgvArticlesInIssue.Rows.Clear();
                UpdateControlsStateForCurrentRow();
            }


            UpdateControlsStateForCurrentRow();
            UpdateIssueNotice();
            AdjustIssueColumns();
        }

        private void DgvIssues_SelectionChanged(object? sender, EventArgs e)
        {
            if (_applyingIssueDelta) return;
            if (dgvIssues.CurrentRow is {Selected:true,Tag:SoTapChi so})
            {
                if (!_refreshingIssueSource) _ensureSelectedIssueVisible=true;
                int? articleToRestore=_boundIssueArticleId==so.MaSoTapChi?_selectedArticleId:null;
                if(_restoreIssueId==so.MaSoTapChi)
                {
                    articleToRestore=_restoreIssueArticleId;
                    _restoreIssueId=null;_restoreIssueArticleId=null;
                }
                _boundIssueArticleId=so.MaSoTapChi;
                _selectedArticleId=articleToRestore;
                string issueDisplay = LanguageService.CurrentLanguage == "vi"
                    ? $"Tập {so.Tap} · Số {so.So} ({so.Nam}) - {so.TenSoSach}"
                    : $"Vol. {so.Tap} · No. {so.So} ({so.Nam}) - {so.TenSoSach}";
                string tmpl = LanguageService.Get("Issues_ArticlesInSelectedParam") ?? "Bài báo trong {0}";
                string fullTitle = string.Format(tmpl, issueDisplay);
                lblIssueArticlesTitle.Text = fullTitle;
                _toolTip.SetToolTip(lblIssueArticlesTitle, fullTitle);

                var inIssue = _articlesCache.FindAll(b => b.MaSoTapChi == so.MaSoTapChi);

                using var delta = new QL_TapChi_WinForms.UI.Components.GridDeltaUpdate(dgvArticlesInIssue, _refreshingIssueSource, r => (r.Tag as BaiBao)?.MaBaiBao.ToString());
                foreach (var b in inIssue.OrderByDescending(b => ArticleRecency.Stamp(b)).ThenByDescending(b => b.MaBaiBao))
                {
                    string trang = (b.TrangBatDau.HasValue && b.TrangKetThuc.HasValue) ? $"{b.TrangBatDau:D2} - {b.TrangKetThuc:D2}" : "-";
                    string displayStatus = QL_TapChi_WinForms.UI.Workflow.ThesisWorkflowText.Append(LanguageService.TranslateStatus(b.TrangThai), b.WorkflowState, LanguageService.CurrentLanguage == "en");
                    int idx = delta.Row(b.MaBaiBao.ToString(), b,
                        b.MaDinhDanh,
                        b.TieuDe,
                        b.TenTacGia,
                        LanguageService.TranslateField(b.TenChuyenNganh),
                        trang,
                        b.MaDOI ?? "-",
                        WorkflowHandlerText.Resolve(b, LanguageService.CurrentLanguage == "en"),
                        string.Empty
                    );
                    dgvArticlesInIssue.Rows[idx].Tag = b;
                    dgvArticlesInIssue.Rows[idx].Cells["TinhTrang"].ToolTipText = displayStatus;
                    dgvArticlesInIssue.Rows[idx].Height = Px(70);
                }

                delta.Complete();
                dgvArticlesInIssue.ClearSelection();
                dgvArticlesInIssue.CurrentCell = null;
                if(articleToRestore.HasValue) SelectReceivedIssueArticle(articleToRestore.Value);
            }
            else
            {
                _boundIssueArticleId=null;_selectedArticleId=null;
                dgvArticlesInIssue.Rows.Clear();
            }

            UpdateIssueNotice();
            UpdateControlsStateForCurrentRow();
            AdjustArticleInIssueColumns();
        }

        public void SelectIssueById(int maSoTapChi)
        {
            foreach (DataGridViewRow row in dgvIssues.Rows)
            {
                if (row.Tag is SoTapChi so && so.MaSoTapChi == maSoTapChi)
                {
                    dgvIssues.ClearSelection();
                    row.Selected = true;
                    if (row.Cells.Count > 0) dgvIssues.CurrentCell = row.Cells["TenSo"];
                    DgvIssues_SelectionChanged(null, EventArgs.Empty);
                    break;
                }
            }
        }

        public void UpdateControlsStateForCurrentRow() => UpdateReceivedIssueActions();

        private async void BtnArticleAdd_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssue() || !SoTapChiService.GetPermissions((SoTapChi)dgvIssues.CurrentRow!.Tag!).CanEdit) return;
            var issue = (SoTapChi)dgvIssues.CurrentRow!.Tag!;
            await OpenIssuePreparationAsync(issue.MaSoTapChi);
        }

        private async void BtnArticleEdit_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssueArticle() || !SoTapChiService.GetPermissions((SoTapChi)dgvIssues.CurrentRow!.Tag!).CanEdit) return;
            var issue = (SoTapChi)dgvIssues.CurrentRow!.Tag!;
            await OpenIssuePreparationAsync(issue.MaSoTapChi, ((BaiBao)dgvArticlesInIssue.CurrentRow!.Tag!).MaBaiBao);
        }

        private async void BtnArticleRemove_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssueArticle() || !SoTapChiService.GetPermissions((SoTapChi)dgvIssues.CurrentRow!.Tag!).CanEdit) return;
            var issue = (SoTapChi)dgvIssues.CurrentRow!.Tag!;
            await OpenIssuePreparationAsync(issue.MaSoTapChi, ((BaiBao)dgvArticlesInIssue.CurrentRow!.Tag!).MaBaiBao);
        }

        private void BtnArticleDetail_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssueArticle()) return;
            if (dgvArticlesInIssue.CurrentRow?.Tag is BaiBao b)
            {
                using var frm = new FrmChiTietBaiBao(b.MaBaiBao);
                var res = frm.ShowDialog(FindForm());
                if(frm.ParentRefreshRequired || res == DialogResult.OK)LoadIssues();
            }
            else
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Please select an article to view details." : "Vui lòng chọn một bài báo để xem chi tiết.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssue()) return;
            if (dgvIssues.CurrentRow?.Tag is SoTapChi so)
            {
                using var frm = new FrmSoTapChiDialog(so);
                if (frm.ShowDialog(FindForm()) == DialogResult.OK) LoadIssues();
            }
            else
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Please select a journal issue." : "Vui lòng chọn một số tạp chí.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private async void BtnSubmitApproval_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssue()) return;
            if (dgvIssues.CurrentRow?.Tag is SoTapChi issue)
            {
                int minArticles = SoTapChiService.GetMinimumArticles();
                var articles = SoTapChiService.GetDanhSachBaiBaoTrongSo(issue.MaSoTapChi);
                int count = articles?.Count ?? 0;
                if (count < minArticles)
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    string title = isEn ? "Ineligible for Publication Submission" : "Chưa đủ điều kiện trình duyệt phát hành";
                    string message = isEn
                        ? $"This issue currently contains {count} article(s), which does not meet the minimum requirement of {minArticles} articles under publication regulations.\n\nPlease assign at least {minArticles - count} more production-ready article(s) to this issue before submitting the dossier to the Editor-in-Chief."
                        : $"Số tạp chí này hiện có {count} bài báo, chưa đạt định mức tối thiểu {minArticles} bài theo quy chế xuất bản ấn phẩm.\n\nVui lòng bổ sung thêm tối thiểu {minArticles - count} bài báo đã hoàn tất chế bản vào số trước khi lập hồ sơ trình Tổng biên tập.";

                    MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await OpenIssueReleaseAsync(issue.MaSoTapChi);
            }
        }

        private async void BtnDeleteIssue_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssue() || _deleteIssueInProgress) return;
            if (AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief)
            {
                bool isEnRole = LanguageService.CurrentLanguage == "en";
                MessageBox.Show(
                    this,
                    isEnRole
                        ? "Only the Editor-in-Chief has the authority to delete draft issues."
                        : "Chỉ Tổng biên tập mới có quyền xóa số nháp.",
                    isEnRole ? "Editor-in-Chief Permission Required" : "Yêu cầu quyền Tổng biên tập",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            SoTapChi? so = dgvIssues.CurrentRow?.Tag as SoTapChi;
            if (so == null)
            {
                MessageBox.Show(
                    this,
                    isEn ? "Please select a draft issue to delete." : "Vui lòng chọn một số tạp chí nháp để xóa.",
                    isEn ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
                return;
            }

            if (so.TrangThai == "Đã xuất bản" || so.TrangThai == "Đã phát hành")
            {
                MessageBox.Show(
                    this,
                    isEn
                        ? "Cannot delete an officially published issue.\n\nPublication data has been sealed and publicly released."
                        : "Không thể xóa số tạp chí đã phát hành chính thức.\n\nDữ liệu xuất bản đã được niêm phong và công bố công khai.",
                    isEn ? "Published Issue Locked" : "Chặn xóa ấn phẩm đã phát hành",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var stage = IssueWorkflowPolicy.GetStage(so.TrangThai);
            if (stage is not (IssueWorkflowStage.Draft or IssueWorkflowStage.Returned))
            {
                MessageBox.Show(
                    this,
                    isEn
                        ? $"Cannot delete this issue because it is not in draft status (current status: {so.TrangThai})."
                        : $"Không thể xóa số tạp chí khi không ở trạng thái nháp (trạng thái hiện tại: {so.TrangThai}).",
                    isEn ? "Not a Draft Issue" : "Không phải số nháp",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            int issueId = so.MaSoTapChi;
            _deleteIssueInProgress = true;
            System.Threading.Interlocked.Increment(ref _loadVersion);
            _refreshingIssueSource = false;
            UpdateControlsStateForCurrentRow();
            var prevCursor = Cursor;
            Cursor = Cursors.WaitCursor;

            var pin = new NguoiDungService.SelfProfilePin();
            var pinnedRole = AuthService.CurrentWorkRole;
            var pinnedUser = AuthService.CurrentUser;
            long pinnedSession = JournalApiClient.CurrentSessionGeneration;

            bool IsCurrentSessionAndUi() =>
                !IsDisposed && !Disposing && pin.IsCurrent
                && AuthService.CurrentWorkRole == pinnedRole
                && ReferenceEquals(AuthService.CurrentUser, pinnedUser)
                && JournalApiClient.CurrentSessionGeneration == pinnedSession;

            try
            {
                var readResult = await IssueDraftDeletionService.ReadAsync(issueId);
                if (!IsCurrentSessionAndUi()) return;

                if (!readResult.Success || readResult.Snapshot == null)
                {
                    MessageBox.Show(
                        this,
                        readResult.Error ?? (isEn ? "Unable to verify draft issue deletion conditions." : "Chưa đọc được điều kiện xóa số nháp."),
                        isEn ? "Notice" : "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                var snapshot = readResult.Snapshot;
                if (!snapshot.CanDelete)
                {
                    MessageBox.Show(
                        this,
                        snapshot.BlockReason ?? (isEn ? "This issue cannot be deleted." : "Số tạp chí này không đủ điều kiện để xóa."),
                        isEn ? "Notice" : "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                // Kiểm tra trước confirm: phiên và đúng issue đang chọn
                if (!IssueDraftDeletionService.IsCurrent(snapshot) || (dgvIssues.CurrentRow?.Tag as SoTapChi)?.MaSoTapChi != snapshot.IssueId)
                {
                    MessageBox.Show(
                        this,
                        isEn ? "Session or selected issue changed. Please reload the list." : "Phiên làm việc hoặc số tạp chí được chọn đã thay đổi. Vui lòng tải lại danh sách.",
                        isEn ? "Notice" : "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }

                Cursor = prevCursor;

                string prompt = isEn
                    ? $"Are you sure you want to delete this draft issue?\n\n" +
                      $"• Issue: {snapshot.Title} (ID: {snapshot.IssueId})\n" +
                      $"• Articles: {snapshot.ArticleCount} article(s)\n\n" +
                      $"Deleting this draft issue will return {snapshot.ArticleCount} article(s) to the waiting queue for composition. Assigned articles, PDF files, and publication history will NOT be deleted."
                    : $"Bạn có chắc chắn muốn xóa số nháp này?\n\n" +
                      $"• Tên số: {snapshot.Title} (Mã: {snapshot.IssueId})\n" +
                      $"• Số bài báo: {snapshot.ArticleCount} bài\n\n" +
                      $"Thao tác này sẽ xóa số nháp và đưa {snapshot.ArticleCount} bài báo về trạng thái chờ xếp số. Bài báo, file PDF và lịch sử thao tác sẽ KHÔNG bị xóa.";

                string title = isEn ? "Confirm Delete Draft Issue" : "Xác nhận xóa số nháp";

                var dr = MessageBox.Show(
                    this,
                    prompt,
                    title,
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2);

                if (dr != DialogResult.Yes) return;

                if (!IsCurrentSessionAndUi() || !IssueDraftDeletionService.IsCurrent(snapshot) || (dgvIssues.CurrentRow?.Tag as SoTapChi)?.MaSoTapChi != snapshot.IssueId)
                {
                    if (IsCurrentSessionAndUi())
                    {
                        MessageBox.Show(
                            this,
                            isEn ? "Session or selected issue changed. Please reload the list." : "Phiên làm việc hoặc số tạp chí được chọn đã thay đổi. Vui lòng tải lại danh sách.",
                            isEn ? "Notice" : "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);
                    }
                    return;
                }

                Cursor = Cursors.WaitCursor;

                var deleteResult = await IssueDraftDeletionService.DeleteAsync(snapshot);
                if (!IsCurrentSessionAndUi()) return;

                if (deleteResult.Success)
                {
                    string successMsg = isEn
                        ? $"Draft issue deleted successfully.\n{deleteResult.ReturnedArticles} article(s) returned to waiting queue."
                        : $"Đã xóa số nháp thành công.\nĐã đưa {deleteResult.ReturnedArticles} bài báo về danh sách chờ xếp số.";

                    MessageBox.Show(
                        this,
                        successMsg,
                        isEn ? "Success" : "Thành công",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    _targetIssueId = 0;
                    _restoreIssueId = null;
                    _restoreIssueArticleId = null;
                    _selectedArticleId = 0;
                    dgvArticlesInIssue.Rows.Clear();
                    dgvArticlesInIssue.CurrentCell = null;

                    _deleteIssueInProgress = false;
                    await LoadIssuesAsync();
                }
                else
                {
                    if (deleteResult.OutcomeUncertain || deleteResult.ReloadRequired)
                    {
                        string warnMsg = deleteResult.Error ?? (isEn
                            ? "The deletion outcome is uncertain. Please reload the list to check the current status."
                            : "Chưa xác định chắc chắn kết quả xóa. Vui lòng mở lại danh sách để kiểm tra kết quả.");

                        MessageBox.Show(
                            this,
                            warnMsg,
                            isEn ? "Warning" : "Cảnh báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        _targetIssueId = 0;
                        _restoreIssueId = null;
                        _restoreIssueArticleId = null;
                        _selectedArticleId = 0;

                        _deleteIssueInProgress = false;
                        await LoadIssuesAsync();
                    }
                    else
                    {
                        MessageBox.Show(
                            this,
                            deleteResult.Error ?? (isEn ? "Unable to delete draft issue." : "Không thể xóa số nháp."),
                            isEn ? "Error" : "Lỗi",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                if (IsCurrentSessionAndUi())
                {
                    string errPrefix = isEn ? "An error occurred while deleting the draft issue: " : "Đã xảy ra lỗi khi xóa số nháp: ";
                    MessageBox.Show(
                        this,
                        errPrefix + ex.Message,
                        isEn ? "Error" : "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
            finally
            {
                _deleteIssueInProgress = false;
                if (!IsDisposed && !Disposing)
                {
                    Cursor = prevCursor;
                    UpdateControlsStateForCurrentRow();
                }
            }
        }

        private async void BtnPublishIssue_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssue()) return;
            if (dgvIssues.CurrentRow?.Tag is SoTapChi issue)
            {
                int minArticles = SoTapChiService.GetMinimumArticles();
                var articles = SoTapChiService.GetDanhSachBaiBaoTrongSo(issue.MaSoTapChi);
                int count = articles?.Count ?? 0;
                if (count < minArticles && issue.TrangThai != "Đã xuất bản")
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    string title = isEn ? "Ineligible for Publication" : "Chưa đủ điều kiện phát hành";
                    string message = isEn
                        ? $"This issue currently contains {count} article(s), which does not meet the minimum requirement of {minArticles} articles under publication regulations."
                        : $"Số tạp chí này hiện có {count} bài báo, chưa đạt định mức tối thiểu {minArticles} bài theo quy chế xuất bản ấn phẩm.";

                    MessageBox.Show(this, message, title, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                await OpenIssueReleaseAsync(issue.MaSoTapChi);
            }
        }

        private void BtnViewTOC_Click(object? sender, EventArgs e)
        {
            if (!CanUseSelectedIssue()) return;
            SoTapChi? so = dgvIssues.CurrentRow?.Tag is SoTapChi s ? s : null;
            if (so == null && dgvArticlesInIssue.CurrentRow?.Tag is BaiBao curArt && curArt.MaSoTapChi.HasValue)
            {
                so = SoTapChiService.GetSoTapChiById(curArt.MaSoTapChi.Value);
            }

            if (so == null)
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Please select an issue to view the table of contents." : "Vui lòng chọn một số tạp chí để xem mục lục xuất bản.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var articles = SoTapChiService.GetMucLucSoBao(so.MaSoTapChi);
            if (articles.Count == 0)
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? $"Issue [{so.TenSo}] currently has no articles to display in the table of contents." : $"Số tạp chí [{so.TenSo}] hiện chưa có bài báo nào để hiển thị mục lục.",
                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var sb = new System.Text.StringBuilder();
                sb.AppendLine("<!DOCTYPE html>");
                sb.AppendLine("<html lang='vi'>");
                sb.AppendLine("<head>");
                sb.AppendLine("<meta charset='UTF-8'>");
                sb.AppendLine($"<title>Mục lục xuất bản - {System.Net.WebUtility.HtmlEncode(so.HienThiTenSo)}</title>");
                sb.AppendLine("<style>");
                sb.AppendLine("body { font-family: 'Times New Roman', Times, serif; margin: 40px auto; max-width: 900px; color: #111; line-height: 1.6; background-color: #fafafa; }");
                sb.AppendLine(".container { background: #fff; padding: 40px; border: 1px solid #ddd; box-shadow: 0 4px 15px rgba(0,0,0,0.06); border-radius: 4px; }");
                sb.AppendLine(".header { text-align: center; border-bottom: 2px solid #003366; padding-bottom: 20px; margin-bottom: 30px; }");
                sb.AppendLine(".journal-title { font-size: 20pt; font-weight: bold; color: #003366; text-transform: uppercase; margin: 0; }");
                sb.AppendLine(".journal-sub { font-size: 13pt; color: #555; margin-top: 5px; font-style: italic; }");
                sb.AppendLine(".issue-title { font-size: 16pt; font-weight: bold; color: #c00000; margin: 15px 0 5px 0; text-transform: uppercase; }");
                sb.AppendLine(".issue-meta { font-size: 11pt; color: #333; margin-bottom: 10px; }");
                sb.AppendLine(".toc-heading { font-size: 15pt; font-weight: bold; text-align: center; text-transform: uppercase; margin: 25px 0 15px 0; letter-spacing: 1px; color: #003366; }");
                sb.AppendLine(".article-row { display: flex; justify-content: space-between; align-items: baseline; border-bottom: 1px dotted #ccc; padding: 12px 0; }");
                sb.AppendLine(".article-main { flex: 1; padding-right: 20px; }");
                sb.AppendLine(".article-title { font-size: 12pt; font-weight: bold; color: #003366; text-decoration: none; }");
                sb.AppendLine(".article-author { font-size: 11pt; color: #444; font-style: italic; margin-top: 3px; }");
                sb.AppendLine(".article-meta { font-size: 10pt; color: #666; margin-top: 2px; }");
                sb.AppendLine(".article-page { font-size: 12pt; font-weight: bold; color: #222; white-space: nowrap; }");
                sb.AppendLine(".footer { text-align: center; margin-top: 40px; padding-top: 20px; border-top: 1px solid #ddd; font-size: 10pt; color: #666; }");
                sb.AppendLine("@media print { body { background: #fff; margin: 0; } .container { border: none; box-shadow: none; padding: 0; } }");
                sb.AppendLine("</style>");
                sb.AppendLine("</head>");
                sb.AppendLine("<body>");
                sb.AppendLine("<div class='container'>");
                sb.AppendLine("<div class='header'>");
                sb.AppendLine("<div class='journal-title'>TRƯỜNG ĐẠI HỌC CÔNG THƯƠNG THÀNH PHỐ HỒ CHÍ MINH</div>");
                sb.AppendLine("<div class='journal-sub'>TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ</div>");
                sb.AppendLine($"<div class='issue-title'>{System.Net.WebUtility.HtmlEncode(so.HienThiTenSo)}</div>");
                sb.AppendLine($"<div class='issue-meta'>Ngày phát hành: <b>{(so.NgayPhatHanh?.ToString("dd/MM/yyyy") ?? "Đang biên tập")}</b> | Trạng thái: <b>{System.Net.WebUtility.HtmlEncode(so.TrangThai)}</b> | Tổng số: <b>{articles.Count}</b> bài báo</div>");
                sb.AppendLine("</div>");

                sb.AppendLine("<div class='toc-heading'>MỤC LỤC XUẤT BẢN / TABLE OF CONTENTS</div>");

                int idx = 1;
                foreach (var art in articles)
                {
                    string pageStr = (art.TrangBatDau.HasValue && art.TrangKetThuc.HasValue) ? $"{art.TrangBatDau:D2} - {art.TrangKetThuc:D2}" : "Chưa gán trang";
                    string doiStr = string.IsNullOrWhiteSpace(art.MaDOI) ? "" : $" • DOI: {art.MaDOI}";
                    string enTitle = string.IsNullOrWhiteSpace(art.TieuDeTiengAnh) ? "" : $"<div style='color:#555;font-weight:normal;'>{System.Net.WebUtility.HtmlEncode(art.TieuDeTiengAnh)}</div>";

                    sb.AppendLine("<div class='article-row'>");
                    sb.AppendLine("  <div class='article-main'>");
                    sb.AppendLine($"    <div class='article-title'>{idx++}. {System.Net.WebUtility.HtmlEncode(art.TieuDe)}</div>");
                    if (!string.IsNullOrEmpty(enTitle)) sb.AppendLine($"    {enTitle}");
                    sb.AppendLine($"    <div class='article-author'>{System.Net.WebUtility.HtmlEncode(art.TenTacGia ?? "Nhóm tác giả")}{(string.IsNullOrEmpty(art.DonViTacGia) ? "" : $" ({System.Net.WebUtility.HtmlEncode(art.DonViTacGia)})")}</div>");
                    sb.AppendLine($"    <div class='article-meta'>[{art.MaDinhDanh}] • Lĩnh vực: {System.Net.WebUtility.HtmlEncode(art.TenChuyenNganh ?? "Khoa học")}{doiStr}</div>");
                    sb.AppendLine("  </div>");
                    sb.AppendLine($"  <div class='article-page'>Trang {pageStr}</div>");
                    sb.AppendLine("</div>");
                }

                sb.AppendLine("<div class='footer'>");
                sb.AppendLine("© 2026 Tòa soạn Tạp chí Khoa học và Công nghệ - Trường Đại học Công Thương Thành phố Hồ Chí Minh (HUIT).");
                sb.AppendLine("</div>");
                sb.AppendLine("</div>");
                sb.AppendLine("</body></html>");

                string tempFile = System.IO.Path.Combine(System.IO.Path.GetTempPath(), $"TOC_SoTapChi_{so.MaSoTapChi}_{DateTime.Now.Ticks}.html");
                System.IO.File.WriteAllText(tempFile, sb.ToString(), System.Text.Encoding.UTF8);

                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = tempFile,
                    UseShellExecute = true
                });

                var textSummary = new System.Text.StringBuilder();
                textSummary.AppendLine($"MỤC LỤC SỐ TẠP CHÍ: {so.HienThiTenSo}");
                textSummary.AppendLine($"Ngày phát hành: {so.NgayPhatHanh?.ToString("dd/MM/yyyy") ?? "Đang biên tập"}");
                textSummary.AppendLine(new string('-', 60));
                int tIdx = 1;
                foreach (var art in articles)
                {
                    string p = (art.TrangBatDau.HasValue && art.TrangKetThuc.HasValue) ? $"{art.TrangBatDau:D2}-{art.TrangKetThuc:D2}" : "--";
                    textSummary.AppendLine($"{tIdx++}. [{p}] {art.TieuDe} - {art.TenTacGia} (DOI: {art.MaDOI ?? "N/A"})");
                }
                Clipboard.SetText(textSummary.ToString());

                bool isEnToc = LanguageService.CurrentLanguage == "en";
                string tocMsg = isEnToc
                    ? $"Opened Table of Contents for issue [{so.TenSo}] in your browser!\n\nA plain text summary has also been copied to the Clipboard."
                    : $"Đã mở Mục lục số tạp chí [{so.TenSo}] trong trình duyệt!\n\nMục lục văn bản cũng đã được tự động sao chép vào bộ nhớ tạm để dán vào Word/Email báo cáo.";
                string tocTitle = isEnToc ? "Table of Contents · JST HUIT" : "Mục lục số báo · JST HUIT";
                MessageBox.Show(tocMsg, tocTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                string errMsg = (LanguageService.CurrentLanguage == "en" ? "Error generating table of contents: " : "Lỗi khi tạo mục lục: ") + ex.Message;
                string errTitle = LanguageService.CurrentLanguage == "en" ? "Error" : "Lỗi";
                MessageBox.Show(errMsg, errTitle, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    
        private async Task ExecuteIssueActionAsync(SoTapChi so)
        {
            var stage = IssueWorkflowPolicy.GetStage(so.TrangThai);
            if (stage is IssueWorkflowStage.Draft or IssueWorkflowStage.Returned)
            {
                if (AuthService.CurrentWorkRole == JournalWorkRole.Editor && IssuePreparationService.CanOpen)
                    await OpenIssuePreparationAsync(so.MaSoTapChi);
                else
                    await OpenIssueReleaseAsync(so.MaSoTapChi);
            }
            else if (stage == IssueWorkflowStage.PendingApproval)
            {
                await OpenIssueReleaseAsync(so.MaSoTapChi);
            }
            else
            {
                OpenPublishedIssueOnWeb(so);
            }
        }

        // A published issue is shown on the public website, the same page readers and the committee see.
        private void OpenPublishedIssueOnWeb(SoTapChi so)
        {
            string url = $"{AppConfig.PublicWebUrl}/issue-detail.html?id={so.MaSoTapChi}";
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = url, UseShellExecute = true });
            }
            catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
            {
                bool en = LanguageService.CurrentLanguage == "en";
                MessageBox.Show(FindForm(), (en ? "Cannot open the browser. Open this address manually: " : "Không mở được trình duyệt. Hãy mở địa chỉ này: ") + url,
                    en ? "View issue" : "Xem số", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
}
}
