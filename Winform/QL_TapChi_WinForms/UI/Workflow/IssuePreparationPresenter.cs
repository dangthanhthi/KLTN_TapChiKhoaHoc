using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;
namespace QL_TapChi_WinForms.UI.Workflow;

public sealed class IssuePreparationPresenter : IDisposable
{
    private readonly IIssuePreparationView _view;
    private readonly Control _host;
    private readonly int _id;
    private IssuePreparationSnapshot? _snapshot;
    private IssuePreparationService.Pending? _pending;
    private IssuePreparationRecovery _recovery;
    private bool _busy, _disposed;
    private long _generation;
    private string? _initialRevision;
    private readonly bool _ownsWorkspaceSave;
    internal bool ParentRefreshRequired { get; private set; }
    public IssuePreparationPresenter(IIssuePreparationView view,int issueId)
    {
        _view=view;_host=view as Control ?? throw new ArgumentException("WinForms control required");
        if(issueId<=0)throw new ArgumentOutOfRangeException(nameof(issueId));_id=issueId;_= _host.Handle;
        view.ClearSnapshot();view.SetRecovery(IssuePreparationRecovery.None);
        view.ReloadRequested+=Reload;view.SaveRequested+=Save;view.RetryRequested+=Retry;
        view.OpenFileRequested+=OpenFile;view.DownloadFileRequested+=DownloadFile;
        _host.Disposed+=ViewDisposed;AuthService.OnRoleModeChanged+=Invalidate;JournalApiClient.OnSessionExpired+=Invalidate;

        if (view is FrmChuanBiSoTapChi form && form.WorkspaceSave == null)
        {
            form.WorkspaceSave = SaveAsync;
            _ownsWorkspaceSave = true;
        }
    }
    private Task Ui(Action a)=>RereviewPackageHost.OnUiAsync(_host,a);
    private bool Current(long g)=>!_disposed&&!_host.IsDisposed&&g==Interlocked.Read(ref _generation);
    public Task LoadAsync() => LoadAsync(null);
    internal async Task LoadAsync(IssuePreparationSnapshot? initialSnapshot)
    {
        if(_disposed||_host.IsDisposed||_busy)return;
        if(_host.InvokeRequired){Task? op=null;await Ui(()=>op=LoadAsync(initialSnapshot));if(op!=null)await op;return;}
        long g=Interlocked.Increment(ref _generation);bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = IssuePreparationRecovery.ReloadRequired;
        if(!preserve){_snapshot=null;_view.ClearSnapshot();}
        _busy=true;_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);
        try {var r=initialSnapshot != null && initialSnapshot.IssueId == _id && IssuePreparationService.IsCurrent(initialSnapshot)
                ? new IssuePreparationResult(true,null,initialSnapshot)
                : await Task.Run(()=>IssuePreparationService.Read(_id));await Ui(()=>{
            if(!Current(g))return;if(!r.Success){_view.SetError(r.Error);return;}
            if(!IssuePreparationService.IsCurrent(r.Snapshot!)){Invalidate();return;}
            if (_initialRevision != null && _initialRevision != r.Snapshot!.Revision) ParentRefreshRequired = true;
            _initialRevision ??= r.Snapshot!.Revision;
            if (_pending != null && _snapshot != null && _snapshot.Revision != r.Snapshot!.Revision)
            {
                _view.SetError(LanguageService.CurrentLanguage == "en"
                    ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                    : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                return;
            }
            preserve = preserve && (_pending != null || _snapshot?.Revision == r.Snapshot!.Revision);
                _snapshot=r.Snapshot;_recovery=_pending==null?IssuePreparationRecovery.None:IssuePreparationRecovery.RetryPending;
            _view.BindSnapshot(_snapshot!,preserve);_view.SetRecovery(_recovery);
        });}catch(Exception ex){await Ui(()=>{if(Current(g))_view.SetError(ex.Message);});}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery);}});}
    }
    public async Task<bool> SaveAsync()
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=SaveAsync());return op!=null&&await op;}
        if(_disposed||_host.IsDisposed||_busy||_snapshot==null||_recovery!=IssuePreparationRecovery.None)return false;
        if(!IssuePreparationService.IsCurrent(_snapshot)){Invalidate();return false;}
        Action? preparationError = null;
        long g=Interlocked.Read(ref _generation);var s=_snapshot;_busy=true;_view.SetBusy(true);_view.SetError(null);
        try {
            var p=IssuePreparationService.Prepare(s,_view.Draft);
            return Current(g)&&await Dispatch(p,false);
        }catch(Exception ex){await Ui(()=>{if(Current(g)){_view.SetError(ex.Message);preparationError = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery);preparationError?.Invoke();}});}
    }
    public async Task<bool> RetryAsync()
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=RetryAsync());return op!=null&&await op;}
        return !_disposed&&!_busy&&_pending!=null&&await Dispatch(_pending,true);
    }
    private async Task<bool> Dispatch(IssuePreparationService.Pending p,bool retry)
    {
        Action? completion = null;
        if(!IssuePreparationService.IsCurrent(p.Snapshot)){Invalidate();return false;}
        long g=Interlocked.Read(ref _generation);_busy=true;
        await Ui(()=>{if(Current(g)){_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);}});
        if(!Current(g))return false;
        try {var r=await IssuePreparationService.SendAsync(p,retry);bool ok=false;await Ui(()=>{
            if(r.Success || r.OutcomeUncertain || r.ReloadRequired) ParentRefreshRequired=true;
            if(!Current(g))return;if(!IssuePreparationService.IsCurrent(p.Snapshot)){Invalidate();return;}
            if(!r.Success){_pending=r.OutcomeUncertain?p:null;_recovery=r.OutcomeUncertain?IssuePreparationRecovery.RetryPending:r.ReloadRequired?IssuePreparationRecovery.ReloadRequired:IssuePreparationRecovery.None;
                _view.SetRecovery(_recovery);_view.SetError(r.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, r.Error);return;}
            _pending=null;_snapshot=r.Snapshot;_recovery=IssuePreparationRecovery.None;_view.BindSnapshot(_snapshot!,false);_view.SetRecovery(_recovery);
            bool en=LanguageService.CurrentLanguage=="en";_view.SetOutcome(_snapshot!.ContentsComplete
                ? (en?"Issue contents checked and saved.":"Đã lưu dữ liệu xếp số tạp chí.")
                : (en?"Issue draft saved. Please resolve remaining items before submission.":"Đã lưu nháp xếp số. Vui lòng hoàn thiện các mục còn thiếu trước khi trình duyệt."));
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, "", false, _snapshot!.ContentsComplete
                ? (en?"Issue contents checked and saved.":"Đã lưu dữ liệu xếp số tạp chí.")
                : (en?"Issue draft saved. Please resolve remaining items before submission.":"Đã lưu nháp xếp số. Vui lòng hoàn thiện các mục còn thiếu trước khi trình duyệt."));ok=true;
        });return ok;}catch(Exception ex){ParentRefreshRequired=true;await Ui(()=>{if(Current(g)){_pending=p;_recovery=IssuePreparationRecovery.RetryPending;_view.SetRecovery(_recovery);_view.SetError(ex.Message); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);_view.SetRecovery(_recovery); completion?.Invoke();}});}
    }
    public async Task<bool> DownloadSelectedAsync(string path,bool overwrite=false)
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=DownloadSelectedAsync(path,overwrite));return op!=null&&await op;}
        if(_disposed||_busy||_snapshot==null||_recovery!=IssuePreparationRecovery.None||_view.SelectedFileKey is not string key)return false;
        var s=_snapshot;long g=Interlocked.Read(ref _generation);_busy=true;_view.SetBusy(true);
        try{var r=await IssuePreparationService.DownloadAsync(s,key,path,overwrite);bool ok=false;await Ui(()=>{if(!Current(g)||!IssuePreparationService.IsCurrent(s))return;if(!r.Success)_view.SetError(r.Error);ok=r.Success;});return ok;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(false);}});}
    }
    private async void DownloadFile(object? sender,EventArgs e)
    {
        if(_view.SelectedFileKey is not string key)return;
        var file=_snapshot?.Candidates.Concat(_snapshot.History.SelectMany(v=>v.Articles)).FirstOrDefault(f=>f.FileKey==key);if(file?.PdfName==null||_busy)return;
        using var dialog=new SaveFileDialog{FileName=Path.GetFileName(file.PdfName!.Replace('\\','/')),Filter="All files (*.*)|*.*",OverwritePrompt=true};
        if(dialog.ShowDialog(_host)==DialogResult.OK)await DownloadSelectedAsync(dialog.FileName,true);
    }
    private async void OpenFile(object? sender,EventArgs e)
    {
        if(_view.SelectedFileKey is not string key)return;
        var file=_snapshot?.Candidates.Concat(_snapshot.History.SelectMany(v=>v.Articles)).FirstOrDefault(f=>f.FileKey==key);if(file?.PdfName==null||_busy)return;
        string name=Path.GetFileName(file.PdfName!.Replace('\\','/'));
        if(!new[]{".pdf",".doc",".docx"}.Contains(Path.GetExtension(name).ToLowerInvariant())){_view.SetError("Tải file xuống để mở.");return;}
        try {string dir=Path.Combine(Path.GetTempPath(),"JST_IssuePreparation",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,name);
            if(await DownloadSelectedAsync(path))await Ui(()=>{if(_snapshot!=null&&IssuePreparationService.IsCurrent(_snapshot))Process.Start(new ProcessStartInfo(path){UseShellExecute=true});});}
        catch(Exception ex){await Ui(()=>_view.SetError(ex.Message));}
    }
    private void Invalidate()
    {
        long g=Interlocked.Increment(ref _generation);
        void Clear(){if(!Current(g))return;_pending=null;_snapshot=null;_busy=false;_recovery=IssuePreparationRecovery.None;_view.ClearSnapshot();_view.SetBusy(false);_view.SetRecovery(_recovery);_view.SetOutcome(null);_view.SetError("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ.");}
        if(_disposed||_host.IsDisposed)return;if(_host.InvokeRequired){try{_host.BeginInvoke((Action)Clear);}catch(InvalidOperationException){}}else Clear();
    }
    private async void Reload(object? s,EventArgs e)=>await LoadAsync();
    private async void Save(object? s,EventArgs e)=>await SaveAsync();
    private async void Retry(object? s,EventArgs e)=>await RetryAsync();
    private void ViewDisposed(object? s,EventArgs e)=>Dispose();
    public void Dispose()
    {
        if(_disposed)return;_disposed=true;Interlocked.Increment(ref _generation);_pending=null;_snapshot=null;
        if (_ownsWorkspaceSave && _view is FrmChuanBiSoTapChi form && (form.WorkspaceSave == SaveAsync || form.WorkspaceSave?.Target == this))
        {
            form.WorkspaceSave = null;
        }
        _view.ReloadRequested-=Reload;_view.SaveRequested-=Save;_view.RetryRequested-=Retry;
        _view.OpenFileRequested-=OpenFile;_view.DownloadFileRequested-=DownloadFile;_host.Disposed-=ViewDisposed;
        AuthService.OnRoleModeChanged-=Invalidate;JournalApiClient.OnSessionExpired-=Invalidate;
    }
}
