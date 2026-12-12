namespace QL_TapChi_WinForms.Services;

public enum IssueWorkflowStage { Unknown, Draft, Returned, PendingApproval, Published }

public readonly record struct IssueWorkflowAccess(
    bool CanView, bool CanCreate, bool CanEdit, bool CanSubmit, bool CanReturn, bool CanPublish);

public static class IssueWorkflowPolicy
{
    public static IssueWorkflowStage GetStage(string? status) => status?.Trim().ToUpperInvariant() switch
    {
        "ĐANG BIÊN TẬP" or "IN PROGRESS" => IssueWorkflowStage.Draft,
        "YÊU CẦU CHỈNH SỬA" or "CẦN CHỈNH SỬA" or "RETURNED" => IssueWorkflowStage.Returned,
        "ĐÃ ĐÓNG" or "CHỜ DUYỆT PHÁT HÀNH" or "CHỜ PHÁT HÀNH" or "ĐÃ DUYỆT PHÁT HÀNH" or "CLOSED" or "PENDING APPROVAL" => IssueWorkflowStage.PendingApproval,
        "ĐÃ XUẤT BẢN" or "PUBLISHED" => IssueWorkflowStage.Published,
        _ => IssueWorkflowStage.Unknown
    };

    public static IssueWorkflowAccess GetAccess(JournalWorkRole role, string? status)
    {
        var stage = GetStage(status);
        bool editor = role == JournalWorkRole.Editor;
        bool eic = role == JournalWorkRole.EditorInChief;
        bool editable = stage is IssueWorkflowStage.Draft or IssueWorkflowStage.Returned;
        bool pending = stage == IssueWorkflowStage.PendingApproval;
        return new(editor || eic, editor, editor && editable, editor && editable, eic && pending, eic && pending);
    }
}
