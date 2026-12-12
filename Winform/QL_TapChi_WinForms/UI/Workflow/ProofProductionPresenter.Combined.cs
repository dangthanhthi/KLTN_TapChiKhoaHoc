using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

public sealed partial class ProofProductionPresenter
{
    private bool _combining;
    private Action? _combinedCompletion;
    private static bool En => LanguageService.CurrentLanguage == "en";
    private async void UploadAndSend(object? sender, EventArgs e) => await UploadAndSendAsync();
    public async Task<bool> UploadAndSendAsync()
    {
        if (!_disposed && !_host.IsDisposed && _host.InvokeRequired)
        { Task<bool>? operation = null; await Ui(() => operation = UploadAndSendAsync()); return operation != null && await operation; }
        if (_disposed || _host.IsDisposed || _combining || _busy || _snapshot == null
            || _recovery != Models.ProofProductionRecovery.None || _view is not IProofProductionCombinedView combined) return false;
        var before = _snapshot;
        if (!ProofProductionService.IsCurrent(before) || !ProofProductionService.GetPermissions(before).CanUpload) return false;
        var send = _view.SendDraft;
        if (send.Instructions?.Trim().Length is not >= 10 or > 2000
            || send.Deadline < TimeZoneHelper.VietnamNow.AddHours(2) || send.Deadline > TimeZoneHelper.VietnamNow.AddDays(30))
        { _view.SetError(En ? "Enter a valid response deadline and author instructions." : "Nhập hạn phản hồi và hướng dẫn gửi tác giả hợp lệ."); return false; }
        _combining = true;
        try
        {
            bool uploaded = await ExecuteCoreAsync("Upload");
            if (_disposed || _host.IsDisposed || !ProofProductionService.IsCurrent(before)) return false;
            combined.RestoreSendDraft(send);
            if (!uploaded) return false;
            var saved = _snapshot;
            if (saved == null || !ProofProductionService.IsCurrent(saved) || saved.ArticleId != before.ArticleId
                || saved.Basis != before.Basis || saved.Version?.ProofId != null || !ProofProductionService.GetPermissions(saved).CanSend)
            {
                string message = En ? "PDF saved. Reload before sending this version to the author."
                    : "Đã lưu PDF. Tải lại hồ sơ trước khi gửi phiên bản này cho tác giả.";
                _view.SetError(message);
                _combinedCompletion = QL_TapChi_WinForms.UI.Components.WorkflowMessages.AfterFailure(_host, message);
                return false;
            }
            bool sent = await ExecuteCoreAsync("Send");
            if (!sent && !_disposed && !_host.IsDisposed && ProofProductionService.IsCurrent(saved))
                _view.SetOutcome(En ? "PDF saved. The author request has not been confirmed. Check the send result below."
                    : "Đã lưu PDF. Chưa xác nhận yêu cầu gửi tác giả; kiểm tra kết quả gửi bên dưới.");
            return sent;
        }
        finally
        {
            _combining = false;
            if (!_disposed && !_host.IsDisposed && ProofProductionService.IsCurrent(before)) _view.SetBusy(_busy);
            var result = _combinedCompletion;
            _combinedCompletion = null;
            result?.Invoke();
        }
    }
}
