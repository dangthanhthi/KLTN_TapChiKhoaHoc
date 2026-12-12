using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanKiemTraBanSua : Form
{
    private readonly RevisionIntakeSnapshot? _snapshot;
    private readonly RevisionIntakeDraft? _draft;
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private bool _invalid, _fitting;
    private TableLayoutPanel _rows = null!;

    public FrmXacNhanKiemTraBanSua() : this(null, null) { }
    // Older callers without a dossier cannot authorize a save.
    public FrmXacNhanKiemTraBanSua(string articleCode, int revisionNumber, RevisionIntakeDraft draft) : this(null, draft) { }

    public FrmXacNhanKiemTraBanSua(RevisionIntakeSnapshot? snapshot, RevisionIntakeDraft? draft)
    {
        _snapshot = snapshot; _draft = draft;
        InitializeComponent();
        if (DesignMode || System.ComponentModel.LicenseManager.UsageMode == System.ComponentModel.LicenseUsageMode.Designtime || QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        ConfigureLayout();
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirm()) { DialogResult = DialogResult.OK; Close(); } else InvalidateSource(); };
        LanguageService.OnLanguageChanged += ApplyLocalizedTexts;
        AuthService.OnRoleModeChanged += InvalidateSource;
        JournalApiClient.OnSessionExpired += InvalidateSource;
        Disposed += (_, _) => { LanguageService.OnLanguageChanged -= ApplyLocalizedTexts; AuthService.OnRoleModeChanged -= InvalidateSource; JournalApiClient.OnSessionExpired -= InvalidateSource; };
        ApplyLocalizedTexts();
    }

    private bool CanConfirm()
    {
        var s = _snapshot; var d = _draft;
        if (_invalid || !_pin.IsCurrent || s == null || d == null || s.ArticleId <= 0 || s.SubmissionId is null || s.SubmissionId == Guid.Empty
            || s.RevisionNumber <= 0 || s.SourceReviewRound <= 0 || string.IsNullOrWhiteSpace(s.ArticleCode) || string.IsNullOrWhiteSpace(s.Revision)
            || s.MissingItems == null || s.MissingItems.Count != 0 || !RevisionIntakeService.IsCurrent(s)) return false;
        var access = RevisionIntakeService.GetPermissions(s);
        return access.CanView && access.CanSaveCheck && d.Outcome is "Complete" or "NeedsSupplement" or "NeedsEicClarification"
            && (d.Findings?.Trim().Length is >= 10 and <= 4000)
            && (d.Outcome != "Complete" || d.FilesChecked && d.ResponseChecked && d.CommentsCompared);
    }

    private void InvalidateSource()
    {
        _invalid = true;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtFindingsPreview.Clear(); lblOutcomeValue.Text = lblChecklistValue.Text = lblSubtitle.Text = "";
            btnConfirm.Enabled = false; ApplyLabels();
            lblNoticeText.Text = LanguageService.CurrentLanguage == "en" ? "The dossier or session is not valid for saving. Go back and reopen it." : "Chưa thể lưu với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hồ sơ rồi mở xác nhận lại.";
            FitContent();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }

    private void ApplyLocalizedTexts()
    {
        if (!CanConfirm()) { InvalidateSource(); return; }
        ApplyLabels(); bool en = LanguageService.CurrentLanguage == "en";
        lblSubtitle.Text = en ? $"Article: {_snapshot!.ArticleCode} · Revision {_snapshot.RevisionNumber} · Source round {_snapshot.SourceReviewRound}"
            : $"Bài: {_snapshot!.ArticleCode} · Bản sửa {_snapshot.RevisionNumber} · Nhận xét vòng {_snapshot.SourceReviewRound}";
        lblOutcomeValue.Text = (_draft!.Outcome, en) switch {
            ("Complete", true) => "Fully addressed", ("Complete", false) => "Đã đối chiếu đủ nội dung",
            ("NeedsSupplement", true) => "Needs supplement", ("NeedsSupplement", false) => "Yêu cầu bổ sung",
            ("NeedsEicClarification", true) => "Needs Editor-in-Chief clarification", _ => "Cần Tổng biên tập làm rõ" };
        var items = new List<string>();
        if (_draft.FilesChecked) items.Add(en ? "Revision files" : "File bản đã sửa");
        if (_draft.ResponseChecked) items.Add(en ? "Author response" : "Bản giải trình");
        if (_draft.CommentsCompared) items.Add(en ? "Review comments compared" : "Đối chiếu nhận xét");
        lblChecklistValue.Text = items.Count == 0 ? (en ? "No items confirmed" : "Chưa xác nhận mục nào") : string.Join(" · ", items);
        txtFindingsPreview.Text = _draft.Findings;
        lblNoticeText.Text = en ? "Saves the internal check note. This does not submit the dossier to the Editor-in-Chief or send it to reviewers."
            : "Chỉ lưu kết quả kiểm tra. Chưa trình Tổng biên tập, chưa gửi người phản biện.";
        btnConfirm.Enabled = true; FitContent();
    }

    private void ApplyLabels()
    {
        bool en = LanguageService.CurrentLanguage == "en";
        Text = en ? "Confirm revision check" : "Xác nhận kiểm tra bản sửa";
        lblDialogTitle.Text = en ? "Save revision check" : "Lưu kết quả kiểm tra bản sửa";
        lblOutcomeTitle.Text = en ? "Outcome" : "Kết quả kiểm tra";
        lblChecklistTitle.Text = en ? "Confirmed items" : "Nội dung đã kiểm tra";
        lblFindingsHeader.Text = en ? "Detailed findings" : "Nhận xét khi kiểm tra";
        btnConfirm.Text = en ? "Save check" : "Lưu kết quả kiểm tra"; btnCancel.Text = en ? "Back" : "Quay lại";
        AccountDialogLayout.Button(btnConfirm, true); AccountDialogLayout.Button(btnCancel);
    }

    private void ConfigureLayout()
    {
        MinimumSize = new Size(760, 570); Size = new Size(950, 760);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty;
        lblDialogTitle.Dock = lblSubtitle.Dock = DockStyle.None; lblSubtitle.Padding = Padding.Empty;
        flpFooterButtons.Visible = false; pnlFooter.Padding = Padding.Empty;
        pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancel);
        pnlContent.Controls.Clear(); pnlContent.AutoScroll = true; pnlContent.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlContent.Controls.Add(_rows);
        foreach (var label in new[] { lblNoticeText, lblOutcomeTitle, lblOutcomeValue, lblChecklistTitle, lblChecklistValue, lblFindingsHeader })
        {
            label.AutoSize = true; label.MaximumSize = Size.Empty; label.Padding = Padding.Empty;
            label.Font = new Font("Segoe UI", 11F, label == lblOutcomeTitle || label == lblChecklistTitle || label == lblFindingsHeader ? FontStyle.Bold : FontStyle.Regular);
            label.Margin = new Padding(0, 4, 0, 8); AccountDialogLayout.Add(_rows, label);
        }
        txtFindingsPreview.Font = new Font("Segoe UI", 11F); txtFindingsPreview.ReadOnly = true; txtFindingsPreview.WordWrap = true;
        txtFindingsPreview.ScrollBars = ScrollBars.None; txtFindingsPreview.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, txtFindingsPreview);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, lblSubtitle, pnlFooter, btnConfirm, btnCancel);
        _rows.SizeChanged += (_, _) => FitContent(); Resize += (_, _) => FitContent(); ActiveControl = btnCancel;
        Shown += (_, _) => { FitContent(); ActiveControl = btnCancel; pnlContent.AutoScrollPosition = Point.Empty; };
    }

    private void FitContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in new[] { lblNoticeText, lblOutcomeTitle, lblOutcomeValue, lblChecklistTitle, lblChecklistValue, lblFindingsHeader }) label.MaximumSize = new Size(width, 0);
            txtFindingsPreview.Height = Math.Max(EditorialDialogLayout.Px(this, 80), TextRenderer.MeasureText(txtFindingsPreview.Text.Length == 0 ? " " : txtFindingsPreview.Text,
                txtFindingsPreview.Font, new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        }
        finally { _fitting = false; }
    }
}
