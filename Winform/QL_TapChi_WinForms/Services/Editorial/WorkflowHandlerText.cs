using QL_TapChi_WinForms.UI.Workflow;
using System;
using System.Collections.Generic;
using System.Linq;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

/// <summary>
/// Bộ phân giải vai trò chịu trách nhiệm xử lý tiếp theo ("Người xử lý" / "Next handler")
/// cho toàn bộ danh sách công việc tòa soạn trên WinForms Desktop.
/// Tuân thủ quy tắc nghiệp vụ 6 giai đoạn tòa soạn HUIT:
/// - Tổng biên tập: Ra quyết định, phê duyệt tờ trình, duyệt xuất bản/phát hành, giải quyết khiếu nại thẩm quyền.
/// - Biên tập viên: Sơ duyệt, xử lý rút bài, mời/phân công phản biện, lập tờ trình, chế bản, kiểm tra số báo/DOI.
/// - Tác giả: Bổ sung hồ sơ, gửi bản sửa sau phản biện, xác nhận bản in thử (Proof).
/// - Người phản biện: Tiếp nhận lời mời, gửi phiếu đánh giá/chấm điểm bài báo.
/// - Hệ thống: Tự động hóa theo lịch (Số tạp chí đã lên lịch tự động phát hành).
/// - Đã kết thúc: Ấn phẩm/bài báo đã xuất bản, từ chối hoặc hoàn tất quy trình.
/// - Cần xác minh: Hồ sơ gặp xung đột dữ liệu, dữ liệu không đồng nhất hoặc bị tạm giữ kỹ thuật.
/// </summary>
public static class WorkflowHandlerText
{
    public const string EditorInChiefVi = "Tổng biên tập";
    public const string EditorInChiefEn = "Editor-in-Chief";

    public const string EditorVi = "Biên tập viên";
    public const string EditorEn = "Editor";

    public const string AuthorVi = "Tác giả";
    public const string AuthorEn = "Author";

    public const string ReviewerVi = "Người phản biện";
    public const string ReviewerEn = "Reviewer";

    public const string SystemVi = "Hệ thống";
    public const string SystemEn = "System";

    public const string CompletedVi = "Đã kết thúc";
    public const string CompletedEn = "Completed";

    public const string VerificationNeededVi = "Cần xác minh";
    public const string VerificationNeededEn = "Verification needed";

    public static string Header(bool en = false) => en ? "Next handler" : "Người xử lý";

    /// <summary>
    /// Phân giải Người xử lý cho bản thảo / bài báo (BaiBao) trong Dashboard BTV, Quản lý bài báo, v.v.
    /// Đối chiếu cả WorkflowListState có cấu trúc và trạng thái chuỗi vòng đời bài báo.
    /// </summary>
    public static string Resolve(BaiBao? article, bool en = false)
    {
        if (article == null) return en ? VerificationNeededEn : VerificationNeededVi;

        // 1. Xét các trường hợp quy trình có cấu trúc (WorkflowState cases) trước
        // (đặc biệt quan trọng đối với các phản ánh sau xuất bản, đính chính, rút bài trên bài đã xuất bản/từ chối)
        if (article.WorkflowState is { Cases: { Count: > 0 } cases })
        {
            // Trạng thái kỹ thuật bất thường hoặc chặn
            if (cases.Contains(WorkflowListCase.Unverified) || cases.Contains(WorkflowListCase.ProofBlocked))
            {
                return en ? VerificationNeededEn : VerificationNeededVi;
            }

            // Chờ Tổng biên tập quyết định / phê duyệt
            // Bao gồm: Rút bài chờ TBT, Phản ánh chờ thẩm tra/quyết định độc lập, Tờ trình sơ duyệt/phản biện,
            // Danh sách phân công phản biện, Đính chính chờ duyệt
            if (cases.Any(c => c is WorkflowListCase.WithdrawalPending
                            or WorkflowListCase.ConcernPending
                            or WorkflowListCase.ConcernDecision
                            or WorkflowListCase.ProposalPending
                            or WorkflowListCase.InitialProposalPending
                            or WorkflowListCase.RosterPending
                            or WorkflowListCase.SupplementalPending
                            or WorkflowListCase.AmendmentPending))
            {
                return en ? EditorInChiefEn : EditorInChiefVi;
            }

            // Chờ tác giả xử lý (bản sửa, bản in thử)
            if (cases.Any(c => c is WorkflowListCase.ProofAwaitingAuthor
                            or WorkflowListCase.ProofOverdue
                            or WorkflowListCase.RevisionMissing))
            {
                return en ? AuthorEn : AuthorVi;
            }

            // Chờ chuyên gia phản biện chấm
            if (cases.Contains(WorkflowListCase.SupplementalReviewing))
            {
                return en ? ReviewerEn : ReviewerVi;
            }

            // Tự động hóa hệ thống (chỉ dành cho số báo đã lên lịch phát hành)
            if (cases.Contains(WorkflowListCase.IssueScheduled))
            {
                return en ? SystemEn : SystemVi;
            }

            // Các trường hợp tờ trình / bản in thử / rà soát dữ liệu / DOI thuộc trách nhiệm Biên tập viên
            if (cases.Any(c => c is WorkflowListCase.WithdrawalCheck
                            or WorkflowListCase.WithdrawalReturned
                            or WorkflowListCase.ConcernCheck
                            or WorkflowListCase.ConcernResolve
                            or WorkflowListCase.ConcernFollowUp
                            or WorkflowListCase.ProofPreparing
                            or WorkflowListCase.ProofSaved
                            or WorkflowListCase.ProofChanges
                            or WorkflowListCase.ProofApproved
                            or WorkflowListCase.ProofStale
                            or WorkflowListCase.RevisionCheck
                            or WorkflowListCase.RevisionReady
                            or WorkflowListCase.ProposalDraft
                            or WorkflowListCase.ProposalReturned
                            or WorkflowListCase.SourceChanged
                            or WorkflowListCase.RereviewPackage
                            or WorkflowListCase.RosterApproved
                            or WorkflowListCase.RosterReturned
                            or WorkflowListCase.RosterDraft
                            or WorkflowListCase.RereviewPackageStale
                            or WorkflowListCase.RosterStale
                            or WorkflowListCase.InitialProposalDraft
                            or WorkflowListCase.InitialProposalReturned
                            or WorkflowListCase.SupplementalApproved
                            or WorkflowListCase.SupplementalReturned
                            or WorkflowListCase.InitialSourceChanged
                            or WorkflowListCase.SupplementalSourceChanged
                            or WorkflowListCase.AmendmentDraft
                            or WorkflowListCase.AmendmentReturned
                            or WorkflowListCase.AmendmentApproved
                            or WorkflowListCase.DoiPending
                            or WorkflowListCase.DoiFailed
                            or WorkflowListCase.PagesNeedChecking
                            or WorkflowListCase.IssueFindings
                            or WorkflowListCase.IssueChanged))
            {
                return en ? EditorEn : EditorVi;
            }
        }

        // 2. Trạng thái kết thúc / hủy / đóng / hoàn tất (khi không có case quy trình mở nào khác)
        string status = (article.TrangThai ?? "").Trim();
        if (IsCompletedStatus(status))
        {
            return en ? CompletedEn : CompletedVi;
        }

        // 3. Xét giai đoạn sơ duyệt (ScreeningStage)
        if (article.ScreeningStage is { Length: > 0 } stage)
        {
            if (stage == "PendingEic")
                return en ? EditorInChiefEn : EditorInChiefVi;
            if (stage == "HeldForVerification")
                return en ? EditorInChiefEn : EditorInChiefVi;
            if (stage == "PendingAuthor")
                return en ? AuthorEn : AuthorVi;
        }

        // No invitation has been sent yet: the editor must prepare the reviewer selection.
        if (status == "Đang phản biện" && article.SoPhanBienDaGiao == 0)
            return en ? EditorEn : EditorVi;

        // 4. Xét trạng thái nghiệp vụ chuẩn theo quy định luồng tòa soạn
        return ResolveByStatusString(status, en);
    }

    /// <summary>
    /// Phân giải Người xử lý cho hồ sơ Tiếp nhận / Sơ duyệt (IntakeListItem).
    /// </summary>
    public static string Resolve(IntakeListItem? item, bool en = false)
    {
        if (item == null) return en ? VerificationNeededEn : VerificationNeededVi;

        if (item.ScreeningStage == "PendingEic")
            return en ? EditorInChiefEn : EditorInChiefVi;
        if (item.ScreeningStage == "HeldForVerification")
            return en ? EditorInChiefEn : EditorInChiefVi;
        if (item.Group == IntakeGroup.WaitingAuthor || item.ScreeningStage == "PendingAuthor")
            return en ? AuthorEn : AuthorVi;

        // Trạng thái chờ sơ duyệt hoặc kiểm tra ban đầu thuộc trách nhiệm BTV
        return en ? EditorEn : EditorVi;
    }

    /// <summary>
    /// Phân giải Người xử lý cho hàng đợi phê duyệt của Tổng biên tập (EicApprovalItem).
    /// Không đổi người xử lý sang "Cần xác minh" chỉ vì !IsEligible (ví dụ chưa tới ngày phát hành),
    /// vì hồ sơ vẫn đang nằm trong hàng đợi trách nhiệm của TBT.
    /// </summary>
    public static string Resolve(EicApprovalItem? item, bool en = false)
    {
        if (item == null) return en ? VerificationNeededEn : VerificationNeededVi;

        // Production dossiers include read-only monitoring records, not only EIC approvals.
        // Use the manuscript's current author/editor task rather than the viewer's role.
        if (item.RequestTypeKey == "PublishApproval" && item.Tag is BaiBao manuscript)
            return Resolve(manuscript, en);

        // Hồ sơ bị trả về Biên tập viên kiểm tra lại do đổi dữ liệu nguồn hoặc chưa đủ điều kiện
        if (item.RawStatus == "Stale"
            || (!string.IsNullOrEmpty(item.DossierStatus) && (item.DossierStatus.Contains("trả Biên tập viên") || item.DossierStatus.Contains("return to editor"))))
        {
            return en ? EditorEn : EditorVi;
        }

        // Tạm dừng để xác minh nghiệp vụ do dữ liệu không nhất quán
        if (item.HasInconsistentStatus)
        {
            return en ? VerificationNeededEn : VerificationNeededVi;
        }

        // Hàng đợi chính thức đến lượt Tổng biên tập duyệt
        return en ? EditorInChiefEn : EditorInChiefVi;
    }

    /// <summary>
    /// Phân giải Người xử lý cho ấn phẩm số tạp chí (SoTapChi).
    /// </summary>
    public static string Resolve(SoTapChi? issue, bool en = false)
    {
        if (issue == null) return en ? VerificationNeededEn : VerificationNeededVi;

        if (issue.WorkflowState?.Cases?.Contains(WorkflowListCase.IssueScheduled) == true)
        {
            return en ? SystemEn : SystemVi;
        }

        var stage = IssueWorkflowPolicy.GetStage(issue.TrangThai);
        return stage switch
        {
            IssueWorkflowStage.Draft => en ? EditorEn : EditorVi,
            IssueWorkflowStage.Returned => en ? EditorEn : EditorVi,
            IssueWorkflowStage.PendingApproval => en ? EditorInChiefEn : EditorInChiefVi,
            IssueWorkflowStage.Published => en ? CompletedEn : CompletedVi,
            _ => en ? VerificationNeededEn : VerificationNeededVi
        };
    }

    /// <summary>
    /// Phân giải Người xử lý cho bài báo trong phân hệ Phản biện (ReviewWorkspaceArticle).
    /// Lưu ý: IsClosed chỉ có nghĩa bài báo đã rời khu vực theo dõi phản biện (hoàn tất đánh giá,
    /// chuyển sang Chờ quyết định, Chờ tác giả sửa, hoặc Đang chế bản), không đồng nghĩa toàn bộ quy trình đã kết thúc.
    /// </summary>
    internal static string Resolve(ReviewWorkspaceArticle? article, IReadOnlyList<ArticleWorkCase> cases, bool en = false)
    {
        if (article == null) return en ? VerificationNeededEn : VerificationNeededVi;

        // 1. Kiểm tra trạng thái kết thúc hoàn toàn (xuất bản / từ chối / rút bài)
        if (IsCompletedStatus(article.Status))
        {
            return en ? CompletedEn : CompletedVi;
        }

        // 2. Xét trường hợp có cấu trúc Work nếu có
        if (article.Work is { Cases: { Count: > 0 } workCases })
        {
            if (workCases.Contains(WorkflowListCase.Unverified) || workCases.Contains(WorkflowListCase.ProofBlocked))
                return en ? VerificationNeededEn : VerificationNeededVi;

            if (workCases.Any(c => c is WorkflowListCase.InitialProposalPending
                                or WorkflowListCase.ProposalPending
                                or WorkflowListCase.RosterPending
                                or WorkflowListCase.SupplementalPending
                                or WorkflowListCase.WithdrawalPending
                                or WorkflowListCase.ConcernPending
                                or WorkflowListCase.ConcernDecision
                                or WorkflowListCase.AmendmentPending))
            {
                return en ? EditorInChiefEn : EditorInChiefVi;
            }

            if (workCases.Any(c => c is WorkflowListCase.ProofAwaitingAuthor
                                or WorkflowListCase.ProofOverdue
                                or WorkflowListCase.RevisionMissing))
            {
                return en ? AuthorEn : AuthorVi;
            }

            if (workCases.Contains(WorkflowListCase.SupplementalReviewing))
            {
                return en ? ReviewerEn : ReviewerVi;
            }

            if (workCases.Contains(WorkflowListCase.IssueScheduled))
            {
                return en ? SystemEn : SystemVi;
            }

            if (workCases.Any(c => c is WorkflowListCase.InitialProposalDraft
                                or WorkflowListCase.InitialProposalReturned
                                or WorkflowListCase.ProposalDraft
                                or WorkflowListCase.ProposalReturned
                                or WorkflowListCase.RosterDraft
                                or WorkflowListCase.RosterReturned
                                or WorkflowListCase.WithdrawalCheck
                                or WorkflowListCase.ConcernCheck
                                or WorkflowListCase.ConcernResolve
                                or WorkflowListCase.ConcernFollowUp
                                or WorkflowListCase.ProofPreparing
                                or WorkflowListCase.ProofSaved
                                or WorkflowListCase.ProofChanges
                                or WorkflowListCase.ProofApproved
                                or WorkflowListCase.RevisionCheck
                                or WorkflowListCase.RevisionReady
                                or WorkflowListCase.DoiPending
                                or WorkflowListCase.DoiFailed
                                or WorkflowListCase.PagesNeedChecking))
            {
                return en ? EditorEn : EditorVi;
            }
        }

        // 3. Nếu bài báo đã rời khu vực phản biện (IsClosed = true):
        // Dựa vào trạng thái thực tế của bài báo để xác định vai trò tiếp theo
        if (article.IsClosed)
        {
            return ResolveByStatusString(article.Status, en);
        }

        // Missing a required reviewer is an editorial action even while another reviewer is working.
        if (cases.Contains(ArticleWorkCase.MissingReviewers) || article.AwaitingInvitation)
            return en ? EditorEn : EditorVi;

        // 4. Nếu bài báo đang trong khu vực phản biện tích cực:
        // Nếu có phản biện đang thực hiện hoặc chờ trả lời (kể cả trường hợp vòng 2 hoặc người thứ 3)
        if (article.Reviewing > 0 || article.WaitingResponses > 0)
        {
            return en ? ReviewerEn : ReviewerVi;
        }

        // Thiếu người phản biện hoặc chưa mời phản biện -> BTV phải chỉ định/mời
        if (cases.Contains(ArticleWorkCase.MissingReviewers)
            || article.AwaitingInvitation
            || (article.Assignments.Count == 0 && article.Reviewing == 0 && article.WaitingResponses == 0))
        {
            return en ? EditorEn : EditorVi;
        }

        // Đã đủ phiếu hoặc có xung đột cần BTV lập tờ trình
        if (cases.Contains(ArticleWorkCase.ReviewsReady)
            || article.CompletedStates >= 2
            || cases.Contains(ArticleWorkCase.ConflictingReviews)
            || article.Work?.Cases.Any(c => c is WorkflowListCase.InitialProposalDraft or WorkflowListCase.RosterDraft) == true)
        {
            return en ? EditorEn : EditorVi;
        }

        // Trường hợp còn lại: dựa theo trạng thái chuỗi
        return ResolveByStatusString(article.Status, en);
    }

    private static bool IsCompletedStatus(string? status)
    {
        if (string.IsNullOrWhiteSpace(status)) return false;
        string s = status.Trim();
        return s is "Đã xuất bản" or "Xuất bản" or "Đã phát hành" or "Published"
            or "Từ chối" or "Đã từ chối" or "Bị từ chối" or "Từ chối bài báo" or "Rejected" or "Declined"
            or "Rút bài" or "Đã rút" or "Withdrawn";
    }

    private static string ResolveByStatusString(string? status, bool en)
    {
        if (string.IsNullOrWhiteSpace(status)) return en ? VerificationNeededEn : VerificationNeededVi;
        string s = status.Trim();

        return s switch
        {
            "Mới nộp" or "Chờ sơ duyệt" or "Đang sơ duyệt" => en ? EditorEn : EditorVi,
            "Chờ sửa hình thức" or "Chờ chỉnh sửa" or "Yêu cầu chỉnh sửa" => en ? AuthorEn : AuthorVi,
            "Đã gửi bản sửa" => en ? EditorEn : EditorVi,
            "Chờ phản biện" => en ? EditorEn : EditorVi,
            "Đang phản biện" => en ? ReviewerEn : ReviewerVi,
            "Chờ quyết định" => en ? EditorInChiefEn : EditorInChiefVi,
            "Đã chấp nhận" or "Chấp nhận đăng" => en ? EditorEn : EditorVi,
            "Đang chế bản" or "Chờ chuẩn bị bản in" => en ? EditorEn : EditorVi,
            "Sẵn sàng xuất bản" or "Chờ xuất bản" => en ? EditorEn : EditorVi,
            "Chờ duyệt xuất bản" => en ? EditorInChiefEn : EditorInChiefVi,
            "Đã xuất bản" or "Xuất bản" or "Đã phát hành" or "Published" => en ? CompletedEn : CompletedVi,
            "Từ chối" or "Đã từ chối" or "Bị từ chối" or "Từ chối bài báo" or "Rejected" or "Declined" => en ? CompletedEn : CompletedVi,
            "Rút bài" or "Đã rút" or "Withdrawn" => en ? CompletedEn : CompletedVi,
            _ => en ? VerificationNeededEn : VerificationNeededVi
        };
    }
}
