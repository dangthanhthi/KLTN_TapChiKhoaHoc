using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;
using QL_TapChi_WinForms.UI.Styles;
namespace QL_TapChi_WinForms.UI.Forms;
partial class FrmToTrinhSauPhanBien
{
    private QL_TapChi_WinForms.UI.Components.ModernButton? _supplementalButton;
    private bool _openingSupplemental;
    private SupplementalReviewEntry? _supplementalEntry;
    private void ConfigureSupplementalEntry()
    {
        _supplementalButton = new QL_TapChi_WinForms.UI.Components.ModernButton { Name = "btnSupplementalReview", AutoSize = true, Height = 38,
            Text = "Phản biện bổ sung", Margin = new Padding(8, 0, 0, 0) };
        UITheme.ApplySecondaryButton(_supplementalButton);
        flpFooterActions.Controls.Add(_supplementalButton);
        _supplementalEntry = new(this, _supplementalButton, () => SupplementalReviewEntry.For(_snapshot),
            () => _openingSupplemental || _isBusy || _recovery != InitialReviewDecisionRecovery.None || ViewingOldHistory,
            () => ViewingOldHistory);
        _supplementalButton.Click += async (_, _) => {
            if (_supplementalEntry.CanOpen != true || _snapshot == null) return;
            _openingSupplemental = true;
            _supplementalEntry.Refresh();
            var source=_snapshot;bool changed=false;
            try { await SupplementalReviewHost.OpenAsync(this, source.ArticleId, false,()=>changed=true, _supplementalEntry.MatchesSource); }
            finally { _openingSupplemental = false; if (!IsDisposed) { if(changed&&InitialReviewDecisionService.IsCurrent(source)) ReloadRequested?.Invoke(this, EventArgs.Empty); _supplementalEntry.Refresh(); } }
        };
    }
}
