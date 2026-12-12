using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    // Overview ordering only; this never grants permission to change a workflow.
    private static int ArticlePriority(ReviewWorkspaceArticle article)
    {
        if (article.IsClosed) return 7;
        if (!IsCurrentReviewArticle(article)) return 6;
        if (article.OverdueAssignments > 0) return 0;
        if (article.QueueAttention) return 1;
        if (article.AwaitingInvitation || article.Assignments.Count == 0) return 2;
        if (article.Assignments.Any(a => a.Round == article.HighestObservedRound && a.IsDueSoon)) return 3;
        if (article.UnknownAssignments > 0 || article.Reviewing == 0 && article.WaitingResponses == 0) return 4;
        return 5;
    }

    private static DateTime NextReviewDeadline(ReviewWorkspaceArticle article) => article.Assignments
        .Where(a => a.Round == article.HighestObservedRound && a.RelevantDue.HasValue)
        .Select(a => a.RelevantDue!.Value.Date).DefaultIfEmpty(DateTime.MaxValue).Min();

    private static string ArticlePriorityText(ReviewWorkspaceArticle article, bool en) => ArticlePriority(article) switch
    {
        0 => en ? $"Overdue: {article.OverdueAssignments}" : $"Quá hạn: {article.OverdueAssignments} phân công",
        1 => en ? "Review invitations need attention" : "Cần xử lý lời mời",
        2 => article.AwaitingInvitation
            ? (en ? "Awaiting reviewer assignment" : "Chờ chỉ định người phản biện")
            : (en ? "No assignments" : "Chưa có phân công"),
        3 => en ? "Due within 3 days" : "Sắp đến hạn (3 ngày)",
        4 => article.UnknownAssignments > 0
            ? (en ? "Check assignment status" : "Cần kiểm tra trạng thái phân công")
            : article.CompletedStates >= 2
                ? (en ? "Evaluations completed" : "Đã xong vòng thẩm định")
                : article.CompletedStates > 0
                ? (en ? "Review returned evaluations" : "Cần kiểm tra kết quả phản biện")
                : (en ? "Check assignments" : "Cần kiểm tra phân công"),
        5 => en ? "In progress" : "Đang theo dõi",
        6 => (en ? "Moved to: " : "Đã chuyển bước: ") + article.Status,
        _ => en ? "Closed" : "Đã đóng"
    };

    private Color ReviewCellAttention(DataGridView grid,int rowIndex,int columnIndex)
    {
        if(rowIndex<0||columnIndex<0)return UITheme.TextPrimary;
        string column=grid.Columns[columnIndex].Name;
        object? source=grid.Rows[rowIndex].Tag;
        if(source is ReviewWorkspaceArticle article)
        {
            if(article.AwaitingInvitation&&column == "TienDo")return UITheme.TextPrimary;
            if(column=="HanTheoDoi")
            {
                int priority = ArticlePriority(article);
                if(priority is 0 or 1)return AttentionPresentation.Red;
                if(priority is 2 or 3 or 4)return AttentionPresentation.Gold;
            }
        }
        if(source is ReviewWorkspaceReviewer reviewer&&column=="QuaHan"&&reviewer.OverdueAssignments>0)return AttentionPresentation.Red;
        if(source is PhanCongPhanBien assignment&&column is "HanPhanHoi" or "HanNop")
        {
            var work=AllReviewScopeAssignments().FirstOrDefault(a=>a.AssignmentId==assignment.MaPhanCong);
            bool relevant=work!=null&&(column=="HanPhanHoi"?work.Kind==ReviewWorkKind.WaitingResponse:work.Kind==ReviewWorkKind.Reviewing);
            if(relevant&&work!.IsOverdue)return AttentionPresentation.Red;
            if(relevant&&work!.IsDueSoon)return AttentionPresentation.Gold;
        }
        return UITheme.TextPrimary;
    }
}
