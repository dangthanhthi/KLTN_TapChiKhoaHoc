using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

/// <summary>Role-scoped read contracts for desktop navigation. Server authorization is still required.</summary>
public static class WorkspaceService
{
    public static IReadOnlyList<WorkspaceMenuItem> GetMenu() => WorkspacePolicy.GetMenu(AuthService.CurrentWorkRole);
    public static WorkspaceSection? GetDefaultSection() => WorkspacePolicy.GetDefaultSection(AuthService.CurrentWorkRole);
    public static bool CanOpen(WorkspaceSection section) => WorkspacePolicy.CanOpen(AuthService.CurrentWorkRole, section);

    public static WorkspaceDataResult<BaiBao> GetArticles(WorkspaceSection section)
    {
        // Decisions/production dossiers must use the approval queue, including dossier evidence.
        if (section is not (WorkspaceSection.EditorOverview or WorkspaceSection.Intake or WorkspaceSection.PeerReview or WorkspaceSection.Revisions
            or WorkspaceSection.Copyediting or WorkspaceSection.Published))
            return WorkspaceDataResult<BaiBao>.Failed("Danh sách này không hiển thị hồ sơ chờ duyệt. Mở Công việc chờ duyệt để xem hồ sơ Tổng biên tập.");

        var statuses = WorkspacePolicy.GetArticleStatuses(section);
        return Load(section, () => ReadList<BaiBao>("/api/desktop-editorial/articles")
            .Where(b => section == WorkspaceSection.EditorOverview || statuses.Contains(b.TrangThai)).ToList());
    }

    public static WorkspaceDataResult<PhanCongPhanBien> GetAssignments(WorkspaceSection section = WorkspaceSection.PeerReview) =>
        section is WorkspaceSection.PeerReview or WorkspaceSection.EditorOverview
            ? Load(section, () => PhanBienService.GetAllPhanCong(requireSuccess: true))
            : WorkspaceDataResult<PhanCongPhanBien>.Failed("Mục này không dùng danh sách phân công phản biện.");

    public static WorkspaceDataResult<SoTapChi> GetIssues(WorkspaceSection section)
    {
        if (section is not (WorkspaceSection.EditorOverview or WorkspaceSection.IssuePreparation or WorkspaceSection.IssueApproval or WorkspaceSection.Published))
            return WorkspaceDataResult<SoTapChi>.Failed("Mục này không dùng danh sách số tạp chí.");

        return Load(section, () => SoTapChiService.GetAllSoTapChi(requireSuccess: true)
            .Where(issue => section switch
            {
                WorkspaceSection.Published => IssueWorkflowPolicy.GetStage(issue.TrangThai) == IssueWorkflowStage.Published,
                WorkspaceSection.IssueApproval => IssueWorkflowPolicy.GetStage(issue.TrangThai) is
                    IssueWorkflowStage.PendingApproval or IssueWorkflowStage.Returned or IssueWorkflowStage.Published,
                _ => true
            }).ToList());
    }

    public static WorkspaceDataResult<EicApprovalItem> GetApprovalItems(WorkspaceSection section)
    {
        string? kind = section switch
        {
            WorkspaceSection.Decisions => "Decision",
            WorkspaceSection.Disputes => "Dispute",
            WorkspaceSection.ProductionDossiers => "PublishApproval",
            WorkspaceSection.IssueApproval => "IssueRelease",
            _ => null
        };
        if (kind == null) return WorkspaceDataResult<EicApprovalItem>.Failed("Mục này không phải hàng đợi duyệt của Tổng biên tập.");
        return Load(section, () =>
        {
            var data = EicDashboardService.GetDashboardData();
            if (data.ErrorMessage != null) throw new InvalidOperationException(data.ErrorMessage);
            return data.Items.Where(item => EicDashboardService.MatchesRequestType(item.RequestTypeKey, kind)).ToList();
        });
    }

    public static WorkspaceDataResult<ChuyenNganh> GetCategories() => Load(WorkspaceSection.Categories,
        () => ReadList<ChuyenNganh>("/api/desktop-editorial/categories"));

    public static WorkspaceDataResult<NguoiDung> GetAccounts(WorkspaceSection section = WorkspaceSection.Accounts) =>
        section is WorkspaceSection.Accounts or WorkspaceSection.AdminOverview
            ? Load(section, () => ReadList<NguoiDung>("/api/desktop-admin/users"))
            : WorkspaceDataResult<NguoiDung>.Failed("Mục này không dùng danh sách tài khoản.");

    public static WorkspaceDataResult<Models.RoleDistributionItem> GetAdminRoleDistribution() => Load(WorkspaceSection.AdminOverview,
        () => ReadList<Models.RoleDistributionItem>("/api/desktop-admin/dashboard/role-distribution"));

    public static WorkspaceDataResult<Models.RecentHistoryItem> GetAdminRecentHistory() => Load(WorkspaceSection.AdminOverview,
        () => ReadList<Models.RecentHistoryItem>("/api/desktop-admin/dashboard/recent-history"));

    private static List<T> ReadList<T>(string path) => JournalApiClient.Read<List<T>>(path)
        ?? throw new InvalidOperationException(JournalApiClient.LastError ?? "Không tải được dữ liệu từ hệ thống.");

    private static WorkspaceDataResult<T> Load<T>(WorkspaceSection section, Func<List<T>> read)
    {
        var role = AuthService.CurrentWorkRole;
        var userId = AuthService.CurrentUser?.MaNguoiDung;
        long generation = JournalApiClient.CurrentSessionGeneration;
        if (!WorkspacePolicy.CanOpen(role, section))
            return WorkspaceDataResult<T>.Failed("Vai trò hiện tại không được mở mục này hoặc chức năng chưa được hỗ trợ.");
        try
        {
            var items = read();
            if (AuthService.CurrentWorkRole != role || AuthService.CurrentUser?.MaNguoiDung != userId
                || JournalApiClient.CurrentSessionGeneration != generation)
                return WorkspaceDataResult<T>.Failed("Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng tải lại dữ liệu.");
            return WorkspaceDataResult<T>.Loaded(items);
        }
        catch (Exception ex)
        {
            return WorkspaceDataResult<T>.Failed(ex.Message);
        }
    }
}
