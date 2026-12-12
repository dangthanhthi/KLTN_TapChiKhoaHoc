using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanGoiTaiPhanBien
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private FileStream? _manuscriptFile, _responseFile;
    private bool _invalid, _fitting;
    private TableLayoutPanel _rows = null!;
    internal bool HasConfirmedFiles => DialogResult == DialogResult.OK && CanConfirmPackage();

    private bool SourceValid()
    {
        var s = _snapshot; var d = _draft;
        if (_invalid || !_pin.IsCurrent || s == null || d == null || s.ArticleId <= 0 || string.IsNullOrWhiteSpace(s.ArticleCode) || string.IsNullOrWhiteSpace(s.Revision)
            || s.DecisionId is null || s.DecisionId == Guid.Empty || s.SubmissionId is null || s.SubmissionId == Guid.Empty || s.SourceReviewRound <= 0 || s.TargetReviewRound != s.SourceReviewRound + 1
            || s.CleanFileId is null or <= 0 || s.ResponseFileId is null or <= 0 || s.CleanFileId == s.ResponseFileId
            || s.Files == null || s.Files.Any(f => f == null) || s.Files.Select(f => f.Key).Distinct().Count() != s.Files.Count || !RereviewPackageService.IsCurrent(s)) return false;
        var a = RereviewPackageService.GetPermissions(s);
        return a.CanView && a.CanUpload && d.AuthorsRemoved && d.MetadataRemoved && d.ResponseAnonymized && d.ContentMatched
            && s.Files.Count(f => f.Kind == "SourceManuscript" && f.Key == "source-" + s.CleanFileId && f.Size > 0) == 1
            && s.Files.Count(f => f.Kind == "SourceResponse" && f.Key == "source-" + s.ResponseFileId && f.Size > 0) == 1;
    }
    private bool CanConfirmPackage() => SourceValid() && _manuscriptFile != null && _responseFile != null;

    private void ConfigurePackageGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        if (SourceValid())
        {
            try { _manuscriptFile = OpenConfirmationFile(_draft!.ManuscriptPath, false); _responseFile = OpenConfirmationFile(_draft.ResponsePath, true); }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { ReleaseFiles(); _invalid = true; }
        }
        btnConfirm.Click += (_, _) => { if (CanConfirmPackage()) { DialogResult = DialogResult.OK; Close(); } else InvalidatePackage(); };
        AuthService.OnRoleModeChanged += InvalidatePackage; JournalApiClient.OnSessionExpired += InvalidatePackage;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidatePackage; JournalApiClient.OnSessionExpired -= InvalidatePackage; ReleaseFiles(); };
    }
    private static FileStream OpenConfirmationFile(string path, bool response)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        if (response ? ext != ".pdf" : ext is not (".pdf" or ".doc" or ".docx")) throw new ArgumentException("Unsupported file");
        var file = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
        if (file.Length is < 1 or > 31457280) { file.Dispose(); throw new ArgumentException("Invalid file size"); }
        return file;
    }
    private void ReleaseFiles() { _manuscriptFile?.Dispose(); _responseFile?.Dispose(); _manuscriptFile = _responseFile = null; }
    private void InvalidatePackage()
    {
        _invalid = true; ReleaseFiles();
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtInstructions.Clear(); lblSubtitle.Text = lblTitleValue.Text = lblRoundValue.Text = lblManuscriptValue.Text = lblResponseValue.Text = lblChecklistItems.Text = "";
            ApplyLocalizedTexts(); lblChecklistItems.Text = ""; btnConfirm.Enabled = false;
            lblNoticeText.Text = LanguageService.CurrentLanguage == "en" ? "The dossier, files or session are no longer valid. Go back, check both files and reopen confirmation."
                : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hai file rồi mở xác nhận lại.";
            ConfigureReadableConfirmation(); FitPackageContent();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void ConfigurePackageConfirmationLayout()
    {
        MinimumSize = new Size(760, 570); Size = new Size(950, 760);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = lblSubtitle.Dock = DockStyle.None; lblSubtitle.Padding = Padding.Empty;
        flpFooterButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancel);
        pnlContent.Controls.Clear(); pnlContent.AutoScroll = true; pnlContent.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlContent.Controls.Add(_rows);
        foreach (var label in PackageLabels())
        {
            label.AutoSize = true; label.UseMnemonic = false; label.MaximumSize = Size.Empty; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8);
            label.Font = new Font("Segoe UI", 11F, label == lblTitleLabel || label == lblRoundLabel || label == lblInstructionsHeader || label == lblFilesHeader || label == lblManuscriptLabel || label == lblResponseLabel || label == lblChecklistHeader ? FontStyle.Bold : FontStyle.Regular);
        }
        foreach (var label in new[] { lblNoticeText, lblTitleLabel, lblTitleValue, lblRoundLabel, lblRoundValue, lblInstructionsHeader }) AccountDialogLayout.Add(_rows, label);
        txtInstructions.Font = new Font("Segoe UI", 11F); txtInstructions.ReadOnly = true; txtInstructions.WordWrap = true; txtInstructions.ScrollBars = ScrollBars.None;
        txtInstructions.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, txtInstructions);
        foreach (var label in new[] { lblFilesHeader, lblManuscriptLabel, lblManuscriptValue, lblResponseLabel, lblResponseValue, lblChecklistHeader, lblChecklistItems }) AccountDialogLayout.Add(_rows, label);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, lblSubtitle, pnlFooter, btnConfirm, btnCancel);
        _rows.SizeChanged += (_, _) => FitPackageContent(); Resize += (_, _) => FitPackageContent(); ActiveControl = btnCancel;
        Shown += (_, _) => { FitPackageContent(); ActiveControl = btnCancel; pnlContent.AutoScrollPosition = Point.Empty; };
    }
    private Label[] PackageLabels() => new[] { lblNoticeText, lblTitleLabel, lblTitleValue, lblRoundLabel, lblRoundValue, lblInstructionsHeader, lblFilesHeader, lblManuscriptLabel, lblManuscriptValue, lblResponseLabel, lblResponseValue, lblChecklistHeader, lblChecklistItems };
    private void FitPackageContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in PackageLabels()) label.MaximumSize = new Size(width, 0);
            txtInstructions.Height = Math.Max(EditorialDialogLayout.Px(this, 80), TextRenderer.MeasureText(txtInstructions.Text.Length == 0 ? " " : txtInstructions.Text, txtInstructions.Font,
                new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        }
        finally { _fitting = false; }
    }
}
