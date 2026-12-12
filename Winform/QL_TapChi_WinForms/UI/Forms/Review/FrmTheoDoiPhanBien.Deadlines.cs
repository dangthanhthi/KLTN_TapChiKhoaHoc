using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmTheoDoiPhanBien
{
    private readonly Button _batchExtendButton=new QL_TapChi_WinForms.UI.Components.ActionButton(){Name="batchExtendOverdue",AutoSize=false};
    internal bool ParentRefreshRequired {get;private set;}
    private static bool IsBatchOverdue(ReviewMonitoringAssignment item)=>item.Access.CanExtendReview&&!item.HasEvaluation
        &&item.Status is "Đồng ý phản biện" or "Đang đánh giá"&&item.CompletionDue.HasValue&&item.CompletionDue.Value.Date<TimeZoneHelper.VietnamToday;
    private void ConfigureBatchExtensionEntry()
    {
        flpFilters.Controls.Add(_batchExtendButton);
        _batchExtendButton.Click+=(_,_)=>OpenBatchExtension();UpdateBatchExtensionEntry();
    }
    private void UpdateBatchExtensionEntry()
    {
        _batchExtendButton.Text=LanguageService.CurrentLanguage=="en"?"Extend overdue reviews":"Gia hạn phản biện quá hạn";
        _batchExtendButton.Visible=_snapshot!=null&&_snapshot.Access.CanExtendOverdueBatch&&ReviewMonitoringService.GetPermissions(_snapshot).CanManage&&_snapshot.Assignments.Any(IsBatchOverdue);
        _batchExtendButton.Enabled=!_isBusy&&_recovery==ReviewMonitoringRecovery.None;
    }
    private void OpenBatchExtension()
    {
        var source=_snapshot;
        if(_isBusy||_recovery!=ReviewMonitoringRecovery.None||source==null||!source.Access.CanExtendOverdueBatch||!ReviewMonitoringService.GetPermissions(source).CanManage)return;
        var anchor=source.Assignments.FirstOrDefault(IsBatchOverdue);if(anchor==null)return;
        using var dialog=new FrmGiaHanPhanBienDialog(new PhanCongPhanBien{MaPhanCong=anchor.AssignmentId,MaBaiBao=source.ArticleId,MaNguoiDung=anchor.ReviewerId,SoVong=source.Round,TenPhanBien=anchor.Name,HanHoanThanh=anchor.CompletionDue,TieuDeBaiBao=source.Title,TrangThai=anchor.Status});
        dialog.ShowDialog(this);
        if(dialog.ParentRefreshRequired)ParentRefreshRequired=true;
        if(!IsDisposed&&ReviewMonitoringService.IsCurrent(source)&&dialog.ParentRefreshRequired)ReloadRequested?.Invoke(this,EventArgs.Empty);
    }
}
