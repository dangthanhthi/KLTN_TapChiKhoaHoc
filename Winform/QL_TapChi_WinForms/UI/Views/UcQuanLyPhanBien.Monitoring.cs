using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _openingMonitoring;
    private ModernButton? _monitoringButton;
    private ToolStripMenuItem? _monitoringMenu;

    private void SetupMonitoringAction()
    {
        _monitoringButton = btnReviewMonitoring;
        UITheme.ApplySecondaryButton(btnReviewMonitoring);
        _monitoringButton.Click += (_, _) => OpenSelectedMonitoring();
        _monitoringMenu = new ToolStripMenuItem { Name = "menuReviewMonitoring" };
        _monitoringMenu.Click += (_, _) => OpenSelectedMonitoring();
        ctxMoreActions.Items.Insert(0, _monitoringMenu);
        ctxMoreActions.Opening += (_, _) => UpdateMonitoringAction();
        dgvReviews.SelectionChanged += (_, _) => UpdateMonitoringAction();
        dgvReviews.KeyDown += (_, e) =>
        {
            if (e.KeyCode != Keys.Enter || !ReviewMonitoringService.CanOpen) return;
            e.Handled = e.SuppressKeyPress = true;
            OpenSelectedMonitoring();
        };
        UpdateMonitoringAction();
    }

    private void UpdateMonitoringAction()
    {
        if(_updatingReviewGrid)return;
        UpdateInitialReviewAction();
        if (_monitoringButton == null) return;
        _monitoringButton.Text = LanguageService.CurrentLanguage == "en" ? "Review progress" : "Theo dõi phản biện";
        _monitoringButton.Visible = _viewMode != ReviewViewMode.ByArticle && ReviewMonitoringService.CanOpen;
        _monitoringButton.Enabled = !_openingMonitoring && ReviewMonitoringService.CanOpen
            && SelectedMonitoringArticleId() is > 0;
        if (_monitoringMenu != null)
        {
            _monitoringMenu.Text = _monitoringButton.Text;
            _monitoringMenu.Visible = _monitoringButton.Visible;
            _monitoringMenu.Enabled = _monitoringButton.Enabled;
        }
        ApplyReviewContextActionState();
    }

    private void OpenSelectedMonitoring(int? preferredAssignmentId = null)
    {
        int? articleId = SelectedMonitoringArticleId();
        if (_openingMonitoring || IsDisposed || !ReviewMonitoringService.CanOpen || articleId is not > 0) return;
        int? assignmentId = preferredAssignmentId ?? (dgvReviews.CurrentRow?.Tag is PhanCongPhanBien selected && selected.MaBaiBao == articleId
            ? selected.MaPhanCong : null);
        _openingMonitoring = true;
        bool changed=false;
        UpdateMonitoringAction();
        try
        {
            using var form = new FrmTheoDoiPhanBien();
            using var presenter = new ReviewMonitoringPresenter(form, articleId.Value);
            form.ConfigureLiveRefresh(() => presenter.LoadAsync(keepCurrent: true));
            form.Shown += async (_, _) =>
            {
                await presenter.LoadAsync();
                if (!form.IsDisposed && assignmentId is > 0) form.SelectAssignment(assignmentId.Value);
            };
            form.ShowDialog(FindForm());
            changed=presenter.ParentRefreshRequired;
        }
        finally
        {
            _openingMonitoring = false;
            if (!IsDisposed) { if(changed)LoadData(); UpdateMonitoringAction(); }
        }
    }
}
