using System.Drawing;
using System.Net;
using System.Text;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmPhieuDanhGiaDialog : Form
    {
        private readonly int _maPhanCong;
        private PhanCongPhanBien? _pc;
        private PhieuDanhGia? _phieu;
        private readonly List<(Control Section, TextBox Text)> _webComments = new();
        private readonly List<TextBox> _allCommentBoxes = new();
        private IReadOnlyList<ReviewCommentSection> _comments = Array.Empty<ReviewCommentSection>();

        public FrmPhieuDanhGiaDialog() : this(0, null) { }

        public FrmPhieuDanhGiaDialog(int maPhanCong, PhanCongPhanBien? pc = null)
        {
            _maPhanCong = maPhanCong;
            _pc = pc;
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            _webComments.Add((webSection0, txtWebComment0));
            _webComments.Add((webSection1, txtWebComment1));
            _webComments.Add((webSection2, txtWebComment2));
            _webComments.Add((webSection3, txtWebComment3));
            _webComments.Add((webSection4, txtWebComment4));
            _webComments.Add((webSection5, txtWebComment5));
            _webComments.Add((webSection6, txtWebComment6));
            _webComments.Add((webSection7, txtWebComment7));
            _allCommentBoxes.AddRange(new[] {
                txtWebComment0, txtWebComment1, txtWebComment2, txtWebComment3,
                txtWebComment4, txtWebComment5, txtWebComment6, txtWebComment7,
                txtLegacyComments, txtNhanXetBaoMat
            });
            foreach (var tb in _allCommentBoxes)
            {
                tb.MouseWheel += CommentBox_MouseWheel;
            }
            ConfigureReceivedEvaluation();
            if (!DesignMode)
            {
                LanguageService.OnLanguageChanged += OnLanguageChangedHandler;
                RenderEvaluation();
                Shown += (_, _) => { if (_maPhanCong > 0) _evaluationLoadTask = ReadEvaluationAsync(); };
                ActiveControl = btnRefresh.Enabled ? btnRefresh : btnOpenDecision;
            }
        }

        private void OnLanguageChangedHandler()
        {
            if (IsDisposed) return;
            if (InvokeRequired) { BeginInvoke((Action)(() => { if (!IsDisposed) RenderEvaluation(); })); return; }
            RenderEvaluation();
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            base.OnHandleDestroyed(e);
        }

        private void BtnClose_Click(object? sender, EventArgs e) => Close();

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // AutoScale can make the designed size taller than the working area at 125–200% DPI.
            var area = Screen.FromControl(Owner ?? this).WorkingArea;
            int margin = Math.Max(8, (int)Math.Round(12 * DeviceDpi / 96.0));
            area.Inflate(-margin, -margin);
            MinimumSize = new Size(Math.Min(MinimumSize.Width, area.Width), Math.Min(MinimumSize.Height, area.Height));
            Size = new Size(Math.Min(Width, area.Width), Math.Min(Height, area.Height));
            Location = new Point(area.Left + (area.Width - Width) / 2, area.Top + (area.Height - Height) / 2);
            scrollBody.ClientSizeChanged += (_, _) => AdjustAllTextBoxHeights();
            AdjustAllTextBoxHeights();
        }

        private void RenderEvaluation(string? error = null)
        {
            error ??= _evaluationError;
            bool isEn = LanguageService.CurrentLanguage == "en";
            SuspendLayout();
            contentLayout.SuspendLayout();

            Text = isEn ? "Peer Review Evaluation Form · JST" : "Phiếu đánh giá phản biện - JST";
            if (lblHeading1 != null) lblHeading1.Text = isEn ? "JOURNAL OF SCIENCE AND TECHNOLOGY" : "TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ";
            if (subtitle != null) subtitle.Text = isEn ? "Double-blind Peer Review Evaluation Form" : "Phản biện kín hai chiều · Ẩn danh tác giả và chuyên gia phản biện";
            if (lblHeading2 != null) lblHeading2.Text = isEn ? "REVIEWER CONCLUSION and RECOMMENDATION" : "KẾT LUẬN VÀ KIẾN NGHỊ CỦA CHUYÊN GIA";

            string code = _pc?.MaBaiBao > 0 ? $"[JST-{_pc.MaBaiBao:D4}] " : "";
            lblManuscriptTitle.Text = isEn 
                ? $"Manuscript: {code}{_pc?.TieuDeBaiBao ?? "No manuscript information"}" 
                : $"Bản thảo: {code}{_pc?.TieuDeBaiBao ?? "Chưa có thông tin bản thảo"}";
            string deadline = _pc?.HanHoanThanh?.ToString("dd/MM/yyyy") ?? (isEn ? "None" : "Chưa có");
            lblReviewerMeta.Text = isEn
                ? $"Reviewer: {_pc?.TenPhanBien ?? "Not assigned"}  •  Affiliation: {_pc?.DonViPhanBien ?? "No affiliation"}\nRound {_pc?.SoVong ?? 1}  •  Deadline: {deadline}"
                : $"Phản biện: {_pc?.TenPhanBien ?? "Chưa có thông tin"}  •  Đơn vị: {_pc?.DonViPhanBien ?? "Chưa có thông tin"}\nVòng {_pc?.SoVong ?? 1}  •  Hạn nộp: {deadline}";
            
            bool submitted = _phieu != null;
            bool completed = _pc?.DaDanhGia == true || PhanBienService.IsReviewCompleted(_pc);
            lblStatusBadge.Text = submitted ? (isEn ? "EVALUATION SUBMITTED" : "ĐÃ NỘP PHIẾU ĐÁNH GIÁ")
                : !string.IsNullOrWhiteSpace(error) ? (isEn ? "FAILED TO LOAD EVALUATION" : "CHƯA TẢI ĐƯỢC PHIẾU")
                : completed ? (isEn ? "COMPLETED ASSIGNMENT · NO EVALUATION" : "PHÂN CÔNG HOÀN TẤT · CHƯA CÓ PHIẾU")
                : (isEn ? "EVALUATION NOT SUBMITTED" : "CHƯA NỘP PHIẾU ĐÁNH GIÁ");
            lblStatusBadge.BackColor = System.Drawing.Color.Transparent;
            lblStatusBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            
            string reviewDateStr = _phieu == null || _phieu.NgayDanhGia == default ? (isEn ? "Not recorded" : "Chưa có thông tin") : _phieu.NgayDanhGia.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
            lblSummary.Text = submitted
                ? (isEn ? $"Reviewer evaluation received · Review date: {reviewDateStr}" : $"Đã tiếp nhận phiếu của chuyên gia · Ngày đánh giá: {reviewDateStr}")
                : !string.IsNullOrWhiteSpace(error) ? (isEn ? $"Could not load the evaluation. {error}\nSelect Refresh to retry." : $"Chưa tải được phiếu đánh giá. {error}\nĐóng và mở lại phiếu để thử lại.")
                : completed ? (isEn ? "Review completed but content not loaded. Select Refresh to check again." : "Người phản biện đã nộp phiếu nhưng chưa tải được nội dung. Đóng và mở lại phiếu để kiểm tra.")
                : (isEn ? "No submitted evaluation found. Reviewers submit their evaluations on the web portal." : "Chưa có phiếu đánh giá đã nộp. Chuyên gia nộp phiếu trên web.");

            // The current web review form collects comments and a recommendation only.
            // Keep historical numeric data in the model without adding it to this form.
            pnlScores.Visible = false;

            webSection0Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[0], isEn);
            webSection1Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[1], isEn);
            webSection2Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[2], isEn);
            webSection3Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[3], isEn);
            webSection4Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[4], isEn);
            webSection5Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[5], isEn);
            webSection6Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[6], isEn);
            webSection7Title.Text = ReviewEvaluationContent.GetSectionTitle(ReviewEvaluationContent.WebLabels[7], isEn);

            _comments = ReviewEvaluationContent.Parse(_phieu?.NhanXetChoTacGia);
            bool structured = _comments.Count == ReviewEvaluationContent.WebLabels.Length;
            for (int i = 0; i < _webComments.Count; i++)
            {
                _webComments[i].Section.Visible = submitted && structured;
                _webComments[i].Text.Text = structured ? DisplayComment(_comments[i].Text, isEn) : "";
            }
            legacyComments.Visible = submitted && !structured;
            legacyCommentsTitle.Text = isEn ? "Comments for the author" : "Nhận xét gửi tác giả";
            txtLegacyComments.Text = _comments.Count==1&&_comments[0].Title=="Nhận xét gửi tác giả"
                ? DisplayComment(_comments[0].Text,isEn)
                : string.Join("\r\n\r\n", _comments.Select(c => ReviewEvaluationContent.GetSectionTitle(c.Title, isEn) + ":\r\n" + DisplayComment(c.Text, isEn)));
            confidentialSection.Visible = submitted;
            confidentialSectionTitle.Text = isEn ? "Private comments to the Editorial Board" : "Nhận xét riêng gửi Ban biên tập";
            txtNhanXetBaoMat.Text = submitted ? DisplayComment(_phieu!.NhanXetBaoMat, isEn) : "";
            lblRecommendation.Text = submitted ? ReviewEvaluationContent.Recommendation(_phieu!.KienNghi, isEn) : (isEn ? "No recommendation recorded" : "Chưa có kiến nghị");
            lblRecommendation.BackColor = Color.Transparent;
            lblRecommendation.ForeColor = UI.Styles.UITheme.TextPrimary;

            btnExportPrint.Text = isEn ? "Export / Print" : "Xuất phiếu đánh giá";
            btnOpenDecision.Text = isEn ? "View article details" : "Xem chi tiết bài báo";
            btnRefresh.Text = isEn ? "Refresh" : "Làm mới";
            if (closeButton != null) closeButton.Text = isEn ? "Close" : "Đóng";

            btnExportPrint.Enabled = submitted;
            btnOpenDecision.Enabled = _pc?.MaBaiBao > 0;
            btnRefresh.Enabled = _maPhanCong > 0;
            AdjustAllTextBoxHeights();
            contentLayout.ResumeLayout(true);
            ResumeLayout(true);
            FitReceivedEvaluation();
        }

        private static string DisplayComment(string? text, bool isEn = false) => string.IsNullOrWhiteSpace(text) 
            ? (isEn ? "No comments provided in this section." : "Không có nhận xét ở mục này.") 
            : text.ReplaceLineEndings("\r\n");

        private void CommentBox_MouseWheel(object? sender, MouseEventArgs e)
        {
            if (sender is TextBox tb && tb.ScrollBars != ScrollBars.Vertical)
            {
                if (e is HandledMouseEventArgs hme) hme.Handled = true;
                int currentY = -scrollBody.AutoScrollPosition.Y;
                int step = (e.Delta / 120) * 60;
                scrollBody.AutoScrollPosition = new Point(-scrollBody.AutoScrollPosition.X, Math.Max(0, currentY - step));
            }
        }

        private void AdjustAllTextBoxHeights()
        {
            if (contentLayout.ClientSize.Width <= 50) return;
            contentLayout.SuspendLayout();
            try
            {
                foreach (var tb in _allCommentBoxes)
                {
                    AdjustTextBoxHeight(tb);
                }
            }
            finally
            {
                contentLayout.ResumeLayout(true);
            }
        }

        private void AdjustTextBoxHeight(TextBox tb)
        {
            if (!tb.Visible) return;
            int availableWidth = Math.Max(150, contentLayout.ClientSize.Width - contentLayout.Padding.Horizontal - 24);
            int minHeight = (int)Math.Round(50 * DeviceDpi / 96.0);
            int maxHeight = int.MaxValue;
            int padding = (int)Math.Round(18 * DeviceDpi / 96.0);

            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                tb.Height = minHeight;
                tb.ScrollBars = ScrollBars.None;
                return;
            }

            using var graphics = tb.CreateGraphics();
            Size measured = TextRenderer.MeasureText(graphics, tb.Text, tb.Font, new Size(Math.Max(1,tb.ClientSize.Width-12), int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl);
            int targetHeight = measured.Height + padding;

            if (targetHeight > maxHeight)
            {
                tb.Height = maxHeight;
                tb.ScrollBars = ScrollBars.Vertical;
            }
            else
            {
                tb.Height = Math.Max(minHeight, targetHeight);
                tb.ScrollBars = ScrollBars.None;
            }
        }

        private static string DisplayComment(string? text) => string.IsNullOrWhiteSpace(text) ? "Không có nhận xét ở mục này." : text.ReplaceLineEndings("\r\n");

        private TableLayoutPanel CreateCommentSection(string title, out TextBox textBox, int height = 78)
        {
            var section = new TableLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1, Dock = DockStyle.Top, Margin = new Padding(0, 5, 0, 9) };
            section.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            section.Controls.Add(new Label { Text = title, AutoSize = true, Dock = DockStyle.Fill, Font = new Font(Font, FontStyle.Bold), ForeColor = Color.FromArgb(15, 23, 42), UseMnemonic = false, Margin = new Padding(0, 0, 0, 5) });
            textBox = new TextBox { Multiline = true, ReadOnly = true, ScrollBars = ScrollBars.Vertical, Dock = DockStyle.Top, Height = height, BackColor = Color.FromArgb(248, 250, 252), ForeColor = Color.FromArgb(15, 23, 42), Margin = Padding.Empty };
            section.Controls.Add(textBox);
            return section;
        }

        private void BtnRefresh_Click(object? sender, EventArgs e)
        {
            if (!_evaluationBusy) _evaluationLoadTask = ReadEvaluationAsync();
        }

        private void BtnOpenDecision_Click(object? sender, EventArgs e)
        {
            if (EvaluationScopeCurrent() && !_evaluationBusy && _pc?.MaBaiBao > 0)
            {
                using var form = new FrmChiTietBaiBao(_pc.MaBaiBao);
                var dr = form.ShowDialog(this);
                if (dr == DialogResult.OK || form.ParentRefreshRequired) { DialogResult = DialogResult.OK; Close(); }
            }
        }

        private void BtnExportPrint_Click(object? sender, EventArgs e)
        {
            if (_phieu == null || _evaluationBusy || !EvaluationScopeCurrent()) return;
            try
            {
                string tempPath = Path.Combine(Path.GetTempPath(), $"BM04_PhieuDanhGia_{_maPhanCong}_{DateTime.Now.Ticks}.html");
                File.WriteAllText(tempPath, GenerateEvaluationFormHtml(), Encoding.UTF8);
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo { FileName = tempPath, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                MessageBox.Show(
                    isEn ? $"Unable to export review evaluation form: {ex.Message}" : $"Không thể tạo bản in phiếu đánh giá: {ex.Message}",
                    LanguageService.Get("Error") ?? "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GenerateEvaluationFormHtml()
        {
            if (_phieu == null) throw new InvalidOperationException("Chưa có nội dung phiếu đã nộp để in.");
            static string E(string? value) => WebUtility.HtmlEncode(value ?? "");
            string code = _pc?.MaBaiBao > 0 ? $"JST-{_pc.MaBaiBao:D4}" : "Chưa có mã";
            var html = new StringBuilder($@"<!DOCTYPE html><html lang='vi'><head><meta charset='utf-8'>
<title>Phiếu nhận xét · {E(code)}</title><style>
body {{ font: 12pt 'Times New Roman',serif; color:#0f172a; line-height:1.5; margin:32px auto; max-width:820px; padding:0 24px; }}
h1 {{ font-size:18pt; text-align:center; }} h2 {{ font-size:13pt; border-bottom:1px solid #cbd5e1; margin-top:24px; }}
h3 {{ font-size:12pt; margin-bottom:6px; }} .comment {{ white-space:pre-wrap; overflow-wrap:anywhere; border:1px solid #e2e8f0; padding:10px; }}
.private {{ border:1px solid #b45309; padding:12px; margin-top:24px; }} .actions {{ margin:24px 0; text-align:center; }}
@media print {{ body {{ margin:0; max-width:none; }} .actions {{ display:none; }} h2,h3 {{ break-after:avoid; }} }}
</style></head><body><p><strong>TRƯỜNG ĐẠI HỌC CÔNG THƯƠNG THÀNH PHỐ HỒ CHÍ MINH<br>TẠP CHÍ KHOA HỌC VÀ CÔNG NGHỆ</strong></p>
<h1>PHIẾU NHẬN XÉT VÀ ĐÁNH GIÁ PHẢN BIỆN</h1>
<p><strong>Bản thảo:</strong> [{E(code)}] {E(_pc?.TieuDeBaiBao)}<br>
<strong>Chuyên gia phản biện:</strong> {E(_pc?.TenPhanBien)}<br>
<strong>Đơn vị:</strong> {E(_pc?.DonViPhanBien)}<br>
<strong>Vòng phản biện:</strong> {_pc?.SoVong ?? 1}<br>
<strong>Ngày đánh giá:</strong> {(_phieu.NgayDanhGia == default ? "Chưa có thông tin" : _phieu.NgayDanhGia.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"))}</p>
<p><em>Hồ sơ dành cho Ban biên tập · Phản biện kín hai chiều.</em></p>");
            html.Append("<h2>Nhận xét gửi tác giả</h2>");
            foreach (var comment in ReviewEvaluationContent.Parse(_phieu.NhanXetChoTacGia))
                html.Append($"<h3>{E(comment.Title)}</h3><div class='comment'>{E(DisplayComment(comment.Text))}</div>");
            html.Append($"<h2>Kết luận và kiến nghị</h2><p><strong>{E(ReviewEvaluationContent.Recommendation(_phieu.KienNghi))}</strong></p>");
            html.Append($"<section class='private'><h2>Nhận xét riêng gửi Ban biên tập</h2><p>Ý kiến nội bộ, không gửi tác giả.</p><div class='comment'>{E(DisplayComment(_phieu.NhanXetBaoMat))}</div></section>");
            html.Append("<div class='actions'><button onclick='window.print()'>In phiếu / Lưu PDF</button></div></body></html>");
            return html.ToString();
        }
    }
}
