using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Workflow;

internal enum ArticleWorkCase
{
    ReviewOverdue = 3,
    MissingReviewers = 5,
    InvitationExpired = 8,
    ReviewsReady = 9,
    ConflictingReviews = 10,
    RevisionSubmitted = 11,
    Unverified = (int)WorkflowListCase.Unverified,
    WithdrawalCheck = (int)WorkflowListCase.WithdrawalCheck,
    WithdrawalPending = (int)WorkflowListCase.WithdrawalPending,
    WithdrawalReturned = (int)WorkflowListCase.WithdrawalReturned,
    ConcernCheck = (int)WorkflowListCase.ConcernCheck,
    ConcernPending = (int)WorkflowListCase.ConcernPending,
    ConcernResolve = (int)WorkflowListCase.ConcernResolve,
    ConcernDecision = (int)WorkflowListCase.ConcernDecision,
    ConcernFollowUp = (int)WorkflowListCase.ConcernFollowUp,
    ProofPreparing = (int)WorkflowListCase.ProofPreparing,
    ProofSaved = (int)WorkflowListCase.ProofSaved,
    ProofAwaitingAuthor = (int)WorkflowListCase.ProofAwaitingAuthor,
    ProofOverdue = (int)WorkflowListCase.ProofOverdue,
    ProofChanges = (int)WorkflowListCase.ProofChanges,
    ProofApproved = (int)WorkflowListCase.ProofApproved,
    ProofStale = (int)WorkflowListCase.ProofStale,
    ProofBlocked = (int)WorkflowListCase.ProofBlocked,
    RevisionMissing = (int)WorkflowListCase.RevisionMissing,
    RevisionCheck = (int)WorkflowListCase.RevisionCheck,
    RevisionReady = (int)WorkflowListCase.RevisionReady,
    ProposalDraft = (int)WorkflowListCase.ProposalDraft,
    ProposalPending = (int)WorkflowListCase.ProposalPending,
    ProposalReturned = (int)WorkflowListCase.ProposalReturned,
    SourceChanged = (int)WorkflowListCase.SourceChanged,
    RereviewPackage = (int)WorkflowListCase.RereviewPackage,
    RosterPending = (int)WorkflowListCase.RosterPending,
    RosterApproved = (int)WorkflowListCase.RosterApproved,
    RosterReturned = (int)WorkflowListCase.RosterReturned,
    RosterDraft = (int)WorkflowListCase.RosterDraft,
    RereviewPackageStale = (int)WorkflowListCase.RereviewPackageStale,
    RosterStale = (int)WorkflowListCase.RosterStale,
    AmendmentDraft = (int)WorkflowListCase.AmendmentDraft,
    AmendmentPending = (int)WorkflowListCase.AmendmentPending,
    AmendmentReturned = (int)WorkflowListCase.AmendmentReturned,
    AmendmentApproved = (int)WorkflowListCase.AmendmentApproved,
    Corrected = (int)WorkflowListCase.Corrected,
    Retracted = (int)WorkflowListCase.Retracted,
    IssueFindings = (int)WorkflowListCase.IssueFindings,
    IssueChanged = (int)WorkflowListCase.IssueChanged,
    IssueScheduled = (int)WorkflowListCase.IssueScheduled,
    DoiPending = (int)WorkflowListCase.DoiPending,
    DoiFailed = (int)WorkflowListCase.DoiFailed,
    PagesNeedChecking = (int)WorkflowListCase.PagesNeedChecking,
    InitialProposalDraft = (int)WorkflowListCase.InitialProposalDraft,
    InitialProposalPending = (int)WorkflowListCase.InitialProposalPending,
    InitialProposalReturned = (int)WorkflowListCase.InitialProposalReturned,
    SupplementalPending = (int)WorkflowListCase.SupplementalPending,
    SupplementalApproved = (int)WorkflowListCase.SupplementalApproved,
    SupplementalReturned = (int)WorkflowListCase.SupplementalReturned,
    SupplementalReviewing = (int)WorkflowListCase.SupplementalReviewing,
    InitialSourceChanged = (int)WorkflowListCase.InitialSourceChanged,
    SupplementalSourceChanged = (int)WorkflowListCase.SupplementalSourceChanged
}

internal static class ArticleWorkCases
{
    internal static IReadOnlyList<ArticleWorkCase> Evaluate(BaiBao article,
        IEnumerable<PhanCongPhanBien> assignments, DateTime today)
    {
        var extra = (article.WorkflowState?.Cases ?? []).Where(c => ThesisUiScope.IncludesCase((int)c)).Select(c => (ArticleWorkCase)(int)c).ToArray();
        if (article.TrangThai == "Đã gửi bản sửa" && article.HasRevisionSubmission)
            return extra.Any(c => (int)c is >= 140 and <= 153) ? extra : [ArticleWorkCase.RevisionSubmitted, .. extra];
        if (article.TrangThai is not ("Chờ phản biện" or "Đang phản biện")) return extra;

        var source = assignments.Where(p => p.MaBaiBao == article.MaBaiBao && p.SoVong > 0).ToArray();
        int round = source.Select(p => p.SoVong).DefaultIfEmpty(1).Max();
        var current = source.Where(p => p.SoVong == round && p.MaNguoiDung > 0)
            .GroupBy(p => p.MaNguoiDung)
            .Select(g => g.OrderByDescending(p => p.NgayPhanCong).ThenByDescending(p => p.MaPhanCong).First())
            .ToArray();
        bool Completed(PhanCongPhanBien p) => !ReviewQueueHelper.IsCancelled(p)
            && !ReviewQueueHelper.IsDeclined(p) && !ReviewQueueHelper.IsInQueue(p)
            && ReviewWorkspaceService.Classify(p.TrangThai) != ReviewWorkKind.WaitingResponse
            && (p.MaPhieuDaNop > 0 || p.DaDanhGia
                || ReviewWorkspaceService.Classify(p.TrangThai) == ReviewWorkKind.CompletedState);
        bool Working(PhanCongPhanBien p) => !Completed(p)
            && (ReviewWorkspaceService.Classify(p.TrangThai) == ReviewWorkKind.Reviewing
                || p.TrangThai is "Đồng ý" or "Reviewing");
        bool Waiting(PhanCongPhanBien p) => !Completed(p)
            && ReviewWorkspaceService.Classify(p.TrangThai) == ReviewWorkKind.WaitingResponse;
        bool Expired(PhanCongPhanBien p) => !Completed(p) && (p.TrangThai is "Quá hạn" or "Overdue" or "Expired"
            or "Hết hạn" or "Hết hạn lời mời" or "Invitation Expired"
            || (Waiting(p) && p.HanPhanHoi.HasValue && p.HanPhanHoi.Value.Date < today.Date));

        var cases = new List<ArticleWorkCase>();
        if (current.Any(p => Working(p) && p.HanHoanThanh.HasValue && p.HanHoanThanh.Value.Date < today.Date))
            cases.Add(ArticleWorkCase.ReviewOverdue);
        int occupied = current.Count(p => Completed(p) || Working(p) || (Waiting(p) && !Expired(p)));
        if (occupied < 2 && current.Any(Expired)) cases.Add(ArticleWorkCase.InvitationExpired);
        if (occupied < 2) cases.Add(ArticleWorkCase.MissingReviewers);

        var completed = current.Where(Completed).ToArray();
        bool conflict = completed.Length == 2 && completed.Any(p => Accept(p.KienNghi))
            && completed.Any(p => Reject(p.KienNghi));
        if (conflict) cases.Add(ArticleWorkCase.ConflictingReviews);
        else if (completed.Length >= 2 && !current.Any(p => Working(p) || (Waiting(p) && !Expired(p))))
            cases.Add(ArticleWorkCase.ReviewsReady);
        if (extra.Any(c => c is ArticleWorkCase.InitialProposalPending or ArticleWorkCase.InitialProposalReturned
            or ArticleWorkCase.SupplementalPending or ArticleWorkCase.SupplementalApproved or ArticleWorkCase.SupplementalReviewing))
            cases.Remove(ArticleWorkCase.ReviewsReady);
        cases.AddRange(extra);
        return cases.Distinct().ToArray();
    }

    internal static bool Matches(IReadOnlyList<ArticleWorkCase> cases, int key) => key == 0 || cases.Any(c => key switch
    {
        1001 => c is ArticleWorkCase.RevisionSubmitted or ArticleWorkCase.RevisionMissing or ArticleWorkCase.RevisionCheck or ArticleWorkCase.RevisionReady,
        1002 => c is ArticleWorkCase.ProposalDraft or ArticleWorkCase.ProposalPending or ArticleWorkCase.ProposalReturned,
        1003 => c is ArticleWorkCase.RereviewPackage or ArticleWorkCase.RosterPending or ArticleWorkCase.RosterApproved or ArticleWorkCase.RosterReturned or ArticleWorkCase.RosterDraft,
        1004 => c is ArticleWorkCase.SourceChanged or ArticleWorkCase.RereviewPackageStale or ArticleWorkCase.RosterStale,
        1011 => c is ArticleWorkCase.ProofPreparing or ArticleWorkCase.ProofSaved,
        1012 => c is ArticleWorkCase.ProofAwaitingAuthor or ArticleWorkCase.ProofOverdue or ArticleWorkCase.ProofChanges,
        1013 => c is ArticleWorkCase.ProofApproved,
        1014 => c is ArticleWorkCase.ProofStale or ArticleWorkCase.ProofBlocked,
        2000 => (int)c is >= 110 and <= 112,
        2001 => (int)c is >= 120 and <= 124,
        _ => (int)c == key
    });

    private static bool Accept(string? value) => value?.Trim().ToLowerInvariant()
        is "chấp nhận" or "chấp nhận đăng" or "chấp nhận đăng bài" or "accept" or "accepted" or "acceptance";
    private static bool Reject(string? value) => value?.Trim().ToLowerInvariant()
        is "từ chối" or "từ chối đăng" or "từ chối đăng bài" or "reject" or "rejected" or "rejection";

    internal static string Caption(ArticleWorkCase value, bool en, WorkflowListState? state) =>
        (int)value >= 100 ? WorkflowListText.Caption((WorkflowListCase)(int)value, en, state) : Caption(value, en);

    internal static string Caption(ArticleWorkCase value, bool en) => value switch
    {
        ArticleWorkCase.ReviewOverdue => en ? "Review overdue" : "Phản biện quá hạn",
        ArticleWorkCase.InvitationExpired => en ? "Invitation expired" : "Lời mời quá hạn",
        ArticleWorkCase.MissingReviewers => en ? "Missing reviewers" : "Thiếu người phản biện",
        ArticleWorkCase.ReviewsReady => en ? "Reviews ready to summarize" : "Đủ phiếu chờ tổng hợp",
        ArticleWorkCase.ConflictingReviews => en ? "Conflicting reviews" : "Phản biện bất đồng",
        ArticleWorkCase.RevisionSubmitted => en ? "Revision submitted" : "Đã nộp bản sửa",
        (ArticleWorkCase)1001 => en ? "Check revisions" : "Kiểm tra bản sửa",
        (ArticleWorkCase)1002 => en ? "Revision proposals" : "Tờ trình bản sửa",
        (ArticleWorkCase)1003 => en ? "Re-review" : "Tái phản biện",
        (ArticleWorkCase)1004 => en ? "Need re-checking" : "Cần đối chiếu lại",
        (ArticleWorkCase)1011 => en ? "Prepare proof" : "Chuẩn bị bản in thử",
        (ArticleWorkCase)1012 => en ? "Awaiting author proof" : "Chờ tác giả duyệt bản in",
        (ArticleWorkCase)1013 => en ? "Author approved" : "Chờ hoàn tất xuất bản",
        (ArticleWorkCase)1014 => en ? "Need re-checking" : "Cần đối chiếu lại",
        _ => WorkflowListText.Caption((WorkflowListCase)(int)value, en)
    };
}
