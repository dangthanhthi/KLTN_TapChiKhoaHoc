using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private ModernButton? _rereviewPackageButton;
    private bool _rereviewPackageOpening;
    private ModernButton? _rereviewAssignmentButton;
    private bool _rereviewAssignmentOpening;
    private void SetupRereviewPackageAction()
    {
        _rereviewPackageButton = btnRereviewPackage;
        _rereviewAssignmentButton = btnRereviewAssignment;
        
        UITheme.ApplySecondaryButton(_rereviewPackageButton);
        _rereviewPackageButton.Click += async (_, _) => {
            if (dgvArticles.CurrentRow?.Tag is BaiBao { HasRevisionSubmission: true } article) await OpenRereviewPackageAsync(article.MaBaiBao);
        };
        if (!flpActions.Controls.Contains(btnRereviewPackage)) flpActions.Controls.Add(btnRereviewPackage);
        
        UITheme.ApplySecondaryButton(_rereviewAssignmentButton);
        _rereviewAssignmentButton.Click += async (_, _) => {
            if (dgvArticles.CurrentRow?.Tag is BaiBao { HasRevisionSubmission: true } article) await OpenRereviewAssignmentAsync(article.MaBaiBao);
        };
        if (!flpActions.Controls.Contains(btnRereviewAssignment)) flpActions.Controls.Add(btnRereviewAssignment);
        UpdateRereviewPackageAction();
    }
    private void UpdateRereviewPackageAction()
    {
        if (_rereviewPackageButton == null) return;
        _rereviewPackageButton.Text = LanguageService.CurrentLanguage == "en" ? "Re-review" : "Tái phản biện";
        _rereviewPackageButton.Visible = _currentSection == WorkspaceSection.Revisions && AuthService.CurrentWorkRole == JournalWorkRole.Editor
            && CanUseSelectedArticle() && dgvArticles.CurrentRow?.Tag is BaiBao selected
            && WorkflowListService.IsCurrent(selected.WorkflowState)
            && selected.WorkflowState!.Cases.Any(c => (int)c is >= 147 and <= 153);
        _rereviewPackageButton.Enabled = _rereviewPackageButton.Visible && !_rereviewPackageOpening
            && dgvArticles.CurrentRow?.Tag is BaiBao { HasRevisionSubmission: true, MaBaiBao: > 0 };
        if (_rereviewAssignmentButton == null) return;
        _rereviewAssignmentButton.Text = LanguageService.CurrentLanguage == "en" ? "Re-review assignments" : "Phân công tái phản biện";
        _rereviewAssignmentButton.Visible = false;
        _rereviewAssignmentButton.Enabled = _rereviewAssignmentButton.Visible && !_rereviewAssignmentOpening
            && dgvArticles.CurrentRow?.Tag is BaiBao { HasRevisionSubmission: true, MaBaiBao: > 0 };
    }
    public async Task<bool> OpenRereviewPackageAsync(int articleId)
    {
        if (_rereviewPackageOpening || IsDisposed || _currentSection != WorkspaceSection.Revisions
            || !WorkspaceService.CanOpen(WorkspaceSection.Revisions)) return false;
        _rereviewPackageOpening = true; UpdateRereviewPackageAction();
        bool changed=false;
        try { return await RereviewWorkspaceHost.OpenAsync(this, articleId, dgvArticles.CurrentRow?.Tag is BaiBao current && current.WorkflowState?.Cases.Any(c => (int)c is >= 148 and <= 151 or 153) == true, ()=>changed=true); }
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _rereviewPackageOpening = false;if(changed)LoadArticles(); UpdateRereviewPackageAction(); }); }
    }
    public async Task<bool> OpenRereviewAssignmentAsync(int articleId)
    {
        if (_rereviewAssignmentOpening || IsDisposed || _currentSection != WorkspaceSection.Revisions || !WorkspaceService.CanOpen(WorkspaceSection.Revisions)) return false;
        _rereviewAssignmentOpening = true; UpdateRereviewPackageAction();
        try { return await RereviewAssignmentHost.OpenAsync(this, articleId); }
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _rereviewAssignmentOpening = false; UpdateRereviewPackageAction(); }); }
    }
}
