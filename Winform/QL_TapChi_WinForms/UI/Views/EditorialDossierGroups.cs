namespace QL_TapChi_WinForms.UI.Views;

// These keys belong to the local work-type list filter. Dossiers retain their
// RequestTypeKey, identity, permissions and destination workflow.
internal static class EditorialDossierGroups
{
    internal static string Key(string requestType) => requestType switch
    {
        "InitialReviewDecision" or "Decision" or "group:review" => "Decision",
        "Screening" or "group:screening" => "Screening",
        "PublishApproval" or "group:publication" => "PublishApproval",
        "IssueRelease" => "IssueRelease",
        "RevisionDecision" => "RevisionDecision",
        "RereviewRoster" => "RereviewRoster",
        "SupplementalReview" => "SupplementalReview",
        "WithdrawalDossier" or "group:withdrawal" => "WithdrawalDossier",
        "ConcernIntake" or "group:concern" => "ConcernIntake",
        "ConcernResolution" => "ConcernResolution",
        "PublicationAmendment" or "group:amendment" => "PublicationAmendment",
        "Dispute" or "InitialReviewDispute" => "Dispute",
        _ => requestType
    };

    internal static readonly string[] Order =
    [
        "Screening",
        "Decision",
        "RevisionDecision",
        "RereviewRoster",
        "SupplementalReview",
        "WithdrawalDossier",
        "Dispute",
        "PublishApproval",
        "IssueRelease",
        "ConcernIntake",
        "ConcernResolution",
        "PublicationAmendment"
    ];

    internal static string Caption(string key, bool en) => Key(key) switch
    {
        "Screening" => en ? "Approve initial screening" : "Phê duyệt sơ duyệt",
        "Decision" => en ? "Decide after peer review" : "Quyết định sau phản biện",
        "RevisionDecision" => en ? "Approve the revised article" : "Phê duyệt bản sửa đổi",
        "RereviewRoster" => en ? "Approve reviewers for re-review" : "Duyệt người phản biện lại",
        "SupplementalReview" => en ? "Approve additional reviewers" : "Duyệt thêm người phản biện",
        "WithdrawalDossier" => en ? "Approve a withdrawal request" : "Duyệt yêu cầu rút bài",
        "ConcernIntake" => en ? "Concern assessment" : "Thẩm tra phản ánh",
        "ConcernResolution" => en ? "Concern resolution" : "Xử lý phản ánh",
        "PublicationAmendment" => en ? "Correction / retraction" : "Đính chính / thu hồi",
        "Dispute" => en ? "Review dispute" : "Phản biện bất đồng",
        "PublishApproval" => en ? "Proof approval" : "Duyệt bản in thử",
        "IssueRelease" => en ? "Issue release" : "Hồ sơ phát hành số",
        _ => key
    };

    internal static string? Normalize(string? selection) =>
        string.IsNullOrEmpty(selection) ? null : Key(selection);

    internal static bool Matches(string requestType, string? selection) =>
        string.IsNullOrEmpty(selection) || Key(requestType) == Normalize(selection);
}
