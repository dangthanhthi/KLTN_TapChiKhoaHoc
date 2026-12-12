using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class WorkspacePolicy
{
    private static readonly IReadOnlyList<WorkspaceMenuItem> EditorMenu = Array.AsReadOnly(new[]
    {
        new WorkspaceMenuItem(WorkspaceSection.EditorOverview, "Tổng quan", "Overview"),
        new WorkspaceMenuItem(WorkspaceSection.Intake, "Bản thảo và sơ duyệt", "Manuscripts and screening"),
        new WorkspaceMenuItem(WorkspaceSection.PeerReview, "Phản biện", "Peer review"),
        new WorkspaceMenuItem(WorkspaceSection.Revisions, "Bản sửa và tờ trình", "Revisions and proposals"),
        new WorkspaceMenuItem(WorkspaceSection.Copyediting, "Chế bản và Bản in thử", "Copyediting and proofs"),
        new WorkspaceMenuItem(WorkspaceSection.IssuePreparation, "Số tạp chí", "Journal issues"),
        new WorkspaceMenuItem(WorkspaceSection.Reports, "Thống kê và báo cáo", "Statistics and reports"),
        new WorkspaceMenuItem(WorkspaceSection.Categories, "Danh mục chuyên ngành", "Research fields")
    });

    private static readonly IReadOnlyList<WorkspaceMenuItem> EicMenu = Array.AsReadOnly(new[]
    {
        new WorkspaceMenuItem(WorkspaceSection.EicOverview, "Tổng quan", "Overview"),
        new WorkspaceMenuItem(WorkspaceSection.Decisions, "Duyệt bài báo", "Manuscript decisions"),
        new WorkspaceMenuItem(WorkspaceSection.Disputes, "Phản biện bất đồng", "Conflicting reviews",
            WorkspaceAvailability.Limited, "Chọn hồ sơ để xem các bước xử lý được phép.", "Select a dossier to see its available actions."),
        new WorkspaceMenuItem(WorkspaceSection.ProductionDossiers, "Hồ sơ chế bản", "Production dossiers"),
        new WorkspaceMenuItem(WorkspaceSection.IssueApproval, "Duyệt số tạp chí", "Issue approval"),
        new WorkspaceMenuItem(WorkspaceSection.Published, "Bài báo đã xuất bản", "Published"),
        new WorkspaceMenuItem(WorkspaceSection.Reports, "Thống kê và báo cáo", "Statistics and reports"),
        new WorkspaceMenuItem(WorkspaceSection.Categories, "Danh mục chuyên ngành", "Research fields"),
        new WorkspaceMenuItem(WorkspaceSection.InvitationTemplates, "Mẫu thư mời phản biện", "Reviewer invitation templates")
    });

    private static readonly IReadOnlyList<WorkspaceMenuItem> AdminMenu = Array.AsReadOnly(new[]
    {
        new WorkspaceMenuItem(WorkspaceSection.AdminOverview, "Tổng quan", "Overview"),
        new WorkspaceMenuItem(WorkspaceSection.Accounts, "Tài khoản và phân quyền", "Accounts and roles"),
        new WorkspaceMenuItem(WorkspaceSection.AuditLog, "Nhật ký hệ thống", "System audit log",
            WorkspaceAvailability.Unavailable, "Chưa hỗ trợ tìm kiếm trong toàn bộ nhật ký.", "A searchable, paginated server audit API is not available yet."),
        new WorkspaceMenuItem(WorkspaceSection.Operations, "Trạng thái dịch vụ", "Service operations",
            WorkspaceAvailability.Unavailable, "Chưa hỗ trợ xem trạng thái dịch vụ.", "Server service status APIs are not available yet."),
        new WorkspaceMenuItem(WorkspaceSection.Backups, "Sao lưu và phục hồi", "Backup and restore")
    });

    public static IReadOnlyList<WorkspaceMenuItem> GetMenu(JournalWorkRole role) => role switch
    {
        JournalWorkRole.Editor => EditorMenu,
        JournalWorkRole.EditorInChief => EicMenu,
        JournalWorkRole.Administrator => AdminMenu,
        _ => Array.Empty<WorkspaceMenuItem>()
    };

    public static WorkspaceSection? GetDefaultSection(JournalWorkRole role) => role switch
    {
        JournalWorkRole.Editor => WorkspaceSection.EditorOverview,
        JournalWorkRole.EditorInChief => WorkspaceSection.EicOverview,
        JournalWorkRole.Administrator => WorkspaceSection.AdminOverview,
        _ => null
    };

    public static bool CanOpen(JournalWorkRole role, WorkspaceSection section) =>
        GetMenu(role).Any(item => item.Section == section && item.CanNavigate);

    // Read filters only. These lists never authorize a transition or a mutation.
    public static IReadOnlyList<string> GetArticleStatuses(WorkspaceSection section) => Array.AsReadOnly(section switch
    {
        WorkspaceSection.Intake => new[] { "Chờ sơ duyệt", "Đang sơ duyệt", "Chờ sửa hình thức" },
        WorkspaceSection.PeerReview => new[] { "Chờ phản biện", "Đang phản biện" },
        WorkspaceSection.Revisions => new[] { "Chờ chỉnh sửa", "Đã gửi bản sửa", "Chờ quyết định" },
        WorkspaceSection.Copyediting => new[] { "Đã chấp nhận", "Đang chế bản", "Sẵn sàng xuất bản", "Chờ duyệt xuất bản", "Chờ xuất bản" },
        WorkspaceSection.Decisions => new[] { "Chờ quyết định" },
        WorkspaceSection.ProductionDossiers => new[] { "Đã chấp nhận", "Đang chế bản", "Sẵn sàng xuất bản", "Chờ duyệt xuất bản" },
        WorkspaceSection.Published => new[] { "Đã xuất bản" },
        _ => Array.Empty<string>()
    });
}
