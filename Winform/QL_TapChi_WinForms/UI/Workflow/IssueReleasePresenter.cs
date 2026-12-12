using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class IssueReleasePresenter : IDisposable
{
    private readonly IIssueReleaseView _view;
    private readonly Control _host;
    private readonly int _id;
    private IssueReleaseSnapshot? _snapshot;
    private IssueReleaseSnapshot? _initialSnapshot;
    private IssueReleaseService.Pending? _pending;
    internal bool ParentRefreshRequired {get;private set;}
    private IssueReleaseRecovery _recovery;
    private bool _busy, _disposed;
    private long _generation;
    public IssueReleasePresenter(IIssueReleaseView view,int issueId,IssueReleaseSnapshot? initialSnapshot=null)
    {
        _view=view;_host=view as Control ?? throw new ArgumentException("WinForms control required");
        if(issueId<=0)throw new ArgumentOutOfRangeException(nameof(issueId));_id=issueId;_= _host.Handle;
        _initialSnapshot=initialSnapshot?.IssueId==issueId&&IssueReleaseService.IsCurrent(initialSnapshot)?initialSnapshot:null;
        view.ClearSnapshot();view.SetRecovery(IssueReleaseRecovery.None);
        view.ReloadRequested+=Reload;view.ExecuteRequested+=Save;view.RetryRequested+=Retry;
        view.OpenFileRequested+=OpenFile;view.DownloadFileRequested+=DownloadFile;
        _host.Disposed+=ViewDisposed;AuthService.OnRoleModeChanged+=Invalidate;JournalApiClient.OnSessionExpired+=Invalidate;
    }
    private Task Ui(Action a)=>RereviewPackageHost.OnUiAsync(_host,a);
    private bool Current(long g)=>!_disposed&&!_host.IsDisposed&&g==Interlocked.Read(ref _generation);
    public async Task LoadAsync()
    {
        if(_disposed||_host.IsDisposed||_busy)return;
        if(_host.InvokeRequired){Task? op=null;await Ui(()=>op=LoadAsync());if(op!=null)await op;return;}
        long g=Interlocked.Increment(ref _generation);bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = IssueReleaseRecovery.ReloadRequired;
        if(!preserve){_snapshot=null;_view.ClearSnapshot();}
        _busy=true;_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);
        try {var initial=_initialSnapshot;_initialSnapshot=null;var r=initial!=null&&IssueReleaseService.IsCurrent(initial)?new IssueReleaseResult(true,null,initial):await Task.Run(()=>IssueReleaseService.Read(_id));await Ui(()=>{
            if(!Current(g))return;if(!r.Success){_view.SetError(r.Error);return;}
            if(!IssueReleaseService.IsCurrent(r.Snapshot!)){Invalidate();return;}
            if (_pending != null && _snapshot != null && _snapshot.Revision != r.Snapshot!.Revision)
            {
                _view.SetError(LanguageService.CurrentLanguage == "en"
                    ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                    : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                return;
            }
            preserve = preserve && (_pending != null || _snapshot?.Revision == r.Snapshot!.Revision);
                _snapshot=r.Snapshot;_recovery=_pending==null?IssueReleaseRecovery.None:IssueReleaseRecovery.RetryPending;
            _view.BindSnapshot(_snapshot!,preserve);_view.SetRecovery(_recovery);
        });}catch(Exception ex){await Ui(()=>{if(Current(g))_view.SetError(ex.Message);});}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery);}});}
    }
    public async Task<bool> ExecuteAsync()
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=ExecuteAsync());return op!=null&&await op;}
        if(_disposed||_host.IsDisposed||_busy||_snapshot==null||_recovery!=IssueReleaseRecovery.None)return false;
        if(!IssueReleaseService.IsCurrent(_snapshot)){Invalidate();return false;}
        Action? preparationError = null;
        long g=Interlocked.Read(ref _generation);var s=_snapshot;_busy=true;_view.SetBusy(true);_view.SetError(null);
        try {
            var p=IssueReleaseService.Prepare(s,_view.Draft);
            return Current(g)&&await Dispatch(p,false);
        }catch(Exception ex){await Ui(()=>{if(Current(g)){_view.SetError(ex.Message);preparationError = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery);preparationError?.Invoke();}});}
    }
    public async Task<bool> RetryAsync()
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=RetryAsync());return op!=null&&await op;}
        return !_disposed&&!_busy&&_pending!=null&&await Dispatch(_pending,true);
    }
    private async Task<bool> Dispatch(IssueReleaseService.Pending p,bool retry)
    {
        Action? completion = null;
        if(!IssueReleaseService.IsCurrent(p.Snapshot)){Invalidate();return false;}
        long g=Interlocked.Read(ref _generation);_busy=true;
        await Ui(()=>{if(Current(g)){_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);}});
        if(!Current(g))return false;
        ParentRefreshRequired=true;
        try {var r=await IssueReleaseService.SendAsync(p,retry);bool ok=false;await Ui(()=>{
            if(!Current(g))return;if(!IssueReleaseService.IsCurrent(p.Snapshot)){Invalidate();return;}
            if(!r.Success){_pending=r.OutcomeUncertain?p:null;_recovery=r.OutcomeUncertain?IssueReleaseRecovery.RetryPending:r.ReloadRequired?IssueReleaseRecovery.ReloadRequired:IssueReleaseRecovery.None;
                _view.SetRecovery(_recovery);_view.SetError(r.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, r.Error);return;}
            _pending=null;_snapshot=r.Snapshot;_recovery=IssueReleaseRecovery.None;_view.BindSnapshot(_snapshot!,false);_view.SetRecovery(_recovery);
            bool en=LanguageService.CurrentLanguage=="en";_view.SetOutcome(_snapshot!.Stage switch {
                "Pending"=>en?"Submitted to Editor-in-Chief for approval.":"Đã trình Tổng biên tập xem xét phê duyệt.",
                "Returned"=>en?"Returned for correction.":"Đã trả lại để chỉnh sửa, hoàn thiện.",
                "Approved" when _snapshot.ScheduledAtUtc.HasValue=>en?"Publication scheduled successfully.":"Đã lên lịch hẹn phát hành số tạp chí.",
                "Approved"=>en?"Release approved. Ready for publication.":"Đã phê duyệt phát hành số tạp chí.",
                "Published"=>en?"Issue and articles have been published successfully.":"Đã công bố phát hành chính thức số tạp chí.",
                _=>en?"Operation completed successfully.":"Thao tác đã được thực hiện thành công."});ok=true;
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, "#STC-" + _snapshot!.IssueId.ToString("D2"), p.Draft.Action is "Submit" or "Return" or "Publish" or "Schedule" || p.Draft.Action == "Approve" && !_snapshot!.Access.CanPublish);
        });return ok;}catch(Exception ex){await Ui(()=>{if(Current(g)){_pending=p;_recovery=IssueReleaseRecovery.RetryPending;_view.SetRecovery(_recovery);_view.SetError(ex.Message); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery); completion?.Invoke();}});}
    }
    public async Task<bool> DownloadSelectedAsync(string path,bool overwrite=false)
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=DownloadSelectedAsync(path,overwrite));return op!=null&&await op;}
        if(_disposed||_busy||_snapshot==null||_recovery!=IssueReleaseRecovery.None||_view.SelectedFileKey is not string key)return false;
        var s=_snapshot;long g=Interlocked.Read(ref _generation);_busy=true;_view.SetBusy(true);
        try{var r=await IssueReleaseService.DownloadAsync(s,key,path,overwrite);bool ok=false;await Ui(()=>{if(!Current(g)||!IssueReleaseService.IsCurrent(s))return;if(!r.Success)_view.SetError(r.Error);ok=r.Success;});return ok;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);}});}
    }
    private async void DownloadFile(object? sender,EventArgs e)
    {
        if(_view.SelectedFileKey is not string key)return;
        var file=(_snapshot==null?null:IssueReleaseService.Files(_snapshot))?.FirstOrDefault(f=>f.FileKey==key);if(file?.PdfName==null||_busy)return;
        using var dialog=new SaveFileDialog{FileName=Path.GetFileName(file.PdfName!.Replace('\\','/')),Filter="All files (*.*)|*.*",OverwritePrompt=true};
        if(dialog.ShowDialog(_host)==DialogResult.OK)await DownloadSelectedAsync(dialog.FileName,true);
    }
    private async void OpenFile(object? sender,EventArgs e)
    {
        if(_view.SelectedFileKey is not string key)return;
        var file=(_snapshot==null?null:IssueReleaseService.Files(_snapshot))?.FirstOrDefault(f=>f.FileKey==key);if(file?.PdfName==null||_busy)return;
        string name=Path.GetFileName(file.PdfName!.Replace('\\','/'));
        if(!new[]{".pdf",".doc",".docx"}.Contains(Path.GetExtension(name).ToLowerInvariant())){_view.SetError("Tải file xuống để mở.");return;}
        try {string dir=Path.Combine(Path.GetTempPath(),"JST_IssueRelease",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,name);
            if(await DownloadSelectedAsync(path))await Ui(()=>{if(_snapshot!=null&&IssueReleaseService.IsCurrent(_snapshot))Process.Start(new ProcessStartInfo(path){UseShellExecute=true});});}
        catch(Exception ex){await Ui(()=>_view.SetError(ex.Message));}
    }
    private void Invalidate()
    {
        long g=Interlocked.Increment(ref _generation);
        void Clear(){if(!Current(g))return;_pending=null;_snapshot=null;_busy=false;_recovery=IssueReleaseRecovery.None;_view.ClearSnapshot();_view.SetBusy(false);_view.SetRecovery(_recovery);_view.SetOutcome(null);_view.SetError("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ.");}
        if(_disposed||_host.IsDisposed)return;if(_host.InvokeRequired){try{_host.BeginInvoke((Action)Clear);}catch(InvalidOperationException){}}else Clear();
    }
    private async void Reload(object? s,EventArgs e)=>await LoadAsync();
    private async void Save(object? s,EventArgs e)=>await ExecuteAsync();
    private async void Retry(object? s,EventArgs e)=>await RetryAsync();
    private void ViewDisposed(object? s,EventArgs e)=>Dispose();
    public void Dispose()
    {
        if(_disposed)return;_disposed=true;Interlocked.Increment(ref _generation);_pending=null;_snapshot=null;
        _view.ReloadRequested-=Reload;_view.ExecuteRequested-=Save;_view.RetryRequested-=Retry;
        _view.OpenFileRequested-=OpenFile;_view.DownloadFileRequested-=DownloadFile;_host.Disposed-=ViewDisposed;
        AuthService.OnRoleModeChanged-=Invalidate;JournalApiClient.OnSessionExpired-=Invalidate;
    }
}
