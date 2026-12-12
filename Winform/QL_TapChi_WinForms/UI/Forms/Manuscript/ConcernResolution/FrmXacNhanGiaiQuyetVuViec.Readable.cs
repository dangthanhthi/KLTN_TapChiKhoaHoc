using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanGiaiQuyetVuViec
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly Label _context = new(), _versionInfo = new();
    private readonly TextBox _intakeReport = new(), _intakeVerification = new(), _processText = new(), _responseText = new(), _findingsText = new(), _noteText = new(), _authorText = new();
    private readonly Label _reportTitle = new(), _verificationTitle = new();
    private TableLayoutPanel _rows = null!;
    private FileStream? _evidenceStream;
    private bool _invalid, _fitting;
    private static string Stamp(object? value) => JsonSerializer.Serialize(value);
    private static ConcernSource? CopySource(ConcernSource? s) => s == null ? null : s with { Authors = s.Authors?.ToArray()!, Decisions = s.Decisions?.ToArray()! };
    private static ConcernVersion? CopyIntake(ConcernVersion? v) => v == null ? null : v with { Source = CopySource(v.Source)!, ImplicatedIds = v.ImplicatedIds?.ToArray()!, ImplicatedPeople = v.ImplicatedPeople?.ToArray() };
    private static ConcernResolutionBasis? CopyBasis(ConcernResolutionBasis? b) => b == null ? null : b with { Source = CopySource(b.Source)!, Intake = CopyIntake(b.Intake)!, Tasks = b.Tasks?.ToArray()! };
    private static ConcernResolutionVersion? CopyVersion(ConcernResolutionVersion? v) => v == null ? null : v with { Basis = CopyBasis(v.Basis)! };
    private static ConcernResolutionSnapshot? CopySnapshot(ConcernResolutionSnapshot? s) => s == null ? null : s with {
        Basis = CopyBasis(s.Basis)!, Version = CopyVersion(s.Version), History = s.History?.Select(v => CopyVersion(v)!).ToArray()!,
        Actions = s.Actions?.Select(a => a == null ? null! : a with { Version = CopyVersion(a.Version)! }).ToArray()!, Authorities = s.Authorities?.ToArray()! };
    private static bool ValidText(string? value, int min, int max) => value?.Trim().Length >= min && value.Trim().Length <= max;
    private static bool ValidEvidence(ConcernEvidence? e, string prefix) => e != null && e.Id != Guid.Empty && e.Key == prefix + e.Id.ToString("N")
        && !string.IsNullOrWhiteSpace(e.Name) && Path.GetExtension(e.Name).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
        && e.Size is >= 5 and <= 30 * 1024 * 1024 && e.Hash?.Length == 64 && e.Hash.All(Uri.IsHexDigit);
    private static bool ValidSource(ConcernSource? s, int articleId) => s != null && s.ArticleId == articleId && !string.IsNullOrWhiteSpace(s.Revision) && !string.IsNullOrWhiteSpace(s.ArticleStatus)
        && s.Authors != null && s.Authors.All(p => p != null && p.Id > 0) && s.Authors.Select(p => p.Id).Distinct().Count() == s.Authors.Count
        && s.Decisions != null && s.Decisions.All(d => d != null && d.Id != Guid.Empty && d.ActorId > 0) && s.Decisions.Select(d => d.Id).Distinct().Count() == s.Decisions.Count;
    private static bool ValidBasis(ConcernResolutionBasis? b, int articleId) => b != null && ValidSource(b.Source, articleId) && !string.IsNullOrWhiteSpace(b.Revision)
        && b.Intake != null && b.Intake.Id != Guid.Empty && b.Intake.CaseId != Guid.Empty && b.Intake.Number > 0 && b.Intake.EditorId > 0 && b.Intake.AuthorityId > 0
        && b.Intake.Type is "Appeal" or "Conflict" or "Ethics" && ValidSource(b.Intake.Source, articleId) && ValidEvidence(b.Intake.Evidence, "evidence-")
        && b.Intake.ImplicatedIds != null && b.Intake.ImplicatedIds.All(i => i > 0) && b.Intake.ImplicatedIds.Distinct().Count() == b.Intake.ImplicatedIds.Count
        && b.Tasks != null && b.Tasks.All(t => t != null && t.Id > 0 && t.ReviewerId > 0 && !string.IsNullOrWhiteSpace(t.State)) && b.Tasks.Select(t => t.Id).Distinct().Count() == b.Tasks.Count;
    private bool CanConfirmResolution(bool requireHeldPdf = true)
    {
        var s = _snapshot; var d = _draft; var b = TargetBasis;
        if (_invalid || !_pin.IsCurrent || s == null || d == null || _sourceSnapshot == null || Stamp(_sourceSnapshot) != _sourceStamp || Stamp(s) != _copyStamp
            || s.ArticleId <= 0 || string.IsNullOrWhiteSpace(s.ArticleCode) || string.IsNullOrWhiteSpace(s.Revision) || !ValidBasis(s.Basis, s.ArticleId) || !ValidBasis(b, s.ArticleId)
            || !ConcernResolutionService.GetPermissions(s).CanView || !ConcernResolutionService.Permitted(s, d.Action) || !d.Acknowledged || !ValidText(d.Note, 10, 4000)
            || !ValidText(d.ProcessBasis, 0, 4000) || !ValidText(d.ResponseNote, 0, 4000) || !ValidText(d.Findings, 0, 4000) || !ValidText(d.AuthorMessage, 0, 4000)
            || s.History == null || s.History.Any(v => v == null || v.Id == Guid.Empty || v.Basis?.Source?.ArticleId != s.ArticleId) || s.History.Select(v => v.Id).Distinct().Count() != s.History.Count
            || s.Actions == null || s.Actions.Any(a => a == null || a.Version == null || a.Version.Basis?.Source?.ArticleId != s.ArticleId)
            || s.Authorities == null || s.Authorities.Any(a => a == null || a.Id <= 0 || string.IsNullOrWhiteSpace(a.Name) || string.IsNullOrWhiteSpace(a.Email)) || s.Authorities.Select(a => a.Id).Distinct().Count() != s.Authorities.Count
            || s.Basis.Intake.ImplicatedIds.Contains(s.ActorId ?? 0)) return false;
        var v = s.Version;
        if (v != null && (v.Id == Guid.Empty || v.CaseId != s.Basis.Intake.CaseId || v.CaseId != v.Basis.Intake.CaseId || v.Number <= 0 || v.EditorId <= 0 || v.AuthorityId <= 0
            || v.State != s.Stage || !s.History.Any(h => Stamp(h) == Stamp(v)) || !ValidEvidence(v.Evidence, "resolution-"))) return false;
        if (d.Action == "Return") return v != null && s.Stage == "PendingAuthority" && v.AuthorityId == s.ActorId && string.IsNullOrWhiteSpace(d.EvidencePath);
        if (s.Basis.Intake.State != "AwaitingIndependentResolution" || s.Basis.Source.ArticleStatus is "Đã xuất bản" or "Đã phát hành" or "Đã rút") return false;
        if (d.Action != "Save" && (v == null || Stamp(v.Basis) != Stamp(s.Basis) || !string.IsNullOrWhiteSpace(d.EvidencePath))) return false;
        int authorityId = d.Action == "Save" ? d.AuthorityId : v!.AuthorityId;
        Guid? decisionId = d.Action == "Save" ? d.ReconsiderDecisionId : v!.ReconsiderDecisionId;
        var authority = s.Authorities.SingleOrDefault(a => a.Id == authorityId);
        var decision = b!.Source.Decisions.FirstOrDefault(x => x.Id == decisionId);
        if (authority == null || b.Intake.ImplicatedIds.Contains(authorityId) || b.Source.Authors.Any(a => a.Id == authorityId || string.Equals(a.Email, authority.Email, StringComparison.OrdinalIgnoreCase))
            || b.Tasks.Any(t => t.ReviewerId == authorityId) || string.Equals(b.Intake.Contact?.Trim(), authority.Email, StringComparison.OrdinalIgnoreCase) || decision?.ActorId == authorityId) return false;
        if (b.Intake.Type == "Appeal" && (decisionId != b.Intake.DecisionId || decision == null || b.Source.Decisions.FirstOrDefault()?.Id != decisionId
            || b.Intake.Source.Decisions.FirstOrDefault(x => x.Id == decisionId)?.Hash != decision.Hash || decision.Hash?.Length != 64 || !decision.Hash.All(Uri.IsHexDigit))) return false;
        if (d.Action == "Save")
        {
            if (s.Stage is not ("Preparing" or "Editing" or "Returned" or "FollowUp") || v == null && s.Stage != "Preparing" || b.Intake.EditorId != s.ActorId || string.IsNullOrWhiteSpace(b.Source.Title)
                || !ValidText(d.ProcessBasis, 20, 4000) || !ValidText(d.ResponseNote, 20, 4000) || !ValidText(d.Findings, 20, 4000)
                || d.ResponseState is not ("Received" or "NotApplicableByPolicy" or "Pending") || d.Finding is not ("NoViolation" or "AppealReviewed" or "RemedyVerified" or "ViolationConfirmed" or "Unresolved")
                || !ConcernResolutionService.GetAllowedOutcomes(b, d.ResponseState, d.Finding, d.ReconsiderDecisionId).Contains(d.ProposedOutcome)
                || d.ProposedOutcome == "ReopenDecision" && (decision == null || b.Source.Decisions.FirstOrDefault()?.Id != decisionId)
                || d.Finding == "NoViolation" && s.History.Any(h => h.Finding == "ViolationConfirmed" && h.DeciderId != null)) return false;
            bool newFile = !string.IsNullOrWhiteSpace(d.EvidencePath);
            if (v != null && (d.ResponseState != v.ResponseState || d.Finding != v.Finding || d.AuthorityId != v.AuthorityId) && !newFile) return false;
            return newFile ? !requireHeldPdf || _evidenceStream?.CanRead == true : v != null && ValidEvidence(v.Evidence, "resolution-");
        }
        if (d.Action == "Submit") return s.Stage is "Editing" or "Returned" or "FollowUp" && v!.EditorId == s.ActorId
            && d.AuthorityId == v.AuthorityId && d.ProcessBasis == v.ProcessBasis && d.ResponseState == v.ResponseState && d.ResponseNote == v.ResponseNote
            && d.Finding == v.Finding && d.Findings == v.Findings && d.ProposedOutcome == v.ProposedOutcome && d.ReconsiderDecisionId == v.ReconsiderDecisionId;
        return d.Action == "Decide" && s.Stage == "PendingAuthority" && v!.AuthorityId == s.ActorId && ValidText(d.AuthorMessage, 10, 4000)
            && ConcernResolutionService.GetAllowedOutcomes(v).Contains(d.DecisionOutcome);
    }
    private void HoldEvidence()
    {
        if (_draft?.Action != "Save" || string.IsNullOrWhiteSpace(_draft.EvidencePath)) return;
        try {
            if (!Path.GetExtension(_draft.EvidencePath).Equals(".pdf", StringComparison.OrdinalIgnoreCase)) return;
            _evidenceStream = new FileStream(_draft.EvidencePath, FileMode.Open, FileAccess.Read, FileShare.Read); Span<byte> header = stackalloc byte[5];
            if (_evidenceStream.Length is < 5 or > 30 * 1024 * 1024 || _evidenceStream.Read(header) != 5 || !header.SequenceEqual("%PDF-"u8)) { ReleaseEvidence(); return; } _evidenceStream.Position = 0;
        } catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { ReleaseEvidence(); }
    }
    private void ReleaseEvidence() => Interlocked.Exchange(ref _evidenceStream, null)?.Dispose();
    private void ConfigureResolutionGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        btnConfirm.Click += (_, _) => { if (CanConfirmResolution()) { DialogResult = DialogResult.OK; Close(); } else InvalidateResolution(); };
        AuthService.OnRoleModeChanged += InvalidateResolution; JournalApiClient.OnSessionExpired += InvalidateResolution;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateResolution; JournalApiClient.OnSessionExpired -= InvalidateResolution; };
    }
    private void InvalidateResolution()
    {
        _invalid = true; ReleaseEvidence();
        void Clear() {
            if (IsDisposed || Disposing) return;
            foreach (var text in ResolutionTexts()) text.Clear();
            foreach (var label in ResolutionLabels()) label.Text = "";
            bool en = LanguageService.CurrentLanguage == "en"; Text = lblTitle.Text = en ? "Confirm resolution action" : "Xác nhận xử lý phản ánh";
            lblSubtitle.Text = en ? "The dossier, action, evidence or session is not valid. Go back and reopen confirmation." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hồ sơ rồi mở xác nhận lại.";
            btnConfirm.Enabled = false; btnConfirm.Text = en ? "Confirm" : "Xác nhận"; btnCancelAction.Text = en ? "Back" : "Quay lại"; StyleResolutionAction(); FitResolutionContent();
        }
        if (IsHandleCreated && InvokeRequired) { try { BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private TextBox[] ResolutionTexts() => [_intakeReport, _intakeVerification, _processText, _responseText, _findingsText, _noteText, _authorText];
    private Label[] ResolutionLabels() => [_context, _versionInfo, lblSubtitle, lblArticleTitle, lblArticleCodeAndStatus, lblIntakeBasisCardTitle, lblMetaTypeTitle, lblMetaTypeValue, lblMetaReporterTitle, lblMetaReporterValue, lblMetaContactTitle, lblMetaContactValue, lblMetaAppealedDecTitle, lblMetaAppealedDecValue, lblMetaImplicatedTitle, lblMetaImplicatedValue, lblMetaB1AssessmentTitle, lblMetaB1AssessmentValue, lblMetaB1EvidenceTitle, lblMetaB1EvidenceValue, _reportTitle, _verificationTitle, lblVerificationCardTitle, lblMetaAuthorityTitle, lblMetaAuthorityValue, lblMetaProcessBasisTitle, lblMetaResponseStateTitle, lblMetaResponseStateValue, lblMetaResponseNoteTitle, lblMetaFindingTitle, lblMetaFindingValue, lblMetaFindingsTitle, lblMetaProposedOutcomeTitle, lblMetaProposedOutcomeValue, lblMetaB2EvidenceTitle, lblMetaB2EvidenceValue, lblActionCardTitle, lblMetaActionNameTitle, lblMetaActionNameValue, lblMetaNoteTitle, lblMetaDecisionOutcomeTitle, lblMetaDecisionOutcomeValue, lblMetaAuthorMessageTitle, lblConsequenceTitle, lblConsequenceText, lblConsequenceNotice];
    private void StyleResolutionAction()
    {
        bool danger = _draft?.Action == "Decide" && _draft.DecisionOutcome == "RejectForViolation";
        bool success = false;
        AccountDialogLayout.Button(btnCancelAction); AccountDialogLayout.Button(btnConfirm, true, danger);
        if (success && btnConfirm.Enabled) { btnConfirm.BackColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary; btnConfirm.FlatAppearance.BorderColor = btnConfirm.BackColor; }
        btnConfirm.FlatAppearance.MouseOverBackColor = danger ? Color.FromArgb(185, 28, 28) : success ? Color.FromArgb(22, 101, 52) : ButtonPalette.PrimaryHover;
        btnConfirm.FlatAppearance.MouseDownBackColor = danger ? Color.FromArgb(153, 27, 27) : success ? Color.FromArgb(20, 83, 45) : ButtonPalette.PrimaryPressed;
    }
    private void ConfigureResolutionLayout()
    {
        MinimumSize = new Size(800, 600); Size = new Size(1120, 820);
        pnlHeader.AutoSize = pnlFooter.AutoSize = false; pnlHeader.Padding = pnlFooter.Padding = Padding.Empty;
        lblTitle.Dock = DockStyle.None; flpBadges.Visible = false; pnlHeader.Controls.Add(_context);
        flpFooterButtons.Visible = lblFooterWarning.Visible = false; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancelAction);
        pnlScroll.Controls.Clear(); pnlScroll.Padding = Padding.Empty; pnlScroll.AutoScroll = true;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlScroll.Controls.Add(_rows);
        var bold = new[] { lblArticleTitle, lblIntakeBasisCardTitle, lblVerificationCardTitle, lblActionCardTitle, lblConsequenceTitle, _reportTitle, _verificationTitle };
        foreach (var label in ResolutionLabels()) { label.AutoSize = true; label.MaximumSize = Size.Empty; label.Font = new Font("Segoe UI", 11F, bold.Contains(label) || label.Name.EndsWith("Title") ? FontStyle.Bold : FontStyle.Regular); label.UseMnemonic = false; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8); }
        foreach (var title in new[] { lblIntakeBasisCardTitle, lblVerificationCardTitle, lblActionCardTitle, lblConsequenceTitle }) title.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
        foreach (var text in ResolutionTexts()) { text.ReadOnly = text.Multiline = text.WordWrap = true; text.ScrollBars = ScrollBars.None; text.Font = new Font("Segoe UI", 11F); text.Margin = new Padding(0, 0, 0, 12); }
        foreach (var c in new Control[] { lblSubtitle, lblArticleTitle, lblArticleCodeAndStatus, _versionInfo, lblIntakeBasisCardTitle, lblMetaTypeTitle, lblMetaTypeValue, lblMetaReporterTitle, lblMetaReporterValue, lblMetaContactTitle, lblMetaContactValue, lblMetaAppealedDecTitle, lblMetaAppealedDecValue, lblMetaImplicatedTitle, lblMetaImplicatedValue, lblMetaB1AssessmentTitle, lblMetaB1AssessmentValue, lblMetaB1EvidenceTitle, lblMetaB1EvidenceValue, _reportTitle, _intakeReport, _verificationTitle, _intakeVerification, lblVerificationCardTitle, lblMetaAuthorityTitle, lblMetaAuthorityValue, lblMetaProcessBasisTitle, _processText, lblMetaResponseStateTitle, lblMetaResponseStateValue, lblMetaResponseNoteTitle, _responseText, lblMetaFindingTitle, lblMetaFindingValue, lblMetaFindingsTitle, _findingsText, lblMetaProposedOutcomeTitle, lblMetaProposedOutcomeValue, lblMetaB2EvidenceTitle, lblMetaB2EvidenceValue, lblActionCardTitle, lblMetaActionNameTitle, lblMetaActionNameValue, lblMetaNoteTitle, _noteText, lblMetaDecisionOutcomeTitle, lblMetaDecisionOutcomeValue, lblMetaAuthorMessageTitle, _authorText, lblConsequenceTitle, lblConsequenceText, lblConsequenceNotice }) AccountDialogLayout.Add(_rows, c);
        AccountDialogLayout.Shell(this, pnlHeader, lblTitle, _context, pnlFooter, btnConfirm, btnCancelAction);
        _rows.SizeChanged += (_, _) => FitResolutionContent(); Resize += (_, _) => { StyleResolutionAction(); FitResolutionContent(); };
        btnConfirm.TextChanged += (_, _) => StyleResolutionAction(); btnConfirm.EnabledChanged += (_, _) => StyleResolutionAction();
        Shown += (_, _) => { StyleResolutionAction(); FitResolutionContent(); ActiveControl = btnCancelAction; pnlScroll.AutoScrollPosition = Point.Empty; }; ActiveControl = btnCancelAction;
    }
    private void FitResolutionContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in ResolutionLabels()) label.MaximumSize = new Size(width, 0);
            bool en = LanguageService.CurrentLanguage == "en"; _reportTitle.Text = _invalid ? "" : en ? "Initial concern report" : "Nội dung phản ánh ban đầu"; _verificationTitle.Text = _invalid ? "" : en ? "Initial verification note" : "Ghi nhận thẩm tra ban đầu";
            foreach (var text in ResolutionTexts()) text.Height = Math.Max(EditorialDialogLayout.Px(this, 70), TextRenderer.MeasureText(string.IsNullOrEmpty(text.Text) ? " " : text.Text, text.Font, new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        } finally { _fitting = false; }
    }
}
