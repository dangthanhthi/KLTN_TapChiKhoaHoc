using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

partial class UcQuanLySoTapChi
{
    private const TextFormatFlags IssueTitleFlags = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl;
    private bool _issueRowSizingQueued;

    private void FitIssueReadingColumns()
    {
        if (ManualGridColumnSizing.IsManual(dgvIssues)) return;
        using var graphics = dgvIssues.CreateGraphics();
        int Measure(string text, Font font) => TextRenderer.MeasureText(graphics, text, font).Width + Px(24);
        void Compact(string name, IEnumerable<string> values, Font font, int minimum, int maximum)
        {
            var column = dgvIssues.Columns[name];
            int width = Math.Max(Measure(column.HeaderText, UITheme.FontBodyBold), values.DefaultIfEmpty("").Max(text => Measure(text, font)));
            column.MinimumWidth = Px(minimum);
            column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            column.Width = Math.Clamp(width, Px(minimum), Px(maximum));
        }
        var issues = dgvIssues.Rows.Cast<DataGridViewRow>().Select(row => row.Tag).OfType<SoTapChi>().ToArray();
        Compact("TrangThai", issues.Select(issue => WorkflowHandlerText.Resolve(issue, LanguageService.CurrentLanguage == "en")), UITheme.FontBody, 170, 280);
        Compact("SoLuongBai", issues.Select(issue => LanguageService.CurrentLanguage == "en" ? $"{issue.SoLuongBai} articles" : $"{issue.SoLuongBai} bài"), UITheme.FontBody, 75, 110);
        Compact("NgayPhatHanh", new[] { "28/11/2026" }, UITheme.FontBody, 125, 155);
        // The action button is drawn at least 130px wide; leave a clear margin on both sides of it.
        bool en = LanguageService.CurrentLanguage == "en";
        int actionText = issues.Select(issue => GetIssueActionText(issue, en)).DefaultIfEmpty("")
            .Max(text => TextRenderer.MeasureText(graphics, text, UITheme.FontSmallBold).Width);
        var actionColumn = dgvIssues.Columns["colAction"];
        actionColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        actionColumn.MinimumWidth = Px(160);
        actionColumn.Width = Math.Max(Px(160), Math.Max(Px(130), actionText + Px(16)) + Px(32));
        dgvIssues.Columns["TenSo"].MinimumWidth = Px(220);
        dgvIssues.Columns["TenSo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
    }

    private void QueueIssueRowSizing()
    {
        if (_issueRowSizingQueued || IsDisposed || !IsHandleCreated) return;
        _issueRowSizingQueued = true;
        BeginInvoke((Action)(() =>
        {
            _issueRowSizingQueued = false;
            if (IsDisposed) return;
            ResizeIssueWorkspaceRows(dgvIssues);
            ResizeIssueWorkspaceRows(dgvArticlesInIssue);
        }));
    }

    private void ResizeIssueWorkspaceRows(DataGridView grid)
    {
        string column = grid == dgvIssues ? "TenSo" : "TieuDe";
        if (grid.IsDisposed || grid.Columns[column] == null) return;
        using var graphics = grid.CreateGraphics();
        using var titleFont = new Font("Segoe UI", 11F, FontStyle.Regular);
        using var metaFont = new Font("Segoe UI", 11F, FontStyle.Regular);
        int width = Math.Max(1, grid.Columns[column].Width - Px(20) - 2);
        int line = TextRenderer.MeasureText(graphics, "Ag", titleFont, new Size(width, int.MaxValue), IssueTitleFlags).Height;
        int meta = TextRenderer.MeasureText(graphics, "Ag", metaFont).Height;
        foreach (DataGridViewRow row in grid.Rows)
        {
            string text = grid == dgvIssues ? (row.Tag as SoTapChi)?.TenSoSach ?? "" : (row.Tag as BaiBao)?.TieuDe ?? "";
            int title = TextRenderer.MeasureText(graphics, text, titleFont, new Size(width, int.MaxValue), IssueTitleFlags).Height;
            row.MinimumHeight = Math.Max(Px(56), line + meta + Px(14) + 2);
            row.Height = Math.Max(row.MinimumHeight, Math.Min(Math.Max(line, title), line * 4) + meta + Px(14) + 2);
            if (grid != dgvIssues && row.Tag is BaiBao article)
            {
                // Article identity and names must fit the same fonts and wrapping used by the painter.
                row.Height = Math.Max(row.MinimumHeight, Math.Max(line, title) + meta + Px(14) + 2);
                int authorWidth = Math.Max(1, grid.Columns["TacGia"].Width - Px(20));
                int MeasureIdentity(string value) => TextRenderer.MeasureText(graphics, value, titleFont,
                    new Size(authorWidth, int.MaxValue), IssueTitleFlags).Height;
                string author = string.IsNullOrWhiteSpace(article.TenTacGia) ? "—" : article.TenTacGia;
                string field = string.IsNullOrWhiteSpace(article.TenChuyenNganh) ? "—" : LanguageService.TranslateField(article.TenChuyenNganh);
                row.Height = Math.Max(row.Height, MeasureIdentity(author) + MeasureIdentity(field) + Px(14) + 2);
            }
            bool isEn = LanguageService.CurrentLanguage == "en";
            string work = grid == dgvIssues ? WorkflowHandlerText.Resolve(row.Tag as SoTapChi, isEn)
                : WorkflowHandlerText.Resolve(row.Tag as BaiBao, isEn);
            string workColumn = grid == dgvIssues ? "TrangThai" : "TinhTrang";
            if (grid.Columns[workColumn] is {} wc)
            {
                row.Height = Math.Max(row.Height, TextRenderer.MeasureText(work, UITheme.FontBody,
                    new Size(Math.Max(1, wc.Width - Px(20)), int.MaxValue), IssueTitleFlags).Height + Px(22));
            }
        }
        grid.Invalidate();
    }

    private (Rectangle Title, Rectangle Meta) IssueTitleRectangles(Graphics graphics, Rectangle content, Font metaFont)
    {
        int metaHeight = TextRenderer.MeasureText(graphics, "Ag", metaFont).Height;
        int titleHeight = Math.Max(1, content.Height - metaHeight - Px(2) - 2);
        return (new Rectangle(content.Left, content.Top, content.Width, titleHeight),
            new Rectangle(content.Left, content.Top + titleHeight + Px(2), content.Width, metaHeight));
    }
}
