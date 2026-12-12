using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private static IReadOnlyList<ArticleWorkCase> EvaluateReviewCases(ReviewWorkspaceArticle article) =>
        ArticleWorkCases.Evaluate(new BaiBao { MaBaiBao = article.ArticleId, TrangThai = article.Status, WorkflowState = article.Work },
            article.Assignments.Select(p => p.Source), TimeZoneHelper.VietnamToday);

    private static bool IsOverdueReviewCase(ArticleWorkCase value) =>
        value is ArticleWorkCase.ReviewOverdue or ArticleWorkCase.InvitationExpired;

    internal static string GetReviewActionText(ReviewWorkspaceArticle? article, bool en)
    {
        if (article == null) return en ? "Open manuscript" : "Mở bài báo";

        // Only the withdrawal/concern labels depend on the optional extensions; step labels follow the workflow state.
        if (article.Work is { } ws)
        {
            bool extensions = ThesisUiScope.ExtensionsEnabled;
            if (extensions && ws.WithdrawalKnown && ws.HasWithdrawal)
                return en ? "Withdrawal" : "Xử lý rút bài";
            if (extensions && ws.ConcernsKnown && (ws.HasConcern || ws.HasConcernResolution))
                return en ? "Concern" : "Xử lý phản ánh";

            int code = ws.Cases.Where(c => ThesisUiScope.IncludesCase((int)c) && c != WorkflowListCase.Unverified).Select(c => (int)c).FirstOrDefault();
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
                return en ? "Supplemental" : "Phản biện bổ sung";
            if (code is 144 or 191)
                return en ? "View proposal" : "Xem tờ trình";
            if (code is (>= 190 and <= 192) or 197)
                return en ? "Proposal" : "Lập tờ trình";
            if (code is >= 140 and <= 146)
                return en ? "Proposal" : "Lập tờ trình";
        }

        if (article.Work?.Cases.Any(c => c is WorkflowListCase.InitialProposalPending or WorkflowListCase.ProposalPending) == true)
            return en ? "View proposal" : "Xem tờ trình";

        if (article.Work?.Cases.Any(c => c is WorkflowListCase.InitialProposalDraft or WorkflowListCase.InitialProposalReturned) == true
            || article.Work?.Cases.Any(c => (int)c == (int)ArticleWorkCase.ReviewsReady) == true)
            return en ? "Proposal" : "Lập tờ trình";

        if (article.AwaitingInvitation || (article.WaitingResponses == 0 && article.Reviewing == 0 && !article.IsClosed))
            return en ? "Invite reviewer" : "Mời phản biện";

        return en ? "Track review" : "Theo dõi phản biện";
    }

    internal static string GetReviewDetailedStatus(ReviewWorkspaceArticle? article, IReadOnlyList<ArticleWorkCase> cases, bool en)
    {
        if (article == null) return en ? "Under review" : "Đang phản biện";
        if (article.IsClosed) return en ? "Closed" : "Đã đóng";
        if (!IsCurrentReviewArticle(article)) return article.Status;

        if (cases.Any(IsOverdueReviewCase) || article.OverdueAssignments > 0)
            return en ? "Review overdue" : "Phản biện quá hạn";

        if (cases.Contains(ArticleWorkCase.ConflictingReviews))
            return en ? "Conflicting reviews" : "Ý kiến phản biện bất đồng";

        if (cases.Contains(ArticleWorkCase.ReviewsReady) || article.CompletedStates >= 2)
            return en ? "Reviews completed (2/2)" : "Đã đủ 2 phiếu đánh giá";

        if (article.CompletedStates == 1)
        {
            if (cases.Contains(ArticleWorkCase.MissingReviewers))
                return en ? "Missing 1 reviewer" : "Thiếu 1 người phản biện";
            if (article.Reviewing >= 1)
                return en ? "Awaiting 1 evaluation" : "Thiếu 1 phiếu đánh giá";
            if (article.WaitingResponses >= 1)
                return en ? "Awaiting 1 evaluation" : "Thiếu 1 phiếu (chờ phản hồi)";
            return en ? "Missing 1 reviewer" : "Thiếu 1 người phản biện";
        }

        if (article.AwaitingInvitation || (article.Assignments.Count == 0 && article.Reviewing == 0 && article.WaitingResponses == 0 && !article.IsClosed))
            return en ? "Not yet invited" : "Chưa mời phản biện";

        if (cases.Contains(ArticleWorkCase.MissingReviewers))
        {
            if (article.Reviewing == 0 && article.WaitingResponses == 0 && article.CompletedStates == 0)
                return en ? "Not yet invited" : "Chưa mời phản biện";
            return en ? "Missing reviewers" : "Thiếu người phản biện";
        }


        if (article.Reviewing > 0)
            return en ? $"Under evaluation ({article.Reviewing})" : $"Đang thẩm định ({article.Reviewing} chuyên gia)";

        if (article.WaitingResponses > 0)
            return en ? $"Awaiting response ({article.WaitingResponses})" : $"Chờ phản hồi ({article.WaitingResponses} lời mời)";

        return en ? "Under review" : "Đang phản biện";
    }

    private static string GetReviewCaseCaption(ArticleWorkCase value, ReviewWorkspaceArticle? article, bool en, WorkflowListState? state)
    {
        if (value == ArticleWorkCase.MissingReviewers && article != null)
        {
            if (article.AwaitingInvitation || article.Assignments.Count == 0)
                return en ? "Assign at least 2 reviewers" : "Cần chỉ định tối thiểu 2 người phản biện";
            if (article.CompletedStates == 1)
                return en ? "Assign 1 more reviewer" : "Cần chỉ định thêm 1 người phản biện";
        }
        return ArticleWorkCases.Caption(value, en, state);
    }

    private static string GetReviewDefaultNextAction(ReviewWorkspaceArticle? article, bool en)
    {
        if (article == null) return en ? "Track review progress" : "Theo dõi tiến độ phản biện";
        if (article.CompletedStates == 1)
        {
            if (article.Reviewing >= 1)
                return en ? "1 submitted (1 under evaluation)" : "Đã nhận 1/2 phiếu (1 chuyên gia đang chấm)";
            if (article.WaitingResponses >= 1)
                return en ? "1 submitted (1 awaiting response)" : "Đã nhận 1/2 phiếu (1 lời mời chờ phản hồi)";
            return en ? "1 submitted (missing 1 reviewer)" : "Đã nhận 1/2 phiếu (cần mời thêm 1 người)";
        }
        if (article.CompletedStates >= 2)
            return en ? "Ready to summarize reviews" : "Sẵn sàng lập tờ trình sau phản biện";
        if (article.AwaitingInvitation || (article.Assignments.Count == 0 && !article.IsClosed))
            return en ? "Assign at least 2 reviewers" : "Cần chỉ định tối thiểu 2 người phản biện";
        if (article.Reviewing >= 2)
            return en ? "Track evaluation progress" : "Theo dõi tiến độ thẩm định";
        if (article.WaitingResponses >= 2)
            return en ? "Track invitation responses" : "Theo dõi phản hồi lời mời";
        return en ? "Track review progress" : "Theo dõi tiến độ phản biện";
    }

    private void ConfigureReviewCasePresentation()
    {
        var column = dgvArticles.Columns["CanXuLy"];
        column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        column.Width = (int)Math.Ceiling(155 * DeviceDpi / 96.0);
        column.MinimumWidth = (int)Math.Ceiling(145 * DeviceDpi / 96.0);
        dgvArticles.CellPainting += (_, e) =>
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null
                || dgvArticles.Columns[e.ColumnIndex].Name != "CanXuLy") return;
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
            var cases = dgvArticles.Rows[e.RowIndex].Cells["CanXuLy"].Tag as IReadOnlyList<ArticleWorkCase> ?? [];
            int pad = (int)Math.Ceiling(6 * DeviceDpi / 96.0);
            int inset = (int)Math.Ceiling(10 * DeviceDpi / 96.0);
            var bounds = new Rectangle(e.CellBounds.Left + inset, e.CellBounds.Top + pad,
                Math.Max(1, e.CellBounds.Width - 2 * inset), Math.Max(1, e.CellBounds.Height - 2 * pad));
            var article = dgvArticles.Rows[e.RowIndex].Tag as ReviewWorkspaceArticle;
            var work = article?.Work;
            bool en = LanguageService.CurrentLanguage == "en";
            string handlerText = WorkflowHandlerText.Resolve(article, cases, en);

            TextRenderer.DrawText(e.Graphics, handlerText, dgvArticles.Font,
                bounds, UITheme.TextPrimary,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
            e.Handled = true;
        };
        LanguageService.OnLanguageChanged += UpdateReviewCaseHeader;
        Disposed += (_, _) => LanguageService.OnLanguageChanged -= UpdateReviewCaseHeader;
        UpdateReviewCaseHeader();
    }

    private void UpdateReviewCaseHeader()
    {
        if (!IsDisposed) dgvArticles.Columns["CanXuLy"].HeaderText = WorkflowHandlerText.Header(LanguageService.CurrentLanguage == "en");
    }

    private int ReviewCaseHeight(string text, int width) => Math.Max(WorkCaseBadge.Height(this),
        TextRenderer.MeasureText(text, UITheme.FontBody, new Size(Math.Max(1, width - 12), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + (int)Math.Ceiling(8 * DeviceDpi / 96.0));

    private void FitReviewCaseRow(DataGridViewRow row)
    {
        int Px(int n)=>(int)Math.Round(n*DeviceDpi/96.0);
        int height=Px(42);
        using var graphics=dgvArticles.CreateGraphics();
        foreach(DataGridViewCell cell in row.Cells)
        {
            if(!cell.Visible || cell.OwningColumn!.Name=="CanXuLy")continue;
            int measured=TextRenderer.MeasureText(graphics,cell.Value?.ToString()??"",dgvArticles.Font,
                new Size(Math.Max(1,cell.OwningColumn.Width-Px(20)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+Px(12);
            height=Math.Max(height,measured);
        }
        int pad = (int)Math.Ceiling(6 * DeviceDpi / 96.0);
        var article = row.Tag as ReviewWorkspaceArticle;
        var cases = row.Cells["CanXuLy"].Tag as IReadOnlyList<ArticleWorkCase> ?? [];
        bool en = LanguageService.CurrentLanguage == "en";
        string handlerText = WorkflowHandlerText.Resolve(article, cases, en);
        int handlerH = TextRenderer.MeasureText(graphics, handlerText, dgvArticles.Font,
            new Size(Math.Max(1, dgvArticles.Columns["CanXuLy"].Width - 2 * pad), int.MaxValue),
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + 2 * pad;
        int required = handlerH;
        if(row.MinimumHeight!=Math.Max(Px(56),required))row.MinimumHeight=Math.Max(Px(56),required);
        if(row.Height!=Math.Max(height,required))row.Height=Math.Max(height,required);
    }
}
