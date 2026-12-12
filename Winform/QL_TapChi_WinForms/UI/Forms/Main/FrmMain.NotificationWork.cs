using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;
namespace QL_TapChi_WinForms.UI.Forms;
public partial class FrmMain
{
    private bool _openingWorkNotification;
    private async void OpenNotificationWorkItem(QL_TapChi_WinForms.Services.NotificationItem item)
    {
        bool eic=item.LoaiThongBao=="ScreeningDecision";
        if(IsDisposed||_openingWorkNotification)return;
        if(item.MaBaiBao<=0||!AuthService.IsLoggedIn||(eic?!AuthService.IsActingAsEIC():!AuthService.IsActingAsEditor()))
        {
            MessageBox.Show(this,LanguageService.CurrentLanguage=="en"?"Reopen the dossier in the correct role.":"Mở lại hồ sơ bằng đúng vai trò.",
                Text,MessageBoxButtons.OK,MessageBoxIcon.Information);
            return;
        }
        _openingWorkNotification=true;
        try
        {
            switch(item.LoaiThongBao)
            {
                case "ScreeningDecision":
                    using(var form=new FrmDuyetSoDuyetBaiBao())using(var presenter=new ScreeningDecisionPresenter(form,item.MaBaiBao))
                    {form.Shown+=async(_,_)=>await presenter.LoadAsync();form.ShowDialog(this);}break;
                case "ReviewPreparation":
                    if(!ReviewPreparationService.CanOpen)return;
                    using(var form=new FrmChuanBiPhanBien())using(var presenter=new ReviewPreparationPresenter(form,item.MaBaiBao))
                    {form.Shown+=async(_,_)=>await presenter.LoadAsync();form.ShowDialog(this);}break;
                case "RevisionIntake":
                    await RevisionWorkspaceHost.OpenAsync(this,item.MaBaiBao);break;
                case "ReviewProgress":
                case "PhanBienTuChoi":
                    // "Reports are ready" leads to the article's current step (proposal, revision check, supplemental review),
                    // chosen the same way as in the work lists; the monitoring screen stays the fallback.
                    if(item.LoaiThongBao=="ReviewProgress"&&item.Id?.StartsWith("REVIEW_READY_",StringComparison.Ordinal)==true)
                    {
                        var article=await Task.Run(()=>{var b=BaiBaoService.GetBaiBaoById(item.MaBaiBao);if(b!=null)WorkflowListService.EnrichArticles(new[]{b});return b;});
                        if(IsDisposed)return;
                        if(article!=null&&await WorkflowListNavigation.OpenAsync(this,article.MaBaiBao,article.WorkflowState))break;
                    }
                    if(!ReviewMonitoringService.CanOpen)return;
                    using(var form=new FrmTheoDoiPhanBien())using(var presenter=new ReviewMonitoringPresenter(form,item.MaBaiBao))
                    {form.Shown+=async(_,_)=>{await presenter.LoadAsync();if(!form.IsDisposed&&item.MaPhanCong is int assignment)form.SelectAssignment(assignment);};form.ShowDialog(this);}break;
            }
        }
        finally{_openingWorkNotification=false;}
    }
}
