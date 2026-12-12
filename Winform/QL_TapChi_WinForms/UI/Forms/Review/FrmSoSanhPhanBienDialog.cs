using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmSoSanhPhanBienDialog : Form
{
    private readonly int _maBaiBao;
    private readonly int _soVong;
    private readonly int[]? _pinnedComparisonIds;
    private BaiBao? _baiBao;
    private PhanCongPhanBien? _pc1, _pc2;
    private PhieuDanhGia? _phieu1, _phieu2;
    private Task _comparisonLoadTask = Task.CompletedTask;
    private CancellationTokenSource? _comparisonReadCts;
    private int _comparisonReadVersion, _renderedWidth, _loadedRound;
    private int? _comparisonActor;
    private long _comparisonSession;
    private JournalWorkRole _comparisonRole;
    private bool _comparisonBusy, _arranging;
    private string? _comparisonError;
    private Button _refreshComparison = new QL_TapChi_WinForms.UI.Components.ActionButton();
    private readonly List<TextBox> _comparisonComments = new();
    private TableLayoutPanel? _comparisonGrid;
    private readonly Font _bodyFont = new("Segoe UI", 11F);
    private readonly Font _boldFont = new("Segoe UI", 11F, FontStyle.Bold);
    private readonly Font _titleFont = new("Segoe UI", 17F, FontStyle.Bold);
    private readonly Font _groupFont = new("Segoe UI", 12.5F, FontStyle.Bold);

    public FrmSoSanhPhanBienDialog() : this(0, 1) { }
    public FrmSoSanhPhanBienDialog(int maBaiBao, int soVong = 0) : this(maBaiBao, soVong, null) { }
    internal FrmSoSanhPhanBienDialog(int maBaiBao, int soVong, IReadOnlyList<int>? assignmentIds)
    {
        _maBaiBao = maBaiBao; _soVong = soVong; _pinnedComparisonIds = assignmentIds?.ToArray();
        InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        Font = _bodyFont; BackColor = UITheme.AppBackground;
        MinimumSize = new Size(760, 560);
        lblTitle.Font = _titleFont; lblTitle.ForeColor = UITheme.TextPrimary;
        lblSubtitle.Font = _bodyFont; lblSubtitle.ForeColor = UITheme.TextPrimary;
        lblBannerText.Font = _bodyFont;
        lblTitle.AutoSize = lblSubtitle.AutoSize = lblBannerText.AutoSize = false;
        lblTitle.AutoEllipsis = lblSubtitle.AutoEllipsis = lblBannerText.AutoEllipsis = false;
        lblTitle.Dock = lblSubtitle.Dock = pnlBanner.Dock = lblBannerText.Dock = DockStyle.None;
        btnInviteReferee3.Visible = false;
        btnClose.DialogResult = DialogResult.Cancel;
        btnClose.Click += (_, _) => Close();
        _refreshComparison.Name = "refreshComparison";
        _refreshComparison.Click += (_, _) => _comparisonLoadTask = ReadComparisonAsync();
        pnlFooter.Controls.Add(_refreshComparison);
        ConfigureButton(btnClose); ConfigureButton(_refreshComparison);
        UITheme.ArrangeFooterButtons(pnlFooter, _refreshComparison, btnClose);
        AuthService.OnRoleModeChanged += InvalidateComparison;
        JournalApiClient.OnSessionExpired += InvalidateComparison;
        LanguageService.OnLanguageChanged += ChangeComparisonLanguage;
        Shown += (_, _) => _comparisonLoadTask = ReadComparisonAsync();
        SizeChanged += (_, _) => { ArrangeComparison(); RenderComparisonBody(); };
        Disposed += (_, _) =>
        {
            CancelComparisonRead();
            AuthService.OnRoleModeChanged -= InvalidateComparison;
            JournalApiClient.OnSessionExpired -= InvalidateComparison;
            LanguageService.OnLanguageChanged -= ChangeComparisonLanguage;
            _bodyFont.Dispose(); _boldFont.Dispose(); _titleFont.Dispose(); _groupFont.Dispose();
        };
        RenderComparison();
    }

    private bool IsEn => LanguageService.CurrentLanguage == "en";
    private int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
    private bool ComparisonScopeCurrent() => _comparisonActor.HasValue && _comparisonActor == AuthService.CurrentUser?.MaNguoiDung
        && _comparisonSession == JournalApiClient.CurrentSessionGeneration && _comparisonRole == AuthService.CurrentWorkRole
        && _comparisonRole is JournalWorkRole.Editor or JournalWorkRole.EditorInChief;
    private void CancelComparisonRead() { var old = _comparisonReadCts; _comparisonReadCts = null; old?.Cancel(); }
    private void ClearComparison() { _baiBao = null; _pc1 = _pc2 = null; _phieu1 = _phieu2 = null; }
    private void InvalidateComparison()
    {
        if (IsDisposed || Disposing) return;
        if (InvokeRequired) { BeginInvoke((Action)InvalidateComparison); return; }
        ++_comparisonReadVersion; CancelComparisonRead(); ClearComparison(); _comparisonBusy = false;
        _comparisonError = "session"; RenderComparison();
    }
    private void ChangeComparisonLanguage()
    {
        if (IsDisposed || Disposing) return;
        if (InvokeRequired) { BeginInvoke((Action)ChangeComparisonLanguage); return; }
        RenderComparison();
    }
    private async Task ReadComparisonAsync()
    {
        if (IsDisposed || Disposing) return;
        CancelComparisonRead(); int version = ++_comparisonReadVersion;
        var cts = new CancellationTokenSource(); _comparisonReadCts = cts;
        _comparisonActor = AuthService.CurrentUser?.MaNguoiDung;
        _comparisonSession = JournalApiClient.CurrentSessionGeneration; _comparisonRole = AuthService.CurrentWorkRole;
        ClearComparison(); _comparisonError = null; _comparisonBusy = true; RenderComparison();
        try
        {
            if (_maBaiBao <= 0 || !ComparisonScopeCurrent()) throw new InvalidOperationException("scope");
            if (_pinnedComparisonIds != null && (_pinnedComparisonIds.Length != 2 || _pinnedComparisonIds.Any(id => id <= 0)
                || _pinnedComparisonIds.Distinct().Count() != 2)) throw new InvalidOperationException("pair");
            async Task<T> Read<T>(string path)
            {
                var response = await JournalApiClient.GetReadAsync(path, cts.Token);
                cts.Token.ThrowIfCancellationRequested();
                if (version != _comparisonReadVersion || !ComparisonScopeCurrent()) throw new OperationCanceledException();
                if (response.StatusCode != 200 || response.Value == null)
                    throw new InvalidOperationException(response.StatusCode == 404 ? "missing" : "source");
                return response.Value.Value.Deserialize<T>(new JsonSerializerOptions(JsonSerializerDefaults.Web))
                    ?? throw new InvalidOperationException("source");
            }
            var article = await Read<BaiBao>($"/api/desktop-editorial/articles/{_maBaiBao}");
            if (article.MaBaiBao != _maBaiBao) throw new InvalidOperationException("identity");
            var rows = await Read<List<PhanCongPhanBien>>($"/api/desktop-editorial/assignments?maBaiBao={_maBaiBao}");
            if (rows.Any(row => row == null || row.MaPhanCong <= 0 || row.MaBaiBao != _maBaiBao || row.MaNguoiDung <= 0 || row.SoVong <= 0)
                || rows.Select(row => row.MaPhanCong).Distinct().Count() != rows.Count) throw new InvalidOperationException("identity");
            var round = _soVong > 0 ? _soVong : rows.Select(row => row.SoVong).DefaultIfEmpty(0).Max();
            var candidates = rows.Where(row => row.SoVong == round).ToArray();
            PhanCongPhanBien[] pair;
            if (_pinnedComparisonIds != null)
                pair = _pinnedComparisonIds.Select(id => candidates.SingleOrDefault(row => row.MaPhanCong == id)).OfType<PhanCongPhanBien>().ToArray();
            else
                pair = candidates.Where(row => row.DaDanhGia || PhanBienService.IsReviewCompleted(row)).ToArray();
            // An unpinned entry may proceed only when the round has one unambiguous pair.
            if (pair.Length != 2 || pair.Select(row => row.MaNguoiDung).Distinct().Count() != 2) throw new InvalidOperationException("pair");
            var first = await Read<PhieuDanhGia>($"/api/desktop-editorial/assignments/{pair[0].MaPhanCong}/evaluation");
            var second = await Read<PhieuDanhGia>($"/api/desktop-editorial/assignments/{pair[1].MaPhanCong}/evaluation");
            if (first.MaPhieu <= 0 || second.MaPhieu <= 0 || first.MaPhieu == second.MaPhieu
                || first.MaPhanCong != pair[0].MaPhanCong || second.MaPhanCong != pair[1].MaPhanCong)
                throw new InvalidOperationException("identity");
            if (IsDisposed || Disposing || version != _comparisonReadVersion || !ComparisonScopeCurrent()) return;
            _baiBao = article; _pc1 = pair[0]; _pc2 = pair[1]; _phieu1 = first; _phieu2 = second; _loadedRound = round;
        }
        catch (OperationCanceledException) { }
        catch (Exception ex) when (ex is InvalidOperationException or JsonException)
        { if (!IsDisposed && version == _comparisonReadVersion) { ClearComparison(); _comparisonError = ex is JsonException ? "source" : ex.Message; } }
        finally
        {
            if (ReferenceEquals(_comparisonReadCts, cts)) _comparisonReadCts = null;
            cts.Dispose();
            if (!IsDisposed && !Disposing && version == _comparisonReadVersion) { _comparisonBusy = false; RenderComparison(); }
        }
    }

    private string ErrorText() => _comparisonError switch
    {
        "session" => IsEn ? "Session or role changed. Reopen the comparison." : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Hãy mở lại đối chiếu.",
        "scope" => IsEn ? "This role cannot read this comparison." : "Vai trò hiện tại không được đọc đối chiếu này.",
        "pair" => IsEn ? "Select two submitted evaluations from different reviewers in the same round in the article details." : "Chọn đúng hai phiếu đã nộp của hai chuyên gia cùng vòng tại chi tiết bài báo.",
        "missing" => IsEn ? "An assignment or submitted evaluation is no longer available. Refresh to check again." : "Không tìm thấy phân công hoặc phiếu đã nộp. Làm mới để kiểm tra lại.",
        "identity" => IsEn ? "The source does not match the selected article, reviewers or round." : "Nguồn không khớp bài báo, chuyên gia hoặc vòng đã chọn.",
        _ => IsEn ? "Could not read the complete comparison. Try Refresh." : "Chưa đọc đủ dữ liệu đối chiếu. Vui lòng làm mới."
    };
    private static int RecommendationGroup(string? value) => value?.Trim().ToLowerInvariant() switch
    {
        "chấp nhận đăng" or "accept" or "acceptance" => 1,
        "từ chối đăng" or "reject" or "rejection" => 2,
        "chỉnh sửa nhỏ" or "chỉnh sửa nhỏ không cần phản biện lại" or "minor revision" => 3,
        "chỉnh sửa lớn và phản biện lại" or "chỉnh sửa lớn và phản biện lại vòng 2" or "major revision" => 4,
        _ => 0
    };
    private void RenderComparison()
    {
        if (IsDisposed || Disposing) return;
        Text = lblTitle.Text = IsEn ? "Compare peer review reports" : "Đối chiếu phiếu phản biện";
        btnClose.Text = IsEn ? "Close" : "Đóng"; _refreshComparison.Text = IsEn ? "Refresh" : "Làm mới";
        _refreshComparison.Enabled = !_comparisonBusy && _maBaiBao > 0 && AuthService.CurrentWorkRole is JournalWorkRole.Editor or JournalWorkRole.EditorInChief;
        btnInviteReferee3.Visible = false; UseWaitCursor = _comparisonBusy;
        string date = _baiBao is { HasReceivedDate: true } && _baiBao.NgayGui != default ? _baiBao.NgayGui.ToString("dd/MM/yyyy") : "—";
        lblSubtitle.Text = _baiBao == null ? $"JST-{_maBaiBao:D4}" : $"JST-{_maBaiBao:D4} · {_baiBao.TieuDe}\r\n{(IsEn ? "Round" : "Vòng")} {_loadedRound} · {(IsEn ? "Submitted" : "Ngày nhận")}: {date}";
        pnlBanner.BackColor = Color.FromArgb(243, 248, 253); lblBannerText.ForeColor = UITheme.TextPrimary;
        if (_comparisonBusy) lblBannerText.Text = IsEn ? "Loading two submitted evaluations…" : "Đang đọc hai phiếu đã nộp…";
        else if (_comparisonError != null) { lblBannerText.Text = ErrorText(); lblBannerText.ForeColor = Color.FromArgb(153, 27, 27); }
        else if (_phieu1 != null && _phieu2 != null)
        {
            int a = RecommendationGroup(_phieu1.KienNghi), b = RecommendationGroup(_phieu2.KienNghi);
            lblBannerText.Text = a == 0 || b == 0
                ? (IsEn ? "A recommendation is missing or unrecognized. Read both reports." : "Có kiến nghị còn thiếu hoặc chưa phân loại. Đọc đầy đủ hai phiếu.")
                : a == b ? (IsEn ? "Both reviewers selected the same recommendation." : "Hai chuyên gia đưa ra cùng kiến nghị.")
                : (IsEn ? "The recommendations differ. Review both reports before preparing a proposal." : "Hai chuyên gia đưa ra kiến nghị khác nhau. Đối chiếu nội dung trước khi lập tờ trình.");
        }
        else lblBannerText.Text = IsEn ? "No comparison loaded." : "Chưa có dữ liệu đối chiếu.";
        _renderedWidth = 0; ArrangeComparison(); RenderComparisonBody();
    }
    private void ConfigureButton(Button button)
    {
        button.AutoSize = false; button.Font = _boldFont; button.UseCompatibleTextRendering = false;
        button.BackColor = Color.White; button.ForeColor = UITheme.TextPrimary; button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderColor = UITheme.BorderColor; button.Padding = new Padding(Px(14), 0, Px(14), 0);
        if (button is ModernButton modern) { modern.UseConfiguredColors = true; modern.NormalColor = Color.White; modern.BorderColor = UITheme.BorderColor; modern.HoverColor = Color.FromArgb(228, 239, 250); }
    }
    private int TextHeight(string text, Font font, int width)
    {
        using var graphics = CreateGraphics();
        return TextRenderer.MeasureText(graphics, string.IsNullOrEmpty(text) ? "—" : text, font, new Size(Math.Max(Px(30), width), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding).Height;
    }
    private void ArrangeComparison()
    {
        if (_arranging || IsDisposed) return; _arranging = true;
        try
        {
            int edge = Px(16), width = Math.Max(Px(100), ClientSize.Width - edge * 2);
            lblTitle.SetBounds(edge, Px(12), width, TextHeight(lblTitle.Text, lblTitle.Font, width) + Px(4));
            lblSubtitle.SetBounds(edge, lblTitle.Bottom + Px(8), width, TextHeight(lblSubtitle.Text, lblSubtitle.Font, width) + Px(4));
            pnlBanner.SetBounds(edge, lblSubtitle.Bottom + Px(10), width, TextHeight(lblBannerText.Text, lblBannerText.Font, width - Px(24)) + Px(20));
            lblBannerText.SetBounds(Px(12), Px(8), width - Px(24), pnlBanner.Height - Px(16));
            pnlHeader.Height = pnlBanner.Bottom + Px(12);
            foreach (var button in new Button[] { btnClose, _refreshComparison })
            {
                button.Dock = DockStyle.None; ConfigureButton(button); button.Height = Px(40);
                using var graphics = CreateGraphics();
                button.Width = TextRenderer.MeasureText(graphics, button.Text, button.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + button.Padding.Horizontal + Px(48);
            }
            pnlFooter.PerformLayout(); _scrollBody.Padding = new Padding(edge);
        }
        finally { _arranging = false; }
    }

    private void RenderComparisonBody()
    {
        if (_arranging || IsDisposed || _scrollBody.ClientSize.Width < Px(100)) return;
        int width = _scrollBody.ClientSize.Width - _scrollBody.Padding.Horizontal - SystemInformation.VerticalScrollBarWidth;
        if (_renderedWidth == width) return; _renderedWidth = width;
        int scroll = -_scrollBody.AutoScrollPosition.Y;
        _scrollBody.SuspendLayout();
        try
        {
            _comparisonGrid?.Dispose(); _comparisonGrid = null; _comparisonComments.Clear();
            if (_phieu1 == null || _phieu2 == null || !ComparisonScopeCurrent()) return;
            bool wide = width >= Px(960);
            var grid = new TableLayoutPanel { Name = "comparisonGrid", Location = new Point(Px(16), Px(16)), Width = width, ColumnCount = wide ? 2 : 1, AutoSize = false, BackColor = Color.White, Margin = Padding.Empty, Padding = new Padding(Px(12)) };
            _comparisonGrid = grid;
            for (int n = 0; n < grid.ColumnCount; n++) grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / grid.ColumnCount));
            int cellWidth = (width - grid.Padding.Horizontal) / grid.ColumnCount;
            int row = 0, height = grid.Padding.Vertical;
            void AddRow(Control first, Control? second = null)
            {
                var cells = second == null ? new[] { first } : new[] { first, second };
                if (wide && second != null)
                {
                    int h = cells.Max(cell => cell.Height) + 2 * Px(6); grid.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
                    for (int n = 0; n < 2; n++) { grid.Controls.Add(cells[n], n, row); cells[n].Dock = DockStyle.Fill; cells[n].Margin = new Padding(Px(6)); }
                    height += h; row++;
                }
                else foreach (var cell in cells)
                {
                    int h = cell.Height + 2 * Px(6); grid.RowStyles.Add(new RowStyle(SizeType.Absolute, h));
                    grid.Controls.Add(cell, 0, row); if (wide) grid.SetColumnSpan(cell, 2);
                    cell.Dock = DockStyle.Fill; cell.Margin = new Padding(Px(6)); height += h; row++;
                }
            }
            Label Label(string text, Font font, Color? color = null) => new() { Text = text, Font = font, ForeColor = color ?? UITheme.TextPrimary, AutoSize = false, Height = TextHeight(text, font, cellWidth - Px(36)) + Px(8), Padding = new Padding(Px(6), Px(2), Px(6), Px(2)), UseMnemonic = false };
            Control Metadata(PhanCongPhanBien pc, PhieuDanhGia phieu, int number)
            {
                string missing = IsEn ? "Not recorded" : "Chưa ghi nhận";
                string text = $"{(IsEn ? "Reviewer" : "Chuyên gia")} {number}: {pc.TenPhanBien}\r\n{pc.DonViPhanBien}\r\n{(IsEn ? "Assignment" : "Phân công")} #{pc.MaPhanCong} · {(IsEn ? "Evaluation" : "Phiếu")} #{phieu.MaPhieu} · {(IsEn ? "Round" : "Vòng")} {pc.SoVong}\r\n{(IsEn ? "Evaluated" : "Ngày đánh giá")}: {(phieu.NgayDanhGia == default ? missing : phieu.NgayDanhGia.ToString("dd/MM/yyyy HH:mm"))}\r\n{(IsEn ? "Due" : "Hạn nộp")}: {(pc.HanHoanThanh.HasValue ? pc.HanHoanThanh.Value.ToString("dd/MM/yyyy") : missing)} · {(IsEn ? LanguageService.TranslateStatus(pc.TrangThai) : pc.TrangThai)}";
                return Label(text, _bodyFont);
            }
            Control Recommendation(PhieuDanhGia phieu)
            {
                Color fg = UITheme.TextPrimary;
                var label = Label((IsEn ? "Recommendation: " : "Kiến nghị: ") + ReviewEvaluationContent.Recommendation(phieu.KienNghi, IsEn), _boldFont, fg);
                label.BackColor = Color.Transparent;
                return label;
            }
            Control Open(PhanCongPhanBien pc)
            {
                var button = new QL_TapChi_WinForms.UI.Components.ActionButton { Text = IsEn ? "View review report" : "Xem phiếu phản biện", Height = Px(40) }; ConfigureButton(button);
                using var graphics = CreateGraphics();
                button.Width = Math.Min(cellWidth - Px(12), TextRenderer.MeasureText(graphics, button.Text, button.Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + Px(76));
                button.Click += (_, _) => { if (!ComparisonScopeCurrent() || _comparisonBusy) return; using var form = new FrmPhieuDanhGiaDialog(pc.MaPhanCong, pc); form.ShowDialog(this); };
                var panel = new Panel { Height = button.Height, Width = cellWidth - Px(12), BackColor = Color.White };
                panel.Controls.Add(button); return panel;
            }
            Control Comment(string? text, string name, int number)
            {
                var box = new TextBox { Name = name, Text = string.IsNullOrWhiteSpace(text) ? (IsEn ? "No comments provided." : "Không có nhận xét.") : text.ReplaceLineEndings("\r\n"), Multiline = true, ReadOnly = true, BorderStyle = BorderStyle.None, ScrollBars = ScrollBars.None, Font = _bodyFont, BackColor = Color.White, ForeColor = UITheme.TextPrimary, Dock = DockStyle.Fill, TabStop = true, AccessibleName = name };
                _comparisonComments.Add(box);
                var panel = new Panel { BackColor = Color.White, Padding = new Padding(Px(12)), Height = TextHeight(box.Text, _bodyFont, cellWidth - Px(48)) + Px(32) };
                if (!wide)
                {
                    var owner = new Label { Text = IsEn ? $"Reviewer {number}" : $"Chuyên gia {number}", Font = _boldFont, Height = Px(28), Dock = DockStyle.Top, UseMnemonic = false };
                    panel.Height += owner.Height; panel.Controls.Add(box); panel.Controls.Add(owner);
                }
                else panel.Controls.Add(box);
                panel.Paint += (_, e) => { using var pen = new Pen(UITheme.BorderColor); e.Graphics.DrawRectangle(pen, 0, 0, panel.Width - 1, panel.Height - 1); };
                return panel;
            }
            AddRow(Metadata(_pc1!, _phieu1, 1), Metadata(_pc2!, _phieu2, 2));
            AddRow(Open(_pc1!), Open(_pc2!));
            AddRow(Recommendation(_phieu1), Recommendation(_phieu2));
            var firstSections = ReviewEvaluationContent.Parse(_phieu1.NhanXetChoTacGia);
            var secondSections = ReviewEvaluationContent.Parse(_phieu2.NhanXetChoTacGia);
            var titles = firstSections.Select(s => s.Title).Concat(secondSections.Select(s => s.Title)).Distinct().ToArray();
            for (int i = 0; i < titles.Length; i++)
            {
                string title = titles[i]; AddRow(Label(ReviewEvaluationContent.GetSectionTitle(title, IsEn), _groupFont));
                AddRow(Comment(firstSections.FirstOrDefault(s => s.Title == title)?.Text, $"author-1-{i}", 1), Comment(secondSections.FirstOrDefault(s => s.Title == title)?.Text, $"author-2-{i}", 2));
            }
            AddRow(Label(IsEn ? "Private comments to the Editorial Board" : "Nhận xét riêng gửi Ban biên tập", _groupFont));
            AddRow(Comment(_phieu1.NhanXetBaoMat, "private-1", 1), Comment(_phieu2.NhanXetBaoMat, "private-2", 2));
            grid.RowCount = row; grid.Height = height; _scrollBody.Controls.Add(grid);
            _scrollBody.AutoScrollPosition = new Point(0, scroll);
        }
        finally { _scrollBody.ResumeLayout(true); }
    }
}
