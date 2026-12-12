using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private bool _caseRowResizePending;
    private bool _resizingCaseRows;
    private DateTime _articleCasesAsOfDate;

    private void BindArticleCaseRows()
    {
        void Schedule()
        {
            if (_caseRowResizePending || _resizingCaseRows || IsDisposed || !IsHandleCreated) return;
            _caseRowResizePending = true;
            BeginInvoke((Action)(() =>
            {
                _caseRowResizePending = false;
                if (IsDisposed) return;
                _resizingCaseRows = true;
                try { foreach (DataGridViewRow row in dgvArticles.Rows) FitArticleCaseRow(row); }
                finally { _resizingCaseRows = false; }
            }));
        }
        dgvArticles.ColumnWidthChanged += (_, _) => Schedule();
        dgvArticles.DataBindingComplete += (_, _) => Schedule();
        dgvArticles.SizeChanged += (_, _) => Schedule();
        dgvArticles.Sorted += (_, _) => Schedule();
    }

    private static WorkCaseTone CaseTone(ArticleWorkCase value) => value switch
    {
        ArticleWorkCase.ReviewOverdue or ArticleWorkCase.InvitationExpired => WorkCaseTone.Danger,
        ArticleWorkCase.MissingReviewers or ArticleWorkCase.ConflictingReviews => WorkCaseTone.Warning,
        _ => WorkCaseTone.Ready
    };

    private int ArticleBadgeHeight(string text, int width) => Math.Max(WorkCaseBadge.Height(this),
        WorkspaceTextMetrics.Measure(dgvArticles, text, UITheme.FontBody, new Size(Math.Max(1, width - Px(12)), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + Px(8));

    private void UpdateArticleCaseText(DataGridViewRow row)
    {
        if (row.Cells["CanXuLy"].Tag is not IReadOnlyList<ArticleWorkCase> cases) return;
        row.Cells["CanXuLy"].Value = string.Join(" · ", cases.Select(value =>
            ArticleWorkCases.Caption(value, LanguageService.CurrentLanguage == "en", (row.Tag as QL_TapChi_WinForms.Models.BaiBao)?.WorkflowState)));
        FitArticleCaseRow(row);
    }

    private void FitArticleCaseRow(DataGridViewRow row)
    {
        int baseHeight = WorkspaceRowDensity.TitleHeight(dgvArticles, row, "TieuDe",
            (row.Tag as QL_TapChi_WinForms.Models.BaiBao)?.TieuDe);
        if (row.Tag is QL_TapChi_WinForms.Models.BaiBao article)
        {
            int authorWidth = Math.Max(1, dgvArticles.Columns["TacGia"].Width - Px(20));
            int authorHeight = WorkspaceTextMetrics.Measure(dgvArticles, article.TenTacGia ?? "—", UITheme.FontBody,
                new Size(authorWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            int fieldHeight = WorkspaceTextMetrics.Measure(dgvArticles, LanguageService.TranslateField(article.TenChuyenNganh), UITheme.FontBody,
                new Size(authorWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            baseHeight = Math.Max(baseHeight, authorHeight + fieldHeight + Px(14));
        }
        if (row.Tag is QL_TapChi_WinForms.Models.BaiBao b)
        {
            bool en = LanguageService.CurrentLanguage == "en";
            int handlerWidth = Math.Max(1, dgvArticles.Columns["TrangThai"].Width - Px(20));
            int handlerHeight = WorkspaceTextMetrics.Measure(dgvArticles, WorkflowHandlerText.Resolve(b, en), UITheme.FontBody,
                new Size(handlerWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            baseHeight = Math.Max(baseHeight, handlerHeight + Px(14));
        }
        row.Height = baseHeight;
    }

    internal static string GetEditorActionText(QL_TapChi_WinForms.Models.BaiBao article, bool en)
    {
        if (article == null) return en ? "Open manuscript" : "Mở bài báo";

        // Only the withdrawal/concern labels depend on the optional extensions; step labels always follow the
        // workflow state, the same way WorkflowListNavigation chooses the screen.
        if (article.WorkflowState is { } ws)
        {
            bool extensions = QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.ExtensionsEnabled;
            if (extensions && ws.WithdrawalKnown && ws.HasWithdrawal)
                return en ? "Withdrawal" : "Xử lý rút bài";
            if (extensions && ws.ConcernsKnown && (ws.HasConcern || ws.HasConcernResolution))
                return en ? "Concern" : "Xử lý phản ánh";

            int code = ws.Cases.Where(c => QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.IncludesCase((int)c) && c != QL_TapChi_WinForms.Models.WorkflowListCase.Unverified).Select(c => (int)c).FirstOrDefault();
            if (code is >= 130 and <= 137 or (>= 170 and <= 172))
                return en ? "Proofing" : "Chế bản";
            if (code is >= 160 and <= 165)
                return en ? "Amendment" : "Đính chính";
            if (code is 147 or 152 or (>= 148 and <= 151) or 153)
            {
                if (code is 148) return en ? "View dossier" : "Xem hồ sơ";
                if (code is 149) return en ? "View roster" : "Xem phân công";
                return en ? "Re-review" : "Tái phản biện";
            }
            if (code is (>= 193 and <= 196) or 198)
            {
                if (code is 193) return en ? "View dossier" : "Xem hồ sơ";
                return en ? "Supplemental" : "Phản biện bổ sung";
            }
            if (code is 144 or 191)
                return en ? "View proposal" : "Xem tờ trình";
            if (code is (>= 190 and <= 192) or 197)
                return en ? "Proposal" : "Lập tờ trình";
            if (code is >= 140 and <= 146)
                return en ? "Proposal" : "Lập tờ trình";
        }

        if (article.TrangThai is "Chờ phản biện" or "Đang phản biện")
        {
            if (article.WorkflowState?.Cases.Any(c => c is QL_TapChi_WinForms.Models.WorkflowListCase.InitialProposalPending or QL_TapChi_WinForms.Models.WorkflowListCase.ProposalPending) == true)
                return en ? "View proposal" : "Xem tờ trình";

            if (article.WorkflowState?.Cases.Any(c => c is QL_TapChi_WinForms.Models.WorkflowListCase.InitialProposalDraft or QL_TapChi_WinForms.Models.WorkflowListCase.InitialProposalReturned) == true)
                return en ? "Proposal" : "Lập tờ trình";

            if (article.WorkflowState?.Cases.Any(c => (int)c == (int)ArticleWorkCase.ReviewsReady) == true)
                return en ? "Proposal" : "Lập tờ trình";

            return en ? "Invite reviewer" : "Mời phản biện";
        }

        if (article.TrangThai is "Chờ quyết định")
            return en ? "View proposal" : "Xem tờ trình";

        if (article.TrangThai is "Chờ chỉnh sửa")
            return en ? "View dossier" : "Xem hồ sơ";

        if (article.TrangThai is "Đã gửi bản sửa")
            return en ? "Proposal" : "Lập tờ trình";

        if (article.TrangThai is "Chờ xuất bản" or "Đang chế bản" or "Chờ chuẩn bị bản in" or "Chấp nhận đăng" or "Đã chấp nhận" or "Sẵn sàng xuất bản" or "Chờ duyệt xuất bản")
            return en ? "Proofing" : "Chế bản";

        if (article.TrangThai is "Mới nộp" or "Chờ sơ duyệt" or "Đang sơ duyệt")
        {
            if (article.ScreeningStage is "PendingEic" or "HeldForVerification")
                return en ? "View screening" : "Xem sơ duyệt";
            return en ? "Screening" : "Sơ duyệt";
        }

        return en ? "Open manuscript" : "Mở bài báo";
    }

    private void PaintArticleCases(DataGridViewCellPaintingEventArgs e, Rectangle bounds)
    {
        if (e.Graphics == null || e.RowIndex < 0 || e.RowIndex >= dgvArticles.Rows.Count) return;
        if (dgvArticles.Rows[e.RowIndex].Tag is not QL_TapChi_WinForms.Models.BaiBao b) return;

        e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

        bool isEn = LanguageService.CurrentLanguage == "en";
        string btnText = GetEditorActionText(b, isEn);

        int Px(int n) => (int)Math.Round(n * dgvArticles.DeviceDpi / 96.0);
        var font = UITheme.FontSmallBold;
        int textWidth = TextRenderer.MeasureText(e.Graphics, btnText, font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
        int btnWidth = Math.Max(Px(130), textWidth + Px(16));
        btnWidth = Math.Min(btnWidth, Math.Max(Px(90), e.CellBounds.Width - Px(8)));
        int btnHeight = Px(30);
        int btnX = e.CellBounds.X + (e.CellBounds.Width - btnWidth) / 2;
        int btnY = e.CellBounds.Y + (e.CellBounds.Height - btnHeight) / 2;
        var btnRect = new Rectangle(btnX, btnY, btnWidth, btnHeight);

        using (var path = UITheme.CreateRoundedRectangle(btnRect, 5))
        using (var bgBrush = new SolidBrush(Color.FromArgb(243, 248, 253)))
        using (var borderPen = new Pen(Color.FromArgb(29, 161, 242), 1))
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
            e.Graphics.FillPath(bgBrush, path);
            e.Graphics.DrawPath(borderPen, path);
        }

        TextRenderer.DrawText(e.Graphics, btnText, font, btnRect, Color.FromArgb(29, 161, 242),
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }

    private static string GetNextActionText(QL_TapChi_WinForms.Models.BaiBao b, bool en)
    {
        string work = QL_TapChi_WinForms.UI.Workflow.ThesisWorkflowText.Describe(b.WorkflowState, en);
        if (!string.IsNullOrWhiteSpace(work)) return work;
        return b.TrangThai switch
        {
            "Mới nộp" or "Chờ sơ duyệt" => en ? "Check manuscript" : "Kiểm tra hồ sơ ban đầu",
            "Đang sơ duyệt" => en ? "Continue screening" : "Tiếp tục kiểm tra hồ sơ",
            "Chờ phản biện" => en ? "Assign reviewer" : "Phân công phản biện",
            "Đang phản biện" => en ? "Track review progress" : "Theo dõi tiến độ phản biện",
            "Chờ quyết định" => en ? "Review proposal" : "Xem xét kết quả phản biện",
            "Yêu cầu chỉnh sửa" => en ? "Await author revisions" : "Chờ tác giả nộp bản sửa",
            "Đang chế bản" => en ? "Prepare publication" : "Kiểm tra bản in thử",
            "Chấp nhận đăng" => en ? "Ready to publish" : "Chuẩn bị xuất bản",
            "Xuất bản" => en ? "Published" : "Đã phát hành",
            _ => en ? "Check dossier" : "Kiểm tra hồ sơ"
        };
    }
}
