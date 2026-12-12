using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class ConcernResolutionPresenter : IDisposable
{
    private readonly IConcernResolutionView _view;
    private readonly Control _host;
    private readonly int _id;
    private ConcernResolutionSnapshot? _snapshot;
    private ConcernResolutionSnapshot? _initialSnapshot;
    private ConcernResolutionService.Pending? _pending;
    internal bool ParentRefreshRequired {get;private set;}
    private ConcernResolutionRecovery _recovery;
    private bool _busy, _disposed;
    private long _generation;
    internal Func<ConcernResolutionSnapshot, bool>? WorkspaceCaseMatches { get; set; }
    public ConcernResolutionPresenter(IConcernResolutionView view,int articleId,ConcernResolutionSnapshot? initialSnapshot=null)
    {
        _view=view;_host=view as Control ?? throw new ArgumentException("WinForms control required");
        if(articleId<=0)throw new ArgumentOutOfRangeException(nameof(articleId));_id=articleId;_= _host.Handle;
        _initialSnapshot=initialSnapshot?.ArticleId==articleId&&ConcernResolutionService.IsCurrent(initialSnapshot)?initialSnapshot:null;
        view.ClearSnapshot();view.SetRecovery(ConcernResolutionRecovery.None);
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
        if (_snapshot != null && _pending == null) _recovery = ConcernResolutionRecovery.ReloadRequired;
        if(!preserve){_snapshot=null;_view.ClearSnapshot();}
        _busy=true;_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);
        try {var initial=_initialSnapshot;_initialSnapshot=null;var r=initial!=null&&ConcernResolutionService.IsCurrent(initial)?new ConcernResolutionResult(true,null,initial):await Task.Run(()=>ConcernResolutionService.Read(_id));await Ui(()=>{
            if(!Current(g))return;if(!r.Success){_view.SetError(r.Error);return;}
            if(!ConcernResolutionService.IsCurrent(r.Snapshot!)){Invalidate();return;}
            if (WorkspaceCaseMatches?.Invoke(r.Snapshot!) == false)
            { _view.SetError(LanguageService.CurrentLanguage == "en" ? "This case is no longer the active dossier. Return to the case list." : "Vụ đã chọn không còn là hồ sơ đang xử lý. Mở lại danh sách phản ánh."); return; }
            if (_pending != null && _snapshot != null && _snapshot.Revision != r.Snapshot!.Revision)
            {
                _view.SetError(LanguageService.CurrentLanguage == "en"
                    ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                    : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                return;
            }
            preserve = preserve && (_pending != null || _snapshot?.Revision == r.Snapshot!.Revision);
                _snapshot=r.Snapshot;_recovery=_pending==null?ConcernResolutionRecovery.None:ConcernResolutionRecovery.RetryPending;
            _view.BindSnapshot(_snapshot!,preserve);_view.SetRecovery(_recovery);
        });}catch(Exception ex){await Ui(()=>{if(Current(g))_view.SetError(ex.Message);});}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery);}});}
    }
    public async Task<bool> ExecuteAsync()
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=ExecuteAsync());return op!=null&&await op;}
        if(_disposed||_host.IsDisposed||_busy||_snapshot==null||_recovery!=ConcernResolutionRecovery.None)return false;
        if(!ConcernResolutionService.IsCurrent(_snapshot)){Invalidate();return false;}
        Action? preparationError = null;
        long g=Interlocked.Read(ref _generation);var s=_snapshot;_busy=true;_view.SetBusy(true);_view.SetError(null);
        try {
            var p=await ConcernResolutionService.PrepareAsync(s,_view.Draft);
            return Current(g)&&await Dispatch(p,false);
        }catch(Exception ex){await Ui(()=>{if(Current(g)){_view.SetError(ex.Message);preparationError = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery);preparationError?.Invoke();}});}
    }
    public async Task<bool> RetryAsync()
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=RetryAsync());return op!=null&&await op;}
        return !_disposed&&!_busy&&_pending!=null&&await Dispatch(_pending,true);
    }
    private async Task<bool> Dispatch(ConcernResolutionService.Pending p,bool retry)
    {
        Action? completion = null;
        if(!ConcernResolutionService.IsCurrent(p.Snapshot)){Invalidate();return false;}
        long g=Interlocked.Read(ref _generation);_busy=true;
        await Ui(()=>{if(Current(g)){_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);}});
        if(!Current(g))return false;
        ParentRefreshRequired=true;
        try {var r=await ConcernResolutionService.SendAsync(p,retry);bool ok=false;await Ui(()=>{
            if(!Current(g))return;if(!ConcernResolutionService.IsCurrent(p.Snapshot)){Invalidate();return;}
            if(!r.Success){_pending=r.OutcomeUncertain?p:null;_recovery=r.OutcomeUncertain?ConcernResolutionRecovery.RetryPending:r.ReloadRequired?ConcernResolutionRecovery.ReloadRequired:ConcernResolutionRecovery.None;
                _view.SetRecovery(_recovery);_view.SetError(r.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, r.Error);return;}
            _pending=null;_snapshot=r.Snapshot;_recovery=ConcernResolutionRecovery.None;_view.BindSnapshot(_snapshot!,false);_view.SetRecovery(_recovery);
            bool en=LanguageService.CurrentLanguage=="en";_view.SetOutcome(_snapshot!.Stage switch{
             "Editing"=>en?"Resolution dossier saved.":"Đã lưu nháp hồ sơ giải quyết phản ánh.",
             "PendingAuthority"=>en?"Submitted to the authorized Editor-in-Chief.":"Đã trình Tổng biên tập được phân công xem xét.",
             "Returned"=>en?"Returned for further explanation.":"Đã trả lại để bổ sung giải trình.",
             "FollowUp"=>en?"Further verification required.":"Đã ghi nhận yêu cầu theo dõi, xác minh thêm.",
             _=>en?"Resolution decision recorded successfully.":"Đã ban hành quyết định giải quyết phản ánh."});
            ok=true;
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, _snapshot!.ArticleCode, p.Draft.Action is "Submit" or "Return" or "Decide");
        });return ok;}catch(Exception ex){await Ui(()=>{if(Current(g)){_pending=p;_recovery=ConcernResolutionRecovery.RetryPending;_view.SetRecovery(_recovery);_view.SetError(ex.Message); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery); completion?.Invoke();}});}
    }
    public async Task<bool> DownloadSelectedAsync(string path,bool overwrite=false)
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=DownloadSelectedAsync(path,overwrite));return op!=null&&await op;}
        if(_disposed||_busy||_snapshot==null||_recovery!=ConcernResolutionRecovery.None||_view.SelectedFileKey is not string key)return false;
        var s=_snapshot;long g=Interlocked.Read(ref _generation);_busy=true;_view.SetBusy(true);
        try{var r=await ConcernResolutionService.DownloadAsync(s,key,path,overwrite);bool ok=false;await Ui(()=>{if(!Current(g)||!ConcernResolutionService.IsCurrent(s))return;if(!r.Success)_view.SetError(r.Error);ok=r.Success;});return ok;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);}});}
    }
    private async void DownloadFile(object? sender,EventArgs e)
    {
        if(_view.SelectedFileKey is not string key)return;
        var file=(_snapshot==null?null:ConcernResolutionService.Files(_snapshot))?.FirstOrDefault(f=>f.Key==key);if(file?.Name==null||_busy)return;
        using var dialog=new SaveFileDialog{FileName=Path.GetFileName(file.Name!.Replace('\\','/')),Filter="All files (*.*)|*.*",OverwritePrompt=true};
        if(dialog.ShowDialog(_host)==DialogResult.OK)await DownloadSelectedAsync(dialog.FileName,true);
    }
    private async void OpenFile(object? sender,EventArgs e)
    {
        if(_view.SelectedFileKey is not string key)return;
        var file=(_snapshot==null?null:ConcernResolutionService.Files(_snapshot))?.FirstOrDefault(f=>f.Key==key);if(file?.Name==null||_busy)return;
        string name=Path.GetFileName(file.Name!.Replace('\\','/'));
        if(!new[]{".pdf",".doc",".docx"}.Contains(Path.GetExtension(name).ToLowerInvariant())){_view.SetError("Tải file xuống để mở.");return;}
        try {string dir=Path.Combine(Path.GetTempPath(),"JST_ConcernResolution",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,name);
            if(await DownloadSelectedAsync(path))await Ui(()=>{if(_snapshot!=null&&ConcernResolutionService.IsCurrent(_snapshot))Process.Start(new ProcessStartInfo(path){UseShellExecute=true});});}
        catch(Exception ex){await Ui(()=>_view.SetError(ex.Message));}
    }
    private void Invalidate()
    {
        long g=Interlocked.Increment(ref _generation);
        void Clear(){if(!Current(g))return;_pending=null;_snapshot=null;_busy=false;_recovery=ConcernResolutionRecovery.None;_view.ClearSnapshot();_view.SetBusy(false);_view.SetRecovery(_recovery);_view.SetOutcome(null);_view.SetError("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ.");}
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
