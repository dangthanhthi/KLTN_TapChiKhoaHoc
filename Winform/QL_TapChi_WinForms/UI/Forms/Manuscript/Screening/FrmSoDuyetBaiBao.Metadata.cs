using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmSoDuyetBaiBao
{
    private readonly Panel _eicFeedbackCard = new() { Dock = DockStyle.Top, AutoSize = true,
        Padding = new Padding(12), BackColor = Color.White, Visible = false, Name = "pnlEicFeedback" };
    private readonly Label _eicFeedbackHeader = new() { Dock = DockStyle.Top, AutoSize = true,
        Cursor = Cursors.Hand, TabStop = true, Name = "lblEicFeedbackHeader", Font = new Font("Segoe UI", 12F, FontStyle.Bold) };
    private readonly TextBox _eicFeedbackText = new() { Dock = DockStyle.Top, Multiline = true,
        ReadOnly = true, ScrollBars = ScrollBars.Vertical, Height = 120, Visible = false,
        Name = "txtEicFeedback", BackColor = Color.White, Font = new Font("Segoe UI", 12F) };
    private readonly Panel _submissionMetadataCard = new() { Dock = DockStyle.Top, AutoSize = true,
        Padding = new Padding(12), BackColor = Color.White, Name = "pnlSubmissionMetadata" };
    private readonly Label _submissionMetadataHeader = new() { Dock = DockStyle.Top, AutoSize = true,
        Cursor = Cursors.Hand, TabStop = true, Name = "lblSubmissionMetadataHeader" };
    private readonly TextBox _submissionMetadataText = new() { Dock = DockStyle.Top, Multiline = true,
        ReadOnly = true, ScrollBars = ScrollBars.Vertical, Height = 150, Visible = false,
        Name = "txtSubmissionMetadata", BackColor = Color.White };

    private void ConfigureSubmissionMetadata()
    {
        ReadOnlyDocumentLayout.Configure(_eicFeedbackText);
        ReadOnlyDocumentLayout.Configure(_submissionMetadataText);
        _eicFeedbackHeader.ForeColor = UITheme.Primary;
        _eicFeedbackCard.Controls.Add(_eicFeedbackText);
        _eicFeedbackCard.Controls.Add(_eicFeedbackHeader);
        pnlLeftDossier.Controls.Add(_eicFeedbackCard);
        void ToggleFeedback()
        { _eicFeedbackText.Visible = !_eicFeedbackText.Visible; UpdateEicFeedbackHeader(); FitDossierLayout(); }
        _eicFeedbackHeader.Click += (_, _) => ToggleFeedback();
        _eicFeedbackHeader.KeyDown += (_, e) =>
        { if (e.KeyCode is Keys.Enter or Keys.Space) { ToggleFeedback(); e.Handled = true; } };
        _submissionMetadataHeader.ForeColor = UITheme.Primary;
        _submissionMetadataHeader.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        _submissionMetadataText.Font = new Font("Segoe UI", 12F);
        _submissionMetadataCard.Controls.Add(_submissionMetadataText);
        _submissionMetadataCard.Controls.Add(_submissionMetadataHeader);
        pnlLeftDossier.Controls.Add(_submissionMetadataCard);
        // Below the abstract, above the author/history cards. Collapsed by default.
        pnlLeftDossier.Controls.SetChildIndex(_submissionMetadataCard,
            pnlLeftDossier.Controls.GetChildIndex(pnlAbstractCard));
        void Toggle() { _submissionMetadataText.Visible = !_submissionMetadataText.Visible; UpdateSubmissionMetadata(); }
        _submissionMetadataHeader.Click += (_, _) => Toggle();
        _submissionMetadataHeader.KeyDown += (_, e) =>
        { if (e.KeyCode is Keys.Enter or Keys.Space) { Toggle(); e.Handled = true; } };
        UpdateSubmissionMetadata();
    }

    private void UpdateSubmissionMetadata()
    {
        UpdateEicFeedbackHeader();
        bool en = Services.LanguageService.CurrentLanguage == "en";
        _submissionMetadataHeader.Text = (_submissionMetadataText.Visible ? "▼ " : "▶ ")
            + (en ? "Submission details and references" : "Thông tin nộp bài và Tài liệu tham khảo");
        var metadata = _snapshot?.Workflow.Metadata;
        _submissionMetadataText.Text = metadata == null ? (en ? "Article information is not available." : "Chưa tải được tiến trình xử lý.")
            : string.Join(Environment.NewLine + Environment.NewLine,
                (en ? "Article type: " : "Loại bài: ") + (metadata.ArticleType ?? "—"),
                (en ? "Language: " : "Ngôn ngữ: ") + (metadata.FullTextLanguage ?? "—"),
                (en ? "English keywords: " : "Từ khóa tiếng Anh: ") + (metadata.EnglishKeywords ?? "—"),
                (en ? "References:\r\n" : "Tài liệu tham khảo:\r\n") + (metadata.References ?? "—"));
    }

    private void ClearSubmissionMetadata()
    {
        _eicFeedbackText.Clear();
        _eicFeedbackText.Visible = false;
        _eicFeedbackCard.Visible = false;
        _submissionMetadataText.Clear();
        _submissionMetadataText.Visible = false;
    }

    private void UpdateEicFeedback(Models.ScreeningServerDocument document)
    {
        _eicFeedbackText.Text = document.Draft.DecisionReason ?? "";
        _eicFeedbackCard.Visible = document.Stage == "Editing" && document.Draft.Decision == "ReturnToEditor"
            && !string.IsNullOrWhiteSpace(_eicFeedbackText.Text);
        UpdateEicFeedbackHeader();
    }

    private void UpdateEicFeedbackHeader() => _eicFeedbackHeader.Text = (_eicFeedbackText.Visible ? "▼ " : "▶ ")
        + (Services.LanguageService.CurrentLanguage == "en" ? "Editor-in-Chief requested a re-check — view reason" : "Tổng biên tập yêu cầu kiểm tra lại — xem lý do");
}
