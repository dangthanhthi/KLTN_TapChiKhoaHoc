using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmQuyetDinhBanSua
{
    private ModernButton? _packageViewButton;
    private bool _openingPackage;
    private void ConfigurePackageViewAction()
    {
        _packageViewButton = new ModernButton { Name = "btnViewRereviewPackage", AutoSize = true, Margin = new Padding(0, 0, 8, 0) };
        UITheme.ApplySecondaryButton(_packageViewButton);
        _packageViewButton.Click += async (_, _) => {
            if (_openingPackage ||_isBusy||_recovery!=Models.RevisionDecisionRecovery.None|| _snapshot == null || !Services.RevisionDecisionService.GetPermissions(_snapshot).CanView) return;
            int id = _snapshot.ArticleId; _openingPackage = true; UpdatePackageViewAction();
            bool changed=false;
            try { await RereviewPackageHost.OpenAsync(this, id,true,()=>changed=true);if(changed&&!IsDisposed)ReloadRequested?.Invoke(this,EventArgs.Empty); }
            finally { await RereviewPackageHost.OnUiAsync(this, () => { _openingPackage = false; UpdatePackageViewAction(); }); }
        };
        flpHeaderButtons.Controls.Add(_packageViewButton);
        UpdatePackageViewAction();
    }
    private void UpdatePackageViewAction()
    {
        if (_packageViewButton == null) return;
        _packageViewButton.Text = Services.LanguageService.CurrentLanguage == "en" ? "View re-review package" : "Xem file";
        _packageViewButton.Visible = _snapshot?.Proposal?.Decision?.TargetReviewRound > 0;
        _packageViewButton.Enabled = !_openingPackage && !_isBusy&&_recovery==Models.RevisionDecisionRecovery.None && _snapshot != null && Services.RevisionDecisionService.GetPermissions(_snapshot).CanView;
    }
}
