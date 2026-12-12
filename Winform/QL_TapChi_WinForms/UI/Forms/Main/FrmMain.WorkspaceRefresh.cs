using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Views;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmMain
{
    private async Task RefreshVisibleWorkspaceAsync()
    {
        // A modal dossier owns its own reads; leave edits and unrelated views alone.
        if (IsDisposed || !Visible || !Enabled || WindowState == FormWindowState.Minimized || !AuthService.IsLoggedIn) return;
        bool Editing(Control control) => control is ComboBox { DroppedDown: true } || control is DataGridView { IsCurrentCellInEditMode: true }
            || control.Controls.Cast<Control>().Any(Editing);
        if (_currentView != null && Editing(_currentView)) return;
        switch (_currentView)
        {
            case UcDashboard overview:
                await overview.RefreshFromServerAsync(); break;
            case UcEicDashboard chief:
                await chief.RefreshFromServerAsync(); break;
            case UcIntakeListView when _intakePresenter != null:
                await _intakePresenter.RefreshFromServerAsync(); break;
            case UcQuanLyPhanBien reviews:
                await reviews.RefreshFromServerAsync(); break;
            case UcQuanLyBaiBao articles:
                await articles.RefreshFromServerAsync(); break;
            case UcQuanLySoTapChi issues:
                await issues.RefreshFromServerAsync(); break;
        }
    }
}
