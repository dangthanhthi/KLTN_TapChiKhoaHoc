using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcEicDashboard
{
    private bool _concernOpen;
    public async Task<bool> OpenConcernDossierAsync(int id){if(_concernOpen||IsDisposed||AuthService.CurrentWorkRole!=JournalWorkRole.EditorInChief||!WorkspaceService.CanOpen(WorkspaceSection.Decisions))return false;_concernOpen=true;bool changed=false;
        try { return await ConcernHost.OpenAsync(this, id, ()=>changed=true); }finally{await RereviewPackageHost.OnUiAsync(this,()=>{_concernOpen=false;if(!IsDisposed&&changed)LoadData();});}}
    private bool _concernResolutionOpen;
    public async Task<bool> OpenConcernResolutionDossierAsync(int id){if(_concernResolutionOpen||IsDisposed||AuthService.CurrentWorkRole!=JournalWorkRole.EditorInChief||!WorkspaceService.CanOpen(WorkspaceSection.Decisions))return false;_concernResolutionOpen=true;bool changed=false;
        try { return await ConcernResolutionHost.OpenAsync(this, id, ()=>changed=true); }finally{await RereviewPackageHost.OnUiAsync(this,()=>{_concernResolutionOpen=false;if(!IsDisposed&&changed)LoadData();});}}
    private bool _publicationAmendmentOpen;
    public async Task<bool> OpenPublicationAmendmentDossierAsync(int id){if(_publicationAmendmentOpen||IsDisposed||AuthService.CurrentWorkRole!=JournalWorkRole.EditorInChief||!WorkspaceService.CanOpen(WorkspaceSection.Decisions))return false;_publicationAmendmentOpen=true;bool changed=false;
        try { return await PublicationAmendmentHost.OpenAsync(this, id, ()=>changed=true); }finally{await RereviewPackageHost.OnUiAsync(this,()=>{_publicationAmendmentOpen=false;if(!IsDisposed&&changed)LoadData();});}}
    private bool _withdrawalOpen;
    public async Task<bool> OpenWithdrawalDossierAsync(int id){if(_withdrawalOpen||IsDisposed||AuthService.CurrentWorkRole!=JournalWorkRole.EditorInChief||!WorkspaceService.CanOpen(WorkspaceSection.Decisions))return false;_withdrawalOpen=true;bool changed=false;
        try { return await WithdrawalHost.OpenAsync(this, id, ()=>changed=true); }finally{await RereviewPackageHost.OnUiAsync(this,()=>{_withdrawalOpen=false;if(!IsDisposed&&changed)LoadData();});}}
    private bool _supplementalOpen;
    public async Task<bool> OpenSupplementalReviewDossierAsync(int articleId)
    {
        if (_supplementalOpen || IsDisposed || articleId <= 0 || AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief
            || !WorkspaceService.CanOpen(WorkspaceSection.Decisions)) return false;
        _supplementalOpen = true;
        bool changed=false;
        try { return await SupplementalReviewHost.OpenAsync(this, articleId, true, ()=>changed=true); }
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _supplementalOpen = false; if (!IsDisposed&&changed) LoadData(); }); }
    }
    private bool _releaseOpen;
    public async Task<bool> OpenIssueReleaseDossierAsync(int id)
    {
        if(_releaseOpen||IsDisposed||AuthService.CurrentWorkRole!=JournalWorkRole.EditorInChief||!WorkspaceService.CanOpen(WorkspaceSection.IssueApproval))return false;
        _releaseOpen=true;bool changed=false;
        try { return await IssueReleaseHost.OpenAsync(this, id, ()=>changed=true); }
        finally{await RereviewPackageHost.OnUiAsync(this,()=>{_releaseOpen=false;if(!IsDisposed&&changed)LoadData();});}
    }
    private bool _productionOpen;
    public async Task<bool> OpenProofProductionDossierAsync(int id)
    {
        if (_productionOpen || IsDisposed || id <= 0 || !WorkspaceService.CanOpen(WorkspaceSection.ProductionDossiers)) return false;
        _productionOpen = true;
        bool changed=false;
        try { return await ProofProductionHost.OpenAsync(this, id, ()=>changed=true); }
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _productionOpen = false; if (!IsDisposed&&changed) LoadData(); }); }
    }
    private bool _revisionDecisionOpen;
    private bool _rereviewRosterOpen;
    private bool _initialReviewOpen;
    public async Task<bool> OpenInitialReviewDossierAsync(int articleId)
    {
        if (_initialReviewOpen || IsDisposed || articleId <= 0 || AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief
            || !WorkspaceService.CanOpen(WorkspaceSection.Decisions)) return false;
        _initialReviewOpen = true;
        bool changed=false;
        try { return await InitialReviewDecisionHost.OpenAsync(this, articleId, ()=>changed=true); }
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _initialReviewOpen = false; if (!IsDisposed&&changed) LoadData(); }); }
    }
    public async Task<bool> OpenRereviewAssignmentDossierAsync(int articleId)
    {
        if (_rereviewRosterOpen || IsDisposed || articleId <= 0 || AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief
            || !WorkspaceService.CanOpen(WorkspaceSection.Decisions)) return false;
        _rereviewRosterOpen = true;
        bool changed=false;
        try { return await RereviewAssignmentHost.OpenAsync(this, articleId, ()=>changed=true); }
        finally { await RereviewPackageHost.OnUiAsync(this, () => { _rereviewRosterOpen = false; if (!IsDisposed&&changed) LoadData(); }); }
    }
    public async void OpenRevisionDecisionDossier(int articleId)
    {
        if (_revisionDecisionOpen || IsDisposed || articleId <= 0
            || AuthService.CurrentWorkRole != JournalWorkRole.EditorInChief || !WorkspaceService.CanOpen(WorkspaceSection.Decisions)) return;
        _revisionDecisionOpen = true;
        bool decisionChanged=false;
        try
        {
            await RevisionWorkspaceHost.OpenAsync(this, articleId, true, () => decisionChanged = true);
        }
        finally { _revisionDecisionOpen = false; if (!IsDisposed&&decisionChanged) LoadData(); }
    }
}
