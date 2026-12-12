using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

internal partial class FrmWorkflowWorkspace : Form
{
    private sealed class Page(string key, string vi, string en, Func<Task<WorkflowWorkspacePart>> factory)
    {
        internal readonly string Key = key, Vi = vi, En = en;
        internal readonly Func<Task<WorkflowWorkspacePart>> Factory = factory;
        internal TabPage Tab = null!;
        internal WorkflowWorkspacePart? Part;
    }
    private readonly List<Page> _pages = [];
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly string _titleVi, _titleEn;
    private bool _navigating, _selecting, _releasing, _priorChanges;
    private string? _initial;
    private Page? _active;
    private bool En => LanguageService.CurrentLanguage == "en";
    internal bool ParentRefreshRequired => _priorChanges || _pages.Any(p => p.Part?.Changed == true);
    internal bool ScopeCurrent => !IsDisposed && _pin.IsCurrent;

    public FrmWorkflowWorkspace() : this("Không gian làm việc", "Workspace") { }

    internal FrmWorkflowWorkspace(string titleVi, string titleEn)
    {
        _titleVi = titleVi; _titleEn = titleEn;
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ReadableTabs.Apply(tabs, insetPages: false);
        lblNotice.ForeColor = UITheme.TextPrimary;
        lblNotice.BackColor = UITheme.Sky050;
        tabs.Selecting += (_, e) => {
            if (_selecting) return;
            e.Cancel = true;
            if (e.TabPage?.Tag is Page page && IsHandleCreated)
                BeginInvoke((Action)(async () => { if (!IsDisposed) await SelectAsync(page.Key); }));
        };
        Shown += async (_, _) => { if (_initial != null) await SelectAsync(_initial); };
        FormClosing += ClosingWorkspace;
        LanguageService.OnLanguageChanged += Localize;
        AuthService.OnRoleModeChanged += InvalidateScope;
        JournalApiClient.OnSessionExpired += InvalidateScope;
        Localize();
    }

    internal void AddPage(string key, string vi, string en, Func<Task<WorkflowWorkspacePart>> factory)
    {
        if (_pages.Any(p => p.Key == key)) throw new ArgumentException("Duplicate workspace page.");
        var page = new Page(key, vi, en, factory);
        page.Tab = new TabPage { Name = "page" + key, Text = En ? en : vi, Tag = page, BackColor = Color.White, Padding = Padding.Empty };
        _pages.Add(page);
        _selecting = true;
        try { tabs.TabPages.Add(page.Tab); }
        finally { _selecting = false; }
        _initial ??= key;
    }
    internal void StartAt(string key)
    {
        _initial = key;
        var target = _pages.FirstOrDefault(p => p.Key == key);
        if (target != null)
        {
            _selecting = true;
            try { tabs.SelectedTab = target.Tab; }
            finally { _selecting = false; }
        }
    }
    internal void MarkChanged() => _priorChanges = true;
    internal bool ReplacePage(string key, string vi, string en, Func<Task<WorkflowWorkspacePart>> factory)
    {
        var previous = _pages.FirstOrDefault(p => p.Key == key);
        if (previous?.Part is { } part && (part.Busy || part.Recovery || part.Dirty))
        { Notice(En ? "Finish the open section before reloading it." : "Hoàn tất phần đang mở trước khi tải lại."); return false; }
        if (previous != null)
        {
            _priorChanges |= previous.Part?.Changed == true;
            previous.Part?.DisposePresenter();
            _selecting = true;
            try { tabs.TabPages.Remove(previous.Tab); }
            finally { _selecting = false; }
            previous.Tab.Dispose();
            _pages.Remove(previous);
            if (_active == previous) _active = null;
        }
        AddPage(key, vi, en, factory);
        return true;
    }
    internal async Task<bool> SelectAsync(string key, bool validatedContinuation = false)
    {
        if (!ScopeCurrent || _navigating) return false;
        var next = _pages.FirstOrDefault(p => p.Key == key);
        if (next == null) return false;
        if (_active == next && next.Part != null) return true;
        if (!validatedContinuation && _active?.Part is { } leaving)
        {
            if (leaving.Busy) { Notice(En ? "Wait for the current action to finish." : "Chờ thao tác đang thực hiện hoàn tất."); return false; }
            if (leaving.Recovery) { Notice(En ? "Check the previous request before changing sections." : "Kiểm tra kết quả yêu cầu vừa gửi rồi mới chuyển phần."); return false; }
            if (leaving.Dirty) { Notice(En ? "Save the current changes before changing sections." : "Lưu nội dung đang nhập trước khi chuyển phần."); return false; }
        }
        _navigating = true;
        tabs.Enabled = false;
        Notice(null);
        try
        {
            if (next.Part == null)
            {
                var part = await next.Factory();
                if (!ScopeCurrent) { part.DisposePresenter(); part.View.Dispose(); return false; }
                next.Part = part;
                var view = part.View;
                if (view is Form form)
                {
                    form.TopLevel = false;
                    form.FormBorderStyle = FormBorderStyle.None;
                    form.MinimumSize = Size.Empty;
                    form.FormClosing += (_, e) => {
                        if (_releasing) return;
                        e.Cancel = true;
                        if (!part.Busy && IsHandleCreated) BeginInvoke((Action)Close);
                    };
                }
                view.Dock = DockStyle.Fill;
                next.Tab.Controls.Add(view);
                view.Show();
            }
            _selecting = true;
            try { tabs.SelectedTab = next.Tab; _active = next; }
            finally { _selecting = false; }
            await next.Part.Load();
            return ScopeCurrent;
        }
        catch (Exception ex) { if (ScopeCurrent) Notice(ex.Message); return false; }
        finally { _navigating = false; if (!IsDisposed) tabs.Enabled = _pin.IsCurrent; }
    }
    internal void Notice(string? text)
    {
        if (IsDisposed) return;
        lblNotice.Text = text ?? "";
        lblNotice.MaximumSize = new Size(Math.Max(200, ClientSize.Width), 0);
        lblNotice.Visible = !string.IsNullOrWhiteSpace(text);
    }
    private void Localize()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke((Action)Localize); return; }
        Text = En ? _titleEn : _titleVi;
        foreach (var page in _pages) page.Tab.Text = En ? page.En : page.Vi;
    }
    private void InvalidateScope()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke((Action)InvalidateScope); return; }
        tabs.Enabled = false;
        tabs.Visible = false;
        Notice(En ? "Session or role changed. Close and reopen this dossier." : "Thông tin đăng nhập hoặc vai trò đã đổi. Đóng và mở lại hồ sơ.");
    }
    private void ClosingWorkspace(object? sender, FormClosingEventArgs e)
    {
        if (_releasing) return;
        if (_navigating || _pages.Any(p => p.Part?.Busy == true))
        { e.Cancel = true; Notice(En ? "Wait for the current action to finish." : "Chờ thao tác đang thực hiện hoàn tất."); return; }
        if (_pin.IsCurrent && _pages.Any(p => p.Part?.Dirty == true || p.Part?.Recovery == true))
        {
            var text = En ? "Some changes are unsaved or a request is not confirmed. Close this dossier?"
                : "Còn nội dung chưa lưu hoặc yêu cầu chưa xác nhận kết quả. Đóng hồ sơ này?";
            if (MessageBox.Show(this, text, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) e.Cancel = true;
        }
    }
    internal static FrmWorkflowWorkspace? Containing(Control control)
    {
        for (Control? parent = control.Parent; parent != null; parent = parent.Parent)
            if (parent is FrmWorkflowWorkspace workspace) return workspace;
        return null;
    }
    private void ReleaseParts()
    {
        if (_releasing) return;
        _releasing = true;
        LanguageService.OnLanguageChanged -= Localize;
        AuthService.OnRoleModeChanged -= InvalidateScope;
        JournalApiClient.OnSessionExpired -= InvalidateScope;
        foreach (var page in _pages) page.Part?.DisposePresenter();
    }
}
