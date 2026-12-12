using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private int _articleContextId;
    private int _articleContextVersion;
    private Task _articleContextTask = Task.CompletedTask;
    private RevisionDecisionSnapshot? _selectedRevisionDecision;
    private RereviewPackageSnapshot? _selectedRereviewPackage;
    private RereviewAssignmentSnapshot? _selectedRereviewAssignment;
    private Label? _articleContextNotice;
    private string? _articleContextError;
    private bool _articleContextLoading;

    private void ResetArticleContext()
    {
        _articleContextVersion++; _articleContextId=0;
        _selectedRevisionDecision=null;_selectedRereviewPackage=null;_selectedRereviewAssignment=null;
        _articleContextError=null;_articleContextLoading=false;
    }

    private void ApplySelectedArticleContext()
    {
        bool selected=CanUseSelectedArticle();
        if(_currentSection!=WorkspaceSection.Revisions||!selected)
        {
            if(_articleContextId!=0)ResetArticleContext();
            if(_articleContextNotice!=null)_articleContextNotice.Visible=false;
            if(_currentSection==WorkspaceSection.Revisions)
            {
                btnDetail.Visible=false;
                btnDetail.Enabled=false;
                if(_revisionProposalButton!=null)_revisionProposalButton.Visible=false;
                if(_rereviewPackageButton!=null)_rereviewPackageButton.Visible=false;
                if(_rereviewAssignmentButton!=null)_rereviewAssignmentButton.Visible=false;
            }
            if(_currentSection==WorkspaceSection.Copyediting&&_productionButton!=null)
            {
                _productionButton.Visible=false;
                _productionButton.Enabled=selected&&!_openingProduction;
            }
            if(_currentSection==WorkspaceSection.Published)btnDetail.Visible=false;
            if (!selected && WorkspaceService.CanOpen(_currentSection??WorkspaceSection.Intake))
            {
                EnsureArticleContextNotice();
                bool hintEnglish=LanguageService.CurrentLanguage=="en";
                _articleContextNotice!.Text=_loadingArticles?(hintEnglish?"Loading dossier…":"Đang tải hồ sơ…")
                    :_articleLoadFailed?(hintEnglish?"Unable to load actions for this article.":"Chưa tải được thao tác cho bài này.")
                    :"";
                _articleContextNotice.Visible=!string.IsNullOrWhiteSpace(_articleContextNotice.Text);
            }
            return;
        }
        var article=(BaiBao)dgvArticles.CurrentRow!.Tag!;
        if(article.MaBaiBao!=_articleContextId)
        {
            ResetArticleContext();_articleContextId=article.MaBaiBao;
            if(article.HasRevisionSubmission)_articleContextTask=ReadSelectedArticleContextAsync(article.MaBaiBao);
        }
        bool current=_selectedRevisionDecision!=null&&RevisionDecisionService.IsCurrent(_selectedRevisionDecision);
        var decision=current?_selectedRevisionDecision:null;
        var package=_selectedRereviewPackage is {} p&&RereviewPackageService.IsCurrent(p)?p:null;
        var assignment=_selectedRereviewAssignment is {} a&&RereviewAssignmentService.IsCurrent(a)?a:null;
        bool proposal=decision?.Access.CanView==true&&(decision.Access.CanSaveProposal||decision.Access.CanSubmit||decision.Proposal!=null||decision.History.Count>0);
        bool prepare=package?.Access.CanView==true&&(package.Access.CanUpload||package.Package!=null);
        bool assign=assignment?.Access.CanView==true&&(assignment.Access.CanPropose||assignment.Access.CanInvite||assignment.Access.CanMonitor||assignment.Plan!=null);
        bool en=LanguageService.CurrentLanguage=="en";
        bool knownRereview = WorkflowListService.IsCurrent(article.WorkflowState)
            && article.WorkflowState!.Cases.Any(c => (int)c is >= 147 and <= 153);
        bool rereview = knownRereview || decision?.RereviewRequired == true && (prepare || assign);
        if (_revisionProposalButton != null) { _revisionProposalButton.Visible = false; _revisionProposalButton.Enabled = false; }
        if (_rereviewAssignmentButton != null) { _rereviewAssignmentButton.Visible = false; _rereviewAssignmentButton.Enabled = false; }
        if (_rereviewPackageButton != null)
        {
            _rereviewPackageButton.Visible = false;
            _rereviewPackageButton.Enabled = rereview && !_rereviewPackageOpening && !_rereviewAssignmentOpening;
            _rereviewPackageButton.Text = en ? "Re-review" : "Tái phản biện";
        }
        btnDetail.Text = en ? "Open manuscript" : "Mở bài báo";
        btnDetail.Visible = false;
        var primary = rereview && (assign || prepare) ? _rereviewPackageButton : btnDetail;
        foreach(var button in new[]{btnDetail,_revisionProposalButton,_rereviewPackageButton,_rereviewAssignmentButton})
            if(button!=null){if(button==primary)ApplyPrimaryStyle(button);else ApplySecondaryStyle(button);}
        EnsureArticleContextNotice();
        _articleContextNotice!.Text=_articleContextLoading?(en?"Loading available actions…":"Đang tải thao tác cho bài đã chọn…")
            :_articleContextError!=null?(en?"Unable to load actions for this article.":"Chưa tải được thao tác cho bài này."):"";
        _articleContextNotice.Visible=!string.IsNullOrEmpty(_articleContextNotice.Text);
        ArrangeReceivedArticleLayout();
    }

    private void EnsureArticleContextNotice()
    {
        if(_articleContextNotice!=null)return;
        _articleContextNotice=new Label{Name="lblArticleActionRead",AutoSize=false,Font=UITheme.FontBody,ForeColor=UITheme.TextSecondary};
        pnlFooter.Controls.Add(_articleContextNotice);
    }

    private async Task ReadSelectedArticleContextAsync(int id)
    {
        int version=_articleContextVersion;long session=JournalApiClient.CurrentSessionGeneration;
        int? actor=AuthService.CurrentUser?.MaNguoiDung;var role=AuthService.CurrentWorkRole;
        bool Current()=>!IsDisposed&&version==_articleContextVersion&&_articleContextId==id
            &&CanUseSelectedArticle()&&(dgvArticles.CurrentRow?.Tag as BaiBao)?.MaBaiBao==id
            &&session==JournalApiClient.CurrentSessionGeneration&&actor==AuthService.CurrentUser?.MaNguoiDung&&role==AuthService.CurrentWorkRole;
        _articleContextLoading=true;
        async Task<bool> StillCurrentAsync()
        {
            bool current=false;
            await QL_TapChi_WinForms.UI.Workflow.RereviewPackageHost.OnUiAsync(this,()=>current=Current());
            return current;
        }
        try
        {
            await Task.Delay(150);
            if(!await StillCurrentAsync())return;
            var decision=await Task.Run(()=>RevisionDecisionService.Read(id));
            if(!await StillCurrentAsync())return;
            await QL_TapChi_WinForms.UI.Workflow.RereviewPackageHost.OnUiAsync(this,()=>{
                if(!Current())return;
                if(!decision.Success||decision.Snapshot==null)_articleContextError=decision.Error??"Read unavailable";
                else _selectedRevisionDecision=decision.Snapshot;
            });
            if(!decision.Success||decision.Snapshot==null)return;
            if(!decision.Snapshot.RereviewRequired)return;
            var package=await Task.Run(()=>RereviewPackageService.Read(id));
            if(!await StillCurrentAsync())return;
            await QL_TapChi_WinForms.UI.Workflow.RereviewPackageHost.OnUiAsync(this,()=>{
                if(!Current())return;
                if(!package.Success||package.Snapshot==null)_articleContextError=package.Error??"Read unavailable";
                else _selectedRereviewPackage=package.Snapshot;
            });
            if(!package.Success||package.Snapshot==null)return;
            // An already invited roster remains viewable when the live package is no longer
            // replaceable/current. Its own scoped API permissions decide whether to monitor or act.
            var assignment=await Task.Run(()=>RereviewAssignmentService.Read(id));
            await QL_TapChi_WinForms.UI.Workflow.RereviewPackageHost.OnUiAsync(this,()=>{
                if(!Current())return;
                if(!assignment.Success||assignment.Snapshot==null)_articleContextError=assignment.Error??"Read unavailable";
                else _selectedRereviewAssignment=assignment.Snapshot;
            });
        }
        catch(Exception){await QL_TapChi_WinForms.UI.Workflow.RereviewPackageHost.OnUiAsync(this,()=>{if(Current())_articleContextError="Read unavailable";});}
        finally
        {
            await QL_TapChi_WinForms.UI.Workflow.RereviewPackageHost.OnUiAsync(this,()=>{
                if(!Current())return;
                _articleContextLoading=false;UpdateSectionPresentation();
            });
        }
    }
}
