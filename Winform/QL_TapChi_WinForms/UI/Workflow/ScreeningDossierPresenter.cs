using System.Diagnostics;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Forms;

namespace QL_TapChi_WinForms.UI.Workflow;

/// <summary>Coordinates server reads and explicitly identified in-memory preview commands.</summary>
public sealed class ScreeningDossierPresenter : IDisposable
{
    private readonly FrmSoDuyetBaiBao _view;
    private readonly int _articleId;
    private readonly Action<Uri> _openWebsite;
    private readonly IScreeningPreviewView? _previewView;
    private readonly IScreeningWorkflowView? _serverView;
    private ScreeningServerDocument? _serverDocument;
    private ScreeningPreviewSession? _previewSession;
    private ScreeningDossierSnapshot? _snapshot;
    private long _request;
    private bool _busy, _disposed;
    private bool _reloadRequired;
    private string? _lastServerRevision;
    internal bool ParentRefreshRequired { get; private set; }

    public ScreeningDossierPresenter(FrmSoDuyetBaiBao view, int articleId)
        : this(view, articleId, uri => Process.Start(new ProcessStartInfo(uri.AbsoluteUri) { UseShellExecute = true }), preferPreview: true) { }

    internal ScreeningDossierPresenter(FrmSoDuyetBaiBao view, int articleId, Action<Uri> openWebsite, bool preferPreview = false)
    {
        _view = view;
        _articleId = articleId;
        _openWebsite = openWebsite;
        _previewView = preferPreview ? view as IScreeningPreviewView : null;
        _serverView = view as IScreeningWorkflowView;
        _ = view.Handle; // All continuations and access invalidation return to this UI thread.
        view.ClearDossier();
        view.ReloadRequested += Reload;
        view.OpenFileRequested += OpenFile;
        view.DownloadFileRequested += SaveFile;
        view.RequestSupplementRequested += RequestSupplement;
        view.SubmitRequested += Submit;
        view.OpenSimilarityWebsiteRequested += OpenSimilarityWebsite;
        view.SaveSimilarityRequested += SaveSimilarity;
        view.RefreshSimilarityActions();
        view.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += InvalidateAccess;
        JournalApiClient.OnSessionExpired += InvalidateAccess;
    }

    public async Task LoadAsync()
    {
        if (_disposed || _view.IsDisposed || _busy) return;
        long request = Interlocked.Increment(ref _request);
        var before = _snapshot;
        var restoreDraft = before == null ? null : _view.CaptureEditingState();
        _reloadRequired = true;
        _view.RequireReload(true);
        if (before == null) _view.ClearDossier();
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowStatus(_view, string.Empty);
        _busy = true;
        _view.SetBusy(true);
        try
        {
            var snapshot = await Task.Run(() => ScreeningDossierService.Load(_articleId));
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ScreeningDossierService.IsCurrent(snapshot))
                {
                    InvalidateAccess();
                    return;
                }
                if (!snapshot.Success || snapshot.ServerFlowError != null || snapshot.Workflow.State == ScreeningReadState.Failed
                    || snapshot.Files.State == ScreeningReadState.Failed)
                {
                    _view.SetError(snapshot.Error ?? snapshot.ServerFlowError ?? snapshot.Workflow.Error ?? snapshot.Files.Error);
                    return;
                }
                bool sameSource = before != null && before.ArticleId == snapshot.ArticleId
                    && (before.ServerFlow != null || snapshot.ServerFlow != null
                        ? before.ServerFlow?.Revision == snapshot.ServerFlow?.Revision && before.ServerFlow?.SourceFileId == snapshot.ServerFlow?.SourceFileId
                        : before.Article == snapshot.Article && before.AllFiles.SequenceEqual(snapshot.AllFiles));
                _snapshot = snapshot.Success ? snapshot : null;
                _serverDocument = _serverView != null ? snapshot.ServerFlow : null;
                if (_serverDocument != null)
                {
                    if (_lastServerRevision != null && _lastServerRevision != _serverDocument.Revision) ParentRefreshRequired = true;
                    _lastServerRevision = _serverDocument.Revision;
                }
                _previewSession = _previewView != null && snapshot.Success && snapshot.Workflow.State == ScreeningReadState.Loaded
                    && snapshot.Workflow.ScreeningFlowVersion == 0
                    ? sameSource ? _previewSession ?? ScreeningPreviewSession.Start(snapshot) : ScreeningPreviewSession.Start(snapshot) : null;
                var access = _previewSession?.GetPermissions() ?? ScreeningDossierService.GetPermissions(snapshot);
                if (snapshot.ServerFlow != null && _serverView == null)
                    access = access with { CanRequestSupplement = false, CanSaveSimilarity = false, CanSaveProposal = false, CanSubmitToEic = false };
                _view.BindDossier(snapshot, access);
                _previewView?.SetPreviewMode(_previewSession != null);
                if (_previewSession?.Read().Record is { } record) _previewView!.BindPreviewResult(record, access);
                if (_serverDocument != null) _serverView!.BindServerResult(_serverDocument, access);
                if (sameSource) restoreDraft?.Invoke();
                _reloadRequired = false;
                _view.RequireReload(false);
                if (snapshot.ServerFlowError != null) _view.SetError(snapshot.ServerFlowError);
            });
        }
        catch (Exception ex)
        {
            await OnUiAsync(() => { if (Current(request)) _view.SetError(ex.Message); });
        }
        finally
        {
            await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); } });
        }
    }

    // Also used by the integration probe without a save dialog or opening an external application.
    internal async Task<bool> DownloadSelectedAsync(string path, bool overwrite = false)
    {
        if (_disposed || _busy || _snapshot == null || _view.SelectedFileKey == null) return false;
        var snapshot = _snapshot;
        string id = _view.SelectedFileKey;
        if (!ScreeningDossierService.IsCurrent(snapshot)) { InvalidateAccess(); return false; }
        long request = Interlocked.Read(ref _request);
        _busy = true;
        _view.SetError(null);
        _view.SetBusy(true);
        try
        {
            var result = await ScreeningDossierService.DownloadFileAsync(snapshot, id, path, overwrite);
            bool success = false;
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ScreeningDossierService.IsCurrent(snapshot)) { InvalidateAccess(); return; }
                if (!result.Success) _view.SetError(result.Error);
                success = result.Success;
            });
            return success;
        }
        catch (Exception ex)
        {
            await OnUiAsync(() => { if (Current(request)) _view.SetError(ex.Message); });
            return false;
        }
        finally
        {
            await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); } });
        }
    }

    private async void Reload(object? sender, EventArgs e) => await LoadAsync();
    private async void SaveFile(object? sender, EventArgs e)
    {
        var file = SelectedFile();
        if (file == null || _busy) return;
        using var dialog = new SaveFileDialog { FileName = SafeName(file), Filter = "All files (*.*)|*.*",
            OverwritePrompt = true, Title = En ? "Save manuscript file" : "Lưu file bản thảo" };
        if (dialog.ShowDialog(_view) == DialogResult.OK)
            await DownloadSelectedAsync(dialog.FileName, overwrite: true);
    }
    private async void OpenFile(object? sender, EventArgs e)
    {
        var file = SelectedFile();
        if (file == null || _busy) return;
        string name = SafeName(file);
        if (!new[] { ".pdf", ".docx", ".doc", ".txt", ".rtf" }.Contains(Path.GetExtension(name).ToLowerInvariant()))
        { _view.SetError(En ? "Download this file to open it." : "Hãy tải xuống để mở loại file này."); return; }
        string directory = Path.Combine(Path.GetTempPath(), "JST_Screening", Guid.NewGuid().ToString("N"));
        string path = Path.Combine(directory, name);
        try
        {
            Directory.CreateDirectory(directory);
            if (!await DownloadSelectedAsync(path)) return;
            await OnUiAsync(() =>
            {
                if (_snapshot == null || !ScreeningDossierService.IsCurrent(_snapshot)) { InvalidateAccess(); return; }
                Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
            });
        }
        catch (Exception ex) { await OnUiAsync(() => _view.SetError(ex.Message)); }
        // The viewer may read lazily: retain the successful preview in the OS temporary directory.
        finally
        {
            try { if (!File.Exists(path) && Directory.Exists(directory)) Directory.Delete(directory); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }
    private ScreeningFileInfo? SelectedFile() => _snapshot != null && ScreeningDossierService.IsCurrent(_snapshot)
        ? _snapshot.AllFiles.SingleOrDefault(f => f.Key == _view.SelectedFileKey) : null;
    private static string SafeName(ScreeningFileInfo file)
    {
        string name = Path.GetFileName(file.FileName.Replace('\\', '/'));
        foreach (char ch in Path.GetInvalidFileNameChars()) name = name.Replace(ch, '_');
        return string.IsNullOrWhiteSpace(name) ? $"file-{file.FileId}" : name;
    }
    private void Unavailable(object? sender, EventArgs e)
    {
        if (_disposed || _view.IsDisposed) return;
        var access = ScreeningDossierService.GetPermissions(_snapshot);
        _view.SetError(En ? access.BlockReasonEn : access.BlockReasonVi);
    }
    private void SaveSimilarity(object? sender, EventArgs e) => RunPreview(saveSimilarity: true);
    private void Submit(object? sender, EventArgs e) => RunPreview(saveSimilarity: false);
    private void RequestSupplement(object? sender, EventArgs e)
    {
        if (_view.Draft.Recommendation != ScreeningRecommendation.RequestSupplement)
        { _view.SetError(En ? "Choose the author supplement route and deadline in Proposal." : "Chọn yêu cầu bổ sung và hạn nộp tại bước Đề xuất."); return; }
        RunPreview(saveSimilarity: false);
    }
    private void RunPreview(bool saveSimilarity)
    {
        if (_disposed || _busy || _reloadRequired || _view.IsDisposed) return;
        if (_serverDocument != null) { _ = RunServerAsync(saveSimilarity); return; }
        if (_previewSession == null || _previewView == null) { Unavailable(null, EventArgs.Empty); return; }
        var before = _previewSession.Read();
        if (!before.Success || before.Record == null) { InvalidateAccess(); return; }
        var draft = _view.Draft;
        var result = saveSimilarity ? _previewSession.SaveSimilarity(draft, before.Record.Revision, Guid.NewGuid())
            : _previewSession.Send(draft, before.Record.Revision, Guid.NewGuid());
        if (!result.Success) { _view.SetError(result.Error); return; }
        _view.SetError(null);
        _previewView.BindPreviewResult(result.Record!, _previewSession.GetPermissions());
    }
    private async Task RunServerAsync(bool saveSimilarity)
    {
        Action? completion = null;
        if (_disposed || _busy || _reloadRequired || _serverView == null || _serverDocument == null || _snapshot == null) return;
        var document = _serverDocument;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowStatus(_view, string.Empty);
        long request = Interlocked.Read(ref _request);
        _busy = true; _view.SetBusy(true); _view.SetError(null);
        try
        {
            ParentRefreshRequired = true;
            var result = await ScreeningServerService.WriteAsync(document, _view.Draft,
                saveSimilarity ? "SaveSimilarity" : "Submit", Guid.NewGuid());
            await OnUiAsync(() =>
            {
                if (!Current(request)) return;
                if (!ScreeningServerService.IsCurrent(document)) { InvalidateAccess(); return; }
                if (!result.Success) { _view.SetError(result.Error); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, result.Error); return; }
                _serverDocument = result.Document;
                _serverView.BindServerResult(result.Document!, ScreeningServerService.GetPermissions(result.Document));
                bool complete = !saveSimilarity && result.Document!.Stage is "PendingEic" or "HeldForVerification" or "PendingAuthor";
                string message = saveSimilarity
                    ? (En ? "Similarity result saved successfully." : "Đã lưu kết quả kiểm tra độ tương đồng.")
                    : result.Document!.Stage switch {
                        "PendingAuthor" => En ? "Author revision request recorded." : "Đã gửi yêu cầu tác giả bổ sung bài báo.",
                        "HeldForVerification" => En ? "Article held for further verification." : "Đã tạm dừng bài báo để xác minh thêm.",
                        _ => En ? "Submitted to the Editor-in-Chief for approval." : "Đã trình bài báo lên Tổng biên tập xem xét." };
                completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterSuccess(_view, "JST-" + _articleId.ToString("D4"), complete, message);
            });
        }
        catch (Exception ex) { await OnUiAsync(() => { if (Current(request)) { _view.SetError(ex.Message); completion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_view, ex.Message); } }); }
        finally { await OnUiAsync(() => { if (Current(request)) { _busy = false; _view.SetBusy(false); completion?.Invoke(); } }); }
    }
    private void OpenSimilarityWebsite(object? sender, EventArgs e)
    {
        if (_disposed || _busy || _view.IsDisposed || _snapshot == null) return;
        if (!ScreeningDossierService.IsCurrent(_snapshot)) { InvalidateAccess(); return; }
        var uri = SimilarityCheckerService.GetWebsite(out string? error);
        if (uri == null) { _view.SetError(error); return; }
        try { _openWebsite(uri); }
        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception or InvalidOperationException)
        { _view.SetError((En ? "Cannot open the checker website: " : "Không mở được trang kiểm tra: ") + ex.Message); }
    }
    private void InvalidateAccess()
    {
        Interlocked.Increment(ref _request);
        if (_disposed || _view.IsDisposed) return;
        void Clear()
        {
            if (_disposed || _view.IsDisposed) return;
            _snapshot = null;
            _previewSession = null;
            _serverDocument = null;
            _previewView?.SetPreviewMode(false);
            _busy = false;
            _view.ClearDossier();
            _view.SetBusy(false);
            _view.SetError(Denied());
        }
        if (_view.InvokeRequired)
        {
            try { _view.BeginInvoke((Action)Clear); }
            catch (InvalidOperationException) { }
        }
        else Clear();
    }
    private bool Current(long request) => !_disposed && !_view.IsDisposed && request == Interlocked.Read(ref _request);
    private Task OnUiAsync(Action action)
    {
        if (_disposed || _view.IsDisposed) return Task.CompletedTask;
        if (!_view.InvokeRequired) { action(); return Task.CompletedTask; }
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => completion.TrySetResult();
        _view.Disposed += disposed;
        try
        {
            _view.BeginInvoke(new Action(() =>
            {
                try { if (!_disposed && !_view.IsDisposed) action(); completion.TrySetResult(); }
                catch (Exception ex) { completion.TrySetException(ex); }
                finally { _view.Disposed -= disposed; }
            }));
        }
        catch (InvalidOperationException) { _view.Disposed -= disposed; completion.TrySetResult(); }
        return completion.Task;
    }
    private static bool En => LanguageService.CurrentLanguage == "en";
    private static string Denied() => En ? "Session or role changed. Close and reopen the dossier."
        : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Đóng và mở lại hồ sơ.";
    private void ViewDisposed(object? sender, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        Interlocked.Increment(ref _request);
        _snapshot = null;
        _previewSession = null;
        _serverDocument = null;
        _view.ReloadRequested -= Reload;
        _view.OpenFileRequested -= OpenFile;
        _view.DownloadFileRequested -= SaveFile;
        _view.RequestSupplementRequested -= RequestSupplement;
        _view.SubmitRequested -= Submit;
        _view.OpenSimilarityWebsiteRequested -= OpenSimilarityWebsite;
        _view.SaveSimilarityRequested -= SaveSimilarity;
        if (!_view.IsDisposed) _view.RefreshSimilarityActions();
        _view.Disposed -= ViewDisposed;
        AuthService.OnRoleModeChanged -= InvalidateAccess;
        JournalApiClient.OnSessionExpired -= InvalidateAccess;
    }
}
