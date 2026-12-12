using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmXacNhanCheBan
{
    private readonly NguoiDungService.SelfProfilePin _pin = new();
    private readonly Label _proofContext = new() { AutoSize = true };
    private FileStream? _pdf;
    private bool _invalid, _fitting;
    private TableLayoutPanel _rows = null!;
    internal bool HasConfirmedPdf => DialogResult == DialogResult.OK && (_action is "Upload" or "UploadAndSend") && CanConfirmProof();

    private bool SourceValid()
    {
        var s = _snapshot;
        return !_invalid && _pin.IsCurrent && s != null && s.ArticleId > 0 && !string.IsNullOrWhiteSpace(s.ArticleCode) && !string.IsNullOrWhiteSpace(s.Revision)
            && ProofProductionService.IsCurrent(s) && s.BasisCurrent && s.Basis is { DecisionId: var id, SourceFileId: > 0 } b && id != Guid.Empty
            && b.DecisionKind is "InitialReviewProposal" or "RevisionProposal" && b.AcceptedAtUtc != default && !string.IsNullOrWhiteSpace(b.DecisionVersion) && !string.IsNullOrWhiteSpace(b.SourceHash)
            && s.Files != null && s.Files.All(f => f != null) && s.Files.Select(f => f.Key).Distinct().Count() == s.Files.Count
            && s.Files.Any(f => f.Key == "source-" + b.SourceFileId && f.Kind == "AcceptedSource" && f.Size > 0 && f.Hash == b.SourceHash)
            && ProofProductionService.GetPermissions(s).CanView;
    }
    private bool CanConfirmProof()
    {
        if (!SourceValid()) return false;
        var s = _snapshot!; var a = ProofProductionService.GetPermissions(s);
        if (_action is "Upload" or "UploadAndSend") return a.CanUpload && _uploadDraft is { SourceCompared: true, FormattingOnly: true }
            && _uploadDraft.InternalNote?.Trim().Length is >= 10 and <= 2000 && _pdf != null
            && (_action == "Upload" || _sendDraft != null && _sendDraft.Instructions?.Trim().Length is >= 10 and <= 2000
                && _sendDraft.Deadline >= TimeZoneHelper.VietnamNow.AddHours(2) && _sendDraft.Deadline <= TimeZoneHelper.VietnamNow.AddDays(30));
        var v = s.Version;
        if (v == null || v.Id == Guid.Empty || v.Number <= 0 || v.FileId <= 0 || v.Size <= 0 || string.IsNullOrWhiteSpace(v.FileName) || v.Basis != s.Basis
            || !s.Files.Any(f => f.Key == "proof-" + v.Id.ToString("N") && f.Kind == "ProofPdf" && f.Size == v.Size && f.Hash == v.Hash)) return false;
        if (_action == "Send") return a.CanSend && v.ProofId == null && _sendDraft != null && _sendDraft.Instructions?.Trim().Length is >= 10 and <= 2000
            && _sendDraft.Deadline >= TimeZoneHelper.VietnamNow.AddHours(2) && _sendDraft.Deadline <= TimeZoneHelper.VietnamNow.AddDays(30);
        return _action == "Complete" && a.CanComplete && v.CompletedAtUtc == null && s.Proof is { Current: true, State: "Approved", RespondedBy: > 0 } p
            && p.Id != Guid.Empty && p.Id == v.ProofId && p.FileId == v.FileId && p.RespondedAtUtc != null && p.RespondedAtUtc != default(DateTime);
    }
    private void ConfigureProofConfirmationGuard()
    {
        btnConfirm.DialogResult = DialogResult.None;
        if ((_action is "Upload" or "UploadAndSend") && SourceValid() && _uploadDraft is { SourceCompared: true, FormattingOnly: true })
        {
            try
            {
                if (!string.Equals(Path.GetExtension(_uploadDraft.PdfPath), ".pdf", StringComparison.OrdinalIgnoreCase)) throw new ArgumentException("PDF required");
                _pdf = new FileStream(_uploadDraft.PdfPath, FileMode.Open, FileAccess.Read, FileShare.Read);
                var header = new byte[5];
                if (_pdf.Length is < 5 or > 31457280 || _pdf.Read(header, 0, header.Length) != 5 || !header.SequenceEqual("%PDF-"u8.ToArray())) throw new ArgumentException("Invalid PDF");
                _pdf.Position = 0;
            }
            catch (Exception e) when (e is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException) { _pdf?.Dispose(); _pdf = null; _invalid = true; }
        }
        btnConfirm.Click += (_, _) => { if (CanConfirmProof()) { DialogResult = DialogResult.OK; Close(); } else InvalidateProof(); };
        AuthService.OnRoleModeChanged += InvalidateProof; JournalApiClient.OnSessionExpired += InvalidateProof;
        Disposed += (_, _) => { AuthService.OnRoleModeChanged -= InvalidateProof; JournalApiClient.OnSessionExpired -= InvalidateProof; _pdf?.Dispose(); _pdf = null; };
    }
    private void InvalidateProof()
    {
        _invalid = true; _pdf?.Dispose(); _pdf = null;
        void Clear()
        {
            if (IsDisposed || Disposing) return;
            txtDetail.Clear(); foreach (var label in new[] { lblArticleCode, lblArticleTitle, lblBasisInfo, lblMeta1Value, lblMeta2Value, lblWarning, _proofContext }) label.Text = "";
            pnlWarningCard.Visible = false; btnConfirm.Enabled = false; bool en = LanguageService.CurrentLanguage == "en";
            lblDialogTitle.Text = en ? "Confirm proof production" : "Xác nhận chế bản";
            lblNotice.Text = en ? "The dossier, PDF or session is not valid. Go back and reopen confirmation." : "Chưa thể xác nhận với hồ sơ và thông tin đăng nhập hiện tại. Quay lại kiểm tra PDF rồi mở xác nhận lại.";
            btnConfirm.Text = en ? "Confirm" : "Xác nhận"; btnCancelAction.Text = en ? "Back" : "Quay lại";
            ConfigureReadableConfirmation(); FitProofContent();
        }
        if (IsHandleCreated && InvokeRequired) BeginInvoke((Action)Clear); else Clear();
    }
    private void SetProofCommandCaption()
    {
        bool en = LanguageService.CurrentLanguage == "en";
        btnConfirm.Text = _action switch { "Upload" => en ? "Save PDF" : "Lưu", "Send" => en ? "Send proof" : "Gửi bản in thử",
            "UploadAndSend" => en ? "Save PDF and send" : "Lưu PDF và gửi tác giả", _ => en ? "Complete production" : "Hoàn tất chế bản" };
        lblDialogTitle.Text = btnConfirm.Text;
        _proofContext.Text = (en ? "Article: " : "Bài: ") + _snapshot!.ArticleCode + (_snapshot.Version == null ? "" : (en ? " · PDF version " : " · PDF phiên bản ") + _snapshot.Version.Number);
        if (_action == "Send") lblNotice.Text = en ? "Creates an author proof request and queues the notification email. Delivery and author approval are still pending."
            : "Tạo yêu cầu tác giả xác nhận bản in thử và xếp thư thông báo chờ gửi. Chưa xác nhận thư đã gửi hoặc tác giả đã đồng ý.";
    }
    private void ConfigureProofConfirmationLayout()
    {
        MinimumSize = new Size(760, 570); Size = new Size(950, 760);
        pnlHeader.AutoSize = false; pnlHeader.Padding = Padding.Empty; lblDialogTitle.Dock = DockStyle.None;
        flpHeaderBadges.Visible = false; pnlHeader.Controls.Add(_proofContext);
        flpButtons.Visible = false; pnlFooter.Padding = Padding.Empty; pnlFooter.Controls.Add(btnConfirm); pnlFooter.Controls.Add(btnCancelAction);
        pnlBody.Padding = Padding.Empty; pnlScroll.Controls.Clear(); pnlScroll.AutoScroll = true; pnlScroll.Padding = Padding.Empty;
        _rows = AccountDialogLayout.Stack(this); _rows.Margin = Padding.Empty; pnlScroll.Controls.Add(_rows);
        foreach (var label in ProofLabels())
        {
            label.AutoSize = true; label.UseMnemonic = false; label.MaximumSize = Size.Empty; label.Padding = Padding.Empty; label.Margin = new Padding(0, 4, 0, 8);
            label.Font = new Font("Segoe UI", 11F, label == lblArticleTitle || label == lblActionCardTitle || label == lblMeta1Title || label == lblMeta2Title || label == lblDetailTitle ? FontStyle.Bold : FontStyle.Regular);
        }
        pnlWarningCard.Controls.Clear(); pnlWarningCard.AutoSize = true; pnlWarningCard.Dock = DockStyle.Top; pnlWarningCard.Controls.Add(lblWarning); lblWarning.Dock = DockStyle.Top;
        AccountDialogLayout.Add(_rows, lblNotice); AccountDialogLayout.Add(_rows, pnlWarningCard);
        foreach (var label in new[] { lblArticleTitle, lblBasisInfo, lblActionCardTitle, lblMeta1Title, lblMeta1Value, lblMeta2Title, lblMeta2Value, lblDetailTitle }) AccountDialogLayout.Add(_rows, label);
        txtDetail.Font = new Font("Segoe UI", 11F); txtDetail.ReadOnly = true; txtDetail.WordWrap = true; txtDetail.ScrollBars = ScrollBars.None; txtDetail.Margin = new Padding(0, 0, 0, 12); AccountDialogLayout.Add(_rows, txtDetail);
        AccountDialogLayout.Shell(this, pnlHeader, lblDialogTitle, _proofContext, pnlFooter, btnConfirm, btnCancelAction);
        _rows.SizeChanged += (_, _) => FitProofContent(); Resize += (_, _) => { FitProofContent(); ConfigureReadableConfirmation(); }; ActiveControl = btnCancelAction;
        Shown += (_, _) => { FitProofContent(); ConfigureReadableConfirmation(); ActiveControl = btnCancelAction; pnlScroll.AutoScrollPosition = Point.Empty; };
    }
    private Label[] ProofLabels() => new[] { lblNotice, lblWarning, lblArticleTitle, lblBasisInfo, lblActionCardTitle, lblMeta1Title, lblMeta1Value, lblMeta2Title, lblMeta2Value, lblDetailTitle };
    private void FitProofContent()
    {
        if (_fitting || _rows == null || IsDisposed) return; _fitting = true;
        try
        {
            int width = Math.Max(200, _rows.ClientSize.Width - _rows.Padding.Horizontal - 8);
            foreach (var label in ProofLabels()) label.MaximumSize = new Size(label == lblWarning ? Math.Max(150, width - pnlWarningCard.Padding.Horizontal) : width, 0);
            txtDetail.Height = Math.Max(EditorialDialogLayout.Px(this, 80), TextRenderer.MeasureText(txtDetail.Text.Length == 0 ? " " : txtDetail.Text, txtDetail.Font,
                new Size(Math.Max(150, width - 12), int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl | TextFormatFlags.NoPrefix).Height + EditorialDialogLayout.Px(this, 18));
        }
        finally { _fitting = false; }
    }
}
