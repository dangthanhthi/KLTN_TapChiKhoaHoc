using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmGiaHanPhanBienDialog : Form, IReviewMonitoringView
{
    private readonly PhanCongPhanBien _pc;
    private readonly string _articleTitle;
    private DateTime _currentDeadline;
    private readonly int? _actor=AuthService.CurrentUser?.MaNguoiDung;
    private readonly long _session=JournalApiClient.CurrentSessionGeneration;
    private readonly JournalWorkRole _role=AuthService.CurrentWorkRole;
    private bool _saving,_changed,_writingBatch,_writeAttempted;
    private ReviewMonitoringPresenter? _presenter;
    private ReviewMonitoringSnapshot? _monitoringSnapshot;
    private ReviewMonitoringRecovery _recovery;
    private string? _error,_outcome;
    private DateTime? _requestedDeadline;
    private string? _requestedReason;
    private Task _extensionLoadTask=Task.CompletedTask;
    private Task _extensionSaveTask=Task.CompletedTask;
    private sealed record DeadlineBatch(ReviewMonitoringSnapshot Snapshot,int[] Ids,DateTime Deadline,string Reason,Guid RequestId);
    private DeadlineBatch? _batchPending;
    private readonly HashSet<int> _selectedExtensionIds=new();
    private DataGridView _overdueGrid=new();
    private CheckBox _chooseAllOverdue=new();
    private bool _bindingExtensionList;
    private readonly QL_TapChi_WinForms.UI.Components.ModernButton _reloadExtension=new();
    private readonly QL_TapChi_WinForms.UI.Components.ModernButton _retryExtension=new();

    public DateTime NewDeadline=>dtpNewDeadline.Value.Date;
    public string ExtensionReason=>txtReason.Text.Trim();
    public bool ParentRefreshRequired=>_changed||_writeAttempted;
    public int? SelectedAssignmentId=>_monitoringSnapshot?.Assignments.Any(a=>a.AssignmentId==_pc.MaPhanCong)==true?_pc.MaPhanCong:null;
    public ReviewMonitoringDraft Draft=>new(_monitoringSnapshot?.Assignments.SingleOrDefault(a=>a.AssignmentId==_pc.MaPhanCong)?.ResponseDue,NewDeadline,ExtensionReason);
    public event EventHandler? ReloadRequested {add{} remove{}}
    public event EventHandler? RemindRequested {add{} remove{}}
    public event EventHandler? ExtendResponseRequested {add{} remove{}}
    public event EventHandler? ExtendReviewRequested {add{} remove{}}
    public event EventHandler? ReplaceWithReserveRequested {add{} remove{}}
    public event EventHandler? RetryRequested {add{} remove{}}

    public FrmGiaHanPhanBienDialog():this(new PhanCongPhanBien()){}
    public FrmGiaHanPhanBienDialog(PhanCongPhanBien pc,string? articleTitle=null)
    {
        ArgumentNullException.ThrowIfNull(pc);
        _pc=new(){MaPhanCong=pc.MaPhanCong,MaBaiBao=pc.MaBaiBao,MaNguoiDung=pc.MaNguoiDung,SoVong=pc.SoVong,TenPhanBien=pc.TenPhanBien,TrangThai=pc.TrangThai,TieuDeBaiBao=pc.TieuDeBaiBao,HanHoanThanh=pc.HanHoanThanh};
        _articleTitle=string.IsNullOrWhiteSpace(articleTitle)?pc.TieuDeBaiBao??"":articleTitle;
        _currentDeadline=pc.HanHoanThanh?.Date??default;
        InitializeComponent();
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        if(QL_TapChi_WinForms.UI.UiDesignMode.IsActive)return;
        QL_TapChi_WinForms.UI.Styles.WorkflowHeaderPresentation.RemoveReload(_reloadExtension);
        _reloadExtension.Name="reloadExtension";_retryExtension.Name="retryExtension";
        pnlFooter.Controls.Add(_reloadExtension);pnlFooter.Controls.Add(_retryExtension);
        ConfigureBatchExtensionControls();
        ConfigureDialogLayout();
        btnPlus7.Click+=(_,_)=>AddDays(7);btnPlus15.Click+=(_,_)=>AddDays(15);btnPlus30.Click+=(_,_)=>AddDays(30);
        txtReason.TextChanged+=(_,_)=>UpdateConfirmAvailability();dtpNewDeadline.ValueChanged+=(_,_)=>UpdateDaysAddedLabel();
        btnConfirm.Click+=(_,_)=>_extensionSaveTask=SaveExtensionAsync(false);
        _retryExtension.Click+=(_,_)=>_extensionSaveTask=SaveExtensionAsync(true);
        _reloadExtension.Click+=(_,_)=>{if(!_saving&&_recovery!=ReviewMonitoringRecovery.RetryPending&&_presenter!=null)_extensionLoadTask=_presenter.LoadAsync();};
        btnCancel.Click+=(_,_)=>{DialogResult=_changed?DialogResult.OK:DialogResult.Cancel;Close();};
        FormClosing+=(_,e)=>{if(_writingBatch)e.Cancel=true;else if(_changed)DialogResult=DialogResult.OK;};
        LanguageService.OnLanguageChanged+=OnExtensionLanguageChanged;
        AuthService.OnRoleModeChanged+=RefreshExtensionScope;JournalApiClient.OnSessionExpired+=RefreshExtensionScope;
        Disposed+=(_,_)=>{_presenter?.Dispose();LanguageService.OnLanguageChanged-=OnExtensionLanguageChanged;AuthService.OnRoleModeChanged-=RefreshExtensionScope;JournalApiClient.OnSessionExpired-=RefreshExtensionScope;};
        dtpNewDeadline.MinDate=TimeZoneHelper.VietnamToday.AddDays(1);dtpNewDeadline.MaxDate=TimeZoneHelper.VietnamToday.AddDays(365);
        dtpNewDeadline.Value=SuggestedDate();txtReason.Text="";
        ApplyLanguage();
        Shown+=(_,_)=>{if(_pc.MaBaiBao<=0||!ScopeCurrent())return;_presenter=new(this,_pc.MaBaiBao);_extensionLoadTask=_presenter.LoadAsync();};
    }
    private bool ScopeCurrent()=>_actor.HasValue&&_actor==AuthService.CurrentUser?.MaNguoiDung&&_session==JournalApiClient.CurrentSessionGeneration&&_role==AuthService.CurrentWorkRole&&_role is JournalWorkRole.Editor or JournalWorkRole.EditorInChief;
    private DateTime SuggestedDate()=>new(Math.Clamp((_currentDeadline>TimeZoneHelper.VietnamToday?_currentDeadline:TimeZoneHelper.VietnamToday).AddDays(15).Ticks,dtpNewDeadline.MinDate.Ticks,dtpNewDeadline.MaxDate.Ticks));
    public void BindSnapshot(ReviewMonitoringSnapshot snapshot,bool preserveDraft=false)
    {
        var assignment=snapshot.Assignments.SingleOrDefault(a=>a.AssignmentId==_pc.MaPhanCong);
        if(!ScopeCurrent()||!ReviewMonitoringService.IsCurrent(snapshot)||snapshot.ArticleId!=_pc.MaBaiBao||snapshot.Round!=_pc.SoVong||assignment?.ReviewerId!=_pc.MaNguoiDung)
        {ClearSnapshot();SetError(LanguageService.CurrentLanguage=="en"?"The article, reviewer or round no longer matches.":"Dữ liệu không còn khớp bài, chuyên gia hoặc vòng đã mở.");return;}
        _monitoringSnapshot=snapshot;_currentDeadline=assignment.CompletionDue?.Date??default;
        BindOverdueAssignments();
        if(!preserveDraft&&!_requestedDeadline.HasValue)dtpNewDeadline.Value=SuggestedDate();
        RenderAssignmentInfo();UpdateDaysAddedLabel();UpdateConfirmAvailability();ArrangeDialog();
    }
    public void ClearSnapshot(){ClearExtensionInputError();_monitoringSnapshot=null;_currentDeadline=default;_selectedExtensionIds.Clear();BindOverdueAssignments();UpdateConfirmAvailability();RenderAssignmentInfo();}
    public void SetBusy(bool busy){_saving=busy;UseWaitCursor=busy;UpdateConfirmAvailability();}
    public void SetRecovery(ReviewMonitoringRecovery recovery){_recovery=recovery;UpdateConfirmAvailability();}
    public void SetError(string? message){_error=message;ApplyLanguage();}
    public void SetOutcome(string? message)
    {
        _outcome=null;
        if(message!=null)
        {
            var item=_monitoringSnapshot?.Assignments.SingleOrDefault(a=>a.AssignmentId==_pc.MaPhanCong);
            bool exact=_requestedDeadline.HasValue&&item?.CompletionDue?.Date==_requestedDeadline.Value.Date
                &&_monitoringSnapshot!.Events.Any(e=>e.AssignmentId==_pc.MaPhanCong&&e.Action=="ExtendReview"&&e.Reason==_requestedReason);
            if(exact){_changed=true;_outcome=LanguageService.CurrentLanguage=="en"?"Deadline saved. The reviewer notification is recorded; email is queued.":"Đã lưu hạn mới và ghi nhận thông báo cho chuyên gia; email được xếp chờ gửi.";}
            else _error=LanguageService.CurrentLanguage=="en"?"The updated deadline is not confirmed. Refresh to check.":"Chưa xác nhận được hạn mới. Làm mới để kiểm tra.";
        }
        ApplyLanguage();
    }
    private async Task SaveExtensionAsync(bool retry)
    {
        if(_saving||_presenter==null||!ScopeCurrent())return;
        if(retry){if(_recovery!=ReviewMonitoringRecovery.RetryPending||_batchPending==null)return;}
        else
        {
            UpdateConfirmAvailability();if(!btnConfirm.Enabled||_monitoringSnapshot==null)return;
            if(!ValidateExtensionInput())return;
            _batchPending=new(_monitoringSnapshot,_selectedExtensionIds.OrderBy(id=>id).ToArray(),NewDeadline,ExtensionReason,Guid.NewGuid());
        }
        var command=_batchPending!;_requestedDeadline=command.Deadline;_requestedReason=command.Reason;_writingBatch=true;_writeAttempted=true;SetBusy(true);SetError(null);
        try
        {
            var result=retry?await ReviewMonitoringService.RetryOverdueBatchAsync(command.Snapshot,command.Ids,command.Deadline,command.Reason,command.RequestId)
                :await ReviewMonitoringService.ExtendOverdueBatchAsync(command.Snapshot,command.Ids,command.Deadline,command.Reason,command.RequestId);
            if(IsDisposed||!ScopeCurrent())return;
            if(!result.Success)
            {
                if(!result.OutcomeUncertain)_batchPending=null;
                SetRecovery(result.OutcomeUncertain?ReviewMonitoringRecovery.RetryPending:result.ReloadRequired?ReviewMonitoringRecovery.ReloadRequired:ReviewMonitoringRecovery.None);
                SetError(result.Error);QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, result.Error, true);return;
            }
            _batchPending=null;_recovery=ReviewMonitoringRecovery.None;_changed=true;_selectedExtensionIds.Clear();BindSnapshot(result.Snapshot!);
            _outcome=LanguageService.CurrentLanguage=="en"?$"Deadline saved for {command.Ids.Length} selected reviewer(s). Notifications recorded; email queued.":$"Đã gia hạn {command.Ids.Length} chuyên gia phản biện đã chọn. Đã ghi nhận thông báo; email được xếp chờ gửi.";
            _error=null;ApplyLanguage();QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _outcome);
        }
        catch(Exception)
        {if(!IsDisposed&&ScopeCurrent()){SetRecovery(ReviewMonitoringRecovery.RetryPending);SetError(LanguageService.CurrentLanguage=="en"?"Outcome not confirmed. Retry the same request.":"Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.");QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _error, true);}}
        finally{_writingBatch=false;if(!IsDisposed)SetBusy(false);}
    }
    private void RefreshExtensionScope()
    {
        if(IsDisposed)return;if(InvokeRequired){BeginInvoke((Action)RefreshExtensionScope);return;}
        if(!ScopeCurrent()){_batchPending=null;_requestedReason=null;_requestedDeadline=null;_selectedExtensionIds.Clear();_monitoringSnapshot=null;txtReason.Clear();BindOverdueAssignments();}
        UpdateConfirmAvailability();
    }
    private void AddDays(int days)
    {
        if(_saving||_recovery!=ReviewMonitoringRecovery.None)return;
        var date=(_currentDeadline>TimeZoneHelper.VietnamToday?_currentDeadline:TimeZoneHelper.VietnamToday).AddDays(days);
        dtpNewDeadline.Value=new DateTime(Math.Clamp(date.Ticks,dtpNewDeadline.MinDate.Ticks,dtpNewDeadline.MaxDate.Ticks));
    }
    private void RenderAssignmentInfo()
    {
        bool en=LanguageService.CurrentLanguage=="en";
        lblArticleInfo.Text=(en?"Article: ":"Bản thảo: ")+$"JST-{_pc.MaBaiBao:D4} · {_monitoringSnapshot?.Title??_articleTitle}";
        lblReviewerInfo.Text=(en?"Review round ":"Vòng phản biện ")+_pc.SoVong;
        int days=(_currentDeadline-TimeZoneHelper.VietnamToday).Days;
        lblCurrentDeadline.Text=_monitoringSnapshot==null?(en?"Waiting for the current assignment list.":"Chưa đọc được danh sách phân công hiện tại."):_overdueGrid.Rows.Count==0?(en?"No eligible overdue reviewers in this round.":"Không có chuyên gia quá hạn đủ điều kiện gia hạn ở vòng này."):(en?$"{_overdueGrid.Rows.Count} overdue reviewer(s), {_selectedExtensionIds.Count} selected.":$"{_overdueGrid.Rows.Count} chuyên gia quá hạn, đã chọn {_selectedExtensionIds.Count} người.");
        lblCurrentDeadline.ForeColor=_currentDeadline!=default&&days<=0?Color.FromArgb(185,28,28):Color.FromArgb(30,41,59);
    }
    private void UpdateDaysAddedLabel()
    {
        bool en=LanguageService.CurrentLanguage=="en";
        lblDaysAdded.Text=en?$"New deadline for {_selectedExtensionIds.Count} selected reviewer(s).":$"Áp dụng cho {_selectedExtensionIds.Count} chuyên gia phản biện đã chọn.";
        lblDaysAdded.ForeColor=Color.FromArgb(71,85,105);UpdateConfirmAvailability();
    }
    private bool ValidateExtensionInput()
    {
        bool en=LanguageService.CurrentLanguage=="en";
        if(_selectedExtensionIds.Count==0){ShowExtensionInputError(_overdueGrid,en?"Select at least one reviewer.":"Chọn ít nhất một chuyên gia cần gia hạn.");return false;}
        if(NewDeadline<=TimeZoneHelper.VietnamToday||NewDeadline>TimeZoneHelper.VietnamToday.AddDays(365))
        {ShowExtensionInputError(dtpNewDeadline,en?"Choose a deadline after today and within 365 days.":"Chọn hạn sau hôm nay, không quá 365 ngày tới.");return false;}
        if(_selectedExtensionIds.Any(id=>!_monitoringSnapshot!.Assignments.Any(a=>a.AssignmentId==id&&IsOverdueExtendable(a)&&(!a.ResponseDue.HasValue||NewDeadline>=a.ResponseDue.Value.Date.AddDays(3))&&(!a.CompletionDue.HasValue||NewDeadline>a.CompletionDue.Value.Date))))
        {ShowExtensionInputError(dtpNewDeadline,en?"The new deadline must extend every selected review and be at least 3 days after the response deadline.":"Hạn mới phải sau hạn cũ của các chuyên gia đã chọn và sau hạn phản hồi ít nhất 3 ngày.");return false;}
        if(ExtensionReason.Length is <10 or >2000){ShowExtensionInputError(txtReason,en?"Enter a reason of 10–2000 characters.":"Nhập lý do từ 10 đến 2000 ký tự.");return false;}
        ClearExtensionInputError();return true;
    }
    private void UpdateConfirmAvailability()
    {
        if(IsDisposed)return;
        bool current=ScopeCurrent()&&_monitoringSnapshot!=null&&ReviewMonitoringService.IsCurrent(_monitoringSnapshot);
        bool canManage=current&&ReviewMonitoringService.GetPermissions(_monitoringSnapshot).CanManage&&_monitoringSnapshot!.Access.CanExtendOverdueBatch;
        bool selectedValid=current&&_selectedExtensionIds.Count>0&&_selectedExtensionIds.All(id=>_monitoringSnapshot!.Assignments.Any(a=>a.AssignmentId==id&&IsOverdueExtendable(a)
            &&(!a.ResponseDue.HasValue||NewDeadline>=a.ResponseDue.Value.Date.AddDays(3))&&(!a.CompletionDue.HasValue||NewDeadline>a.CompletionDue.Value.Date)));
        btnConfirm.Enabled=canManage&&!_saving&&_recovery==ReviewMonitoringRecovery.None&&_monitoringSnapshot!.Assignments.Any(IsOverdueExtendable);
        bool editable=!_saving&&_recovery==ReviewMonitoringRecovery.None&&canManage&&_monitoringSnapshot!.Assignments.Any(IsOverdueExtendable);
        _overdueGrid.Enabled=_chooseAllOverdue.Enabled=editable;
        txtReason.ReadOnly=!editable;dtpNewDeadline.Enabled=editable;btnPlus7.Enabled=btnPlus15.Enabled=btnPlus30.Enabled=editable;
        btnCancel.Enabled=!_writingBatch;_reloadExtension.Enabled=!_saving&&ScopeCurrent()&&_recovery!=ReviewMonitoringRecovery.RetryPending;
        _retryExtension.Visible=_recovery==ReviewMonitoringRecovery.RetryPending;_retryExtension.Enabled=!_saving&&current;
    }
    private void OnExtensionLanguageChanged(){ClearExtensionInputError();ApplyLanguage();}
    private void ApplyLanguage()
    {
        if(IsDisposed)return;
        bool en=LanguageService.CurrentLanguage=="en";
        Text=en?"Extend review deadline":"Gia hạn thời gian phản biện";lblTitle.Text=Text;
        string? blocked=_monitoringSnapshot==null?null:ReviewMonitoringService.GetPermissions(_monitoringSnapshot).BlockReason;
        if(_monitoringSnapshot is {Access.CanExtendOverdueBatch:false}&&_role==JournalWorkRole.Editor)
            blocked=en?"The system does not support batch extensions yet. Use individual extensions in review monitoring.":"Hệ thống chưa hỗ trợ gia hạn đồng loạt. Có thể gia hạn từng chuyên gia trong Theo dõi phản biện.";
        lblSub.Text=_error??(_recovery==ReviewMonitoringRecovery.RetryPending?(en?"Outcome not confirmed. Retry the same request.":"Kết quả chưa được xác nhận. Bấm Thử lại để kiểm tra yêu cầu vừa gửi."):_recovery==ReviewMonitoringRecovery.ReloadRequired?(en?"Dossier changed. Close and reopen the dossier before continuing.":"Hồ sơ đã thay đổi. Đóng và mở lại hồ sơ để tiếp tục."):_outcome??blocked??"");
        lblSub.ForeColor=_error==null?Color.FromArgb(71,85,105):Color.FromArgb(153,27,27);
        lblQuickChoice.Text=en?"Extend by:":"Thêm thời gian:";lblNewDeadline.Text=en?"New review deadline:":"Hạn nộp phiếu đánh giá mới:";
        lblReason.Text=en?"Reason:":"Lý do gia hạn:";
        lblSub.Visible=!string.IsNullOrWhiteSpace(lblSub.Text);
        btnConfirm.Text=en?"Save extension":"Lưu gia hạn";btnCancel.Text=en?"Close":"Đóng";
        btnPlus7.Text=en?"+7 days":"+7 ngày";btnPlus15.Text=en?"+15 days":"+15 ngày";btnPlus30.Text=en?"+30 days":"+30 ngày";
        _reloadExtension.Text=en?"Refresh":"Làm mới";_retryExtension.Text=en?"Retry":"Thử lại";
        LocalizeExtensionGrid();
        RenderAssignmentInfo();UpdateDaysAddedLabel();ArrangeDialog();
    }
}
