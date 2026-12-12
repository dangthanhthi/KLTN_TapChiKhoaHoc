using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanThamTra
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly Label _context = new(), _versionInfo = new(), _peopleNotice = new();
    private FileStream? _evidenceStream;
    private TableLayoutPanel _rows = null!;
    private bool _invalid, _fitting;
    private static bool SameSource(ConcernSource? a, ConcernSource? b) => a == null || b == null ? a == b : a.Authors != null && b.Authors != null && a.Decisions != null && b.Decisions != null
        && (a with { Authors = b.Authors, Decisions = b.Decisions }) == b && a.Authors.SequenceEqual(b.Authors) && a.Decisions.SequenceEqual(b.Decisions);
    private static bool SameVersion(ConcernVersion? a, ConcernVersion? b) => a == null || b == null ? a == b : a.ImplicatedIds != null && b.ImplicatedIds != null
        && (a with { Source = b.Source, ImplicatedIds = b.ImplicatedIds, ImplicatedPeople = b.ImplicatedPeople }) == b && SameSource(a.Source, b.Source)
        && a.ImplicatedIds.SequenceEqual(b.ImplicatedIds) && (a.ImplicatedPeople == null || b.ImplicatedPeople == null ? a.ImplicatedPeople == b.ImplicatedPeople : a.ImplicatedPeople.SequenceEqual(b.ImplicatedPeople));
    private static bool ValidEvidence(ConcernEvidence? e) => e != null && e.Id != Guid.Empty && e.Key == "evidence-" + e.Id.ToString("N")
        && !string.IsNullOrWhiteSpace(e.Name) && Path.GetExtension(e.Name).Equals(".pdf", StringComparison.OrdinalIgnoreCase)
        && e.Size is >= 5 and <= 30 * 1024 * 1024 && e.Hash?.Length == 64 && e.Hash.All(Uri.IsHexDigit);
    private static bool ValidPeople(IReadOnlyList<ConcernPerson>? people) => people != null && people.All(p => p != null && p.Id > 0 && !string.IsNullOrWhiteSpace(p.Name) && !string.IsNullOrWhiteSpace(p.Email)) && people.Select(p => p.Id).Distinct().Count() == people.Count;
    private static bool ValidIds(IReadOnlyList<int>? ids) => ids != null && ids.Count <= 30 && ids.All(id => id > 0) && ids.Distinct().Count() == ids.Count;
    private static bool ValidText(string? text, int min, int max) => text?.Trim().Length >= min && text.Trim().Length <= max;
    private bool CanConfirmConcern(bool requireHeldPdf = true)
    {
        var s = _snapshot; var original = _sourceSnapshot; var d = _draft; var source = TargetSource;
        if (_invalid || !_pin.IsCurrent || s == null || original == null || d == null || source == null || s.Source == null
            || s.ArticleId <= 0 || source.ArticleId != s.ArticleId || s.Source.ArticleId != s.ArticleId || string.IsNullOrWhiteSpace(s.ArticleCode) || string.IsNullOrWhiteSpace(s.Revision)
            || !ConcernService.GetPermissions(s).CanView || !ConcernService.Permitted(s, d.Action) || !d.Acknowledged || !ValidText(d.Note, 10, 4000)
            || !ValidText(d.Reporter, 0, 200) || !ValidText(d.Contact, 0, 300) || !ValidText(d.Report, 0, 4000) || !ValidText(d.VerificationNote, 0, 4000)
            || !SameSource(s.Source, original.Source) || !SameVersion(s.Version, original.Version)
            || original.History == null || s.History.Any(h => h == null || h.Id == Guid.Empty || h.CaseId == Guid.Empty) || s.History.Select(h => h.Id).Distinct().Count() != s.History.Count || s.History.Count != original.History.Count || !s.History.Zip(original.History).All(p => SameVersion(p.First, p.Second))
            || _sourceDraft?.ImplicatedIds == null || !d.ImplicatedIds.SequenceEqual(_sourceDraft.ImplicatedIds)
            || original.Actions == null || s.Actions.Any(a => a == null || a.Version == null) || s.Actions.Count != original.Actions.Count || !s.Actions.Zip(original.Actions).All(p => p.Second != null && (p.First with { Version = p.Second.Version }) == p.Second && SameVersion(p.First.Version, p.Second.Version))
            || !ValidPeople(s.Authorities) || !ValidPeople(s.Participants) || original.Authorities == null || !s.Authorities.SequenceEqual(original.Authorities) || original.Participants == null || !s.Participants.SequenceEqual(original.Participants)
            || string.IsNullOrWhiteSpace(source.Revision) || string.IsNullOrWhiteSpace(source.ArticleStatus) || source.Authors == null || source.Decisions == null || source.Decisions.Any(x => x == null) || source.Decisions.Select(x => x.Id).Distinct().Count() != source.Decisions.Count) return false;
        var v = s.Version;
        if (v != null && (v.Id == Guid.Empty || v.CaseId == Guid.Empty || v.Number <= 0 || v.Source?.ArticleId != s.ArticleId || v.EditorId <= 0 || !ValidIds(v.ImplicatedIds)
            || v.ImplicatedIds.Contains(s.ActorId ?? 0) || v.State != s.Stage || !s.History.Any(h => SameVersion(h, v)))) return false;
        if (d.Action == "Save")
        {
            if (s.Stage is not ("NoCase" or "Editing" or "Returned") || v == null && s.Stage != "NoCase" || source.ArticleStatus is "Đã xuất bản" or "Đã phát hành" or "Đã rút" || string.IsNullOrWhiteSpace(source.Title)
                || d.Type is not ("Appeal" or "Conflict" or "Ethics") || !ValidText(d.Reporter, 3, 200) || !ValidText(d.Contact, 5, 300) || !ValidText(d.Report, 20, 4000) || !ValidText(d.VerificationNote, 20, 4000)
                || !ValidIds(d.ImplicatedIds) || d.ImplicatedIds.Contains(s.ActorId ?? 0) || d.ImplicatedIds.Any(id => !s.Participants.Any(p => p.Id == id))
                || v != null && (v.Type != d.Type || v.DecisionId != d.DecisionId)) return false;
            var authority = s.Authorities.SingleOrDefault(p => p.Id == d.AuthorityId);
            var decision = source.Decisions.SingleOrDefault(x => x.Id == d.DecisionId);
            if (authority == null || d.ImplicatedIds.Contains(authority.Id) || string.Equals(authority.Email, d.Contact.Trim(), StringComparison.OrdinalIgnoreCase)
                || source.Authors.Any(a => a == null || a.Id == authority.Id || string.Equals(a.Email, authority.Email, StringComparison.OrdinalIgnoreCase))
                || d.Type == "Appeal" && !ValidDecision(decision) || d.Type != "Appeal" && d.DecisionId != null || decision?.ActorId == authority.Id) return false;
            if (!string.IsNullOrWhiteSpace(d.EvidencePath)) return !requireHeldPdf || _evidenceStream?.CanRead == true;
            return v != null && ValidEvidence(v.Evidence);
        }
        if (v == null || !ValidEvidence(v.Evidence) || !string.IsNullOrWhiteSpace(d.EvidencePath) || v.AuthorityId <= 0 || v.Type is not ("Appeal" or "Conflict" or "Ethics")
            || !ValidText(v.Reporter, 3, 200) || !ValidText(v.Contact, 5, 300) || !ValidText(v.Report, 20, 4000) || !ValidText(v.VerificationNote, 20, 4000)) return false;
        if (d.Action == "Return") return s.Stage == "PendingAuthority" && v.AuthorityId == s.ActorId;
        if (!SameSource(s.Source, v.Source) || v.ImplicatedPeople == null && v.ImplicatedIds.Count > 0
            || v.ImplicatedPeople != null && (!ValidPeople(v.ImplicatedPeople) || !v.ImplicatedPeople.Select(p => p.Id).Order().SequenceEqual(v.ImplicatedIds.Order()))) return false;
        var currentAuthority = s.Authorities.SingleOrDefault(p => p.Id == v.AuthorityId);
        var appealed = v.Source.Decisions.SingleOrDefault(x => x.Id == v.DecisionId);
        if (currentAuthority == null || v.ImplicatedIds.Contains(currentAuthority.Id) || v.Source.Authors.Any(a => a.Id == currentAuthority.Id || string.Equals(a.Email, currentAuthority.Email, StringComparison.OrdinalIgnoreCase))
            || string.Equals(v.Contact, currentAuthority.Email, StringComparison.OrdinalIgnoreCase) || v.Type == "Appeal" && (!ValidDecision(appealed) || appealed!.ActorId == currentAuthority.Id)
            || v.Type != "Appeal" && v.DecisionId != null) return false;
        return d.Action switch {
            "Submit" => s.Stage is "Editing" or "Returned" && d.Type == v.Type && d.Reporter == v.Reporter && d.Contact == v.Contact && d.Report == v.Report && d.VerificationNote == v.VerificationNote
                && d.AuthorityId == v.AuthorityId && d.DecisionId == v.DecisionId && d.ImplicatedIds.Order().SequenceEqual(v.ImplicatedIds.Order()),
            "Assess" => s.Stage == "PendingAuthority" && v.AuthorityId == s.ActorId && d.Assessment is "NeedClarification" or "ReferInvestigation" or "ReadyForIndependentDecision",
            _ => false };
    }
    private static bool ValidDecision(ConcernDecision? d) => d != null && d.Id != Guid.Empty && d.ActorId > 0 && !string.IsNullOrWhiteSpace(d.ActorName) && !string.IsNullOrWhiteSpace(d.Kind) && !string.IsNullOrWhiteSpace(d.Decision) && d.Hash?.Length == 64 && d.Hash.All(Uri.IsHexDigit);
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
    private void ConfigureConcernConfirmationGuard()
    {
        btnConfirm.DialogResult = DialogResult.None; btnConfirm.Click += (_, _) => { if (CanConfirmConcern()) { DialogResult = DialogResult.OK; Close(); } else InvalidateConcern(); };
        AuthService.OnRoleModeChanged += InvalidateConcern; JournalApiClient.OnSessionExpired += InvalidateConcern;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateConcern; JournalApiClient.OnSessionExpired -= InvalidateConcern; };
    }
    private void InvalidateConcern()
    {
        _invalid = true; ReleaseEvidence();
        void Clear() {
            if (IsDisposed || Disposing) return;
            foreach (var text in new[] { txtReport, txtVerificationNote, txtNote }) text.Clear(); dgvImplicated.Rows.Clear(); dgvImplicated.Visible = false;
            foreach (var label in new[] { lblArticleTitle, lblArticleCodeAndStatus, _context, _versionInfo, _peopleNotice, lblMetaTypeValue, lblMetaDecisionValue, lblMetaReporterValue, lblMetaContactValue, lblMetaAuthorityValue, lblMetaEvidenceFileValue, lblAssessmentValue, lblConsequenceText }) label.Text = "";
            bool en = LanguageService.CurrentLanguage == "en"; Text = lblDialogTitle.Text = en ? "Confirm concern action" : "Xác nhận hồ sơ thẩm tra";
            lblNotice.Text = en ? "The dossier, evidence, action or session is not valid. Go back and reopen confirmation." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra hồ sơ rồi mở xác nhận lại.";
            btnConfirm.Enabled = false; btnConfirm.Text = en ? "Confirm" : "Xác nhận"; btnCancelAction.Text = en ? "Back" : "Quay lại"; StyleConcernAction(); FitConcernContent();
        }
        if (IsHandleCreated && InvokeRequired) { try { BeginInvoke((Action)Clear); } catch (InvalidOperationException) { } } else Clear();
    }
    private void StyleConcernAction() { AccountDialogLayout.Button(btnConfirm, true); AccountDialogLayout.Button(btnCancelAction); btnConfirm.FlatAppearance.MouseOverBackColor = ButtonPalette.PrimaryHover; btnConfirm.FlatAppearance.MouseDownBackColor = ButtonPalette.PrimaryPressed; }
    private void ConfigureConcernConfirmationLayout()
    {
        MinimumSize = new Size(800, 600); Size = new Size(1120, 820);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = DockStyle.None; flpHeaderBadges.Visible = false; pnlHeader.Controls.Add(_context);
        flpButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancelAction);
        pnlBody.Padding = Padding.Empty; pnlScroll.Controls.Clear(); pnlScroll.AutoScroll = true; pnlScroll.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlScroll.Controls.Add(_rows);
        var bold = new[] { lblArticleTitle, lblCaseCardTitle, lblMetaTypeTitle, lblMetaDecisionTitle, lblMetaReporterTitle, lblMetaContactTitle, lblMetaAuthorityTitle, lblMetaEvidenceFileTitle, lblMetaReportTitle, lblMetaVerificationNoteTitle, lblImplicatedTitle, lblActionNotesTitle, lblAssessmentTitle, lblNoteTitle, lblConsequenceTitle };
        foreach (var label in ConcernLabels()) { label.Font = new Font("Segoe UI", 11F, bold.Contains(label) ? FontStyle.Bold : FontStyle.Regular); label.AutoSize = true; label.MaximumSize = Size.Empty; label.UseMnemonic = false; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8); }
        foreach (var text in new[] { txtReport, txtVerificationNote, txtNote }) { text.Font = new Font("Segoe UI", 11F); text.ReadOnly = true; text.Multiline = true; text.WordWrap = true; text.ScrollBars = ScrollBars.None; text.Margin = new Padding(0, 0, 0, 12); }
        foreach (var control in new Control[] { lblNotice, lblArticleTitle, lblArticleCodeAndStatus, lblCaseCardTitle, _versionInfo, lblMetaTypeTitle, lblMetaTypeValue, lblMetaDecisionTitle, lblMetaDecisionValue, lblMetaReporterTitle, lblMetaReporterValue, lblMetaContactTitle, lblMetaContactValue, lblMetaAuthorityTitle, lblMetaAuthorityValue, lblMetaEvidenceFileTitle, lblMetaEvidenceFileValue, lblMetaReportTitle, txtReport, lblMetaVerificationNoteTitle, txtVerificationNote, lblImplicatedTitle, _peopleNotice, dgvImplicated, lblActionNotesTitle, lblAssessmentTitle, lblAssessmentValue, lblNoteTitle, txtNote, lblConsequenceTitle, lblConsequenceText }) AccountDialogLayout.Add(_rows, control);
        dgvImplicated.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None; dgvImplicated.RowHeadersVisible = false; dgvImplicated.Font = new Font("Segoe UI", 11F);
        dgvImplicated.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold); dgvImplicated.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing; dgvImplicated.ColumnHeadersHeight = EditorialDialogLayout.Px(this, 44);
        dgvImplicated.DefaultCellStyle.WrapMode = DataGridViewTriState.True; dgvImplicated.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells; dgvImplicated.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 48);
        foreach (DataGridViewColumn column in dgvImplicated.Columns) column.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        colImpName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill; colImpName.MinimumWidth = EditorialDialogLayout.Px(this, 240); colImpEmail.Width = EditorialDialogLayout.Px(this, 360);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, _context, pnlFooter, btnConfirm, btnCancelAction);
        Resize += (_, _) => { StyleConcernAction(); FitConcernContent(); }; _rows.SizeChanged += (_, _) => FitConcernContent(); btnConfirm.TextChanged += (_, _) => StyleConcernAction();
        Shown += (_, _) => { StyleConcernAction(); FitConcernContent(); dgvImplicated.ClearSelection(); dgvImplicated.CurrentCell = null; ActiveControl = btnCancelAction; pnlScroll.AutoScrollPosition = Point.Empty; }; ActiveControl = btnCancelAction;
    }
    private Label[] ConcernLabels() => new[] { lblNotice, lblArticleTitle, lblArticleCodeAndStatus, lblCaseCardTitle, _versionInfo, lblMetaTypeTitle, lblMetaTypeValue, lblMetaDecisionTitle, lblMetaDecisionValue, lblMetaReporterTitle, lblMetaReporterValue, lblMetaContactTitle, lblMetaContactValue, lblMetaAuthorityTitle, lblMetaAuthorityValue, lblMetaEvidenceFileTitle, lblMetaEvidenceFileValue, lblMetaReportTitle, lblMetaVerificationNoteTitle, lblImplicatedTitle, _peopleNotice, lblActionNotesTitle, lblAssessmentTitle, lblAssessmentValue, lblNoteTitle, lblConsequenceTitle, lblConsequenceText };
    private void FitConcernContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8); foreach (var label in ConcernLabels()) label.MaximumSize = new Size(width, 0);
            if (!_invalid && _snapshot != null) _context.Text = _snapshot.ArticleCode;
            foreach (var text in new[] { txtReport, txtVerificationNote, txtNote }) text.Height = Math.Max(EditorialDialogLayout.Px(this, 70), TextRenderer.MeasureText(string.IsNullOrEmpty(text.Text) ? " " : text.Text, text.Font, new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
            dgvImplicated.Height = dgvImplicated.ColumnHeadersHeight + dgvImplicated.Rows.Cast<DataGridViewRow>().Take(6).Sum(r => r.Height) + EditorialDialogLayout.Px(this, 24);
        } finally { _fitting = false; }
    }
}
