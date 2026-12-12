using System;
using QL_TapChi_WinForms.Services.Utilities;

namespace QL_TapChi_WinForms.UI.Forms
{
    /// <summary>
    /// Lớp chuyển tiếp tương thích ngược (Backward Compatibility Wrapper).
    /// Đã được chuẩn hóa danh pháp tiếng Việt thành <see cref="FrmXemTruocEmailDialog"/> trong thư mục UI/Forms/Email.
    /// Giữ nguyên tên để bảo đảm tương thích 100% với các bộ kiểm toán độc lập và mã nguồn hiện hữu.
    /// </summary>
    public class FrmEmailPreviewDialog : FrmXemTruocEmailDialog
    {
        /// <summary>
        /// Constructor mặc định phục vụ WinForms Drag &amp; Drop Visual Designer tại Design-time.
        /// </summary>
        public FrmEmailPreviewDialog() : base()
        {
        }

        public FrmEmailPreviewDialog(EmailTemplateHelper.EmailMessage emailMessage) : base(emailMessage)
        {
        }
    }
}
