using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXemTruocPhanTrang : Form
{
    private IssuePreparationSnapshot? _snapshot;
    private readonly List<IssuePreparationRow> _orderedRows = new();
    private readonly Dictionary<int, IssuePreparationArticle> _articleMap = new();
    private IssuePaginationPreview? _preview;
    private bool _isPreviewing;
    private bool _arrangingFooter;
    private int _previewEpoch;
    private Action? _languageChangedHandler;

    public IReadOnlyList<IssuePreparationRow>? ConfirmedRows { get; private set; }

    public FrmXemTruocPhanTrang()
    {
        InitializeComponent();

        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            return;

        SetupEvents();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
    }

    public void SetContext(IssuePreparationSnapshot snapshot, IReadOnlyList<IssuePreparationRow> rows)
    {
        if (_isPreviewing) throw new InvalidOperationException("Đợi lượt xem trước hoàn tất hoặc mở cửa sổ mới trước khi đổi hồ sơ.");
        _previewEpoch++;
        ConfirmedRows = null;
        DialogResult = DialogResult.None;
        _preview = null;
        btnApply.Enabled = false;
        numStartPage.Enabled = true;
        btnPreview.Enabled = true;

        _snapshot = snapshot == null ? null : snapshot with
        {
            Rows = snapshot.Rows?.ToArray() ?? Array.Empty<IssuePreparationRow>(),
            Candidates = snapshot.Candidates?.ToArray() ?? Array.Empty<IssuePreparationArticle>()
        };

        _orderedRows.Clear();
        if (rows != null)
        {
            _orderedRows.AddRange(rows.Select(r => r with { }));
        }

        _articleMap.Clear();
        if (_snapshot?.Candidates != null)
        {
            foreach (var candidate in _snapshot.Candidates)
            {
                _articleMap[candidate.ArticleId] = candidate;
            }
        }

        int minStart = 1;
        var existingStarts = _orderedRows
            .Where(r => r.StartPage.HasValue && r.StartPage.Value >= 1)
            .Select(r => r.StartPage!.Value)
            .ToList();

        if (existingStarts.Count > 0)
        {
            minStart = existingStarts.Min();
        }

        numStartPage.Value = Math.Clamp(minStart, 1, 1000000);

        PopulateGrid();
        UpdateReorderButtons();
        ResetStatusMessage();
    }

    private void SetupEvents()
    {
        lblStatus.TextChanged += (_, _) => ArrangeFooter();
        lblStatus.SizeChanged += (_, _) => ArrangeFooter();
        Shown += (_, _) => ArrangeFooter();
        btnMoveUp.Click += BtnMoveUp_Click;
        btnMoveDown.Click += BtnMoveDown_Click;
        numStartPage.ValueChanged += NumStartPage_ValueChanged;
        btnPreview.Click += BtnPreview_Click;
        btnApply.Click += BtnApply_Click;
        btnCancel.Click += (s, e) =>
        {
            _previewEpoch++;
            ConfirmedRows = null;
            DialogResult = DialogResult.Cancel;
            Close();
        };

        FormClosing += (s, e) =>
        {
            _previewEpoch++;
            if (DialogResult != DialogResult.OK)
            {
                ConfirmedRows = null;
            }
        };

        dgvArticles.SelectionChanged += (s, e) => UpdateReorderButtons();
    }

    private void ArrangeFooter()
    {
        if (_arrangingFooter || IsDisposed || lblStatus.ClientSize.Width < 40) return;
        _arrangingFooter = true;
        try
        {
            int textHeight = string.IsNullOrWhiteSpace(lblStatus.Text)
                ? 0
                : TextRenderer.MeasureText(lblStatus.Text, lblStatus.Font,
                    new Size(lblStatus.ClientSize.Width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPadding).Height;
            int actionHeight = Math.Max(flpFooterActions.Height, 40);
            int height = pnlFooter.Padding.Vertical + Math.Max(actionHeight, textHeight);
            if (pnlFooter.Height != height) pnlFooter.Height = height;
        }
        finally { _arrangingFooter = false; }
    }

    private void SetupLanguageSubscription()
    {
        _languageChangedHandler = () =>
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(ApplyLocalizedTexts)); }
                catch (InvalidOperationException) { }
            }
            else
            {
                ApplyLocalizedTexts();
            }
        };

        LanguageService.OnLanguageChanged += _languageChangedHandler;

        Disposed += (s, e) =>
        {
            if (_languageChangedHandler != null)
            {
                LanguageService.OnLanguageChanged -= _languageChangedHandler;
                _languageChangedHandler = null;
            }
        };
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn ? "Automatic Pagination Preview" : "Xem trước phân trang tự động";
        lblDialogTitle.Text = isEn ? "Automatic pagination preview" : "Xem trước phân trang tự động";
        lblDialogSubtitle.Text = isEn
            ? "Only assigns page ranges in the issue dossier, does not modify PDF contents; after applying, verify and save the issue dossier."
            : "Chỉ xếp khoảng trang trong hồ sơ số, không sửa nội dung PDF; áp dụng xong vẫn cần đối chiếu và Lưu số tạp chí.";

        lblStartPage.Text = isEn ? "Start page:" : "Trang bắt đầu:";
        btnPreview.Text = isEn ? "Preview" : "Xem trước";
        btnMoveUp.Text = isEn ? "▲ Up" : "▲ Lên";
        btnMoveDown.Text = isEn ? "▼ Down" : "▼ Xuống";

        colOrder.HeaderText = isEn ? "No." : "STT";
        colCode.HeaderText = isEn ? "Article Code" : "Mã bài";
        colTitle.HeaderText = isEn ? "Article Title" : "Tiêu đề bài báo";
        colPdfPages.HeaderText = isEn ? "PDF Pages" : "Số trang PDF";
        colOldRange.HeaderText = isEn ? "Current Range" : "Trang hiện tại";
        colNewRange.HeaderText = isEn ? "New Range" : "Trang dự kiến";

        btnApply.Text = isEn ? "Apply Pagination" : "Áp dụng phân trang";
        btnCancel.Text = isEn ? "Cancel" : "Hủy";

        if (_isPreviewing)
        {
            lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
            lblStatus.Text = isEn
                ? "Calculating pagination preview from PDF files..."
                : "Đang tính toán phân trang từ file PDF...";
        }
        else if (_preview != null)
        {
            lblStatus.Text = string.Empty;
        }
        else
        {
            ResetStatusMessage();
        }
    }

    private void ResetStatusMessage()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblStatus.Text = isEn
            ? "Click 'Preview' to read PDF files and calculate page ranges automatically."
            : "Nhấn 'Xem trước' để hệ thống đọc file PDF và tự động tính toán khoảng trang.";
    }

    private void ShowPreviewSuccessMessage()
    {
        lblStatus.Text = string.Empty;
    }

    private void PopulateGrid()
    {
        dgvArticles.Rows.Clear();

        for (int i = 0; i < _orderedRows.Count; i++)
        {
            var row = _orderedRows[i];
            _articleMap.TryGetValue(row.ArticleId, out var article);

            string code = article?.ArticleCode ?? $"#{row.ArticleId}";
            string title = article?.Title ?? (LanguageService.CurrentLanguage == "en" ? "Article" : "Bài báo");

            string currentRange = (row.StartPage.HasValue && row.EndPage.HasValue)
                ? $"{row.StartPage.Value} - {row.EndPage.Value}"
                : "--";

            string pdfPages = "--";
            string newRange = "--";

            if (_preview != null && i < _preview.Rows.Count && _preview.Rows[i].ArticleId == row.ArticleId)
            {
                var previewLine = _preview.Rows[i];
                pdfPages = previewLine.PdfPageCount.ToString();
                newRange = $"{previewLine.StartPage} - {previewLine.EndPage}";
            }

            int rowIdx = dgvArticles.Rows.Add(
                (i + 1).ToString(),
                code,
                title,
                pdfPages,
                currentRange,
                newRange);

            dgvArticles.Rows[rowIdx].Tag = row.ArticleId;
        }

        if (dgvArticles.Rows.Count > 0 && dgvArticles.CurrentCell == null)
        {
            dgvArticles.CurrentCell = dgvArticles.Rows[0].Cells["colCode"];
        }
    }

    private void UpdateReorderButtons()
    {
        int idx = dgvArticles.CurrentRow?.Index ?? -1;
        btnMoveUp.Enabled = !_isPreviewing && idx > 0;
        btnMoveDown.Enabled = !_isPreviewing && idx >= 0 && idx < _orderedRows.Count - 1;
    }

    private void InvalidatePreview(string reasonMessage)
    {
        _previewEpoch++;
        _preview = null;
        btnApply.Enabled = false;

        // Clear preview columns in grid
        foreach (DataGridViewRow row in dgvArticles.Rows)
        {
            row.Cells["colPdfPages"].Value = "--";
            row.Cells["colNewRange"].Value = "--";
        }

        lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblStatus.Text = reasonMessage;
    }

    private void NumStartPage_ValueChanged(object? sender, EventArgs e)
    {
        if (_isPreviewing) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        InvalidatePreview(isEn
            ? "Start page changed. Click 'Preview' to recalculate page ranges."
            : "Trang bắt đầu đã thay đổi. Vui lòng nhấn 'Xem trước' để tính lại khoảng trang.");
    }

    private void BtnMoveUp_Click(object? sender, EventArgs e)
    {
        if (_isPreviewing) return;
        int idx = dgvArticles.CurrentRow?.Index ?? -1;
        if (idx <= 0 || idx >= _orderedRows.Count) return;

        var temp = _orderedRows[idx];
        _orderedRows[idx] = _orderedRows[idx - 1];
        _orderedRows[idx - 1] = temp;

        bool isEn = LanguageService.CurrentLanguage == "en";
        InvalidatePreview(isEn
            ? "Article order changed. Click 'Preview' to recalculate page ranges."
            : "Thứ tự bài đã thay đổi. Vui lòng nhấn 'Xem trước' để tính lại khoảng trang.");

        PopulateGrid();

        if (idx - 1 < dgvArticles.Rows.Count)
        {
            dgvArticles.CurrentCell = dgvArticles.Rows[idx - 1].Cells["colCode"];
        }
        UpdateReorderButtons();
    }

    private void BtnMoveDown_Click(object? sender, EventArgs e)
    {
        if (_isPreviewing) return;
        int idx = dgvArticles.CurrentRow?.Index ?? -1;
        if (idx < 0 || idx >= _orderedRows.Count - 1) return;

        var temp = _orderedRows[idx];
        _orderedRows[idx] = _orderedRows[idx + 1];
        _orderedRows[idx + 1] = temp;

        bool isEn = LanguageService.CurrentLanguage == "en";
        InvalidatePreview(isEn
            ? "Article order changed. Click 'Preview' to recalculate page ranges."
            : "Thứ tự bài đã thay đổi. Vui lòng nhấn 'Xem trước' để tính lại khoảng trang.");

        PopulateGrid();

        if (idx + 1 < dgvArticles.Rows.Count)
        {
            dgvArticles.CurrentCell = dgvArticles.Rows[idx + 1].Cells["colCode"];
        }
        UpdateReorderButtons();
    }

    private async void BtnPreview_Click(object? sender, EventArgs e)
    {
        if (_isPreviewing || _snapshot == null || _orderedRows.Count == 0) return;

        bool isEn = LanguageService.CurrentLanguage == "en";

        // Xóa preview cũ ngay khi bắt đầu request mới để tránh nhầm lẫn kết quả
        _preview = null;
        btnApply.Enabled = false;
        foreach (DataGridViewRow row in dgvArticles.Rows)
        {
            row.Cells["colPdfPages"].Value = "--";
            row.Cells["colNewRange"].Value = "--";
        }

        int requestEpoch = ++_previewEpoch;
        var requestSnapshot = _snapshot;
        var requestRows = _orderedRows.Select(r => r with { }).ToArray();
        int requestStartPage = (int)numStartPage.Value;

        _isPreviewing = true;
        var prevCursor = Cursor;
        Cursor = Cursors.WaitCursor;

        numStartPage.Enabled = false;
        btnMoveUp.Enabled = false;
        btnMoveDown.Enabled = false;
        btnPreview.Enabled = false;
        btnApply.Enabled = false;

        lblStatus.ForeColor = Color.FromArgb(71, 85, 105);
        lblStatus.Text = isEn
            ? "Calculating pagination preview from PDF files..."
            : "Đang tính toán phân trang từ file PDF...";

        var pin = new NguoiDungService.SelfProfilePin();
        var pinnedRole = AuthService.CurrentWorkRole;
        var pinnedUser = AuthService.CurrentUser;
        long pinnedSession = JournalApiClient.CurrentSessionGeneration;

        bool IsCurrent() =>
            !IsDisposed && !Disposing && pin.IsCurrent
            && AuthService.CurrentWorkRole == pinnedRole
            && ReferenceEquals(AuthService.CurrentUser, pinnedUser)
            && JournalApiClient.CurrentSessionGeneration == pinnedSession;

        try
        {
            var result = await IssuePaginationService.PreviewAsync(requestSnapshot, requestRows, requestStartPage);

            // Kiểm tra sau await: phiên, form disposed, epoch và đúng context đang xem
            if (IsDisposed || Disposing || !IsCurrent()) return;
            if (requestEpoch != _previewEpoch || !ReferenceEquals(_snapshot, requestSnapshot)) return;
            if (_orderedRows.Count != requestRows.Length || !_orderedRows.Select(r => r.ArticleId).SequenceEqual(requestRows.Select(r => r.ArticleId))) return;

            if (result.Success && result.Preview != null)
            {
                _preview = result.Preview;
                PopulateGrid();
                btnApply.Enabled = true;
                lblStatus.Text = string.Empty;
            }
            else
            {
                _preview = null;
                btnApply.Enabled = false;
                lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
                lblStatus.Text = result.Error ?? (isEn
                    ? "Failed to generate pagination preview."
                    : "Chưa xem trước được phân trang.");
            }
        }
        catch (Exception ex)
        {
            if (IsDisposed || Disposing || !IsCurrent()) return;
            if (requestEpoch != _previewEpoch) return;

            _preview = null;
            btnApply.Enabled = false;
            lblStatus.ForeColor = Color.FromArgb(220, 38, 38);
            lblStatus.Text = (isEn ? "Error calculating pagination: " : "Lỗi khi tính toán phân trang: ") + ex.Message;
        }
        finally
        {
            _isPreviewing = false;
            if (!IsDisposed && !Disposing)
            {
                Cursor = prevCursor;
                if (requestEpoch == _previewEpoch)
                {
                    numStartPage.Enabled = true;
                    btnPreview.Enabled = true;
                    UpdateReorderButtons();
                }
            }
        }
    }

    private void BtnApply_Click(object? sender, EventArgs e)
    {
        if (_preview == null || _snapshot == null) return;

        bool isEn = LanguageService.CurrentLanguage == "en";

        var pin = new NguoiDungService.SelfProfilePin();
        var pinnedRole = AuthService.CurrentWorkRole;
        var pinnedUser = AuthService.CurrentUser;
        long pinnedSession = JournalApiClient.CurrentSessionGeneration;

        bool IsCurrent() =>
            !IsDisposed && !Disposing && pin.IsCurrent
            && AuthService.CurrentWorkRole == pinnedRole
            && ReferenceEquals(AuthService.CurrentUser, pinnedUser)
            && JournalApiClient.CurrentSessionGeneration == pinnedSession;

        if (!IsCurrent())
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Session or account has changed. Please reload the issue dossier."
                    : "Phiên làm việc hoặc tài khoản đã thay đổi. Vui lòng tải lại hồ sơ số.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!IssuePreparationService.IsCurrent(_snapshot) || !IssuePreparationService.GetPermissions(_snapshot).CanSave)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Session or permissions have changed. Please reload the issue dossier."
                    : "Phiên làm việc hoặc quyền đã thay đổi. Vui lòng tải lại hồ sơ số.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        int applyEpoch = _previewEpoch;
        var applySnapshot = _snapshot;
        var applyPreview = _preview;
        var applyRows = _orderedRows.Select(r => r with { }).ToArray();
        int applyStartPage = (int)numStartPage.Value;

        if (applyPreview.StartPage != applyStartPage || applyPreview.Rows.Count != applyRows.Length)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Pagination parameters have changed. Please click 'Preview' again."
                    : "Tham số phân trang đã thay đổi. Vui lòng nhấn 'Xem trước' lại.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Kiểm tra đối chiếu trước khi hiện xác nhận
        for (int i = 0; i < applyRows.Length; i++)
        {
            if (applyPreview.Rows[i].ArticleId != applyRows[i].ArticleId || applyPreview.Rows[i].EvidenceRevision != applyRows[i].EvidenceRevision)
            {
                MessageBox.Show(
                    this,
                    isEn
                        ? "Article order or evidence revision does not match the preview. Please click 'Preview' again."
                        : "Thứ tự bài báo hoặc phiên bản chứng thực không khớp với bản xem trước. Vui lòng nhấn 'Xem trước' lại.",
                    isEn ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
        }

        string prompt = isEn
            ? "Applying this pagination will update the planned page ranges for articles in the current issue dossier but will not save to the database yet (you must click 'Save Issue' in the preparation screen to complete).\n\nDo you want to apply these page ranges?"
            : "Áp dụng phân trang này sẽ cập nhật khoảng trang dự kiến cho các bài báo trong hồ sơ số hiện tại nhưng chưa lưu lên cơ sở dữ liệu (cần bấm 'Lưu số tạp chí' ở màn hình chuẩn bị để hoàn tất).\n\nBạn có chắc chắn muốn áp dụng?";

        string title = isEn ? "Confirm Apply Pagination" : "Xác nhận áp dụng phân trang";

        var dr = MessageBox.Show(
            this,
            prompt,
            title,
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question,
            MessageBoxDefaultButton.Button2);

        if (dr != DialogResult.Yes) return;

        // TÁI KIỂM TRA NGHIÊM NGẶT SAU HỘP THOẠI XÁC NHẬN (sau Yes)
        if (IsDisposed || Disposing || !IsCurrent())
        {
            ConfirmedRows = null;
            return;
        }

        if (applyEpoch != _previewEpoch || !ReferenceEquals(_snapshot, applySnapshot) || !ReferenceEquals(_preview, applyPreview))
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Context or preview changed while waiting for confirmation. Please preview again."
                    : "Ngữ cảnh hoặc kết quả xem trước đã thay đổi trong khi chờ xác nhận. Vui lòng xem trước lại.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            ConfirmedRows = null;
            return;
        }

        if (_snapshot == null || !IssuePreparationService.IsCurrent(_snapshot) || !IssuePreparationService.GetPermissions(_snapshot).CanSave)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Session or permissions have changed. Please reload the issue dossier."
                    : "Phiên làm việc hoặc quyền đã thay đổi. Vui lòng tải lại hồ sơ số.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            ConfirmedRows = null;
            return;
        }

        if (_preview == null || _preview.Revision != _snapshot.Revision || _preview.StartPage != applyStartPage || _preview.Rows.Count != applyRows.Length)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Preview revision or parameters no longer match the current issue. Please preview again."
                    : "Phiên bản hoặc tham số xem trước không còn khớp với hồ sơ số hiện tại. Vui lòng xem trước lại.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            ConfirmedRows = null;
            return;
        }

        bool matchesAfterConfirm = true;
        for (int i = 0; i < applyRows.Length; i++)
        {
            if (i >= _orderedRows.Count || _orderedRows[i].ArticleId != applyRows[i].ArticleId)
            {
                matchesAfterConfirm = false;
                break;
            }
            if (_preview.Rows[i].ArticleId != applyRows[i].ArticleId || _preview.Rows[i].EvidenceRevision != applyRows[i].EvidenceRevision)
            {
                matchesAfterConfirm = false;
                break;
            }
        }

        if (!matchesAfterConfirm)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Article order or evidence revision has changed. Please preview again."
                    : "Thứ tự bài báo hoặc phiên bản chứng thực đã thay đổi. Vui lòng xem trước lại.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            ConfirmedRows = null;
            return;
        }

        ConfirmedRows = _preview.Rows.Select(r => new IssuePreparationRow(
            r.ArticleId,
            r.StartPage,
            r.EndPage,
            r.EvidenceRevision)).ToArray();

        DialogResult = DialogResult.OK;
        Close();
    }
}
