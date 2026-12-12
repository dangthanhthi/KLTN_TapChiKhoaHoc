using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components;

/// <summary>Read-only article position, shared by every editorial dossier.</summary>
public partial class ArticleProgressControl : UserControl
{
    private int _articleId;
    private string? _status;
    private string? _boundStatus, _sourceVersion;
    private bool _readStatusOnExpand;
    private bool _expanded, _needsRead, _loading;
    private long _version;
    private Control? _dossierParent;
    private bool _ordering;
    private bool En => LanguageService.CurrentLanguage == "en";
    internal int ActiveStage => WorkflowStepperControl.GetCurrentStageIndex(_status);
    internal bool Expanded => _expanded;

    protected override void OnParentChanged(EventArgs e)
    {
        if (_dossierParent != null) _dossierParent.Layout -= KeepAboveDossier;
        base.OnParentChanged(e);
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        _dossierParent = Parent;
        if (_dossierParent != null) _dossierParent.Layout += KeepAboveDossier;
        KeepAboveDossier(this, EventArgs.Empty);
    }

    private void KeepAboveDossier(object? sender, EventArgs e)
    {
        if (_ordering || IsDisposed || Parent == null || Parent.IsDisposed || Parent.Disposing) return;
        if (Parent.Controls.GetChildIndex(this) == Parent.Controls.Count - 1) return;
        _ordering = true;
        try { Parent.Controls.SetChildIndex(this, Parent.Controls.Count - 1); }
        finally { _ordering = false; }
    }

    public ArticleProgressControl()
    {
        InitializeComponent();
        Enabled = false;
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
        {
            toggle.Text = "Tiến trình bài: Chưa xác định trạng thái  (Xem)";
            stages.Visible = false;
            note.Visible = false;
            FitHeight();
            return;
        }
        toggle.Click += async (_, _) => await ToggleAsync();
        LanguageService.OnLanguageChanged += Localize;
        AuthService.OnRoleModeChanged += Clear;
        JournalApiClient.OnSessionExpired += Clear;
        DpiChangedAfterParent += (_, _) => FitHeight();
        Localize();
    }

    public void Bind(int articleId, string? status, bool readStatusOnExpand = false, string? sourceVersion = null)
    {
        if (articleId <= 0) { Clear(); return; }
        if (_articleId == articleId && _boundStatus == status && _readStatusOnExpand == readStatusOnExpand
            && _sourceVersion == sourceVersion) return;
        ++_version;
        if (_articleId != articleId) _expanded = false;
        _articleId = articleId;
        _status = status;
        _boundStatus = status; _sourceVersion = sourceVersion; _readStatusOnExpand = readStatusOnExpand;
        // Callers that pass no status still get the real one right away; waiting for "(Xem)" left the line on "status unavailable".
        _needsRead = readStatusOnExpand || string.IsNullOrWhiteSpace(status);
        Enabled = articleId > 0;
        Localize();
        if (_needsRead) _ = ReadStatusAsync();
    }

    public void Clear()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke((Action)Clear); return; }
        ++_version;
        _articleId = 0; _status = null; _expanded = false; _needsRead = false; _loading = false;
        _boundStatus = _sourceVersion = null; _readStatusOnExpand = false;
        Enabled = false;
        Localize();
    }

    internal async Task ToggleAsync()
    {
        if (_articleId <= 0 || IsDisposed) return;
        _expanded = !_expanded;
        Localize();
        if (_expanded && _readStatusOnExpand) await ReadStatusAsync();
    }

    private async Task ReadStatusAsync()
    {
        int id = _articleId;
        long version = ++_version;
        var pin = new NguoiDungService.SelfProfilePin();
        _status = null;
        _loading = true;
        Localize();
        try
        {
            // Read raw fields so a missing status cannot become BaiBao's default screening status.
            var article = await Task.Run(() => JournalApiClient.Read<Dictionary<string, System.Text.Json.JsonElement>>($"/api/desktop-editorial/articles/{id}"));
            if (IsDisposed || version != _version || id != _articleId || !pin.IsCurrent) return;
            int returnedId = 0;
            string? status = null;
            if (article != null)
                foreach (var field in article)
                {
                    if (field.Key.Equals("maBaiBao", StringComparison.OrdinalIgnoreCase)) field.Value.TryGetInt32(out returnedId);
                    if (field.Key.Equals("trangThai", StringComparison.OrdinalIgnoreCase)
                        && field.Value.ValueKind == System.Text.Json.JsonValueKind.String) status = field.Value.GetString();
                }
            _status = returnedId == id ? status : null;
            _needsRead = string.IsNullOrWhiteSpace(_status);
        }
        catch
        {
            if (IsDisposed || version != _version || !pin.IsCurrent) return;
            _status = null;
        }
        if (version == _version) _loading = false;
        Localize();
    }

    private void Localize()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { if (IsHandleCreated) BeginInvoke((Action)Localize); return; }
        string title = En ? "Article progress" : "Tiến trình bài";
        string status = string.IsNullOrWhiteSpace(_status)
            ? (_loading ? (En ? "Loading status…" : "Đang tải trạng thái…") : (En ? "Status unavailable" : "Chưa xác định trạng thái"))
            : LanguageService.TranslateStatus(_status);
        // Issue-level dossiers have no article yet; an article progress line there only showed "status unavailable".
        Visible = _articleId > 0;
        toggle.Text = title + (_articleId > 0 ? $": JST-{_articleId:D4} - " : ": ") + status
            + (_expanded ? (En ? "  (Collapse)" : "  (Thu gọn)") : (En ? "  (View)" : "  (Xem)"));
        toggle.AccessibleName = title;
        toggle.AccessibleDescription = status;
        stages.CurrentStatus = _status ?? "";
        stages.Visible = _expanded;
        note.Text = En ? "Highlighted stage: current article status. Review and revision may repeat."
            : "Bước được tô xanh là bước hiện tại. Phản biện và chỉnh sửa có thể lặp lại.";
        if (ActiveStage < 0) note.Text = En ? "No stage is highlighted for this status." : "Trạng thái này không được đánh dấu vào một bước xử lý.";
        note.Visible = _expanded;
        FitHeight();
    }

    private void FitHeight()
    {
        int P(int value) => (int)Math.Ceiling(value * DeviceDpi / 96f);
        toggle.Height = P(38);
        note.Height = P(34);
        stages.Height = P(92);
        Height = toggle.Height + (_expanded ? stages.Height + note.Height : 0);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ++_version;
            if (_dossierParent != null) _dossierParent.Layout -= KeepAboveDossier;
            LanguageService.OnLanguageChanged -= Localize;
            AuthService.OnRoleModeChanged -= Clear;
            JournalApiClient.OnSessionExpired -= Clear;
            components?.Dispose();
        }
        base.Dispose(disposing);
    }
}
