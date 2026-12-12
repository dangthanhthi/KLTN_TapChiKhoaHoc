using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcEicDashboard
{
    internal static string GetPendingActionText(EicApprovalItem item, bool en) => item.RequestTypeKey switch
    {
        "Screening" => item.RawStatus == "HeldForVerification"
            ? (en ? "Verify dossier" : "Kiểm tra thêm")
            : (en ? "Approve screening" : "Duyệt sơ duyệt"),
        "Decision" or "InitialReviewDecision" or "InitialReviewDispute" => item.RawStatus == "Stale"
            ? (en ? "Return to editor" : "Trả về biên tập viên")
            : !item.IsEligible || item.HasInconsistentStatus
                ? (en ? "Check conditions" : "Xem điều kiện")
                : (en ? "Make decision" : "Ra quyết định"),
        "RevisionDecision" => item.RawStatus == "Stale"
            ? (en ? "Return to editor" : "Trả về biên tập viên")
            : (en ? "Approve revision" : "Duyệt bản sửa"),
        "Dispute" => (item.DossierStatus.Contains("Đang chờ phản biện bổ sung") || item.DossierStatus.Contains("reviewing"))
            ? (en ? "Track review" : "Theo dõi phản biện")
            : (en ? "Assign reviewer" : "Chỉ định người phản biện"),
        "SupplementalReview" => item.RawStatus == "Stale"
            ? (en ? "Return to editor" : "Trả về biên tập viên")
            : (en ? "Approve reviewers" : "Duyệt thêm phản biện"),
        "RereviewRoster" => item.RawStatus == "Stale"
            ? (en ? "Return to editor" : "Trả về biên tập viên")
            : (en ? "Approve re-review" : "Duyệt phản biện lại"),
        "WithdrawalDossier" => item.RawStatus == "Stale"
            ? (en ? "Return to editor" : "Trả về biên tập viên")
            : (en ? "Approve withdrawal" : "Duyệt rút bài"),
        "PublishApproval" when item.Tag is BaiBao manuscript &&
            WorkflowHandlerText.Resolve(manuscript, false) != "Tổng biên tập"
            => en ? "View dossier" : "Xem hồ sơ",
        "PublishApproval" => en ? "Approve proof" : "Duyệt bản in",
        "IssueRelease" => en ? "Approve release" : "Duyệt phát hành",
        "PublicationAmendment" => en ? "Approve amendment" : "Duyệt đính chính",
        "ConcernResolution" => en ? "Resolve concern" : "Xử lý phản ánh",
        "ConcernIntake" => en ? "Triage concern" : "Thẩm tra đơn",
        _ => en ? "Process dossier" : "Xử lý hồ sơ"
    };

    internal static WorkCaseTone GetPendingActionTone(EicApprovalItem item)
    {
        if (item.RawStatus == "Stale" || item.HasInconsistentStatus || !item.IsEligible)
            return WorkCaseTone.Danger;
        if (item.RawStatus == "HeldForVerification" || item.RequestTypeKey is "Dispute" or "WithdrawalDossier" or "PublicationAmendment" or "ConcernResolution" or "ConcernIntake")
            return WorkCaseTone.Warning;
        return WorkCaseTone.Ready;
    }

    internal static string ResolveHandlerRole(EicApprovalItem? item, bool isEn)
    {
        return WorkflowHandlerText.Resolve(item, isEn);
    }

    private void DgvApprovals_DossierCasePainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null
            || dgvApprovals.Rows[e.RowIndex].Tag is not EicApprovalItem item) return;

        string colName = dgvApprovals.Columns[e.ColumnIndex].Name;
        if (colName == "colDossierStatus")
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            bool isEn = LanguageService.CurrentLanguage == "en";
            string handlerText = ResolveHandlerRole(item, isEn);

            int padL = (int)Math.Ceiling(10 * dgvApprovals.DeviceDpi / 96.0);
            int padT = (int)Math.Ceiling(6 * dgvApprovals.DeviceDpi / 96.0);
            var contentRect = new Rectangle(
                e.CellBounds.Left + padL,
                e.CellBounds.Top + padT,
                Math.Max(1, e.CellBounds.Width - padL * 2),
                Math.Max(1, e.CellBounds.Height - padT * 2)
            );

            Color handlerColor = item.HasInconsistentStatus || item.RawStatus == "Stale"
                ? Color.FromArgb(185, 28, 28)
                : UITheme.TextPrimary;

            using var fontHandler = new Font("Segoe UI", 13F, FontStyle.Regular);

            TextRenderer.DrawText(e.Graphics, handlerText, fontHandler,
                contentRect, handlerColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);

            e.Handled = true;
        }
        else if (colName == "colAction")
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            bool isEn = LanguageService.CurrentLanguage == "en";
            string btnText = GetPendingActionText(item, isEn);
            int Px(int n) => (int)Math.Round(n * dgvApprovals.DeviceDpi / 96.0);

            using var fontAction = new Font("Segoe UI", 13F, FontStyle.Bold);
            int textWidth = TextRenderer.MeasureText(e.Graphics, btnText, fontAction, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
            int btnWidth = textWidth + Px(24);
            btnWidth = Math.Min(btnWidth, Math.Max(Px(100), e.CellBounds.Width - Px(8)));
            int btnHeight = Px(38);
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

            TextRenderer.DrawText(e.Graphics, btnText, fontAction, btnRect, Color.FromArgb(29, 161, 242),
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

            e.Handled = true;
        }
    }
}
