using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services;

public static class WorkflowListText
{
    public static string Caption(WorkflowListCase value, bool en) => value switch
    {
        WorkflowListCase.Unverified => en ? "Actions not verified" : "Chưa tải được việc cần xử lý",
        WorkflowListCase.WithdrawalCheck => en ? "Withdrawal needs checking" : "Yêu cầu rút cần kiểm tra",
        WorkflowListCase.WithdrawalPending => en ? "Withdrawal awaiting decision" : "Rút bài chờ Tổng biên tập quyết định",
        WorkflowListCase.WithdrawalReturned => en ? "Withdrawal returned" : "Hồ sơ rút cần bổ sung",
        WorkflowListCase.ConcernCheck => en ? "Concern needs checking" : "Phản ánh cần kiểm tra",
        WorkflowListCase.ConcernPending => en ? "Concern awaiting assessment" : "Phản ánh chờ thẩm tra",
        WorkflowListCase.ConcernResolve => en ? "Concern needs resolution" : "Phản ánh cần giải quyết",
        WorkflowListCase.ConcernDecision => en ? "Concern awaiting decision" : "Phản ánh chờ quyết định",
        WorkflowListCase.ConcernFollowUp => en ? "Concern follow-up" : "Phản ánh cần theo dõi",
        WorkflowListCase.ProofPreparing => en ? "Prepare proof PDF" : "Chờ chuẩn bị bản in thử",
        WorkflowListCase.ProofSaved => en ? "Proof not sent" : "Bản in thử chưa gửi tác giả",
        WorkflowListCase.ProofAwaitingAuthor => en ? "Awaiting author proof approval" : "Chờ tác giả duyệt bản in thử",
        WorkflowListCase.ProofOverdue => en ? "Proof response overdue" : "Quá hạn phản hồi bản in thử",
        WorkflowListCase.ProofChanges => en ? "Author requested proof changes" : "Tác giả yêu cầu sửa bản in thử",
        WorkflowListCase.ProofApproved => en ? "Author approved; complete production" : "Tác giả đã xác nhận, chờ hoàn tất",
        WorkflowListCase.ProofStale => en ? "Proof source changed" : "Dữ liệu chế bản đã thay đổi",
        WorkflowListCase.ProofBlocked => en ? "Production on hold" : "Chế bản đang bị chặn",
        WorkflowListCase.RevisionMissing => en ? "Revision files missing" : "Bản sửa thiếu tài liệu",
        WorkflowListCase.RevisionCheck => en ? "Check revised submission" : "Chờ kiểm tra bản sửa",
        WorkflowListCase.RevisionReady => en ? "Revision needs supplementation" : "Bản sửa cần bổ sung",
        WorkflowListCase.ProposalDraft => en ? "Prepare revision proposal" : "Chờ lập hoặc trình bản sửa",
        WorkflowListCase.ProposalPending => en ? "Revision proposal awaiting decision" : "Tờ trình bản sửa chờ phê duyệt",
        WorkflowListCase.ProposalReturned => en ? "Revision proposal returned" : "Tờ trình bản sửa cần bổ sung",
        WorkflowListCase.SourceChanged => en ? "Evidence changed; check again" : "Dữ liệu đã thay đổi, cần kiểm tra lại",
        WorkflowListCase.RereviewPackage => en ? "Prepare re-review files" : "Chờ chuẩn bị hồ sơ tái phản biện",
        WorkflowListCase.RosterPending => en ? "Re-review roster awaiting approval" : "Danh sách tái phản biện chờ duyệt",
        WorkflowListCase.RosterApproved => en ? "Re-review approved; send invitations" : "Tái phản biện đã duyệt, chờ mời",
        WorkflowListCase.RosterReturned => en ? "Re-review roster returned" : "Danh sách tái phản biện cần bổ sung",
        WorkflowListCase.RereviewPackageStale => en ? "Re-review files need checking again" : "Hồ sơ tái phản biện cần đối chiếu lại",
        WorkflowListCase.RosterStale => en ? "Re-review roster needs checking again" : "Danh sách tái phản biện cần kiểm tra lại",
        WorkflowListCase.InitialSourceChanged => en ? "Post-review evidence changed" : "Dữ liệu phản biện đã thay đổi, cần đối chiếu lại",
        WorkflowListCase.SupplementalSourceChanged => en ? "Supplemental review evidence changed" : "Dữ liệu phản biện bổ sung đã cập nhật",
        WorkflowListCase.RosterDraft => en ? "Prepare re-review roster" : "Chờ lập danh sách tái phản biện",
        WorkflowListCase.AmendmentDraft => en ? "Prepare correction or retraction" : "Đính chính hoặc thu hồi đang soạn",
        WorkflowListCase.AmendmentPending => en ? "Amendment awaiting approval" : "Đính chính hoặc thu hồi chờ duyệt",
        WorkflowListCase.AmendmentReturned => en ? "Amendment returned" : "Đính chính hoặc thu hồi cần bổ sung",
        WorkflowListCase.AmendmentApproved => en ? "Amendment approved; publish notice" : "Thông báo đã duyệt, chưa công bố",
        WorkflowListCase.Corrected => en ? "Correction published" : "Đã công bố đính chính",
        WorkflowListCase.Retracted => en ? "Retraction published" : "Đã công bố thu hồi",
        WorkflowListCase.IssueFindings => en ? "Issue needs checking" : "Số còn điểm cần kiểm tra",
        WorkflowListCase.IssueChanged => en ? "Issue contents changed" : "Nội dung số cần đối chiếu lại",
        WorkflowListCase.IssueScheduled => en ? "Release scheduled" : "Đã hẹn giờ phát hành",
        WorkflowListCase.DoiPending => en ? "DOI verification pending" : "DOI chờ xác thực",
        WorkflowListCase.DoiFailed => en ? "DOI needs checking" : "DOI cần kiểm tra",
        WorkflowListCase.PagesNeedChecking => en ? "Pages need checking" : "Khoảng trang cần kiểm tra",
        WorkflowListCase.InitialProposalDraft => en ? "Prepare post-review proposal" : "Chờ lập hoặc trình tờ trình",
        WorkflowListCase.InitialProposalPending => en ? "Post-review proposal awaiting decision" : "Tờ trình sau phản biện chờ Tổng biên tập duyệt",
        WorkflowListCase.InitialProposalReturned => en ? "Post-review proposal returned" : "Tờ trình sau phản biện cần bổ sung",
        WorkflowListCase.SupplementalPending => en ? "Supplemental review awaiting approval" : "Phản biện bổ sung chờ duyệt",
        WorkflowListCase.SupplementalApproved => en ? "Supplemental review approved; invite" : "Phản biện bổ sung đã duyệt, chờ mời",
        WorkflowListCase.SupplementalReturned => en ? "Supplemental review returned" : "Hồ sơ phản biện bổ sung cần sửa",
        WorkflowListCase.SupplementalReviewing => en ? "Supplemental review in progress" : "Đang phản biện bổ sung",
        _ => ""
    };

    public static string Caption(WorkflowListCase value, bool en, WorkflowListState? state)
    {
        string text = Caption(value, en);
        return (int)value is >= 120 and <= 124 && state?.OpenConcernCount is > 0
            ? text + (en ? $" ({state.OpenConcernCount} open)" : $" ({state.OpenConcernCount} vụ chưa giải quyết)") : text;
    }

    public static string Describe(WorkflowListState? state, bool en) => state == null ? ""
        : string.Join(" · ", state.Cases.Select(c => Caption(c, en, state)).Where(t => t.Length > 0));

    public static string Append(string status, WorkflowListState? state, bool en)
    {
        string work = Describe(state, en);
        return work.Length == 0 ? status : status + Environment.NewLine + work;
    }

    public static string Describe(IssueListState? state, bool en)
    {
        if (state == null) return "";
        var parts = state.Cases.Select(c => c == WorkflowListCase.IssueFindings
            ? (en ? $"{state.FindingsCount} checks needed" : $"Còn {state.FindingsCount} điểm cần kiểm tra") : Caption(c, en)).ToList();
        if (state.ScheduledAtUtc is {} at)
            parts.Add(at.UtcToVietnamTime().ToString("dd/MM/yyyy HH:mm"));
        return string.Join(" · ", parts);
    }
}
