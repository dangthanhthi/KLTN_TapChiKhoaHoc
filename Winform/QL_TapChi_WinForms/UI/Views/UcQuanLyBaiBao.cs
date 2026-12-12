using System;

using System.Collections.Generic;

using System.Data;

using System.Drawing;

using System.Threading.Tasks;

using System.Windows.Forms;

using QL_TapChi_WinForms.Models;

using QL_TapChi_WinForms.Services;

using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Workflow;

using QL_TapChi_WinForms.UI.Forms;

using QL_TapChi_WinForms.UI.Styles;

using QL_TapChi_WinForms.Services.Utilities;



namespace QL_TapChi_WinForms.UI.Views

{

    public partial class UcQuanLyBaiBao : UserControl

    {

        private readonly List<ModernButton> _pipelineTabButtons = new();

        private int _activePipelineTabIndex = 0;

        private bool _isInitializing = true;
        private IReadOnlyList<ChuyenNganh>? _categorySource;

        private System.Threading.CancellationTokenSource? _loadCts;

        private Dictionary<string, int>? _cachedStatusCounts;
        private int _cachedActionableCount = -1;
        private int _cachedMonitoringCount = -1;

        private bool _loadingArticles;

        private bool _articleLoadFailed;

        private int _articleLoadVersion;

        private ModernButton? _btnExportCsv;

        private bool _isPublishedOnlyMode = false;

        private WorkspaceSection? _currentSection = null;



        public WorkspaceSection? CurrentSection => _currentSection;



        public bool IsPublishedOnlyMode

        {

            get => _isPublishedOnlyMode;

            set

            {

                _isPublishedOnlyMode = value;

                ApplyPermissions();

            }

        }



        public UcQuanLyBaiBao(bool isPublishedOnly) : this()

        {

            _isPublishedOnlyMode = isPublishedOnly;

            if (_isPublishedOnlyMode)

            {

                _currentSection = WorkspaceSection.Published;

            }

            ApplyPermissions();

        }



        public void SetSection(WorkspaceSection section)
        {
            if (_currentSection == section) { ApplyPermissions(); UpdateSectionPresentation(); return; }

            if (_currentSection != section)
            {
                _loadCts?.Cancel();
                _loadCts = null;
                _loadingArticles = false;

                ResetArticleContext();
                _articleLoadVersion++;

                _cachedStatusCounts = null;
                _cachedActionableCount = -1;
                _cachedMonitoringCount = -1;

                _activePipelineTabIndex = 0;

                dgvArticles.Rows.Clear();

                bool previous = _isInitializing;
                bool wasUpdating = _updatingFilters;
                _isInitializing = true;
                _updatingFilters = true;
                try
                {
                    txtSearch.Clear();
                    if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
                    if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                    if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;
                }
                finally { _isInitializing = previous; _updatingFilters = wasUpdating; }
            }

            _currentSection = section;
            bool resettingFilters = _isInitializing;
            bool wasUpdating2 = _updatingFilters;
            _isInitializing = true;
            _updatingFilters = true;
            try { LoadSpecialFilterItems(); } finally { _isInitializing = resettingFilters; _updatingFilters = wasUpdating2; }

            UpdateRevisionProposalAction();

            _isPublishedOnlyMode = section == WorkspaceSection.Published;

            ApplyPermissions();

            ApplyPipelineTabCounts(_cachedStatusCounts ?? new Dictionary<string, int>());

            RefreshPipelineTabStyles();

    UpdateSectionPresentation();

        }



        public UcQuanLyBaiBao()

        {

            _isInitializing = true;

            InitializeComponent();
            QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(this);
            ConfigureArticleReadCache();

            SetupCustomEvents();

            SetupRevisionProposalAction();

            ConfigureLayout();
            SetupReceivedArticleLayout();

            btnToggleFilters.Click += BtnToggleFilters_Click;

            btnResetFilter.Click += BtnResetFilter_Click;

            dgvArticles.CurrentCellChanged += (_, _) => UpdateSectionPresentation();

            if (!DesignMode && !QL_TapChi_WinForms.UI.UiDesignMode.IsActive)

            {

                ApplyLanguage();

                LanguageService.OnLanguageChanged += ApplyLanguage;

                AuthService.OnRoleModeChanged += ApplyPermissions;

                ApplyPermissions();

                LoadCategories();

                LoadSpecialFilterItems();

            }

            _isInitializing = false;

            UpdateSectionPresentation();

            Disposed += (_, _) =>

            {

                _loadCts?.Cancel();

                LanguageService.OnLanguageChanged -= ApplyLanguage;

                AuthService.OnRoleModeChanged -= ApplyPermissions;

            };

        }



        private void SetupCustomEvents()

        {

            pnlToolbar.Paint += (s, e) =>

            {

                using var p = new Pen(UITheme.BorderColor);

                e.Graphics.DrawRectangle(p, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);

            };



            txtSearch.TextChanged += (s, e) => { if (!_isInitializing) { UpdateFilterToggleState(); _ = LoadArticlesCoreAsync(false, 300); } };

            cboArticleStatus.SelectedIndexChanged += (_, _) => { if (!_isInitializing && !_updatingFilters) _ = LoadArticlesCoreAsync(false); };

            cboCategory.SelectedIndexChanged += (s, e) => { if (!_isInitializing && !_updatingFilters) _ = LoadArticlesCoreAsync(false); };

            if (cboSpecialFilter != null)

            {

                cboSpecialFilter.SelectedIndexChanged += (s, e) => { if (!_isInitializing && !_updatingFilters) _ = LoadArticlesCoreAsync(false); };

            }



            _pipelineTabButtons.Clear();

            _pipelineTabButtons.Add(btnTab0);

            _pipelineTabButtons.Add(btnTab1);

            _pipelineTabButtons.Add(btnTab2);

            _pipelineTabButtons.Add(btnTab3);

            _pipelineTabButtons.Add(btnTab4);

            _pipelineTabButtons.Add(btnTab5);

            _pipelineTabButtons.Add(btnTab6);



            btnTab0.Click += (s, e) => SelectPipelineTab(0);

            btnTab1.Click += (s, e) => SelectPipelineTab(1);

            btnTab2.Click += (s, e) => SelectPipelineTab(2);

            btnTab3.Click += (s, e) => SelectPipelineTab(3);

            btnTab4.Click += (s, e) => SelectPipelineTab(4);

            btnTab5.Click += (s, e) => SelectPipelineTab(5);

            btnTab6.Click += (s, e) => SelectPipelineTab(6);



            UITheme.ApplyPrimaryButton(btnAdd);

            btnAdd.Click += BtnAdd_Click;



            UITheme.ApplySecondaryButton(btnDetail);

            btnDetail.Click += BtnDetail_Click;



            UITheme.ApplySecondaryButton(btnEdit);

            btnEdit.Click += BtnEdit_Click;



            UITheme.ApplyDangerButton(btnDelete);

            btnDelete.Click += BtnDelete_Click;



            UITheme.ApplySecondaryButton(btnRefresh);

            btnRefresh.Click += (s, e) => LoadArticles();



            _btnExportCsv = btnExportCsv;
            UITheme.ApplySecondaryButton(_btnExportCsv);

            _btnExportCsv.Click += (s, e) => DataExportHelper.ExportToCsv(dgvArticles, "JST_DanhSachBaiBao", LanguageService.CurrentLanguage == "en" ? "MANUSCRIPT LIST - JST EDITORIAL" : "DANH SÁCH BẢN THẢO BÀI BÁO - TÒA SOẠN JST");

            if (!flpActions.Controls.Contains(btnExportCsv)) flpActions.Controls.Add(btnExportCsv);



            pnlGrid.Paint += (s, e) =>

            {

                using var p = new Pen(UITheme.BorderColor);

                e.Graphics.DrawRectangle(p, 0, 0, pnlGrid.Width - 1, pnlGrid.Height - 1);

            };



            UITheme.ApplyModernGridStyle(dgvArticles, enableContentSizing: false);

            dgvArticles.ReadOnly = true;

            dgvArticles.EditMode = DataGridViewEditMode.EditProgrammatically;

            dgvArticles.RowTemplate.Height = 72;

            dgvArticles.CellClick += async (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex].Name == "CanXuLy")
                {
                    await OpenSelectedListWorkAsync();
                }
            };

            dgvArticles.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex].Name == "CanXuLy")
                    dgvArticles.Cursor = Cursors.Hand;
                else
                    dgvArticles.Cursor = Cursors.Default;
            };

            dgvArticles.CellDoubleClick += async (s, e) =>
            {
                if (e.RowIndex < 0) return;
                if (e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex].Name == "CanXuLy")
                    await OpenSelectedListWorkAsync();
                else BtnDetail_Click(s, e);
            };



            dgvArticles.KeyDown += (s, e) =>

            {

                if (e.KeyCode != Keys.Enter) return;

                e.Handled = e.SuppressKeyPress = true;

                BtnDetail_Click(s, e);

            };

        }



        protected override void OnHandleDestroyed(EventArgs e)

        {

            if (!RecreatingHandle)
            {
                LanguageService.OnLanguageChanged -= ApplyLanguage;
                AuthService.OnRoleModeChanged -= ApplyPermissions;
            }
            base.OnHandleDestroyed(e);

        }



        private void LoadCategories()
        {
            int selected = (cboCategory.SelectedItem as ComboBoxItem)?.Value ?? 0;
            bool wasUpdating = _updatingFilters;
            _updatingFilters = true;
            try
            {
                cboCategory.Items.Clear();
                cboCategory.Items.Add(new ComboBoxItem(LanguageService.CurrentLanguage == "en" ? "All specialties" : "Tất cả chuyên ngành", 0));

                var cats = _categorySource ?? Array.Empty<ChuyenNganh>();
                foreach (var c in cats)
                {
                    cboCategory.Items.Add(new ComboBoxItem(LanguageService.TranslateField(c.TenChuyenNganh), c.MaChuyenNganh));
                }
                cboCategory.SelectedIndex = Math.Max(0, cboCategory.Items.Cast<ComboBoxItem>().ToList().FindIndex(c => c.Value == selected));
            }
            finally
            {
                _updatingFilters = wasUpdating;
            }
            if (_categorySource == null && IsHandleCreated) _ = LoadCategorySourceAsync();
        }

        private void LoadSpecialFilterItems()
        {
            bool wasUpdating = _updatingFilters;
            _updatingFilters = true;
            try
            {
                var section = _currentSection ?? WorkspaceSection.Intake;
                if (_articleReadSources.TryGetValue(section, out var cached))
                    PopulateArticleFilters(cached.Articles, cached.Assignments);
                else
                    PopulateArticleFilters();
            }
            finally
            {
                _updatingFilters = wasUpdating;
            }
        }

        private void UpdateSpecialFilterChoices(IReadOnlyList<BaiBao> articles, IReadOnlyList<PhanCongPhanBien> assignments)
        {
            if (_updatingFilters || cboSpecialFilter == null || IsDisposed) return;
            _updatingFilters = true;
            try
            {
                int currentKey = SelectedArticleFilterKey;
                PopulateArticleFilters(articles, assignments, currentKey);
            }
            finally
            {
                _updatingFilters = false;
            }
        }

        public void LoadArticles()

        {
            ApplyPermissions();

            _ = LoadArticlesAsync(updateCounts: true);

        }



        public Task LoadArticlesAsync(bool updateCounts = true, int debounceMilliseconds = 0)
        {
            if (!IsDisposed && _categorySource == null) LoadCategories();
            if (_currentSection is { } section && _articleReadSources.TryGetValue(section, out var source)
                && source.Session == JournalApiClient.CurrentSessionGeneration && source.Actor == AuthService.CurrentUser?.MaNguoiDung
                && source.Role == AuthService.CurrentWorkRole && source.Epoch == _articleReadEpoch)
                return _articleReads.RunAsync(true, RefreshArticleSourceAsync, section.ToString());
            using var fresh = JournalApiClient.FreshCollectionReads();
            InvalidateArticleReadCache();
            return LoadArticlesCoreAsync(updateCounts, debounceMilliseconds);
        }

        private async Task LoadArticlesCoreAsync(bool updateCounts = true, int debounceMilliseconds = 0, bool preserveRows = false)

        {

            if (_isInitializing || IsDisposed) return;



            ResetArticleContext();
            _articleLoadVersion++;

            _loadCts?.Cancel();

            _loadCts = new System.Threading.CancellationTokenSource();

            var request = _loadCts;

            var token = request.Token;

            int pipelineIndex = _activePipelineTabIndex;

            var section = _currentSection ?? WorkspaceSection.Intake;

            var role = AuthService.CurrentWorkRole;

            var userId = AuthService.CurrentUser?.MaNguoiDung;

            long generation = JournalApiClient.CurrentSessionGeneration;
            long sourceEpoch=Interlocked.Read(ref _articleReadEpoch);
            long dataRevision=JournalApiClient.CurrentDataRevision;
            _articleReadSources.TryGetValue(section,out var cachedSource);
            if(cachedSource!=null&&(cachedSource.Session!=generation||cachedSource.Actor!=userId||cachedSource.Role!=role||cachedSource.Epoch!=sourceEpoch||cachedSource.DataRevision!=dataRevision))cachedSource=null;
            ArticleReadSource? loadedSource=null;

            int? previouslySelectedId = (dgvArticles.CurrentRow?.Tag as BaiBao)?.MaBaiBao;

            _loadingArticles = true;

            _articleLoadFailed = false;

            // Do not leave rows from the previous filter actionable during a new request.

            if (dgvArticles.Rows.Count > 0)
            {
                dgvArticles.ClearSelection();
                dgvArticles.CurrentCell = null;
            }
            UpdateSectionPresentation();

            dgvArticles.Invalidate();



            string kw = txtSearch.Text.Trim();

            int? catId = null;

            if (cboCategory.SelectedItem is ComboBoxItem item && item.Value > 0)

            {

                catId = item.Value;

            }



            var allowedStatuses = WorkspacePolicy.GetArticleStatuses(section);

            bool isTwoTabSection = section is WorkspaceSection.Revisions or WorkspaceSection.Copyediting;
            var statusFilterList = (isTwoTabSection || pipelineIndex == 0) ? allowedStatuses.ToList()

                : PipelineStatuses(pipelineIndex).Where(allowedStatuses.Contains).ToList();

            if (statusFilterList.Count == 0) statusFilterList.Add("__NO_MATCH__");



            int specialIndex = SelectedArticleFilterKey;
            int articleStatusKey = SelectedArticleStatusKey;
            if (articleStatusKey > 0 && articleStatusKey <= allowedStatuses.Count)
                statusFilterList = statusFilterList.Where(status => status == allowedStatuses[articleStatusKey - 1]).ToList();



            try

            {

                if (debounceMilliseconds > 0) await Task.Delay(debounceMilliseconds, token);

                var taskList = Task.Run(() =>

                {

                    try

                    {

                        if (token.IsCancellationRequested) return (new List<BaiBao>(), new Dictionary<int, IReadOnlyList<ArticleWorkCase>>(), 0, 0);

                        loadedSource=cachedSource??ReadArticleSource(section,generation,userId,role,sourceEpoch,dataRevision);
                        var list = FilterArticleSource(loadedSource.Articles,kw,catId,statusFilterList);

                        if (!_isPublishedOnlyMode) { list = list.Where(b => b.TrangThai != "Đã xuất bản").ToList(); }

                        if (token.IsCancellationRequested) return (new List<BaiBao>(), new Dictionary<int, IReadOnlyList<ArticleWorkCase>>(), 0, 0);

                        var allAssignments = loadedSource.Assignments;

                        if (token.IsCancellationRequested) return (new List<BaiBao>(), new Dictionary<int, IReadOnlyList<ArticleWorkCase>>(), 0, 0);

                        var assignmentsLookup = allAssignments.ToLookup(a => a.MaBaiBao);



                        list = FilterArticleQuickList(list, allAssignments, section, specialIndex);

                        if (token.IsCancellationRequested) return (new List<BaiBao>(), new Dictionary<int, IReadOnlyList<ArticleWorkCase>>(), 0, 0);



                        var alertDict = list.ToDictionary(b => b.MaBaiBao,
                            b => ArticleWorkCases.Evaluate(b, assignmentsLookup[b.MaBaiBao], TimeZoneHelper.VietnamToday));

                        list = list.OrderByDescending(b => ArticleRecency.Stamp(b) ?? DateTime.MinValue)
                            .ThenByDescending(b => b.MaBaiBao).ToList();

                        int actionableCount = 0;
                        int monitoringCount = 0;

                        if (isTwoTabSection)
                        {
                            actionableCount = list.Count(b => !IsMonitoringArticle(b, alertDict.GetValueOrDefault(b.MaBaiBao)));
                            monitoringCount = list.Count(b => IsMonitoringArticle(b, alertDict.GetValueOrDefault(b.MaBaiBao)));

                            if (specialIndex == 0)
                            {
                                list = pipelineIndex == 0
                                    ? list.Where(b => !IsMonitoringArticle(b, alertDict.GetValueOrDefault(b.MaBaiBao))).ToList()
                                    : list.Where(b => IsMonitoringArticle(b, alertDict.GetValueOrDefault(b.MaBaiBao))).ToList();
                            }
                        }

                        return (list, alertDict, actionableCount, monitoringCount);

                    }

                    catch (OperationCanceledException)

                    {

                        return (new List<BaiBao>(), new Dictionary<int, IReadOnlyList<ArticleWorkCase>>(), 0, 0);

                    }

                });



                var (list, alertDict, actionableCount, monitoringCount) = await taskList;

                if (isTwoTabSection && !token.IsCancellationRequested && !IsDisposed)
                {
                    bool en = LanguageService.CurrentLanguage == "en";
                    _cachedActionableCount = actionableCount;
                    _cachedMonitoringCount = monitoringCount;
                    _pipelineTabButtons[0].Text = (en ? "Action required" : "Cần xử lý") + $" ({actionableCount})";
                    _pipelineTabButtons[1].Text = (en ? "Awaiting / Tracking" : "Đang theo dõi") + $" ({monitoringCount})";
                    _pipelineTabButtons[0].Visible = true;
                    _pipelineTabButtons[1].Visible = true;
                    for (int i = 2; i < _pipelineTabButtons.Count; i++) _pipelineTabButtons[i].Visible = false;
                    RefreshPipelineTabStyles();
                }

                if (token.IsCancellationRequested || IsDisposed || _currentSection != section

                    || AuthService.CurrentWorkRole != role || AuthService.CurrentUser?.MaNguoiDung != userId

                    || JournalApiClient.CurrentSessionGeneration != generation
                    || sourceEpoch != Interlocked.Read(ref _articleReadEpoch) || dataRevision != JournalApiClient.CurrentDataRevision || !AuthService.IsLoggedIn) return;

                if (loadedSource != null)
                {
                    _articleReadSources[section] = loadedSource;
                    UpdateSpecialFilterChoices(loadedSource.Articles, loadedSource.Assignments);
                }
                if (cachedSource == null) _articleReads.Confirm(section.ToString());



                _articleSourceGeneration = generation;
                _articleCasesAsOfDate = TimeZoneHelper.VietnamToday;
                _articleDataRevision = dataRevision;
                _articleSourceRole = role;
                _articleSourceUser = userId;
                _articleSourceSection = section;
                dgvArticles.SuspendLayout();

                using var delta = new QL_TapChi_WinForms.UI.Components.GridDeltaUpdate(dgvArticles, preserveRows, r => (r.Tag as BaiBao)?.MaBaiBao.ToString());



                string reviewUnit = LanguageService.CurrentLanguage == "vi" ? "phiếu" : "reviews";



                foreach (var b in list)

                {

                    alertDict.TryGetValue(b.MaBaiBao, out var alert);

                    string pbInfo = b.SoPhanBienDaGiao > 0
                        ? $"{b.SoPhanBienDaDanhGia}/{b.SoPhanBienDaGiao} {reviewUnit}" : "—";

                    bool isEn = LanguageService.CurrentLanguage == "en";
                    string displayStatus = LanguageService.TranslateStatus(b.TrangThai);
                    string handlerRole = WorkflowHandlerText.Resolve(b, isEn);
                    string displayTitle = b.TieuDe ?? string.Empty;

                    int idx = delta.Row(b.MaBaiBao.ToString(), b,

                        b.MaDinhDanh,

                        displayTitle,

                        LanguageService.TranslateField(b.TenChuyenNganh),

                        b.TenTacGia,

                        handlerRole,

                        pbInfo,

                        b.HasUpdatedDate && b.NgayCapNhat > DateTime.MinValue ? b.NgayCapNhat.ToString("dd/MM/yyyy HH:mm") : "—",
                        string.Join(" · ", (alert ?? []).Select(value => ArticleWorkCases.Caption(value, isEn, b.WorkflowState)))

                    );

                    dgvArticles.Rows[idx].Tag = b;
                    dgvArticles.Rows[idx].Cells["TrangThai"].ToolTipText = displayStatus;

                    dgvArticles.Rows[idx].Height = WorkspaceRowDensity.TitleHeight(dgvArticles, dgvArticles.Rows[idx], "TieuDe", b.TieuDe);



                    dgvArticles.Rows[idx].Cells["CanXuLy"].Tag = alert ?? [];
                    FitArticleCaseRow(dgvArticles.Rows[idx]);

                    if (b.LaBaiMoi)

                    {

                        dgvArticles.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(243, 249, 255);

                    }

                }



                delta.Complete();
                bool reselected = false;

                if (previouslySelectedId.HasValue && dgvArticles.Rows.Count > 0)

                {

                    foreach (DataGridViewRow row in dgvArticles.Rows)

                    {

                        if (row.Tag is BaiBao b && b.MaBaiBao == previouslySelectedId.Value)

                        {

                            var cell = row.Cells["TieuDe"] ?? row.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                            if (cell != null) dgvArticles.CurrentCell = cell;

                            row.Selected = true;

                            reselected = true;

                            break;

                        }

                    }

                }



                if (!reselected)

                {

                    dgvArticles.ClearSelection();

                    dgvArticles.CurrentCell = null;

                }



                dgvArticles.ResumeLayout();

                UpdateSectionPresentation();

                if(loadedSource!=null)
                    ApplyPipelineTabCounts(loadedSource.Articles.GroupBy(b=>b.TrangThai).ToDictionary(g=>g.Key,g=>g.Count()));
            }

            catch (OperationCanceledException) { }

            catch (Exception)

            {

                if (!token.IsCancellationRequested && !IsDisposed)

                {

                    _articleLoadFailed = true;

                    _cachedStatusCounts = null;
                _cachedActionableCount = -1;
                _cachedMonitoringCount = -1;

                    foreach (var button in _pipelineTabButtons)

                        button.Text = button.Text.Split('(')[0].TrimEnd() + " (—)";

                    if (!preserveRows) dgvArticles.Rows.Clear();

                }

            }

            finally

            {

                if (ReferenceEquals(_loadCts, request) && !IsDisposed)

                {

                    _loadingArticles = false;

                    dgvArticles.ResumeLayout();

                    dgvArticles.Invalidate();
                    UpdateSectionPresentation();

                }

                request.Dispose();

                if (ReferenceEquals(_loadCts, request)) _loadCts = null;

            }

        }



        private void RefreshPipelineTabStyles()

        {

            for (int i = 0; i < _pipelineTabButtons.Count; i++)

            {

                bool isActive = (i == _activePipelineTabIndex);

                QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(_pipelineTabButtons[i], isActive);
                _pipelineTabButtons[i].NormalColor = isActive ? UITheme.PrimaryDark : Color.White;

                _pipelineTabButtons[i].ForeColor = isActive ? Color.White : UITheme.TextPrimary;

                _pipelineTabButtons[i].BorderColor = isActive ? UITheme.PrimaryDark : UITheme.BorderColor;

                _pipelineTabButtons[i].HoverColor = isActive ? Color.FromArgb(45, 80, 125) : Color.FromArgb(243, 248, 253);

                _pipelineTabButtons[i].Font = isActive ? UITheme.FontBodyBold : UITheme.FontBody;

            }



        }



        public void SelectPipelineTab(int index)

        {

            if (index < 0 || index >= _pipelineTabButtons.Count) return;

            if (_activePipelineTabIndex == index && dgvArticles.Rows.Count > 0) return;

            _activePipelineTabIndex = index;

            if (_currentSection is WorkspaceSection.Revisions or WorkspaceSection.Copyediting)
            {
                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0 && cboSpecialFilter.SelectedIndex != 0)
                {
                    bool wasUpdating = _updatingFilters;
                    _updatingFilters = true;
                    try { cboSpecialFilter.SelectedIndex = 0; }
                    finally { _updatingFilters = wasUpdating; }
                }
            }



            RefreshPipelineTabStyles();



            _ = LoadArticlesCoreAsync(updateCounts: false);

        }



        public void SetStatusFilter(string statusName)
        {
            bool initializing = _isInitializing;
            bool wasUpdating = _updatingFilters;
            _isInitializing = true;
            _updatingFilters = true;
            try { ApplyStatusFilter(statusName); }
            finally
            {
                _isInitializing = initializing;
                _updatingFilters = wasUpdating;
                if (!initializing) _ = LoadArticlesCoreAsync(false);
            }
        }

        private void ApplyStatusFilter(string statusName)

        {

            if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            // Navigation from a dashboard/notification must not inherit a previous search.

            txtSearch.Clear();

            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;

            if (string.IsNullOrEmpty(statusName))

            {

                SelectPipelineTab(0);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

                return;

            }



            // Nếu tham số là lọc theo chuyên ngành (vd: cat:Công nghệ thông tin)

            if (statusName.StartsWith("cat:", StringComparison.OrdinalIgnoreCase))

            {

                string targetCat = statusName.Substring(4).Trim();

                SelectPipelineTab(0);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

                for (int i = 0; i < cboCategory.Items.Count; i++)

                {

                    if (cboCategory.Items[i] is ComboBoxItem cItem && 

                        (cItem.Text.Contains(targetCat, StringComparison.OrdinalIgnoreCase) || 

                         targetCat.Contains(cItem.Text, StringComparison.OrdinalIgnoreCase) ||

                         LanguageService.TranslateField(targetCat).Equals(cItem.Text, StringComparison.OrdinalIgnoreCase)))

                    {

                        cboCategory.SelectedIndex = i;

                        break;

                    }

                }

                return;

            }



            // Nếu tham số là mã định danh bài báo (vd: JST-0250) hoặc ID số: lọc trực tiếp bản thảo đó

            if (statusName.StartsWith("JST-", StringComparison.OrdinalIgnoreCase) || int.TryParse(statusName, out _))

            {

                SelectPipelineTab(0);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

                if (txtSearch != null)

                {

                    txtSearch.Text = statusName;

                }

                return;

            }



            if (statusName.Contains("quá hạn", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(2);

                SelectArticleFilter(3);

            }

            else if (statusName.Contains("nộp lại", StringComparison.OrdinalIgnoreCase) || statusName.Contains("vòng 2", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(2);

                SelectArticleFilter(0);

            }

            else if (statusName.Contains("thiếu pb2", StringComparison.OrdinalIgnoreCase) || statusName.Contains("khuyết", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(2);

                SelectArticleFilter(5);

            }

            else if (statusName.Contains("sơ duyệt", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(1);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            }

            else if (statusName.Contains("phản biện", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(2);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            }

            else if (statusName.Contains("sửa", StringComparison.OrdinalIgnoreCase) || statusName.Contains("quyết định", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(3);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            }

            else if (statusName.Contains("chế bản", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(4);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            }

            else if (statusName.Contains("xuất bản", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(5);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            }

            else if (statusName.Contains("từ chối", StringComparison.OrdinalIgnoreCase))

            {

                SelectPipelineTab(6);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            }

            else

            {

                SelectPipelineTab(0);

                if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
                if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;

            }

        }



        private static IReadOnlyList<string> PipelineStatuses(int index) => index switch

        {

            1 => new[] { "Chờ sơ duyệt", "Đang sơ duyệt", "Chờ sửa hình thức" },

            2 => new[] { "Chờ phản biện", "Đang phản biện" },

            3 => new[] { "Chờ chỉnh sửa", "Đã gửi bản sửa", "Chờ quyết định" },

            4 => new[] { "Đã chấp nhận", "Đang chế bản", "Sẵn sàng xuất bản", "Chờ duyệt xuất bản", "Chờ xuất bản" },

            5 => new[] { "Đã xuất bản" },

            _ => Array.Empty<string>()

        };



        private void ApplyPipelineTabCounts(Dictionary<string, int> counts)

        {

            if (_pipelineTabButtons.Count < 2) return;

            bool en = LanguageService.CurrentLanguage == "en";
            if (_currentSection is WorkspaceSection.Revisions or WorkspaceSection.Copyediting)
            {
                _pipelineTabButtons[0].Text = (en ? "Action required" : "Cần xử lý") + (_cachedActionableCount >= 0 ? $" ({_cachedActionableCount})" : "");
                _pipelineTabButtons[1].Text = (en ? "Awaiting / Tracking" : "Đang theo dõi") + (_cachedMonitoringCount >= 0 ? $" ({_cachedMonitoringCount})" : "");
                _pipelineTabButtons[0].Visible = true;
                _pipelineTabButtons[1].Visible = true;
                for (int i = 2; i < _pipelineTabButtons.Count; i++) _pipelineTabButtons[i].Visible = false;
                RefreshPipelineTabStyles();
                return;
            }

            if (_pipelineTabButtons.Count < 7) return;

            var allowed = WorkspacePolicy.GetArticleStatuses(_currentSection ?? WorkspaceSection.Intake);

            counts = counts.Where(kv => allowed.Contains(kv.Key)).ToDictionary(kv => kv.Key, kv => kv.Value);

            _cachedStatusCounts = counts;

            en = LanguageService.CurrentLanguage == "en";

            _pipelineTabButtons[0].Text = (en ? "All" : "Tất cả") + $" ({counts.Values.Sum()})";

            string[] labels = en

                ? new[] { "All", "Screening", "Review", "Revisions / Proposals", "Copyediting", "Published", "Rejected" }

                : new[] { "Tất cả", "Sơ duyệt", "Phản biện", "Bản sửa / Tờ trình", "Chế bản", "Đã xuất bản", "Từ chối" };

            for (int i = 1; i < _pipelineTabButtons.Count; i++)

            {

                var statuses = PipelineStatuses(i).Where(allowed.Contains).ToList();

                _pipelineTabButtons[i].Visible = statuses.Count > 0;

                _pipelineTabButtons[i].Text = labels[i] + $" ({statuses.Sum(status => counts.GetValueOrDefault(status))})";

            }

            RefreshPipelineTabStyles();

        }



        public void UpdatePipelineTabCounts() => _ = LoadArticlesAsync(updateCounts: true);



        private void ApplyLanguage()
        {
            bool wasInitializing = _isInitializing;
            bool wasUpdating = _updatingFilters;
            _isInitializing = true;
            _updatingFilters = true;
            try
            {
                int filterKey = SelectedArticleFilterKey;
                int statusKey = SelectedArticleStatusKey;
                int categoryIndex = cboCategory.SelectedIndex;

                LoadSpecialFilterItems();
                SelectArticleFilter(filterKey);
                cboArticleStatus.SelectedIndex = Math.Min(statusKey, cboArticleStatus.Items.Count - 1);

                LoadCategories();
                if (categoryIndex >= 0 && categoryIndex < cboCategory.Items.Count)
                    cboCategory.SelectedIndex = categoryIndex;
            }
            finally
            {
                _isInitializing = wasInitializing;
                _updatingFilters = wasUpdating;
            }

            lblSpecialFilter.Text = LanguageService.CurrentLanguage == "en" ? "Needs attention:" : "Cần xử lý:";
            lblArticleStatus.Text = LanguageService.CurrentLanguage == "en" ? "Status:" : "Trạng thái:";

            lblTitle.UseMnemonic = false;

            lblTitle.Text = LanguageService.Get("Articles_Title");

            lblSearch.Text = LanguageService.Get("Search");

            NetCompatibility.SetSearchPlaceholder(txtSearch, LanguageService.Get("Articles_SearchPlaceholder"));

            lblCategory.Text = LanguageService.Get("Articles_CategoryFilter");



            btnAdd.Text = LanguageService.Get("Articles_BtnAdd");

            btnDetail.Text = LanguageService.Get("Articles_BtnDetail");

            btnEdit.Text = LanguageService.Get("Articles_BtnEdit");

            btnDelete.Text = LanguageService.Get("Articles_BtnDelete");

            btnRefresh.Text = LanguageService.Get("Refresh");

            if (_btnExportCsv != null) _btnExportCsv.Text = LanguageService.CurrentLanguage == "en" ? "Export Excel/CSV" : "Xuất Excel / CSV";



            if (dgvArticles.Columns["MaDinhDanh"] != null) dgvArticles.Columns["MaDinhDanh"].HeaderText = LanguageService.Get("Col_ArticleCode");

            if (dgvArticles.Columns["TieuDe"] != null) dgvArticles.Columns["TieuDe"].HeaderText = LanguageService.CurrentLanguage == "en" ? "Manuscript" : "Bản thảo";

            if (dgvArticles.Columns["ChuyenNganh"] != null) dgvArticles.Columns["ChuyenNganh"].HeaderText = LanguageService.Get("Col_Field");

            if (dgvArticles.Columns["TacGia"] != null) dgvArticles.Columns["TacGia"].HeaderText = LanguageService.CurrentLanguage == "en" ? "Author / Field" : "Tác giả / Chuyên ngành";

            if (dgvArticles.Columns["TrangThai"] != null) dgvArticles.Columns["TrangThai"].HeaderText = WorkflowHandlerText.Header(LanguageService.CurrentLanguage == "en");

            if (dgvArticles.Columns["PhanBien"] != null) dgvArticles.Columns["PhanBien"].HeaderText = LanguageService.Get("Col_Reviews");

            if (dgvArticles.Columns["NgayCapNhat"] != null) dgvArticles.Columns["NgayCapNhat"].HeaderText = LanguageService.Get("Col_UpdatedDate");
            if (dgvArticles.Columns["CanXuLy"] != null) dgvArticles.Columns["CanXuLy"].HeaderText = LanguageService.CurrentLanguage == "en" ? "Action" : "Thao tác";



            if (_cachedStatusCounts != null)

            {

                ApplyPipelineTabCounts(_cachedStatusCounts);

            }



            ApplyPermissions();

            RefreshPipelineTabStyles();

            string reviewUnit = LanguageService.CurrentLanguage == "vi" ? "phiếu" : "reviews";

            foreach (DataGridViewRow row in dgvArticles.Rows)

            {

                if (row.Tag is BaiBao article)

                {

                    UpdateArticleCaseText(row);
                    row.Cells["TrangThai"].Value = WorkflowHandlerText.Resolve(article, LanguageService.CurrentLanguage == "en");
                    row.Cells["TrangThai"].ToolTipText = LanguageService.TranslateStatus(article.TrangThai);

                    row.Cells["ChuyenNganh"].Value = LanguageService.TranslateField(article.TenChuyenNganh);

                    if (row.Cells["PhanBien"].Tag is not bool && article.SoPhanBienDaGiao > 0)

                    {

                        row.Cells["PhanBien"].Value = $"{article.SoPhanBienDaDanhGia}/{article.SoPhanBienDaGiao} {reviewUnit}";

                    }

                }

            }

            UpdateFilterToggleState();

            UpdateSectionPresentation();

        }



        public void ApplyPermissions()

        {

            bool isEIC = AuthService.IsActingAsEIC();

            bool isAdmin = AuthService.IsActingAsAdmin();

            bool isEditor = AuthService.IsActingAsEditor();



            if (_isPublishedOnlyMode)

            {

                lblTitle.Text = (LanguageService.CurrentLanguage == "en")

                    ? "Published Articles"

                    : "Bài báo Đã xuất bản";

                btnAdd.Visible = false;

                btnEdit.Visible = false;

                btnDelete.Visible = false;

                btnDetail.Text = (LanguageService.CurrentLanguage == "en") ? "View dossier" : "Xem hồ sơ";

                flpPipelineTabs.Visible = false;

                if (cboSpecialFilter?.Parent != null) cboSpecialFilter.Parent.Visible = false;

                UpdateSectionPresentation();
                return;

            }

            else

            {

                flpPipelineTabs.Visible = true;

                btnTab5.Visible = false;

                if (cboSpecialFilter?.Parent != null) cboSpecialFilter.Parent.Visible = true;

            }



            if (isAdmin)

            {

                lblTitle.Text = (LanguageService.CurrentLanguage == "en")

                    ? "Manuscript Data Lookup (System Administration)"

                    : "Tra cứu dữ liệu bản thảo";

                btnAdd.Visible = false;      // Admin không tiếp nhận/nộp bản thảo

                btnEdit.Visible = false;     // Admin không hiệu chỉnh metadata học thuật

                btnDelete.Visible = false;   // ẨN HOÀN TOÀN: Admin kỹ thuật không được phép xóa bản thảo học thuật!

                btnDetail.Text = (LanguageService.CurrentLanguage == "en") ? "Technical Details" : "Xem dữ liệu bản thảo";

            }

            else if (isEIC)

            {

                lblTitle.Text = (LanguageService.CurrentLanguage == "en") ? "Manuscript Decisions" : "Phê duyệt Bản thảo";

                btnAdd.Visible = false;      // EIC tập trung duyệt quyết định học thuật, không nhập bản thảo

                btnEdit.Visible = false;

                btnDelete.Visible = true;    // EIC có thẩm quyền xóa/hủy bài vi phạm liêm chính

                btnDetail.Text = (LanguageService.CurrentLanguage == "en") ? "Review and decide" : "Xem chi tiết và phê duyệt";

            }

            else // Editor

            {

                bool isEn = LanguageService.CurrentLanguage == "en";

                lblTitle.Text = _currentSection switch

                {

                    WorkspaceSection.Intake => isEn ? "Manuscripts and Screening" : "Bản thảo và Sơ duyệt",

                    WorkspaceSection.PeerReview => isEn ? "Peer Review" : "Phản biện bài báo",

                    WorkspaceSection.Revisions => isEn ? "Revisions and Proposals" : "Bản sửa và Tờ trình",

                    WorkspaceSection.Copyediting => isEn ? "Copyediting and Proofs" : "Chế bản và Bản in thử",

                    _ => isEn ? "Manuscript Pipeline and Screening" : "Tiếp nhận và Sơ duyệt Bản thảo"

                };

                btnAdd.Visible = false;

                btnEdit.Visible = false;

                btnDelete.Visible = false;

                btnDetail.Text = _currentSection == WorkspaceSection.Revisions

                    ? (dgvArticles.CurrentRow?.Tag is BaiBao { HasRevisionSubmission: true } ? (isEn ? "Revision dossier" : "Xử lý bản sửa") : (isEn ? "Open manuscript" : "Mở bài báo"))

                    : (isEn ? "Open manuscript" : "Mở bài báo");

            }

            UpdateSectionPresentation();

        }



        private void BtnDetail_Click(object? sender, EventArgs e)

        {

            if (!CanUseSelectedArticle()) return;
            if (dgvArticles.CurrentRow?.Tag is BaiBao b)

            {

                OpenArticleDossier(b.MaBaiBao);

            }

            else

            {

                MessageBox.Show(

                    LanguageService.CurrentLanguage == "en" ? "Please select an article in the table to view details." : "Vui lòng chọn một bài báo trong bảng để xem chi tiết.",

                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",

                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }



        private void BtnAdd_Click(object? sender, EventArgs e)

        {

            if (WorkspaceService.CanOpen(WorkspaceSection.Intake) && FindForm() is FrmMain main)
                main.NavigateTo(WorkspaceSection.Intake);

        }



        private void BtnEdit_Click(object? sender, EventArgs e)

        {

            if (dgvArticles.CurrentRow?.Tag is BaiBao b)

            {

                if (CanUseSelectedArticle()) OpenArticleDossier(b.MaBaiBao);

            }

            else

            {

                MessageBox.Show(

                    LanguageService.CurrentLanguage == "en" ? "Please select a manuscript to view its dossier." : "Vui lòng chọn một bản thảo để xem hồ sơ.",

                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",

                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }



        private void BtnDelete_Click(object? sender, EventArgs e)

        {

            if (dgvArticles.CurrentRow?.Tag is BaiBao b)

            {

                bool canDelete = AuthService.IsActingAsEIC();

                if (!canDelete)

                {

                    MessageBox.Show(

                        LanguageService.CurrentLanguage == "en"

                            ? "According to the Editorial Board Regulations and Press Law:\nOnly the Editor-in-Chief has the authority to permanently delete or retract articles.\n\nAdministrators and Editors do not have permission to delete manuscripts."

                            : "Chỉ Tổng biên tập được xóa hoặc duyệt rút bài. Hãy chuyển sang vai trò Tổng biên tập để thực hiện.",

                        LanguageService.CurrentLanguage == "en" ? "Editor-in-Chief Permission Required · JST HUIT" : "Yêu cầu quyền Tổng biên tập · JST HUIT",

                        MessageBoxButtons.OK,

                        MessageBoxIcon.Warning);

                    return;

                }



                string confirmMsg = LanguageService.CurrentLanguage == "en"

                    ? $"Are you sure you want to delete manuscript:\n\"{b.TieuDe}\" (ID: JST-{b.MaBaiBao:D4})?\n\nNote: All related review assignments and attachments will also be safely removed."

                    : $"Bạn có chắc chắn muốn xóa bản thảo:\n\"{b.TieuDe}\" (Mã: JST-{b.MaBaiBao:D4})?\n\nLưu ý: Các phân công phản biện và file đính kèm của bài cũng sẽ bị xóa.";

                string confirmTitle = LanguageService.CurrentLanguage == "en" ? "Confirm Delete Manuscript" : "Xác nhận xóa bản thảo";

                var dr = MessageBox.Show(confirmMsg, confirmTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (dr == DialogResult.Yes)

                {

                    bool ok = BaiBaoService.XoaBaiBao(b.MaBaiBao, out string? err);

                    if (ok)

                    {

                        MessageBox.Show(

                            LanguageService.CurrentLanguage == "en" ? "Manuscript deleted successfully!" : "Xóa bản thảo thành công!",

                            LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",

                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        LoadArticles();

                    }

                    else

                    {

                        MessageBox.Show(

                            err ?? (LanguageService.CurrentLanguage == "en" ? "Error deleting manuscript." : "Lỗi khi xóa bài báo."),

                            LanguageService.CurrentLanguage == "en" ? "Error" : "Lỗi",

                            MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }

            }

            else

            {

                MessageBox.Show(

                    LanguageService.CurrentLanguage == "en" ? "Please select a manuscript in the table to delete." : "Vui lòng chọn một bản thảo trong bảng để xóa.",

                    LanguageService.CurrentLanguage == "en" ? "Notice" : "Thông báo",

                    MessageBoxButtons.OK, MessageBoxIcon.Information);

            }

        }



        public async void SelectAndHighlightArticle(int maBaiBao, bool openDetailDialog = false)

        {

            if (maBaiBao <= 0) return;



            // Apply the navigation filters together, then select from the completed response.

            _isInitializing = true;

            try

            {

                _activePipelineTabIndex = 0;

                cboCategory.SelectedIndex = 0;

                cboSpecialFilter.SelectedIndex = 0;
                cboArticleStatus.SelectedIndex = 0;

                txtSearch.Clear();

                RefreshPipelineTabStyles();

            }

            finally { _isInitializing = false; }

            var load = LoadArticlesAsync(false);

            int version = _articleLoadVersion;

            await load;

            if (IsDisposed || version != _articleLoadVersion || _articleLoadFailed) return;



            DataGridViewRow? targetRow = null;

            foreach (DataGridViewRow r in dgvArticles.Rows)

            {

                if (r.Tag is BaiBao b && b.MaBaiBao == maBaiBao)

                {

                    targetRow = r;

                    break;

                }

            }



            if (targetRow != null)

            {

                dgvArticles.ClearSelection();

                targetRow.Selected = true;

                if (dgvArticles.Columns.Contains("TieuDe"))

                {

                    dgvArticles.CurrentCell = targetRow.Cells["TieuDe"];

                }

                else if (targetRow.Cells.Count > 0)

                {

                    var cell = targetRow.Cells["TieuDe"] ?? targetRow.Cells.Cast<DataGridViewCell>().FirstOrDefault(c => c.Visible);
                    if (cell != null) dgvArticles.CurrentCell = cell;

                }



                int displayIndex = Math.Max(0, targetRow.Index - 2);

                if (displayIndex < dgvArticles.RowCount)

                {

                    dgvArticles.FirstDisplayedScrollingRowIndex = displayIndex;

                }



                // Highlight nhận diện tức thì (Xanh nhạt dịu mắt, không dùng màu vàng cảnh báo quá hạn)

                targetRow.DefaultCellStyle.BackColor = Color.FromArgb(224, 242, 254);



                if (openDetailDialog)

                {

                    OpenArticleDossier(maBaiBao);

                }

            }

        }



        private class ComboBoxItem

        {

            public string Text { get; }

            public int Value { get; }



            public ComboBoxItem(string text, int value)

            {

                Text = text;

                Value = value;

            }



            public override string ToString() => Text;

        }

    }

}

