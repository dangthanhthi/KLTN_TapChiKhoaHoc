using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
namespace QL_TapChi_WinForms.UI.Workflow;

public sealed partial class ProofProductionPresenter : IDisposable
{
    private readonly IProofProductionView _view;
    private readonly Control _host;
    private readonly int _id;
    private ProofProductionSnapshot? _snapshot;
    private ProofProductionSnapshot? _initialSnapshot;
    private ProofProductionService.Pending? _pending;
    internal bool ParentRefreshRequired {get;private set;}
    private ProofProductionRecovery _recovery;
    private bool _busy, _disposed;
    private long _generation;
    public ProofProductionPresenter(IProofProductionView view,int articleId,ProofProductionSnapshot? initialSnapshot=null)
    {
        _view=view;_host=view as Control ?? throw new ArgumentException("WinForms control required");
        if(articleId<=0)throw new ArgumentOutOfRangeException(nameof(articleId));_id=articleId;_= _host.Handle;
        _initialSnapshot=initialSnapshot?.ArticleId==articleId&&ProofProductionService.IsCurrent(initialSnapshot)?initialSnapshot:null;
        view.ClearSnapshot();view.SetRecovery(ProofProductionRecovery.None);
        if(view is IProofProductionCombinedView combined)combined.UploadAndSendRequested+=UploadAndSend;
        view.ReloadRequested+=Reload;view.UploadRequested+=Upload;view.SendRequested+=Send;view.CompleteRequested+=Complete;view.RetryRequested+=Retry;
        view.OpenFileRequested+=OpenFile;view.DownloadFileRequested+=DownloadFile;
        _host.Disposed+=ViewDisposed;AuthService.OnRoleModeChanged+=Invalidate;JournalApiClient.OnSessionExpired+=Invalidate;
    }
    private Task Ui(Action a)=>RereviewPackageHost.OnUiAsync(_host,a);
    private bool Current(long g)=>!_disposed&&!_host.IsDisposed&&g==Interlocked.Read(ref _generation);
    public async Task LoadAsync()
    {
        if(_disposed||_host.IsDisposed||_busy||_combining)return;
        if(_host.InvokeRequired){Task? op=null;await Ui(()=>op=LoadAsync());if(op!=null)await op;return;}
        long g=Interlocked.Increment(ref _generation);bool preserve = _pending != null || _snapshot != null;
        if (_snapshot != null && _pending == null) _recovery = ProofProductionRecovery.ReloadRequired;
        if(!preserve){_snapshot=null;_view.ClearSnapshot();}
        _busy=true;_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);
        try {var initial=_initialSnapshot;_initialSnapshot=null;var r=initial!=null&&ProofProductionService.IsCurrent(initial)?new ProofProductionResult(true,null,initial):await Task.Run(()=>ProofProductionService.Read(_id));await Ui(()=>{
            if(!Current(g))return;if(!r.Success){_view.SetError(r.Error);return;}
            if(!ProofProductionService.IsCurrent(r.Snapshot!)){Invalidate();return;}
            if (_pending != null && _snapshot != null && _snapshot.Revision != r.Snapshot!.Revision)
            {
                _view.SetError(LanguageService.CurrentLanguage == "en"
                    ? "The previous request is not confirmed. Use Retry to check it; your input has been kept."
                    : "Yêu cầu trước chưa được xác nhận. Bấm Thử lại để kiểm tra; nội dung đang nhập được giữ nguyên.");
                return;
            }
            preserve = preserve && (_pending != null || _snapshot?.Revision == r.Snapshot!.Revision);
                _snapshot=r.Snapshot;_recovery=_pending==null?ProofProductionRecovery.None:ProofProductionRecovery.RetryPending;
            _view.BindSnapshot(_snapshot!,preserve);_view.SetRecovery(_recovery);
        });}catch(Exception ex){await Ui(()=>{if(Current(g))_view.SetError(ex.Message);});}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(_combining);_view.SetRecovery(_recovery);}});}
    }
    public Task<bool> ExecuteAsync(string action) => _combining ? Task.FromResult(false) : ExecuteCoreAsync(action);
    private async Task<bool> ExecuteCoreAsync(string action)
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=ExecuteCoreAsync(action));return op!=null&&await op;}
        if(_disposed||_host.IsDisposed||_busy||_snapshot==null||_recovery!=ProofProductionRecovery.None)return false;
        if(!ProofProductionService.IsCurrent(_snapshot)){Invalidate();return false;}
        Action? preparationError = null;
        long g=Interlocked.Read(ref _generation);var s=_snapshot;_busy=true;_view.SetBusy(true);_view.SetError(null);
        try {
            var p=action=="Upload"?await ProofProductionService.PrepareUploadAsync(s,_view.UploadDraft)
                :ProofProductionService.PrepareCommand(s,action,action=="Send"?_view.SendDraft:null);
            return Current(g)&&await Dispatch(p,false);
        }catch(Exception ex){await Ui(()=>{if(Current(g)){_view.SetError(ex.Message);preparationError = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(_combining);_view.SetRecovery(_recovery);if (preparationError != null) { if (_combining) _combinedCompletion = preparationError; else preparationError(); }}});}
    }
    public async Task<bool> RetryAsync()
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=RetryAsync());return op!=null&&await op;}
        return !_disposed&&!_busy&&!_combining&&_pending!=null&&await Dispatch(_pending,true);
    }
    private async Task<bool> Dispatch(ProofProductionService.Pending p,bool retry)
    {
        Action? completion = null;
        if(!ProofProductionService.IsCurrent(p.Snapshot)){Invalidate();return false;}
        long g=Interlocked.Read(ref _generation);_busy=true;
        await Ui(()=>{if(Current(g)){_view.SetBusy(true);_view.SetError(null);_view.SetOutcome(null);}});
        if(!Current(g))return false;
        ParentRefreshRequired=true;
        try {var r=await ProofProductionService.SendAsync(p,retry);bool ok=false;await Ui(()=>{
            if(!Current(g))return;if(!ProofProductionService.IsCurrent(p.Snapshot)){Invalidate();return;}
            if(!r.Success){_pending=r.OutcomeUncertain?p:null;_recovery=r.OutcomeUncertain?ProofProductionRecovery.RetryPending:r.ReloadRequired?ProofProductionRecovery.ReloadRequired:ProofProductionRecovery.None;
                _view.SetRecovery(_recovery);
                string? error = _combining && p.Action == "Send"
                    ? (En ? "PDF saved. The author request has not been confirmed. " : "Đã lưu PDF. Chưa xác nhận yêu cầu gửi tác giả. ") + r.Error : r.Error;
                _view.SetError(error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, error);return;}
            var unsentDraft = p.Action == "Upload" ? _view.SendDraft : null;
            _pending=null;_snapshot=r.Snapshot;_recovery=ProofProductionRecovery.None;_view.BindSnapshot(_snapshot!,false);_view.SetRecovery(_recovery);
            if (unsentDraft != null && _view is IProofProductionCombinedView draftView)
                draftView.RestoreSendDraft(unsentDraft);
            bool en=LanguageService.CurrentLanguage=="en";_view.SetOutcome(p.Action switch {
                "Upload"=>en?"Proof PDF saved. Not yet sent to author.":"Đã lưu file bản in thử (chưa gửi tác giả).",
                "Send"=>en?"Proof sent to author for confirmation.":"Đã gửi bản in thử cho tác giả xác nhận.",
                _=>en?$"Production completed for manuscript {_snapshot!.ArticleCode}. Ready for Editor-in-Chief release approval.":$"Đã hoàn tất chế bản bài báo {_snapshot!.ArticleCode} và chuyển Tổng biên tập duyệt phát hành."});ok=true;
                if (!_combining || p.Action != "Upload")
                    completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_host, _snapshot!.ArticleCode, p.Action is "Send" or "Complete");
        });return ok;}catch(Exception ex){await Ui(()=>{if(Current(g)){_pending=p;_recovery=ProofProductionRecovery.RetryPending;_view.SetRecovery(_recovery);_view.SetError(ex.Message); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, ex.Message);}});return false;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(_combining);_view.SetRecovery(_recovery); if (_combining) _combinedCompletion = completion; else completion?.Invoke();}});}
    }
    public async Task<bool> DownloadSelectedAsync(string path,bool overwrite=false)
    {
        if(!_disposed&&!_host.IsDisposed&&_host.InvokeRequired){Task<bool>? op=null;await Ui(()=>op=DownloadSelectedAsync(path,overwrite));return op!=null&&await op;}
        if(_disposed||_busy||_snapshot==null||_recovery!=ProofProductionRecovery.None||_view.SelectedFileKey is not string key)return false;
        var s=_snapshot;long g=Interlocked.Read(ref _generation);_busy=true;_view.SetBusy(true);
        try{var r=await ProofProductionService.DownloadAsync(s,key,path,overwrite);bool ok=false;await Ui(()=>{if(!Current(g)||!ProofProductionService.IsCurrent(s))return;if(!r.Success)_view.SetError(r.Error);ok=r.Success;});return ok;}
        finally{await Ui(()=>{if(Current(g)){_busy=false;_view.SetBusy(_combining);}});}
    }
    private async void DownloadFile(object? sender,EventArgs e)
    {
        var file=_snapshot?.Files.SingleOrDefault(f=>f.Key==_view.SelectedFileKey);if(file==null||_busy)return;
        using var dialog=new SaveFileDialog{FileName=Path.GetFileName(file.Name.Replace('\\','/')),Filter="All files (*.*)|*.*",OverwritePrompt=true};
        if(dialog.ShowDialog(_host)==DialogResult.OK)await DownloadSelectedAsync(dialog.FileName,true);
    }
    private async void OpenFile(object? sender,EventArgs e)
    {
        var file=_snapshot?.Files.SingleOrDefault(f=>f.Key==_view.SelectedFileKey);if(file==null||_busy)return;
        string name=Path.GetFileName(file.Name.Replace('\\','/'));
        if(!new[]{".pdf",".doc",".docx"}.Contains(Path.GetExtension(name).ToLowerInvariant())){_view.SetError("Tải file xuống để mở.");return;}
        try {string dir=Path.Combine(Path.GetTempPath(),"JST_ProofProduction",Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);string path=Path.Combine(dir,name);
            if(await DownloadSelectedAsync(path))await Ui(()=>{if(_snapshot!=null&&ProofProductionService.IsCurrent(_snapshot))Process.Start(new ProcessStartInfo(path){UseShellExecute=true});});}
        catch(Exception ex){await Ui(()=>_view.SetError(ex.Message));}
    }
    private void Invalidate()
    {
        long g=Interlocked.Increment(ref _generation);
        void Clear(){if(!Current(g))return;_pending=null;_snapshot=null;_busy=false;_recovery=ProofProductionRecovery.None;_view.ClearSnapshot();_view.SetBusy(_combining);_view.SetRecovery(_recovery);_view.SetOutcome(null);_view.SetError("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Mở lại hồ sơ.");}
        if(_disposed||_host.IsDisposed)return;if(_host.InvokeRequired){try{_host.BeginInvoke((Action)Clear);}catch(InvalidOperationException){}}else Clear();
    }
    private async void Reload(object? s,EventArgs e)=>await LoadAsync();
    private async void Upload(object? s,EventArgs e)=>await ExecuteAsync("Upload");
    private async void Send(object? s,EventArgs e)=>await ExecuteAsync("Send");
    private async void Complete(object? s,EventArgs e)=>await ExecuteAsync("Complete");
    private async void Retry(object? s,EventArgs e)=>await RetryAsync();
    private void ViewDisposed(object? s,EventArgs e)=>Dispose();
    public void Dispose()
    {
        if(_disposed)return;_disposed=true;Interlocked.Increment(ref _generation);_pending=null;_snapshot=null;
        if(_view is IProofProductionCombinedView combined)combined.UploadAndSendRequested-=UploadAndSend;
        _view.ReloadRequested-=Reload;_view.UploadRequested-=Upload;_view.SendRequested-=Send;_view.CompleteRequested-=Complete;_view.RetryRequested-=Retry;
        _view.OpenFileRequested-=OpenFile;_view.DownloadFileRequested-=DownloadFile;_host.Disposed-=ViewDisposed;
        AuthService.OnRoleModeChanged-=Invalidate;JournalApiClient.OnSessionExpired-=Invalidate;
    }
}
