using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public sealed partial class FrmQuanLyDoi : Form
{
    private readonly IssuePreparationSnapshot? _source;
    private readonly int _articleId;
    private TextBox _doi => txtDoi;
    private Label _title => lblTitle;
    private Label _hint => lblHint;
    private Label _status => lblDoiStatus;
    private Label _message => lblDoiMessage;
    private Button _save => btnSaveDoi;
    private Button _generate => btnGenerateDoi;
    private Button _reload => btnReloadDoi;
    private Button _close => btnCloseDoi;
    private DoiManagementState? _state;
    private bool _busy, _needsReload;
    public bool Changed { get; private set; }
    private bool English => LanguageService.CurrentLanguage == "en";

    public FrmQuanLyDoi() : this(null, 0)
    {
    }

    public FrmQuanLyDoi(IssuePreparationSnapshot? source, int articleId)
    {
        _source = source == null ? null : source with { Rows = source.Rows.ToArray(), Candidates = source.Candidates.ToArray(), History = source.History.ToArray() };
        _articleId = articleId;
        InitializeComponent();
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || UiDesignMode.IsActive) return;

        AccountDialogLayout.Shell(this, pnlHeader, _title, _hint, pnlFooter, _save, _close, _generate);
        pnlFooter.SizeChanged += (_, _) => ArrangeDoiActions();
        SizeChanged += (_, _) => { foreach (var label in new[] { _title, _hint, _status, _message }) label.MaximumSize = new Size(Math.Max(200, ClientSize.Width - 64), 0); };
        WorkflowHeaderPresentation.RemoveReload(_reload);
        _doi.TextChanged += (_, _) => Permissions();
        _save.Click += async (_, _) => await Save();
        _generate.Click += async (_, _) => await Generate();
        _reload.Click += async (_, _) => await LoadState(true);
        _close.Click += (_, _) => Close();
        Shown += async (_, _) => { if (!WorkspaceMode) await LoadState(false); };
        FormClosing += (_, e) => {
            if (_busy) { e.Cancel = true; return; }
            if (_source != null && Dirty && DoiManagementService.IsCurrent(_source) && MessageBox.Show(this, English ? "Discard the DOI text that has not been saved?" : "Bỏ nội dung DOI chưa lưu?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) e.Cancel = true;
        };
        LanguageService.OnLanguageChanged += Localize;
        AuthService.OnRoleModeChanged += SessionChanged;
        JournalApiClient.OnSessionExpired += SessionChanged;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= Localize; AuthService.OnRoleModeChanged -= SessionChanged; JournalApiClient.OnSessionExpired -= SessionChanged; };
        Localize();
        Permissions();
    }

    private bool Dirty => _state != null && !string.Equals(_doi.Text.Trim(), _state.MaDOI ?? "", StringComparison.Ordinal);

    private void SessionChanged()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(new Action(SessionChanged)); return; }
        _state = null;
        _doi.Clear();
        _needsReload = true;
        Localize();
        SetMessage(English ? "Session changed. Close and reopen the dossier." : "Thông tin đăng nhập đã thay đổi. Đóng và mở lại hồ sơ.", true);
        Permissions();
    }

    private void Localize()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke(new Action(Localize)); return; }
        Text = English ? "Manage article DOI" : "Quản lý DOI bài báo";
        var article = _source != null && DoiManagementService.IsCurrent(_source) ? _source.Candidates.FirstOrDefault(c => c.ArticleId == _articleId) : null;
        _title.Text = article != null ? article.ArticleCode + " · " + article.Title : (English ? "Manage article DOI" : "Quản lý DOI bài báo");
        _hint.Text = "";
        _hint.Visible = false;
        _save.Text = English ? "Save DOI" : "Lưu DOI";
        _generate.Text = English ? "Generate DOI" : "Tạo DOI tự động";
        _reload.Text = English ? "Reload" : "Tải lại";
        _close.Text = English ? "Close" : "Đóng";
        foreach (var button in new[] { _save, _generate, _reload, _close })
        {
            button.Width = TextRenderer.MeasureText(button.Text, button.Font).Width + button.Padding.Horizontal + EditorialDialogLayout.Px(this, 28);
        }
        ShowStatus();
        Permissions();
    }

    private void ShowStatus()
    {
        _status.Text = _state?.State switch
        {
            "Verified" => English ? "DOI assigned. This code is locked." : "Đã gán DOI. Mã này được giữ cố định.",
            "Pending" => English ? "DOI assigned to this article." : "Đã gán DOI cho bài này.",
            "Failed" => English ? "The last registry lookup did not confirm this DOI. Check the publisher's registration record." : "Chưa xác nhận được DOI qua lần tra cứu vừa rồi. Hãy kiểm tra hồ sơ đăng ký DOI của tòa soạn.",
            "Unassigned" => English ? "No DOI assigned." : "Chưa cấp DOI.",
            _ => _source == null ? (English ? "Open an article from the issue contents dossier." : "Chọn bài từ hồ sơ Chuẩn bị nội dung số để quản lý DOI.")
                : English ? "Loading DOI status…" : "Đang tải trạng thái DOI…"
        };
    }

    private void Permissions()
    {
        bool current = _source != null && DoiManagementService.IsCurrent(_source), ready = !_busy && !_needsReload && current;
        _doi.ReadOnly = !ready || _state?.CanSave != true;
        _save.Enabled = ready && _state?.CanSave == true && Dirty;
        _generate.Enabled = ready && _state!=null && DoiManagementService.CanGenerate(_state) && !Dirty;
        _reload.Enabled = !_busy && current;
        _close.Enabled = !_busy;
        AccountDialogLayout.Button(_save, true);
        AccountDialogLayout.Button(_generate, true);
        AccountDialogLayout.Button(_reload, true);
        AccountDialogLayout.Button(_close);
        ArrangeDoiActions();
        Cursor = _busy ? Cursors.WaitCursor : Cursors.Default;
    }

    private void ArrangeDoiActions()
    {
        int P(int value) => EditorialDialogLayout.Px(this, value);
        _save.Location = new Point(pnlFooter.ClientSize.Width - P(20) - _save.Width, P(12));
        _close.Location = new Point(_save.Left - P(8) - _close.Width, P(12));
        _generate.Location = new Point(P(20), P(12));
    }

    private async Task LoadState(bool confirm)
    {
        if (_busy || _source == null) return;
        if (confirm && Dirty && MessageBox.Show(this, English ? "Reload and discard unsaved DOI text?" : "Tải lại và bỏ nội dung DOI chưa lưu?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _busy = true;
        Permissions();
        _needsReload = true;
        ShowStatus();
        try
        {
            var result = await Task.Run(() => DoiManagementService.Read(_source, _articleId));
            if (IsDisposed) return;
            if (result.Success)
            {
                _state = result.State;
                _doi.Text = _state!.MaDOI ?? "";
                _needsReload = false;
                bool published = IssueWorkflowPolicy.GetStage(_source.Status) == IssueWorkflowStage.Published;
                SetMessage(published ? (English ? "This issue has been published. DOI is read-only." : "Số đã xuất bản. DOI chỉ được xem.") : _state.BlockReason);
                ShowStatus();
            }
            else
            {
                _needsReload = true;
                SetMessage(result.Message, true);
            }
        }
        finally
        {
            _busy = false;
            if (!IsDisposed) Permissions();
        }
    }

    private async Task Save()
    {
        if (_busy || _needsReload || _state == null || _source == null) return;
        _busy = true;
        Permissions();
        try
        {
            var result = await DoiManagementService.SaveAsync(_source, _state, _doi.Text);
            if (IsDisposed) return;
            string message = !string.IsNullOrWhiteSpace(result.Message) ? result.Message
                : result.Success ? (English ? "DOI saved." : "Đã lưu DOI.")
                : (English ? "The DOI save result is not confirmed. Reload the dossier before trying again." : "Chưa xác nhận kết quả lưu DOI. Tải lại hồ sơ trước khi thực hiện tiếp.");
            SetMessage(message, !result.Success);
            if (result.Success)
            {
                Changed = true;
                _state = result.State;
                _doi.Text = _state!.MaDOI ?? "";
                ShowStatus();
            }
            _needsReload = result.ReloadRequired;
            Changed |= result.ReloadRequired;
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, message, !result.Success);
        }
        catch (Exception)
        {
            if (IsDisposed || _source == null || !DoiManagementService.IsCurrent(_source)) return;
            _needsReload = true;
            Changed = true;
            string message = English ? "The DOI save result is not confirmed. Reload the dossier before trying again."
                : "Chưa xác nhận kết quả lưu DOI. Tải lại hồ sơ trước khi thực hiện tiếp.";
            SetMessage(message, true);
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, message, true);
        }
        finally
        {
            _busy = false;
            if (!IsDisposed) Permissions();
        }
    }

    private void SetMessage(string? message, bool error = false)
    {
        _message.Text = message ?? "";
        _message.ForeColor = error ? Color.FromArgb(185, 28, 28) : Color.FromArgb(30, 41, 59);
        _message.Visible = !string.IsNullOrWhiteSpace(message);
    }

    private async Task Generate()
    {
        if (_busy || _needsReload || Dirty || _state == null || _source == null || !_generate.Enabled) return;
        _busy = true;
        Permissions();
        try
        {
            var result = await DoiManagementService.GenerateAsync(_source, _state);
            if (IsDisposed) return;
            string message = !string.IsNullOrWhiteSpace(result.Message) ? result.Message
                : result.Success ? (English ? "DOI generated and assigned." : "Đã tạo và gán DOI cho bài.")
                : (English ? "The DOI result is not confirmed. Reload the dossier before trying again." : "Chưa xác nhận kết quả tạo DOI. Tải lại hồ sơ trước khi thực hiện tiếp.");
            SetMessage(message, !result.Success);
            if (result.Success)
            {
                Changed = true;
                _state = result.State;
                _doi.Text = _state!.MaDOI ?? "";
                ShowStatus();
            }
            _needsReload = result.ReloadRequired;
            Changed |= result.ReloadRequired;
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, message, !result.Success);
        }
        catch (Exception)
        {
            if (IsDisposed || _source == null || !DoiManagementService.IsCurrent(_source)) return;
            _needsReload = true;
            Changed = true;
            string message = English ? "The DOI result is not confirmed. Reload the dossier before trying again."
                : "Chưa xác nhận kết quả tạo DOI. Tải lại hồ sơ trước khi thực hiện tiếp.";
            SetMessage(message, true);
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, message, true);
        }
        finally
        {
            _busy = false;
            if (!IsDisposed) Permissions();
        }
    }
}
