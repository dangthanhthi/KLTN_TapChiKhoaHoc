using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanDinhChinhThuHoi : Form
{
    private readonly PublicationAmendmentSnapshot? _snapshot;
    private readonly PublicationAmendmentDraft? _draft;
    private Action? _languageChangedHandler;

    public PublicationAmendmentSnapshot? Snapshot => _snapshot;
    public PublicationAmendmentDraft? Draft => _draft;

    public FrmXacNhanDinhChinhThuHoi()
    {
        InitializeComponent();
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        RevisionDialogLayout.Configure(this, 840, 720);
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableConfirmation();
    }

    public FrmXacNhanDinhChinhThuHoi(PublicationAmendmentSnapshot snapshot, PublicationAmendmentDraft draft)
    {
        InitializeComponent();
        _snapshot = snapshot;
        _draft = draft;

        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        RevisionDialogLayout.Configure(this, 840, 720);
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableConfirmation();

        Shown += (s, e) =>
        {
            ActiveControl = btnConfirm;
            pnlScroll.AutoScrollPosition = new Point(0, 0);
        };
    }

    private void SetupLanguageSubscription()
    {
        _languageChangedHandler = () =>
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(ApplyLocalizedTexts)); }
                catch (InvalidOperationException) { }
            }
            else
            {
                ApplyLocalizedTexts();
            }
        };

        LanguageService.OnLanguageChanged += _languageChangedHandler;

        Disposed += (s, e) =>
        {
            if (_languageChangedHandler != null)
            {
                LanguageService.OnLanguageChanged -= _languageChangedHandler;
                _languageChangedHandler = null;
            }
        };
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = _draft?.Action ?? "Save";
        string kind = _draft?.Kind ?? _snapshot?.Version?.Kind ?? "Correction";

        btnConfirm.Text = isEn ? "Confirm" : "Xác nhận thực hiện";
        btnCancelAction.Text = isEn ? "Cancel" : "Hủy bỏ";

        lblTitle.Text = isEn
            ? "Confirm Post-Publication Amendment Dossier"
            : "Xác nhận Hồ sơ Đính chính / Thu hồi sau Xuất bản";
        lblSubtitle.Text = isEn
            ? "Carefully review policy basis, independent authority, public block contents, and publication consequences."
            : "Kiểm tra hồ sơ và nội dung công khai trước khi xác nhận.";

        lblPublishedBasisTitle.Text = isEn
            ? "1. Published Article and Issue Basis:"
            : "1. Căn cứ bài báo và số phát hành đã xuất bản:";
        lblMetaIssueTitle.Text = isEn ? "Published Issue:" : "Số tạp chí đã phát hành:";
        lblMetaDoiTitle.Text = isEn ? "Assigned DOI:" : "DOI:";
        lblMetaPagesTitle.Text = isEn ? "Pagination in Issue:" : "Phân trang trong số:";
        lblMetaOrigPdfTitle.Text = isEn ? "Original Published PDF:" : "Bản PDF gốc đã xuất bản:";

        lblInternalMechTitle.Text = isEn
            ? "2. Policy Grounds, Assignment and Internal Verification:"
            : "Căn cứ xử lý";
        lblMetaKindTitle.Text = isEn ? "Amendment Dossier Type:" : "Loại hồ sơ xử lý:";
        lblMetaAuthorityTitle.Text = isEn ? "Assigned Independent Editor-in-Chief:" : "Tổng biên tập thẩm định:";
        lblMetaProcessBasisTitle.Text = isEn ? "Policy and Assignment Grounds:" : "Căn cứ xử lý:";
        lblMetaResponseStateTitle.Text = isEn ? "Author Response Status:" : "Tình trạng giải trình:";
        lblMetaResponseNoteTitle.Text = isEn ? "Response Verification Note:" : "Ghi nhận giải trình:";
        lblMetaFindingsTitle.Text = isEn ? "Verification Findings Detail:" : "Chi tiết thẩm tra / kết luận:";
        lblMetaEvidencePdfTitle.Text = isEn ? "Internal Evidence PDF (Private):" : "Bằng chứng nội bộ (PDF):";

        lblPublicBlockTitle.Text = isEn
            ? "Public content and files:"
            : "Nội dung và file công khai:";
        lblPublicTitleHeader.Text = isEn ? "Public Announcement Title:" : "Tiêu đề thông báo:";
        lblPublicTextHeader.Text = isEn ? "Public Announcement Statement:" : "Nội dung thông báo:";
        lblNoticePdfHeader.Text = isEn ? "Public Notice PDF:" : "PDF thông báo công khai:";
        lblCorrectedPdfHeader.Text = isEn ? "Public Corrected Manuscript PDF:" : "PDF bài đã sửa:";

        lblAuthorMsgCardTitle.Text = isEn
            ? "Email to the author:"
            : "Thư gửi tác giả:";

        lblActionCardTitle.Text = isEn
            ? "Dossier action:"
            : "Xử lý hồ sơ:";
        lblMetaActionNameTitle.Text = isEn ? "Action:" : "Thao tác:";
        lblMetaNoteTitle.Text = isEn ? "Internal Grounds Note:" : "Ghi chú / Căn cứ nội bộ:";

        lblConsequenceTitle.Text = isEn
            ? "6. Publication Consequences and Article Status:"
            : "6. Kết quả công bố và trạng thái bài:";
        lblFooterWarning.Text = isEn
            ? "All actions and public notices are recorded immutably. Scientific records are preserved."
            : "Mọi thông tin công khai và nhật ký quyết định được lưu vĩnh viễn.";

        if (_snapshot != null)
        {
            lblArticleCodeAndStatus.Text = isEn
                ? $"{_snapshot.ArticleCode} · Article Status: {_snapshot.Basis.Source.ArticleStatus}"
                : $"{_snapshot.ArticleCode} · Trạng thái bài hiện tại: {_snapshot.Basis.Source.ArticleStatus}";
            lblArticleTitle.Text = _snapshot.Basis.Source.Title;

            lblStageBadge.Text = TranslateStage(_snapshot.Stage, isEn);
            lblKindBadge.Text = TranslateKind(kind, isEn);

            // Published basis
            var basis = action == "Save" ? _snapshot.Basis : (_snapshot.Version?.Basis ?? _snapshot.Basis);
            lblMetaIssueValue.Text = !string.IsNullOrEmpty(basis.IssueTitle)
                ? basis.IssueTitle
                : (isEn ? "No issue assigned" : "Chưa có thông tin số");
            lblMetaDoiValue.Text = !string.IsNullOrEmpty(basis.Doi) ? basis.Doi : (isEn ? "None" : "Chưa có");
            lblMetaPagesValue.Text = (basis.StartPage.HasValue && basis.EndPage.HasValue)
                ? $"{basis.StartPage} – {basis.EndPage}"
                : (isEn ? "Unassigned" : "Chưa phân trang");

            lblMetaOrigPdfValue.Text = basis.OriginalPdf != null
                ? $"{basis.OriginalPdf.Name} ({basis.OriginalPdf.Size / 1024} KB)"
                : (isEn ? "No original PDF bound" : "Chưa gắn file PDF gốc");

            // Internal mechanism
            lblMetaKindValue.Text = TranslateKind(kind, isEn);

            int authorityId = (action == "Save" ? _draft?.AuthorityId : _snapshot.Version?.AuthorityId) ?? 0;
            var auth = _snapshot.Authorities.FirstOrDefault(a => a.Id == authorityId);
            lblMetaAuthorityValue.Text = auth != null
                ? $"{auth.Name} ({auth.Email})"
                : (isEn ? "Independent Authority: (Unassigned)" : "Tổng biên tập: (Chưa chỉ định)");

            lblMetaProcessBasisValue.Text = (action == "Save" ? _draft?.ProcessBasis : _snapshot.Version?.ProcessBasis) ?? "—";
            string respState = (action == "Save" ? _draft?.ResponseState : _snapshot.Version?.ResponseState) ?? "Pending";
            lblMetaResponseStateValue.Text = TranslateResponseState(respState, isEn);
            lblMetaResponseNoteValue.Text = (action == "Save" ? _draft?.ResponseNote : _snapshot.Version?.ResponseNote) ?? "—";
            lblMetaFindingsValue.Text = (action == "Save" ? _draft?.Findings : _snapshot.Version?.Findings) ?? "—";

            // Evidence PDF (private)
            if (!string.IsNullOrEmpty(_draft?.EvidencePath) && File.Exists(_draft.EvidencePath))
            {
                var fi = new FileInfo(_draft.EvidencePath);
                lblMetaEvidencePdfValue.Text = $"{fi.Name} ({fi.Length / 1024} KB - {(isEn ? "New file" : "File mới chọn")})";
            }
            else if (_snapshot.Version?.Evidence != null)
            {
                var ev = _snapshot.Version.Evidence;
                lblMetaEvidencePdfValue.Text = $"{ev.Name} ({ev.Size / 1024} KB) · {(isEn ? "Stored on server" : "Đã lưu trên hệ thống")}";
            }
            else
            {
                lblMetaEvidencePdfValue.Text = isEn ? "No internal evidence PDF selected" : "Chưa có file bằng chứng nội bộ";
            }

            // Public block
            lblMetaPublicTitle.Text = (action == "Save" ? _draft?.PublicTitle : _snapshot.Version?.PublicTitle) ?? "—";
            txtMetaPublicText.Text = (action == "Save" ? _draft?.PublicText : _snapshot.Version?.PublicText) ?? "—";

            // Notice PDF
            if (!string.IsNullOrEmpty(_draft?.NoticePdfPath) && File.Exists(_draft.NoticePdfPath))
            {
                var fi = new FileInfo(_draft.NoticePdfPath);
                lblMetaNoticePdf.Text = $"{fi.Name} ({fi.Length / 1024} KB - {(isEn ? "New notice file" : "File thông báo mới")})";
            }
            else if (_snapshot.Version?.NoticePdf != null)
            {
                var ev = _snapshot.Version.NoticePdf;
                lblMetaNoticePdf.Text = $"{ev.Name} ({ev.Size / 1024} KB) · {(isEn ? "Stored on server" : "Đã lưu trên hệ thống")}";
            }
            else
            {
                lblMetaNoticePdf.Text = isEn ? "No notice PDF selected" : "Chưa có file PDF thông báo";
            }

            // Corrected PDF
            if (kind == "Correction")
            {
                if (!string.IsNullOrEmpty(_draft?.CorrectedPdfPath) && File.Exists(_draft.CorrectedPdfPath))
                {
                    var fi = new FileInfo(_draft.CorrectedPdfPath);
                    lblMetaCorrectedPdf.Text = $"{fi.Name} ({fi.Length / 1024} KB - {(isEn ? "New revised file" : "File bài đã sửa mới")})";
                }
                else if (_snapshot.Version?.CorrectedPdf != null)
                {
                    var ev = _snapshot.Version.CorrectedPdf;
                    lblMetaCorrectedPdf.Text = $"{ev.Name} ({ev.Size / 1024} KB) · {(isEn ? "Stored on server" : "Đã lưu trên hệ thống")}";
                }
                else
                {
                    lblMetaCorrectedPdf.Text = isEn ? "No corrected PDF selected" : "Chưa có file PDF bản sửa";
                }
            }
            else
            {
                lblMetaCorrectedPdf.Text = isEn
                    ? "Not applicable for Retraction (Original PDF is retained permanently)"
                    : "Không áp dụng đối với Thu hồi bài báo. Bản PDF gốc được lưu giữ nguyên trạng.";
            }

            // Author message
            txtMetaAuthorMessage.Text = (action == "Save" ? _draft?.AuthorMessage : _snapshot.Version?.AuthorMessage) ?? "—";
        }

        // Action details
        lblMetaActionNameValue.Text = TranslateAction(action, isEn);
        lblMetaNoteValue.Text = _draft?.Note ?? "—";

        // Badges and consequences
        switch (action)
        {
            case "Save":
                lblActionBadge.Text = isEn ? "SAVE DOSSIER" : "LƯU HỒ SƠ";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                lblConsequenceText.Text = isEn
                    ? "Saves a new amendment dossier version. Article and issue remain published; the dossier is not yet submitted or publicly announced."
                    : "Lưu thay đổi. Hồ sơ chưa được trình duyệt hoặc công bố; bài vẫn giữ trạng thái xuất bản.";
                lblConsequenceNotice.Text = isEn
                    ? "Notice: This action only saves an internal dossier draft. It is NOT submitted to Editor-in-Chief."
                    : "Lưu ý: Thao tác này chỉ lưu hồ sơ xác minh nội bộ, chưa trình duyệt.";
                break;

            case "Submit":
                lblActionBadge.Text = isEn ? "SUBMIT TO Editor-in-Chief" : "TRÌNH TỔNG BIÊN TẬP";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                lblConsequenceText.Text = isEn
                    ? "Submits the saved amendment dossier to the assigned independent Editor-in-Chief. Dossier status transitions to PendingAuthority, locking editor changes."
                    : "Trình hồ sơ đã lưu để duyệt. Bạn chưa thể sửa hồ sơ trong lúc chờ duyệt.";
                lblConsequenceNotice.Text = isEn
                    ? "Notice: The dossier cannot be modified while under independent Editor-in-Chief evaluation."
                    : "Lưu ý: Hồ sơ sẽ bị khóa chỉnh sửa trong khi Tổng biên tập thẩm định.";
                break;

            case "Return":
                lblActionBadge.Text = isEn ? "RETURN TO EDITOR" : "TRẢ BIÊN TẬP VIÊN";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                lblConsequenceText.Text = isEn
                    ? "Independent Editor-in-Chief returns the dossier for revision. Dossier transitions to Returned, re-enabling Editor to prepare a new version."
                    : "Trả hồ sơ để biên tập viên bổ sung và trình lại.";
                lblConsequenceNotice.Text = isEn
                    ? "Notice: The dossier remains in workflow; no public notice is enacted."
                    : "Lưu ý: Hồ sơ vẫn đang trong quy trình; chưa có thông báo công khai nào được ban hành.";
                break;

            case "Approve":
                lblActionBadge.Text = isEn ? "APPROVE DOSSIER" : "PHÊ DUYỆT HỒ SƠ";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                lblConsequenceText.Text = isEn
                    ? "Independent Editor-in-Chief approves the amendment dossier. (NOTE: APPROVED BUT NOT YET PUBLISHED, NO EMAILS SENT). Public announcement is a separate action."
                    : "Duyệt hồ sơ này. Chưa công bố và chưa gửi thư tác giả; cần thực hiện bước công bố riêng.";
                lblConsequenceNotice.Text = isEn
                    ? "Important: Approval records agreement on public contents. Publishing requires a subsequent dedicated action."
                    : "Duyệt là đồng ý nội dung, chưa công bố. Cần bấm Công bố ở bước tiếp theo.";
                break;

            case "Publish":
                lblActionBadge.Text = isEn ? "PUBLISH NOTICE" : "BAN HÀNH THÔNG BÁO CÔNG KHAI";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                if (kind == "Correction")
                {
                    lblConsequenceText.Text = isEn
                        ? "Publishes correction notice and linked corrected PDF in the system. Preserves original article, original PDF, DOI, and issue. Author notification email is queued separately."
                        : "Công bố thông báo đính chính và bản sửa liên kết trong hệ thống. Giữ nguyên bài báo gốc, file PDF gốc, DOI và số phát hành. Thư thông báo tác giả được xếp hàng chờ gửi.";
                }
                else
                {
                    lblConsequenceText.Text = isEn
                        ? "Publishes retraction notice and public retraction marker. Original manuscript and PDF are retained permanently in the system with previous notices for scientific traceability (NOT DELETED, NOT PRE-PUB WITHDRAWAL). Author notification email is queued separately."
                        : "Công bố thông báo thu hồi bài báo và đánh dấu bài đã thu hồi. Bài, PDF gốc và các thông báo cũ vẫn được lưu giữ. Đây là thu hồi bài đã xuất bản, không phải xóa hoặc rút bài trước xuất bản. Thư thông báo tác giả được xếp hàng chờ gửi.";
                }
                lblConsequenceNotice.Text = isEn
                    ? "Notice: Public notices are published to system API. Website presentation or Crossref DOI updates depend on separate downstream sync."
                    : "Thông báo được lưu trên hệ thống. Website và Crossref/DOI được cập nhật riêng.";
                break;
        }
    }

    private static string TranslateKind(string kind, bool isEn) => kind switch
    {
        "Correction" => isEn ? "CORRECTION" : "ĐÍNH CHÍNH",
        "Retraction" => isEn ? "RETRACTION" : "THU HỒI",
        _ => kind
    };

    private static string TranslateResponseState(string state, bool isEn) => state switch
    {
        "Received" => isEn ? "Response Received" : "Đã nhận và kiểm tra giải trình",
        "NotApplicableByPolicy" => isEn ? "Not Applicable by Policy" : "Không yêu cầu theo quy chế",
        "Pending" => isEn ? "Pending Response" : "Chưa hoàn tất giải trình",
        _ => state
    };

    private static string TranslateAction(string action, bool isEn) => action switch
    {
        "Save" => isEn ? "Save Dossier" : "Lưu hồ sơ",
        "Submit" => isEn ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập",
        "Return" => isEn ? "Return to Editor" : "Trả Biên tập viên kiểm tra lại",
        "Approve" => isEn ? "Approve Dossier" : "Phê duyệt hồ sơ",
        "Publish" => isEn ? "Publish Notice" : "Ban hành thông báo công khai",
        _ => action
    };

    private static string TranslateStage(string stage, bool isEn) => stage switch
    {
        "NoDossier" => isEn ? "NO DOSSIER" : "CHƯA CÓ HỒ SƠ",
        "Editing" => isEn ? "IN PROGRESS" : "BIÊN TẬP VIÊN ĐANG LẬP HỒ SƠ",
        "PendingAuthority" => isEn ? "PENDING Editor-in-Chief" : "CHỜ TỔNG BIÊN TẬP DUYỆT",
        "Returned" => isEn ? "RETURNED FOR REVISION" : "TRẢ BIÊN TẬP VIÊN KIỂM TRA LẠI",
        "Approved" => isEn ? "APPROVED · NOT PUBLISHED" : "ĐÃ DUYỆT · CHƯA CÔNG BỐ",
        "Published" => isEn ? "PUBLIC NOTICE PUBLISHED" : "ĐÃ CÔNG BỐ THÔNG BÁO",
        _ => stage
    };

private void ConfigureReadableConfirmation()
    {
        foreach (Control c in ControlsRecursive(this))
        {
            if (c is Label l)
            {
                l.Font = new Font("Segoe UI", 11F, l.Font.Bold ? FontStyle.Bold : FontStyle.Regular);
            }
            else if (c is TextBox or CheckBox or RadioButton)
            {
                c.Font = new Font("Segoe UI", 11F);
            }
            else if (c is Button b)
            {
                b.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                b.Height = EditorialDialogLayout.Px(this, 40);
                b.AutoSize = false;
                b.Width = TextRenderer.MeasureText(b.Text, b.Font).Width + b.Padding.Horizontal + EditorialDialogLayout.Px(this, 28);
            }
        }

        lblTitle.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
        lblSubtitle.Font = new Font("Segoe UI", 11F);
        lblArticleCodeAndStatus.Font = new Font("Segoe UI", 11F);
        lblArticleTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);

        foreach (var l in new Control?[]
        {
            lblPublishedBasisTitle, lblInternalMechTitle, lblPublicBlockTitle,
            lblAuthorMsgCardTitle, lblActionCardTitle, lblConsequenceTitle
        }.OfType<Label>())
        {
            l.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        }

        string action = _draft?.Action ?? "Save";
        string kind = _draft?.Kind ?? _snapshot?.Version?.Kind ?? "Correction";

        btnConfirm.FlatStyle = FlatStyle.Flat;
        btnConfirm.FlatAppearance.BorderSize = 1;

        if (kind == "Retraction" && (action == "Approve" || action == "Publish"))
        {
            // Red Danger
            btnConfirm.BackColor = Color.FromArgb(220, 38, 38);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.FlatAppearance.BorderColor = Color.FromArgb(185, 28, 28);
        }
        else if (action == "Approve" || action == "Publish")
        {
            // Green Success
            btnConfirm.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.FlatAppearance.BorderColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
        }
        else
        {
            // Blue Primary
            btnConfirm.BackColor = ButtonPalette.Primary;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.FlatAppearance.BorderColor = ButtonPalette.PrimaryHover;
        }

        btnCancelAction.FlatStyle = FlatStyle.Flat;
        btnCancelAction.BackColor = Color.White;
        btnCancelAction.ForeColor = Color.FromArgb(30, 41, 59);
        btnCancelAction.FlatAppearance.BorderColor = Color.FromArgb(203, 213, 225);
    }

    private static System.Collections.Generic.IEnumerable<Control> ControlsRecursive(Control parent)
    {
        foreach (Control c in parent.Controls)
        {
            yield return c;
            foreach (Control child in ControlsRecursive(c))
                yield return child;
        }
    }


}
