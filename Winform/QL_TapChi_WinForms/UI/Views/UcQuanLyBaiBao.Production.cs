using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;
namespace QL_TapChi_WinForms.UI.Views;
public partial class UcQuanLyBaiBao
{
    private bool _openingProduction;
    private ModernButton? _productionButton;
    private void SetupProofProductionAction()
    {
        _productionButton=btnProduction;
        UITheme.ApplySecondaryButton(_productionButton);if (!flpActions.Controls.Contains(btnProduction)) flpActions.Controls.Add(btnProduction);
        _productionButton.Click+=async(_,_)=>{if(dgvArticles.CurrentRow?.Tag is BaiBao b)await OpenProofProductionDossierAsync(b.MaBaiBao);};
        dgvArticles.CurrentCellChanged+=(_,_)=>UpdateProofProductionAction();UpdateProofProductionAction();
    }
    private void UpdateProofProductionAction()
    {
        if(_productionButton==null)return;
        _productionButton.Text=ProofProductionEntry.Caption(dgvArticles.CurrentRow?.Tag as BaiBao,LanguageService.CurrentLanguage=="en");
        _productionButton.Visible=_currentSection==WorkspaceSection.Copyediting&&ProofProductionService.CanOpen;
        _productionButton.Enabled=_productionButton.Visible&&!_openingProduction&&dgvArticles.CurrentRow?.Tag is BaiBao {MaBaiBao:>0};
    }
    public async Task<bool> OpenProofProductionDossierAsync(int id)
    {
        if(_openingProduction||IsDisposed||id<=0||!WorkspaceService.CanOpen(WorkspaceSection.Copyediting))return false;
        _openingProduction=true;UpdateProofProductionAction();
        bool changed=false;try{return await ProofProductionHost.OpenAsync(this,id,()=>changed=true);}
        finally{await RereviewPackageHost.OnUiAsync(this,()=>{_openingProduction=false;if(!IsDisposed){if(changed)LoadArticles();UpdateProofProductionAction();}});}
    }
}
