using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanRutBai
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly Label _context = new(), _versionInfo = new();
    private FileStream? _evidenceStream;
    private TableLayoutPanel _rows = null!;
    private bool _invalid, _fitting;
    private static bool SameBasis(WithdrawalBasis? a, WithdrawalBasis? b) => a == null || b == null ? a == b
        : a.Authors != null && b.Authors != null && (a with { Authors = b.Authors }) == b && a.Authors.SequenceEqual(b.Authors);
    private static bool SameVersion(WithdrawalVersion? a, WithdrawalVersion? b) => a == null || b == null ? a == b
        : (a with { Basis = b.Basis }) == b && SameBasis(a.Basis, b.Basis);
    private static bool ValidEvidence(WithdrawalEvidence? e) => e != null && e.Id != Guid.Empty && e.Key == "evidence-" + e.Id.ToString("N")
        && !string.IsNullOrWhiteSpace(e.Name) && Path.GetExtension(e.Name).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
        && e.Size is >= 5 and <= 30 * 1024 * 1024 && e.Hash?.Length == 64 && e.Hash.All(Uri.IsHexDigit);
    private bool CanConfirmWithdrawal(bool requireHeldPdf = true)
    {
        var s = _snapshot; var d = _draft; var b = TargetBasis;
        if (_invalid || !_pin.IsCurrent || s == null || _sourceSnapshot == null || d == null || b == null || s.Basis == null
            || s.ArticleId <= 0 || string.IsNullOrWhiteSpace(s.ArticleCode) || string.IsNullOrWhiteSpace(s.Revision)
            || !WithdrawalService.GetPermissions(s).CanView || !WithdrawalService.Permitted(s, d.Action)
            || s.ArticleStatus is "Đã xuất bản" or "Đã phát hành" or "Đã rút" || !d.RequestReviewed || d.Note?.Trim().Length is not (>= 10 and <= 2000)
            || d.ConsentNote?.Length > 2000 || d.AuthorMessage?.Length > 2000 || !SameBasis(s.Basis, _sourceSnapshot.Basis) || !SameVersion(s.Version, _sourceSnapshot.Version)
            || _sourceSnapshot.Requests == null || !s.Requests.SequenceEqual(_sourceSnapshot.Requests)
            || b.RequestId == Guid.Empty || b.RequestId != s.Basis.RequestId || b.RequestedBy <= 0 || string.IsNullOrWhiteSpace(b.SourceRevision) || string.IsNullOrWhiteSpace(b.Reason)
            || b.Authors.Count == 0 || b.Authors.Any(a => a == null || string.IsNullOrWhiteSpace(a.Name) || string.IsNullOrWhiteSpace(a.Email))
            || b.Authors.Count(a => a.UserId == b.RequestedBy) != 1 || b.Authors.Count(a => a.Primary) != 1
            || s.Requests.Any(r => r == null) || s.Requests.Select(r => r.Id).Distinct().Count() != s.Requests.Count
            || !s.Requests.Any(r => r.Id == s.Basis.RequestId && r.State == "Pending" && r.RequestedBy == s.Basis.RequestedBy && r.Reason == s.Basis.Reason && r.AtUtc == s.Basis.RequestedUtc)) return false;
        bool editing = s.Stage is "Preparing" or "Editing" or "Returned";
        if (d.Action == "Save")
        {
            if (!editing || string.IsNullOrWhiteSpace(b.Title) || d.ConsentStatus is not ("AllAgreed" or "Incomplete" or "Disputed")
                || d.Recommendation is not ("ApproveWithdrawal" or "RejectWithdrawal") || d.ConsentNote?.Trim().Length is not (>= 20 and <= 2000)) return false;
            if (!string.IsNullOrWhiteSpace(d.EvidencePath)) return !requireHeldPdf || _evidenceStream?.CanRead == true;
            return s.Version != null && s.Version.Id != Guid.Empty && s.Version.Number > 0 && s.Version.Basis?.RequestId == b.RequestId && ValidEvidence(s.Version.Evidence)
                && s.History.Any(v => SameVersion(v, s.Version));
        }
        var v = s.Version;
        if (v == null || v.Id == Guid.Empty || v.Number <= 0 || v.EditorId <= 0 || string.IsNullOrWhiteSpace(v.EditorName) || v.Basis == null
            || v.State != s.Stage || !ValidEvidence(v.Evidence) || !string.IsNullOrWhiteSpace(d.EvidencePath)
            || s.History.Any(h => h == null) || !s.History.Any(h => SameVersion(h, v)) || _sourceSnapshot.History == null || !_sourceSnapshot.History.Any(h => SameVersion(h, v))
            || v.ConsentStatus is not ("AllAgreed" or "Incomplete" or "Disputed") || v.Recommendation is not ("ApproveWithdrawal" or "RejectWithdrawal")
            || v.ConsentNote?.Trim().Length is not (>= 20 and <= 2000) || d.ConsentStatus != v.ConsentStatus || d.Recommendation != v.Recommendation || d.ConsentNote != v.ConsentNote) return false;
        if (d.Action != "Return" && !SameBasis(s.Basis, v.Basis)) return false;
        return d.Action switch
        {
            "Submit" => s.Stage is "Editing" or "Returned" && (v.Recommendation != "ApproveWithdrawal" || v.ConsentStatus == "AllAgreed"),
            "Return" => s.Stage == "PendingEic",
            "Approve" => s.Stage == "PendingEic" && v.ConsentStatus == "AllAgreed" && d.AuthorMessage?.Trim().Length is >= 10 and <= 2000,
            "Reject" => s.Stage == "PendingEic" && d.AuthorMessage?.Trim().Length is >= 10 and <= 2000,
            _ => false
        };
    }
    private void HoldEvidence()
    {
        if (_draft?.Action != "Save" || string.IsNullOrWhiteSpace(_draft.EvidencePath)) return;
        try
        {
            if (!Path.GetExtension(_draft.EvidencePath).Equals(".pdf", StringComparison.OrdinalIgnoreCase)) return;
            var stream = new FileStream(_draft.EvidencePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            _evidenceStream = stream;
            Span<byte> header = stackalloc byte[5];
            if (stream.Length is < 5 or > 30 * 1024 * 1024 || stream.Read(header) != 5 || !header.SequenceEqual("%PDF-"u8)) { ReleaseEvidence(); return; }
            stream.Position = 0;
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { ReleaseEvidence(); }
    }
    private void ReleaseEvidence() => Interlocked.Exchange(ref _evidenceStream, null)?.Dispose();
    private void ConfigureWithdrawalConfirmationGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirmWithdrawal()) { DialogResult = DialogResult.OK; Close(); } else InvalidateWithdrawal(); };
        AuthService.OnRoleModeChanged += InvalidateWithdrawal; JournalApiClient.OnSessionExpired += InvalidateWithdrawal;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateWithdrawal; JournalApiClient.OnSessionExpired -= InvalidateWithdrawal; };
    }
    private void InvalidateWithdrawal()
    {
        _invalid = true; ReleaseEvidence();
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            foreach (var text in new[] { txtRequestReason, txtConsentNote, txtNote, txtAuthorMessage }) text.Clear(); dgvAuthors.Rows.Clear();
            foreach (var label in new[] { lblArticleTitle, lblArticleCodeAndStatus, _context, _versionInfo, lblMetaRequestedByValue, lblMetaRequestedTimeValue, lblMetaConsentStatusValue, lblMetaRecommendationValue, lblMetaEvidenceFileValue, lblConsequenceText }) label.Text = "";
            txtAuthorMessage.Visible = lblAuthorMessageTitle.Visible = false; btnConfirm.Enabled = false;
            bool en = LanguageService.CurrentLanguage == "en"; Text = lblDialogTitle.Text = en ? "Confirm withdrawal action" : "Xác nhận yêu cầu rút bài";
            lblNotice.Text = en ? "The request, evidence, action or session is not valid. Go back and reopen confirmation." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hồ sơ rồi mở xác nhận lại.";
            btnConfirm.Text = en ? "Confirm" : "Xác nhận"; btnCancelAction.Text = en ? "Back" : "Quay lại"; StyleWithdrawalAction(); FitWithdrawalContent();
        }
        if (IsHandleCreated && InvokeRequired) { try { BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private void StyleWithdrawalAction()
    {
        AccountDialogLayout.Button(btnConfirm, true); AccountDialogLayout.Button(btnCancelAction);
        if (btnConfirm.Enabled && _draft?.Action == "Approve")
        {
            btnConfirm.BackColor = Color.FromArgb(220, 38, 38); btnConfirm.ForeColor = Color.White; btnConfirm.FlatAppearance.BorderColor = btnConfirm.BackColor;
            btnConfirm.FlatAppearance.MouseOverBackColor = Color.FromArgb(185, 28, 28); btnConfirm.FlatAppearance.MouseDownBackColor = Color.FromArgb(153, 27, 27);
        }
        else { btnConfirm.FlatAppearance.MouseOverBackColor = ButtonPalette.PrimaryHover; btnConfirm.FlatAppearance.MouseDownBackColor = ButtonPalette.PrimaryPressed; }
    }
    private void ConfigureWithdrawalConfirmationLayout()
    {
        MinimumSize = new Size(800, 600); Size = new Size(1120, 820);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = DockStyle.None; flpHeaderBadges.Visible = false; pnlHeader.Controls.Add(_context);
        flpButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancelAction);
        pnlBody.Padding = Padding.Empty; pnlScroll.Controls.Clear(); pnlScroll.AutoScroll = true; pnlScroll.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlScroll.Controls.Add(_rows);
        var bold = new[] { lblArticleTitle, lblRequestCardTitle, lblMetaRequestedByTitle, lblMetaRequestedTimeTitle, lblMetaReasonTitle, lblAuthorsTitle, lblEvaluationCardTitle, lblMetaConsentStatusTitle, lblMetaRecommendationTitle, lblMetaEvidenceFileTitle, lblMetaConsentNoteTitle, lblNoteTitle, lblAuthorMessageTitle, lblConsequenceTitle };
        foreach (var label in WithdrawalLabels())
        {
            label.Font = new Font("Segoe UI", 11F, bold.Contains(label) ? FontStyle.Bold : FontStyle.Regular); label.AutoSize = true; label.MaximumSize = Size.Empty; label.UseMnemonic = false; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8);
        }
        foreach (var text in new[] { txtRequestReason, txtConsentNote, txtNote, txtAuthorMessage }) { text.Font = new Font("Segoe UI", 11F); text.ReadOnly = true; text.Multiline = true; text.WordWrap = true; text.ScrollBars = ScrollBars.None; text.Margin = new Padding(0, 0, 0, 12); }
        txtAuthorMessage.BackColor = System.Drawing.Color.FromArgb(248, 250, 252);
        foreach (var control in new Control[] { lblNotice, lblArticleTitle, lblArticleCodeAndStatus, lblRequestCardTitle, lblMetaRequestedByTitle, lblMetaRequestedByValue, lblMetaRequestedTimeTitle, lblMetaRequestedTimeValue, lblMetaReasonTitle, txtRequestReason, lblAuthorsTitle, dgvAuthors, lblEvaluationCardTitle, _versionInfo, lblMetaConsentStatusTitle, lblMetaConsentStatusValue, lblMetaRecommendationTitle, lblMetaRecommendationValue, lblMetaEvidenceFileTitle, lblMetaEvidenceFileValue, lblMetaConsentNoteTitle, txtConsentNote, lblNoteTitle, txtNote, lblAuthorMessageTitle, txtAuthorMessage, lblConsequenceTitle, lblConsequenceText }) AccountDialogLayout.Add(_rows, control);
        dgvAuthors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; dgvAuthors.RowHeadersVisible = false; dgvAuthors.Font = new Font("Segoe UI", 11F);
        dgvAuthors.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); dgvAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; dgvAuthors.ColumnHeadersHeight = EditorialDialogLayout.Px(this, 44);
        dgvAuthors.DefaultCellStyle.WrapMode = DataGridViewTriState.True; dgvAuthors.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; dgvAuthors.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 48);
        foreach (DataGridViewColumn column in dgvAuthors.Columns) column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colAuthorName.Width = EditorialDialogLayout.Px(this, 290); colAuthorEmail.Width = EditorialDialogLayout.Px(this, 360); colAuthorRole.Width = EditorialDialogLayout.Px(this, 160); colAuthorName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colAuthorName.MinimumWidth = EditorialDialogLayout.Px(this, 240);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, _context, pnlFooter, btnConfirm, btnCancelAction);
        Resize += (_, _) => { StyleWithdrawalAction(); FitWithdrawalContent(); }; _rows.SizeChanged += (_, _) => FitWithdrawalContent(); btnConfirm.TextChanged += (_, _) => StyleWithdrawalAction();
        Shown += (_, _) => { StyleWithdrawalAction(); FitWithdrawalContent(); dgvAuthors.ClearSelection(); dgvAuthors.CurrentCell = null; ActiveControl = btnCancelAction; pnlScroll.AutoScrollPosition = Point.Empty; }; ActiveControl = btnCancelAction;
    }
    private Label[] WithdrawalLabels() => new[] { lblNotice, lblArticleTitle, lblArticleCodeAndStatus, lblRequestCardTitle, lblMetaRequestedByTitle, lblMetaRequestedByValue, lblMetaRequestedTimeTitle, lblMetaRequestedTimeValue, lblMetaReasonTitle, lblAuthorsTitle, lblEvaluationCardTitle, _versionInfo, lblMetaConsentStatusTitle, lblMetaConsentStatusValue, lblMetaRecommendationTitle, lblMetaRecommendationValue, lblMetaEvidenceFileTitle, lblMetaEvidenceFileValue, lblMetaConsentNoteTitle, lblNoteTitle, lblAuthorMessageTitle, lblConsequenceTitle, lblConsequenceText };
    private void FitWithdrawalContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in WithdrawalLabels()) label.MaximumSize = new Size(width, 0);
            if (!_invalid && _snapshot != null) _context.Text = _snapshot.ArticleCode;
            foreach (var text in new[] { txtRequestReason, txtConsentNote, txtNote, txtAuthorMessage }) text.Height = Math.Max(EditorialDialogLayout.Px(this, 70), TextRenderer.MeasureText(string.IsNullOrEmpty(text.Text) ? " " : text.Text, text.Font,
                new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
            dgvAuthors.Height = dgvAuthors.ColumnHeadersHeight + dgvAuthors.Rows.Cast<DataGridViewRow>().Take(6).Sum(r => r.Height) + EditorialDialogLayout.Px(this, 24);
        }
        finally { _fitting = false; }
    }
}
