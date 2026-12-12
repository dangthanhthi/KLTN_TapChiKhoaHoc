using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanCheBan : Form
{
    private readonly ProofProductionSnapshot? _snapshot;
    private readonly string _action;
    private readonly ProofProductionUploadDraft? _uploadDraft;
    private readonly ProofProductionSendDraft? _sendDraft;
    private Action? _languageChangedHandler;

    public FrmXacNhanCheBan() : this(null, "Upload") { }

    public FrmXacNhanCheBan(
        ProofProductionSnapshot? snapshot,
        string action,
        ProofProductionUploadDraft? uploadDraft = null,
        ProofProductionSendDraft? sendDraft = null)
    {
        InitializeComponent();
        _snapshot = snapshot;
        _action = action ?? "";
        _uploadDraft = uploadDraft;
        _sendDraft = sendDraft;

        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureProofConfirmationLayout();
        ConfigureProofConfirmationGuard();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureReadableConfirmation();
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
        if (!CanConfirmProof()) { InvalidateProof(); return; }
        bool isEn = LanguageService.CurrentLanguage == "en";

        btnConfirm.Text = isEn ? "Confirm" : "Xác nhận";
        btnCancelAction.Text = isEn ? "Back" : "Quay lại";

        if (_snapshot != null)
        {
            lblArticleCode.Text = isEn
                ? $"Article Code: {_snapshot.ArticleCode}"
                : $"Mã bài: {_snapshot.ArticleCode}";
            lblArticleTitle.Text = isEn
                ? $"Title: {_snapshot.Basis!.Title}"
                : $"Tiêu đề: {_snapshot.Basis!.Title}";

            if (_snapshot.Basis != null)
            {
                var acceptedTimeVn = _snapshot.Basis.AcceptedAtUtc.UtcToVietnamTime();
                string kindText = _snapshot.Basis.DecisionKind switch
                {
                    "InitialReviewProposal" => isEn ? "Initial Review" : "Tờ trình vòng đầu",
                    "RevisionProposal" => isEn ? "Revision Round" : "Tờ trình bản sửa",
                    _ => _snapshot.Basis.DecisionKind
                };
                lblBasisInfo.Text = isEn
                    ? $"Approved Basis: {kindText} · Approved on: {acceptedTimeVn:dd/MM/yyyy HH:mm}"
                    : $"Bản được Tổng biên tập chấp nhận: {kindText} · Thời điểm duyệt: {acceptedTimeVn:dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblBasisInfo.Text = isEn
                    ? "Approved Basis: Not available or missing"
                    : "Bản được Tổng biên tập chấp nhận: Chưa có hoặc thiếu căn cứ";
            }
        }

        switch (_action)
        {
            case "Upload":
            case "UploadAndSend":
                Text = isEn ? "Confirm Save Proof PDF" : "Xác nhận lưu file bản in thử";
                lblDialogTitle.Text = isEn
                    ? "Confirm Save Galley Proof PDF"
                    : "Xác nhận lưu file bản in thử (PDF)";
                lblActionBadge.Text = isEn ? "SAVE PROOF PDF" : "LƯU BẢN IN THỬ";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                lblActionCardTitle.Text = isEn ? "File Information and Verifications:" : "Thông tin file";
                lblMeta1Title.Text = isEn ? "PDF File:" : "File PDF:";
                lblMeta1Value.Text = !string.IsNullOrWhiteSpace(_uploadDraft?.PdfPath)
                    ? Path.GetFileName(_uploadDraft.PdfPath)
                    : (isEn ? "Not selected" : "Chưa chọn");

                lblMeta2Title.Text = isEn ? "Verifications:" : "Xác nhận kiểm tra:";
                bool v1 = _uploadDraft?.SourceCompared == true;
                bool v2 = _uploadDraft?.FormattingOnly == true;
                lblMeta2Value.Text = isEn
                    ? $"{(v1 ? "Verified with accepted source" : "Not verified")} | {(v2 ? "Formatting only" : "Science modified")}"
                    : $"{(v1 ? "Đã đối chiếu bản chấp nhận" : "Chưa đối chiếu")} | {(v2 ? "Chỉ sửa hình thức" : "Có sửa nội dung")}";

                lblDetailTitle.Text = isEn ? "Editor Internal Note:" : "Ghi chú nội bộ Biên tập viên:";
                txtDetail.Text = _uploadDraft?.InternalNote ?? string.Empty;

                lblNotice.Text = isEn
                    ? "Notice: The PDF file will be saved in the system for this article, but it has NOT been sent to the author. You must execute the 'Send Proof' step next."
                    : "Lưu PDF vào hồ sơ, chưa gửi tác giả. Sau đó bấm 'Gửi bản in thử' để gửi.";

                bool hadPendingOrApproved = _snapshot?.Proof != null &&
                    (_snapshot.Proof.State == "Pending" || _snapshot.Proof.State == "Approved");
                bool isReady = string.Equals(_snapshot?.Stage, "Ready", StringComparison.OrdinalIgnoreCase);

                if (hadPendingOrApproved || isReady)
                {
                    pnlWarningCard.Visible = true;
                    lblWarning.Text = isEn
                        ? "Warning: This manuscript currently has a pending proof request or a prior author approval. Saving a new PDF version will supersede all previous requests and approvals, requiring you to resend the new proof to the author."
                        : "Lưu PDF mới sẽ hủy hiệu lực của yêu cầu hoặc xác nhận trước đó. Bạn cần gửi bản mới để tác giả xác nhận lại.";
                }
                else
                {
                    pnlWarningCard.Visible = false;
                }
                if (_action == "UploadAndSend")
                {
                    Text = lblDialogTitle.Text = isEn ? "Confirm saving and sending proof" : "Xác nhận lưu PDF và gửi tác giả";
                    lblActionBadge.Text = isEn ? "SAVE AND SEND" : "LƯU PDF VÀ GỬI";
                    lblMeta2Title.Text = isEn ? "Author response deadline:" : "Hạn tác giả phản hồi:";
                    lblMeta2Value.Text = _sendDraft?.Deadline.ToString("dd/MM/yyyy HH:mm") ?? "—";
                    // The internal note stays with the editorial office; only the instructions go to the author.
                    lblDetailTitle.Text = isEn ? "Internal note and instructions to author:" : "Ghi chú nội bộ và hướng dẫn gửi tác giả:";
                    txtDetail.Text = (isEn ? "Internal note (editorial office only):" : "Ghi chú nội bộ (chỉ tòa soạn xem):") + Environment.NewLine
                        + (string.IsNullOrWhiteSpace(_uploadDraft?.InternalNote) ? "—" : _uploadDraft!.InternalNote) + Environment.NewLine + Environment.NewLine
                        + (isEn ? "Instructions to author:" : "Hướng dẫn gửi tác giả:") + Environment.NewLine
                        + (string.IsNullOrWhiteSpace(_sendDraft?.Instructions) ? "—" : _sendDraft!.Instructions);
                    lblNotice.Text = isEn ? "Save the PDF first, then create the author request. If sending fails, the saved PDF remains in the dossier."
                        : "Lưu PDF trước, sau đó tạo yêu cầu tác giả duyệt. Nếu gửi lỗi, PDF đã lưu vẫn được giữ trong hồ sơ.";
                }

                break;

            case "Send":
                Text = isEn ? "Confirm Send Galley Proof" : "Xác nhận gửi bản in thử cho tác giả";
                lblDialogTitle.Text = isEn
                    ? "Confirm Send Galley Proof to Author"
                    : "Xác nhận gửi bản in thử cho tác giả";
                lblActionBadge.Text = isEn ? "SEND PROOF" : "GỬI BẢN IN THỬ";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                lblActionCardTitle.Text = isEn ? "Proof Version and Response Deadline:" : "Bản in thử và hạn phản hồi";
                lblMeta1Title.Text = isEn ? "PDF Version:" : "Phiên bản PDF:";
                lblMeta1Value.Text = _snapshot?.Version != null
                    ? $"v{_snapshot.Version.Number} — {_snapshot.Version.FileName}"
                    : (isEn ? "No saved PDF" : "Chưa có PDF đã lưu");

                lblMeta2Title.Text = isEn ? "Response Deadline:" : "Hạn phản hồi:";
                if (_sendDraft != null && _sendDraft.Deadline != default)
                {
                    lblMeta2Value.Text = $"{_sendDraft.Deadline:dd/MM/yyyy HH:mm}";
                }
                else
                {
                    lblMeta2Value.Text = "—";
                }

                lblDetailTitle.Text = isEn ? "Instructions to Author:" : "Hướng dẫn gửi tác giả:";
                txtDetail.Text = _sendDraft?.Instructions ?? string.Empty;

                pnlWarningCard.Visible = false;

                lblNotice.Text = isEn
                    ? "Notice: An author proof request will be created and notification email will be queued (delivery is not yet confirmed). The author will receive instructions to review the PDF and respond."
                    : "Yêu cầu xác nhận sẽ được tạo; thư thông báo được xếp hàng chờ gửi. Tác giả sẽ tải PDF, kiểm tra và phản hồi.";
                break;

            case "Complete":
                Text = isEn ? "Confirm Complete Proof Production" : "Xác nhận hoàn tất chế bản";
                lblDialogTitle.Text = isEn
                    ? "Confirm Complete Galley Proof and Ready for Publication"
                    : "Xác nhận hoàn tất chế bản và sẵn sàng xuất bản";
                lblActionBadge.Text = isEn ? "COMPLETE PRODUCTION" : "HOÀN TẤT CHẾ BẢN";
                lblActionBadge.BackColor = System.Drawing.Color.Transparent;
                lblActionBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

                lblActionCardTitle.Text = isEn ? "Proof Production Completion Basis:" : "Căn cứ hoàn tất chế bản:";
                lblMeta1Title.Text = isEn ? "Approved PDF Version:" : "Phiên bản PDF hoàn tất:";
                lblMeta1Value.Text = _snapshot?.Version != null
                    ? $"v{_snapshot.Version.Number} — {_snapshot.Version.FileName}"
                    : "—";

                lblMeta2Title.Text = isEn ? "Author Response:" : "Phản hồi tác giả:";
                if (_snapshot?.Proof?.RespondedAtUtc != null)
                {
                    var respVn = _snapshot.Proof.RespondedAtUtc.Value.UtcToVietnamTime();
                    lblMeta2Value.Text = isEn
                        ? $"Approved on: {respVn:dd/MM/yyyy HH:mm}"
                        : $"Đã đồng ý lúc: {respVn:dd/MM/yyyy HH:mm}";
                }
                else
                {
                    lblMeta2Value.Text = isEn ? "Approved" : "Đã đồng ý";
                }

                lblDetailTitle.Text = isEn ? "Author Notes / Comments:" : "Ý kiến tác giả:";
                txtDetail.Text = string.IsNullOrWhiteSpace(_snapshot?.Proof?.Note)
                    ? (isEn ? "(No additional comments from author)" : "(Tác giả không ghi chú thêm)")
                    : _snapshot.Proof.Note;

                pnlWarningCard.Visible = false;

                lblNotice.Text = isEn
                    ? "Notice: Article status will be updated to 'Ready for Publication'. The article will be ready for issue scheduling, but has NOT yet been published."
                    : "Bài sẽ chuyển sang 'Sẵn sàng xuất bản' để xếp số. Bài CHƯA phát hành.";
                break;

            default:
                lblActionBadge.Text = _action.ToUpperInvariant();
                pnlWarningCard.Visible = false;
                break;
        }
        SetProofCommandCaption(); btnConfirm.Enabled = true; ConfigureReadableConfirmation(); FitProofContent();
    }

    private void ConfigureReadableConfirmation()
    {
        AccountDialogLayout.Button(btnConfirm,true,success:_action=="Complete");
        AccountDialogLayout.Button(btnCancelAction);
    }

}
