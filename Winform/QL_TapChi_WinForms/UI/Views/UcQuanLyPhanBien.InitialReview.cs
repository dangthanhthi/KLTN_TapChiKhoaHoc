using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _openingInitialReview;
    private ModernButton? _initialReviewButton;
    private ToolStripMenuItem? _initialReviewMenu;
    private void SetupInitialReviewAction()
    {
        _initialReviewButton = btnInitialReviewProposal;
        UITheme.ApplySecondaryButton(btnInitialReviewProposal);
        _initialReviewButton.Click += async (_, _) => {
            if (_initialReviewButton.Enabled && HasCurrentReviewContext && _reviewInitialContext is {} selected)
                await OpenInitialReviewDossierAsync(selected.ArticleId);
        };
        _initialReviewMenu = new ToolStripMenuItem { Name = "menuInitialReviewProposal" };
        _initialReviewMenu.Click += (_, _) => _initialReviewButton.PerformClick(); ctxMoreActions.Items.Insert(1, _initialReviewMenu);
        dgvReviews.SelectionChanged += (_, _) => UpdateInitialReviewAction();
        dgvReviews.CurrentCellChanged += (_, _) => UpdateInitialReviewAction();
        ctxMoreActions.Opening += (_, _) => UpdateInitialReviewAction();
        UpdateInitialReviewAction();
    }
    private void UpdateInitialReviewAction()
    {
        if(_updatingReviewGrid)return;
        UpdateSupplementalReviewAction();
        if (_initialReviewButton == null) return;
        _initialReviewButton.Text = LanguageService.CurrentLanguage == "en" ? "Post-review proposal" : "Tờ trình sau phản biện";
        _initialReviewButton.Visible = false;
        _initialReviewButton.Enabled = false;
        if (_initialReviewMenu != null) { _initialReviewMenu.Text = _initialReviewButton.Text;
            _initialReviewMenu.Visible = _initialReviewButton.Visible; _initialReviewMenu.Enabled = _initialReviewButton.Enabled; }
        ApplyReviewContextActionState();
    }
    public async Task<bool> OpenInitialReviewDossierAsync(int articleId)
    {
        if (_openingInitialReview || IsDisposed || articleId <= 0 || !InitialReviewDecisionService.CanOpen) return false;
        _openingInitialReview = true; UpdateInitialReviewAction();
        bool changed=false;try{return await InitialReviewDecisionHost.OpenAsync(this,articleId,()=>changed=true);}
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _openingInitialReview = false;
            if (!IsDisposed) { if(changed)LoadData(); UpdateInitialReviewAction(); } }); }
    }
}
