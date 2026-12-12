using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcDashboard
{
    private string? _selectedStatusFilter;
    private int? _selectedWorkFilter;
    private bool _overviewFiltersExpanded;
    private bool HasOverviewFilters => _overviewFiltersExpanded || _selectedSectionFilter != null
        || _selectedStatusFilter != null || _selectedWorkFilter != null || !string.IsNullOrWhiteSpace(txtSearch.Text);
    private Button _overviewFilterButton = null!;
    private Panel _overviewSearchFrame = null!;
    private readonly ContextMenuStrip _overviewFilterMenu = new QL_TapChi_WinForms.UI.Components.JournalContextMenu() { Name = "mnuOverviewFilters" };

    private void ConfigureOverviewFilters()
    {
        _overviewFilterButton = btnOverviewFilters;
        _overviewSearchFrame = pnlOverviewSearch;
        _overviewFilterButton.Font = UITheme.FontBody;
        _overviewFilterButton.BackColor = Color.White;
        _overviewFilterButton.ForeColor = UITheme.TextPrimary;
        _overviewFilterButton.FlatAppearance.BorderColor = UITheme.BorderColor;
        _overviewFilterButton.Click += (_, _) =>
        {
            if (HasOverviewFilters)
            {
                ResetOverviewFilters();
                return;
            }
            _overviewFiltersExpanded = true;
            UpdateFilterPillAndCount();
            PopulateOverviewFilterMenu();
            _overviewFilterMenu.Show(_overviewFilterButton, new Point(0, _overviewFilterButton.Height));
        };
        _overviewFilterMenu.Closed += (_, _) =>
        {
            _overviewFiltersExpanded = false;
            UpdateFilterPillAndCount();
        };
        _overviewSearchFrame.Paint += (_, e) =>
        {
            using var pen = new Pen(UITheme.BorderColor);
            e.Graphics.DrawRectangle(pen, 0, 0, Math.Max(0, _overviewSearchFrame.Width - 1), Math.Max(0, _overviewSearchFrame.Height - 1));
        };
        if (txtSearch.Parent != _overviewSearchFrame) txtSearch.Parent = _overviewSearchFrame;
        txtSearch.BorderStyle = BorderStyle.None;
        if (!pnlCardHeader.Controls.Contains(_overviewSearchFrame)) pnlCardHeader.Controls.Add(_overviewSearchFrame);
        if (!pnlCardHeader.Controls.Contains(_overviewFilterButton)) pnlCardHeader.Controls.Add(_overviewFilterButton);
        Disposed += (_, _) => _overviewFilterMenu.Dispose();
    }

    private void ResetOverviewFilters()
    {
        _overviewFilterMenu.Close();
        _overviewFiltersExpanded = false;
        _selectedSectionFilter = null;
        _selectedStatusFilter = null;
        _selectedWorkFilter = null;
        txtSearch.Clear();
        UpdateCardSelectionVisuals();
        ApplyTableFilterAndRender();
    }

    private void PopulateOverviewFilterMenu()
    {
        _overviewFilterMenu.Items.Clear();
        _overviewFilterMenu.Font = UITheme.FontBody;
        bool en = LanguageService.CurrentLanguage == "en";

        // 1. Tất cả bản thảo (All manuscripts - resets active filters)
        bool hasFilter = _selectedStatusFilter != null || _selectedWorkFilter != null;
        var itemAll = new ToolStripMenuItem(en ? "All manuscripts" : "Tất cả bản thảo")
        {
            Checked = !hasFilter,
            Font = UITheme.FontBodyBold
        };
        itemAll.Click += (_, _) =>
        {
            ResetOverviewFilters();
        };
        _overviewFilterMenu.Items.Add(itemAll);

        _overviewFilterMenu.Items.Add(new ToolStripSeparator());

        // 2. Menu con: Trạng thái bản thảo (Manuscript status)
        string statusHeader = en ? "Manuscript status" : "Trạng thái bản thảo";
        if (_selectedStatusFilter != null)
            statusHeader += $" ({ArticleListStatus.Caption(_selectedStatusFilter)})";

        var mnuStatus = new ToolStripMenuItem(statusHeader)
        {
            Font = UITheme.FontBody,
            Checked = _selectedStatusFilter != null
        };

        var itemAllStatuses = new ToolStripMenuItem(en ? "All statuses" : "Tất cả trạng thái")
        {
            Checked = _selectedStatusFilter == null
        };
        itemAllStatuses.Click += (_, _) =>
        {
            _selectedStatusFilter = null;
            UpdateFilterPillAndCount();
            ApplyTableFilterAndRender();
        };
        mnuStatus.DropDownItems.Add(itemAllStatuses);
        mnuStatus.DropDownItems.Add(new ToolStripSeparator());

        foreach (string status in _allArticles.Select(ArticleListStatus.Key).Append(_selectedStatusFilter ?? "")
                     .Where(s => !string.IsNullOrWhiteSpace(s)).Distinct(StringComparer.Ordinal).OrderBy(ArticleListStatus.Caption))
        {
            string rawStatus = status;
            var item = new ToolStripMenuItem(ArticleListStatus.Caption(rawStatus))
            {
                Checked = string.Equals(_selectedStatusFilter, rawStatus, StringComparison.Ordinal),
                Tag = rawStatus
            };
            item.Click += (_, _) =>
            {
                _selectedStatusFilter = rawStatus;
                UpdateFilterPillAndCount();
                ApplyTableFilterAndRender();
            };
            mnuStatus.DropDownItems.Add(item);
        }
        _overviewFilterMenu.Items.Add(mnuStatus);

        // 3. Menu con: Việc cần xử lý (Pending work)
        string workHeader = en ? "Pending work" : "Việc cần xử lý";
        if (_selectedWorkFilter.HasValue)
            workHeader += $" ({WorkflowListText.Caption((QL_TapChi_WinForms.Models.WorkflowListCase)_selectedWorkFilter.Value, en)})";

        var mnuWork = new ToolStripMenuItem(workHeader)
        {
            Font = UITheme.FontBody,
            Checked = _selectedWorkFilter.HasValue
        };

        var itemAllWork = new ToolStripMenuItem(en ? "All dossiers" : "Tất cả hồ sơ")
        {
            Checked = !_selectedWorkFilter.HasValue
        };
        itemAllWork.Click += (_, _) =>
        {
            _selectedWorkFilter = null;
            UpdateFilterPillAndCount();
            ApplyTableFilterAndRender();
        };
        mnuWork.DropDownItems.Add(itemAllWork);
        mnuWork.DropDownItems.Add(new ToolStripSeparator());

        foreach (var value in _allArticles.SelectMany(a => a.WorkflowState?.Cases ?? []).Where(c => QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesCase((int)c)).Distinct())
        {
            int workKey = (int)value;
            var item = new ToolStripMenuItem(WorkflowListText.Caption(value, en))
            {
                Checked = _selectedWorkFilter == workKey,
                Tag = workKey
            };
            item.Click += (_, _) =>
            {
                _selectedWorkFilter = workKey;
                UpdateFilterPillAndCount();
                ApplyTableFilterAndRender();
            };
            mnuWork.DropDownItems.Add(item);
        }
        _overviewFilterMenu.Items.Add(mnuWork);
    }
}
