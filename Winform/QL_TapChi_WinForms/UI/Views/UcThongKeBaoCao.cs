using System.Globalization;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcThongKeBaoCao : UserControl
{
    public event Action<string>? OnNavigateRequested;

    private readonly JournalContextMenu _exportMenu = new();
    private readonly ToolStripMenuItem _exportMonthlyWork = new();
    private readonly ToolStripMenuItem _exportMonthlyReviewers = new();
    private readonly ToolStripSeparator _exportSeparator = new();
    private readonly ToolStripMenuItem _exportManuscripts = new();
    private readonly ToolStripMenuItem _exportReviewers = new();
    private readonly ToolStripMenuItem _exportDetails = new();
    private Font? _exportRegularFont, _exportBoldFont;

    private EditorialReportSnapshot? _snapshot;
    private EditorialReportSnapshot? _allTimeSnapshot;
    private EditorialMonthlyReportSnapshot? _monthlySnapshot;
    private NguoiDungService.SelfProfilePin? _pin;
    private CancellationTokenSource? _request;
    private bool _busy, _exporting, _errorIsExport;
    private string? _error, _savedName;
    private int _selectedYear;
    private int _selectedMonth;
    private bool _updatingFilter;
    private long _dataRevision = -1;

    private bool En => LanguageService.CurrentLanguage == "en";
    private string T(string vi, string en) => En ? en : vi;
    private bool Current => _dataRevision == JournalApiClient.CurrentDataRevision && _pin?.IsCurrent == true && EditorialReportService.Allowed;
    private bool MonthSnapshotValid => _monthlySnapshot != null && _monthlySnapshot.Year == _selectedYear && _monthlySnapshot.Month == _selectedMonth;

    public UcThongKeBaoCao()
    {
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;

        var vnNow = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
        _selectedYear = vnNow.Year;
        _selectedMonth = vnNow.Month;

        SuspendLayout();

        _exportMenu.Items.AddRange(new ToolStripItem[]
        {
            _exportMonthlyWork,
            _exportMonthlyReviewers,
            _exportSeparator,
            _exportManuscripts,
            _exportReviewers,
            _exportDetails
        });

        _exportMenu.Opening += (_, _) =>
        {
            bool allowed = !_busy && !_exporting && Current;
            bool hasMonthly = allowed && MonthSnapshotValid;
            bool hasAllTime = allowed && _allTimeSnapshot != null;

            _exportMonthlyWork.Enabled = hasMonthly;
            _exportMonthlyReviewers.Enabled = hasMonthly && _monthlySnapshot!.TopDeclinedReviewers.Count > 0;
            _exportManuscripts.Enabled = hasAllTime;
            _exportReviewers.Enabled = hasAllTime && _allTimeSnapshot!.ReviewerStatisticsAvailable && _allTimeSnapshot.TopDeclinedReviewers.Count > 0;
            _exportDetails.Enabled = hasAllTime && _allTimeSnapshot!.Articles.Count > 0;

            var boldFont = _exportBoldFont ??= new Font(_exportMenu.Font.FontFamily, _exportMenu.Font.Size, FontStyle.Bold);
            var regularFont = _exportRegularFont ??= new Font(_exportMenu.Font.FontFamily, _exportMenu.Font.Size, FontStyle.Regular);

            _exportMonthlyWork.Font = regularFont;
            _exportMonthlyReviewers.Font = regularFont;
            _exportManuscripts.Font = regularFont;
            _exportReviewers.Font = regularFont;
            _exportDetails.Font = regularFont;

            if (tabMain.SelectedTab == tabMonthly)
                _exportMonthlyWork.Font = boldFont;
            else if (tabMain.SelectedTab == tabManuscripts)
                _exportManuscripts.Font = boldFont;
            else if (tabMain.SelectedTab == tabReviewers)
            {
                if (chkReviewersAllTime.Checked)
                    _exportReviewers.Font = boldFont;
                else
                    _exportMonthlyReviewers.Font = boldFont;
            }
        };

        _exportMonthlyWork.Click += async (_, _) => await ExportMonthlyWorkAsync();
        _exportMonthlyReviewers.Click += async (_, _) => await ExportMonthlyReviewersAsync();
        _exportManuscripts.Click += async (_, _) => await ExportAllTimeAsync(ReportExportScope.Manuscripts);
        _exportReviewers.Click += async (_, _) => await ExportAllTimeAsync(ReportExportScope.Reviewers);
        _exportDetails.Click += async (_, _) => await ExportAllTimeAsync(ReportExportScope.Details);

        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);

        foreach (var card in new[] { cardReceived, cardInvitations, cardEvaluations, cardDecisions })
        {
            card.ShowAccentBar = false;
            card.AccentColor = Color.Transparent;
            card.ValueColor = Color.FromArgb(2, 132, 199);
            card.ValueFontSize = 32F;
            card.TitleFontSize = 13F;
            card.BoldTitle = false;
        }

        foreach (var button in new[] { btnExportArticles, btnExportSummary })
        {
            button.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            button.AutoSize = true;
            button.MinimumSize = new Size(160, 44);
            button.Padding = new Padding(16, 6, 16, 6);
            button.Margin = new Padding(0, 0, 8, 4);
            button.UseConfiguredColors = true;
        }

        LayoutFilterBar();

        foreach (var panel in new[] { pnlLeft, pnlRight, pnlMonthly, pnlReviewers })
        {
            panel.Dock = DockStyle.Fill;
            panel.Padding = new Padding(16);
            panel.Margin = Padding.Empty;
            panel.BackColor = Color.White;
        }

        foreach (var label in new[] { lblStatusTitle, lblCatTitle, lblReviewersTitle })
        {
            label.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label.Height = 48;
        }
        lblMonthlyTableTitle.Visible = false;
        lblMonthlyTableTitle.Height = 0;
        lblMonthlyScopeNote.Visible = false;
        lblMonthlyScopeNote.Height = 0;

        ConfigureGrid(dgvStatus);
        ConfigureGrid(dgvCategory);
        ConfigureGrid(dgvReviewers);
        ConfigureGrid(dgvMonthlyMetrics);

        colRank.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colRank.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colReviewerName.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        colReviewerName.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
        colReviewerDonVi.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        colReviewerDonVi.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
        colInvitations.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colInvitations.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colDeclined.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colDeclined.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colDeclineRate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colDeclineRate.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;

        colMetricWork.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        colMetricWork.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
        colMetricCount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colMetricCount.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colMetricUnit.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colMetricUnit.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        colMetricDefinition.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
        colMetricDefinition.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

        _reload.Click += async (_, _) => await ReloadAllAsync();
        btnPrevMonth.Click += async (_, _) => await ChangeMonthAsync(-1);
        btnNextMonth.Click += async (_, _) => await ChangeMonthAsync(1);
        btnCurrentMonth.Click += async (_, _) => await ResetToCurrentMonthAsync();
        cboMonth.SelectedIndexChanged += async (_, _) => await OnFilterDropdownChangedAsync();
        cboYear.SelectedIndexChanged += async (_, _) => await OnFilterDropdownChangedAsync();
        chkReviewersAllTime.CheckedChanged += async (_, _) => await OnReviewersAllTimeToggledAsync();
        tabMain.SelectedIndexChanged += (_, _) => OnTabChanged();

        btnExportArticles.Click += (_, _) =>
        {
            if (!_busy && !_exporting && Current && (MonthSnapshotValid || _allTimeSnapshot != null))
                _exportMenu.Show(btnExportArticles, new Point(0, btnExportArticles.Height));
        };

        dgvStatus.CellDoubleClick += (_, e) => OpenStatus(e.RowIndex);
        SizeChanged += (_, _) => FitTables();
        tabMonthly.ClientSizeChanged += (_, _) => FitTables();
        pnlMonthly.ClientSizeChanged += (_, _) => UpdateMonthlyGridHeight();
        dgvMonthlyMetrics.ColumnHeadersHeightChanged += (_, _) => UpdateMonthlyGridHeight();
        DpiChangedAfterParent += (_, _) => { LayoutFilterBar(); FitTables(); };
        VisibleChanged += (_, _) => { if (!Visible) _request?.Cancel(); };
        LanguageService.OnLanguageChanged += ApplyLanguage;
        AuthService.OnRoleModeChanged += SessionChanged;
        JournalApiClient.OnSessionExpired += SessionChanged;

        Disposed += (_, _) =>
        {
            _exportMenu.Dispose();
            _exportRegularFont?.Dispose();
            _exportBoldFont?.Dispose();
            btnExportSummary.Dispose();
            _request?.Cancel();
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            AuthService.OnRoleModeChanged -= SessionChanged;
            JournalApiClient.OnSessionExpired -= SessionChanged;
        };

        PopulateFilterDropdowns();
        ApplyLanguage();
        ResumeLayout(true);
        FitTables();
    }

    private void LayoutFilterBar()
    {
        float scale = DeviceDpi / 96f;
        int Px(int n) => (int)Math.Round(n * scale);

        int buttonH = Px(44);
        int buttonTopMargin = Px(2);

        var toolbarFont = new Font("Segoe UI", 13F, FontStyle.Bold);
        lblPeriod.Font = toolbarFont;
        btnCurrentMonth.Font = toolbarFont;
        _reload.Font = toolbarFont;
        btnPrevMonth.Font = toolbarFont;
        btnNextMonth.Font = toolbarFont;

        var comboFont = new Font("Segoe UI", 13F, FontStyle.Regular);
        cboMonth.Font = comboFont;
        cboYear.Font = comboFont;

        int inset = Math.Max(btnCurrentMonth.Padding.Left, Px(14));

        string[] currentMonthTexts = { "Tháng này", "This month", btnCurrentMonth.Text };
        int maxCurrentMonthTextW = 0;
        foreach (var t in currentMonthTexts)
        {
            var sz = TextRenderer.MeasureText(t, toolbarFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            if (sz.Width > maxCurrentMonthTextW) maxCurrentMonthTextW = sz.Width;
        }
        int currentMonthW = Math.Max(Px(156), maxCurrentMonthTextW + inset * 2 + Px(16));
        btnCurrentMonth.AutoSize = false;
        btnCurrentMonth.Size = new Size(currentMonthW, buttonH);
        btnCurrentMonth.MinimumSize = new Size(currentMonthW, buttonH);

        string[] reloadTexts = { "Làm mới", "Refresh", _reload.Text };
        int maxReloadTextW = 0;
        foreach (var t in reloadTexts)
        {
            var sz = TextRenderer.MeasureText(t, toolbarFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            if (sz.Width > maxReloadTextW) maxReloadTextW = sz.Width;
        }
        int reloadW = Math.Max(Px(136), maxReloadTextW + inset * 2 + Px(16));
        _reload.AutoSize = false;
        _reload.Size = new Size(reloadW, buttonH);
        _reload.MinimumSize = new Size(reloadW, buttonH);

        int navTextW = TextRenderer.MeasureText("▶", toolbarFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
        int navW = Math.Max(Px(46), navTextW + Px(28));
        foreach (var navBtn in new[] { btnPrevMonth, btnNextMonth })
        {
            navBtn.AutoSize = false;
            navBtn.Size = new Size(navW, buttonH);
            navBtn.MinimumSize = new Size(navW, buttonH);
        }

        ComboBoxFieldLayout.MatchHeight(cboMonth, buttonH);
        ComboBoxFieldLayout.MatchHeight(cboYear, buttonH);
        cboMonth.Width = Px(140);
        cboYear.Width = Px(110);

        btnPrevMonth.Margin = new Padding(0, buttonTopMargin, Px(6), buttonTopMargin);
        cboMonth.Margin = new Padding(0, buttonTopMargin, Px(6), buttonTopMargin);
        cboYear.Margin = new Padding(0, buttonTopMargin, Px(6), buttonTopMargin);
        btnNextMonth.Margin = new Padding(0, buttonTopMargin, Px(8), buttonTopMargin);
        btnCurrentMonth.Margin = new Padding(0, buttonTopMargin, Px(8), buttonTopMargin);
        _reload.Margin = new Padding(0, buttonTopMargin, Px(8), buttonTopMargin);

        lblPeriod.AutoSize = false;
        lblPeriod.Height = buttonH;
        lblPeriod.TextAlign = ContentAlignment.MiddleLeft;
        string curPeriodText = string.IsNullOrEmpty(lblPeriod.Text) ? "Kỳ báo cáo:" : lblPeriod.Text;
        int periodTextW = TextRenderer.MeasureText(curPeriodText, toolbarFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
        lblPeriod.Width = Math.Max(Px(110), periodTextW + Px(8));
        lblPeriod.Margin = new Padding(0, buttonTopMargin, Px(8), buttonTopMargin);
    }

    private static void ConfigureGrid(DataGridView grid)
    {
        grid.AllowUserToResizeColumns = true;
        QL_TapChi_WinForms.UI.Styles.ManualGridColumnSizing.Configure(grid);
        QL_TapChi_WinForms.UI.Styles.GridSortDefaults.Configure(grid);
        foreach (DataGridViewColumn column in grid.Columns)
        {
            column.Resizable = DataGridViewTriState.True;
            column.SortMode = DataGridViewColumnSortMode.Automatic;
        }
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.RowHeadersVisible = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.Font = new Font("Segoe UI", 13F);
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        grid.ColumnHeadersHeight = 60;
        grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
        grid.RowTemplate.MinimumHeight = 54;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;

        int Px(int n) => (int)Math.Round(n * grid.DeviceDpi / 96f);
        if (grid.Columns.Contains("colMetricWork"))
        {
            grid.Columns["colMetricWork"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colMetricWork"].FillWeight = 52F;
            grid.Columns["colMetricWork"].MinimumWidth = Px(320);
            grid.Columns["colMetricWork"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.Columns["colMetricWork"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        if (grid.Columns.Contains("colMetricCount"))
        {
            grid.Columns["colMetricCount"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colMetricCount"].FillWeight = 24F;
            grid.Columns["colMetricCount"].MinimumWidth = Px(140);
            grid.Columns["colMetricCount"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns["colMetricCount"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (grid.Columns.Contains("colMetricUnit"))
        {
            grid.Columns["colMetricUnit"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colMetricUnit"].FillWeight = 24F;
            grid.Columns["colMetricUnit"].MinimumWidth = Px(140);
            grid.Columns["colMetricUnit"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns["colMetricUnit"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (grid.Columns.Contains("colMetricDefinition"))
        {
            grid.Columns["colMetricDefinition"].Visible = false;
            grid.Columns["colMetricDefinition"].FillWeight = 48F;
            grid.Columns["colMetricDefinition"].MinimumWidth = Px(300);
        }

        if (grid.Columns.Contains("colRank"))
        {
            grid.Columns["colRank"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            grid.Columns["colRank"].Width = Px(75);
            grid.Columns["colRank"].MinimumWidth = Px(65);
            grid.Columns["colRank"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns["colRank"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (grid.Columns.Contains("colReviewerName"))
        {
            grid.Columns["colReviewerName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colReviewerName"].FillWeight = 28F;
            grid.Columns["colReviewerName"].MinimumWidth = Px(220);
            grid.Columns["colReviewerName"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.Columns["colReviewerName"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        if (grid.Columns.Contains("colReviewerDonVi"))
        {
            grid.Columns["colReviewerDonVi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colReviewerDonVi"].FillWeight = 34F;
            grid.Columns["colReviewerDonVi"].MinimumWidth = Px(240);
            grid.Columns["colReviewerDonVi"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.Columns["colReviewerDonVi"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;
        }
        if (grid.Columns.Contains("colInvitations"))
        {
            grid.Columns["colInvitations"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colInvitations"].FillWeight = 12F;
            grid.Columns["colInvitations"].MinimumWidth = Px(120);
            grid.Columns["colInvitations"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns["colInvitations"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (grid.Columns.Contains("colDeclined"))
        {
            grid.Columns["colDeclined"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colDeclined"].FillWeight = 13F;
            grid.Columns["colDeclined"].MinimumWidth = Px(120);
            grid.Columns["colDeclined"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns["colDeclined"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
        if (grid.Columns.Contains("colDeclineRate"))
        {
            grid.Columns["colDeclineRate"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns["colDeclineRate"].FillWeight = 13F;
            grid.Columns["colDeclineRate"].MinimumWidth = Px(120);
            grid.Columns["colDeclineRate"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns["colDeclineRate"].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }

        if (grid.Columns.Count == 2)
        {
            grid.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[0].FillWeight = 60F;
            grid.Columns[0].MinimumWidth = Px(240);
            grid.Columns[0].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            grid.Columns[0].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleLeft;

            grid.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            grid.Columns[1].FillWeight = 40F;
            grid.Columns[1].MinimumWidth = Px(150);
            grid.Columns[1].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            grid.Columns[1].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
        }
    }

    private void EnsureYearInPicker(int year)
    {
        string yStr = year.ToString(CultureInfo.InvariantCulture);
        if (!cboYear.Items.Contains(yStr))
        {
            int insertIdx = 0;
            for (int i = 0; i < cboYear.Items.Count; i++)
            {
                if (int.TryParse(cboYear.Items[i]?.ToString(), out int existingY) && existingY < year)
                    insertIdx = i + 1;
            }
            cboYear.Items.Insert(insertIdx, yStr);
        }
        cboYear.SelectedItem = yStr;
    }

    private void PopulateFilterDropdowns()
    {
        _updatingFilter = true;
        try
        {
            cboMonth.Items.Clear();
            for (int m = 1; m <= 12; m++)
            {
                cboMonth.Items.Add(En ? $"Month {m:D2}" : $"Tháng {m:D2}");
            }
            if (_selectedMonth is >= 1 and <= 12)
                cboMonth.SelectedIndex = _selectedMonth - 1;

            cboYear.Items.Clear();
            int currentY = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)).Year;
            int startYear = Math.Min(2018, _selectedYear);
            int endYear = Math.Max(currentY + 2, _selectedYear);
            for (int y = startYear; y <= endYear; y++)
            {
                cboYear.Items.Add(y.ToString(CultureInfo.InvariantCulture));
            }
            cboYear.SelectedItem = _selectedYear.ToString(CultureInfo.InvariantCulture);
            if (cboYear.SelectedIndex < 0 && cboYear.Items.Count > 0)
                cboYear.SelectedIndex = 0;
        }
        finally
        {
            _updatingFilter = false;
        }
    }

    private void FitTables()
    {
        if (IsDisposed) return;
        int Px(int n) => (int)Math.Round(n * DeviceDpi / 96f);
        pnlMonthly.Dock = DockStyle.Fill;
        bool stacked = ClientSize.Width < Px(940);

        _tables.SuspendLayout();
        _tables.ColumnCount = stacked ? 1 : 2;
        _tables.RowCount = stacked ? 2 : 1;
        _tables.ColumnStyles.Clear();
        _tables.RowStyles.Clear();
        _tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, stacked ? 100 : 50));
        if (!stacked) _tables.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        _tables.RowStyles.Add(new RowStyle(SizeType.Percent, stacked ? 50 : 100));
        if (stacked) _tables.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        _tables.SetCellPosition(pnlRight, stacked ? new TableLayoutPanelCellPosition(0, 1) : new TableLayoutPanelCellPosition(1, 0));
        pnlLeft.Margin = stacked ? new Padding(0, 0, 0, 8) : new Padding(0, 0, 8, 0);
        _tables.ResumeLayout(true);

        tblMonthlyCards.SuspendLayout();
        tblMonthlyCards.ColumnCount = stacked ? 2 : 4;
        tblMonthlyCards.RowCount = stacked ? 2 : 1;
        tblMonthlyCards.ColumnStyles.Clear();
        tblMonthlyCards.RowStyles.Clear();
        if (stacked)
        {
            tblMonthlyCards.Height = Px(280);
            tblMonthlyCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblMonthlyCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tblMonthlyCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblMonthlyCards.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tblMonthlyCards.SetCellPosition(cardReceived, new TableLayoutPanelCellPosition(0, 0));
            tblMonthlyCards.SetCellPosition(cardInvitations, new TableLayoutPanelCellPosition(1, 0));
            tblMonthlyCards.SetCellPosition(cardEvaluations, new TableLayoutPanelCellPosition(0, 1));
            tblMonthlyCards.SetCellPosition(cardDecisions, new TableLayoutPanelCellPosition(1, 1));
            cardReceived.Margin = new Padding(0, 0, 8, 8);
            cardInvitations.Margin = new Padding(0, 0, 0, 8);
            cardEvaluations.Margin = new Padding(0, 0, 8, 0);
            cardDecisions.Margin = Padding.Empty;
        }
        else
        {
            tblMonthlyCards.Height = Px(140);
            tblMonthlyCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMonthlyCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMonthlyCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMonthlyCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tblMonthlyCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tblMonthlyCards.SetCellPosition(cardReceived, new TableLayoutPanelCellPosition(0, 0));
            tblMonthlyCards.SetCellPosition(cardInvitations, new TableLayoutPanelCellPosition(1, 0));
            tblMonthlyCards.SetCellPosition(cardEvaluations, new TableLayoutPanelCellPosition(2, 0));
            tblMonthlyCards.SetCellPosition(cardDecisions, new TableLayoutPanelCellPosition(3, 0));
            cardReceived.Margin = new Padding(0, 0, 8, 0);
            cardInvitations.Margin = new Padding(0, 0, 8, 0);
            cardEvaluations.Margin = new Padding(0, 0, 8, 0);
            cardDecisions.Margin = Padding.Empty;
        }
        tblMonthlyCards.ResumeLayout(true);
        UpdateMonthlyGridHeight();
    }

    private void UpdateMonthlyGridHeight()
    {
        if (IsDisposed || pnlMonthly.ClientSize.Height <= 0) return;
        int Px(int n) => (int)Math.Round(n * DeviceDpi / 96f);
        int rowsH = dgvMonthlyMetrics.Rows.GetRowsHeight(DataGridViewElementStates.Visible);
        int desiredHeight = rowsH + dgvMonthlyMetrics.ColumnHeadersHeight + Px(2);
        int available = Math.Max(Px(32), pnlMonthly.ClientSize.Height - pnlMonthly.Padding.Vertical
            - tblMonthlyCards.Height - pnlMonthlyTable.Padding.Vertical);
        // Fit all rows at presentation size; retain native scrolling on shorter windows.
        int target = Math.Min(desiredHeight, available);
        if (dgvMonthlyMetrics.Height != target) dgvMonthlyMetrics.Height = target;
        int panelHeight = target + pnlMonthlyTable.Padding.Vertical;
        if (pnlMonthlyTable.Height != panelHeight) pnlMonthlyTable.Height = panelHeight;
    }

    public void EnsureLoaded()
    {
        if (!_busy && (_monthlySnapshot == null || _allTimeSnapshot == null || !Current))
            LoadData();
    }

    public async void LoadData() => await ReloadAllAsync();

    internal async Task ReloadAsync() => await ReloadAllAsync();

    internal async Task ReloadAllAsync()
    {
        await ReloadDataAsync(loadMonthly: true, loadAllTime: true);
    }

    internal async Task ReloadMonthAsync()
    {
        await ReloadDataAsync(loadMonthly: true, loadAllTime: false);
    }

    private void MarshalToUi(Action action)
    {
        if (IsDisposed) return;
        if (InvokeRequired)
        {
            if (IsHandleCreated) BeginInvoke(action);
            return;
        }
        action();
    }

    private static string VietnamTimestamp(DateTimeOffset at) =>
        at.ToOffset(TimeSpan.FromHours(7)).ToString("dd/MM/yyyy HH:mm:ss", CultureInfo.InvariantCulture);

    private async Task ReloadDataAsync(bool loadMonthly, bool loadAllTime)
    {
        if (_exporting || IsDisposed) return;

        _request?.Cancel();
        var request = new CancellationTokenSource();
        _request = request;

        var pin = new NguoiDungService.SelfProfilePin();
        _pin = pin;

        long currentDataRev = JournalApiClient.CurrentDataRevision;
        if (_dataRevision != currentDataRev)
        {
            _allTimeSnapshot = null;
            _snapshot = null;
            loadAllTime = true;
            _dataRevision = currentDataRev;
        }
        if (loadAllTime)
        {
            _allTimeSnapshot = null;
            _snapshot = null;
        }

        int year = _selectedYear, month = _selectedMonth;

        if (loadMonthly)
        {
            _monthlySnapshot = null;
            ClearMonthlyDisplay();
        }

        _busy = true;
        _error = null;
        ApplyLanguage();

        EditorialMonthlyReportSnapshot? monthlyResult = null;
        EditorialReportSnapshot? allTimeResult = null;
        string? failureError = null;
        bool cancelled = false;

        try
        {
            Task<EditorialMonthlyReportSnapshot>? monthlyTask = loadMonthly
                ? EditorialReportService.ReadMonthAsync(pin, year, month, request.Token)
                : null;

            Task<EditorialReportSnapshot>? allTimeTask = (loadAllTime || _allTimeSnapshot == null)
                ? EditorialReportService.ReadAsync(pin, request.Token)
                : null;

            if (monthlyTask != null && allTimeTask != null)
            {
                await Task.WhenAll(monthlyTask, allTimeTask);
            }
            else if (monthlyTask != null)
            {
                await monthlyTask;
            }
            else if (allTimeTask != null)
            {
                await allTimeTask;
            }

            if (monthlyTask != null)
                monthlyResult = await monthlyTask;
            if (allTimeTask != null)
                allTimeResult = await allTimeTask;
        }
        catch (OperationCanceledException) when (request.IsCancellationRequested)
        {
            cancelled = true;
        }
        catch (Exception ex) when (ex is InvalidOperationException or System.Text.Json.JsonException or HttpRequestException)
        {
            failureError = ex.Message;
        }
        finally
        {
            MarshalToUi(() =>
            {
                try
                {
                    if (IsDisposed) return;

                    // If a newer request has already superseded this one, do not touch newer request state!
                    if (request != _request) return;

                    _request = null;
                    _busy = false;

                    if (cancelled)
                    {
                        ApplyLanguage();
                        return;
                    }

                    if (!pin.IsCurrent || !EditorialReportService.Allowed || _dataRevision != JournalApiClient.CurrentDataRevision)
                    {
                        ClearData();
                        _error = T("Thông tin đăng nhập đã thay đổi. Vui lòng mở lại báo cáo.",
                            "Your session has changed. Please reload reports.");
                        ApplyLanguage();
                        return;
                    }

                    if (failureError != null)
                    {
                        _error = failureError;
                        if (loadMonthly)
                        {
                            _monthlySnapshot = null;
                            ClearMonthlyDisplay();
                        }
                    }
                    else
                    {
                        if (monthlyResult != null && monthlyResult.Year == _selectedYear && monthlyResult.Month == _selectedMonth)
                        {
                            _monthlySnapshot = monthlyResult;
                        }
                        if (allTimeResult != null)
                        {
                            _allTimeSnapshot = allTimeResult;
                            _snapshot = allTimeResult;
                        }
                    }

                    ApplyLanguage();
                }
                finally
                {
                    request.Dispose();
                }
            });
        }
    }

    private async Task ChangeMonthAsync(int delta)
    {
        if (_busy || _exporting) return;
        int newMonth = _selectedMonth + delta;
        int newYear = _selectedYear;
        if (newMonth < 1)
        {
            newMonth = 12;
            newYear--;
        }
        else if (newMonth > 12)
        {
            newMonth = 1;
            newYear++;
        }

        int currentY = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7)).Year;
        if (newYear < 2018)
        {
            newYear = 2018;
            newMonth = 1;
            if (_selectedYear == 2018 && _selectedMonth == 1) return;
        }
        else if (newYear > currentY + 2)
        {
            newYear = currentY + 2;
            newMonth = 12;
            if (_selectedYear == newYear && _selectedMonth == 12) return;
        }

        _selectedYear = newYear;
        _selectedMonth = newMonth;
        PopulateFilterDropdowns();
        EnsureYearInPicker(_selectedYear);
        await ReloadMonthAsync();
    }

    private async Task ResetToCurrentMonthAsync()
    {
        if (_busy || _exporting) return;
        var vnNow = DateTimeOffset.UtcNow.ToOffset(TimeSpan.FromHours(7));
        if (_selectedYear == vnNow.Year && _selectedMonth == vnNow.Month) return;
        _selectedYear = vnNow.Year;
        _selectedMonth = vnNow.Month;
        PopulateFilterDropdowns();
        EnsureYearInPicker(_selectedYear);
        await ReloadMonthAsync();
    }

    private async Task OnFilterDropdownChangedAsync()
    {
        if (_updatingFilter || _busy || _exporting) return;
        bool changed = false;
        if (cboMonth.SelectedIndex >= 0 && _selectedMonth != cboMonth.SelectedIndex + 1)
        {
            _selectedMonth = cboMonth.SelectedIndex + 1;
            changed = true;
        }
        if (cboYear.SelectedItem is string yStr && int.TryParse(yStr, out int y) && _selectedYear != y)
        {
            _selectedYear = y;
            changed = true;
        }

        if (changed)
            await ReloadMonthAsync();
    }

    private async Task OnReviewersAllTimeToggledAsync()
    {
        if (chkReviewersAllTime.Checked && _allTimeSnapshot == null && !_busy)
        {
            await ReloadDataAsync(loadMonthly: false, loadAllTime: true);
        }
        else
        {
            ApplyLanguage();
        }
    }

    private void OnTabChanged()
    {
        ApplyLanguage();
    }

    private void ClearMonthlyDisplay()
    {
        dgvMonthlyMetrics.Rows.Clear();
        cardReceived.Value = "—";
        cardInvitations.Value = "—";
        cardEvaluations.Value = "—";
        cardDecisions.Value = "—";
    }

    private void ClearData()
    {
        _snapshot = null;
        _allTimeSnapshot = null;
        _monthlySnapshot = null;
        _error = null;
        _savedName = null;
        _errorIsExport = false;
        dgvStatus.Rows.Clear();
        dgvCategory.Rows.Clear();
        dgvReviewers.Rows.Clear();
        ClearMonthlyDisplay();
    }

    private void SessionChanged()
    {
        MarshalToUi(() =>
        {
            _request?.Cancel();
            ClearData();
            _error = T("Thông tin đăng nhập đã thay đổi. Vui lòng mở lại báo cáo.",
                "Your session has changed. Please reload reports.");
            ApplyLanguage();
        });
    }

    private void ApplyLanguage()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { if (IsHandleCreated) BeginInvoke((Action)ApplyLanguage); return; }

        if ((_monthlySnapshot != null || _allTimeSnapshot != null) && !Current)
            ClearData();

        LayoutFilterBar();
        lblTitle.Text = T("Thống kê và báo cáo", "Statistics and reports");
        btnExportArticles.Text = T("Xuất báo cáo ▾", "Export report ▾");
        _reload.Text = T("Làm mới", "Refresh");
        btnCurrentMonth.Text = T("Tháng này", "This month");
        bool usesMonthlyPeriod = tabMain.SelectedTab == tabMonthly
            || (tabMain.SelectedTab == tabReviewers && !chkReviewersAllTime.Checked);
        lblPeriod.Text = usesMonthlyPeriod ? T("Kỳ báo cáo:", "Reporting period:")
            : T("Phạm vi: Toàn thời gian", "Scope: All time");
        var periodSz = TextRenderer.MeasureText(lblPeriod.Text, lblPeriod.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        lblPeriod.Width = Math.Max((int)Math.Round(110 * DeviceDpi / 96f), periodSz.Width + (int)Math.Round(8 * DeviceDpi / 96f));
        foreach (Control periodControl in new Control[] { btnPrevMonth, cboMonth, cboYear, btnNextMonth, btnCurrentMonth })
            periodControl.Visible = usesMonthlyPeriod;

        _exportMonthlyWork.Text = T("Thống kê công việc điều hành tháng", "Monthly editorial work statistics");
        _exportMonthlyReviewers.Text = T("Thống kê từ chối phản biện trong tháng", "Monthly reviewer declines");
        _exportManuscripts.Text = T("Thống kê tổng hợp bản thảo (Lũy kế)", "Manuscript summary (Cumulative)");
        _exportReviewers.Text = T("Thống kê từ chối phản biện toàn thời gian", "All-time reviewer declines");
        _exportDetails.Text = T("Danh sách chi tiết bài báo toàn tạp chí", "Detailed manuscript list");

        tabMonthly.Text = T("Theo tháng", "Monthly");
        tabManuscripts.Text = T("Tổng hợp", "Summary");
        tabReviewers.Text = T("Phản biện", "Reviewers");

        lblMonthlyTableTitle.Text = T("Công việc ghi nhận trong tháng", "Editorial work recorded in month");
        lblMonthlyTableTitle.Visible = false;
        lblMonthlyTableTitle.Height = 0;
        lblMonthlyScopeNote.Visible = false;
        lblMonthlyScopeNote.Height = 0;

        colMetricWork.HeaderText = T("Công việc ghi nhận", "Recorded work");
        colMetricCount.HeaderText = T("Số lượng", "Count");
        colMetricUnit.HeaderText = T("Đơn vị", "Unit");
        colMetricDefinition.HeaderText = T("Cách tính & Định nghĩa", "Calculation & Definition");
        colMetricDefinition.Visible = false;

        foreach (var card in new[] { cardReceived, cardInvitations, cardEvaluations, cardDecisions })
        {
            card.ShowAccentBar = false;
            card.AccentColor = Color.Transparent;
            card.ValueColor = Color.FromArgb(2, 132, 199);
            card.ValueFontSize = 32F;
            card.TitleFontSize = 13F;
            card.BoldTitle = false;
            card.Subtext = string.Empty;
        }

        cardReceived.Title = T("Tiếp nhận bản thảo", "New manuscripts");
        cardInvitations.Title = T("Lời mời phản biện", "Invitations");
        cardEvaluations.Title = T("Kết quả phản biện", "Review reports");
        cardDecisions.Title = T("Quyết định tòa soạn", "Editorial decisions");

        colRank.HeaderText = T("STT", "#");
        colReviewerName.HeaderText = T("Người phản biện", "Reviewer");
        colReviewerDonVi.HeaderText = T("Đơn vị", "Affiliation");
        colInvitations.HeaderText = T("Số lần mời", "Invitations");
        colDeclined.HeaderText = T("Số lần từ chối", "Declined");
        colDeclineRate.HeaderText = T("Tỉ lệ từ chối", "Decline rate");
        chkReviewersAllTime.Text = T("Xem toàn thời gian (lũy kế)", "View all-time (cumulative)");

        lblStatusTitle.Text = T("Bài báo theo trạng thái", "Manuscripts by status");
        lblCatTitle.Text = T("Bài báo theo chuyên ngành", "Manuscripts by research field");
        dgvStatus.Columns[0].HeaderText = T("Trạng thái", "Status");
        dgvCategory.Columns[0].HeaderText = T("Chuyên ngành", "Research field");
        dgvStatus.Columns[1].HeaderText = dgvCategory.Columns[1].HeaderText = T("Số bài", "Articles");

        dgvMonthlyMetrics.Rows.Clear();
        if (MonthSnapshotValid)
        {
            foreach (var m in _monthlySnapshot!.Metrics)
            {
                string workName = EditorialReportExport.MonthlyMetricName(m, En);
                string unit = EditorialReportExport.MonthlyMetricUnit(m, En);
                string def = EditorialReportExport.MonthlyMetricDefinition(m, En);
                int r = dgvMonthlyMetrics.Rows.Add(workName, m.Count, unit, def);
                dgvMonthlyMetrics.Rows[r].Tag = m.Key;

                if (m.Key == "received") cardReceived.Value = m.Count.ToString(CultureInfo.InvariantCulture);
                else if (m.Key == "invitations") cardInvitations.Value = m.Count.ToString(CultureInfo.InvariantCulture);
                else if (m.Key == "evaluations") cardEvaluations.Value = m.Count.ToString(CultureInfo.InvariantCulture);
                else if (m.Key == "decisions") cardDecisions.Value = m.Count.ToString(CultureInfo.InvariantCulture);
            }
        }
        else
        {
            ClearMonthlyDisplay();
        }
        dgvMonthlyMetrics.ClearSelection();
        dgvMonthlyMetrics.CurrentCell = null;
        UpdateMonthlyGridHeight();

        dgvStatus.Rows.Clear();
        dgvCategory.Rows.Clear();
        if (_allTimeSnapshot != null)
        {
            foreach (var row in _allTimeSnapshot.Statuses)
            {
                int i = dgvStatus.Rows.Add(LanguageService.TranslateStatus(row.Name), row.Count);
                dgvStatus.Rows[i].Tag = row.Name;
            }
            foreach (var row in _allTimeSnapshot.Categories)
            {
                dgvCategory.Rows.Add(row.Name == "Chưa ghi nhận chuyên ngành"
                    ? T(row.Name, "Research field not recorded")
                    : LanguageService.TranslateField(row.Name), row.Count);
            }
        }
        dgvStatus.ClearSelection();
        dgvStatus.CurrentCell = null;
        dgvCategory.ClearSelection();
        dgvCategory.CurrentCell = null;

        dgvReviewers.Rows.Clear();
        bool showAllTime = chkReviewersAllTime.Checked;
        if (showAllTime)
        {
            lblReviewersTitle.Text = T(
                "Top 30 người phản biện từ chối lời mời nhiều nhất — Toàn thời gian",
                "Top 30 reviewers declining invitations — All time");
            lblReviewersScopeNote.Visible = false;

            if (_allTimeSnapshot != null && _allTimeSnapshot.ReviewerStatisticsAvailable)
            {
                int rank = 1;
                foreach (var r in _allTimeSnapshot.TopDeclinedReviewers)
                {
                    string inst = string.IsNullOrWhiteSpace(r.Institution) ? T("Chưa cập nhật", "Not updated") : r.Institution;
                    int i = dgvReviewers.Rows.Add(rank++, r.Name, inst, r.TotalInvitations, r.DeclinedCount, $"{r.DeclineRate:0.#}%");
                    dgvReviewers.Rows[i].Tag = r.ReviewerId;
                }
            }
        }
        else
        {
            string periodStr = MonthSnapshotValid
                ? _monthlySnapshot!.PeriodLabel(En)
                : (En ? $"Month {_selectedMonth:D2}/{_selectedYear}" : $"Tháng {_selectedMonth:D2}/{_selectedYear}");

            lblReviewersTitle.Text = T(
                $"Top 30 người phản biện từ chối lời mời nhiều nhất — {periodStr}",
                $"Top 30 reviewers declining invitations — {periodStr}");
            lblReviewersScopeNote.Visible = false;

            if (MonthSnapshotValid)
            {
                int rank = 1;
                foreach (var r in _monthlySnapshot!.TopDeclinedReviewers)
                {
                    string inst = string.IsNullOrWhiteSpace(r.Institution) ? T("Chưa cập nhật", "Not updated") : r.Institution;
                    int i = dgvReviewers.Rows.Add(rank++, r.Name, inst, r.TotalInvitations, r.DeclinedCount, $"{r.DeclineRate:0.#}%");
                    dgvReviewers.Rows[i].Tag = r.ReviewerId;
                }
            }
        }
        dgvReviewers.ClearSelection();
        dgvReviewers.CurrentCell = null;

        if (_busy)
        {
            _notice.ForeColor = Color.FromArgb(55, 65, 81);
            _notice.Text = T("Đang tải báo cáo…", "Loading reports…");
            _notice.Visible = true;
        }
        else if (_error != null)
        {
            _notice.ForeColor = Color.FromArgb(153, 27, 27);
            _notice.Text = _errorIsExport
                ? T("Chưa lưu được file. Kiểm tra tên file, quyền ghi và thử lại.", "File was not saved. Check its name and folder permissions, then retry.")
                : En ? "Reports could not be loaded. Reload, or reopen this page if your session has changed." : _error;
            _notice.Visible = true;
        }
        else if (_exporting)
        {
            _notice.ForeColor = Color.FromArgb(55, 65, 81);
            _notice.Text = T("Đang xuất báo cáo…", "Exporting report…");
            _notice.Visible = true;
        }
        else if (_savedName != null)
        {
            _notice.ForeColor = Color.FromArgb(55, 65, 81);
            _notice.Text = T("Đã lưu: ", "Saved: ") + _savedName;
            _notice.Visible = true;
        }
        else if (tabMain.SelectedTab == tabReviewers && showAllTime && _allTimeSnapshot != null && !_allTimeSnapshot.ReviewerStatisticsAvailable)
        {
            _notice.ForeColor = Color.FromArgb(153, 27, 27);
            _notice.Text = T("Chưa tải được dữ liệu thống kê phản biện toàn thời gian. Vui lòng làm mới.",
                "All-time reviewer statistics could not be loaded. Please reload.");
            _notice.Visible = true;
        }
        else if ((tabMain.SelectedTab == tabMonthly || (tabMain.SelectedTab == tabReviewers && !showAllTime)) && !MonthSnapshotValid)
        {
            _notice.ForeColor = Color.FromArgb(55, 65, 81);
            _notice.Text = T("Chưa có dữ liệu báo cáo tháng.", "No monthly report data.");
            _notice.Visible = true;
        }
        else if ((tabMain.SelectedTab == tabManuscripts || (tabMain.SelectedTab == tabReviewers && showAllTime)) && _allTimeSnapshot == null)
        {
            _notice.ForeColor = Color.FromArgb(55, 65, 81);
            _notice.Text = T("Chưa có dữ liệu báo cáo tổng hợp.", "No summary report data.");
            _notice.Visible = true;
        }
        else
        {
            _notice.Text = string.Empty;
            _notice.Visible = false;
        }

        foreach (var button in new[] { btnExportArticles, btnExportSummary, _reload, btnPrevMonth, btnNextMonth, btnCurrentMonth })
        {
            button.Enabled = !_busy && !_exporting && EditorialReportService.Allowed &&
                (button == _reload || button == btnPrevMonth || button == btnNextMonth || button == btnCurrentMonth ||
                 ((MonthSnapshotValid || _allTimeSnapshot != null) && Current));
            button.NormalColor = button.Enabled ? Color.FromArgb(2, 132, 199) : Color.FromArgb(226, 232, 240);
            button.HoverColor = Color.FromArgb(3, 105, 161);
            button.PressedColor = Color.FromArgb(7, 89, 133);
            button.ForeColor = button.Enabled ? Color.White : Color.FromArgb(100, 116, 139);
        }

        cboMonth.Enabled = !_busy && !_exporting;
        cboYear.Enabled = !_busy && !_exporting;
        chkReviewersAllTime.Enabled = !_busy && !_exporting;
        UpdateMonthlyGridHeight();
    }

    private async Task ExportMonthlyWorkAsync()
    {
        if (_busy || _exporting || !MonthSnapshotValid || !Current) return;
        var data = _monthlySnapshot!;
        var pin = _pin!;
        bool en = En;
        var table = EditorialReportExport.CreateMonthlyTable(data, en);
        string fileName = $"Thong_ke_dieu_hanh_Thang_{data.Month:D2}_{data.Year}_{data.LoadedAt:yyyyMMdd_HHmmss}";
        await RunExportAsync(table, fileName, data.LoadedAt, data.Metrics.Count, en, pin);
    }

    private async Task ExportMonthlyReviewersAsync()
    {
        if (_busy || _exporting || !MonthSnapshotValid || !Current) return;
        var data = _monthlySnapshot!;
        var pin = _pin!;
        bool en = En;
        var table = EditorialReportExport.CreateMonthlyReviewersTable(data, en);
        string fileName = $"Thong_ke_tu_choi_phan_bien_Thang_{data.Month:D2}_{data.Year}_{data.LoadedAt:yyyyMMdd_HHmmss}";
        await RunExportAsync(table, fileName, data.LoadedAt, data.TopDeclinedReviewers.Count, en, pin);
    }

    private async Task ExportAllTimeAsync(ReportExportScope scope)
    {
        if (_busy || _exporting || _allTimeSnapshot == null || !Current) return;
        var data = _allTimeSnapshot;
        var pin = _pin!;
        bool en = En;
        if (scope == ReportExportScope.Reviewers && !data.ReviewerStatisticsAvailable) return;
        var table = EditorialReportExport.CreateTable(data, scope, en);
        string baseName = scope switch
        {
            ReportExportScope.Reviewers => "Thong_ke_phan_bien_",
            ReportExportScope.Manuscripts => "Thong_ke_ban_thao_",
            _ => "Danh_sach_bai_bao_"
        };
        string fileName = baseName + data.LoadedAt.ToString("yyyyMMdd_HHmmss");
        await RunExportAsync(table, fileName, data.LoadedAt, data.Articles.Count, en, pin);
    }

    private async Task RunExportAsync(EditorialReportExport.Table table, string defaultFileName, DateTimeOffset loadedAt, int total, bool en, NguoiDungService.SelfProfilePin pin)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx|CSV UTF-8 (*.csv)|*.csv|PDF (*.pdf)|*.pdf",
            FilterIndex = 1,
            DefaultExt = "xlsx",
            AddExtension = true,
            FileName = defaultFileName,
            Title = T("Lưu báo cáo", "Save report")
        };

        if (dialog.ShowDialog(FindForm()) != DialogResult.OK || IsDisposed || !Current || !ReferenceEquals(pin, _pin)) return;

        _exporting = true;
        _savedName = null;
        _error = null;
        _errorIsExport = false;
        ApplyLanguage();

        try
        {
            await Task.Run(() => EditorialReportExport.Write(dialog.FileName, table, loadedAt, total, en,
                () => !IsDisposed && Current && ReferenceEquals(pin, _pin)));
            if (!IsDisposed && Current && ReferenceEquals(pin, _pin))
                _savedName = Path.GetFileName(dialog.FileName);
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException or ArgumentException or System.Runtime.InteropServices.ExternalException)
        {
            if (!IsDisposed && pin.IsCurrent)
            {
                _errorIsExport = true;
                _error = "Export failed";
            }
        }
        finally
        {
            _exporting = false;
            MarshalToUi(ApplyLanguage);
        }
    }

    private void OpenStatus(int index)
    {
        if (_busy || _exporting || !Current || index < 0 || dgvStatus.Rows[index].Tag is not string status) return;
        string? route = status switch
        {
            "Đã xuất bản" => "Published",
            "Chờ quyết định" when AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief => "Decisions",
            "Chờ phản biện" or "Đang phản biện" when AuthService.CurrentWorkRole == JournalWorkRole.Editor => "PeerReview",
            "Chờ sơ duyệt" or "Đang sơ duyệt" or "Chờ sửa hình thức" when AuthService.CurrentWorkRole == JournalWorkRole.Editor => "Intake",
            _ => null
        };
        if (route != null && Enum.TryParse<WorkspaceSection>(route, out var section) && WorkspaceService.CanOpen(section))
            OnNavigateRequested?.Invoke(route + ":" + status);
    }
}
