using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmQuyetDinhBanSua
{
    private sealed record DecisionItem(string Code, string Text, bool Enabled = true)
    {
        public override string ToString() => Text;
    }

    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(820, 580);


        UITheme.ApplyModernGridStyle(dgvFiles, enableContentSizing: false);
        dgvFiles.RowTemplate.Height = 32;
        dgvFiles.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvSourceReviews, enableContentSizing: false);
        dgvSourceReviews.RowTemplate.Height = 32;
        dgvSourceReviews.ColumnHeadersHeight = 34;

        dtpRevisionDue.MinDate = DateTimePicker.MinimumDateTime;
        dtpRevisionDue.Value = TimeZoneHelper.VietnamToday.AddDays(14);

        cboDecision.SelectedIndexChanged += (s, e) => UpdateDecisionFormVisibility();

        rdoScopeMajor.CheckedChanged += (s, e) =>
        {
            if (rdoScopeMajor.Checked)
            {
                // Major revision strictly requires re-review (true)
                rdoRereviewYes.Checked = true;
                rdoRereviewNo.Enabled = false;
            }
            else
            {
                rdoRereviewNo.Enabled = true;
            }
            UpdateDecisionFormVisibility();
        };

        rdoScopeMinor.CheckedChanged += (s, e) =>
        {
            if (rdoScopeMinor.Checked)
            {
                rdoRereviewNo.Enabled = true;
            }
            UpdateDecisionFormVisibility();
        };

        rdoRereviewYes.CheckedChanged += (s, e) => UpdateDecisionFormVisibility();
        rdoRereviewNo.CheckedChanged += (s, e) => UpdateDecisionFormVisibility();

        txtInternalReason.TextChanged += (s, e) => UpdateCounters();
        txtAuthorNotice.TextChanged += (s, e) => UpdateCounters();
        txtRereviewInstructions.TextChanged += (s, e) => UpdateCounters();

        PopulateDecisionCombo();
        UpdateDecisionFormVisibility();
        RevisionProposalLayout.Files(dgvFiles, colFileName, colFileGroup, colFileKind, colFileSize);
        RevisionProposalLayout.Reviews(dgvSourceReviews, colRevName, colRevDate, colRevRec);
        ConfigurePackageViewAction();
        HandleFormResize();
    }

    private void HandleFormResize()
    {
        if (pnlHeader.Width > 280)
        {
            lblArticleTitle.MaximumSize = Size.Empty;
        }
        FitReadableRevisionDecision();
    }

    #endregion

    #region Decision Combo Helpers

    private void PopulateDecisionCombo()
    {
        string currentCode = GetSelectedDecisionCode();
        bool isEn = LanguageService.CurrentLanguage == "en";

        var perms = RevisionDecisionService.GetPermissions(_snapshot);
        bool isStale = _snapshot?.Stage == "Stale";

        cboDecision.Items.Clear();
        cboDecision.Items.Add(new DecisionItem("", isEn ? "— Select Editor-in-Chief Decision —" : "— Chọn quyết định của Tổng biên tập —"));

        // Decisions enabled based on permissions & staleness
        if (perms.CanReturnToEditor)
        {
            cboDecision.Items.Add(new DecisionItem("ReturnToEditor", isEn ? "Return to Editor for Supplementation" : "Yêu cầu bổ sung"));
        }

        if (!isStale)
        {
            if (perms.CanAccept)
                cboDecision.Items.Add(new DecisionItem("Accept", isEn ? "Accept Manuscript for Publication" : "Chấp nhận đăng bài"));
            if (perms.CanReject)
                cboDecision.Items.Add(new DecisionItem("Reject", isEn ? "Reject Manuscript" : "Từ chối đăng"));
            if (perms.CanRequestRevision)
                cboDecision.Items.Add(new DecisionItem("RequestRevision", isEn ? "Request Author Revision" : "Yêu cầu sửa bản thảo"));
            if (perms.CanRequireRereview)
                cboDecision.Items.Add(new DecisionItem("RequireRereview", isEn ? "Require Re-review Round" : "Yêu cầu tổ chức tái phản biện"));
        }

        var saved = _snapshot?.Proposal?.Decision?.Draft.Decision;
        if (saved != null && !cboDecision.Items.Cast<DecisionItem>().Any(i => i.Code == saved))
            cboDecision.Items.Add(new DecisionItem(saved, RevisionProposalLayout.State(_snapshot!.Proposal!.State)));
        SetSelectedDecisionCode(currentCode);
    }

    private string GetSelectedDecisionCode()
    {
        if (cboDecision.SelectedItem is DecisionItem item)
        {
            return item.Code;
        }
        return string.Empty;
    }

    private void SetSelectedDecisionCode(string code)
    {
        for (int i = 0; i < cboDecision.Items.Count; i++)
        {
            if (cboDecision.Items[i] is DecisionItem item && item.Code == code)
            {
                cboDecision.SelectedIndex = i;
                return;
            }
        }
        cboDecision.SelectedIndex = 0;
    }

    #endregion

    #region Form Visibility & Field Toggle

    private void UpdateDecisionFormVisibility()
    {
        string decision = GetSelectedDecisionCode();
        bool isEn = LanguageService.CurrentLanguage == "en";

        switch (decision)
        {
            case "ReturnToEditor":
                lblInternalReasonTitle.Text = isEn
                    ? "Instructions for Editor:"
                    : "Lý do và yêu cầu gửi Biên tập viên:";
                pnlAuthorNotice.Visible = false;
                pnlRevisionScope.Visible = false;
                pnlRereviewInstructions.Visible = false;
                break;

            case "Accept":
            case "Reject":
                lblInternalReasonTitle.Text = isEn
                    ? "Internal Basis and Reasoning:"
                    : "Căn cứ nội bộ và Lý do:";
                pnlAuthorNotice.Visible = true;
                pnlRevisionScope.Visible = false;
                pnlRereviewInstructions.Visible = false;
                break;

            case "RequestRevision":
                lblInternalReasonTitle.Text = isEn
                    ? "Internal Basis and Reasoning:"
                    : "Căn cứ nội bộ và Lý do:";
                pnlAuthorNotice.Visible = true;
                pnlRevisionScope.Visible = true;
                pnlRereviewInstructions.Visible = rdoRereviewYes.Checked;
                break;

            case "RequireRereview":
                lblInternalReasonTitle.Text = isEn
                    ? "Internal Basis and Reasoning:"
                    : "Căn cứ nội bộ và Lý do:";
                pnlAuthorNotice.Visible = false;
                pnlRevisionScope.Visible = false;
                pnlRereviewInstructions.Visible = true;
                break;

            default:
                lblInternalReasonTitle.Text = isEn
                    ? "Internal Basis and Reasoning:"
                    : "Căn cứ nội bộ và Lý do:";
                pnlAuthorNotice.Visible = false;
                pnlRevisionScope.Visible = false;
                pnlRereviewInstructions.Visible = false;
                break;
        }

        UpdateCounters();
        UpdateControlPermissions();
    }

    private void UpdateCounters()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        int reasonLen = txtInternalReason.Text.Length;
        lblInternalCounter.Text = isEn
            ? $"{reasonLen} / 4000 characters (minimum 10)"
            : $"{reasonLen} / 4000 ký tự (tối thiểu 10 ký tự)";
        lblInternalCounter.ForeColor = (reasonLen is >0 and <10 || reasonLen > 4000)
            ? Color.FromArgb(220, 38, 38)
            : UITheme.TextSecondary;

        if (pnlAuthorNotice.Visible)
        {
            int noticeLen = txtAuthorNotice.Text.Length;
            lblAuthorNoticeCounter.Text = isEn
                ? $"{noticeLen} / 2000 characters (minimum 10)"
                : $"{noticeLen} / 2000 ký tự (tối thiểu 10 ký tự)";
            lblAuthorNoticeCounter.ForeColor = (noticeLen is >0 and <10 || noticeLen > 2000)
                ? Color.FromArgb(220, 38, 38)
                : UITheme.TextSecondary;
        }

        if (pnlRereviewInstructions.Visible)
        {
            int instLen = txtRereviewInstructions.Text.Length;
            lblRereviewInstCounter.Text = isEn
                ? $"{instLen} / 4000 characters (minimum 10)"
                : $"{instLen} / 4000 ký tự (tối thiểu 10 ký tự)";
            lblRereviewInstCounter.ForeColor = (instLen is >0 and <10 || instLen > 4000)
                ? Color.FromArgb(220, 38, 38)
                : UITheme.TextSecondary;
        }
    }

    #endregion

    #region Draft Builder

    public RevisionDecisionDraft BuildDecisionDraft()
    {
        string decision = GetSelectedDecisionCode();
        string internalReason = txtInternalReason.Text.Trim();
        string authorNotice = decision is "Accept" or "Reject" or "RequestRevision" ? txtAuthorNotice.Text.Trim() : string.Empty;

        string? scope = null;
        DateTime? due = null;
        bool? rereview = null;
        string? rereviewInst = null;

        if (decision == "RequestRevision")
        {
            scope = rdoScopeMajor.Checked ? "Major" : (rdoScopeMinor.Checked ? "Minor" : null);
            due = dtpRevisionDue.Value.Date;
            rereview = rdoRereviewYes.Checked ? true : (rdoRereviewNo.Checked ? false : null);
            if (rereview == true)
            {
                rereviewInst = txtRereviewInstructions.Text.Trim();
            }
        }
        else if (decision == "RequireRereview")
        {
            rereviewInst = txtRereviewInstructions.Text.Trim();
        }

        return new RevisionDecisionDraft(decision, internalReason, authorNotice, scope, due, rereview, rereviewInst);
    }

    #endregion

    #region Localization

    private void ApplyLocalizedTexts()
    {
        _supplementalEntry?.Refresh();
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Revision Decision · HUIT Journal of Science and Technology"
            : "Ra quyết định bản sửa · Tạp chí Khoa học và Công nghệ HUIT";

        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        lblEvidenceHeader.Text = isEn
            ? "Verified evidence submitted by Editor:"
            : "Tài liệu Biên tập viên đã trình:";

        lblBtvProposalHeader.Text = isEn
            ? "Editor's Revision Proposal:"
            : "Tờ trình của Biên tập viên:";

        lblSummaryTitle.Text = isEn
            ? "Author response and rebuttal summary:"
            : "Tóm tắt giải trình của tác giả:";

        lblFilesTitle.Text = isEn
            ? "Revision files frozen with proposal:"
            : "Bản sửa đã trình duyệt:";

        colFileName.HeaderText = isEn ? "File Name" : "Tên file";
        colFileGroup.HeaderText = isEn ? "Document type" : "Loại tài liệu";
        colFileKind.HeaderText = isEn ? "Kind" : "Loại file";
        colFileSize.HeaderText = isEn ? "Size" : "Dung lượng";

        btnOpenFile.Text = isEn ? "Open" : "Mở file";
        btnDownloadFile.Text = isEn ? "Download" : "Tải về";

        lblReviewsTitle.Text = isEn
            ? "Reviewer evaluation reports from source round:"
            : "Phiếu nhận xét làm căn cứ:";

        colRevName.HeaderText = isEn ? "Reviewer" : "Chuyên gia";
        colRevDate.HeaderText = isEn ? "Date" : "Ngày nộp";
        colRevRec.HeaderText = isEn ? "Recommendation" : "Kiến nghị";

        btnViewReview.Text = isEn ? "View Detailed Comments" : "Xem nhận xét chi tiết";

        lblCheckTitle.Text = isEn
            ? "Internal check note attached to proposal:"
            : "Biên bản kiểm tra bản sửa đính kèm tờ trình:";

        lblDecisionCardTitle.Text = isEn
            ? "Editor-in-Chief Decision:"
            : "Quyết định biên tập:";

        lblDecisionSelectTitle.Text = isEn
            ? "Select Decision:"
            : "Lựa chọn quyết định:";

        lblAuthorNoticeTitle.Text = isEn
            ? "Notice to author:"
            : "Thông báo gửi tác giả:";

        txtAuthorNotice.PlaceholderText = isEn
            ? "Enter official decision notification for the author..."
            : "Nhập nội dung thông báo gửi tác giả...";

        lblScopeTitle.Text = isEn ? "Required Revision Scope:" : "Phạm vi chỉnh sửa yêu cầu:";
        rdoScopeMinor.Text = isEn ? "Minor revision" : "Chỉnh sửa nhỏ";
        rdoScopeMajor.Text = isEn ? "Major revision" : "Chỉnh sửa lớn";

        lblDueTitle.Text = isEn ? "Revision Submission Due:" : "Hạn nộp bản sửa:";
        lblRereviewRequiredTitle.Text = isEn
            ? "Require re-review after receiving revised manuscript?"
            : "Yêu cầu tái phản biện sau khi nhận bản sửa:";

        rdoRereviewYes.Text = isEn ? "Yes" : "Có";
        rdoRereviewNo.Text = isEn ? "No" : "Không";

        lblRereviewInstTitle.Text = isEn
            ? "Re-review Scope and Instructions (10–4000 chars):"
            : "Phạm vi và Chỉ đạo tái phản biện:";

        txtRereviewInstructions.PlaceholderText = isEn
            ? "Enter specific instructions or scope for the re-review round..."
            : "Nhập phạm vi, yêu cầu hoặc chỉ đạo cụ thể cho vòng tái phản biện...";

        btnDecide.Text = isEn ? "Save Decision" : "Ban hành quyết định";

        lblStaleNotice.Text = isEn
            ? "The dossier changed after submission. Return it to the editor for updates before issuing a decision."
            : "Hồ sơ đã đổi so với lúc trình. Chỉ có thể trả lại Biên tập viên để bổ sung, chưa thể ra quyết định.";

        lblRereviewNotice.Text = isEn
            ? "Prior decision required a re-review round for this manuscript."
            : "Quyết định của vòng trước yêu cầu tái phản biện đối với bài báo này.";

        PopulateDecisionCombo();
        UpdateDecisionFormVisibility();

        if (_snapshot != null)
        {
            lblRevisionRound.Text = RevisionDecisionRoundCaption(_snapshot);

            btnHistory.Text = isEn ? "View proposals" : "Xem tờ trình";
        }

        RenderEvidence();
        UpdateControlPermissions();
    }

    #endregion

    #region Evidence Rendering

    private void RenderEvidence()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        // TBT views evidence frozen in snapshot.Proposal.Evidence
        var evidence = _snapshot?.Proposal?.Evidence;
        var proposal = _snapshot?.Proposal;

        if (proposal != null)
        {
            string date=DecisionTimestamp(proposal.AtUtc);
            lblBtvMeta.Text = isEn
                ? $"Submitted by: {proposal.EditorName} · Date: {date} · Recommendation: {TranslateRecommendation(proposal.Draft.Recommendation)}"
                : $"Biên tập viên: {proposal.EditorName} · Thời điểm: {date} · Đề xuất: {TranslateRecommendation(proposal.Draft.Recommendation)}";

            txtBtvSummary.Text = proposal.Draft.Summary;
        }
        else
        {
            lblBtvMeta.Text = isEn ? "(No proposal submitted)" : "(Chưa có tờ trình)";
            txtBtvSummary.Text = string.Empty;
        }

        // Author Summary
        txtAuthorSummary.Text = !string.IsNullOrWhiteSpace(evidence?.Summary)
            ? evidence.Summary
            : (isEn ? "(No author revision summary)" : "(Tác giả không ghi tóm tắt giải trình)");

        // Files
        _isBindingFiles = true;
        try
        {
            dgvFiles.Rows.Clear();
            if (evidence?.Files != null && evidence.Files.Count > 0)
            {
                int selIndex = -1;
                foreach (var f in evidence.Files)
                {
                    int idx = dgvFiles.Rows.Add(
                        f.Name,
                        TranslateFileGroup(f.Group),
                        f.Kind,
                        FormatFileSize(f.Size)
                    );
                    dgvFiles.Rows[idx].Tag = f;
                    if (_selectedFileId.HasValue && f.FileId == _selectedFileId.Value)
                    {
                        selIndex = idx;
                    }
                }

                if (selIndex >= 0 && selIndex < dgvFiles.Rows.Count)
                {
                    dgvFiles.ClearSelection();
                    dgvFiles.Rows[selIndex].Selected = true;
                    dgvFiles.CurrentCell = dgvFiles.Rows[selIndex].Cells[0];
                }
                else{_selectedFileId=null;dgvFiles.CurrentCell=null;dgvFiles.ClearSelection();}
            }
            else
            {
                _selectedFileId = null;dgvFiles.CurrentCell=null;dgvFiles.ClearSelection();
            }
            UpdateFileButtons();
        }
        finally
        {
            _isBindingFiles = false;
        }

        // Source Reviews
        int? selectedReview=(dgvSourceReviews.CurrentRow?.Tag as RevisionSourceReview)?.EvaluationId;
        dgvSourceReviews.Rows.Clear();
        if (evidence?.SourceReviews != null && evidence.SourceReviews.Count > 0)
        {
            foreach (var r in evidence.SourceReviews)
            {
                var local = r.EvaluatedAt.ToVietnamTime();
                int idx = dgvSourceReviews.Rows.Add(
                    r.ReviewerName,
                    r.EvaluatedAt==default?"—":local.ToString("dd/MM/yyyy"),
                    r.Recommendation ?? "—"
                );
                dgvSourceReviews.Rows[idx].Tag = r;
            }

            var target=dgvSourceReviews.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>(r.Tag as RevisionSourceReview)?.EvaluationId==selectedReview);
            if (selectedReview.HasValue&&target!=null)
            {
                dgvSourceReviews.CurrentCell=target.Cells[0];target.Selected = true;
                btnViewReview.Enabled = !_isBusy;
            }
            else{dgvSourceReviews.CurrentCell=null;dgvSourceReviews.ClearSelection();btnViewReview.Enabled=false;}
        }
        else
        {
            btnViewReview.Enabled = false;
        }

        // Latest Check
        var subId = evidence?.SubmissionId;
        var checks = evidence?.Checks;
        var latestCheck = subId.HasValue
            ? checks?.Where(c => c.SubmissionId == subId.Value).OrderByDescending(c => c.AtUtc).FirstOrDefault()
            : null;

        if (latestCheck != null)
        {
            string date=DecisionTimestamp(latestCheck.AtUtc);
            lblCheckMeta.Text = isEn
                ? $"Checked by: {latestCheck.EditorName} ({date}) · Outcome: {TranslateCheckOutcome(latestCheck.Draft.Outcome)}"
                : $"Người đối chiếu: {latestCheck.EditorName} ({date}) · Kết luận: {TranslateCheckOutcome(latestCheck.Draft.Outcome)}";

            txtCheckFindings.Text = latestCheck.Draft.Findings;
        }
        else
        {
            lblCheckMeta.Text = isEn ? "No check note attached" : "Không có biên bản đối chiếu đính kèm";
            txtCheckFindings.Text = string.Empty;
        }
    }

    private void DgvFiles_SelectionChanged(object? sender, EventArgs e)
    {
        if (_isBindingFiles) return;

        if (dgvFiles.CurrentRow?.Tag is RevisionIntakeFile file)
        {
            _selectedFileId = file.FileId;
        }
        else
        {
            _selectedFileId = null;
        }

        UpdateFileButtons();
    }

    private void UpdateFileButtons()
    {
        bool canDownload = RevisionDecisionService.GetPermissions(_snapshot).CanDownloadFile && !_isBusy &&_recovery==RevisionDecisionRecovery.None&& _selectedFileId.HasValue;
        btnOpenFile.Enabled = canDownload;
        btnDownloadFile.Enabled = canDownload;
    }

    #endregion

    #region Permissions & Control States

    private void UpdateControlPermissions()
    {
        _supplementalEntry?.Refresh();
        UpdatePackageViewAction();
        if (_snapshot == null)
        {
            cboDecision.Enabled = false;
            txtInternalReason.ReadOnly = true;
            txtAuthorNotice.ReadOnly = true;
            txtRereviewInstructions.ReadOnly = true;
            dtpRevisionDue.Enabled = false;
            rdoScopeMinor.Enabled = rdoScopeMajor.Enabled = rdoRereviewYes.Enabled = rdoRereviewNo.Enabled = false;
            btnDecide.Enabled = false;
            btnOpenFile.Enabled = false;
            btnDownloadFile.Enabled = false;
            btnViewReview.Enabled = false;
            btnHistory.Enabled = false;
            pnlStaleBanner.Visible = false;
            pnlRereviewNoticeBanner.Visible = false;
            btnDecide.Visible=false;if(_supplementalButton!=null)_supplementalButton.Visible=false;
            FitReadableRevisionDecision();
            return;
        }

        bool isStale = _snapshot.Stage == "Stale";
        pnlStaleBanner.Visible = isStale;
        pnlRereviewNoticeBanner.Visible = _snapshot.RereviewRequired;

        var perms = RevisionDecisionService.GetPermissions(_snapshot);
        bool hasAnyDecision = perms.CanReturnToEditor || (!isStale && (perms.CanAccept || perms.CanReject || perms.CanRequestRevision || perms.CanRequireRereview));
        btnDecide.Visible=hasAnyDecision;

        bool canDecide = hasAnyDecision && !_isBusy && _recovery == RevisionDecisionRecovery.None;
        dtpRevisionDue.Enabled = canDecide;
        rdoScopeMinor.Enabled = rdoScopeMajor.Enabled = rdoRereviewYes.Enabled = canDecide;
        rdoRereviewNo.Enabled = canDecide && !rdoScopeMajor.Checked;

        cboDecision.Enabled = canDecide;
        txtInternalReason.ReadOnly = !canDecide;
        txtInternalReason.BackColor = canDecide ? Color.White : Color.FromArgb(248, 250, 252);
        txtAuthorNotice.ReadOnly = !canDecide;
        txtAuthorNotice.BackColor = canDecide ? Color.White : Color.FromArgb(248, 250, 252);
        txtRereviewInstructions.ReadOnly = !canDecide;
        txtRereviewInstructions.BackColor = canDecide ? Color.White : Color.FromArgb(248, 250, 252);

        btnDecide.Enabled = canDecide && CanSaveSelectedDecision();
        btnHistory.Enabled = !_isBusy &&perms.CanView&& _snapshot.History?.Count > 0;
        if (_snapshot.Proposal?.Decision != null)
            lblDecisionCardTitle.Text = RevisionProposalLayout.State(_snapshot.Proposal.State);
        btnViewReview.Enabled = !_isBusy &&perms.CanView&& dgvSourceReviews.CurrentRow != null;

        UpdateFileButtons();
        FitReadableRevisionDecision();
    }

    #endregion

    #region Formatting & Translations

    private static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }

    private static string TranslateFileGroup(string group)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (group, isEn) switch
        {
            ("Clean", true) => "Clean Revision",
            ("Clean", false) => "Bản đã sửa",
            ("Response", true) => "Response Letter",
            ("Response", false) => "Bản giải trình",
            ("Tracked", true) => "Tracked Changes",
            ("Tracked", false) => "Bản có đánh dấu chỗ sửa",
            ("Previous", true) => "Previous File",
            ("Previous", false) => "Bản cũ",
            ("History", true) => "History",
            ("History", false) => "Lịch sử nộp",
            _ => group
        };
    }

    private static string TranslateRecommendation(string rec)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (rec, isEn) switch
        {
            ("RequireAdditionalReview", true) => "Require supplemental review",
            ("RequireAdditionalReview", false) => "Yêu cầu phản biện bổ sung",
            ("Accept", true) => "Accept Manuscript",
            ("Accept", false) => "Chấp nhận đăng",
            ("Reject", true) => "Reject Manuscript",
            ("Reject", false) => "Từ chối đăng",
            ("RequestRevision", true) => "Request Further Revision",
            ("RequestRevision", false) => "Yêu cầu sửa bản thảo",
            ("RequireRereview", true) => "Require Re-review",
            ("RequireRereview", false) => "Tổ chức tái phản biện",
            ("SeekGuidance", true) => "Seek Editor-in-Chief Guidance",
            ("SeekGuidance", false) => "Xin ý kiến chỉ đạo Tổng biên tập",
            _ => rec
        };
    }

    private static string TranslateCheckOutcome(string outcome)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return (outcome, isEn) switch
        {
            ("Complete", true) => "Complete / Fully Addressed",
            ("Complete", false) => "Đã đối chiếu đủ nội dung",
            ("NeedsSupplement", true) => "Needs Supplement",
            ("NeedsSupplement", false) => "Còn thiếu / Yêu cầu bổ sung",
            ("NeedsEicClarification", true) => "Needs Editor-in-Chief Clarification",
            ("NeedsEicClarification", false) => "Cần Tổng biên tập làm rõ",
            _ => outcome
        };
    }

    #endregion

    private bool CanSaveSelectedDecision()
    {
        var access = RevisionDecisionService.GetPermissions(_snapshot);
        return GetSelectedDecisionCode() switch {
            "ReturnToEditor" => access.CanReturnToEditor, "Accept" => access.CanAccept,
            "Reject" => access.CanReject, "RequestRevision" => access.CanRequestRevision,
            "RequireRereview" => access.CanRequireRereview, _ => false };
    }
}
