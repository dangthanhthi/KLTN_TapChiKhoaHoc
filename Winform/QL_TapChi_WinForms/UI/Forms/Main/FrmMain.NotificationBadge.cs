using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmMain
{
    private long _notificationBadgeRequest;
    private long _notificationMutationRequest;
    private NguoiDungService.SelfProfilePin? _displayedNotificationPin;
    private bool _notificationBadgeUnavailable;

    private async void OnNotificationDataCommandCompleted()
    {
        var pin = new NguoiDungService.SelfProfilePin();
        long request = Interlocked.Increment(ref _notificationMutationRequest);
        try
        {
            // Several requests can belong to one action. Re-read once after the final response.
            await Task.Delay(300).ConfigureAwait(false);
            if (IsDisposed || !IsHandleCreated || !pin.IsCurrent
                || request != Interlocked.Read(ref _notificationMutationRequest)) return;
            NotificationService.InvalidateCache();
            UpdateNotificationBadge(forceRefresh: true);
        }
        catch (InvalidOperationException) { /* The window may close during dispatch. */ }
    }

    private async Task RefreshWorkspaceIndependentlyAsync()
    {
        try { await RefreshVisibleWorkspaceAsync(); }
        catch { /* A workspace reports its own read error; the bell still checks for changes. */ }
    }

    private string NotificationBadgeHint()=>_notificationBadgeUnavailable
        ?LanguageService.CurrentLanguage=="en"?"Notifications could not be loaded. Open the bell to try again.":"Chưa tải được thông báo. Bấm chuông để thử lại."
        :LanguageService.CurrentLanguage=="en"?"Work notifications":"Thông báo công việc";

    private void UpdateNotificationBadge(bool forceRefresh)
    {
        if(QL_TapChi_WinForms.UI.UiDesignMode.IsActive||IsDisposed||!IsHandleCreated)return;
        if(InvokeRequired)
        {try{BeginInvoke(new Action(()=>UpdateNotificationBadge(forceRefresh)));}catch(InvalidOperationException){}return;}
        var pin=new NguoiDungService.SelfProfilePin();
        long request=Interlocked.Increment(ref _notificationBadgeRequest);
        if(_displayedNotificationPin?.IsCurrent!=true&&btnNotification!=null)
        {btnNotification.BadgeCount=0;_notificationBadgeUnavailable=false;_ttUser?.SetToolTip(btnNotification,NotificationBadgeHint());}
        _=LoadNotificationBadgeAsync(pin,request,forceRefresh);
    }

    private async Task LoadNotificationBadgeAsync(NguoiDungService.SelfProfilePin pin,long request,bool forceRefresh)
    {
        NotificationService.NotificationSnapshot snapshot;
        try{snapshot=await Task.Run(()=>NotificationService.ReadUnreadSnapshot(forceRefresh));}
        catch{snapshot=new([],"Notifications unavailable");}
        ApplyNotificationBadge(pin,request,snapshot);
    }

    private void ApplyNotificationBadge(NguoiDungService.SelfProfilePin pin,long request,NotificationService.NotificationSnapshot snapshot)
    {
        if(IsDisposed||!IsHandleCreated||!pin.IsCurrent||request!=Interlocked.Read(ref _notificationBadgeRequest)||btnNotification==null)return;
        if(InvokeRequired)
        {try{BeginInvoke(new Action(()=>ApplyNotificationBadge(pin,request,snapshot)));}catch(InvalidOperationException){}return;}
        _displayedNotificationPin=pin;
        _notificationBadgeUnavailable=snapshot.Error!=null;
        btnNotification.BadgeCount=_notificationBadgeUnavailable?0:snapshot.Items.Count(QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesNotification);
        _ttUser?.SetToolTip(btnNotification,NotificationBadgeHint());
    }
}
