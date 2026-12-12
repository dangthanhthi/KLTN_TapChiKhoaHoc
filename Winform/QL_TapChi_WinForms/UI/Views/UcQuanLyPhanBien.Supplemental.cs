using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _openingSupplemental;
    private ToolStripMenuItem? _supplementalMenu;
    private QL_TapChi_WinForms.UI.Components.ModernButton? _supplementalButton;
    private void SetupSupplementalReviewAction()
    {
        _supplementalMenu = new ToolStripMenuItem { Name = "menuSupplementalReview" };
        _supplementalMenu.Click += async (_, _) => {
            if (_supplementalMenu.Enabled && HasCurrentReviewContext && _reviewSupplementalContext is {} p)
                await OpenSupplementalReviewDossierAsync(p.ArticleId);
        };
        ctxMoreActions.Items.Insert(2, _supplementalMenu);
        _supplementalButton = new QL_TapChi_WinForms.UI.Components.ModernButton { Name = "btnSupplementalReview", AutoSize = true, Height = 40 };
        QL_TapChi_WinForms.UI.Styles.UITheme.ApplySecondaryButton(_supplementalButton);
        _supplementalButton.Click += (_, _) => { if (_supplementalMenu.Enabled) _supplementalMenu.PerformClick(); };
        pnlHeaderActions.Controls.Add(_supplementalButton);
        int initialIdx = pnlHeaderActions.Controls.IndexOf(btnInitialReviewProposal);
        if (initialIdx >= 0) pnlHeaderActions.Controls.SetChildIndex(_supplementalButton, initialIdx + 1);
        dgvReviews.CurrentCellChanged += (_, _) => UpdateSupplementalReviewAction();
        ctxMoreActions.Opening += (_, _) => UpdateSupplementalReviewAction();
        UpdateSupplementalReviewAction();
    }
    private void UpdateSupplementalReviewAction()
    {
        if (_supplementalMenu == null) return;
        _supplementalMenu.Text = LanguageService.CurrentLanguage == "en" ? "Supplemental review" : "Phản biện bổ sung";
        _supplementalMenu.Visible = false;
        _supplementalMenu.Enabled = false;
        ApplyReviewContextActionState();
    }
    public async Task<bool> OpenSupplementalReviewDossierAsync(int articleId)
    {
        if (_openingSupplemental || IsDisposed || articleId <= 0 || !SupplementalReviewService.CanOpen) return false;
        _openingSupplemental = true; UpdateSupplementalReviewAction();
        bool changed=false;try{return await SupplementalReviewHost.OpenAsync(this,articleId, true,()=>changed=true);}
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _openingSupplemental = false;
            if (!IsDisposed) { if(changed)LoadData(); UpdateSupplementalReviewAction(); } }); }
    }
}
