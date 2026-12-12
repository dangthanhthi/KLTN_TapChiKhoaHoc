using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcEicDashboard
{
    private bool _screeningDialogOpen;

    public void OpenScreeningDossier(int articleId)
    {
        if (_screeningDialogOpen || IsDisposed || articleId <= 0
            || AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief
            || !WorkspaceService.CanOpen(WorkspaceSection.Decisions)) return;
        _screeningDialogOpen = true;
        bool changed=false;
        try
        {
            using var dialog = new FrmDuyetSoDuyetBaiBao();
            using var presenter = new ScreeningDecisionPresenter(dialog, articleId);
            dialog.Shown += async (_, _) => await presenter.LoadAsync();
            dialog.ShowDialog(FindForm());
            changed=presenter.ParentRefreshRequired;
        }
        finally
        {
            _screeningDialogOpen = false;
            if (!IsDisposed && changed && WorkspaceService.CanOpen(_currentSection)) LoadData();
        }
    }
}
