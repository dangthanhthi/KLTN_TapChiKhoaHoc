using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private void ConfigureReviewScopeNotice()
    {
        UITheme.ApplySecondaryButton(btnReviewRetry);
        UITheme.ApplySecondaryButton(btnReviewClear);
        btnReviewRetry.Click += (_, _) => RetryReviewData();
        btnReviewClear.Click += (_, _) => ResetFilters();
    }

    private void RetryReviewData()
    {
        if (IsDisposed || _isLoading || !ReviewWorkspaceService.CanOpen) return;
        _reviewNavigationNotice = null;
        LoadData();
    }

    private void UpdateReviewScopeNotice()
    {
        if (lblReviewScope == null) return;
        bool en = LanguageService.CurrentLanguage == "en";
        bool current = UsableReviewSource;
        bool queueError = current && _viewMode == ReviewViewMode.ByArticle && !string.IsNullOrWhiteSpace(_snapshot!.InvitationQueueError);
        string scope = _includeClosed
            ? (en ? "Including closed dossiers and assignment history." : "Gồm hồ sơ đã đóng và lịch sử phân công.")
            : (en ? "Current assignments in the latest review round." : "Phân công hiện hành trong vòng phản biện mới nhất.");
        if (_viewMode == ReviewViewMode.ByArticle && !_includeClosed)
            scope = en ? "Open dossiers; warnings use the current review round." : "Hồ sơ chưa đóng; cảnh báo theo vòng phản biện hiện hành.";
        string counts = en ? "All keeps the search and deadline filters; Clear filters removes them. Counts can overlap."
            : "Tất cả giữ từ khóa và thời hạn; Bỏ lọc xóa các điều kiện. Số đếm có thể chồng nhau.";
        string text = _isLoading ? (en ? "Loading review data…" : "Đang tải dữ liệu phản biện…")
            : !string.IsNullOrWhiteSpace(_loadError) ? (en ? "Review data could not be updated. Reload to retry." : "Chưa cập nhật được dữ liệu phản biện. Bấm Tải lại để thử lại.")
            : _reviewNavigationNotice ?? (queueError
                ? (en ? "The not-invited queue could not be loaded; manuscript totals are incomplete. Reload to retry." : "Chưa tải được danh sách chờ mời; chưa xác định đủ số lượng bài. Bấm Tải lại để thử lại.")
                : !current ? (en ? "Current data is not available. Reload to check your access." : "Chưa có dữ liệu hiện hành. Bấm Tải lại để kiểm tra quyền truy cập.")
                : "");
        lblReviewScope.Text = text;
        btnReviewRetry.Text = en ? "Reload" : "Tải lại";
        bool showRetry = !_isLoading && (!current || queueError || _reviewNavigationNotice != null || _reviewContextError != null);
        btnReviewRetry.Visible = showRetry;
        btnReviewRetry.Enabled = !_isLoading && ReviewWorkspaceService.CanOpen;
        btnReviewClear.Text = en ? "Clear filters" : "Bỏ lọc";
        btnReviewClear.Visible = false;
        btnReviewClear.Enabled = !_isLoading;
        lblReviewScope.Visible = !string.IsNullOrWhiteSpace(text);
        pnlReviewScope.Visible = !string.IsNullOrWhiteSpace(text) || showRetry;
        if(_reviewFilterToggle!=null)_quickReviewFilterTip?.SetToolTip(_reviewFilterToggle,scope+" "+counts);
    }
}
