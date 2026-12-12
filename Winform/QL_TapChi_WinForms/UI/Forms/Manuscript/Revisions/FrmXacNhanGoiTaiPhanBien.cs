using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanGoiTaiPhanBien : Form
{
    private readonly RereviewPackageSnapshot? _snapshot;
    private readonly RereviewPackageDraft? _draft;
    public FrmXacNhanGoiTaiPhanBien() : this(null, null) { }

    public FrmXacNhanGoiTaiPhanBien(RereviewPackageSnapshot? snapshot, RereviewPackageDraft? draft)
    {
        _snapshot = snapshot; _draft = draft;
        InitializeComponent();
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigurePackageConfirmationLayout();
        ConfigurePackageGuard();
        LanguageService.OnLanguageChanged += Relocalize;
        Disposed += (_, _) => LanguageService.OnLanguageChanged -= Relocalize;
        Relocalize();
    }

    private void BindData(RereviewPackageSnapshot? snapshot, RereviewPackageDraft? draft)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (snapshot == null) return;

        string code = string.IsNullOrWhiteSpace(snapshot.ArticleCode) ? $"#{snapshot.ArticleId}" : snapshot.ArticleCode;
        lblSubtitle.Text = isEn
            ? $"Article: {code} · Round {snapshot.SourceReviewRound} Reviews → Round {snapshot.TargetReviewRound} Re-review"
            : $"Mã bài: {code} · Nhận xét vòng {snapshot.SourceReviewRound} → Tái phản biện vòng {snapshot.TargetReviewRound}";

        lblTitleValue.Text = !string.IsNullOrWhiteSpace(snapshot.Title) ? snapshot.Title : "—";

        lblRoundValue.Text = isEn
            ? $"Round {snapshot.SourceReviewRound} → Round {snapshot.TargetReviewRound}"
            : $"Vòng {snapshot.SourceReviewRound} → Vòng {snapshot.TargetReviewRound}";

        string instructions = snapshot.Instructions ?? string.Empty;
        if (snapshot.DecisionAtUtc.HasValue)
        {
            string timeStr = snapshot.DecisionAtUtc.Value.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
            instructions = isEn
                ? $"[{timeStr}] {instructions}"
                : $"[{timeStr}] {instructions}";
        }

        if (string.IsNullOrWhiteSpace(instructions))
        {
            instructions = !string.IsNullOrWhiteSpace(snapshot.Access?.BlockReason)
                ? snapshot.Access.BlockReason
                : (isEn ? "(No specific Editor-in-Chief instructions)" : "(Không có chỉ đạo bổ sung)");
        }
        txtInstructions.Text = instructions;

        if (draft != null)
        {
            string msName = !string.IsNullOrWhiteSpace(draft.ManuscriptPath)
                ? Path.GetFileName(draft.ManuscriptPath.Replace('\\', '/'))
                : (isEn ? "(Not selected)" : "(Chưa chọn)");

            string respName = !string.IsNullOrWhiteSpace(draft.ResponsePath)
                ? Path.GetFileName(draft.ResponsePath.Replace('\\', '/'))
                : (isEn ? "(Not selected)" : "(Chưa chọn)");

            lblManuscriptValue.Text = msName;
            lblResponseValue.Text = respName;
        }
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Confirm Re-review Package · JST HUIT"
            : "Xác nhận bộ file gửi phản biện lại · Tạp chí Khoa học và Công nghệ HUIT";

        lblDialogTitle.Text = isEn
            ? "Confirm Anonymous Re-review Package"
            : "Xác nhận lưu bộ file ẩn danh gửi phản biện lại";

        lblNoticeText.Text = isEn
            ? "This saves the anonymous files. No reviewer has been assigned or invited yet."
            : "Lưu bộ file ẩn danh đã chuẩn bị. Chưa tạo phân công hoặc gửi lời mời chuyên gia.";

        lblTitleLabel.Text = isEn ? "Article Title:" : "Tên bản thảo:";
        lblRoundLabel.Text = isEn ? "Review Round:" : "Vòng phản biện:";
        lblInstructionsHeader.Text = isEn ? "Editor-in-Chief Instructions:" : "Yêu cầu của Tổng biên tập:";
        lblFilesHeader.Text = isEn ? "Anonymous Files to Save:" : "File ẩn danh sắp lưu:";
        lblManuscriptLabel.Text = isEn ? "Anonymous Manuscript:" : "Bản sửa ẩn danh:";
        lblResponseLabel.Text = isEn ? "Anonymous Author Response:" : "Bản giải trình ẩn danh:";
        lblChecklistHeader.Text = isEn ? "Anonymization and Verification Confirmations (4/4):" : "Xác nhận đối chiếu và ẩn danh (4/4):";

        lblChecklistItems.Text = isEn
            ? "- Removed author names, affiliations, and identifying info from revised manuscript\r\n- Scanned document properties, comments, and tracked changes for author identity\r\n- Author response PDF has author names, signatures, emails, and identifying info removed\r\n- Content in both files matches author source submission and Editor-in-Chief instructions"
            : "- Đã bỏ tên, đơn vị và thông tin nhận diện trong bản sửa\r\n- Đã xóa thông tin nhận diện tác giả trong thuộc tính file, chú thích và dấu sửa\r\n- Bản giải trình dạng PDF đã bỏ tên, chữ ký, email và thông tin nhận diện\r\n- Nội dung hai file khớp bản nguồn và yêu cầu Tổng biên tập";

        btnConfirm.Text = isEn ? "Save files" : "Lưu bộ file";
        btnCancel.Text = isEn ? "Back" : "Quay lại";
    }
    private void Relocalize()
    {
        if (IsDisposed) return;
        if (!CanConfirmPackage()) { InvalidatePackage(); return; }
        ApplyLocalizedTexts(); BindData(_snapshot, _draft);
        btnConfirm.Enabled = true; ConfigureReadableConfirmation(); FitPackageContent();
    }

    private void ConfigureReadableConfirmation()
    {
        UI.Styles.AccountDialogLayout.Button(btnConfirm, true);
        UI.Styles.AccountDialogLayout.Button(btnCancel);
    }

}
