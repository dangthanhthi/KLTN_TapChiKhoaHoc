using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Workflow;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private bool _openingRevisionIntake;
    private bool _openingRevisionProposal;
    private ModernButton? _revisionProposalButton;

    private void SetupRevisionProposalAction()
    {
        _revisionProposalButton = btnRevisionProposal;
        UITheme.ApplySecondaryButton(_revisionProposalButton);
        _revisionProposalButton.Click += (_, _) => OpenSelectedRevisionProposal();
        if (!flpActions.Controls.Contains(btnRevisionProposal)) flpActions.Controls.Add(btnRevisionProposal);
        SetupRereviewPackageAction();
        SetupProofProductionAction();
        SetupWithdrawalAction();
        SetupConcernAction();
        SetupConcernResolutionAction();
        SetupPublicationAmendmentAction();
        dgvArticles.CurrentCellChanged += (_, _) => UpdateRevisionProposalAction();
        if (dgvArticles.ContextMenuStrip != null) dgvArticles.ContextMenuStrip.Opening += (_, _) => {
            UpdateRevisionProposalAction();
            if (_revisionProposalButton.Visible) dgvArticles.ContextMenuStrip.Items.Insert(0, new ToolStripMenuItem(
                _revisionProposalButton.Text, null, (_, _) => OpenSelectedRevisionProposal()) { Enabled = _revisionProposalButton.Enabled });
        };
        LanguageService.OnLanguageChanged += UpdateRevisionProposalAction;
        AuthService.OnRoleModeChanged += UpdateRevisionProposalAction;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= UpdateRevisionProposalAction;
            AuthService.OnRoleModeChanged -= UpdateRevisionProposalAction; };
        UpdateRevisionProposalAction();
    }
    private void UpdateRevisionProposalAction()
    {
        if (_revisionProposalButton == null || IsDisposed) return;
        UpdateRereviewPackageAction();
        UpdateProofProductionAction();
        UpdateWithdrawalAction();
        UpdateConcernAction();
        UpdateConcernResolutionAction();
        UpdatePublicationAmendmentAction();
        if (_currentSection == WorkspaceSection.Revisions)
            btnDetail.Text = dgvArticles.CurrentRow?.Tag is BaiBao { HasRevisionSubmission: true }
                ? (LanguageService.CurrentLanguage == "en" ? "Revision dossier" : "Xử lý bản sửa")
                : (LanguageService.CurrentLanguage == "en" ? "View dossier" : "Xem hồ sơ bài");
        _revisionProposalButton.Text = LanguageService.CurrentLanguage == "en" ? "Revision proposal" : "Tờ trình bản sửa";
        _revisionProposalButton.Visible = false;
        _revisionProposalButton.Enabled = !_openingRevisionProposal && _revisionProposalButton.Visible
            && dgvArticles.CurrentRow?.Tag is BaiBao { MaBaiBao: > 0, HasRevisionSubmission: true };
    }
    public async void OpenRevisionProposal(int articleId)
    {
        if (_openingRevisionProposal || IsDisposed || articleId <= 0 || AuthService.CurrentWorkRole != JournalWorkRole.Editor
            || !WorkspaceService.CanOpen(WorkspaceSection.Revisions)) return;
        _openingRevisionProposal = true; UpdateRevisionProposalAction();
        bool proposalChanged=false;
        try
        {
            await RevisionWorkspaceHost.OpenAsync(this, articleId, true, () => proposalChanged = true);
        }
        finally { _openingRevisionProposal = false; if (!IsDisposed) { if(proposalChanged)LoadArticles(); UpdateRevisionProposalAction(); } }
    }
    private void OpenSelectedRevisionProposal()
    {
        if (dgvArticles.CurrentRow?.Tag is BaiBao { HasRevisionSubmission: true } article) OpenRevisionProposal(article.MaBaiBao);
    }

    private async void OpenArticleDossier(int articleId)
    {
        if (_currentSection == WorkspaceSection.Copyediting) { _ = OpenProofProductionDossierAsync(articleId); return; }
        // The article status alone cannot establish a versioned author submission.
        // Older APIs omit this metadata; their articles retain the existing detail route.
        var article = dgvArticles.Rows.Cast<DataGridViewRow>().Select(r => r.Tag).OfType<BaiBao>()
            .FirstOrDefault(b => b.MaBaiBao == articleId);
        if (_currentSection != WorkspaceSection.Revisions || article?.HasRevisionSubmission != true)
        {
            using var detail = new FrmChiTietBaiBao(articleId);
            var res = detail.ShowDialog(FindForm());
            if (detail.ParentRefreshRequired || res == DialogResult.OK) LoadArticles();
            return;
        }
        if (_openingRevisionIntake || !RevisionIntakeService.CanOpen || IsDisposed) return;
        _openingRevisionIntake = true;
        bool intakeChanged=false;
        try
        {
            bool proposal = article.TrangThai is "Chờ quyết định"
                || (WorkflowListService.IsCurrent(article.WorkflowState)
                    && article.WorkflowState!.Cases.Any(c => (int)c is >= 143 and <= 146));
            await RevisionWorkspaceHost.OpenAsync(this, articleId, proposal, () => intakeChanged = true);
        }
        finally
        {
            _openingRevisionIntake = false;
            if (!IsDisposed&&intakeChanged) LoadArticles();
        }
    }
}
