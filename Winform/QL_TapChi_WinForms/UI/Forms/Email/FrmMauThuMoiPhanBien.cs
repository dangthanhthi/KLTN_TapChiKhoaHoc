using HuitJournal.Shared;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Styles;
namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmMauThuMoiPhanBien : Form
{
    private readonly Dictionary<string, InvitationTemplate> _drafts = new();
    private readonly Dictionary<string, InvitationTemplateDocument> _documents = new();
    private InvitationTemplateService.Session? _session;
    private InvitationTemplateService.SaveRequest? _pendingSave;
    private InvitationTemplateService.TestRequest? _pendingTest;
    private string _kind = "Initial";
    private bool _busy, _binding, _narrow;
    private TextBox? _lastInput;
    private bool En => LanguageService.CurrentLanguage == "en";
    private string T(string vi, string en) => En ? en : vi;

    public FrmMauThuMoiPhanBien()
    {
        InitializeComponent();
            QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(this);
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || DesignMode) return;
        WorkflowWindowLayout.Attach(this);
        ReadableTabs.Apply(tabs);
        ComboBoxFieldLayout.AlignFlow(typeBar);
        ComboBoxFieldLayout.AlignFlow(historyBar);
        TextInputLayout.Attach(txtSubject, subjectFrame);
        TextInputLayout.Attach(txtRecipient, recipientFrame);
        TextInputLayout.AlignFlow(testBar);
        ApplyLanguage();
        LanguageService.OnLanguageChanged += ApplyLanguage;
        AuthService.OnRoleModeChanged += RoleChanged;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= ApplyLanguage; AuthService.OnRoleModeChanged -= RoleChanged; };
        Shown += async (_, _) => { _session = InvitationTemplateService.Capture(); await LoadKind(); };
        SizeChanged += (_, _) => FitPanes();
        txtSubject.TextChanged += (_, _) => DraftChanged();
        txtBody.TextChanged += (_, _) => DraftChanged();
        txtSubject.Enter += (_, _) => _lastInput = txtSubject;
        txtBody.Enter += (_, _) => _lastInput = txtBody;
        cboKind.SelectedIndexChanged += async (_, _) => {
            if (_binding || _busy) return;
            RememberDraft(); _kind = new[] { "Initial", "Supplemental", "Rereview" }[Math.Max(0, cboKind.SelectedIndex)];
            await LoadKind(); };
        btnHistory.Click += (_, _) => { historyBar.Visible = !historyBar.Visible; };
        btnDefault.Click += (_, _) => FillDraft(ReviewerInvitationTemplate.Default(_kind));
        btnRestore.Click += (_, _) => { if (cboHistory.SelectedItem is HistoryItem h) FillDraft(h.Version.Template); };
        btnSave.Click += async (_, _) => await SaveDraft();
        btnTest.Click += async (_, _) => await SendTest();
        btnClose.Click += (_, _) => Close();
        itemRecipient.Click += (_, _) => Insert("[Tên người nhận]");
        itemArticle.Click += (_, _) => Insert("[Tên bài]");
        itemCode.Click += (_, _) => Insert("[Mã bài]");
        itemRound.Click += (_, _) => Insert("[Vòng phản biện]");
        itemDetails.Click += (_, _) => Insert(ReviewerInvitationTemplate.Details);
        btnInsert.Click += (_, _) => insertMenu.Show(btnInsert, new Point(0, btnInsert.Height));
        txtSubject.TextChanged += (_, _) => lblSubjectError.Visible = false;
        txtBody.TextChanged += (_, _) => lblBodyError.Visible = false;
        txtRecipient.TextChanged += (_, _) => lblRecipientError.Visible = false;
        FormClosing += (_, e) => { if (_busy) e.Cancel = true; };
        FitPanes(); SetAvailable();
    }
    private sealed record HistoryItem(InvitationTemplateVersion Version)
    {
        public override string ToString() => $"{Version.AtUtc.ToLocalTime():dd/MM/yyyy HH:mm} — {Version.ActorName}";
    }
    private void ApplyLanguage()
    {
        if (IsDisposed) return;
        Text = lblTitle.Text = T("Quản lý mẫu thư mời phản biện", "Manage reviewer invitation templates");
        lblKind.Text = T("Loại thư", "Invitation type");
        int index = cboKind.SelectedIndex; _binding = true;
        cboKind.Items.Clear(); cboKind.Items.AddRange(En ? ["Initial review", "Supplemental review", "Review a revision"] : ["Mời phản biện vòng đầu", "Mời phản biện bổ sung", "Mời đánh giá bản sửa"]);
        cboKind.SelectedIndex = Math.Max(0, index); _binding = false;
        lblSubject.Text = T("Tiêu đề thư", "Subject"); lblBody.Text = T("Nội dung thư", "Message");
        lblPreview.Text = T("Xem trước", "Preview");
        btnDefault.Text = T("Mẫu ban đầu", "Original template");
        btnHistory.Text = T("Lịch sử", "History");
        btnInsert.Text = T("Chèn thông tin", "Insert field");
        btnRestore.Text = T("Dùng mẫu này", "Use this template");
        cboHistory.AccessibleName = T("Lịch sử mẫu", "Template history");
        lblRecipient.Text = T("Gửi thử đến", "Send test to");
        btnClose.Text = T("Đóng", "Close");
        itemRecipient.Text = T("Tên người nhận", "Recipient name"); itemArticle.Text = T("Tên bài", "Article title");
        itemCode.Text = T("Mã bài", "Article code"); itemRound.Text = T("Vòng phản biện", "Review round"); itemDetails.Text = T("Thông tin bài và thời hạn", "Article and deadlines");
        pageEdit.Text = T("Soạn mẫu", "Edit template"); pagePreview.Text = T("Xem trước", "Preview");
        UpdateActions(); Preview();
    }
    private void Status(string? message, bool error = false)
    {
        lblStatus.Text = message ?? "";
        lblStatus.Visible = !string.IsNullOrWhiteSpace(message);
        lblStatus.ForeColor = error ? Color.FromArgb(220, 38, 38) : Color.FromArgb(75, 95, 115);
    }
    private void InputError(string message)
    {
        Status(null);
        Label label = message.Contains("email", StringComparison.OrdinalIgnoreCase) ? lblRecipientError
            : message.Contains("tiêu đề", StringComparison.OrdinalIgnoreCase) || message.Contains("Subject", StringComparison.OrdinalIgnoreCase) ? lblSubjectError : lblBodyError;
        label.Text = message; label.Visible = true;
    }
    private void RoleChanged()
    {
        if (IsDisposed) return;
        if (InvokeRequired) { BeginInvoke((Action)RoleChanged); return; }
        Status(T("Vai trò đã đổi. Hãy mở lại màn mẫu thư.", "Your role changed. Reopen the template editor."), true); SetAvailable();
    }
    private void UpdateActions()
    {
        btnSave.Text = _pendingSave == null ? T("Lưu mẫu thư", "Save template") : T("Kiểm tra lần lưu vừa rồi", "Check last save");
        btnTest.Text = _pendingTest == null ? T("Gửi thử", "Send test") : T("Kiểm tra lần gửi vừa rồi", "Check last test");
    }
    private void SetAvailable()
    {
        bool permitted = _session != null && InvitationTemplateService.Current(_session);
        bool ready = !_busy && permitted && _documents.ContainsKey(_kind);
        bool editable = ready && _pendingSave == null && _pendingTest == null;
        editPanel.Enabled = editable;
        cboKind.Enabled = !_busy && _pendingSave == null && _pendingTest == null;
        btnDefault.Enabled = editable; btnRestore.Enabled = editable && cboHistory.Items.Count > 0;
        btnHistory.Enabled = editable && cboHistory.Items.Count > 0;
        cboHistory.Enabled = editable;
        txtRecipient.Enabled = editable;
        btnSave.Enabled = ready && _pendingTest == null;
        btnTest.Enabled = ready && _pendingSave == null;
        btnClose.Enabled = !_busy;
        UpdateActions();
    }
    private InvitationTemplate Draft => new(txtSubject.Text, txtBody.Text.Replace("\r\n", "\n"));
    private void RememberDraft() { if (_documents.ContainsKey(_kind)) _drafts[_kind] = Draft; }
    private void DraftChanged() { if (!_binding) { RememberDraft(); Preview(); } }
    private void FillDraft(InvitationTemplate draft)
    {
        _binding = true; txtSubject.Text = draft.Subject; txtBody.Text = draft.Body.Replace("\n", "\r\n"); _binding = false;
        RememberDraft(); Preview();
    }
    private void Insert(string marker)
    {
        var target = marker == ReviewerInvitationTemplate.Details ? txtBody : _lastInput ?? txtBody;
        if (marker == ReviewerInvitationTemplate.Details && txtBody.Text.Contains(marker)) { txtBody.Focus(); txtBody.Select(txtBody.Text.IndexOf(marker, StringComparison.Ordinal), marker.Length); return; }
        target.SelectedText = marker; target.Focus();
    }
    private void Preview()
    {
        if (txtPreview == null) return;
        try
        {
            var doc = _documents.GetValueOrDefault(_kind);
            var rendered = ReviewerInvitationTemplate.Render(Draft, doc?.Sample ?? ReviewerInvitationTemplate.Sample("https://journal.example", _kind));
            txtPreview.Text = (T("Từ: ", "From: ") + (doc?.Sender ?? "—") + "\n" + T("Đến: ", "To: ") + "Nguyễn Minh An (" + T("minh họa", "sample") + ")\n\n"
                + rendered.Subject + "\n\n" + rendered.Body).Replace("\n", "\r\n");
        }
        catch (ArgumentException) { txtPreview.Clear(); }
    }
    private async Task LoadKind(bool force = false)
    {
        if (_session == null) return;
        _busy = true; SetAvailable(); Status(T("Đang tải…", "Loading…"));
        try
        {
            if (force || !_documents.ContainsKey(_kind))
            {
                var reply = await InvitationTemplateService.Read(_kind, _session);
                if (IsDisposed) return;
                if (reply.Document == null) { Status(reply.Error, true); return; }
                _documents[_kind] = reply.Document;
            }
            BindDocument(_documents[_kind]);
        }
        finally { _busy = false; if (!IsDisposed) SetAvailable(); }
    }
    private void BindDocument(InvitationTemplateDocument doc)
    {
        cboHistory.Items.Clear(); foreach (var h in doc.History) cboHistory.Items.Add(new HistoryItem(h));
        if (cboHistory.Items.Count > 0) cboHistory.SelectedIndex = 0;
        FillDraft(_drafts.GetValueOrDefault(_kind) ?? doc.Template);
        historyBar.Visible = false;
        Status(null);
    }
    private async Task SaveDraft()
    {
        if (_session == null || !_documents.TryGetValue(_kind, out var doc)) return;
        try { _pendingSave ??= new(Guid.NewGuid(), doc.Version, ReviewerInvitationTemplate.Validate(Draft)); }
        catch (ArgumentException e) { InputError(e.Message); return; }
        _busy = true; SetAvailable(); Status(T("Đang lưu…", "Saving…"));
        try
        {
            var reply = await InvitationTemplateService.Save(_kind, _pendingSave, _session);
            if (IsDisposed) return;
            if (reply.Document != null)
            {
                _pendingSave = null; _documents[_kind] = reply.Document; _drafts.Remove(_kind); BindDocument(reply.Document);
                Status(T("Đã lưu mẫu thư.", "Template saved."));
                QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, T("Đã lưu mẫu thư.", "Template saved."));
            }
            else { Status(reply.Error, true); QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, reply.Error, true); if (!reply.Uncertain) _pendingSave = null; }
        }
        finally { _busy = false; if (!IsDisposed) SetAvailable(); }
    }
    private async Task SendTest()
    {
        if (_session == null) return;
        try
        {
            if (_pendingTest == null)
            {
                string email = txtRecipient.Text.Trim();
                if (!System.Net.Mail.MailAddress.TryCreate(email, out var address) || address.Address != email)
                    throw new ArgumentException(T("Nhập email nhận thư thử hợp lệ.", "Enter a valid test recipient email."));
                _pendingTest = new(Guid.NewGuid(), email, ReviewerInvitationTemplate.Validate(Draft));
            }
        }
        catch (ArgumentException e) { InputError(e.Message); return; }
        _busy = true; SetAvailable(); Status(T("Đang gửi thử…", "Sending test…"));
        try
        {
            var reply = await InvitationTemplateService.Test(_kind, _pendingTest, _session);
            if (IsDisposed) return;
            Status(reply.Message, reply.Uncertain);
            QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, reply.Message, reply.Uncertain);
            if (!reply.Uncertain) _pendingTest = null;
        }
        finally { _busy = false; if (!IsDisposed) SetAvailable(); }
    }
    private void FitPanes()
    {
        if (layoutPanes == null) return;
        bool narrow = ClientSize.Width < 980 * DeviceDpi / 96;
        if (narrow != _narrow)
        {
            _narrow = narrow; contentHost.SuspendLayout();
            if (narrow) { pageEdit.Controls.Add(editPanel); pagePreview.Controls.Add(previewPanel); tabs.Visible = true; layoutPanes.Visible = false; tabs.BringToFront(); }
            else { layoutPanes.Controls.Add(editPanel, 0, 0); layoutPanes.Controls.Add(previewPanel, 1, 0); tabs.Visible = false; layoutPanes.Visible = true; layoutPanes.BringToFront(); }
            contentHost.ResumeLayout(true);
        }
    }
}
