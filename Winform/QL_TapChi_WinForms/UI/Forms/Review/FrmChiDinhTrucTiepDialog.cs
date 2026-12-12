using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmChiDinhTrucTiepDialog : Form
{
    private readonly int _articleId, _round;
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private ReviewReservesService.Source? _source;
    private bool _busy, _unknown, _invalid;
    public bool ParentRefreshRequired { get; private set; }
    private bool Current => !_invalid && _pin.IsCurrent && AuthService.IsActingAsEditor();
    private sealed record Choice(int Id, string Label) { public override string ToString() => Label; }
    public FrmChiDinhTrucTiepDialog() : this(0, 1) { }
    public FrmChiDinhTrucTiepDialog(int articleId, int round = 1)
    {
        _articleId = articleId; _round = round; InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        _completion.Value = TimeZoneHelper.VietnamToday.AddDays(21);
        _reason.TextChanged += (_, _) => { if (!_busy && !_unknown) _error.Text = ""; };
        _choices.ItemCheck += (_, _) => { if (!_busy && !_unknown) _error.Text = ""; };
        _completion.ValueChanged += (_, _) => { if (!_busy && !_unknown) _error.Text = ""; };
        _save.Click += async (_, _) => await SaveAsync();
        _close.Click += (_, _) => Close();
        Shown += async (_, _) => await ReloadAsync(); SizeChanged += (_, _) => Arrange();
        KeyDown += async (_, e) => { if (e.KeyCode == Keys.F5) { e.Handled = true; await ReloadAsync(); } };
        FormClosing += (_, e) => { if (_busy) e.Cancel = true; };
        AuthService.OnRoleModeChanged += InvalidateSource; JournalApiClient.OnSessionExpired += InvalidateSource;
        LanguageService.OnLanguageChanged += Localize;
        Disposed += (_, _) => {
            AuthService.OnRoleModeChanged -= InvalidateSource; JournalApiClient.OnSessionExpired -= InvalidateSource;
            LanguageService.OnLanguageChanged -= Localize;
        };
        Localize();
    }
    private void InvalidateSource()
    {
        _invalid = true;
        void Clear() {
            if (IsDisposed) return;
            _source = null; _choices.Items.Clear(); _reason.Clear();
            _error.Text = "Thông tin đăng nhập hoặc vai trò đã thay đổi. Đóng và mở lại bài báo."; Permissions();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void Localize()
    {
        bool en = LanguageService.CurrentLanguage == "en";
        Text = _heading.Text = en ? "Assign additional reviewers" : "Chỉ định bổ sung phản biện";
        _reasonLabel.Text = en ? "Assignment reason (10–2000 characters)" : "Lý do chỉ định (10–2000 ký tự)";
        _completionLabel.Text = en ? "Review due date" : "Hạn nộp phiếu đánh giá";
        _save.Text = en ? "Assign reviewers" : "Lưu chỉ định"; _close.Text = en ? "Close" : "Đóng";
        if (_source != null && !_unknown) ShowSourceNotice();
        else if (!Current) _notice.Text = en ? "Open the manuscript as an editor." : "Mở bài báo bằng vai trò Biên tập viên.";
        Arrange();
    }
    private void ShowSourceNotice()
    {
        if (_source == null) return;
        int slots = ReviewReservesService.SlotsNeeded(_source);
        _notice.Text = LanguageService.CurrentLanguage == "en"
            ? $"{_source.Monitoring.ArticleCode} · {slots} reviewer(s) needed. Selected experts receive an immediate assignment and cannot decline."
            : $"{_source.Monitoring.ArticleCode} · Còn thiếu {slots} chuyên gia. Người được chọn nhận nhiệm vụ trực tiếp, không có bước từ chối.";
    }
    private void Permissions()
    {
        bool editable = Current && !_busy && !_unknown && _source != null && ReviewReservesService.CanAdd(_source);
        _choices.Enabled = editable; _reason.ReadOnly = !editable; _completion.Enabled = editable;
        _save.Enabled = editable; _close.Enabled = !_busy;
        AccountDialogLayout.Button(_save, true); AccountDialogLayout.Button(_close);
    }
    private void Arrange()
    {
        if (IsDisposed) return;
        int width = Math.Max(1, _header.ClientSize.Width - _header.Padding.Horizontal);
        _notice.MaximumSize = new Size(width, 0); _heading.MaximumSize = new Size(width, 0);
        _error.MaximumSize = new Size(Math.Max(1, _body.ClientSize.Width - _body.Padding.Horizontal - 16), 0);
        _choices.Height = Math.Clamp(_choices.Items.Count * _choices.ItemHeight + 12, 90, 180); Permissions();
    }
    private Task ReloadAsync() => ReloadCoreAsync(true);
    private async Task ReloadCoreAsync(bool confirmDiscard)
    {
        if (_busy || !Current) return;
        if (confirmDiscard && _source != null && (_reason.TextLength > 0 || _choices.CheckedItems.Count > 0)
            && MessageBox.Show(this, "Tải lại và bỏ nội dung chưa lưu?", Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        _unknown = true; _error.Text = "";
        _busy = true; _notice.Text = "Đang tải dữ liệu bài báo và chuyên gia đủ điều kiện…"; Arrange();
        try {
            var read = await Task.Run(() => ReviewReservesService.Read(_articleId, _round));
            if (IsDisposed || !Current) return;
            _error.Text = read.Error ?? "";
            if (read.Data != null) {
                _source = read.Data; _unknown = false; _choices.Items.Clear(); _reason.Clear();
                ShowSourceNotice();
                foreach (var c in ReviewReservesService.Candidates(_source))
                    _choices.Items.Add(new Choice(c.ReviewerId, $"{c.Name} — {c.Affiliation} — {c.ActiveWorkload} bài đang xử lý"));
            } else _notice.Text = "Chưa tải được dữ liệu bài báo. Nhấn F5 để thử lại.";
        }
        catch (Exception) { if (!IsDisposed) _error.Text = "Chưa tải được dữ liệu bài báo. Nhấn F5 để thử lại."; }
        finally { _busy = false; if (!IsDisposed) Arrange(); }
    }
    private async Task<bool> SaveAsync()
    {
        if (_busy || _unknown || !Current || _source == null) return false;
        var ids = _choices.CheckedItems.Cast<Choice>().Select(c => c.Id).ToArray(); _error.Text = "";
        if (ids.Length < 1 || ids.Length > ReviewReservesService.SlotsNeeded(_source)) {
            _error.Text = $"Chọn từ 1 đến {ReviewReservesService.SlotsNeeded(_source)} chuyên gia bằng ô vuông bên trái tên.";
            _choices.Focus(); return false;
        }
        if (_reason.Text.Trim().Length is < 10 or > 2000) {
            _error.Text = "Nhập lý do chỉ định từ 10 đến 2000 ký tự."; _reason.Focus(); return false;
        }
        _busy = true; Permissions();
        try {
            var result = await ReviewReservesService.SaveAsync(_source, ids, _completion.Value, _reason.Text);
            ParentRefreshRequired |= result.Success || result.Uncertain;
            if (IsDisposed || !Current) return false;
            if (result.Success) {
                _source = result.Data; _choices.Items.Clear(); _reason.Clear();
                _notice.Text = "Đã chỉ định bổ sung. Chuyên gia nhận nhiệm vụ trực tiếp; thông báo phân công đã được xếp hàng gửi.";
                QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _notice.Text);
                _unknown = true; return true;
            }
            _unknown = result.Uncertain; _error.Text = result.Error ?? "Chưa lưu được chỉ định."; QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _error.Text, true); return false;
        }
        catch (Exception) {
            ParentRefreshRequired = true; _unknown = true;
            _error.Text = "Chưa xác nhận được kết quả. Đóng và mở lại bài báo trước khi gửi tiếp."; if (Current) QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, _error.Text, true); return false;
        }
        finally { _busy = false; if (!IsDisposed) Arrange(); }
    }
}
