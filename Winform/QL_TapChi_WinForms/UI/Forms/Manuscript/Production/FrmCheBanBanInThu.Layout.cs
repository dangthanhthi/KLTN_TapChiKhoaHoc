﻿using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmCheBanBanInThu
{
    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(960, 680);

        // Apply grids styling
        UITheme.ApplyModernGridStyle(dgvFiles, enableContentSizing: false);
        dgvFiles.RowTemplate.MinimumHeight = 30;
        dgvFiles.RowTemplate.Height = 36;
        dgvFiles.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvHistory, enableContentSizing: false);
        dgvHistory.RowTemplate.MinimumHeight = 30;
        dgvHistory.RowTemplate.Height = 36;
        dgvHistory.ColumnHeadersHeight = 34;

        // DateTimePicker default setup
        dtpDeadline.MinDate = TimeZoneHelper.VietnamNow.AddHours(2);
        dtpDeadline.MaxDate = TimeZoneHelper.VietnamNow.AddDays(30);
        dtpDeadline.Value = TimeZoneHelper.VietnamNow.AddDays(3);

        colFileHash.Visible = false;
        HandleFormResize();
    }

    private void HandleFormResize()
    {
        ArrangeResponsiveLayout();
        if (pnlHeader.Width > 280)
        {
            lblArticleTitle.MaximumSize = Size.Empty;
        }
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblBasisDecisionTitle.Text = isEn ? "Approval:" : "Kết quả duyệt:";
        lblBasisSourceFileTitle.Text = isEn ? "Accepted source file:" : "File được chấp nhận:";

        // Form Title
        Text = isEn ? "Galley Proof & Production Dossier" : "Chế bản và bản in thử";

        // Header
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnViewDossier.Text = isEn ? "View Dossier" : "Xem hồ sơ bài";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        // Tabs
        tabDossier.Text = isEn ? "Dossier and Accepted Source" : "Hồ sơ và bản thảo gốc chấp nhận";
        tabProduction.Text = isEn ? "Production and Galley Proof" : "Chế bản và Bản in thử";
        tabHistory.Text = isEn ? "Version History" : "Lịch sử các phiên bản";

        // Dossier Tab
        lblBasisHeader.Text = isEn
            ? "Editor-in-Chief Acceptance Decision Basis"
            : "Căn cứ quyết định chấp nhận của Tổng biên tập";
        lblBasisKindTitle.Text = isEn ? "Decision Kind:" : "Loại quyết định chấp nhận:";
        lblBasisDecisionTitle.Text = isEn ? "Approval:" : "Kết quả duyệt:";
        lblBasisAcceptedTitle.Text = isEn ? "Accepted At:" : "Thời điểm Tổng biên tập chấp nhận:";
        lblBasisSourceFileTitle.Text = isEn ? "Accepted source file:" : "File được chấp nhận:";

        lblFilesHeader.Text = isEn ? "Attached Files and Galleys" : "File đính kèm";
        colFileName.HeaderText = isEn ? "File Name" : "Tên file";
        colFileKind.HeaderText = isEn ? "Kind" : "Phân loại";
        colFileSize.HeaderText = isEn ? "File Size" : "Dung lượng";
        colFileHash.HeaderText = isEn ? "SHA-256 Hash" : "Mã kiểm tra file (SHA-256)";
        btnOpenFile.Text = isEn ? "Open File" : "Mở file";
        btnDownloadFile.Text = isEn ? "Download File" : "Tải về";

        // Production Tab - Saved PDF Card
        lblSavedPdfHeader.Text = isEn ? "Current Galley Proof" : "Bản in thử mới nhất";
        lblSavedVersionTitle.Text = isEn ? "Version Number:" : "Phiên bản:";
        lblSavedFileNameTitle.Text = isEn ? "File Name and Size:" : "Tên file và Dung lượng:";
        lblSavedEditorTitle.Text = isEn ? "Managing Editor:" : "Biên tập viên chế bản:";
        lblSavedAtTitle.Text = isEn ? "Saved At:" : "Thời điểm lưu:";
        lblSavedNoteTitle.Text = isEn ? "Editor Internal Note:" : "Ghi chú nội bộ của Biên tập viên:";
        btnNewVersion.Text = isEn ? "Prepare New Galley Proof" : "Tạo bản in thử mới";

        // Production Tab - Upload Card
        lblUploadHeader.Text = isEn ? "Prepare Galley Proof" : "Chuẩn bị bản in thử";
        btnSelectPdf.Text = isEn ? "Select PDF File..." : "Chọn file";
        chkSourceCompared.Text = isEn
            ? "Verified against the manuscript accepted by Editor-in-Chief"
            : "Đã đối chiếu đúng với bản được Tổng biên tập chấp nhận";
        chkFormattingOnly.Text = isEn
            ? "Formatting adjustments only; no modification of scientific contents"
            : "Chỉ chỉnh sửa hình thức trình bày, không thay đổi nội dung khoa học";
        lblUploadNoteTitle.Text = isEn ? "Editor Internal Note (10 – 2000 chars):" : "Ghi chú nội bộ của Biên tập viên:";
        btnSavePdf.Text = isEn ? "Save Galley Proof" : "Lưu bản in thử";

        // Production Tab - Proof Card
        lblProofHeader.Text = isEn ? "Galley Proof Delivery and Author Response" : "Tình trạng gửi bản in thử và Phản hồi của tác giả";
        lblProofStateTitle.Text = isEn ? "Proof State:" : "Trạng thái phản hồi:";
        lblProofSentTitle.Text = isEn ? "Sent At:" : "Thời điểm gửi:";
        lblProofDeadlineTitle.Text = isEn ? "Response Deadline:" : "Hạn phản hồi:";
        lblProofRespondedTitle.Text = isEn ? "Responded At:" : "Thời điểm phản hồi:";
        lblProofInstructionsTitle.Text = isEn ? "Instructions Sent to Author:" : "Hướng dẫn đã gửi tác giả:";
        lblProofResponseTitle.Text = isEn ? "Author Feedback / Notes:" : "Phản hồi / Ghi chú của tác giả:";

        // Production Tab - Send Card
        lblSendHeader.Text = isEn ? "Send Galley Proof to Author for Confirmation" : "Gửi bản in thử cho tác giả xác nhận";
        lblDeadlineTitle.Text = isEn ? "Response Deadline:" : "Hạn phản hồi:";
        lblSendInstructionsTitle.Text = isEn ? "Instructions to Author (10 – 2000 chars):" : "Hướng dẫn gửi tác giả kiểm tra bản in thử:";
        btnSendProof.Text = isEn ? "Send Galley Proof to Author" : "Gửi bản in thử cho tác giả";

        // History Tab
        colHistVersion.HeaderText = isEn ? "Version" : "Phiên bản";
        colHistFileName.HeaderText = isEn ? "PDF File Name" : "Tên file PDF";
        colHistEditor.HeaderText = isEn ? "Editor" : "Biên tập viên";
        colHistAt.HeaderText = isEn ? "Saved At" : "Thời điểm lưu";
        colHistProofState.HeaderText = isEn ? "Author Status" : "Tình trạng tác giả";
        colHistCompleted.HeaderText = isEn ? "Completed" : "Hoàn tất";
        lblHistDetailHeader.Text = isEn ? "Selected Version Details:" : "Chi tiết phiên bản được chọn:";
        btnDownloadHistoryFile.Text = isEn ? "Download PDF of Selected Version" : "Tải file PDF của phiên bản này";

        // Footer
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";
        btnComplete.Text = isEn ? "Complete Production" : "Hoàn tất chế bản";
        btnSendFooter.Text = isEn ? "Send to Author" : "Gửi tác giả";
        btnUploadFooter.Text = isEn ? "Save Proof" : "Lưu bản in thử";

        // Update labels that depend on snapshot
        UpdateCounters();
        if (_snapshot != null)
        {
            UpdateStageBadge();
            UpdateControlPermissions();
            RenderFilesGrid();
            RenderHistoryGrid();
            RenderSelectedHistoryDetails();
        }
    }

    private void UpdateCounters()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblUploadNoteCounter.Text = $"{txtUploadInternalNote.TextLength} / 2000 {(isEn ? "chars" : "ký tự")}";
        lblSendInstructionsCounter.Text = $"{txtSendInstructions.TextLength} / 2000 {(isEn ? "chars" : "ký tự")}";
    }

    private string TranslateStage(string? stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return stage switch
        {
            "Preparing" => isEn ? "Preparing PDF" : "Chuẩn bị PDF",
            "PdfSaved" => isEn ? "PDF Saved" : "Đã lưu bản in thử",
            "AwaitingAuthor" => isEn ? "Awaiting Author" : "Chờ tác giả phản hồi",
            "Overdue" => isEn ? "Overdue" : "Quá hạn phản hồi",
            "ChangesRequested" => isEn ? "Changes Requested" : "Tác giả yêu cầu sửa",
            "AuthorApproved" => isEn ? "Author Approved" : "Tác giả đã đồng ý",
            "Ready" => isEn ? "Production Complete" : "Đã hoàn tất chế bản",
            "Blocked" => isEn ? "Blocked" : "Chưa thể thực hiện",
            _ => stage ?? "—"
        };
    }

    private string TranslateProofState(string? state)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return state switch
        {
            "Pending" => isEn ? "Pending Response" : "Đang chờ phản hồi",
            "Approved" => isEn ? "Author Approved" : "Tác giả đã đồng ý",
            "ChangesRequested" => isEn ? "Changes Requested" : "Tác giả yêu cầu sửa",
            "Superseded" => isEn ? "Superseded" : "Đã thay thế",
            _ => state ?? "—"
        };
    }

    private string TranslateFileKind(string? kind)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return kind switch
        {
            "AcceptedSource" => isEn ? "Accepted Source" : "Bản được chấp nhận",
            "ProofPdf" => isEn ? "Galley Proof (PDF)" : "Bản in thử (PDF)",
            _ => kind ?? "—"
        };
    }

    private void UpdateStageBadge()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        string stageText = TranslateStage(_snapshot.Stage);
        lblStageBadge.Text = isEn ? $"STAGE: {stageText.ToUpperInvariant()}" : $"CHẾ BẢN: {stageText.ToUpperInvariant()}";

        switch (_snapshot.Stage)
        {
            case "Ready":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "ChangesRequested":
            case "Overdue":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Blocked":
            case "Stale":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            default:
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
        }

        lblStatusBadge.Text = isEn
            ? $"Status: {_snapshot.ArticleStatus}"
            : $"Trạng thái: {_snapshot.ArticleStatus}";

        bool isEic = _snapshot.WorkRole == "EIC";
        lblRoleBadge.Text = isEic
            ? (isEn ? "Role: Editor-in-Chief" : "Vai trò: Tổng biên tập")
            : (isEn ? "Role: Managing Editor" : "Vai trò: Biên tập viên");

        lblArticleCode.Text = isEn ? $"Article Code: {_snapshot.ArticleCode}" : $"Mã bài: {_snapshot.ArticleCode}";
        lblArticleTitle.Text = isEn ? $"Title: {_snapshot.Title}" : $"Tiêu đề: {_snapshot.Title}";

        // Basis display
        if (_snapshot.Basis != null)
        {
            var acceptedVn = _snapshot.Basis.AcceptedAtUtc.UtcToVietnamTime();
            string kindText = _snapshot.Basis.DecisionKind switch
            {
                "InitialReviewProposal" => isEn ? "Initial Review" : "Tờ trình vòng đầu",
                "RevisionProposal" => isEn ? "Revision Round" : "Tờ trình bản sửa",
                _ => _snapshot.Basis.DecisionKind
            };

            lblBasisKindValue.Text = kindText;
            lblBasisDecisionValue.Text = isEn ? "Accepted by Editor-in-Chief" : "Tổng biên tập đã chấp nhận";
            lblBasisAcceptedValue.Text = $"{acceptedVn:dd/MM/yyyy HH:mm}";
            string shortHash = _snapshot.Basis.SourceHash.Length > 16
                ? $"{_snapshot.Basis.SourceHash.Substring(0, 8)}...{_snapshot.Basis.SourceHash.Substring(_snapshot.Basis.SourceHash.Length - 8)}"
                : _snapshot.Basis.SourceHash;
            lblBasisSourceFileValue.Text = _snapshot.Files.FirstOrDefault(f => f.Kind == "AcceptedSource")?.Name ?? "—";

            if (!_snapshot.BasisCurrent)
            {
                lblBasisWarning.Visible = true;
                lblBasisWarning.Text = isEn
                    ? "Warning: Acceptance basis has changed or requires re-verification. Proof operations are restricted."
                    : "Quyết định chấp nhận đã đổi hoặc cần kiểm tra lại. Chưa thể thực hiện đầy đủ các bước chế bản.";
            }
            else
            {
                lblBasisWarning.Visible = false;
            }
        }
        else
        {
            lblBasisKindValue.Text = "—";
            lblBasisDecisionValue.Text = "—";
            lblBasisAcceptedValue.Text = "—";
            lblBasisSourceFileValue.Text = "—";
            lblBasisWarning.Visible = true;
            lblBasisWarning.Text = isEn
                ? "Warning: No approved decision basis found. Article cannot proceed with galley proof."
                : "Chưa có quyết định chấp nhận của Tổng biên tập. Chưa thể chế bản bài này.";
        }

        // Saved Version display
        if (_snapshot.Version != null)
        {
            var v = _snapshot.Version;
            var atVn = v.AtUtc.UtcToVietnamTime();
            lblSavedVersionValue.Text = isEn ? $"Version #{v.Number}" : $"Phiên bản #{v.Number}";
            lblSavedFileNameValue.Text = $"{v.FileName} ({FormatFileSize(v.Size)})";
            lblSavedEditorValue.Text = !string.IsNullOrWhiteSpace(v.EditorName) ? v.EditorName : $"Editor #{v.EditorId}";
            lblSavedAtValue.Text = $"{atVn:dd/MM/yyyy HH:mm}";
            txtSavedInternalNote.Text = v.InternalNote ?? string.Empty;
        }
        else
        {
            lblSavedVersionValue.Text = isEn ? "No saved PDF" : "Chưa có bản in thử PDF được lưu";
            lblSavedFileNameValue.Text = "—";
            lblSavedEditorValue.Text = "—";
            lblSavedAtValue.Text = "—";
            txtSavedInternalNote.Text = string.Empty;
        }

        // Proof display
        if (_snapshot.Proof != null)
        {
            var p = _snapshot.Proof;
            var sentVn = p.SentAtUtc.UtcToVietnamTime();
            lblProofStateValue.Text = TranslateProofState(p.State);
            lblProofSentValue.Text = $"{sentVn:dd/MM/yyyy HH:mm}";

            if (p.Deadline.HasValue)
            {
                var dlVn = p.Deadline.Value;
                bool isPast = TimeZoneHelper.VietnamNow > dlVn && p.State == "Pending";
                lblProofDeadlineValue.Text = isPast
                    ? $"{dlVn:dd/MM/yyyy HH:mm} {(isEn ? "[OVERDUE]" : "[QUÁ HẠN]")}"
                    : $"{dlVn:dd/MM/yyyy HH:mm}";
            }
            else
            {
                lblProofDeadlineValue.Text = "—";
            }

            if (p.RespondedAtUtc.HasValue)
            {
                var respVn = p.RespondedAtUtc.Value.UtcToVietnamTime();
                string byStr = p.RespondedBy.HasValue ? (isEn ? " (by the author)" : " (tác giả phản hồi)") : "";
                lblProofRespondedValue.Text = $"{respVn:dd/MM/yyyy HH:mm}{byStr}";
            }
            else
            {
                lblProofRespondedValue.Text = isEn ? "Not responded yet" : "Chưa phản hồi";
            }

            txtProofInstructions.Text = p.Instructions ?? string.Empty;
            txtProofResponseNote.Text = p.Note ?? string.Empty;
        }
        else
        {
            lblProofStateValue.Text = isEn ? "Proof not sent yet" : "Chưa gửi bản in thử cho tác giả";
            lblProofSentValue.Text = "—";
            lblProofDeadlineValue.Text = "—";
            lblProofRespondedValue.Text = "—";
            txtProofInstructions.Text = string.Empty;
            txtProofResponseNote.Text = string.Empty;
        }
    }

    private bool ViewingOldHistory => tabControl.SelectedTab == tabHistory
        && dgvHistory.CurrentRow?.Tag is ProofProductionVersion v && v.Id != _snapshot?.Version?.Id;
    private bool ConfirmationCurrent(ProofProductionSnapshot s, ProofProductionUploadDraft upload, ProofProductionSendDraft send, string action)
    {
        if (!ReferenceEquals(_snapshot, s) || !ProofProductionService.IsCurrent(s) || _busy
            || _recovery != ProofProductionRecovery.None || ViewingOldHistory) return false;
        var a = ProofProductionService.GetPermissions(s);
        return action switch { "Upload" => a.CanUpload && UploadDraft == upload,
            "UploadAndSend" => a.CanUpload && UploadDraft == upload && SendDraft == send,
            "Send" => a.CanSend && SendDraft == send, "Complete" => a.CanComplete, _ => false };
    }
    private void UpdateControlPermissions()
    {
        var a = ProofProductionService.GetPermissions(_snapshot);
        bool en = LanguageService.CurrentLanguage == "en";
        pnlSavedPdfCard.Visible = _snapshot?.Version != null;
        pnlProofCard.Visible = _snapshot?.Proof != null;
        bool locked = _busy || _recovery != ProofProductionRecovery.None || ViewingOldHistory;
        btnReload.Enabled = !_busy;
        btnRetry.Visible = _recovery == ProofProductionRecovery.RetryPending;
        btnRetry.Enabled = !_busy && _recovery == ProofProductionRecovery.RetryPending;
        pnlRecoveryBanner.Visible = _recovery != ProofProductionRecovery.None;
        lblRecoveryMessage.Text = _recovery == ProofProductionRecovery.RetryPending
            ? (en ? "Outcome unconfirmed. Retry the original request." : "Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.")
            : (en ? "Evidence changed. Close and reopen the dossier." : "Hồ sơ đã đổi. Đóng và mở lại hồ sơ để tiếp tục.");
        btnNewVersion.Visible = a.CanUpload && _snapshot?.Version != null && !_editingNewVersion;
        btnNewVersion.Enabled = !locked && a.CanUpload;
        btnNewVersion.Text = _snapshot?.Stage == "ChangesRequested"
            ? (en ? "Revise proof PDF" : "Sửa bản in thử theo yêu cầu")
            : (en ? "Prepare New Galley Proof" : "Tạo bản in thử mới");
        bool preparing = a.CanUpload && (_snapshot?.Version == null || _editingNewVersion);
        pnlUploadCard.Visible = preparing;
        btnSavePdf.Enabled = btnSelectPdf.Enabled = chkSourceCompared.Enabled = chkFormattingOnly.Enabled = !locked && a.CanUpload;
        txtUploadInternalNote.ReadOnly = locked || !a.CanUpload;
        btnUploadAndSend.Visible = preparing;
        btnUploadAndSend.Enabled = !locked && a.CanUpload;
        btnUploadAndSend.Text = en ? "Save PDF and send to author" : "Lưu PDF và gửi tác giả";
        btnUploadAndSend.BackColor = Color.FromArgb(29, 161, 242);
        btnUploadAndSend.ForeColor = Color.White;
        btnUploadFooter.Visible = preparing;
        btnUploadFooter.Enabled = !locked && a.CanUpload;
        btnSendProof.Enabled = btnSendFooter.Enabled = dtpDeadline.Enabled = !locked && a.CanSend;
        dtpDeadline.Enabled = !locked && (a.CanSend || preparing);
        txtSendInstructions.ReadOnly = locked || !(a.CanSend || preparing);
        pnlSendCard.Visible = a.CanSend || preparing;
        btnSendFooter.Visible = a.CanSend && !preparing;
        btnComplete.Visible = a.CanComplete && _snapshot?.Stage != "Ready";
        btnComplete.Enabled = !locked && btnComplete.Visible;
        bool files = !_busy && _recovery == ProofProductionRecovery.None && a.CanDownloadFile;
        btnOpenFile.Enabled = btnDownloadFile.Enabled = files && !string.IsNullOrWhiteSpace(_selectedFileKey);
        btnDownloadHistoryFile.Enabled = files && dgvHistory.CurrentRow?.Tag is ProofProductionVersion;
        string? notice = a.BlockReason;
        if (string.IsNullOrWhiteSpace(notice) && _snapshot?.Stage == "ChangesRequested")
            notice = a.CanUpload
                ? (en ? "Read the author's feedback, revise the PDF, then send it for approval again." : "Đọc phản hồi của tác giả, sửa PDF rồi gửi lại để tác giả duyệt.")

                : (en ? "The editor handles this proof change request. You can view the author's feedback below." : "Biên tập viên xử lý yêu cầu sửa bản in thử. Bạn có thể xem phản hồi của tác giả bên dưới.");
        pnlNoticeBanner.Visible = !string.IsNullOrWhiteSpace(notice);
        lblNoticeMessage.Text = notice ?? "";
        lblFooterHint.Text = "";
        lblFooterHint.Visible = false;
        ArrangeResponsiveLayout();
    }

    private void RenderFilesGrid()
    {
        string? currentKey = _selectedFileKey;
        _bindingFiles = true;
        dgvFiles.Rows.Clear();

        if (_snapshot?.Files == null || _snapshot.Files.Count == 0)
        {
            _bindingFiles = false;
            _selectedFileKey = null;
            btnOpenFile.Enabled = false;
            btnDownloadFile.Enabled = false;
            return;
        }

        int selectedIndex = -1;
        for (int i = 0; i < _snapshot.Files.Count; i++)
        {
            var f = _snapshot.Files[i];
            string shortHash = f.Hash.Length > 16
                ? $"{f.Hash.Substring(0, 8)}...{f.Hash.Substring(f.Hash.Length - 8)}"
                : f.Hash;

            int rowIdx = dgvFiles.Rows.Add(
                f.Key,
                f.Name,
                TranslateFileKind(f.Kind),
                FormatFileSize(f.Size),
                shortHash
            );

            if (f.Key == currentKey)
            {
                selectedIndex = rowIdx;
            }
        }

        if (selectedIndex >= 0 && selectedIndex < dgvFiles.Rows.Count)
        {
            dgvFiles.ClearSelection();
            dgvFiles.CurrentCell = dgvFiles.Rows[selectedIndex].Cells["colFileName"];
            dgvFiles.Rows[selectedIndex].Selected = true;
            _selectedFileKey = currentKey;
        }
        else
        {
            dgvFiles.ClearSelection();
            dgvFiles.CurrentCell = null;
            _selectedFileKey = null;
        }

        _bindingFiles = false;
        var perms = ProofProductionService.GetPermissions(_snapshot);
        btnOpenFile.Enabled = !_busy && _recovery == ProofProductionRecovery.None && perms.CanDownloadFile && !string.IsNullOrWhiteSpace(_selectedFileKey);
        btnDownloadFile.Enabled = btnOpenFile.Enabled;
    }

    private void RenderHistoryGrid()
    {
        var selected = (dgvHistory.CurrentRow?.Tag as ProofProductionVersion)?.Id;
        dgvHistory.Rows.Clear();
        if (_snapshot?.History == null || _snapshot.History.Count == 0)
        {
            RenderSelectedHistoryDetails();
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        foreach (var v in _snapshot.History.OrderByDescending(h => h.Number))
        {
            var atVn = v.AtUtc.UtcToVietnamTime();
            string statusStr = "—";
            if (v.ProofId.HasValue)
            {
                var receipt = _snapshot.Responses?.FirstOrDefault(r => r.Id == v.ProofId.Value);
                statusStr = receipt != null ? TranslateProofState(receipt.State) : (isEn ? "Sent" : "Đã gửi");
            }
            else
            {
                statusStr = isEn ? "Not sent" : "Chưa gửi";
            }

            string compStr = v.CompletedAtUtc.HasValue
                ? (isEn ? "Completed" : "Đã hoàn tất")
                : "—";

            int index = dgvHistory.Rows.Add(
                isEn ? $"v{v.Number}" : $"v{v.Number}",
                v.FileName,
                !string.IsNullOrWhiteSpace(v.EditorName) ? v.EditorName : $"Editor #{v.EditorId}",
                $"{atVn:dd/MM/yyyy HH:mm}",
                statusStr,
                compStr
            );
            dgvHistory.Rows[index].Tag = v;
        }

        if (dgvHistory.Rows.Count > 0)
        {
            dgvHistory.ClearSelection();
            var row = dgvHistory.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as ProofProductionVersion)?.Id == selected);
            dgvHistory.CurrentCell = row?.Cells[0]; if (row != null) row.Selected = true;
        }

        RenderSelectedHistoryDetails();
    }

    private void RenderSelectedHistoryDetails()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot?.History == null || dgvHistory.SelectedRows.Count == 0)
        {
            txtHistDetailText.Text = isEn ? "No version selected." : "Chưa chọn phiên bản nào.";
            btnDownloadHistoryFile.Enabled = false;
            return;
        }

        if (dgvHistory.SelectedRows[0].Tag is not ProofProductionVersion v)
        {
            txtHistDetailText.Text = string.Empty;
            btnDownloadHistoryFile.Enabled = false;
            return;
        }

        var atVn = v.AtUtc.UtcToVietnamTime();
        var sb = new System.Text.StringBuilder();

        sb.AppendLine(isEn ? $"--- GALLEY PROOF VERSION #{v.Number} ---" : $"--- PHIÊN BẢN BẢN IN THỬ #{v.Number} ---");
        sb.AppendLine(isEn ? $"File Name: {v.FileName}" : $"Tên file: {v.FileName}");
        sb.AppendLine(isEn ? $"File Size: {FormatFileSize(v.Size)}" : $"Dung lượng: {FormatFileSize(v.Size)}");
        sb.AppendLine(v.Basis.Title);
        sb.AppendLine(isEn ? $"Editor: {v.EditorName} (ID: {v.EditorId})" : $"Biên tập viên: {v.EditorName} (ID: {v.EditorId})");
        sb.AppendLine(isEn ? $"Saved At: {atVn:dd/MM/yyyy HH:mm}" : $"Thời điểm lưu: {atVn:dd/MM/yyyy HH:mm}");
        if (v.CompletedAtUtc.HasValue)
        {
            sb.AppendLine(isEn
                ? $"Completed At: {v.CompletedAtUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}"
                : $"Thời điểm hoàn tất: {v.CompletedAtUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm}");
        }
        sb.AppendLine();
        sb.AppendLine(isEn ? "Internal Note:" : "Ghi chú nội bộ:");
        sb.AppendLine(string.IsNullOrWhiteSpace(v.InternalNote) ? (isEn ? "(None)" : "(Không có)") : v.InternalNote);

        // Associated response
        var receipt = _snapshot.Responses?.FirstOrDefault(r => r.Id == v.ProofId);
        if (receipt == null && v.FileId > 0)
        {
            receipt = _snapshot.Responses?.FirstOrDefault(r => r.FileId == v.FileId);
        }

        sb.AppendLine();
        sb.AppendLine(isEn ? "--- AUTHOR PROOF RESPONSE ---" : "--- PHẢN HỒI CỦA TÁC GIẢ ---");
        if (receipt != null)
        {
            sb.AppendLine(isEn
                ? $"Status: {TranslateProofState(receipt.State)}"
                : $"Trạng thái: {TranslateProofState(receipt.State)}");
            sb.AppendLine(isEn
                ? $"Sent At: {receipt.SentAtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm}"
                : $"Thời điểm gửi: {receipt.SentAtUtc.UtcToVietnamTime():dd/MM/yyyy HH:mm}");
            if (receipt.Deadline.HasValue)
            {
                sb.AppendLine(isEn
                    ? $"Deadline: {receipt.Deadline.Value:dd/MM/yyyy HH:mm}"
                    : $"Hạn phản hồi: {receipt.Deadline.Value:dd/MM/yyyy HH:mm}");
            }
            if (receipt.RespondedAtUtc.HasValue)
            {
                sb.AppendLine(isEn
                    ? $"Responded At: {receipt.RespondedAtUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm} (by the author)"
                    : $"Thời điểm phản hồi: {receipt.RespondedAtUtc.Value.UtcToVietnamTime():dd/MM/yyyy HH:mm} (tác giả phản hồi)");
            }
            sb.AppendLine(isEn ? "Instructions:" : "Hướng dẫn đã gửi:");
            sb.AppendLine(string.IsNullOrWhiteSpace(receipt.Instructions) ? "—" : receipt.Instructions);
            sb.AppendLine(isEn ? "Author Note:" : "Ý kiến của tác giả:");
            sb.AppendLine(string.IsNullOrWhiteSpace(receipt.Note) ? "—" : receipt.Note);
        }
        else
        {
            sb.AppendLine(isEn ? "No author proof response for this version." : "Chưa gửi yêu cầu xác nhận cho phiên bản này.");
        }

        txtHistDetailText.Text = sb.ToString();

        // Check if file exists in Files list to enable download
        var fileInFiles = _snapshot.Files?.FirstOrDefault(f => f.Key == "proof-" + v.Id.ToString("N"));
        var perms = ProofProductionService.GetPermissions(_snapshot);
        btnDownloadHistoryFile.Enabled = !_busy && _recovery == ProofProductionRecovery.None && perms.CanDownloadFile && fileInFiles != null;
    }

    private static string FormatFileSize(long bytes)
    {
        if (bytes <= 0) return "0 B";
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }
}
