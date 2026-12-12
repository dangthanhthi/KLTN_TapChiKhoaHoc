namespace QL_TapChi_WinForms.UI.Forms;

internal static class MailOperationsCopy
{
    private const string MissingDossierReason = "Thư cũ chưa có ràng buộc nguồn; không suy hồ sơ từ tiêu đề/địa chỉ. Chỉ đối soát theo mã nguồn chính thức phù hợp.";

    internal static bool IsMissingDossierReason(string? reason) => reason == MissingDossierReason;

    internal static string Kind(string kind, bool isEn) => kind switch
    {
        "KiemTraGuiThu" => isEn ? "Test email" : "Thư thử gửi",
        "KetQuaRutBai" or "WithdrawalDossier" => isEn ? "Withdrawal decision" : "Kết quả yêu cầu rút bài",
        "ConcernResolution" or "ConcernResolutionVersion" => isEn ? "Concern resolution" : "Kết quả xử lý phản ánh",
        "PublicationAmendment" or "PublicationAmendmentVersion" => isEn ? "Post-publication notice" : "Thông báo sau xuất bản",
        "GiaHanPhanBien" => isEn ? "Review deadline extension" : "Gia hạn phản biện",
        "NhacPhanBien" or "NhacHanPhanBien" => isEn ? "Review deadline reminder" : "Nhắc hạn phản biện",
        "MoiPhanBien" or "LoiMoiPhanBien" => isEn ? "Review invitation" : "Lời mời phản biện",
        "MoiPhanBienBoSung" => isEn ? "Additional review invitation" : "Lời mời phản biện bổ sung",
        "MoiTaiPhanBien" => isEn ? "Re-review invitation" : "Lời mời đánh giá lại bản sửa",
        "HuyPhanBienBoSung" => isEn ? "Additional review cancelled" : "Hủy phản biện bổ sung",
        "ThayPhanBien" => isEn ? "Reviewer replacement" : "Thay người phản biện",
        "TuChoiPhanBien" => isEn ? "Review invitation declined" : "Từ chối lời mời phản biện",
        "HangDoiCanKiet" => isEn ? "No reserve reviewers available" : "Hết người phản biện dự phòng",
        "TiepNhanBanThao" => isEn ? "Submission received" : "Đã tiếp nhận bản thảo",
        "TuChoiSoDuyet" => isEn ? "Submission rejected after screening" : "Từ chối bài sau sơ duyệt",
        "YeuCauBoSung" => isEn ? "Additional information requested" : "Yêu cầu bổ sung",
        "QuyetDinhBienTap" => isEn ? "Editorial decision" : "Quyết định biên tập",
        "ThongBaoPhatHanh" => isEn ? "Publication notice" : "Thông báo phát hành",
        "YeuCauRutBai" => isEn ? "Withdrawal request" : "Yêu cầu rút bài",
        "DuyetBanBong" => isEn ? "Proof approval" : "Duyệt bản in thử",
        "PhanHoiBanBong" => isEn ? "Proof feedback" : "Phản hồi bản in thử",
        "LienHeToaSoan" => isEn ? "Contact request" : "Yêu cầu liên hệ",
        "PhanHoiLienHe" => isEn ? "Reply to contact request" : "Phản hồi yêu cầu liên hệ",
        _ => kind
    };

    internal static string BlockReason(string reason, bool isEn) => reason switch
    {
        MissingDossierReason => isEn
            ? "Select a dossier under Handle email before requesting a resend."
            : "Chọn hồ sơ ở mục Xử lý thư trước khi yêu cầu gửi lại.",
        "Nguồn/người nhận/nội dung đã đổi hoặc bị thay thế; không đưa gửi lại." => isEn
            ? "The dossier, recipient or email content has changed. Resending is not available."
            : "Hồ sơ, người nhận hoặc nội dung thư đã thay đổi. Chưa thể yêu cầu gửi lại.",
        "Chưa biết máy chủ thư đã nhận hay chưa; cần bằng chứng vận hành trước khi đối soát." => isEn
            ? "The sending result is uncertain. Check the evidence before confirming it."
            : "Chưa rõ kết quả gửi. Kiểm tra bằng chứng gửi thư trước khi xác nhận.",
        _ => reason
    };

    internal static string Action(string action, bool isEn) => action switch
    {
        "Bind" => isEn ? "Link dossier" : "Liên kết hồ sơ",
        "Retry" => isEn ? "Request resend" : "Yêu cầu gửi lại",
        "Cancel" => isEn ? "Cancel sending" : "Hủy lượt gửi",
        "MarkSent" => isEn ? "Confirm sent" : "Xác nhận đã gửi",
        "MarkNotSent" => isEn ? "Confirm not sent" : "Xác nhận chưa gửi",
        "Delivery" => isEn ? "Send email" : "Gửi thư",
        "Fail" => isEn ? "Sending failed" : "Gửi thất bại",
        _ => action
    };

    internal static string State(string state, bool isEn) => state switch
    {
        "Pending" => isEn ? "Waiting to send" : "Chờ gửi",
        "Failed" => isEn ? "Sending failed" : "Gửi thất bại",
        "Processing" => isEn ? "Sending" : "Đang gửi",
        "DeliveryUncertain" => isEn ? "Result uncertain" : "Chưa rõ kết quả gửi",
        "Sent" => isEn ? "Accepted by mail server" : "Máy chủ đã nhận thư",
        "SentConfirmed" => isEn ? "Sending confirmed" : "Đã xác nhận gửi",
        "SentSimulated" => isEn ? "Simulated sending" : "Đã mô phỏng gửi",
        "LegacyReview" => isEn ? "Needs checking" : "Cần kiểm tra",
        "BlockedSource" => isEn ? "Dossier needs checking" : "Cần kiểm tra hồ sơ",
        "Cancelled" => isEn ? "Sending cancelled" : "Đã hủy lượt gửi",
        _ => state
    };
}
