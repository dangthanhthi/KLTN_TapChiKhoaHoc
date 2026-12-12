using System;
using System.Collections.Generic;

namespace QL_TapChi_WinForms.Services
{
    public static class LanguageService
    {
        public static string CurrentLanguage { get; private set; } = "vi"; // "vi" or "en"

        public static event Action? OnLanguageChanged;

        static LanguageService()
        {
            AuthService.CurrentLanguageProvider = () => CurrentLanguage;
        }

        private static readonly Dictionary<string, string> Vi = new()
        {
            // App branding & Header
            ["AppTitle"] = "Tạp chí Khoa học và Công nghệ",
            ["AppSubtitle"] = "Quản lý tòa soạn và xuất bản",
            ["RoleAdmin"] = "Quản trị hệ thống",
            ["RoleEditor"] = "Ban biên tập",
            ["SwitchToEditor"] = "Sang Biên tập →",
            ["SwitchToAdmin"] = "Sang Quản trị →",
            ["Logout"] = "Đăng xuất",
            ["LogoutConfirm"] = "Bạn có chắc chắn muốn đăng xuất khỏi hệ thống?",
            ["LogoutTitle"] = "Xác nhận đăng xuất",
            ["Language"] = "Ngôn ngữ",

            // Sidebar - Admin
            ["Nav_AdminDashboard"] = "Tổng quan Quản trị",
            ["Nav_NguoiDung"] = "Tài khoản và phân quyền",
            ["Nav_ChuyenNganh"] = "Danh mục chuyên ngành",
            ["Nav_SaoLuu"] = "Sao lưu và khôi phục dữ liệu",
            ["Nav_ThongKe"] = "Thống kê dữ liệu",
            ["Nav_BaiBaoTraCuu"] = "Tra cứu Bản thảo",

            // Sidebar - Editor
            ["Nav_Dashboard"] = "Tổng quan Biên tập",
            ["Nav_BaiBao"] = "Quản lý Bản thảo",
            ["Nav_PhanBien"] = "Phân công Phản biện",
            ["Nav_SoTapChi"] = "Số Tạp chí và Xuất bản",
            ["Nav_ThongKeBaoCao"] = "Thống kê và Báo cáo",

            // Common actions
            ["Add"] = "Thêm mới",
            ["Edit"] = "Chỉnh sửa",
            ["Delete"] = "Xóa",
            ["Save"] = "Lưu thay đổi",
            ["Cancel"] = "Hủy bỏ",
            ["Refresh"] = "Làm mới",
            ["Search"] = "Tìm kiếm:",
            ["Status"] = "Trạng thái:",
            ["Action"] = "Thao tác",

            // Admin Dashboard
            ["AdminDash_Eyebrow"] = "QUẢN TRỊ HỆ THỐNG",
            ["AdminDash_Title"] = "Tổng quan quản trị",
            ["AdminDash_Subtitle"] = "Theo dõi hoạt động, quản lý tài khoản và bảo vệ dữ liệu tạp chí.",
            ["AdminDash_CardUsers"] = "Tài khoản hệ thống",
            ["AdminDash_CardUsersSub"] = "Người dùng đã đăng ký",
            ["AdminDash_CardReviewers"] = "Chuyên gia phản biện",
            ["AdminDash_CardReviewersSub"] = "Hội đồng thẩm định",
            ["AdminDash_CardDB"] = "Cơ sở dữ liệu",
            ["AdminDash_CardDBVal"] = "Sẵn sàng",
            ["AdminDash_CardDBSub"] = "Cơ sở dữ liệu đám mây",
            ["AdminDash_CardAudit"] = "Nhật ký hệ thống",
            ["AdminDash_CardAuditSub"] = "Lịch sử thao tác",
            ["AdminDash_RolesTitle"] = "Vai trò người dùng",
            ["AdminDash_ColRole"] = "Vai trò",
            ["AdminDash_ColCount"] = "Số lượng",
            ["AdminDash_AuditTitle"] = "Nhật ký thao tác gần đây",
            ["AdminDash_ColTime"] = "Thời gian",
            ["AdminDash_ColUser"] = "Người dùng",
            ["AdminDash_ColAction"] = "Nội dung thao tác",
            ["AdminDash_BtnManage"] = "Quản lý →",
            ["AdminDash_BtnBackup"] = "Chi tiết →",

            // Editorial Dashboard
            ["Desk_Eyebrow"] = "TỔNG QUAN TÒA SOẠN",
            ["Desk_Title"] = "Tổng quan biên tập",
            ["Desk_Subtitle"] = "Theo dõi bài từ khi nhận đến khi xuất bản.",
            ["Desk_CardSubmissions"] = "Tổng bài nộp",
            ["Desk_CardSubmissionsSub"] = "Tất cả bản thảo",
            ["Desk_CardReview"] = "Đang phản biện",
            ["Desk_CardReviewSub"] = "Thẩm định chuyên môn",
            ["Desk_CardRevision"] = "Chờ chỉnh sửa",
            ["Desk_CardRevisionSub"] = "Tác giả đang bổ sung",
            ["Desk_CardPublished"] = "Đã xuất bản",
            ["Desk_CardPublishedSub"] = "Đã cấp số & DOI",
            ["Desk_RecentTitle"] = "Bài mới cập nhật cần xử lý",
            ["Desk_BtnViewAll"] = "Xem tất cả bản thảo →",

            // EIC Dashboard
            ["EicDash_Eyebrow"] = "BAN LÃNH ĐẠO TÒA SOẠN · TẠP CHÍ Khoa học và Công nghệ (JST - HUIT)",
            ["EicDash_Title"] = "Bàn làm việc của Tổng biên tập",
            ["EicDash_Subtitle"] = "Duyệt bài, xử lý nhận xét phản biện trái chiều và duyệt phát hành số.",
            ["EicDash_CardDecisions"] = "Bản thảo chờ quyết định",
            ["EicDash_CardDecisionsSub"] = "Bài trình duyệt & Đề xuất Biên tập viên",
            ["EicDash_CardDisputes"] = "Phản biện cần quyết định",
            ["EicDash_CardDisputesSub"] = "Nhận xét trái chiều · Cần người phản biện thứ ba",
            ["EicDash_CardPublishApproval"] = "Chờ duyệt xuất bản",
            ["EicDash_CardPublishApprovalSub"] = "Bản in thử và hồ sơ xuất bản",
            ["EicDash_CardIssueRelease"] = "Số báo chờ phát hành",
            ["EicDash_CardIssueReleaseSub"] = "Bản dàn trang, danh sách bài và ảnh bìa",
            ["EicDash_TableTitle"] = "HỒ SƠ CẦN PHÊ DUYỆT",
            ["EicDash_FilterAll"] = "Tất cả",
            ["EicDash_BtnReview"] = "Xem xét →",
            ["EicDash_ColCode"] = "Mã bài / Số",
            ["EicDash_ColTitle"] = "Tên bản thảo / Số tạp chí",
            ["EicDash_ColRequestType"] = "Nội dung phê duyệt",
            ["EicDash_ColSubmitter"] = "Người trình",
            ["EicDash_ColSubmitDate"] = "Ngày trình",
            ["EicDash_ColWaitTime"] = "Số ngày chờ",
            ["EicDash_ColDossierStatus"] = "Trạng thái hồ sơ",
            ["EicDash_ColAction"] = "Thao tác",
            ["EicDash_SecWorkflow"] = "TRUY CẬP NHANH:",
            ["EicDash_ShortcutArticles"] = "Tất cả bản thảo →",
            ["EicDash_ShortcutReviews"] = "Theo dõi phản biện →",
            ["EicDash_ShortcutIssues"] = "Chế bản & Số báo →",
            ["EicDash_ShortcutFields"] = "Quản lý Chuyên ngành →",
            ["EicDash_ShortcutReports"] = "Phê duyệt Báo cáo →",

            // Users
            ["Users_Title"] = "Tài khoản và phân quyền",
            ["Users_SearchPlaceholder"] = "Tên, email, đơn vị, ORCID...",
            ["Users_RoleFilter"] = "Vai trò:",
            ["Users_BtnAdd"] = "+ Thêm người dùng",
            ["Users_BtnEdit"] = "Sửa & Phân quyền",
            ["Users_BtnToggle"] = "Khóa / Mở tài khoản",
            ["Users_BtnDelete"] = "Xóa tài khoản",
            ["Col_Id"] = "Mã",
            ["Col_FullName"] = "Họ và tên",
            ["Col_Degree"] = "Học vị",
            ["Col_Email"] = "Email",
            ["Col_Affiliation"] = "Đơn vị công tác",
            ["Col_Role"] = "Vai trò",
            ["Col_Status"] = "Trạng thái",

            // Quản lý bài báo
            ["Articles_Title"] = "Quản lý bài báo",
            ["Articles_SearchPlaceholder"] = "Mã bài, tiêu đề, tác giả, DOI, từ khóa...",
            ["Articles_CategoryFilter"] = "Chuyên ngành:",
            ["Articles_BtnAdd"] = "+ Tiếp nhận bài",
            ["Articles_BtnDetail"] = "Xem hồ sơ →",
            ["Articles_BtnEdit"] = "Sửa thông tin",
            ["Articles_BtnDelete"] = "Xóa bản thảo",
            ["Col_ArticleCode"] = "Mã bài",
            ["Col_ArticleTitle"] = "Tiêu đề bài báo",
            ["Col_Field"] = "Chuyên ngành",
            ["Col_LeadAuthor"] = "Tác giả",
            ["Col_Stage"] = "Trạng thái",
            ["Col_Reviews"] = "Phản biện",
            ["Col_UpdatedDate"] = "Cập nhật",

            // Peer Review
            ["Reviews_Title"] = "Quản lý phản biện",
            ["Reviews_FilterStatus"] = "Lọc trạng thái:",
            ["Reviews_BtnAssign"] = "+ Phân công phản biện",
            ["Reviews_BtnInvite3"] = "Mời phản biện thứ 3",
            ["Reviews_BtnScore"] = "Xem phiếu phản biện",
            ["Reviews_BtnOpenArticle"] = "Mở bài báo",
            ["Reviews_BtnRemind"] = "Nhắc hạn",
            ["Reviews_BtnExtend"] = "Gia hạn",
            ["Reviews_BtnDownloadBlind"] = "Tải bản thảo ẩn danh",
            ["Reviews_BtnCancel"] = "Hủy phân công",
            ["Col_ReviewCode"] = "Mã",
            ["Col_ReviewerName"] = "Chuyên gia phản biện",
            ["Col_Round"] = "Vòng",
            ["Col_Deadline"] = "Hạn nộp",
            ["Col_Score"] = "Điểm",

            // Issues
            ["Issues_Title"] = "Quản lý số tạp chí",
            ["Issues_TabAll"] = "Quản lý số tạp chí",
            ["Issues_TabPending"] = "Số báo chờ phát hành",
            ["Issues_PendingTitle"] = "SỐ BÁO CHỜ PHÁT HÀNH (ĐÃ TRÌNH XÉT DUYỆT)",
            ["Issues_BtnAdd"] = "+ Tạo số tạp chí mới",
            ["Issues_BtnPrepare"] = "+ Chuẩn bị số báo mới",
            ["Issues_BtnEdit"] = "Sửa thông tin",
            ["Issues_BtnEditCover"] = "Sửa thông tin & bìa",
            ["Issues_BtnSubmitApproval"] = "Gửi duyệt phát hành",
            ["Issues_BtnPublish"] = "Phê duyệt phát hành",
            ["Issues_BtnDelete"] = "Xóa số tạp chí",
            ["Issues_BtnAddArticle"] = "+ Thêm bài vào số",
            ["Issues_BtnRemoveArticle"] = "Gỡ khỏi số",
            ["Issues_BtnEditPage"] = "Sửa Trang & DOI",
            ["Issues_BtnViewDetail"] = "Xem chi tiết →",
            ["Issues_EmptyNotice"] = "Số tạp chí này chưa có bài báo nào. Hãy bấm nút [+ Thêm bài vào số] ở trên để đưa bài vào số tạp chí này.",
            ["Issues_ColArticlesCount"] = "Số bài",
            ["Col_IssueName"] = "Tên số tạp chí",
            ["Col_Volume"] = "Tập",
            ["Col_Number"] = "Số",
            ["Col_Year"] = "Năm",
            ["Col_PublishDate"] = "Phát hành",

            // Fields / ChuyenNganh
            ["Fields_Title"] = "Quản lý chuyên ngành",
            ["Fields_BtnAdd"] = "+ Thêm chuyên ngành",
            ["Fields_BtnDelete"] = "Xóa chuyên ngành",
            ["Fields_BtnSave"] = "Lưu thay đổi",
            ["Fields_BtnClear"] = "Xóa trắng",
            ["Col_FieldCode"] = "Mã",
            ["Col_FieldName"] = "Tên chuyên ngành",
            ["Col_FieldDesc"] = "Mô tả",
            ["Col_ArticleCount"] = "Số bài",

            // Backup & Restore
            ["Backup_Title"] = "Sao lưu và khôi phục dữ liệu",
            ["Backup_Section1"] = "1. Sao lưu dự phòng cơ sở dữ liệu",
            ["Backup_Desc1"] = "Tạo bản sao lưu (.bak) gồm bài báo, phản biện, tài khoản và lịch sử thao tác.",
            ["Backup_FolderLabel"] = "Thư mục lưu trữ bản sao lưu (.bak):",
            ["Backup_BtnBrowse"] = "Duyệt thư mục...",
            ["Backup_BtnRun"] = "Thực hiện Sao lưu",
            ["Backup_Section2"] = "2. Khôi phục dữ liệu thiếu (chỉ bổ sung)",
            ["Backup_Desc2"] = "Bổ sung các dòng còn thiếu vào hệ thống. Dữ liệu đang có không bị ghi đè hoặc xóa.",
            ["Backup_FileLabel"] = "Bản sao lưu cần khôi phục (.zip):",
            ["Backup_BtnBrowseFile"] = "Duyệt file .zip...",
            ["Backup_BtnRestore"] = "Khôi phục dữ liệu thiếu",
            ["Backup_Section3"] = "3. Khôi phục toàn bộ về bản sao lưu",
            ["Backup_Desc3"] = "Đưa toàn bộ cơ sở dữ liệu về trạng thái tại thời điểm sao lưu (xóa dòng mới tạo, hoàn tác thay đổi, thêm dòng bị xóa).",
            ["Backup_BtnFullRestore"] = "Khôi phục toàn bộ về bản sao lưu",
            ["Backup_LogLabel"] = "Nhật ký thao tác cơ sở dữ liệu:",

            // Reports / ThongKe
            ["Reports_Title"] = "Thống kê và báo cáo",
            ["Reports_BtnExportArticles"] = "Xuất danh sách bài báo",
            ["Reports_BtnExportSummary"] = "Xuất Thống kê Tổng hợp",
            ["Reports_SectionStatus"] = "1. Bài báo theo trạng thái",
            ["Reports_SectionField"] = "2. Bài báo theo chuyên ngành",
            ["Col_StageName"] = "Giai đoạn / Trạng thái",

            // Các từ khóa giao diện bổ sung
            ["Role_All"] = "Tất cả",
            ["Role_Admin"] = "Quản trị hệ thống",
            ["Role_Editor"] = "Ban biên tập",
            ["Role_Author"] = "Tác giả",
            ["Role_Reviewer"] = "Chuyên gia phản biện",
            ["Role_Reader"] = "Độc giả",
            ["Role_EIC"] = "Tổng biên tập",
            ["Profile_Title"] = "Hồ sơ cá nhân",
            ["Profile_Subtitle"] = "Cập nhật thông tin cá nhân, học vị và tài khoản",
            ["Profile_BtnUploadAvatar"] = "Đổi ảnh…",
            ["Profile_BtnRemoveAvatar"] = "Xóa ảnh",
            ["Profile_BtnChangePassword"] = "Đổi mật khẩu...",
            ["Profile_BtnSave"] = "Lưu thay đổi",
            ["Profile_AvatarHint"] = "Hỗ trợ JPG, PNG. Tối đa 5MB",
            ["Profile_SaveSuccess"] = "Đã cập nhật hồ sơ cá nhân.",
            ["Status_Active"] = "Hoạt động",
            ["Status_Locked"] = "Bị khóa",
            ["Col_Orcid"] = "ORCID",
            ["Col_Pages"] = "Trang",
            ["Col_DOI"] = "Mã DOI",
            ["Col_Recommendation"] = "Kiến nghị",
            ["Backup_PlaceholderFile"] = "Chọn bản sao lưu .bak cần khôi phục...",
            ["Fields_DetailTitle"] = "Chi tiết chuyên ngành",
            ["Fields_CodeAuto"] = "Mã số: [Tự động tạo khi thêm mới]",
            ["Fields_NameLabel"] = "Tên chuyên ngành (*):",
            ["Fields_DescLabel"] = "Mô tả / Phạm vi nghiên cứu:",
            ["Fields_NoticeText"] = "Chuyên ngành dùng để phân loại bài và chọn người phản biện. Không thể xóa chuyên ngành đã có bài.",
            ["Issues_ArticlesInSelected"] = "Bài báo thuộc số đã chọn",
            ["Col_Quantity"] = "Số lượng",

            // Popup Thong bao
            ["Popup_NotificationsTitle"] = "Thông báo",
            ["Popup_MarkAllRead"] = "Đánh dấu đã đọc",
            ["Popup_NewSuffix"] = "mới",
            ["Popup_FooterHint"] = "Bấm vào thông báo để chuyển trực tiếp đến màn hình xử lý",
            ["Popup_EmptyTitle"] = "Không có thông báo mới",
            ["Popup_EmptyDesc"] = "Hiện không có bản thảo mới hoặc yêu cầu cần xử lý gấp.",

            // Common missing keys
            ["Error_Unauthorized"] = "Bạn không có quyền thực hiện thao tác này.",
            ["Issues_ArticlesInSelectedParam"] = "Bài báo trong {0}",
            ["Warning"] = "Cảnh báo",
            ["Confirmation"] = "Xác nhận",
            ["Error"] = "Lỗi",
            ["Notice"] = "Thông báo",
            ["Notification"] = "Thông báo",
            ["Success"] = "Thành công",

            // Reports / Dashboard keys
            ["Reports_CardTotal"] = "TỔNG SỐ BẢN THẢO",
            ["Reports_CardAcceptRate"] = "TỶ LỆ CHẤP NHẬN",
            ["Reports_CardInReview"] = "ĐANG THẨM ĐỊNH",
            ["Reports_CardAvgDays"] = "THỜI GIAN THẨM ĐỊNH TRUNG BÌNH",
            ["Reports_UnitArticles"] = " bài",
            ["Reports_NoData"] = "Chưa có dữ liệu",
            ["Reports_BtnToggleTable"] = "Xem dạng Bảng số liệu",
            ["Reports_BtnToggleCharts"] = "Xem dạng Biểu đồ trực quan",
            ["Reports_ChartFieldTitle"] = "1. Phân bổ theo Chuyên ngành",
            ["Reports_ChartStatusTitle"] = "2. Tiến độ thẩm định và Trạng thái",
            ["Reports_CenterTotal"] = "Tổng bài",
            ["Reports_ChartTrendTitle"] = "TỶ LỆ CHẤP NHẬN / TỪ CHỐI VÀ TIẾN ĐỘ THẨM ĐỊNH",
            ["Reports_StatusEmpty"] = "Chưa có dữ liệu trạng thái",
            ["Reports_FieldEmpty"] = "Chưa có phân bổ chuyên ngành",
            ["Reports_LegendPublished"] = "Đã xuất bản: {0} ({1:0.0}%)",
            ["Reports_LegendReview"] = "Đang phản biện: {0} ({1:0.0}%)",
            ["Reports_LegendRevision"] = "Đang chỉnh sửa: {0} ({1:0.0}%)",
            ["Reports_LegendRejected"] = "Từ chối: {0} ({1:0.0}%)",

            // Status Bar
            ["Status_Ready"] = "Sẵn sàng",
            ["Status_Refreshing"] = "Đang làm mới ({0})...",
            ["Status_Refreshed"] = "Đã làm mới lúc {0}",
            ["Status_RefreshError"] = "Lỗi làm mới: {0}",
            ["Status_ShortcutHints"] = "F5: Làm mới  |  Ctrl+F: Tìm kiếm  |  Esc: Bỏ chọn",
            ["Status_ApiChecking"] = "Đang kiểm tra kết nối…",
            ["Status_ApiStable"] = "Đã kết nối",
            ["Status_ApiSlow"] = "Kết nối chậm",
            ["Status_ApiDisconnected"] = "Mất kết nối",
            ["Status_ApiTooltip"] = "Bấm để kiểm tra kết nối và xem chi tiết."
        };

        private static readonly Dictionary<string, string> En = new()
        {
            // App branding & Header
            ["AppTitle"] = "Journal of Science and Technology",
            ["AppSubtitle"] = "Editorial & Publishing Management System",
            ["RoleAdmin"] = "System Administration",
            ["RoleEditor"] = "Editorial Board",
            ["SwitchToEditor"] = "To Editor →",
            ["SwitchToAdmin"] = "To Admin →",
            ["Logout"] = "Logout",
            ["LogoutConfirm"] = "Are you sure you want to log out of the system?",
            ["LogoutTitle"] = "Confirm Logout",
            ["Language"] = "Language",

            // Sidebar - Admin
            ["Nav_AdminDashboard"] = "Admin Dashboard",
            ["Nav_NguoiDung"] = "Users & Permissions",
            ["Nav_ChuyenNganh"] = "Research Fields",
            ["Nav_SaoLuu"] = "Database Backup & Restore",
            ["Nav_ThongKe"] = "Data & Reports",
            ["Nav_BaiBaoTraCuu"] = "Search Manuscripts",

            // Sidebar - Editor
            ["Nav_Dashboard"] = "Editorial Dashboard",
            ["Nav_BaiBao"] = "Manuscript Management",
            ["Nav_PhanBien"] = "Peer Review Management",
            ["Nav_SoTapChi"] = "Issues & Publishing",
            ["Nav_ThongKeBaoCao"] = "Reports & Analytics",

            // Common actions
            ["Add"] = "Add New",
            ["Edit"] = "Edit",
            ["Delete"] = "Delete",
            ["Save"] = "Save Changes",
            ["Cancel"] = "Cancel",
            ["Refresh"] = "Refresh",
            ["Search"] = "Search:",
            ["Status"] = "Status:",
            ["Action"] = "Action",

            // Admin Dashboard
            ["AdminDash_Eyebrow"] = "SYSTEM ADMINISTRATION",
            ["AdminDash_Title"] = "System Administration Dashboard",
            ["AdminDash_Subtitle"] = "Monitor editorial operations, user permissions, and scholarly data security.",
            ["AdminDash_CardUsers"] = "System Accounts",
            ["AdminDash_CardUsersSub"] = "Registered users",
            ["AdminDash_CardReviewers"] = "Peer Reviewers",
            ["AdminDash_CardReviewersSub"] = "Review board members",
            ["AdminDash_CardDB"] = "Database",
            ["AdminDash_CardDBVal"] = "Online",
            ["AdminDash_CardDBSub"] = "SQL Server connected",
            ["AdminDash_CardAudit"] = "System Logs",
            ["AdminDash_CardAuditSub"] = "Audit trail entries",
            ["AdminDash_RolesTitle"] = "User Roles",
            ["AdminDash_ColRole"] = "System Role",
            ["AdminDash_ColCount"] = "Quantity",
            ["AdminDash_AuditTitle"] = "Recent Activity Log",
            ["AdminDash_ColTime"] = "Timestamp",
            ["AdminDash_ColUser"] = "Performed By",
            ["AdminDash_ColAction"] = "Action Details",
            ["AdminDash_BtnManage"] = "Manage →",
            ["AdminDash_BtnBackup"] = "Details →",

            // Editorial Dashboard
            ["Desk_Eyebrow"] = "EDITORIAL DESK",
            ["Desk_Title"] = "Editorial Workspace & Manuscript Progress",
            ["Desk_Subtitle"] = "Track scholarly manuscripts through peer review and publishing stages.",
            ["Desk_CardSubmissions"] = "Submissions",
            ["Desk_CardSubmissionsSub"] = "Total manuscripts",
            ["Desk_CardReview"] = "Under Review",
            ["Desk_CardReviewSub"] = "Peer review in progress",
            ["Desk_CardRevision"] = "Revisions",
            ["Desk_CardRevisionSub"] = "Author revising",
            ["Desk_CardPublished"] = "Published",
            ["Desk_CardPublishedSub"] = "Volume & DOI assigned",
            ["Desk_RecentTitle"] = "Recent Manuscripts Pending Action",
            ["Desk_BtnViewAll"] = "View All Manuscripts →",

            // EIC Dashboard
            ["EicDash_Eyebrow"] = "EXECUTIVE EDITORIAL BOARD · JOURNAL OF SCIENCE AND TECHNOLOGY (JST - HUIT)",
            ["EicDash_Title"] = "Editor-in-Chief Workspace & Executive Decisions",
            ["EicDash_Subtitle"] = "Academic governance, manuscript decisions, dispute arbitration, and issue publication releases.",
            ["EicDash_CardDecisions"] = "Manuscripts Pending Decision",
            ["EicDash_CardDecisionsSub"] = "Editor proposals & review results",
            ["EicDash_CardDisputes"] = "Reviews Needing Decision",
            ["EicDash_CardDisputesSub"] = "Conflicting reviews · 3rd referee",
            ["EicDash_CardPublishApproval"] = "Awaiting Publish Approval",
            ["EicDash_CardPublishApprovalSub"] = "Check proof & issue dossier",
            ["EicDash_CardIssueRelease"] = "Issues Awaiting Release",
            ["EicDash_CardIssueReleaseSub"] = "TOC, article list & cover",
            ["EicDash_TableTitle"] = "DOSSIERS PENDING APPROVAL",
            ["EicDash_FilterAll"] = "All",
            ["EicDash_BtnReview"] = "Review →",
            ["EicDash_ColCode"] = "Code",
            ["EicDash_ColTitle"] = "Manuscript / Issue Title",
            ["EicDash_ColRequestType"] = "Approval Item",
            ["EicDash_ColSubmitter"] = "Submitter",
            ["EicDash_ColSubmitDate"] = "Submit Date",
            ["EicDash_ColWaitTime"] = "Days Pending",
            ["EicDash_ColDossierStatus"] = "Dossier Status & Conditions",
            ["EicDash_ColAction"] = "Action",
            ["EicDash_SecWorkflow"] = "SECONDARY MANAGEMENT SHORTCUTS (Editor-in-Chief PRIVILEGES):",
            ["EicDash_ShortcutArticles"] = "All Manuscripts →",
            ["EicDash_ShortcutReviews"] = "Review Tracking →",
            ["EicDash_ShortcutIssues"] = "Issue Management →",
            ["EicDash_ShortcutFields"] = "Research Fields →",
            ["EicDash_ShortcutReports"] = "Approved Reports →",

            // Users
            ["Users_Title"] = "User Management & Role Permissions",
            ["Users_SearchPlaceholder"] = "Name, email, affiliation, ORCID...",
            ["Users_RoleFilter"] = "Role:",
            ["Users_BtnAdd"] = "+ Add User",
            ["Users_BtnEdit"] = "Edit & Permissions",
            ["Users_BtnToggle"] = "Lock / Unlock",
            ["Users_BtnDelete"] = "Delete Account",
            ["Col_Id"] = "ID",
            ["Col_FullName"] = "Full Name",
            ["Col_Degree"] = "Degree",
            ["Col_Email"] = "Email",
            ["Col_Affiliation"] = "Affiliation",
            ["Col_Role"] = "Role",
            ["Col_Status"] = "Status",

            // Quản lý bài báo
            ["Articles_Title"] = "Manuscript Management",
            ["Articles_SearchPlaceholder"] = "Code, title, author, DOI, keywords...",
            ["Articles_CategoryFilter"] = "Field:",
            ["Articles_BtnAdd"] = "+ Submit",
            ["Articles_BtnDetail"] = "Review & Details →",
            ["Articles_BtnEdit"] = "Edit",
            ["Articles_BtnDelete"] = "Delete",
            ["Col_ArticleCode"] = "Code",
            ["Col_ArticleTitle"] = "Article Title",
            ["Col_Field"] = "Research Field",
            ["Col_LeadAuthor"] = "Author",
            ["Col_Stage"] = "Status",
            ["Col_Reviews"] = "Reviews",
            ["Col_UpdatedDate"] = "Updated",

            // Peer Review
            ["Reviews_Title"] = "Review management",
            ["Reviews_FilterStatus"] = "Filter Status:",
            ["Reviews_BtnAssign"] = "+ Assign",
            ["Reviews_BtnInvite3"] = "Invite 3rd",
            ["Reviews_BtnScore"] = "View review report",
            ["Reviews_BtnOpenArticle"] = "Open Article",
            ["Reviews_BtnRemind"] = "Remind",
            ["Reviews_BtnExtend"] = "Extend",
            ["Reviews_BtnDownloadBlind"] = "Download Blind",
            ["Reviews_BtnCancel"] = "Cancel Review",
            ["Col_ReviewCode"] = "ID",
            ["Col_ReviewerName"] = "Reviewer",
            ["Col_Round"] = "Round",
            ["Col_Deadline"] = "Deadline",
            ["Col_Score"] = "Score",

            // Issues
            ["Issues_Title"] = "Journal Issue Management",
            ["Issues_TabAll"] = "Issue Management",
            ["Issues_TabPending"] = "Pending Publication Issues",
            ["Issues_PendingTitle"] = "PENDING PUBLICATION ISSUES (SUBMITTED FOR APPROVAL)",
            ["Issues_BtnAdd"] = "+ Create New Issue",
            ["Issues_BtnPrepare"] = "+ Prepare New Issue",
            ["Issues_BtnEdit"] = "Edit Issue",
            ["Issues_BtnEditCover"] = "Edit Info & Cover",
            ["Issues_BtnSubmitApproval"] = "Submit for Approval",
            ["Issues_BtnPublish"] = "Publish Online",
            ["Issues_BtnDelete"] = "Delete Issue",
            ["Issues_BtnAddArticle"] = "+ Add Article",
            ["Issues_BtnRemoveArticle"] = "Remove",
            ["Issues_BtnEditPage"] = "Edit Pages & DOI",
            ["Issues_BtnViewDetail"] = "Details →",
            ["Issues_EmptyNotice"] = "This issue has no articles yet. Click [+ Add Article] above to assign manuscripts.",
            ["Issues_ColArticlesCount"] = "Articles",
            ["Col_IssueName"] = "Issue Title",
            ["Col_Volume"] = "Vol.",
            ["Col_Number"] = "No.",
            ["Col_Year"] = "Year",
            ["Col_PublishDate"] = "Publish Date",

            // Fields / ChuyenNganh
            ["Fields_Title"] = "Research Fields Management",
            ["Fields_BtnAdd"] = "+ Compose New Field",
            ["Fields_BtnDelete"] = "Delete Field",
            ["Fields_BtnSave"] = "Save Changes",
            ["Fields_BtnClear"] = "Clear Form",
            ["Col_FieldCode"] = "Code",
            ["Col_FieldName"] = "Field Name",
            ["Col_FieldDesc"] = "Description",
            ["Col_ArticleCount"] = "Articles",

            // Backup & Restore
            ["Backup_Title"] = "Database Backup & Restoration",
            ["Backup_Section1"] = "1. Database Backup",
            ["Backup_Desc1"] = "Create full backup (.bak) containing articles, reviews, accounts, and audit logs.",
            ["Backup_FolderLabel"] = "Backup destination folder (.bak):",
            ["Backup_BtnBrowse"] = "Browse Folder...",
            ["Backup_BtnRun"] = "Run Backup",
            ["Backup_Section2"] = "2. Restore Missing Data (Add Only)",
            ["Backup_Desc2"] = "Add missing rows from backup file. Existing records are not overwritten or deleted.",
            ["Backup_FileLabel"] = "Backup file (.zip) to restore:",
            ["Backup_BtnBrowseFile"] = "Browse .zip File...",
            ["Backup_BtnRestore"] = "Restore Missing Data",
            ["Backup_Section3"] = "3. Full Database Restore to Backup",
            ["Backup_Desc3"] = "Roll back database to exact backup state (deletes newly created rows, reverts modifications, recovers deleted rows).",
            ["Backup_BtnFullRestore"] = "Full restore to backup",
            ["Backup_LogLabel"] = "Database Operation Log:",

            // Reports / ThongKe
            ["Reports_Title"] = "Publishing Statistics & Academic Reports",
            ["Reports_BtnExportArticles"] = "Export Manuscripts (CSV/Excel)",
            ["Reports_BtnExportSummary"] = "Export Summary Report",
            ["Reports_SectionStatus"] = "1. Manuscripts by Review Stage & Status",
            ["Reports_SectionField"] = "2. Manuscripts by Research Field",
            ["Col_StageName"] = "Stage / Status",

            // Roles
            ["Role_Admin"] = "System Admin",
            ["Role_Editor"] = "Editorial Board",
            ["Role_Author"] = "Author",
            ["Role_Reviewer"] = "Peer Reviewer",
            ["Role_Reader"] = "Reader",
            ["Role_EIC"] = "Editor-in-Chief",
            ["Role_All"] = "All",

            // Profile
            ["Profile_Title"] = "User Profile",
            ["Profile_Subtitle"] = "Update personal information, degree, and account",
            ["Profile_BtnUploadAvatar"] = "Change photo…",
            ["Profile_BtnRemoveAvatar"] = "Remove photo",
            ["Profile_BtnChangePassword"] = "Change Password...",
            ["Profile_BtnSave"] = "Save Changes",
            ["Profile_AvatarHint"] = "Supports JPG, PNG. Max 5MB",
            ["Profile_SaveSuccess"] = "User profile updated successfully!",

            // Status & Misc
            ["Status_Active"] = "Active",
            ["Status_Locked"] = "Locked",
            ["Col_Orcid"] = "ORCID",
            ["Col_Pages"] = "Pages",
            ["Col_DOI"] = "DOI",
            ["Col_Recommendation"] = "Decision",
            ["Backup_PlaceholderFile"] = "Select path of .bak file to restore...",
            ["Fields_DetailTitle"] = "Research Field Details",
            ["Fields_CodeAuto"] = "Code: [Auto-generated on creation]",
            ["Fields_NameLabel"] = "Field Name (*):",
            ["Fields_DescLabel"] = "Description / Scope:",
            ["Fields_NoticeText"] = "Research field classifies scholarly articles and coordinates peer reviewers. Fields with linked articles cannot be deleted.",
            ["Issues_ArticlesInSelected"] = "Articles in selected issue",
            ["Col_Quantity"] = "Quantity",

            // Popup Thong bao
            ["Popup_NotificationsTitle"] = "Notifications",
            ["Popup_MarkAllRead"] = "Mark all as read",
            ["Popup_NewSuffix"] = "new",
            ["Popup_FooterHint"] = "Click on a notification to navigate to processing screen",
            ["Popup_EmptyTitle"] = "No new notifications",
            ["Popup_EmptyDesc"] = "There are no pending manuscripts or urgent tasks requiring action.",

            // Common missing keys
            ["Error_Unauthorized"] = "You are not authorized to perform this operation.",
            ["Issues_ArticlesInSelectedParam"] = "Articles in {0}",
            ["Warning"] = "Warning",
            ["Confirmation"] = "Confirmation",
            ["Error"] = "Error",
            ["Notice"] = "Notice",
            ["Notification"] = "Notification",
            ["Success"] = "Success",

            // Reports / Dashboard keys
            ["Reports_CardTotal"] = "TOTAL MANUSCRIPTS",
            ["Reports_CardAcceptRate"] = "ACCEPTANCE RATE",
            ["Reports_CardInReview"] = "UNDER REVIEW",
            ["Reports_CardAvgDays"] = "AVG. REVIEW TIME",
            ["Reports_UnitArticles"] = " papers",
            ["Reports_NoData"] = "No data available",
            ["Reports_BtnToggleTable"] = "View Tabular Data",
            ["Reports_BtnToggleCharts"] = "View Visual Charts",
            ["Reports_ChartFieldTitle"] = "1. Distribution by Research Field",
            ["Reports_ChartStatusTitle"] = "2. Review Progress & Status",
            ["Reports_CenterTotal"] = "Total",
            ["Reports_ChartTrendTitle"] = "ACCEPTANCE / REJECTION RATE & REVIEW PROGRESS",
            ["Reports_StatusEmpty"] = "No status data available",
            ["Reports_FieldEmpty"] = "No research field distribution",
            ["Reports_LegendPublished"] = "Published: {0} ({1:0.0}%)",
            ["Reports_LegendReview"] = "Under Review: {0} ({1:0.0}%)",
            ["Reports_LegendRevision"] = "In Revision: {0} ({1:0.0}%)",
            ["Reports_LegendRejected"] = "Rejected: {0} ({1:0.0}%)",

            // Status Bar
            ["Status_Ready"] = "Ready",
            ["Status_Refreshing"] = "Refreshing ({0})...",
            ["Status_Refreshed"] = "Refreshed at {0}",
            ["Status_RefreshError"] = "Refresh error: {0}",
            ["Status_ShortcutHints"] = "F5: Refresh  |  Ctrl+F: Search  |  Esc: Clear selection",
            ["Status_ApiChecking"] = "Checking connection…",
            ["Status_ApiStable"] = "Connected",
            ["Status_ApiSlow"] = "Slow connection",
            ["Status_ApiDisconnected"] = "Disconnected",
            ["Status_ApiTooltip"] = "Click to check the connection and view details."
        };

        public static void SetLanguage(string lang)
        {
            if (lang != "vi" && lang != "en") return;
            if (CurrentLanguage == lang) return;

            CurrentLanguage = lang;
            OnLanguageChanged?.Invoke();
        }

        public static string Get(string key)
        {
            var dict = CurrentLanguage == "en" ? En : Vi;
            if (dict.TryGetValue(key, out var val)) return val;
            if (Vi.TryGetValue(key, out var fallback)) return fallback;
            return key;
        }

        public static string TranslateRole(string? role)
        {
            if (string.IsNullOrWhiteSpace(role)) return string.Empty;
            if (CurrentLanguage == "vi") return role.Trim() switch
            {
                "EIC" => "Tổng biên tập",
                "Admin" => "Quản trị hệ thống",
                "Editor" => "Biên tập viên",
                "Author" => "Tác giả",
                "Reviewer" => "Chuyên gia phản biện",
                "Reader" => "Độc giả",
                "All" => "Tất cả",
                _ => role
            };
            return role.Trim() switch
            {
                "Tổng biên tập" or "EIC" => Get("Role_EIC"),
                "Quản trị hệ thống" or "Quản trị viên" or "Admin" => Get("Role_Admin"),
                "Ban biên tập" or "Biên tập viên" or "Editor" => Get("Role_Editor"),
                "Tác giả" or "Author" => Get("Role_Author"),
                "Chuyên gia phản biện" or "Phản biện" or "Reviewer" => Get("Role_Reviewer"),
                "Độc giả" or "Reader" => Get("Role_Reader"),
                "Tất cả" or "All" => Get("Role_All"),
                _ => role
            };
        }

        public static string TranslateStatus(string status)
        {
            if (string.IsNullOrWhiteSpace(status)) return string.Empty;
            if (CurrentLanguage == "vi")
            {
                return status switch
                {
                    "HangDoiCanKiet" or "Queue Exhausted" => "Cần bổ sung phản biện",
                    "In Queue" or "Queued" => "Chờ phân công",
                    "Initial Review" => "Chờ sơ duyệt",
                    "Under Review" or "Reviewing" => "Đang phản biện",
                    "Revisions" or "Revisions Pending" => "Chờ chỉnh sửa",
                    "Format Revision" => "Chờ sửa hình thức",
                    "Revised Manuscript Submitted" or "Revised Manuscript" or "Revision Submitted" => "Đã gửi bản sửa",
                    "Pending Decision" or "Decision Pending" => "Chờ quyết định",
                    "Accepted" => "Đã chấp nhận",
                    "Copyediting" or "Typesetting" => "Đang chế bản",
                    "Ready to Publish" or "Ready for Publication" => "Sẵn sàng xuất bản",
                    "Galley Proof" or "Proof" => "Bản in thử",
                    "Proof Approval" => "Duyệt in thử",
                    "Pending Publication" => "Chờ xuất bản",
                    "Pending Publication Approval" => "Chờ duyệt xuất bản",
                    "Published" => "Đã xuất bản",
                    "Rejected" or "Declined" or "Desk Reject" => "Từ chối",
                    "Withdrawn" => "Đã rút",
                    "Active" => "Hoạt động",
                    "Locked" => "Bị khóa",
                    "Pending Response" => "Chờ phản hồi",
                    "Review Accepted" => "Đồng ý phản biện",
                    "In Progress" or "InProgress" => "Đang đánh giá",
                    "Completed" => "Đã đánh giá",
                    "Review Declined" => "Từ chối phản biện",
                    "Overdue" => "Quá hạn",
                    "Cancelled" or "Canceled" => "Đã hủy",
                    "In Editorial" => "Đang biên tập",
                    "In Preparation" => "Đang chuẩn bị số phát hành",
                    _ => status
                };
            }
            return status switch
            {
                "Chờ sơ duyệt" or "Đang sơ duyệt" or "Mới nộp" => "Initial Review",
                "Đang phản biện" or "Chờ phản biện" or "Reviewing" => "Under Review",
                "Chờ chỉnh sửa" or "Chờ nộp bản sửa" or "Yêu cầu chỉnh sửa" => "Revisions",
                "Chờ sửa hình thức" => "Format Revision",
                "Đã gửi bản sửa" or "Đã nộp bản sửa" or "Bản sửa đã gửi" => "Revised Manuscript Submitted",
                "Chờ quyết định" => "Decision Pending",
                "Đã chấp nhận" or "Chấp nhận đăng" or "Chấp nhận" => "Accepted",
                "Đang chế bản" => "Copyediting",
                "Sẵn sàng xuất bản" => "Ready to Publish",
                "Bản in thử" => "Galley Proof",
                "Duyệt in thử" => "Proof Approval",
                "Chờ xuất bản" or "Chờ phát hành" => "Pending Publication",
                "Chờ duyệt xuất bản" or "Chờ duyệt phát hành" => "Pending Publication Approval",
                "Đã xuất bản" or "Đã phát hành" or "Đã duyệt phát hành" => "Published",
                "Từ chối" or "Từ chối đăng" or "Đã từ chối" => "Rejected",
                "Đã rút" => "Withdrawn",
                "Hoạt động" => "Active",
                "Bị khóa" or "Đã đóng" or "Closed" => "Locked",
                "Chờ phản hồi" or "Chờ phản hồi tác giả" => "Pending Response",
                "Đồng ý phản biện" or "Đồng ý" => "Review Accepted",
                "Đang đánh giá" or "InProgress" => "In Progress",
                "Đã đánh giá" or "Hoàn thành" or "Completed" => "Completed",
                "Từ chối phản biện" or "Declined" => "Review Declined",
                "Quá hạn" => "Overdue",
                "Đã hủy" or "Canceled" => "Cancelled",
                "Trong hàng đợi" or "Chờ phân công" or "Queued" => "In Queue",
                "HangDoiCanKiet" or "Cần bổ sung phản biện" or "Cạn kiệt hàng đợi" => "Additional Reviewer Needed",
                "Đang biên tập" => "In Editorial",
                "Đang lên số" or "Đang chuẩn bị số phát hành" => "In Preparation",
                "Đã gửi lời mời" or "Mời phản biện" => "Invitation Sent",
                "Thất bại" => "Failed",
                _ => status
            };
        }

        public static string TranslateRecommendation(string? rec)
        {
            if (string.IsNullOrWhiteSpace(rec) || rec == "-") return CurrentLanguage == "en" ? "Pending recommendation" : "Chưa có kiến nghị";
            if (CurrentLanguage == "vi")
            {
                return rec switch
                {
                    "Pending recommendation" => "Chưa có kiến nghị",
                    "Accept" => "Chấp nhận đăng",
                    "Minor Rev." or "Minor Revision" => "Chỉnh sửa nhỏ",
                    "Major Rev." or "Major Revision" => "Chỉnh sửa lớn",
                    "Revise" or "Revision" => "Chỉnh sửa",
                    "Reject" => "Từ chối đăng",
                    _ => rec
                };
            }
            return rec switch
            {
                "Chưa có kiến nghị" => "Pending recommendation",
                "Chấp nhận đăng" or "Được đăng (Chấp nhận đăng)" or "Chấp nhận" => "Accept",
                "Chỉnh sửa nhỏ" or "Chỉnh sửa nhỏ không cần phản biện lại" or "Sửa lại và không cần gửi phản biện" => "Minor Rev.",
                "Chỉnh sửa lớn" or "Chỉnh sửa lớn và phản biện lại" or "Chỉnh sửa lớn và phản biện lại vòng 2" or "Sửa lại để có thể đăng (Cần phản biện lại)" => "Major Rev.",
                "Chỉnh sửa" or "Sửa" => "Revise",
                "Từ chối" or "Từ chối đăng" or "Không được đăng (Từ chối đăng)" => "Reject",
                _ => rec
            };
        }

        public static string TranslateRound(int round)
        {
            return CurrentLanguage == "en" ? $"Round {round}" : $"Vòng {round}";
        }

        public static string TranslateField(string? field)
        {
            if (string.IsNullOrWhiteSpace(field)) return string.Empty;
            if (CurrentLanguage == "vi") return field;

            string trimmed = field.Trim();
            if (trimmed.Equals("Công nghệ thông tin & Trí tuệ nhân tạo", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Công nghệ thông tin và Trí tuệ nhân tạo", StringComparison.OrdinalIgnoreCase))
                return "Information Technology & AI";
            if (trimmed.Equals("Công nghệ thông tin", StringComparison.OrdinalIgnoreCase))
                return "Information Technology";
            if (trimmed.Equals("Kỹ thuật Cơ khí & Tự động hóa", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Kỹ thuật cơ khí", StringComparison.OrdinalIgnoreCase))
                return "Mechanical Engineering & Automation";
            if (trimmed.Equals("Kỹ thuật Hóa học & Vật liệu mới", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Kỹ thuật hóa học", StringComparison.OrdinalIgnoreCase))
                return "Chemical Engineering & New Materials";
            if (trimmed.Equals("Khoa học Thực phẩm & Sinh học", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Công nghệ thực phẩm", StringComparison.OrdinalIgnoreCase))
                return "Food Science & Biotechnology";
            if (trimmed.Equals("Khoa học môi trường", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Khoa học Môi trường", StringComparison.OrdinalIgnoreCase))
                return "Environmental Sciences";
            if (trimmed.Equals("Kinh tế & Quản lý", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Kinh tế & Quản trị kinh doanh", StringComparison.OrdinalIgnoreCase))
                return "Economics & Management";
            if (trimmed.Equals("Kỹ thuật Điện - Điện tử", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Kỹ thuật điện", StringComparison.OrdinalIgnoreCase))
                return "Electrical & Electronics Engineering";
            if (trimmed.Equals("Khoa học và Kỹ thuật", StringComparison.OrdinalIgnoreCase) ||
                trimmed.Equals("Khoa học & Kỹ thuật", StringComparison.OrdinalIgnoreCase))
                return "Science & Technology";
            if (trimmed.Equals("Khoa học tự nhiên", StringComparison.OrdinalIgnoreCase))
                return "Natural Sciences";
            if (trimmed.Equals("Khoa học xã hội và nhân văn", StringComparison.OrdinalIgnoreCase))
                return "Social Sciences & Humanities";
            if (trimmed.Equals("Y sinh học & Dược học", StringComparison.OrdinalIgnoreCase))
                return "Biomedicine & Pharmacy";

            return field;
        }

        public static string TranslateFileType(string? fileType)
        {
            if (string.IsNullOrWhiteSpace(fileType)) return string.Empty;
            // Display labels only; keep the stored file-type values unchanged.
            if (CurrentLanguage == "vi") return fileType.Trim() switch
            {
                "Bản sửa sạch (Clean)" or "Bản sửa sạch" or "Bản sửa không đánh dấu" or "Bản đã sửa" or "Bản sửa hoàn chỉnh (Bản sạch)" or "Bản sửa hoàn chỉnh" => "Bản sửa hoàn chỉnh",
                "Bản giải trình BM-03" or "Bản giải trình (BM-03)" or "Bản giải trình" or "Bản giải trình tiếp thu ý kiến (BM-03)" or "Bản giải trình tiếp thu ý kiến" => "Bản giải trình tiếp thu ý kiến",
                "Bản sửa có đánh dấu (Track Changes)" or "Bản sửa có vết" or "Bản có đánh dấu chỗ sửa" or "Bản sửa có đánh dấu thay đổi (Track Changes)" or "Bản sửa có đánh dấu thay đổi" => "Bản sửa có đánh dấu thay đổi",
                _ => fileType
            };

            return fileType.Trim() switch
            {
                "Bản thảo gốc" => "Original Manuscript",
                "Bản thảo ẩn danh" => "Anonymous Blinded Manuscript",
                "Bản sửa đổi" => "Revised Manuscript",
                "Bản sửa sạch (Clean)" or "Bản sửa sạch" or "Bản sửa không đánh dấu" or "Bản đã sửa" or "Bản sửa hoàn chỉnh (Bản sạch)" or "Bản sửa hoàn chỉnh" => "Revised manuscript without change marks",
                "Bản sửa có đánh dấu (Track Changes)" or "Bản sửa có vết" or "Bản có đánh dấu chỗ sửa" or "Bản sửa có đánh dấu thay đổi (Track Changes)" or "Bản sửa có đánh dấu thay đổi" => "Tracked Changes Manuscript",
                "Bản giải trình BM-03" or "Bản giải trình (BM-03)" or "Bản giải trình" or "Bản giải trình tiếp thu ý kiến (BM-03)" or "Bản giải trình tiếp thu ý kiến" => "Author Response",
                "Minh chứng sơ duyệt / Độ tương đồng" or "Minh chứng sơ duyệt / Đạo văn" or "Minh chứng sơ duyệt" or "Kiểm tra độ tương đồng" or "Kiểm tra đạo văn" => "Screening / Plagiarism Report",
                "Bản in thử (Galley Proof)" or "Bản in thử" => "Galley Proof",
                "Phụ lục / Dữ liệu bổ sung" or "Phụ lục" => "Supplementary Appendix / Data",
                _ => fileType
            };
        }
    }
}
