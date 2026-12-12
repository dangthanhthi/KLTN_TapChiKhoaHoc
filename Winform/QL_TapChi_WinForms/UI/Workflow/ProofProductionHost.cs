using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
namespace QL_TapChi_WinForms.UI.Workflow;
internal static class ProofProductionHost
{
    internal static async Task<bool> OpenAsync(Control owner,int articleId,Action? changed=null)
    {
        if(owner.IsDisposed||articleId<=0||!ProofProductionService.CanOpen)return false;
        var actor=AuthService.CurrentUser?.MaNguoiDung;var role=AuthService.CurrentWorkRole;long session=JournalApiClient.CurrentSessionGeneration;
        bool Current()=>!owner.IsDisposed&&actor==AuthService.CurrentUser?.MaNguoiDung&&role==AuthService.CurrentWorkRole&&session==JournalApiClient.CurrentSessionGeneration;
        var read=await Task.Run(()=>ProofProductionService.Read(articleId));bool opened=false;
        await RereviewPackageHost.OnUiAsync(owner,()=>{
            if(!Current())return;
            if(!read.Success||!ProofProductionService.GetPermissions(read.Snapshot).CanView){MessageBox.Show(owner,read.Error??read.Snapshot?.Access.BlockReason,LanguageService.CurrentLanguage=="en"?"Production and proofs":"Chế bản và Bản in thử",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
            using var form=new FrmCheBanBanInThu();using var presenter=new ProofProductionPresenter(form,articleId,read.Snapshot);
            form.Shown+=async(_,_)=>await presenter.LoadAsync();form.ShowDialog(owner.FindForm());opened=true;
   if(!owner.IsDisposed&&actor==AuthService.CurrentUser?.MaNguoiDung&&role==AuthService.CurrentWorkRole&&session==JournalApiClient.CurrentSessionGeneration&&presenter.ParentRefreshRequired)changed?.Invoke();
        });return opened;
    }
}
