using System;
using System.Drawing;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcDashboard
{
    private sealed record DashboardSummary(int Screening, int Review, int Revisions, int Copyediting);
    private DashboardSummary? _summary;

    private void UpdateSummaryLanguage()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblHeaderTitle.Text = isEn ? "Work overview" : "Tổng quan công việc";
        lblUserGreeting.Text = "";
        lblUserGreeting.Visible = false;

        cardScreening.Title = isEn ? "Screening" : "Sơ duyệt";
        cardReview.Title = isEn ? "Peer review" : "Phản biện";
        cardDecision.Title = isEn ? "Revisions & proposals" : "Bản sửa và tờ trình";
        cardPublished.Title = isEn ? "Copyediting" : "Chế bản";

        btnRefresh.Text = isEn ? "Refresh" : "Làm mới";
        btnOpenDossier.Text = isEn ? "Open manuscript" : "Mở bài báo";
        lblGridTitle.Text = isEn ? "Manuscripts under tracking" : "Bản thảo đang theo dõi";
        txtSearch.PlaceholderText = isEn ? "Search by code or title..." : "Tìm mã hoặc tên bài...";
        UpdateFilterPillAndCount();
    }

    private void UpdateFilterPillAndCount()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        bool initialLoading = _loading && !_deltaOverviewRows;
        lblTableCount.Visible = initialLoading || _loadError != null;

        if (initialLoading)
        {
            lblTableCount.Text = isEn ? "Loading manuscripts…" : "Đang tải bản thảo…";
            lblTableCount.ForeColor = UITheme.TextSecondary;
        }
        else if (_loadError != null)
        {
            lblTableCount.Text = isEn ? "Unable to load data" : "Chưa tải được dữ liệu";
            lblTableCount.ForeColor = UITheme.Danger;
        }
        else
        {
            lblTableCount.Text = "";
            lblTableCount.ForeColor = UITheme.TextSecondary;
        }

        FilterButtonStyle.ApplyToggle(_overviewFilterButton, HasOverviewFilters);
        if (_selectedSectionFilter == null)
        {
            lblFilterBadge.Text = isEn ? "All manuscripts" : "Tất cả bản thảo";
        }
        else
        {
            string secName = _selectedSectionFilter.Value switch
            {
                WorkspaceSection.Intake => isEn ? "Screening" : "Sơ duyệt",
                WorkspaceSection.PeerReview => isEn ? "Peer review" : "Phản biện",
                WorkspaceSection.Revisions => isEn ? "Revisions & proposals" : "Bản sửa và tờ trình",
                WorkspaceSection.Copyediting => isEn ? "Copyediting" : "Chế bản",
                _ => _selectedSectionFilter.Value.ToString()
            };
            lblFilterBadge.Text = isEn ? $"Filter: {secName}" : $"Đang lọc: {secName}";
        }

        btnResetFilter.Visible = false;
        btnResetFilter.Enabled = false;
        if (_selectedStatusFilter != null && _selectedWorkFilter.HasValue)
        {
            lblFilterBadge.Text = $"{ArticleListStatus.Caption(_selectedStatusFilter)} • {WorkflowListText.Caption((QL_TapChi_WinForms.Models.WorkflowListCase)_selectedWorkFilter.Value, isEn)}";
        }
        else if (_selectedStatusFilter != null)
        {
            lblFilterBadge.Text = ArticleListStatus.Caption(_selectedStatusFilter);
        }
        else if (_selectedWorkFilter.HasValue)
        {
            lblFilterBadge.Text = WorkflowListText.Caption((QL_TapChi_WinForms.Models.WorkflowListCase)_selectedWorkFilter.Value, isEn);
        }

        pnlFilterPill.PerformLayout();
        ArrangeCardHeader();
    }
}
