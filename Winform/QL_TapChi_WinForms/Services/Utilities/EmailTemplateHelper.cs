using System;
using System.Collections.Generic;
using System.Text;
using QL_TapChi_WinForms.Models;

namespace QL_TapChi_WinForms.Services.Utilities
{
    /// <summary>
    /// Tạo mẫu thư cho quy trình biên tập.
    /// Tuân thủ quy chuẩn COPE (Committee on Publication Ethics), Elsevier Editorial Manager và OJS 3.4.
    /// Tuyệt đối không dùng ký hiệu emoji AI; sử dụng ngôn phong học thuật trang trọng, chuẩn mực.
    /// </summary>
    public static class EmailTemplateHelper
    {
        public const string JournalNameVi = "Tạp chí Khoa học và Công nghệ - Trường Đại học Công Thương Thành phố Hồ Chí Minh";
        public const string JournalNameEn = "Journal of Science and Technology - HUIT";
        public const string JournalAcronym = "JST-HUIT";
        public const string JournalIssn = "ISSN: 2815-5947";
        public const string JournalEmail = "tapchikhoahoc@huit.edu.vn";
        public const string JournalWebsite = "https://jst.huit.edu.vn";
        public const string JournalAddress = "140 Lê Trọng Tấn, Phường Tây Thạnh, Quận Tân Phú, Thành phố Hồ Chí Minh";

        public enum EmailType
        {
            ReviewerInvitation,
            ReviewerReminder,
            RevisionRequest,
            RejectionNotice,
            GalleyProof,
            FormalAcceptance
        }

        public class EmailMessage
        {
            public EmailType Type { get; set; }
            public string Subject { get; set; } = string.Empty;
            public string BodyText { get; set; } = string.Empty;
            public string BodyHtml { get; set; } = string.Empty;
            public string RecipientName { get; set; } = string.Empty;
            public string RecipientEmail { get; set; } = string.Empty;
            public DateTime GeneratedAt { get; set; } = DateTime.Now;
        }

        /// <summary>
        /// Tạo chữ ký tòa soạn chuẩn Doanh nghiệp / Quốc tế (Text thuần)
        /// </summary>
        public static string GetOfficialSignatureText(string? editorName = null)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Trân trọng,");
            sb.AppendLine(string.IsNullOrWhiteSpace(editorName) ? "BAN BIÊN TẬP" : editorName.Trim());
            sb.AppendLine(JournalNameVi);
            sb.AppendLine($"{JournalNameEn} ({JournalIssn})");
            sb.AppendLine($"Địa chỉ: {JournalAddress}");
            sb.AppendLine($"Email: {JournalEmail} | Website: {JournalWebsite}");
            sb.AppendLine("----------------------------------------------------------------------");
            sb.AppendLine("Thư này được gửi tự động từ Hệ thống Quản lý Xuất bản Trực tuyến JST HUIT.");
            return sb.ToString();
        }

        /// <summary>
        /// Tạo chữ ký tòa soạn chuẩn Doanh nghiệp (HTML)
        /// </summary>
        public static string GetOfficialSignatureHtml(string? editorName = null)
        {
            string ed = string.IsNullOrWhiteSpace(editorName) ? "BAN BIÊN TẬP" : editorName.Trim();
            return $@"
<div style=""margin-top: 24px; padding-top: 16px; border-top: 2px solid #005696; font-size: 13px; color: #334155; line-height: 1.6;"">
  <p style=""margin: 0 0 4px 0; font-weight: bold; color: #0a325c;"">Trân trọng,</p>
  <p style=""margin: 0 0 6px 0; font-weight: bold; font-size: 14px; color: #005696;"">{ed}</p>
  <p style=""margin: 0; font-weight: bold;"">{JournalNameVi}</p>
  <p style=""margin: 0; color: #64748b;"">{JournalNameEn} ({JournalIssn})</p>
  <p style=""margin: 4px 0 0 0; color: #64748b;"">Địa chỉ: {JournalAddress}</p>
  <p style=""margin: 2px 0 0 0; color: #64748b;"">Email: <a href=""mailto:{JournalEmail}"" style=""color: #005696; text-decoration: none;"">{JournalEmail}</a> | Website: <a href=""{JournalWebsite}"" target=""_blank"" style=""color: #005696; text-decoration: none;"">{JournalWebsite}</a></p>
  <p style=""margin: 12px 0 0 0; font-size: 11px; color: #94a3b8; font-style: italic;"">Thư này được gửi tự động từ Hệ thống Quản trị Xuất bản Tạp chí Khoa học &amp; Công nghệ HUIT.</p>
</div>";
        }

        /// <summary>
        /// 1. MẪU THƯ MỜI PHẢN BIỆN (Reviewer Invitation)
        /// Kèm điều khoản bảo mật COPE, khai báo xung đột lợi ích (COI) và liên kết phản hồi 1-click.
        /// </summary>
        public static EmailMessage BuildReviewerInvitation(
            BaiBao article,
            string reviewerName,
            string reviewerEmail,
            DateTime responseDeadline,
            DateTime reviewDeadline,
            string? editorName = null,
            string? portalBaseUrl = null)
        {
            portalBaseUrl ??= JournalWebsite;
            string code = $"JST-{article.MaBaiBao:D4}";
            string subject = $"[{JournalAcronym} - {code}] Thư mời phản biện bài: \"{article.TieuDe}\"";

            string acceptUrl = $"{portalBaseUrl}/review/respond?action=accept&code={code}&email={Uri.EscapeDataString(reviewerEmail)}";
            string declineUrl = $"{portalBaseUrl}/review/respond?action=decline&code={code}&email={Uri.EscapeDataString(reviewerEmail)}";

            var sbText = new StringBuilder();
            sbText.AppendLine($"Kính gửi Quý Chuyên gia: {reviewerName},");
            sbText.AppendLine();
            sbText.AppendLine($"Ban biên tập {JournalNameVi} trân trọng kính mời Quý Chuyên gia tham gia phản biện bài sau:");
            sbText.AppendLine();
            sbText.AppendLine($"• Mã bản thảo: {code}");
            sbText.AppendLine($"• Tựa đề bài báo: {article.TieuDe}");
            sbText.AppendLine($"• Chuyên ngành: {article.TenChuyenNganh ?? "Khoa học & Công nghệ"}");
            sbText.AppendLine($"• Thời hạn phản hồi nhận lời: {responseDeadline:dd/MM/yyyy} (7 ngày)");
            sbText.AppendLine($"• Thời hạn hoàn tất phiếu đánh giá (nếu nhận lời): {reviewDeadline:dd/MM/yyyy} (21 ngày)");
            sbText.AppendLine();
            sbText.AppendLine("TÓM TẮT BẢN THẢO (ABSTRACT):");
            sbText.AppendLine(string.IsNullOrWhiteSpace(article.TomTat) ? "(Tóm tắt đính kèm trong hồ sơ thẩm định trực tuyến)" : article.TomTat.Trim());
            sbText.AppendLine();
            sbText.AppendLine("TRẢ LỜI LỜI MỜI PHẢN BIỆN:");
            sbText.AppendLine($"[CHẤP NHẬN PHẢN BIỆN]: {acceptUrl}");
            sbText.AppendLine($"[TỪ CHỐI PHẢN BIỆN]:   {declineUrl}");
            sbText.AppendLine();
            sbText.AppendLine("CAM KẾT BẢO MẬT VÀ KHÔNG XUNG ĐỘT LỢI ÍCH (COPE ETHICS):");
            sbText.AppendLine("Bằng việc chấp nhận thẩm định, Quý Chuyên gia xác nhận:");
            sbText.AppendLine("1. Không có xung đột lợi ích tài chính, cá nhân hoặc học thuật gần đây (trong vòng 03 năm) với nhóm tác giả.");
            sbText.AppendLine("2. Giữ bảo mật tuyệt đối toàn bộ nội dung, dữ liệu nghiên cứu của bản thảo theo quy chuẩn phản biện kín hai chiều (Double-blind Peer Review).");
            sbText.AppendLine();
            sbText.Append(GetOfficialSignatureText(editorName));

            string bodyHtml = $@"
<div style=""font-family: 'Segoe UI', Arial, sans-serif; max-width: 680px; margin: 0 auto; color: #1e293b; line-height: 1.6;"">
  <div style=""background-color: #005696; padding: 18px 24px; color: #ffffff; border-radius: 6px 6px 0 0;"">
    <h2 style=""margin: 0; font-size: 18px; font-weight: bold;"">{JournalNameVi}</h2>
    <p style=""margin: 4px 0 0 0; font-size: 12px; opacity: 0.9;"">{JournalNameEn} · {JournalIssn}</p>
  </div>
  <div style=""background-color: #ffffff; padding: 24px; border: 1px solid #e2e8f0; border-top: none; border-radius: 0 0 6px 6px;"">
    <p style=""font-size: 15px;"">Kính gửi Quý Chuyên gia: <strong>{reviewerName}</strong>,</p>
    <p>Ban biên tập trân trọng kính mời Quý Chuyên gia tham gia phản biện học thuật cho bản thảo sau:</p>
    
    <div style=""background-color: #f8fafc; border-left: 4px solid #005696; padding: 14px 18px; margin: 16px 0; border-radius: 0 4px 4px 0;"">
      <p style=""margin: 0 0 6px 0; font-size: 13px; color: #64748b;"">MÃ BẢN THẢO: <strong style=""color: #005696;"">{code}</strong></p>
      <p style=""margin: 0 0 8px 0; font-size: 15px; font-weight: bold; color: #0a325c;"">{article.TieuDe}</p>
      <p style=""margin: 0; font-size: 13px; color: #475569;"">Chuyên ngành: <strong>{article.TenChuyenNganh ?? "Khoa học &amp; Công nghệ"}</strong></p>
      <p style=""margin: 4px 0 0 0; font-size: 13px; color: #b45309;"">Hạn phản hồi lời mời: <strong>{responseDeadline:dd/MM/yyyy}</strong> · Hạn nộp kết quả: <strong>{reviewDeadline:dd/MM/yyyy}</strong></p>
    </div>

    <h4 style=""margin: 18px 0 8px 0; color: #334155; font-size: 14px; text-transform: uppercase;"">Tóm tắt bản thảo:</h4>
    <div style=""font-size: 13px; color: #475569; background: #fafafa; padding: 12px 14px; border: 1px dashed #cbd5e1; border-radius: 4px;"">
      {System.Net.WebUtility.HtmlEncode(article.TomTat ?? "(Tóm tắt bản thảo đính kèm trong hồ sơ phản biện)").Replace("\n", "<br/>")}
    </div>

    <div style=""margin: 24px 0; text-align: center;"">
      <a href=""{acceptUrl}"" style=""display: inline-block; background-color: #005696; color: #ffffff; padding: 10px 22px; font-weight: bold; text-decoration: none; border-radius: 4px; margin-right: 12px; font-size: 14px;"">ĐỒNG Ý PHẢN BIỆN</a>
      <a href=""{declineUrl}"" style=""display: inline-block; background-color: #64748b; color: #ffffff; padding: 10px 22px; font-weight: bold; text-decoration: none; border-radius: 4px; font-size: 14px;"">TỪ CHỐI LỜI MỜI</a>
    </div>

    <div style=""background-color: #fffbeb; border: 1px solid #fef3c7; padding: 12px 16px; border-radius: 4px; font-size: 12px; color: #92400e; margin: 16px 0;"">
      <strong>Quy chuẩn đạo đức công bố (COPE):</strong> Bằng việc nhận lời, Quý Chuyên gia cam kết không có xung đột lợi ích đối với nhóm tác giả và bảo mật hoàn toàn nội dung phản biện theo quy định bình duyệt kín.
    </div>

    {GetOfficialSignatureHtml(editorName)}
  </div>
</div>";

            return new EmailMessage
            {
                Type = EmailType.ReviewerInvitation,
                Subject = subject,
                BodyText = sbText.ToString(),
                BodyHtml = bodyHtml,
                RecipientName = reviewerName,
                RecipientEmail = reviewerEmail
            };
        }

        /// <summary>
        /// 2. MẪU THƯ ĐÔN ĐỐC / NHẮC HẠN PHẢN BIỆN (Reviewer Reminder)
        /// Phân loại: Nhắc trước hạn (Gentle Reminder) hoặc Nhắc quá hạn (Overdue Alert).
        /// </summary>
        public static EmailMessage BuildReviewerReminder(
            PhanCongPhanBien assignment,
            int daysRemainingOrOverdue,
            bool isOverdue,
            string? editorName = null,
            string? portalBaseUrl = null)
        {
            portalBaseUrl ??= JournalWebsite;
            string code = $"JST-{assignment.MaBaiBao:D4}";
            string reviewerName = assignment.TenPhanBien ?? "Quý Chuyên gia";
            string reviewerEmail = assignment.EmailPhanBien ?? "";

            string timingStr = isOverdue
                ? $"đã quá hạn {daysRemainingOrOverdue} ngày (Hạn chót: {assignment.HanHoanThanh:dd/MM/yyyy})"
                : $"sẽ đến hạn trong {daysRemainingOrOverdue} ngày tới (Hạn chót: {assignment.HanHoanThanh:dd/MM/yyyy})";

            string subject = isOverdue
                ? $"[{JournalAcronym} - {code}] [QUÁ HẠN] Đôn đốc hoàn thành phiếu đánh giá phản biện"
                : $"[{JournalAcronym} - {code}] [NHẮC HẠN] Thông báo hạn nộp phiếu đánh giá phản biện";

            string loginUrl = $"{portalBaseUrl}/reviewer/login";

            var sbText = new StringBuilder();
            sbText.AppendLine($"Kính gửi Quý Chuyên gia: {reviewerName},");
            sbText.AppendLine();
            sbText.AppendLine($"Ban biên tập {JournalNameVi} xin gửi lời chào trân trọng.");
            sbText.AppendLine($"Hệ thống kính báo phân công thẩm định bản thảo [{code}] (\"{assignment.TieuDeBaiBao}\") {timingStr}.");
            sbText.AppendLine();
            sbText.AppendLine("Phiếu đánh giá của chuyên gia giúp tòa soạn xử lý bài đúng tiến độ.");
            sbText.AppendLine();
            sbText.AppendLine($"Kính đề nghị Quý Chuyên gia dành thời gian đăng nhập Cổng thông tin tại: {loginUrl} để hoàn tất gửi phiếu đánh giá trực tuyến (phiếu nhận xét phản biện).");
            sbText.AppendLine();
            sbText.AppendLine("Trong trường hợp Quý Chuyên gia gặp khó khăn đột xuất và cần gia hạn thêm thời gian, xin vui lòng phản hồi email này để Ban biên tập kịp thời hỗ trợ.");
            sbText.AppendLine();
            sbText.Append(GetOfficialSignatureText(editorName));

            string badgeBg = isOverdue ? "#fee2e2" : "#fef3c7";
            string badgeColor = isOverdue ? "#b91c1c" : "#92400e";
            string badgeText = isOverdue ? $"QUÁ HẠN {daysRemainingOrOverdue} NGÀY" : $"CÒN {daysRemainingOrOverdue} NGÀY";

            string bodyHtml = $@"
<div style=""font-family: 'Segoe UI', Arial, sans-serif; max-width: 680px; margin: 0 auto; color: #1e293b; line-height: 1.6;"">
  <div style=""background-color: #005696; padding: 18px 24px; color: #ffffff; border-radius: 6px 6px 0 0;"">
    <h2 style=""margin: 0; font-size: 18px; font-weight: bold;"">{JournalNameVi}</h2>
    <p style=""margin: 4px 0 0 0; font-size: 12px; opacity: 0.9;"">{JournalNameEn} · {JournalIssn}</p>
  </div>
  <div style=""background-color: #ffffff; padding: 24px; border: 1px solid #e2e8f0; border-top: none; border-radius: 0 0 6px 6px;"">
    <div style=""display: inline-block; background: {badgeBg}; color: {badgeColor}; font-weight: bold; font-size: 12px; padding: 4px 10px; border-radius: 4px; margin-bottom: 12px;"">
      {badgeText}
    </div>
    <p style=""font-size: 15px;"">Kính gửi Quý Chuyên gia: <strong>{reviewerName}</strong>,</p>
    <p>Ban biên tập kính báo phân công thẩm định bản thảo <strong>[{code}]</strong> <em>""{assignment.TieuDeBaiBao}""</em> {timingStr}.</p>
    <p>Phiếu đánh giá của chuyên gia giúp tòa soạn đánh giá chất lượng và xử lý bài đúng tiến độ.</p>

    <div style=""text-align: center; margin: 24px 0;"">
      <a href=""{loginUrl}"" style=""background-color: #005696; color: #ffffff; padding: 10px 24px; font-weight: bold; text-decoration: none; border-radius: 4px; display: inline-block; font-size: 14px;"">ĐĂNG NHẬP NỘP PHIẾU BM-04</a>
    </div>

    <p style=""font-size: 13px; color: #64748b;"">Nếu Quý Chuyên gia cần gia hạn thêm thời gian hoặc gặp vướng mắc kỹ thuật, xin vui lòng phản hồi trực tiếp thư này.</p>
    {GetOfficialSignatureHtml(editorName)}
  </div>
</div>";

            return new EmailMessage
            {
                Type = EmailType.ReviewerReminder,
                Subject = subject,
                BodyText = sbText.ToString(),
                BodyHtml = bodyHtml,
                RecipientName = reviewerName,
                RecipientEmail = reviewerEmail
            };
        }

        /// <summary>
        /// 3. MẪU THƯ YÊU CẦU CHỈNH SỬA BẢN THẢO (Revision Request)
        /// Phân loại: Minor Revision / Major Revision / Formatting kèm tổng hợp ý kiến phản biện ẩn danh.
        /// </summary>
        public static EmailMessage BuildRevisionRequest(
            BaiBao article,
            string revisionType,
            DateTime deadline,
            string instructions,
            string? reviewerCommentsSummary = null,
            string? editorName = null,
            string? portalBaseUrl = null)
        {
            portalBaseUrl ??= JournalWebsite;
            string code = $"JST-{article.MaBaiBao:D4}";
            string authorName = article.TenTacGia ?? "Quý Tác giả";
            string authorEmail = article.EmailTacGia ?? "";

            string subject = $"[{JournalAcronym} - {code}] Thông báo kết quả phản biện & Yêu cầu chỉnh sửa bản thảo ({revisionType})";
            string submitUrl = $"{portalBaseUrl}/author/submit-revision?id={article.MaBaiBao}";

            var sbText = new StringBuilder();
            sbText.AppendLine($"Kính gửi Quý Tác giả: {authorName},");
            sbText.AppendLine();
            sbText.AppendLine($"Ban biên tập {JournalNameVi} xin thông báo kết quả phản biện bài [{code}]: \"{article.TieuDe}\".");
            sbText.AppendLine();
            sbText.AppendLine($"QUYẾT ĐỊNH CỦA BAN BIÊN TẬP: {revisionType.ToUpperInvariant()}");
            sbText.AppendLine($"THỜI HẠN NỘP LẠI BẢN SỬA ĐỔI: {deadline:dd/MM/yyyy}");
            sbText.AppendLine();
            sbText.AppendLine("HƯỚNG DẪN CỤ THỂ DÀNH CHO TÁC GIẢ:");
            sbText.AppendLine(instructions.Trim());
            sbText.AppendLine();
            if (!string.IsNullOrWhiteSpace(reviewerCommentsSummary))
            {
                sbText.AppendLine("TỔNG HỢP Ý KIẾN HỘI ĐỒNG PHẢN BIỆN (ẨN DANH):");
                sbText.AppendLine(reviewerCommentsSummary.Trim());
                sbText.AppendLine();
            }
            sbText.AppendLine("YÊU CẦU HỒ SƠ NỘP LẠI:");
            sbText.AppendLine("1. File bản thảo chỉnh sửa hoàn chỉnh (đánh dấu nổi bật/Highlight các vị trí sửa).");
            sbText.AppendLine("2. Bản giải trình từng ý kiến phản biện.");
            sbText.AppendLine($"Nộp hồ sơ trực tuyến tại: {submitUrl}");
            sbText.AppendLine();
            sbText.Append(GetOfficialSignatureText(editorName));

            string bodyHtml = $@"
<div style=""font-family: 'Segoe UI', Arial, sans-serif; max-width: 680px; margin: 0 auto; color: #1e293b; line-height: 1.6;"">
  <div style=""background-color: #005696; padding: 18px 24px; color: #ffffff; border-radius: 6px 6px 0 0;"">
    <h2 style=""margin: 0; font-size: 18px; font-weight: bold;"">{JournalNameVi}</h2>
    <p style=""margin: 4px 0 0 0; font-size: 12px; opacity: 0.9;"">{JournalNameEn} · {JournalIssn}</p>
  </div>
  <div style=""background-color: #ffffff; padding: 24px; border: 1px solid #e2e8f0; border-top: none; border-radius: 0 0 6px 6px;"">
    <p style=""font-size: 15px;"">Kính gửi Quý Tác giả: <strong>{authorName}</strong>,</p>
    <p>Ban biên tập xin thông báo kết quả phản biện bài <strong>[{code}]</strong> <em>""{article.TieuDe}""</em>.</p>
    
    <div style=""background-color: #eff6ff; border-left: 4px solid #2563eb; padding: 14px 18px; margin: 16px 0; border-radius: 0 4px 4px 0;"">
      <p style=""margin: 0; font-size: 14px; color: #1e3a8a;"">Quyết định biên tập: <strong>{revisionType}</strong></p>
      <p style=""margin: 4px 0 0 0; font-size: 13px; color: #b45309;"">Thời hạn hoàn tất nộp bản sửa đổi: <strong>{deadline:dd/MM/yyyy}</strong></p>
    </div>

    <h4 style=""margin: 18px 0 6px 0; color: #334155; font-size: 14px;"">YÊU CẦU CHỈNH SỬA TỪ BAN BIÊN TẬP:</h4>
    <div style=""font-size: 13px; color: #334155; background: #f8fafc; padding: 12px 14px; border: 1px solid #cbd5e1; border-radius: 4px; white-space: pre-line;"">
{System.Net.WebUtility.HtmlEncode(instructions.Trim())}
    </div>

    {(!string.IsNullOrWhiteSpace(reviewerCommentsSummary) ? $@"
    <h4 style=""margin: 18px 0 6px 0; color: #334155; font-size: 14px;"">Ý KIẾN ĐÁNH GIÁ CỦA HỘI ĐỒNG PHẢN BIỆN:</h4>
    <div style=""font-size: 13px; color: #334155; background: #fffbeb; padding: 12px 14px; border: 1px solid #fef3c7; border-radius: 4px; white-space: pre-line;"">
{System.Net.WebUtility.HtmlEncode(reviewerCommentsSummary.Trim())}
    </div>" : "")}

    <div style=""text-align: center; margin: 24px 0;"">
      <a href=""{submitUrl}"" style=""background-color: #005696; color: #ffffff; padding: 10px 24px; font-weight: bold; text-decoration: none; border-radius: 4px; display: inline-block; font-size: 14px;"">NỘP BẢN THẢO SỬA ĐỔI &amp; GIẢI TRÌNH BM-03</a>
    </div>

    {GetOfficialSignatureHtml(editorName)}
  </div>
</div>";

            return new EmailMessage
            {
                Type = EmailType.RevisionRequest,
                Subject = subject,
                BodyText = sbText.ToString(),
                BodyHtml = bodyHtml,
                RecipientName = authorName,
                RecipientEmail = authorEmail
            };
        }

        /// <summary>
        /// 4. MẪU THƯ TỪ CHỐI BẢN THẢO (Desk Reject / Post-Review Rejection)
        /// Ngôn phong học thuật lịch thiệp, tôn trọng tác giả và bảo vệ uy tín tạp chí.
        /// </summary>
        public static EmailMessage BuildRejectionNotice(
            BaiBao article,
            string reasonTitle,
            string detailedExplanation,
            string? editorName = null)
        {
            string code = $"JST-{article.MaBaiBao:D4}";
            string authorName = article.TenTacGia ?? "Quý Tác giả";
            string authorEmail = article.EmailTacGia ?? "";

            string subject = $"[{JournalAcronym} - {code}] Quyết định biên tập đối với bản thảo: \"{article.TieuDe}\"";

            var sbText = new StringBuilder();
            sbText.AppendLine($"Kính gửi Quý Tác giả: {authorName},");
            sbText.AppendLine();
            sbText.AppendLine($"Ban biên tập {JournalNameVi} trân trọng cảm ơn Quý Tác giả đã tin tưởng gửi bản thảo [{code}]: \"{article.TieuDe}\" để xem xét công bố.");
            sbText.AppendLine();
            sbText.AppendLine($"Sau quá trình xem xét đánh giá kỹ lưỡng, Ban biên tập rất tiếc phải thông báo không thể tiếp nhận xuất bản bản thảo này.");
            sbText.AppendLine();
            sbText.AppendLine($"Lý do chính: {reasonTitle}");
            sbText.AppendLine();
            sbText.AppendLine("Ý kiến phản hồi cụ thể từ Ban biên tập:");
            sbText.AppendLine(detailedExplanation.Trim());
            sbText.AppendLine();
            sbText.AppendLine("Quyết định này dựa trên phạm vi và tiêu chí của tạp chí, không phủ nhận giá trị chung của nghiên cứu.");
            sbText.AppendLine("Tác giả có thể gửi bài đến tạp chí phù hợp hơn. Ban biên tập mong tiếp tục nhận được các bài nghiên cứu khác của tác giả.");
            sbText.AppendLine();
            sbText.Append(GetOfficialSignatureText(editorName));

            string bodyHtml = $@"
<div style=""font-family: 'Segoe UI', Arial, sans-serif; max-width: 680px; margin: 0 auto; color: #1e293b; line-height: 1.6;"">
  <div style=""background-color: #005696; padding: 18px 24px; color: #ffffff; border-radius: 6px 6px 0 0;"">
    <h2 style=""margin: 0; font-size: 18px; font-weight: bold;"">{JournalNameVi}</h2>
    <p style=""margin: 4px 0 0 0; font-size: 12px; opacity: 0.9;"">{JournalNameEn} · {JournalIssn}</p>
  </div>
  <div style=""background-color: #ffffff; padding: 24px; border: 1px solid #e2e8f0; border-top: none; border-radius: 0 0 6px 6px;"">
    <p style=""font-size: 15px;"">Kính gửi Quý Tác giả: <strong>{authorName}</strong>,</p>
    <p>Ban biên tập trân trọng cảm ơn Quý Tác giả đã gửi bản thảo <strong>[{code}]</strong> <em>""{article.TieuDe}""</em> đến Tạp chí.</p>
    <p>Sau khi rà soát và đánh giá học thuật, Ban biên tập rất tiếc phải thông báo hiện chưa thể tiếp nhận xuất bản bản thảo này.</p>
    
    <div style=""background-color: #fef2f2; border-left: 4px solid #ef4444; padding: 14px 18px; margin: 16px 0; border-radius: 0 4px 4px 0;"">
      <p style=""margin: 0 0 4px 0; font-size: 13px; color: #991b1b; font-weight: bold;"">LÝ DO BIÊN TẬP: {reasonTitle}</p>
      <div style=""font-size: 13px; color: #450a0a; margin-top: 6px; white-space: pre-line;"">
{System.Net.WebUtility.HtmlEncode(detailedExplanation.Trim())}
      </div>
    </div>

    <p style=""font-size: 13px; color: #475569;"">Ban biên tập trân trọng cảm ơn sự quan tâm của Quý Tác giả và hy vọng sẽ được tiếp nhận những công trình nghiên cứu mới của Quý Tác giả trong tương lai.</p>
    {GetOfficialSignatureHtml(editorName)}
  </div>
</div>";

            return new EmailMessage
            {
                Type = EmailType.RejectionNotice,
                Subject = subject,
                BodyText = sbText.ToString(),
                BodyHtml = bodyHtml,
                RecipientName = authorName,
                RecipientEmail = authorEmail
            };
        }

        /// <summary>
        /// 5. MẪU THƯ GỬI BẢN IN THỬ (Galley Proof Notification)
        /// Quy định thời hạn duyệt 72 giờ và các nguyên tắc đính chính lỗi chế bản.
        /// </summary>
        public static EmailMessage BuildGalleyProofNotice(
            BaiBao article,
            DateTime deadline,
            string proofFileName,
            string? editorName = null,
            string? portalBaseUrl = null)
        {
            portalBaseUrl ??= JournalWebsite;
            string code = $"JST-{article.MaBaiBao:D4}";
            string authorName = article.TenTacGia ?? "Quý Tác giả";
            string authorEmail = article.EmailTacGia ?? "";

            string subject = $"[{JournalAcronym} - {code}] Kiểm tra & Duyệt bản in thử - Hạn chót 72 giờ";
            string proofUrl = $"{portalBaseUrl}/author/proofs/{article.MaBaiBao}";

            var sbText = new StringBuilder();
            sbText.AppendLine($"Kính gửi Quý Tác giả: {authorName},");
            sbText.AppendLine();
            sbText.AppendLine($"Ban biên tập {JournalNameVi} xin gửi kèm bản in thử của bài báo [{code}]: \"{article.TieuDe}\".");
            sbText.AppendLine();
            sbText.AppendLine($"File bản in thử: {proofFileName}");
            sbText.AppendLine($"THỜI HẠN PHẢN HỒI XÁC NHẬN: {deadline:dd/MM/yyyy HH:mm} (Trong vòng 72 giờ)");
            sbText.AppendLine();
            sbText.AppendLine("CÁC HẠNG MỤC CẦN KIỂM TRA KỸ LƯỠNG:");
            sbText.AppendLine("1. Danh sách tác giả, thứ tự, học hàm học vị, đơn vị công tác và email liên hệ.");
            sbText.AppendLine("2. Bố cục dàn trang, hình vẽ, đồ thị, công thức toán học và bảng biểu số liệu.");
            sbText.AppendLine("3. Các lỗi chính tả, lỗi từ ngữ phát sinh trong quá trình chế bản.");
            sbText.AppendLine();
            sbText.AppendLine("LƯU Ý QUAN TRỌNG: Giai đoạn này chỉ cho phép sửa lỗi chế bản và chính tả nhỏ, TUYỆT ĐỐI không thay đổi nội dung nghiên cứu, số liệu hoặc thêm bớt tác giả.");
            sbText.AppendLine($"Phản hồi duyệt in thử trực tuyến tại: {proofUrl}");
            sbText.AppendLine();
            sbText.Append(GetOfficialSignatureText(editorName));

            string bodyHtml = $@"
<div style=""font-family: 'Segoe UI', Arial, sans-serif; max-width: 680px; margin: 0 auto; color: #1e293b; line-height: 1.6;"">
  <div style=""background-color: #005696; padding: 18px 24px; color: #ffffff; border-radius: 6px 6px 0 0;"">
    <h2 style=""margin: 0; font-size: 18px; font-weight: bold;"">{JournalNameVi}</h2>
    <p style=""margin: 4px 0 0 0; font-size: 12px; opacity: 0.9;"">{JournalNameEn} · {JournalIssn}</p>
  </div>
  <div style=""background-color: #ffffff; padding: 24px; border: 1px solid #e2e8f0; border-top: none; border-radius: 0 0 6px 6px;"">
    <p style=""font-size: 15px;"">Kính gửi Quý Tác giả: <strong>{authorName}</strong>,</p>
    <p>Ban biên tập đã hoàn tất chế bản bản in thử cho bài báo <strong>[{code}]</strong> <em>""{article.TieuDe}""</em>.</p>
    
    <div style=""background-color: #f0fdf4; border-left: 4px solid #16a34a; padding: 14px 18px; margin: 16px 0; border-radius: 0 4px 4px 0;"">
      <p style=""margin: 0; font-size: 13px; color: #15803d;"">File bản in thử: <strong>{proofFileName}</strong></p>
      <p style=""margin: 4px 0 0 0; font-size: 13px; color: #b45309;"">Hạn chót xác nhận: <strong>{deadline:dd/MM/yyyy HH:mm}</strong> (72 giờ)</p>
    </div>

    <div style=""text-align: center; margin: 24px 0;"">
      <a href=""{proofUrl}"" style=""background-color: #005696; color: #ffffff; padding: 10px 24px; font-weight: bold; text-decoration: none; border-radius: 4px; display: inline-block; font-size: 14px;"">XEM &amp; XÁC NHẬN BẢN IN THỬ</a>
    </div>

    {GetOfficialSignatureHtml(editorName)}
  </div>
</div>";

            return new EmailMessage
            {
                Type = EmailType.GalleyProof,
                Subject = subject,
                BodyText = sbText.ToString(),
                BodyHtml = bodyHtml,
                RecipientName = authorName,
                RecipientEmail = authorEmail
            };
        }

        /// <summary>
        /// 6. MẪU THƯ CHẤP NHẬN ĐĂNG CHÍNH THỨC (Formal Acceptance Letter)
        /// Do Tổng biên tập (EIC) phê chuẩn, cấp mã DOI và xác nhận chuyển sang khâu xuất bản số báo.
        /// </summary>
        public static EmailMessage BuildFormalAcceptance(
            BaiBao article,
            string? doi,
            string? editorInChiefName = null)
        {
            string code = $"JST-{article.MaBaiBao:D4}";
            string authorName = article.TenTacGia ?? "Quý Tác giả";
            string authorEmail = article.EmailTacGia ?? "";

            string subject = $"[{JournalAcronym} - {code}] Thư chấp nhận đăng chính thức (Formal Acceptance Letter)";

            var sbText = new StringBuilder();
            sbText.AppendLine($"Kính gửi Quý Tác giả: {authorName},");
            sbText.AppendLine();
            sbText.AppendLine($"Thay mặt Hội đồng Biên tập {JournalNameVi}, Tổng biên tập trân trọng thông báo bản thảo nghiên cứu sau đây đã được CHẤP NHẬN ĐĂNG CHÍNH THỨC:");
            sbText.AppendLine();
            sbText.AppendLine($"• Mã bản thảo: {code}");
            sbText.AppendLine($"• Tựa đề bài báo: {article.TieuDe}");
            sbText.AppendLine($"• Tác giả: {article.TenTacGia}");
            if (!string.IsNullOrWhiteSpace(doi))
            {
                sbText.AppendLine($"• Định danh số DOI: https://doi.org/{doi}");
            }
            sbText.AppendLine();
            sbText.AppendLine("Bài sẽ được dàn trang và xếp vào số tạp chí.");
            sbText.AppendLine("Ban biên tập chúc mừng Quý Tác giả và trân trọng cảm ơn đóng góp học thuật quý báu của Quý Tác giả đối với sự phát triển của Tạp chí.");
            sbText.AppendLine();
            sbText.Append(GetOfficialSignatureText(editorInChiefName ?? "Giáo sư, Tiến sĩ Tổng biên tập"));

            string bodyHtml = $@"
<div style=""font-family: 'Segoe UI', Arial, sans-serif; max-width: 680px; margin: 0 auto; color: #1e293b; line-height: 1.6;"">
  <div style=""background-color: #005696; padding: 18px 24px; color: #ffffff; border-radius: 6px 6px 0 0;"">
    <h2 style=""margin: 0; font-size: 18px; font-weight: bold;"">{JournalNameVi}</h2>
    <p style=""margin: 4px 0 0 0; font-size: 12px; opacity: 0.9;"">{JournalNameEn} · {JournalIssn}</p>
  </div>
  <div style=""background-color: #ffffff; padding: 24px; border: 1px solid #e2e8f0; border-top: none; border-radius: 0 0 6px 6px;"">
    <div style=""display: inline-block; background: #dcfce7; color: #15803d; font-weight: bold; font-size: 12px; padding: 4px 10px; border-radius: 4px; margin-bottom: 12px;"">
      CHẤP NHẬN ĐĂNG CHÍNH THỨC
    </div>
    <p style=""font-size: 15px;"">Kính gửi Quý Tác giả: <strong>{authorName}</strong>,</p>
    <p>Thay mặt Hội đồng Biên tập, Tổng biên tập xin trân trọng thông báo bài báo nghiên cứu của Quý Tác giả đã hoàn tất mọi khâu bình duyệt học thuật và được <strong>CHẤP NHẬN ĐĂNG CHÍNH THỨC</strong>.</p>
    
    <div style=""background-color: #f8fafc; border-left: 4px solid #16a34a; padding: 14px 18px; margin: 16px 0; border-radius: 0 4px 4px 0;"">
      <p style=""margin: 0 0 4px 0; font-size: 13px; color: #64748b;"">MÃ BẢN THẢO: <strong style=""color: #005696;"">{code}</strong></p>
      <p style=""margin: 0 0 6px 0; font-size: 15px; font-weight: bold; color: #0a325c;"">{article.TieuDe}</p>
      {(!string.IsNullOrWhiteSpace(doi) ? $@"<p style=""margin: 0; font-size: 13px; color: #005696;"">Mã DOI: <a href=""https://doi.org/{doi}"" target=""_blank"" style=""color: #005696; font-weight: bold;"">https://doi.org/{doi}</a></p>" : "")}
    </div>

    <p>Bài sẽ được dàn trang và xếp vào số tạp chí sắp phát hành.</p>
    <p>Ban biên tập chúc mừng và trân trọng cảm ơn đóng góp học thuật của Quý Tác giả!</p>

    {GetOfficialSignatureHtml(editorInChiefName ?? "Giáo sư, Tiến sĩ Tổng biên tập")}
  </div>
</div>";

            return new EmailMessage
            {
                Type = EmailType.FormalAcceptance,
                Subject = subject,
                BodyText = sbText.ToString(),
                BodyHtml = bodyHtml,
                RecipientName = authorName,
                RecipientEmail = authorEmail
            };
        }
    }
}
