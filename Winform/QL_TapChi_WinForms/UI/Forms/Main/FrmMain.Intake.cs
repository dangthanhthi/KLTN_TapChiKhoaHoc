using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Views;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmMain
{
    private UcIntakeListView? _viewIntake;
    private IntakeListPresenter? _intakePresenter;
    private Task? _intakeLoadTask;
    private bool _intakeDialogOpen;

    private UcIntakeListView CreateIntakeView()
    {
        var view = new UcIntakeListView();
        var presenter = new IntakeListPresenter(view);
        presenter.ArticleOpenRequested += OpenIntakeArticle;
        _intakePresenter = presenter;
        return view;
    }

    private void LoadIntake(string? status = null, bool force = false)
    {
        _intakePresenter?.SetStatusContext(status);
        _intakeLoadTask = force ? _intakePresenter?.LoadAsync() : _intakePresenter?.EnsureLoadedAsync();
    }

    private void DisposeIntakeView()
    {
        _intakePresenter?.Dispose();
        _intakePresenter = null;
        _intakeLoadTask = null;
        if (_viewIntake != null)
        {
            pnlContent.Controls.Remove(_viewIntake);
            _viewIntake.Dispose();
            _viewIntake = null;
        }
    }

    private void OpenIntakeArticle(int id)
    {
        if (_intakeDialogOpen || IsDisposed || !IntakeListService.CanOpen) return;
        _intakeDialogOpen = true;
        bool refreshRequired = false;
        try
        {
            using var dialog = new FrmSoDuyetBaiBao();
            using var presenter = new ScreeningDossierPresenter(dialog, id);
            dialog.Shown += async (_, _) => await presenter.LoadAsync();
            dialog.ShowDialog(this);
            refreshRequired = presenter.ParentRefreshRequired;
        }
        finally
        {
            _intakeDialogOpen = false;
            if (refreshRequired && !IsDisposed && IntakeListService.CanOpen) LoadIntake(force:true);
        }
    }

    private async Task OpenIntakeNotificationAsync(int id)
    {
        var presenter = _intakePresenter;
        if (_intakeLoadTask != null) await _intakeLoadTask;
        if (!IsDisposed && presenter != null && presenter == _intakePresenter)
            await presenter.OpenArticleAsync(id);
    }

    private async Task RefreshIntakeAsync()
    {
        var view = _viewIntake;
        var presenter = _intakePresenter;
        if (_lblSystemStatus != null) _lblSystemStatus.Text = LanguageService.CurrentLanguage == "en"
            ? "Reloading manuscripts…" : "Đang tải lại bản thảo…";
        LoadIntake(force:true);
        if (_intakeLoadTask != null) await _intakeLoadTask;
        if (IsDisposed || _currentView != view || _lblSystemStatus == null) return;
        _lblSystemStatus.Text = presenter?.HasLoadedData == true
            ? LanguageService.CurrentLanguage == "en" ? "Manuscripts reloaded." : "Đã tải lại bản thảo."
            : LanguageService.CurrentLanguage == "en" ? "Unable to reload manuscripts." : "Chưa tải được bản thảo.";
    }
}
