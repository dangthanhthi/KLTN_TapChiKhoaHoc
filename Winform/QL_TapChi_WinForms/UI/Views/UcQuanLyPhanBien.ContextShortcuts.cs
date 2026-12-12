using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private ToolStripMenuItem? _reviewMenuNotice;

    private ReviewAssignmentAccess SelectedMonitoringPermissions()
    {
        var key = SelectedReviewContextKey();
        if (!HasCurrentReviewContext || key?.Assignment is not > 0 || _reviewMonitoringContext is not {} monitoring
            || monitoring.ArticleId != key.Value.Article || monitoring.Round != key.Value.Round)
            return new(false, false, false, false, null);
        return ReviewMonitoringService.GetAssignmentPermissions(monitoring, key.Value.Assignment.Value);
    }

    private void OpenSelectedMonitoringShortcut(bool remind)
    {
        var key = SelectedReviewContextKey();
        var access = SelectedMonitoringPermissions();
        if (key?.Assignment is not > 0 || (remind ? !access.CanRemind : !access.CanExtendResponse && !access.CanExtendReview)) return;
        OpenSelectedMonitoring(key.Value.Assignment);
    }

    private void SyncReviewContextShortcuts()
    {
        if (ctxMoreActions == null) return;
        bool en = LanguageService.CurrentLanguage == "en";
        var key = SelectedReviewContextKey();
        var access = SelectedMonitoringPermissions();
        if (ReviewMonitoringService.CanOpen)
        {
            menuItemRemind.Text = en ? "Review reminder…" : "Nhắc hạn phản biện…";
            menuItemExtend.Text = en ? "Extend deadline…" : "Gia hạn thời gian…";
            menuItemRemind.Visible = key?.Assignment > 0 && access.CanRemind;
            menuItemExtend.Visible = key?.Assignment > 0 && (access.CanExtendResponse || access.CanExtendReview);
            menuItemRemind.Enabled = menuItemRemind.Available && !_openingMonitoring;
            menuItemExtend.Enabled = menuItemExtend.Available && !_openingMonitoring;
        }
        if (_reviewMenuNotice == null)
        {
            _reviewMenuNotice = new ToolStripMenuItem { Name = "menuReviewContextNotice", Enabled = false };
            ctxMoreActions.Items.Insert(0, _reviewMenuNotice);
        }
        _reviewMenuNotice.Text = key == null ? (en ? "Select a manuscript or assignment" : "Chọn bài báo hoặc phân công")
            : _reviewContextLoading ? (en ? "Checking available actions…" : "Đang kiểm tra thao tác…")
            : en ? "Some actions could not be checked — use Reload" : "Chưa kiểm tra được một số thao tác — bấm Tải lại";
        _reviewMenuNotice.Visible = key == null || _reviewContextLoading || _reviewContextError != null;
        bool previousAction = false;
        ToolStripSeparator? pendingSeparator = null;
        foreach (ToolStripItem item in ctxMoreActions.Items)
        {
            if (item is ToolStripSeparator separator)
            {
                separator.Visible = false;
                if (previousAction && pendingSeparator == null) pendingSeparator = separator;
                continue;
            }
            if (!item.Available) continue;
            if (pendingSeparator != null) { pendingSeparator.Visible = true; pendingSeparator = null; }
            previousAction = true;
        }
    }
}
