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
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcEicDashboard : UserControl
    {
        private List<EicApprovalItem> _allItems = new();
        private List<EicApprovalItem> _filteredItems = new();
        private string _currentFilterKey = "ALL";
        private string? _specificTypeFilter;
        private bool _updatingTypeFilter;
        private WorkspaceSection _currentSection = WorkspaceSection.EicOverview;
        private string? _loadError;
        private bool _hasRequestedData;
        private bool _loading;
        private bool _deltaEicRows;
        private long _sourceGeneration = -1;
        private long _dataRevision = -1;
        private int? _sourceUserId;
        private string? _restoreDossierKey;
        private CancellationTokenSource? _loadCts;
        private EicDashboardMetrics _metrics = new();
        private readonly List<Button> _workflowStepButtons = new();

#pragma warning disable CS0067
        public event Action<string>? OnNavigateRequested;
#pragma warning restore CS0067

        public UcEicDashboard()
        {
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            SetupCustomStyles();
            SetupCustomEvents();
            SetupDossierActions();

            if (!DesignMode)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (RecreatingHandle) { base.OnHandleDestroyed(e); return; }
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            CancelPendingRead();
            base.OnHandleDestroyed(e);
        }

        private void CancelPendingRead()
        {
            var previous = _loadCts;
            _loadCts = null;
            previous?.Cancel();
        }

        private void SetupCustomStyles()
        {
            lblHeaderTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblHeaderTitle.ForeColor = UITheme.TextPrimary;
            lblHeaderTitle.UseMnemonic = false;

            lblUserGreeting.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            lblUserGreeting.ForeColor = UITheme.TextSecondary;
            lblUserGreeting.UseMnemonic = false;

            lblEyebrow.UseMnemonic = false;
            lblEyebrow.ForeColor = Color.FromArgb(2, 132, 199);
            lblEyebrow.Visible = false;

            UITheme.ApplySecondaryButton(btnRefresh);
            btnRefresh.BorderRadius = 6;
            btnRefresh.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

            lblGridTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblGridTitle.ForeColor = UITheme.TextPrimary;
            lblGridTitle.UseMnemonic = false;

            lblTableCount.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            lblTableCount.ForeColor = UITheme.TextSecondary;
            lblTableCount.UseMnemonic = false;

            pnlFilterPill.BackColor = Color.White;
            lblFilterBadge.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblFilterBadge.ForeColor = Color.Black;
            lblFilterBadge.BackColor = Color.Transparent;

            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.FlatAppearance.BorderSize = 0;
            btnResetFilter.BackColor = Color.Transparent;
            btnResetFilter.ForeColor = Color.Black;
            btnResetFilter.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnResetFilter.Cursor = Cursors.Hand;
            FilterButtonStyle.Apply(btnResetFilter);

            cboTypeFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTypeFilter.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            cboTypeFilter.ForeColor = UITheme.TextPrimary;
            cboTypeFilter.BackColor = Color.White;

            txtSearch.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            txtSearch.ForeColor = UITheme.TextPrimary;
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            btnOpenDossier.NormalColor = UITheme.Primary;
            btnOpenDossier.UseConfiguredColors = true;
            btnOpenDossier.HoverColor = UITheme.PrimaryHover;
            btnOpenDossier.PressedColor = Color.FromArgb(10, 116, 183);
            btnOpenDossier.BorderColor = Color.Transparent;
            btnOpenDossier.ForeColor = Color.White;
            btnOpenDossier.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            btnOpenDossier.BorderRadius = 6;
            btnOpenDossier.Enabled = false;
            btnOpenDossier.Visible = false;

            pnlTop.BackColor = Color.White;
            pnlCard.BackColor = Color.White;
            pnlCardHeader.BackColor = Color.White;
            pnlContent.BackColor = UITheme.AppBackground;

            UITheme.ApplyModernGridStyle(dgvApprovals, enableContentSizing: false);
            dgvApprovals.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            dgvApprovals.DefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Regular);
            dgvApprovals.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            dgvApprovals.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 72);
            dgvApprovals.RowTemplate.Height = EditorialDialogLayout.Px(this, 78);
            dgvApprovals.ColumnHeadersHeight = EditorialDialogLayout.Px(this, 46);
            dgvApprovals.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCellsExceptHeaders;
            EditorialLayout.ShowEmptyState(dgvApprovals, () =>
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                if (_loading) return isEn ? "Loading dossiers…" : "Đang tải hồ sơ…";
                if (_loadError != null)
                    return isEn
                        ? "Unable to load dossiers. Click Refresh to retry."
                        : "Chưa tải được hồ sơ. Vui lòng bấm Làm mới để thử lại.";
                if (_currentSection == WorkspaceSection.Disputes
                    && string.IsNullOrWhiteSpace(txtSearch.Text) && string.IsNullOrEmpty(_specificTypeFilter))
                    return isEn
                        ? "No review disagreement dossiers currently require action."
                        : "Hiện không có hồ sơ phản biện bất đồng cần xử lý.";
                if (_allItems.Count == 0)
                    return isEn
                        ? "No dossiers available in your executive scope."
                        : "Hiện không có hồ sơ cần xử lý.";
                return isEn
                    ? "No dossiers match the current filter or search criteria."
                    : "Không có hồ sơ nào phù hợp với bộ lọc hoặc từ khóa tìm kiếm.";
            });

            colCode.DefaultCellStyle.Font = new Font("Consolas", 11F, FontStyle.Bold);
            colCode.DefaultCellStyle.ForeColor = UITheme.TextPrimary;
            colCode.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colCode.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colSubmitDate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colSubmitDate.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colWaitTime.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colWaitTime.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            colWaitTime.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colRequestType.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colRequestType.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colDossierStatus.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colDossierStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colDossierStatus.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colTitle.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            colTitle.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colTitle.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            colAction.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            colAction.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

            BuildExecutiveLayout();
            colCode.Visible = colWaitTime.Visible = colRequestType.Visible = false;
            colAction.Visible = true;
            colSubmitDate.Visible = true;
            colSubmitDate.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            colDossierStatus.Visible = true;

            GridTextAlignment.Set(dgvApprovals, DataGridViewContentAlignment.MiddleLeft,
                "colTitle", "colSubmitter", "colSubmitDate", "colDossierStatus");
            GridTextAlignment.AlignHeaderTo(dgvApprovals, 10,
                "colTitle", "colSubmitter", "colSubmitDate", "colDossierStatus");
            GridTextAlignment.Set(dgvApprovals, DataGridViewContentAlignment.MiddleCenter,
                "colAction");
            dgvApprovals.CellPainting -= DgvApprovals_CellPainting;
            dgvApprovals.CellPainting += DgvApprovals_DossierCasePainting;
            int measuredActionMinimum;
            using (var actionFont = new Font("Segoe UI", 13F, FontStyle.Bold))
            {
                string[] keys = { "Screening", "Decision", "RevisionDecision", "Dispute", "SupplementalReview", "RereviewRoster", "WithdrawalDossier", "PublishApproval", "IssueRelease", "PublicationAmendment", "ConcernResolution", "ConcernIntake" };
                int actionWidth = keys.SelectMany(key => new[] { false, true }.Select(en =>
                    TextRenderer.MeasureText(GetPendingActionText(new EicApprovalItem { RequestTypeKey = key, DossierStatus = "", IsEligible = true }, en), actionFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width)).Max();
                measuredActionMinimum = (int)Math.Ceiling(actionWidth * 96.0 / DeviceDpi) + 36;
            }
            EditorialLayout.ConfigureProportionalGrid(dgvApprovals,
                ("colTitle", 300, 70),
                ("colSubmitter", 210, 30));
            void SizeUtilityColumns()
            {
                if (dgvApprovals.IsDisposed || ManualGridColumnSizing.IsManual(dgvApprovals)) return;
                int Px(int value) => EditorialDialogLayout.Px(this, value);
                foreach (var (column, width) in new[] { (colSubmitDate, 185), (colDossierStatus, 190), (colAction, measuredActionMinimum) })
                {
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                    column.MinimumWidth = Px(width);
                    column.Width = Px(width);
                }
            }
            SizeUtilityColumns();
            dgvApprovals.DpiChangedAfterParent += (_, _) => SizeUtilityColumns();
            GridHeaderWrapping.Apply(dgvApprovals);
            dgvApprovals.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvApprovals.RowsDefaultCellStyle.Padding = dgvApprovals.AlternatingRowsDefaultCellStyle.Padding = new Padding(8, 4, 8, 4);
        }

        private void SetupCustomEvents()
        {
            pnlTop.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
            };

            pnlCard.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawRectangle(p, 0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
            };

            btnRefresh.Click += (s, e) => LoadData();

            cardDecisions.Click += (s, e) => ToggleFilter("Decision");
            cardDisputes.Click += (s, e) => ToggleFilter("Dispute");
            cardPublishApproval.Click += (s, e) => ToggleFilter("PublishApproval");
            cardIssueRelease.Click += (s, e) => ToggleFilter("IssueRelease");

            if (btnViewAll != null) btnViewAll.Click += (s, e) => SetFilter("ALL");

            btnResetFilter.Click += (s, e) => ResetActiveFilter();

            cboTypeFilter.SelectedIndexChanged += CboTypeFilter_SelectedIndexChanged;
            txtSearch.TextChanged += (s, e) => ApplySearchAndFilter();

            btnOpenDossier.Click += (s, e) => OpenSelectedDossier();
            dgvApprovals.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) OpenSelectedDossier();
            };
            dgvApprovals.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    OpenSelectedDossier();
                }
            };

            dgvApprovals.SelectionChanged += (s, e) => UpdateOpenAction();
            dgvApprovals.CurrentCellChanged += (s, e) => UpdateOpenAction();
            dgvApprovals.CellClick += DgvApprovals_CellClick;

            // Legacy buttons wired to retain compatibility
            if (btnAct1 != null) btnAct1.Click += (s, e) => OpenQueueAction("Decision");
            if (btnAct2 != null) btnAct2.Click += (s, e) => OpenQueueAction("Dispute");
            if (btnAct3 != null) btnAct3.Click += (s, e) => OpenQueueAction("IssueRelease");

            _workflowStepButtons.Clear();
            if (btnStep1 != null) { _workflowStepButtons.Add(btnStep1); btnStep1.Click += (s, e) => ToggleFilter("Decision"); }
            if (btnStep2 != null) { _workflowStepButtons.Add(btnStep2); btnStep2.Click += (s, e) => ToggleFilter("Dispute"); }
            if (btnStep3 != null) { _workflowStepButtons.Add(btnStep3); btnStep3.Click += (s, e) => ToggleFilter("PublishApproval"); }
            if (btnStep4 != null) { _workflowStepButtons.Add(btnStep4); btnStep4.Click += (s, e) => ToggleFilter("IssueRelease"); }
        }

        private void AdjustApprovalsColumns() => dgvApprovals.PerformLayout();

        private void ToggleFilter(string filterKey)
        {
            if (_currentFilterKey == filterKey)
            {
                SetFilter("ALL");
            }
            else
            {
                SetFilter(filterKey);
            }
        }

        private void SetFilter(string filterKey)
        {
            var required = SectionFilter(_currentSection);
            if (required != "ALL" && filterKey != required && filterKey != "ALL")
            {
                var destination = filterKey switch
                {
                    "Decision" => WorkspaceSection.Decisions,
                    "Dispute" => WorkspaceSection.Disputes,
                    "PublishApproval" => WorkspaceSection.ProductionDossiers,
                    "IssueRelease" => WorkspaceSection.IssueApproval,
                    _ => _currentSection
                };
                OnNavigateRequested?.Invoke(destination.ToString());
                return;
            }
            string nextFilter = required == "ALL" ? filterKey : required;
            if (_currentFilterKey != nextFilter) _specificTypeFilter = null;
            _currentFilterKey = nextFilter;
            UpdateTypeFilterItems();

            cardDecisions.IsSelected = (_currentFilterKey == "Decision");
            cardDisputes.IsSelected = (_currentFilterKey == "Dispute");
            cardPublishApproval.IsSelected = (_currentFilterKey == "PublishApproval");
            cardIssueRelease.IsSelected = (_currentFilterKey == "IssueRelease");

            UpdateWorkflowStepStyles();
            ApplySearchAndFilter();
        }

        private void ResetActiveFilter()
        {
            txtSearch.Clear();
            _specificTypeFilter = null;
            if (cboTypeFilter != null && cboTypeFilter.Items.Count > 0)
                cboTypeFilter.SelectedIndex = 0;
            if (_currentSection == WorkspaceSection.EicOverview)
                SetFilter("ALL");
            else
                ApplySearchAndFilter();
        }

        private void CboTypeFilter_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (!_updatingTypeFilter && cboTypeFilter.SelectedItem is FilterTypeItem item)
            {
                _specificTypeFilter = item.Key;
                ApplySearchAndFilter();
            }
        }

        private void UpdateWorkflowStepStyles()
        {
            void StyleButton(Button btn, bool isSelected)
            {
                if (isSelected)
                {
                    btn.BackColor = Color.FromArgb(224, 242, 254);
                    btn.ForeColor = Color.FromArgb(2, 132, 199);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(147, 197, 253);
                    btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
                else
                {
                    btn.BackColor = Color.FromArgb(243, 247, 252);
                    btn.ForeColor = Color.FromArgb(3, 105, 161);
                    btn.FlatAppearance.BorderColor = Color.FromArgb(219, 234, 254);
                    btn.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                }
            }

            if (btnStep1 != null) StyleButton(btnStep1, _currentFilterKey == "Decision");
            if (btnStep2 != null) StyleButton(btnStep2, _currentFilterKey == "Dispute");
            if (btnStep3 != null) StyleButton(btnStep3, _currentFilterKey == "PublishApproval");
            if (btnStep4 != null) StyleButton(btnStep4, _currentFilterKey == "IssueRelease");
        }

        private void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";

            btnRefresh.Text = isEn ? "Refresh" : "Làm mới";
            btnOpenDossier.Text = isEn ? "Open manuscript" : "Mở bài báo";

            cardDecisions.Title = isEn ? "Manuscripts Awaiting Decision" : "Hồ sơ chờ quyết định";
            cardDecisions.Subtext = "";

            cardDisputes.Title = isEn ? "Conflicting Reviews" : "Phản biện bất đồng";
            cardDisputes.Subtext = "";

            cardPublishApproval.Title = isEn ? "Production Dossiers" : "Hồ sơ chế bản";
            cardPublishApproval.Subtext = "";

            cardIssueRelease.Title = isEn ? "Issues Pending Release" : "Số tạp chí chờ duyệt";
            cardIssueRelease.Subtext = "";

            NetCompatibility.SetSearchPlaceholder(txtSearch, isEn ? "Search by code, title, submitter..." : "Tìm mã, tên, người trình...");

            colCode.HeaderText = isEn ? "Code" : "Mã hồ sơ";
            colTitle.HeaderText = isEn ? "Dossier" : "Hồ sơ";
            colRequestType.HeaderText = isEn ? "Approval item" : "Nội dung phê duyệt";
            colSubmitter.HeaderText = isEn ? "Submitter" : "Người trình";
            colSubmitDate.HeaderText = isEn ? "Submit Date" : "Ngày trình";
            colWaitTime.HeaderText = isEn ? "Days Pending" : "Số ngày chờ";
            colDossierStatus.HeaderText = WorkflowHandlerText.Header(isEn);
            colAction.HeaderText = isEn ? "Action" : "Thao tác";

            UpdateUrgentLabels();
            UpdateWorkflowStepTexts();
            ApplyExecutiveSectionLayout();
            ApplySearchAndFilter();

            if (_hasRequestedData && _loadError == null && WorkspaceService.CanOpen(_currentSection))
                LoadData();
        }

        private void UpdateWorkflowStepTexts()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";

            if (btnStep1 != null)
                btnStep1.Text = isEn
                    ? (_metrics.BanThaoChoQuyetDinh > 0 ? $"1. Decisions ({_metrics.BanThaoChoQuyetDinh})" : "1. Decisions")
                    : (_metrics.BanThaoChoQuyetDinh > 0 ? $"1. Quyết định bài ({_metrics.BanThaoChoQuyetDinh})" : "1. Quyết định bài");

            if (btnStep2 != null)
                btnStep2.Text = isEn
                    ? (_metrics.PhanBienCanQuyetDinh > 0 ? $"2. Disputes ({_metrics.PhanBienCanQuyetDinh})" : "2. Disputes")
                    : (_metrics.PhanBienCanQuyetDinh > 0 ? $"2. Phản biện bất đồng ({_metrics.PhanBienCanQuyetDinh})" : "2. Phản biện bất đồng");

            if (btnStep3 != null)
                btnStep3.Text = isEn
                    ? (_metrics.ChoDuyetXuatBan > 0 ? $"3. Publish Approval ({_metrics.ChoDuyetXuatBan})" : "3. Publish Approval")
                    : (_metrics.ChoDuyetXuatBan > 0 ? $"3. Duyệt xuất bản ({_metrics.ChoDuyetXuatBan})" : "3. Duyệt xuất bản");

            if (btnStep4 != null)
                btnStep4.Text = isEn
                    ? (_metrics.SoBaoChoPhatHanh > 0 ? $"4. Issue Release ({_metrics.SoBaoChoPhatHanh})" : "4. Issue Release")
                    : (_metrics.SoBaoChoPhatHanh > 0 ? $"4. Phát hành số ({_metrics.SoBaoChoPhatHanh})" : "4. Phát hành số");

            if (btnViewAll != null)
                btnViewAll.Text = isEn ? "All Dossiers →" : "Tất cả hồ sơ →";
        }

        public void SetSection(WorkspaceSection section)
        {
            if (_currentSection == section && _hasRequestedData && _sourceGeneration == JournalApiClient.CurrentSessionGeneration
                && _sourceUserId == AuthService.CurrentUser?.MaNguoiDung) return;
            if (_currentSection != section)
            {
                _specificTypeFilter = null;
                _contextDossierKey = null;
                // This snapshot contains all executive queues; changing the filter is local.
                if (!_loading && (_sourceGeneration != JournalApiClient.CurrentSessionGeneration || _sourceUserId != AuthService.CurrentUser?.MaNguoiDung))
                {
                    _allItems.Clear(); _filteredItems.Clear();
                    _sourceGeneration = -1; _hasRequestedData = false;
                    _loadError = null;
                }
            }
            _currentSection = section;
            ApplyExecutiveSectionLayout();
            SetFilter(SectionFilter(section));
        }

        private static string SectionFilter(WorkspaceSection section) => section switch
        {
            WorkspaceSection.Decisions => "Decision",
            WorkspaceSection.Disputes => "Dispute",
            WorkspaceSection.ProductionDossiers => "PublishApproval",
            WorkspaceSection.IssueApproval => "IssueRelease",
            _ => "ALL"
        };

        private void OpenQueueAction(string kind)
        {
            if (!WorkspaceService.CanOpen(_currentSection) || _loadError != null) return;
            if (SectionFilter(_currentSection) != "ALL" && SectionFilter(_currentSection) != kind)
            {
                SetFilter(kind);
                return;
            }
            SetFilter(kind);
        }

        private void UpdateOpenAction()
        {
            var row = (dgvApprovals.CurrentRow is { Selected: true } ? dgvApprovals.CurrentRow : null)
                ?? (dgvApprovals.SelectedRows.Count > 0 ? dgvApprovals.SelectedRows[0] : null);
            var item = row?.Tag as EicApprovalItem;
            bool selected = item != null && item.Id > 0;
            bool en = LanguageService.CurrentLanguage == "en";
            string caption = selected ? DossierActionCaption(item!, en) : en ? "Open manuscript" : "Mở bài báo";
            btnOpenDossier.Enabled = selected && CanUseLoadedDossiers;
            btnOpenDossier.Visible = false;
            if (btnOpenDossier.Text != caption)
            {
                btnOpenDossier.Text = caption;
                ArrangeCardHeader();
            }
        }

        private void OpenSelectedDossier()
        {
            if (!CanUseLoadedDossiers) return;
            var targetRow = (dgvApprovals.CurrentRow is { Selected: true } ? dgvApprovals.CurrentRow : null)
                ?? (dgvApprovals.SelectedRows.Count > 0 ? dgvApprovals.SelectedRows[0] : null);
            if (targetRow?.Tag is not EicApprovalItem item) return;
            ExecuteActionForItem(item);
        }

        public void EnsureLoaded()
        {
            if (!_eicReads.HasSource) LoadData();
            else _ = RefreshFromServerAsync();
        }

        public void LoadData()
        {
            _ = LoadDataAsync();
        }

        private readonly WorkspaceListRead _eicReads = new();
        public Task RefreshFromServerAsync() => IsDisposed || !Visible || !Enabled
            ? Task.CompletedTask : _eicReads.RunAsync(false, () => LoadDataCoreAsync(_eicReads.HasSource));

        public Task LoadDataAsync() => _eicReads.RunAsync(true, () => LoadDataCoreAsync(_eicReads.HasSource));

        private async Task<bool> LoadDataCoreAsync(bool preserveRows)
        {
            if (IsDisposed || Disposing) return false;
            if (!WorkspaceService.CanOpen(_currentSection))
            {
                ShowLoadError("Không có quyền mở danh mục hồ sơ này.");
                return false;
            }
            using var fresh = JournalApiClient.FreshCollectionReads();
            var pin = new NguoiDungService.SelfProfilePin();
            _deltaEicRows = preserveRows;
            _hasRequestedData = true;
            _loading = true;
            CancelPendingRead();
            _loadCts = new CancellationTokenSource();
            var request = _loadCts;
            var token = request.Token;
            long generation = JournalApiClient.CurrentSessionGeneration;
            long dataRevision = JournalApiClient.CurrentDataRevision;
            var userId = AuthService.CurrentUser?.MaNguoiDung;
            _restoreDossierKey = !preserveRows && dgvApprovals.CurrentRow is { Selected: true, Tag: EicApprovalItem selected } ? DossierIdentity(selected) : null;
            if (!preserveRows)
            {
                _sourceGeneration = -1;
                _allItems.Clear();
                _filteredItems.Clear();
                dgvApprovals.Rows.Clear();
                cardDecisions.Value = cardDisputes.Value = cardPublishApproval.Value = cardIssueRelease.Value = "—";
                if (btnAct1 != null) btnAct1.Enabled = false;
                if (btnAct2 != null) btnAct2.Enabled = false;
                if (btnAct3 != null) btnAct3.Enabled = false;
                btnRefresh.Enabled = false;
                btnOpenDossier.Enabled = false;
            btnOpenDossier.Visible = false;
            }
            UpdateGreetingAndIndicator();
            ArrangeCardHeader();

            try
            {
                var (metrics, items, error) = await Task.Run(() => EicDashboardService.GetDashboardData(), token);
                if (token.IsCancellationRequested || IsDisposed || !pin.IsCurrent || generation != JournalApiClient.CurrentSessionGeneration
                    || userId != AuthService.CurrentUser?.MaNguoiDung || dataRevision != JournalApiClient.CurrentDataRevision || !WorkspaceService.CanOpen(_currentSection)) return false;

                if (error != null)
                {
                    if (preserveRows) { _loadError = error; UpdateGreetingAndIndicator(); }
                    else ShowLoadError(error);
                    return false;
                }
                items = items.Where(item => QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesDossier(item.RequestTypeKey)).ToList();
                metrics = new EicDashboardMetrics
                {
                    BanThaoChoQuyetDinh = items.Count(x => EicDashboardService.MatchesRequestType(x.RequestTypeKey, "Decision")),
                    PhanBienCanQuyetDinh = items.Count(x => EicDashboardService.MatchesRequestType(x.RequestTypeKey, "Dispute")),
                    ChoDuyetXuatBan = items.Count(x => x.RequestTypeKey == "PublishApproval"),
                    SoBaoChoPhatHanh = items.Count(x => x.RequestTypeKey == "IssueRelease")
                };
                if (preserveRows && System.Text.Json.JsonSerializer.Serialize(new { _metrics, _allItems })
                    == System.Text.Json.JsonSerializer.Serialize(new { _metrics = metrics, _allItems = items }))
                { _loadError = null; _dataRevision = dataRevision; UpdateGreetingAndIndicator(); return true; }
                _loadError = null;
                _metrics = metrics;
                _allItems = items;
                _sourceGeneration = generation;
                _dataRevision = dataRevision;
                _sourceUserId = userId;
                if (btnAct1 != null) btnAct1.Enabled = true;
                if (btnAct2 != null) btnAct2.Enabled = true;
                if (btnAct3 != null) btnAct3.Enabled = true;

                cardDecisions.Value = _metrics.BanThaoChoQuyetDinh.ToString();
                cardDisputes.Value = _metrics.PhanBienCanQuyetDinh.ToString();
                cardPublishApproval.Value = _metrics.ChoDuyetXuatBan.ToString();
                cardIssueRelease.Value = _metrics.SoBaoChoPhatHanh.ToString();

                cardDecisions.Subtext = "";
                cardDisputes.Subtext = "";
                cardPublishApproval.Subtext = "";
                cardIssueRelease.Subtext = "";

                UpdateUrgentLabels();
                UpdateGreetingAndIndicator();
                UpdateWorkflowStepTexts();
                UpdateWorkflowStepStyles();
                UpdateTypeFilterItems();
                ApplySearchAndFilter();
                AdjustApprovalsColumns();
                return true;
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested && !IsDisposed && pin.IsCurrent && generation == JournalApiClient.CurrentSessionGeneration
                    && userId == AuthService.CurrentUser?.MaNguoiDung && WorkspaceService.CanOpen(_currentSection))
                { if (preserveRows) { _loadError = ex.Message; UpdateGreetingAndIndicator(); } else ShowLoadError(ex.Message); }
            }
            finally
            {
                if (ReferenceEquals(_loadCts, request))
                {
                    _loadCts = null;
                    _loading = false;
                    _deltaEicRows = false;
                    _restoreDossierKey = null;
                    if (!IsDisposed)
                    {
                        btnRefresh.Enabled = true;
                        UpdateGreetingAndIndicator();
                        ArrangeCardHeader();
                        dgvApprovals.Invalidate();
                        UpdateOpenAction();
                    }
                }
                request.Dispose();
            }
            return false;
        }

        private void UpdateUrgentLabels()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";

            if (lblUrgent1Desc != null)
            {
                lblUrgent1Desc.Text = isEn
                    ? $"Manuscripts pending decision ({_metrics.BanThaoChoQuyetDinh})"
                    : $"Bản thảo chờ duyệt quyết định ({_metrics.BanThaoChoQuyetDinh})";
            }

            if (lblUrgent2Desc != null)
            {
                lblUrgent2Desc.Text = isEn
                    ? $"Review disagreement cases ({_metrics.PhanBienCanQuyetDinh})"
                    : $"Phản biện bất đồng ({_metrics.PhanBienCanQuyetDinh})";
            }

            if (lblUrgent3Desc != null)
            {
                lblUrgent3Desc.Text = isEn
                    ? $"Journal issues pending release ({_metrics.SoBaoChoPhatHanh})"
                    : $"Số báo chờ duyệt phát hành ({_metrics.SoBaoChoPhatHanh})";
            }
        }

        private void ShowLoadError(string error)
        {
            _loadError = error;
            _allItems.Clear();
            _filteredItems.Clear();
            _metrics = new EicDashboardMetrics();
            cardDecisions.Value = cardDisputes.Value = cardPublishApproval.Value = cardIssueRelease.Value = "—";
            dgvApprovals.Rows.Clear();
            if (btnAct1 != null) btnAct1.Enabled = false;
            if (btnAct2 != null) btnAct2.Enabled = false;
            if (btnAct3 != null) btnAct3.Enabled = false;
            btnOpenDossier.Enabled = false;
            btnOpenDossier.Visible = false;
            UpdateGreetingAndIndicator();
            UpdateTypeFilterItems();
            UpdateFilterPill();
        }

        internal void LoadDemoItemsForAudit()
        {
            _allItems = new List<EicApprovalItem>
            {
                new EicApprovalItem
                {
                    Id = 1,
                    Code = "BB-2026-001",
                    Title = "Nghiên cứu ứng dụng công nghệ viễn thám trong giám sát sạt lở bờ sông",
                    RequestType = "Bản thảo chờ quyết định",
                    RequestTypeKey = "Decision",
                    Submitter = "Trần Xuân Hướng (Ban biên tập)",
                    ActualSubmitDate = DateTime.Today.AddDays(-3),
                    DossierStatus = "Đã hoàn thành 2/2 phiếu phản biện độc lập",
                    IsEligible = true
                },
                new EicApprovalItem
                {
                    Id = 2,
                    Code = "BB-2026-004",
                    Title = "Thuật toán tối ưu hóa bầy đàn áp dụng trong điều phối mạng lưới logistics",
                    RequestType = "Phản biện bất đồng",
                    RequestTypeKey = "Dispute",
                    Submitter = "Lê Hoàng Long (Biên tập viên)",
                    ActualSubmitDate = DateTime.Today.AddDays(-6),
                    DossierStatus = "Ý kiến đánh giá bất đồng (1 Chấp nhận, 1 Từ chối)",
                    IsEligible = true
                },
                new EicApprovalItem
                {
                    Id = 3,
                    Code = "BB-2026-007",
                    Title = "Đánh giá chất lượng nước mặt lưu vực sông Sài Gòn giai đoạn 2024-2026",
                    RequestType = "Duyệt xuất bản",
                    RequestTypeKey = "PublishApproval",
                    Submitter = "Phạm Thị Mai (Biên tập viên)",
                    ActualSubmitDate = DateTime.Today.AddDays(-10),
                    DossierStatus = "Bài đã hoàn tất bản in thử",
                    IsEligible = true
                },
                new EicApprovalItem
                {
                    Id = 4,
                    Code = "VOL-2026-N02",
                    Title = "Tập 34 - Số 2 (Tháng 06/2026) Chuyên san Khoa học Ứng dụng",
                    RequestType = "Phát hành số báo",
                    RequestTypeKey = "IssueRelease",
                    Submitter = "Thư ký tòa soạn",
                    ActualSubmitDate = DateTime.Today.AddDays(-2),
                    DossierStatus = "Đã hoàn tất hồ sơ xếp số, phân trang và gán DOI",
                    IsEligible = true,
                    IsIssue = true
                }
            };
            UpdateTypeFilterItems();
            ApplySearchAndFilter();
        }

        private void UpdateGreetingAndIndicator()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            lblUserGreeting.Text = "";
            lblUserGreeting.Visible = false;
            bool initialLoading = _loading && !_deltaEicRows;
            lblTableCount.Visible = initialLoading || _loadError != null;
            lblTableCount.Text = initialLoading ? (isEn ? "Loading dossiers…" : "Đang tải hồ sơ…")
                : _loadError != null ? (isEn ? "Unable to load dossiers" : "Chưa tải được hồ sơ") : (_allItems.Count > 0 ? (isEn ? $"Showing {_filteredItems.Count} dossiers" : $"Hiển thị {_filteredItems.Count} hồ sơ") : "");
            lblGridTitle.Visible = _currentSection == WorkspaceSection.EicOverview || _loadError != null;
            if (_loadError != null)
            {
                lblGridTitle.Text = isEn ? "Unable to load dossiers. Please refresh or check connection." : "Không thể tải danh sách hồ sơ. Vui lòng bấm Làm mới hoặc kiểm tra kết nối.";
                lblGridTitle.ForeColor = UITheme.Danger;
                if (lblUrgent1Desc != null) lblUrgent1Desc.Text = "—";
                if (lblUrgent2Desc != null) lblUrgent2Desc.Text = "—";
                if (lblUrgent3Desc != null) lblUrgent3Desc.Text = "—";
                return;
            }

            lblGridTitle.ForeColor = UITheme.TextPrimary;
            if (_currentSection == WorkspaceSection.EicOverview)
            {
                lblGridTitle.Text = isEn ? "Tracked dossiers" : "Hồ sơ đang theo dõi";
            }
            else
            {
                lblGridTitle.Text = _currentSection switch
                {
                    WorkspaceSection.Decisions => isEn ? "Article decisions" : "Duyệt bài báo",
                    WorkspaceSection.Disputes => isEn ? "Review disputes" : "Hồ sơ phản biện bất đồng",
                    WorkspaceSection.ProductionDossiers => isEn ? "Production dossiers" : "Hồ sơ chế bản",
                    WorkspaceSection.IssueApproval => isEn ? "Issue approval and release" : "Hồ sơ phát hành số tạp chí",
                    _ => isEn ? "Tracked dossiers" : "Hồ sơ đang theo dõi"
                };
            }
            ArrangeCardHeader();
        }

        private void UpdateTypeFilterItems()
        {
            if (cboTypeFilter == null) return;
            if (_currentSection == WorkspaceSection.ProductionDossiers)
            {
                _specificTypeFilter = null;
                cboTypeFilter.Visible = false;
                return;
            }
            cboTypeFilter.Visible = true;
            bool isEn = LanguageService.CurrentLanguage == "en";
            string? selected = EditorialDossierGroups.Normalize(_specificTypeFilter);
            _updatingTypeFilter = true;
            cboTypeFilter.BeginUpdate();
            try
            {
                cboTypeFilter.Items.Clear();
                cboTypeFilter.AccessibleName = isEn ? "Work type" : "Loại công việc";
                cboTypeFilter.Items.Add(new FilterTypeItem(null, isEn ? "All dossiers" : "Tất cả hồ sơ"));
                var required = SectionFilter(_currentSection);
                var present = _allItems
                    .Where(x => EicDashboardService.MatchesRequestType(x.RequestTypeKey, required)
                        && EicDashboardService.MatchesRequestType(x.RequestTypeKey, _currentFilterKey))
                    .Select(x => EditorialDossierGroups.Key(x.RequestTypeKey)).ToHashSet(StringComparer.Ordinal);
                // A refresh must not silently broaden an active filter when its last
                // matching item disappears. Clearing it remains an explicit action.
                if (selected != null) present.Add(selected);
                foreach (string key in EditorialDossierGroups.Order.Where(present.Contains))
                    cboTypeFilter.Items.Add(new FilterTypeItem(key, EditorialDossierGroups.Caption(key, isEn)));
                foreach (string key in present.Where(k => !EditorialDossierGroups.Order.Contains(k)))
                    cboTypeFilter.Items.Add(new FilterTypeItem(key, EditorialDossierGroups.Caption(key, isEn)));
                _specificTypeFilter = selected;
                cboTypeFilter.SelectedIndex = 0;
                for (int i = 1; i < cboTypeFilter.Items.Count; i++)
                    if (cboTypeFilter.Items[i] is FilterTypeItem item && item.Key == selected)
                    { cboTypeFilter.SelectedIndex = i; break; }
            }
            finally
            {
                cboTypeFilter.EndUpdate();
                _updatingTypeFilter = false;
            }
        }

        private static string GetRequestTypeDisplayName(string requestTypeKey, bool isEn) => requestTypeKey switch
        {
            "Screening" => isEn ? "Approve initial screening" : "Phê duyệt sơ duyệt",
            "InitialReviewDecision" => isEn ? "Decide after peer review" : "Quyết định sau phản biện",
            "InitialReviewDispute" => isEn ? "Conflicting reviews" : "Phản biện bất đồng",
            "RevisionDecision" => isEn ? "Approve the revised article" : "Phê duyệt bản sửa đổi",
            "RereviewRoster" => isEn ? "Approve reviewers for re-review" : "Duyệt người phản biện lại",
            "SupplementalReview" => isEn ? "Approve additional reviewers" : "Duyệt thêm người phản biện",
            "WithdrawalDossier" => isEn ? "Approve a withdrawal request" : "Duyệt yêu cầu rút bài",
            "ConcernIntake" => isEn ? "Concern assessment" : "Thẩm tra phản ánh",
            "ConcernResolution" => isEn ? "Concern resolution" : "Xử lý phản ánh",
            "PublicationAmendment" => isEn ? "Correction / retraction" : "Đính chính / thu hồi",
            "PublishApproval" => isEn ? "Production dossier" : "Hồ sơ chế bản",
            "IssueRelease" => isEn ? "Issue release" : "Hồ sơ phát hành số",
            "Decision" => isEn ? "Post-review decision" : "Quyết định sau phản biện",
            "Dispute" => isEn ? "Review dispute" : "Phản biện bất đồng",
            _ => requestTypeKey
        };

        private void UpdateFilterPill()
        {
            if (_currentSection == WorkspaceSection.ProductionDossiers)
            {
                pnlFilterPill.Visible = false;
                ArrangeCardHeader();
                return;
            }
            bool isEn = LanguageService.CurrentLanguage == "en";
            bool hasFilter = (_currentSection == WorkspaceSection.EicOverview && _currentFilterKey != "ALL") || !string.IsNullOrEmpty(_specificTypeFilter) || !string.IsNullOrWhiteSpace(txtSearch.Text);

            if (!hasFilter)
            {
                pnlFilterPill.Visible = false;
                ArrangeCardHeader();
                return;
            }

            string name;
            if (!string.IsNullOrEmpty(_specificTypeFilter))
            {
                name = EditorialDossierGroups.Caption(EditorialDossierGroups.Normalize(_specificTypeFilter)!, isEn);
            }
            else
            {
                name = _currentFilterKey switch
                {
                    "Decision" => isEn ? "Proposals" : "Tờ trình",
                    "Dispute" => isEn ? "Disputes" : "Phản biện bất đồng",
                    "PublishApproval" => isEn ? "Production" : "Chế bản",
                    "IssueRelease" => isEn ? "Issues" : "Số báo",
                    _ => isEn ? "All" : "Tất cả"
                };
            }

            lblFilterBadge.Text = _currentFilterKey == "ALL" && string.IsNullOrEmpty(_specificTypeFilter) ? (isEn?"Search":"Tìm kiếm") : (isEn ? $"Filter: {name}" : $"Lọc: {name}");
            pnlFilterPill.Visible = true;
            ArrangeCardHeader();
        }

        private void ApplySearchAndFilter()
        {
            string keyword = txtSearch.Text.Trim().ToLowerInvariant();
            var required = SectionFilter(_currentSection);

            _filteredItems = _allItems.Where(item =>
            {
                bool matchCategory = QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesDossier(item.RequestTypeKey) && EicDashboardService.MatchesRequestType(item.RequestTypeKey, required)
                    && EicDashboardService.MatchesRequestType(item.RequestTypeKey, _currentFilterKey);
                if (!matchCategory) return false;

                if (!EditorialDossierGroups.Matches(item.RequestTypeKey, _specificTypeFilter))
                    return false;

                if (string.IsNullOrEmpty(keyword)) return true;

                return item.Code.ToLowerInvariant().Contains(keyword) ||
                       item.Title.ToLowerInvariant().Contains(keyword) ||
                       item.SubmitterDisplay.ToLowerInvariant().Contains(keyword) ||
                       item.DossierStatus.ToLowerInvariant().Contains(keyword) ||
                       item.RequestType.ToLowerInvariant().Contains(keyword) ||
                       GetRequestTypeDisplayName(item.RequestTypeKey, LanguageService.CurrentLanguage == "en").ToLowerInvariant().Contains(keyword);
            }).ToList();

            string? selectedKey = _restoreDossierKey ?? (dgvApprovals.CurrentRow is { Selected: true, Tag: EicApprovalItem selected } ? DossierIdentity(selected) : null);

            dgvApprovals.SuspendLayout();
            using var delta = new QL_TapChi_WinForms.UI.Components.GridDeltaUpdate(dgvApprovals, _deltaEicRows, r => r.Tag is EicApprovalItem item ? DossierIdentity(item) : null);

            bool isEn = LanguageService.CurrentLanguage == "en";

            foreach (var item in _filteredItems)
            {
                string displayRequestType = GetRequestTypeDisplayName(item.RequestTypeKey, isEn);

                string waitText = !item.WaitingDays.HasValue
                    ? "—"
                    : (isEn ? $"{item.WaitingDays.Value} days" : $"{item.WaitingDays.Value} ngày");

                string actionText = GetPendingActionText(item, isEn);

                string handlerRole = ResolveHandlerRole(item, isEn);

                int rowIdx = delta.Row(DossierIdentity(item), item,
                    item.Code,
                    item.Code + "\n" + item.Title,
                    displayRequestType,
                    item.SubmitterDisplay,
                    item.SubmitDateDisplay,
                    waitText,
                    handlerRole,
                    actionText
                );
                dgvApprovals.Rows[rowIdx].Tag = item;
                dgvApprovals.Rows[rowIdx].Cells["colDossierStatus"].ToolTipText = item.DossierStatus;
                dgvApprovals.Rows[rowIdx].Cells["colSubmitter"].ToolTipText = item.SubmitterDisplay + "\n" + item.SubmitDateDisplay + "\n" + waitText;
                                dgvApprovals.Rows[rowIdx].MinimumHeight = EditorialDialogLayout.Px(this, 72);
                dgvApprovals.Rows[rowIdx].DefaultCellStyle.BackColor = Color.White;
            }

            delta.Complete();
            DataGridViewRow? rowToSelect = null;
            if (selectedKey != null)
            {
                foreach (DataGridViewRow r in dgvApprovals.Rows)
                {
                    if (r.Tag is EicApprovalItem it && DossierIdentity(it) == selectedKey)
                    {
                        rowToSelect = r;
                        break;
                    }
                }
            }

            if (rowToSelect != null)
            {
                rowToSelect.Selected = true;
                dgvApprovals.CurrentCell = rowToSelect.Cells["colTitle"];
            }
            else
            {
                dgvApprovals.ClearSelection();
                dgvApprovals.CurrentCell = null;
            }

            dgvApprovals.ResumeLayout();

            lblTableCount.Text = isEn
                ? $"Showing {_filteredItems.Count} dossiers"
                : $"Hiển thị {_filteredItems.Count} hồ sơ";

            UpdateGreetingAndIndicator();
            UpdateFilterPill();
            UpdateOpenAction();
            AdjustApprovalsColumns();
        }

        private void DgvApprovals_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == colAction.Index)
            {
                ExecuteAction(e.RowIndex);
            }
        }

        private void ExecuteAction(int rowIndex)
        {
            if (rowIndex < 0 || rowIndex >= dgvApprovals.Rows.Count) return;
            if (dgvApprovals.Rows[rowIndex].Tag is not EicApprovalItem item) return;
            ExecuteActionForItem(item);
        }

        private bool CanUseLoadedDossiers => !IsDisposed && !_loading && _loadError == null
            && _dataRevision == JournalApiClient.CurrentDataRevision
            && WorkspaceService.CanOpen(_currentSection) && _sourceGeneration == JournalApiClient.CurrentSessionGeneration
            && _sourceUserId == AuthService.CurrentUser?.MaNguoiDung;

        private static string DossierIdentity(EicApprovalItem item)
        {
            Guid? packet = item.Tag switch
            {
                ConcernQueueItem row => row.CaseId,
                ConcernResolutionQueueItem row => row.CaseId,
                PublicationAmendmentQueueItem row => row.VersionId,
                WithdrawalQueueItem row => row.VersionId,
                InitialReviewDecisionQueueItem row => row.ProposalId,
                RevisionDecisionQueueItem row => row.ProposalId,
                RereviewAssignmentQueueItem row => row.PlanId,
                SupplementalReviewQueueItem row => row.PlanId,
                IssueReleaseQueueItem row => row.SubmissionId,
                _ => null
            };
            return $"{item.RequestTypeKey}:{item.IsIssue}:{item.Id}:{packet}";
        }

        private void ExecuteActionForItem(EicApprovalItem item)
        {
            if (!CanUseLoadedDossiers) return;
            var required = SectionFilter(_currentSection);
            if (!EicDashboardService.MatchesRequestType(item.RequestTypeKey, required)) return;

            switch (item.RequestTypeKey)
            {
                case "PublicationAmendment":
                    _ = OpenPublicationAmendmentDossierAsync(item.Id);
                    break;
                case "ConcernResolution":
                    _ = OpenConcernResolutionDossierAsync(item.Id);
                    break;
                case "ConcernIntake":
                    _ = OpenConcernDossierAsync(item.Id);
                    break;
                case "WithdrawalDossier":
                    _ = OpenWithdrawalDossierAsync(item.Id);
                    break;
                case "SupplementalReview":
                    _ = OpenSupplementalReviewDossierAsync(item.Id);
                    break;
                case "InitialReviewDecision":
                case "InitialReviewDispute":
                    _ = OpenInitialReviewDossierAsync(item.Id);
                    break;
                case "RereviewRoster":
                    _ = OpenRereviewAssignmentDossierAsync(item.Id);
                    break;
                case "Screening":
                    OpenScreeningDossier(item.Id);
                    break;
                case "RevisionDecision":
                    OpenRevisionDecisionDossier(item.Id);
                    break;
                case "Decision":
                    if (!item.IsEligible)
                    {
                        bool isEn = LanguageService.CurrentLanguage == "en";
                        var dr = MessageBox.Show(
                            isEn
                                ? $"MANUSCRIPT INELIGIBLE FOR EDITORIAL DECISION\n\n" +
                                  $"• Manuscript Code: {item.Code}\n" +
                                  $"• Title: {item.Title}\n" +
                                  $"• Reason: {item.IneligibleReason}\n\n" +
                                  $"Pursuant to Journal Regulations (Article 15) and double-blind peer review principles, a manuscript requires at least 2 completed evaluation forms from independent reviewers before an editorial decision can be made.\n\n" +
                                  $"Would you like to open the review details to inspect?"
                                : $"BÀI CHƯA ĐỦ ĐIỀU KIỆN ĐỂ QUYẾT ĐỊNH\n\n" +
                                  $"• Mã bản thảo: {item.Code}\n" +
                                  $"• Tiêu đề: {item.Title}\n" +
                                  $"• Lý do: {item.IneligibleReason}\n\n" +
                                  $"Cần ít nhất 2 phiếu đã nộp từ 2 người phản biện độc lập trước khi Tổng biên tập ra quyết định.\n\n" +
                                  $"Bạn muốn xem chi tiết phản biện?",
                            isEn ? "Insufficient Review Results · JST HUIT" : "Chưa đủ kết quả phản biện · JST HUIT",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning);

                        if (dr == DialogResult.Yes)
                        {
                            using var frmIneligible = new FrmChiTietBaiBao(item.Id, initialTabIndex: 1);
                            var dlgRes = frmIneligible.ShowDialog(FindForm());
                            if (frmIneligible.ParentRefreshRequired || dlgRes == DialogResult.OK) LoadData();
                        }
                        return;
                    }

                    using (var frm = new FrmChiTietBaiBao(item.Id, initialTabIndex: 0))
                    {
                        var dlgRes = frm.ShowDialog(FindForm());
                        if (frm.ParentRefreshRequired || dlgRes == DialogResult.OK) LoadData();
                    }
                    break;

                case "Dispute":
                    using (var frm = new FrmSoSanhPhanBienDialog(item.Id))
                    {
                        frm.ShowDialog(FindForm());
                        LoadData();
                    }
                    break;

                case "PublishApproval":
                    _ = OpenProofProductionDossierAsync(item.Id);
                    break;

                case "IssueRelease":
                    _ = OpenIssueReleaseDossierAsync(item.Id);
                    break;

                default:
                    if (!item.IsIssue)
                    {
                        using var frm = new FrmChiTietBaiBao(item.Id);
                        var dlgRes = frm.ShowDialog(FindForm());
                        if (frm.ParentRefreshRequired || dlgRes == DialogResult.OK) LoadData();
                    }
                    break;
            }
        }

        private void DgvApprovals_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                string colName = dgvApprovals.Columns[e.ColumnIndex].Name;

                if (colName == "colRequestType")
                {
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                    if (e.Graphics == null) return;

                    string text = e.Value?.ToString() ?? "";
                    Color textColor = UITheme.TextPrimary;
                    Color bgColor = Color.FromArgb(241, 245, 249);
                    Color borderColor = Color.FromArgb(226, 232, 240);

                    if (dgvApprovals.Rows[e.RowIndex].Tag is EicApprovalItem item && item.RequestTypeKey == "Dispute")
                    {
                        bgColor = Color.FromArgb(254, 242, 242);
                        borderColor = Color.FromArgb(254, 202, 202);
                    }

                    int badgeHeight = Math.Min(30, e.CellBounds.Height - 14);
                    int badgeY = e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2;
                    var badgeRect = new Rectangle(e.CellBounds.X + 4, badgeY, e.CellBounds.Width - 8, badgeHeight);

                    using (var path = UITheme.CreateRoundedRectangle(badgeRect, 4))
                    using (var bgBrush = new SolidBrush(bgColor))
                    using (var borderPen = new Pen(borderColor, 1))
                    {
                        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                        e.Graphics.FillPath(bgBrush, path);
                        e.Graphics.DrawPath(borderPen, path);
                    }

                    TextRenderer.DrawText(e.Graphics, text, UITheme.FontSmallBold, badgeRect, textColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                    e.Handled = true;
                }
                else if (colName == "colWaitTime")
                {
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                    if (e.Graphics == null) return;

                    string text = e.Value?.ToString() ?? "";
                    Color textColor = UITheme.TextPrimary;
                    Color bgColor = Color.FromArgb(241, 245, 249);
                    Color borderColor = Color.FromArgb(226, 232, 240);

                    var font = UITheme.FontSmallBold;
                    var s = e.Graphics.MeasureString(text, font);
                    int tagHeight = Math.Min(28, e.CellBounds.Height - 16);
                    int tagWidth = Math.Max(32, Math.Min(e.CellBounds.Width - 12, (int)s.Width + 20));
                    int tagX = e.CellBounds.X + (e.CellBounds.Width - tagWidth) / 2;
                    int tagY = e.CellBounds.Y + (e.CellBounds.Height - tagHeight) / 2;
                    var tagRect = new Rectangle(tagX, tagY, tagWidth, tagHeight);

                    using (var path = UITheme.CreateRoundedRectangle(tagRect, 3))
                    using (var bgBrush = new SolidBrush(bgColor))
                    using (var borderPen = new Pen(borderColor, 1))
                    {
                        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                        e.Graphics.FillPath(bgBrush, path);
                        e.Graphics.DrawPath(borderPen, path);
                    }

                    TextRenderer.DrawText(e.Graphics, text, font, tagRect, textColor,
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);

                    e.Handled = true;
                }
                else if (colName == "colDossierStatus")
                {
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                    if (e.Graphics == null) return;

                    bool isEn = LanguageService.CurrentLanguage == "en";
                    string text = ResolveHandlerRole(dgvApprovals.Rows[e.RowIndex].Tag as EicApprovalItem, isEn);
                    Color textColor = UITheme.TextPrimary;

                    var textRect = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + 4, e.CellBounds.Width - 16, e.CellBounds.Height - 8);
                    TextRenderer.DrawText(e.Graphics, text, UITheme.FontBody, textRect, textColor,
                        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                    e.Handled = true;
                }
                else if (colName == "colAction")
                {
                    e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                    if (e.Graphics == null) return;

                    string btnText = e.Value?.ToString() ?? (LanguageService.CurrentLanguage == "en" ? "View Dossier" : "Xem hồ sơ");
                    int textWidth = TextRenderer.MeasureText(e.Graphics, btnText, UITheme.FontBodyBold, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
                    int btnWidth = Math.Max(115, textWidth + 16);
                    btnWidth = Math.Min(btnWidth, Math.Max(90, e.CellBounds.Width - 8));
                    int btnHeight = 36;
                    int btnX = e.CellBounds.X + (e.CellBounds.Width - btnWidth) / 2;
                    int btnY = e.CellBounds.Y + (e.CellBounds.Height - btnHeight) / 2;
                    var btnRect = new Rectangle(btnX, btnY, btnWidth, btnHeight);

                    using (var path = UITheme.CreateRoundedRectangle(btnRect, 4))
                    using (var bgBrush = new SolidBrush(Color.FromArgb(243, 248, 253)))
                    using (var borderPen = new Pen(Color.FromArgb(29, 161, 242), 1))
                    {
                        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                        e.Graphics.FillPath(bgBrush, path);
                        e.Graphics.DrawPath(borderPen, path);
                    }

                    TextRenderer.DrawText(e.Graphics, btnText, UITheme.FontBodyBold, btnRect, Color.FromArgb(29, 161, 242),
                        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                    e.Handled = true;
                }
            }
        }

        private sealed class FilterTypeItem
        {
            public string? Key { get; }
            public string Label { get; }

            public FilterTypeItem(string? key, string label)
            {
                Key = key;
                Label = label;
            }

            public override string ToString() => Label;
        }
    }
}
