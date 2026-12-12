using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

internal static class ProofProductionEntry
{
    internal static string Caption(BaiBao? article, bool en)
    {
        bool editor = AuthService.CurrentWorkRole == JournalWorkRole.Editor;
        if (!WorkflowListService.IsCurrent(article?.WorkflowState))
            return en ? "Open production dossier" : "Mở hồ sơ chế bản";

        var cases = article!.WorkflowState!.Cases;
        if (cases.Contains(WorkflowListCase.ProofChanges))
            return editor ? (en ? "Handle proof change request" : "Xử lý yêu cầu sửa bản in thử")
                : (en ? "View proof change request" : "Xem yêu cầu sửa bản in thử");
        if (cases.Contains(WorkflowListCase.ProofApproved))
            return editor ? (en ? "Complete production" : "Hoàn tất chế bản")
                : (en ? "View author approval" : "Xem tác giả duyệt bản in thử");
        if (cases.Contains(WorkflowListCase.ProofAwaitingAuthor) || cases.Contains(WorkflowListCase.ProofOverdue))
            return en ? "View author proof response" : "Xem phản hồi bản in thử";
        if (editor && cases.Contains(WorkflowListCase.ProofSaved))
            return en ? "Send proof to author" : "Gửi bản in thử cho tác giả";
        if (editor && cases.Contains(WorkflowListCase.ProofPreparing))
            return en ? "Prepare proof PDF" : "Chuẩn bị bản in thử";
        return en ? "Open production dossier" : "Mở hồ sơ chế bản";
    }
}
