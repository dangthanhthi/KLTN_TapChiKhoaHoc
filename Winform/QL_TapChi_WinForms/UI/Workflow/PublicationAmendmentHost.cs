using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
namespace QL_TapChi_WinForms.UI.Workflow;
internal static class PublicationAmendmentHost
{
 internal static async Task<bool> OpenAsync(Control owner,int id,Action? changed=null)
 {
  if(!ThesisUiScope.ExtensionsEnabled||owner.IsDisposed||id<=0||!(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.ExtensionsEnabled && PublicationAmendmentService.CanOpen))return false;
  var actor=AuthService.CurrentUser?.MaNguoiDung;var role=AuthService.CurrentWorkRole;long session=JournalApiClient.CurrentSessionGeneration;
  var read=await Task.Run(()=>PublicationAmendmentService.Read(id));bool opened=false;
  await RereviewPackageHost.OnUiAsync(owner,()=>{
   if(owner.IsDisposed||actor!=AuthService.CurrentUser?.MaNguoiDung||role!=AuthService.CurrentWorkRole||session!=JournalApiClient.CurrentSessionGeneration)return;
   if(!read.Success||!PublicationAmendmentService.GetPermissions(read.Snapshot).CanView){MessageBox.Show(owner,read.Error??read.Snapshot?.Access.BlockReason,LanguageService.CurrentLanguage=="en"?"Post-publication amendment":"Đính chính / thu hồi",MessageBoxButtons.OK,MessageBoxIcon.Information);return;}
   using var form=new FrmDinhChinhThuHoi();using var presenter=new PublicationAmendmentPresenter(form,id,read.Snapshot);form.Shown+=async(_,_)=>await presenter.LoadAsync();form.ShowDialog(owner.FindForm());opened=true;
   if(!owner.IsDisposed&&actor==AuthService.CurrentUser?.MaNguoiDung&&role==AuthService.CurrentWorkRole&&session==JournalApiClient.CurrentSessionGeneration&&presenter.ParentRefreshRequired)changed?.Invoke();
  });return opened;
 }
}
