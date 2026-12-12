using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmGiaiQuyetVuViec
{
    private sealed record DropdownItem(string Value, string Text)
    {
        public override string ToString() => Text;
    }

    private sealed record AuthorityItem(int Id, string Name, string Email)
    {
        public override string ToString() => $"{Name} ({Email})";
    }

    private sealed record DecisionItem(Guid Id, string Kind, string Decision, int ActorId, string ActorName, DateTime AtUtc)
    {
        public override string ToString() => $"{Kind} ({Decision}) - {ActorName} ({AtUtc.ToVietnamTime():dd/MM/yyyy HH:mm})";
    }

    private void ConfigureCustomLayout()
    {
        foreach(var flow in new[]{flpIntakeEvidenceButtons,flpEvidenceButtons,flpHistEvidenceButtons}) WorkflowFileActionsLayout.Configure(flow);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1020, 720);

        // Apply modern grid styling
        foreach (var grid in new[] { dgvAuthors, dgvTasks, dgvActions })
        {
            UITheme.ApplyModernGridStyle(grid, enableContentSizing: false);
            grid.Font = new Font("Segoe UI", 11F);
            grid.DefaultCellStyle.Font = grid.Font;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            grid.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 42);
            grid.RowTemplate.Height = EditorialDialogLayout.Px(this, 44);
            grid.ColumnHeadersHeight = EditorialDialogLayout.Px(this, 38);
        }

        foreach (var grid in new[] { dgvAuthors, dgvTasks, dgvActions })
        {
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible)
                {
                    col.MinimumWidth = col.Name.Contains("Name") || col.Name.Contains("Reviewer") ? 180
                        : col.Name.Contains("Email") ? 180
                        : col.Name.Contains("Note") ? 160
                        : 70;
                }
            }
        }

        dgvActions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        foreach (DataGridViewColumn col in dgvActions.Columns) col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        dgvActions.Font = new Font("Segoe UI", 11F);
        dgvActions.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        dgvActions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        dgvActions.RowTemplate.MinimumHeight = EditorialDialogLayout.Px(this, 42);
        dgvActions.RowTemplate.Height = EditorialDialogLayout.Px(this, 44);

        flpHeaderButtons.Dock = DockStyle.Top;
        flpIntakeEvidenceButtons.WrapContents = false;
        flpEvidenceButtons.WrapContents = false;
        flpLocalEvidenceButtons.WrapContents = false;
        flpHistEvidenceButtons.WrapContents = false;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        lblFooterHint.Dock = DockStyle.Top;
        lblFooterHint.AutoSize = true;

        txtProcessBasis.MaxLength = 4000;
        txtResponseNote.MaxLength = 4000;
        txtFindings.MaxLength = 4000;
        txtAuthorMessage.MaxLength = 4000;
        txtSaveNote.MaxLength = 4000;
        txtSubmitNote.MaxLength = 4000;
        txtReturnNote.MaxLength = 4000;
        txtDecideNote.MaxLength = 4000;

        PopulateDropdownItems();
        SizeChanged += (_, _) => HandleFormResize();

        pnlHistorySplit.Orientation = Orientation.Horizontal;
        pnlHistorySplit.SplitterDistance = 240;
        pnlHistorySplit.SizeChanged += (_, _) =>
        {
            if (pnlHistorySplit.Height > 360)
                pnlHistorySplit.SplitterDistance = pnlHistorySplit.Height / 2;
        };

        pnlHistDetailScroll.AutoScroll = true;

        foreach (var label in ControlsRecursive(this).OfType<Label>())
            label.UseMnemonic = false;

        HandleFormResize();
    }

    private static System.Collections.Generic.IEnumerable<Control> ControlsRecursive(Control c)
    {
        foreach (Control child in c.Controls)
        {
            yield return child;
            foreach (var descendant in ControlsRecursive(child))
                yield return descendant;
        }
    }

    private static void SelectValue(QL_TapChi_WinForms.UI.Components.RadioChoiceGroup box,string? value)
    { box.SelectedIndex = -1; for(int i=0;i<box.Items.Count;i++) if(box.Items[i] is DropdownItem item && item.Value==value) {box.SelectedIndex=i;break;} }
    private void PopulateDropdownItems()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        string response = _bindFresh ? (_snapshot?.Version?.ResponseState ?? "Pending") : GetSelectedResponseState();
        cboResponseState.Items.Clear();
        cboResponseState.Items.Add(new DropdownItem("Received", isEn ? "Response Received" : "Đã nhận giải trình"));
        cboResponseState.Items.Add(new DropdownItem("NotApplicableByPolicy", isEn ? "Not Applicable by Policy" : "Không yêu cầu theo quy chế"));
        cboResponseState.Items.Add(new DropdownItem("Pending", isEn ? "Pending Response" : "Chưa hoàn tất giải trình"));
        SelectValue(cboResponseState, response);

        PopulateFindingsDropdown();
    }

    private void PopulateFindingsDropdown()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string caseType = _snapshot?.Basis.Intake.Type ?? "Conflict";

        int prevFindingIdx = cboFinding.SelectedIndex;
        string? prevVal = _bindFresh ? (_snapshot?.Version?.Finding ?? "Unresolved") : (cboFinding.SelectedItem as DropdownItem)?.Value;

        cboFinding.Items.Clear();

        switch (caseType)
        {
            case "Appeal":
                cboFinding.Items.Add(new DropdownItem("AppealReviewed", isEn ? "Appeal Grounds Reviewed" : "Đã xem xét căn cứ khiếu nại"));
                cboFinding.Items.Add(new DropdownItem("Unresolved", isEn ? "Inconclusive / Unresolved" : "Chưa đủ căn cứ"));
                break;

            case "Conflict":
                cboFinding.Items.Add(new DropdownItem("NoViolation", isEn ? "No Violation Identified" : "Không xác định có vi phạm"));
                cboFinding.Items.Add(new DropdownItem("RemedyVerified", isEn ? "Conflict Remedy Verified" : "Đã xác minh việc khắc phục"));
                cboFinding.Items.Add(new DropdownItem("Unresolved", isEn ? "Inconclusive / Unresolved" : "Chưa đủ căn cứ"));
                break;

            case "Ethics":
            default:
                cboFinding.Items.Add(new DropdownItem("NoViolation", isEn ? "No Violation Identified" : "Không xác định có vi phạm"));
                cboFinding.Items.Add(new DropdownItem("ViolationConfirmed", isEn ? "Ethics Violation Confirmed" : "Đã xác minh vi phạm"));
                cboFinding.Items.Add(new DropdownItem("Unresolved", isEn ? "Inconclusive / Unresolved" : "Chưa đủ căn cứ"));
                break;
        }

        int matchIdx = -1;
        if (!string.IsNullOrEmpty(prevVal))
        {
            for (int i = 0; i < cboFinding.Items.Count; i++)
            {
                if (cboFinding.Items[i] is DropdownItem item && item.Value == prevVal)
                {
                    matchIdx = i;
                    break;
                }
            }
        }

        cboFinding.SelectedIndex = matchIdx >= 0 ? matchIdx : 0;
    }

    private void PopulateProposedOutcomes()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        string respState = (cboResponseState.SelectedItem as DropdownItem)?.Value ?? "Pending";
        string finding = (cboFinding.SelectedItem as DropdownItem)?.Value ?? "Unresolved";
        Guid? decId = (cboReconsiderDecision.SelectedItem as DecisionItem)?.Id;

        var allowed = ConcernResolutionService.GetAllowedOutcomes(_snapshot.Basis, respState, finding, decId);
        string? prevVal = _bindFresh ? _snapshot.Version?.ProposedOutcome : (cboProposedOutcome.SelectedItem as DropdownItem)?.Value;

        cboProposedOutcome.Items.Clear();
        foreach (var outcome in allowed)
        {
            cboProposedOutcome.Items.Add(new DropdownItem(outcome, TranslateOutcome(outcome, isEn)));
        }

        int matchIdx = -1;
        if (!string.IsNullOrEmpty(prevVal))
        {
            for (int i = 0; i < cboProposedOutcome.Items.Count; i++)
            {
                if (cboProposedOutcome.Items[i] is DropdownItem item && item.Value == prevVal)
                {
                    matchIdx = i;
                    break;
                }
            }
        }

        if (matchIdx >= 0)
        {
            cboProposedOutcome.SelectedIndex = matchIdx;
        }
        else if (cboProposedOutcome.Items.Count > 0)
        {
            cboProposedOutcome.SelectedIndex = 0;
        }
    }

    private void PopulateDecisionOutcomes()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        var allowed = _snapshot.Version != null
            ? ConcernResolutionService.GetAllowedOutcomes(_snapshot.Version)
            : Array.Empty<string>();

        string? prevVal = _bindFresh ? null : (cboDecisionOutcome.SelectedItem as DropdownItem)?.Value;

        cboDecisionOutcome.Items.Clear();
        foreach (var outcome in allowed)
        {
            cboDecisionOutcome.Items.Add(new DropdownItem(outcome, TranslateOutcome(outcome, isEn)));
        }

        int matchIdx = -1;
        if (!string.IsNullOrEmpty(prevVal))
        {
            for (int i = 0; i < cboDecisionOutcome.Items.Count; i++)
            {
                if (cboDecisionOutcome.Items[i] is DropdownItem item && item.Value == prevVal)
                {
                    matchIdx = i;
                    break;
                }
            }
        }

        if (matchIdx >= 0)
        {
            cboDecisionOutcome.SelectedIndex = matchIdx;
        }
        else if (cboDecisionOutcome.Items.Count > 0)
        {
            cboDecisionOutcome.SelectedIndex = -1;
        }

        UpdateOutcomeConsequenceText();
    }

    private void UpdateOutcomeConsequenceText()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string outcome = (cboDecisionOutcome.SelectedItem as DropdownItem)?.Value ?? "";

        lblOutcomeConsequenceText.Text = outcome switch
        {
            "KeepSuspended" => isEn
                ? "Keep Suspended: Dossier transitions to FollowUp. Article remains on hold for further investigation. Author notification queued separately."
                : "Tiếp tục theo dõi phản ánh. Bài vẫn tạm dừng để Biên tập viên bổ sung tài liệu. Thư thông báo tác giả được xếp hàng chờ gửi.",
            "CloseNoAction" => isEn
                ? "Close Case (No Action): Hold for this concern case is released. Manuscript retains its current academic workflow stage."
                : "Đóng phản ánh vì không có vi phạm cần xử lý. Gỡ tạm dừng do phản ánh này; tiến trình bài giữ nguyên.",
            "UpholdDecision" => isEn
                ? "Uphold Decision: Appealed decision is upheld. Case is closed and hold is released."
                : "Giữ quyết định bị khiếu nại. Đóng phản ánh, gỡ tạm dừng do phản ánh này; trạng thái bài giữ nguyên.",
            "ReopenDecision" => isEn
                ? "Reopen Decision: Article status transitions to 'Chờ quyết định'. Editor prepares a new proposal, and independent Editor-in-Chief decides on full records."
                : "Xem xét lại quyết định. Biên tập viên cần lập tờ trình mới để Tổng biên tập duyệt.",
            "RejectForViolation" => isEn
                ? "Reject for Violation: Article is rejected for confirmed ethics violation. Active reviews and proof tasks are cancelled; permanent violation record kept."
                : "Từ chối bài báo do vi phạm đạo đức xuất bản đã xác minh. Bài chuyển sang 'Từ chối', hủy các phân công phản biện đang hoạt động và hồ sơ chế bản đang chờ.",
            "ResumeAfterRemedy" => isEn
                ? "Resume After Remedy: Conflict remedy is verified. Hold is released and normal academic workflow resumes."
                : "Tiếp tục xử lý bài sau khi xác minh đã khắc phục xung đột lợi ích. Hủy công việc của người liên quan nếu có và gỡ tạm dừng do phản ánh này. Tiến trình bài giữ nguyên.",
            _ => "—"
        };
    }

    private void HandleFormResize()
    {
        if (pnlHeader.Width > 280)
        {
            lblArticleTitle.MaximumSize = Size.Empty;
        }
        foreach (var label in new[] { lblHistDetailTitle, lblHistOutcomeInfo, lblHistEvidenceInfo, lblOutcomeConsequenceText, lblNoticeMessage, lblOutcomeMessage, lblErrorMessage, lblRecoveryMessage })
        {
            label.MaximumSize = new Size(Math.Max(300, ClientSize.Width - 60), 0);
        }
        lblFooterHint.MaximumSize = new Size(Math.Max(300, ClientSize.Width - 50), 0);
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        _rendering = true;
        try
        {
            Text = isEn
                ? "Concern Verification Dossier & Independent Resolution"
                : "Xử lý phản ánh";

            // Header buttons
            btnClose.Text = isEn ? "Close" : "Đóng";
            btnReload.Text = isEn ? "Reload" : "Tải lại";
            btnRetry.Text = isEn ? "Retry" : "Thử lại";
            btnCloseFooter.Text = isEn ? "Close" : "Đóng";

            // Tabs
            tabIntakeBasis.Text = isEn ? "Intake and Source" : "Phản ánh đã tiếp nhận";
            tabResolution.Text = isEn ? "Verification and Resolution" : "Xác minh và Giải quyết";
            tabHistory.Text = isEn ? "History" : "Lịch sử";

            // Tab 1: Intake Details Card
            lblIntakeDetailsTitle.Text = isEn
                ? "Initial concern dossier"
                : "Phản ánh đã tiếp nhận";
            lblMetaIntakeTypeTitle.Text = isEn ? "Concern Classification:" : "Loại phản ánh:";
            lblMetaIntakeReporterTitle.Text = isEn ? "Reporter / Intake Source:" : "Người phản ánh:";
            lblMetaIntakeContactTitle.Text = isEn ? "Contact Information:" : "Thông tin liên hệ:";
            lblMetaIntakeAppealedTitle.Text = isEn ? "Appealed Decision:" : "Quyết định bị khiếu nại:";
            lblMetaIntakeImplicatedTitle.Text = isEn ? "Implicated Participants:" : "Cá nhân liên quan:";
            lblMetaIntakeAssessmentTitle.Text = isEn ? "Initial Triage Direction:" : "Hướng xử lý ban đầu:";
            lblIntakeReportTitle.Text = isEn ? "Reported Concern Content:" : "Nội dung phản ánh:";
            lblIntakeVerificationTitle.Text = isEn ? "Initial Editor Verification Findings:" : "Kết quả kiểm tra ban đầu:";
            btnOpenIntakePdf.Text = isEn ? "Open PDF" : "Mở PDF";
            btnDownloadIntakePdf.Text = isEn ? "Download PDF" : "Tải về";

            // Tab 1: Source Details Card
            lblSourceDetailsTitle.Text = isEn
                ? "2. Manuscript Details and Editorial Decisions:"
                : "Thông tin bài báo";
            lblMetaSourceStatusTitle.Text = isEn ? "Current Article Status:" : "Trạng thái bài hiện tại:";
            lblMetaSourceRevisionTitle.Text = isEn ? "Source verification:" : "Kiểm tra thông tin bài:";
            lblAuthorsTitle.Text = isEn ? "Article Authors and Co-Authors:" : "Tác giả";
            colAuthorName.HeaderText = isEn ? "Full Name" : "Họ và tên";
            colAuthorEmail.HeaderText = isEn ? "Email" : "Email";
            lblTasksTitle.Text = isEn ? "Review Assignments and Workflow Tasks:" : "Danh sách phân công phản biện và tiến trình:";
            colTaskId.HeaderText = isEn ? "ID" : "Mã";
            colTaskReviewer.HeaderText = isEn ? "Reviewer" : "Chuyên gia phản biện";
            colTaskState.HeaderText = isEn ? "State" : "Trạng thái";
            colTaskHasReview.HeaderText = isEn ? "Has Review" : "Đã nộp phiếu";
            lblDecisionsTitle.Text = isEn ? "Issued Editorial Decisions:" : "Các quyết định đã ban hành:";

            // Tab 2: Authority Card
            lblAuthorityTitle.Text = isEn
                ? "Assign Independent Editor-in-Chief for Resolution:"
                : "Tổng biên tập phụ trách giải quyết:";

            // Tab 2: Process Basis Card
            lblProcessBasisCardTitle.Text = isEn
                ? "Policy Basis and Author Response Verification:"
                : "Căn cứ và giải trình";
            lblProcessBasisTitle.Text = isEn
                ? "Policy Grounds and Authority Assignment Basis (20 – 4000 chars):"
                : "Căn cứ xử lý:";
            lblResponseStateTitle.Text = isEn
                ? "Author / Implicated Party Response Status:"
                : "Tình trạng giải trình:";
            lblResponseNoteTitle.Text = isEn
                ? "Response Verification and Policy Check Note (20 – 4000 chars):"
                : "Nội dung giải trình:";

            // Tab 2: Findings Card
            lblFindingsCardTitle.Text = isEn
                ? "Verification Findings and Proposed Resolution:"
                : "Kết quả xác minh và đề xuất";
            lblFindingTitle.Text = isEn ? "Verification Finding:" : "Kết luận xác minh:";
            lblFindingsTitle.Text = isEn
                ? "Findings Details and Supporting Basis (20 – 4000 chars):"
                : "Chi tiết kết quả xác minh:";
            lblProposedOutcomeTitle.Text = isEn ? "Editor Proposed Resolution Outcome:" : "Đề xuất hướng xử lý của Biên tập viên:";
            lblReconsiderDecisionTitle.Text = isEn ? "Academic Decision Proposed for Reconsideration:" : "Quyết định cần xem xét lại:";

            // Tab 2: Evidence Card
            lblEvidenceCardTitle.Text = isEn
                ? "Verification Dossier and Assignment PDF Document (max 30 MB):"
                : "Hồ sơ xác minh PDF (tối đa 30 MB):";
            btnOpenFile.Text = isEn ? "Open PDF" : "Mở PDF";
            btnDownloadFile.Text = isEn ? "Download PDF" : "Tải về";
            lblLocalEvidenceTitle.Text = isEn
                ? "Select New Verification PDF Document (max 30 MB):"
                : "Thay file xác minh:";
            btnBrowseLocalPdf.Text = isEn ? "Browse PDF..." : "Chọn file";
            btnClearLocalPdf.Text = isEn ? "Clear" : "Bỏ chọn";

            // Tab 2: Action Card
            lblActionCardTitle.Text = isEn
                ? "Resolution Action and Independent Decision:"
                : "Xử lý hồ sơ";
            radSave.Text = isEn ? "Save Verification Dossier" : "Lưu hồ sơ giải quyết";
            radSubmit.Text = isEn ? "Submit to Independent Editor-in-Chief" : "Trình Tổng biên tập phê duyệt";
            radReturn.Text = isEn ? "Return to Editor" : "Trả Biên tập viên xác minh lại";
            radDecide.Text = isEn ? "Issue decision" : "Ban hành quyết định giải quyết";

            lblDecisionOutcomeTitle.Text = isEn
                ? "Independent Editor-in-Chief Resolution Decision Outcome:"
                : "Quyết định giải quyết:";
            lblAuthorMessageTitle.Text = isEn
                ? "Official Resolution Notice to Author (10 – 4000 chars):"
                : "Thông báo gửi tác giả:";
            lblNoteTitle.Text = isEn
                ? "Action Grounds / Directive Note (10 – 4000 chars):"
                : "Ghi chú xử lý:";

            chkAcknowledged.Text = isEn
                ? "I have verified the policy basis, response evidence, and procedural independence"
                : "Tôi đã kiểm tra hồ sơ và bằng chứng";

            // Tab 3: History & Audits
            lblActionsHeader.Text = isEn ? "Decision and action history" : "Lịch sử quyết định và thao tác";
            colActAt.HeaderText = isEn ? "Time" : "Thời điểm";
            colActName.HeaderText = isEn ? "Action" : "Thao tác";
            colActActor.HeaderText = isEn ? "Actor" : "Người thực hiện";
            colActRole.HeaderText = isEn ? "Role" : "Vai trò";
            colActOutcome.HeaderText = isEn ? "Outcome" : "Kết quả";
            colActNote.HeaderText = isEn ? "Note" : "Ghi chú";

            lblHistDetailTitle.Text = isEn
                ? "Concern dossier at the time of this action:"
                : "Chi tiết lần xử lý";
            lblHistProcessBasisTitle.Text = isEn ? "Policy and Assignment Basis:" : "Căn cứ xử lý:";
            lblHistResponseTitle.Text = isEn ? "Response Verification at That Time:" : "Ghi nhận giải trình lúc đó:";
            lblHistFindingsTitle.Text = isEn ? "Verification Findings at That Time:" : "Kết quả xác minh lúc đó:";
            lblHistAuthorMsgTitle.Text = isEn ? "Author Message at That Time:" : "Thông báo gửi tác giả:";
            btnOpenFileHistory.Text = isEn ? "Open PDF" : "Mở PDF";
            btnDownloadHistoryFile.Text = isEn ? "Download PDF" : "Tải về";

            lblFooterHint.Text = isEn
                ? "Please carefully review policy grounds and check the acknowledgment before proceeding."
                : "Xác nhận đã kiểm tra hồ sơ trước khi tiếp tục.";

            PopulateDropdownItems();

            if (_snapshot != null)
            {
                UpdateStageBadge(_snapshot.Stage);
                RenderIntakeTab();
                RenderResolutionTab();
                RenderActionsGrid();
            }

            UpdateControlPermissions();
            UpdateCounters();
            UpdateFooterButton();
        }
        finally
        {
            _rendering = false;
        }
    }

    private void UpdateStageBadge(string stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        (string text, Color bg, Color fg) = stage switch
        {
            "Preparing" => (isEn ? "PREPARING" : "CHƯA TRÌNH", Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105)),
            "Editing" => (isEn ? "VERIFICATION IN PROGRESS" : "Biên tập viên ĐANG LẬP HỒ SƠ", Color.FromArgb(224, 242, 254), Color.FromArgb(3, 105, 161)),
            "PendingAuthority" => (isEn ? "PENDING INDEPENDENT Editor-in-Chief" : "CHỜ DUYỆT", Color.FromArgb(254, 243, 199), Color.FromArgb(180, 83, 9)),
            "Returned" => (isEn ? "RETURNED FOR REVISION" : "Tổng biên tập TRẢ BỔ SUNG", Color.FromArgb(254, 226, 226), Color.FromArgb(185, 28, 28)),
            "FollowUp" => (isEn ? "FOLLOW-UP · HOLD" : "THEO DÕI THÊM · TẠM DỪNG", Color.FromArgb(238, 242, 255), Color.FromArgb(67, 56, 202)),
            "Resolved" => (isEn ? "CASE RESOLVED" : "ĐÃ GIẢI QUYẾT XONG", Color.FromArgb(220, 252, 231), Color.FromArgb(22, 101, 52)),
            _ => (stage, Color.FromArgb(241, 245, 249), Color.FromArgb(71, 85, 105))
        };

        lblStageBadge.Text = text;
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        string role = _snapshot?.WorkRole ?? (AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? "EIC" : "Editor");
        lblRoleBadge.Text = role == "EIC"
            ? (isEn ? "ROLE: INDEPENDENT Editor-in-Chief" : "TỔNG BIÊN TẬP")
            : (isEn ? "ROLE: EDITOR" : "BIÊN TẬP VIÊN");
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        lblWithdrawalBadge.Visible = _snapshot?.Basis.WithdrawalPending == true;

        if (_snapshot != null)
        {
            lblArticleCodeAndStatus.Text = isEn
                ? $"{_snapshot.ArticleCode} · Article Status: {_snapshot.Basis.Source.ArticleStatus}"
                : $"{_snapshot.ArticleCode} · Trạng thái bài hiện tại: {_snapshot.Basis.Source.ArticleStatus}";
            lblArticleTitle.Text = _snapshot.Basis.Source.Title;
        }
    }

    private void PopulateAuthoritiesDropdown()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null) return;

        var implicated = _snapshot.Basis.Intake.ImplicatedIds;
        Guid? reconsiderDecisionId = (cboReconsiderDecision.SelectedItem as DecisionItem)?.Id;
        int? decisionActorId = reconsiderDecisionId.HasValue
            ? _snapshot.Basis.Source.Decisions.FirstOrDefault(d => d.Id == reconsiderDecisionId.Value)?.ActorId
            : null;
        string contact = _snapshot.Basis.Intake.Contact.Trim().ToLowerInvariant();


        cboAuthorities.Items.Clear();
        foreach (var auth in _snapshot.Authorities)
        {
            // 1. Exclude implicated participants
            if (implicated.Contains(auth.Id)) continue;
            // 2. Exclude decision actor
            if (decisionActorId.HasValue && auth.Id == decisionActorId.Value) continue;
            // 3. Exclude email matching contact
            if (!string.IsNullOrEmpty(contact) && (!string.IsNullOrEmpty(auth.Email) && contact.Contains(auth.Email.ToLowerInvariant()))) continue;

            cboAuthorities.Items.Add(new AuthorityItem(auth.Id, auth.Name, auth.Email));
        }


        int authorityId=GetSelectedAuthorityId();
        cboAuthorities.SelectedIndex=-1;
        for(int index=0;index<cboAuthorities.Items.Count;index++)
            if(cboAuthorities.Items[index] is AuthorityItem item && item.Id==authorityId){cboAuthorities.SelectedIndex=index;break;}
        pnlAuthorityCard.Visible=false;
        lblAuthorityStatus.Text=string.Empty;
        lblAuthorityStatus.Visible=false;
}

    private void RenderIntakeTab()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        var intake = _snapshot.Basis.Intake;

        lblMetaIntakeTypeValue.Text = TranslateType(intake.Type, isEn);
        lblMetaIntakeReporterValue.Text = intake.Reporter;
        lblMetaIntakeContactValue.Text = intake.Contact;

        if (intake.Type == "Appeal")
        {
            var dec = _snapshot.Basis.Source.Decisions.FirstOrDefault(d => d.Id == intake.DecisionId);
            lblMetaIntakeAppealedValue.Text = dec != null
                ? $"{dec.Kind} ({dec.Decision}) - {dec.ActorName} ({dec.AtUtc.ToVietnamTime():dd/MM/yyyy HH:mm})"
                : (isEn ? "Appealed Decision: (Unassigned)" : "Quyết định bị khiếu nại: (Chưa chọn)");
        }
        else
        {
            lblMetaIntakeAppealedValue.Text = isEn ? "Not applicable" : "Không áp dụng";
        }

        if (intake.ImplicatedPeople != null && intake.ImplicatedPeople.Count > 0)
        {
            lblMetaIntakeImplicatedValue.Text = string.Join("; ", intake.ImplicatedPeople.Select(p => $"{p.Name} ({p.Email})"));
        }
        else
        {
            lblMetaIntakeImplicatedValue.Text = isEn ? "None specified" : "Không có";
        }

        lblMetaIntakeAssessmentValue.Text = TranslateAssessment(intake.Assessment, isEn);
        txtIntakeReport.Text = intake.Report;
        txtIntakeVerification.Text = intake.VerificationNote;

        // Intake evidence B1
        var access = ConcernResolutionService.GetPermissions(_snapshot);
        if (intake.Evidence != null)
        {
            lblIntakeEvidenceInfo.Text = $"{intake.Evidence.Name} ({intake.Evidence.Size / 1024} KB)";
            btnOpenIntakePdf.Enabled = access.CanDownloadFile;
            btnDownloadIntakePdf.Enabled = access.CanDownloadFile;
        }
        else
        {
            lblIntakeEvidenceInfo.Text = "—";
            btnOpenIntakePdf.Enabled = false;
            btnDownloadIntakePdf.Enabled = false;
        }

        // Source details
        lblMetaSourceStatusValue.Text = _snapshot.Basis.Source.ArticleStatus;
        lblMetaSourceRevisionValue.Text = _snapshot.Version == null ? (isEn ? "Current source" : "Thông tin bài hiện tại") : (_snapshot.Version.Basis.Revision == _snapshot.Basis.Revision ? (isEn ? "Matches saved dossier" : "Khớp hồ sơ đã lưu") : (isEn ? "Changed since saving" : "Đã thay đổi sau lần lưu"));

        bool sourceChanged = _snapshot.Version != null && _snapshot.Version.Basis.Revision != _snapshot.Basis.Revision;
        lblMetaSourceRevisionTitle.Visible = lblMetaSourceRevisionValue.Visible = sourceChanged;

        dgvAuthors.Rows.Clear();
        foreach (var author in _snapshot.Basis.Source.Authors)
        {
            dgvAuthors.Rows.Add(author.Name, author.Email);
        }

        dgvTasks.Rows.Clear();
        foreach (var task in _snapshot.Basis.Tasks)
        {
            dgvTasks.Rows.Add(dgvTasks.Rows.Count+1, task.ReviewerName, task.State, task.HasReview ? (isEn ? "Yes" : "Có") : (isEn ? "No" : "Chưa"));
        }

        cboSourceDecisions.Items.Clear();
        foreach (var dec in _snapshot.Basis.Source.Decisions)
        {
            cboSourceDecisions.Items.Add(new DecisionItem(dec.Id, dec.Kind, dec.Decision, dec.ActorId, dec.ActorName, dec.AtUtc));
        }
        if (cboSourceDecisions.Items.Count > 0) cboSourceDecisions.SelectedIndex = 0;
    }

    private void RenderResolutionTab()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        // Reconsider decisions
        Guid? selectedDecision = _bindFresh ? _snapshot.Version?.ReconsiderDecisionId : GetSelectedReconsiderDecisionId();
        cboReconsiderDecision.Items.Clear();
        if (_snapshot.Basis.Intake.Type == "Appeal" && _snapshot.Basis.Intake.DecisionId.HasValue)
        {
            var dec = _snapshot.Basis.Source.Decisions.FirstOrDefault(d => d.Id == _snapshot.Basis.Intake.DecisionId.Value);
            if (dec != null)
            {
                cboReconsiderDecision.Items.Add(new DecisionItem(dec.Id, dec.Kind, dec.Decision, dec.ActorId, dec.ActorName, dec.AtUtc));
                cboReconsiderDecision.SelectedIndex = 0;
            }
            cboReconsiderDecision.Enabled = false; // locked to intake decision
        }
        else
        {
            foreach (var dec in _snapshot.Basis.Source.Decisions)
            {
                cboReconsiderDecision.Items.Add(new DecisionItem(dec.Id, dec.Kind, dec.Decision, dec.ActorId, dec.ActorName, dec.AtUtc));
            }

            Guid? prevRecDecId = selectedDecision;
            if (prevRecDecId.HasValue)
            {
                for (int i = 0; i < cboReconsiderDecision.Items.Count; i++)
                {
                    if (cboReconsiderDecision.Items[i] is DecisionItem di && di.Id == prevRecDecId.Value)
                    {
                        cboReconsiderDecision.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        PopulateAuthoritiesDropdown();
        PopulateFindingsDropdown();
        PopulateProposedOutcomes();
        PopulateDecisionOutcomes();

        // Server evidence B2
        var access = ConcernResolutionService.GetPermissions(_snapshot);
        if (_snapshot.Version?.Evidence != null)
        {
            var ev = _snapshot.Version.Evidence;
            lblServerEvidenceInfo.Text = isEn
                ? $"{ev.Name} ({ev.Size / 1024} KB) · Saved"
                : $"{ev.Name} ({ev.Size / 1024} KB) · Đã lưu";
            btnOpenFile.Enabled = access.CanDownloadFile;
            btnDownloadFile.Enabled = access.CanDownloadFile;
        }
        else
        {
            lblServerEvidenceInfo.Text = isEn
                ? "No verification PDF stored yet."
                : "Chưa có file PDF xác minh đã lưu.";
            btnOpenFile.Enabled = false;
            btnDownloadFile.Enabled = false;
        }

        UpdateLocalPdfStatus();
    }

    private void UpdateLocalPdfStatus()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (!string.IsNullOrEmpty(_localPdfPath) && File.Exists(_localPdfPath))
        {
            var fi = new FileInfo(_localPdfPath);
            lblLocalPdfStatus.Text = $"{fi.Name} ({fi.Length / 1024} KB - {(isEn ? "New local file selected" : "File mới chọn trên máy")})";
            btnClearLocalPdf.Enabled = true;
        }
        else
        {
            lblLocalPdfStatus.Text = _snapshot?.Version?.Evidence != null
                ? (isEn ? "Keeping saved verification PDF" : "Giữ file PDF xác minh đã lưu")
                : (isEn ? "No local file selected (Required for initial dossier)" : "Chọn file PDF để lập hồ sơ.");
            btnClearLocalPdf.Enabled = false;
        }
    }

    private void RenderActionsGrid()
    {
        if (_snapshot == null) return;
        var selected = dgvActions.CurrentRow?.Tag as ConcernResolutionAudit;
        dgvActions.Rows.Clear();

        foreach (var audit in _snapshot.Actions)
        {
            int idx = dgvActions.Rows.Add(
                audit.AtUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"),
                TranslateActionName(audit.Action),
                audit.ActorName,
                audit.Version?.AuthorityId == audit.ActorId ? (LanguageService.CurrentLanguage=="en"?"Editor-in-Chief":"Tổng biên tập") : (LanguageService.CurrentLanguage=="en"?"Editor":"Biên tập viên"),
                !string.IsNullOrEmpty(audit.Version?.DecisionOutcome) ? TranslateOutcome(audit.Version.DecisionOutcome, LanguageService.CurrentLanguage == "en") : "—",
                audit.Note
            );
            dgvActions.Rows[idx].Tag = audit;
        }

        var row = selected == null ? null : dgvActions.Rows.Cast<DataGridViewRow>().FirstOrDefault(r =>
            r.Tag is ConcernResolutionAudit a && a.AtUtc == selected.AtUtc && a.Action == selected.Action
            && a.ActorId == selected.ActorId && a.Version.Id == selected.Version.Id);
        if (row != null)
        {
            dgvActions.CurrentCell = row.Cells[0];
            RenderHistoryDetails(row.Tag as ConcernResolutionAudit);
        }
        else
        {
            dgvActions.ClearSelection();
            dgvActions.CurrentCell = null;
            RenderHistoryDetails(null);
        }
    }

    private void RenderHistoryDetails(ConcernResolutionAudit? audit)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (audit == null || audit.Version == null)
        {
            lblHistMetaInfo.Text = "—";
            txtHistProcessBasis.Text = string.Empty;
            txtHistResponseNote.Text = string.Empty;
            txtHistFindings.Text = string.Empty;
            lblHistOutcomeInfo.Text = isEn ? "Resolution Outcome: —" : "Kết quả giải quyết: —";
            txtHistAuthorMessage.Text = string.Empty;
            lblHistEvidenceInfo.Text = "—";
            btnOpenFileHistory.Enabled = false;
            btnDownloadHistoryFile.Enabled = false;
            return;
        }

        var v = audit.Version;
        lblHistMetaInfo.Text = isEn
            ? $"Version #{v.Number} · Saved by {v.EditorName} at {v.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm} · Assigned Editor-in-Chief: {v.AuthorityName} · State: {StageText(v.State,isEn)}"
            : $"Phiên bản #{v.Number} · Lưu bởi {v.EditorName} lúc {v.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm} · Tổng biên tập: {v.AuthorityName} · Trạng thái: {StageText(v.State,isEn)}";

        lblHistMetaInfo.Text += "\r\n" + v.Basis.Source.Title + " · " + v.Basis.Source.ArticleStatus + "\r\n" + string.Join("; ", v.Basis.Source.Authors.Select(a => a.Name + " (" + a.Email + ")")) + "\r\n" + TranslateType(v.Basis.Intake.Type,isEn) + ": " + v.Basis.Intake.Report + "\r\n" + v.Basis.Intake.VerificationNote + "\r\n" + string.Join("; ",v.Basis.Tasks.Select(t => t.ReviewerName + ": " + t.State)) + "\r\n" + (isEn ? "Action grounds: " : "Căn cứ thao tác: ") + audit.Note + "\r\n" + (v.SubmissionNote ?? "") + "\r\n" + (v.DecisionNote ?? "");
        txtHistProcessBasis.Text = v.ProcessBasis;
        txtHistResponseNote.Text = $"[{TranslateResponseState(v.ResponseState, isEn)}] {v.ResponseNote}";
        txtHistFindings.Text = $"[{TranslateFinding(v.Finding, isEn)}] {v.Findings}";

        lblHistOutcomeInfo.Text = isEn
            ? $"Resolution Outcome: {TranslateOutcome(v.DecisionOutcome, true)}"
            : $"Kết quả giải quyết: {TranslateOutcome(v.DecisionOutcome, false)}";

        txtHistAuthorMessage.Text = v.AuthorMessage ?? string.Empty;

        var access = ConcernResolutionService.GetPermissions(_snapshot);
        if (v.Evidence != null)
        {
            lblHistEvidenceInfo.Text = $"{v.Evidence.Name} ({v.Evidence.Size / 1024} KB)";
            btnOpenFileHistory.Enabled = access.CanDownloadFile && !_busy;
            btnDownloadHistoryFile.Enabled = access.CanDownloadFile && !_busy;
        }
        else
        {
            lblHistEvidenceInfo.Text = "—";
            btnOpenFileHistory.Enabled = false;
            btnDownloadHistoryFile.Enabled = false;
        }
    }

    private void UpdateCounters()
    {
        lblProcessBasisCounter.Text = $"{txtProcessBasis.Text.Length} / 4000";
        lblResponseNoteCounter.Text = $"{txtResponseNote.Text.Length} / 4000";
        lblFindingsCounter.Text = $"{txtFindings.Text.Length} / 4000";
        lblAuthorMessageCounter.Text = $"{txtAuthorMessage.Text.Length} / 4000";
        lblNoteCounter.Text = $"{GetSelectedNote().Length} / 4000";
    }

    private void UpdateControlPermissions()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var access = ConcernResolutionService.GetPermissions(_snapshot);

        bool isLocked = _busy || _recovery != ConcernResolutionRecovery.None || tabControl.SelectedTab == tabHistory;
        bool isDirty = IsDirtyComparedToSavedVersion();
        foreach (var box in new[] { txtSaveNote, txtSubmitNote, txtReturnNote, txtDecideNote }) box.ReadOnly = isLocked || !(radSave.Checked && access.CanSave || radSubmit.Checked && access.CanSubmit || radReturn.Checked && access.CanReturn || radDecide.Checked && access.CanDecide);
        txtAuthorMessage.ReadOnly = isLocked || !access.CanDecide || !radDecide.Checked;
        cboDecisionOutcome.Enabled = !isLocked && access.CanDecide && radDecide.Checked;
        cboReconsiderDecision.Enabled = !isLocked && access.CanSave && _snapshot?.Basis.Intake.Type != "Appeal";

        // Radios
        radSave.Enabled = access.CanSave && !isLocked;
        radSubmit.Enabled = access.CanSubmit && !isLocked && !isDirty && cboAuthorities.Items.Count > 0;
        radReturn.Enabled = access.CanReturn && !isLocked;
        radDecide.Enabled = access.CanDecide && !isLocked;
        radSave.Visible = access.CanSave;
        radSubmit.Visible = access.CanSubmit;
        radReturn.Visible = access.CanReturn;
        radDecide.Visible = access.CanDecide;

        // Auto-select available action if none selected
        if (!radSave.Checked && !radSubmit.Checked && !radReturn.Checked && !radDecide.Checked)
        {
            if (radSave.Enabled) radSave.Checked = true;
            else if (radSubmit.Enabled) radSubmit.Checked = true;
            else if (radReturn.Enabled) radReturn.Checked = true;
            else if (radDecide.Enabled) radDecide.Checked = true;
        }

        // Visible note textbox switching
        txtSaveNote.Visible = radSave.Checked;
        txtSubmitNote.Visible = radSubmit.Checked;
        txtReturnNote.Visible = radReturn.Checked;
        txtDecideNote.Visible = radDecide.Checked;

        // Decision section
        pnlDecisionSection.Visible = radDecide.Checked;

        // Editable fields
        bool canEditResolution = access.CanSave && !isLocked;
        txtProcessBasis.ReadOnly = !canEditResolution;
        cboResponseState.Enabled = canEditResolution;
        txtResponseNote.ReadOnly = !canEditResolution;
        cboFinding.Enabled = canEditResolution;
        txtFindings.ReadOnly = !canEditResolution;
        cboProposedOutcome.Enabled = canEditResolution;
        cboAuthorities.Enabled = canEditResolution;
        btnBrowseLocalPdf.Enabled = canEditResolution;
        btnClearLocalPdf.Enabled = canEditResolution && !string.IsNullOrEmpty(_localPdfPath);

        // Banners & Dirty Notice
        if (isDirty && access.CanSave && _snapshot?.Version != null)
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Dossier details have unsaved modifications. Please save evidence before submitting to Editor-in-Chief."
                : "Lưu thay đổi trước khi trình duyệt.";
        }
        else if (_snapshot?.Version != null && _snapshot.Basis.Revision != _snapshot.Version.Basis.Revision)
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Notice: The article source has been updated since this dossier version was saved."
                : "Thông tin bài báo đã thay đổi. Kiểm tra lại trước khi tiếp tục.";
        }
        else if (_snapshot?.Stage == "Resolved")
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Independent resolution recorded. Official author notification is queued separately."
                : "Đã lưu quyết định. Thư thông báo tác giả đang chờ gửi.";
        }
        else if (_snapshot?.Basis.WithdrawalPending == true)
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Warning: Pre-publication withdrawal request is pending for this manuscript."
                : "Cảnh báo: Có yêu cầu rút bài trước xuất bản đang chờ xử lý trên bài báo này.";
        }
        else
        {
            pnlNoticeBanner.Visible = false;
        }

        // Recovery Banner
        pnlRecoveryBanner.Visible = _recovery != ConcernResolutionRecovery.None;
        btnRetry.Visible = _recovery == ConcernResolutionRecovery.RetryPending;
        if (_recovery == ConcernResolutionRecovery.ReloadRequired) lblRecoveryMessage.Text = isEn ? "The source changed. Close and reopen the dossier before continuing." : "Nguồn đã thay đổi. Đóng và mở lại hồ sơ để tiếp tục.";
        if (_recovery == ConcernResolutionRecovery.RetryPending)
        {
            lblRecoveryMessage.Text = isEn
                ? "An operation is pending retry due to uncertain outcome. Please click Retry."
                : "Chưa xác nhận được kết quả. Bấm “Thử lại” để kiểm tra.";
            btnRetry.Enabled = !_busy;
        }

        foreach(var pair in new[] { (txtSaveNote,radSave.Checked && access.CanSave),(txtSubmitNote,radSubmit.Checked && access.CanSubmit),(txtReturnNote,radReturn.Checked && access.CanReturn),(txtDecideNote,radDecide.Checked && access.CanDecide) }) pair.Item1.ReadOnly = isLocked || !pair.Item2;
        bool fileAllowed = access.CanDownloadFile && !_busy;
        btnOpenIntakePdf.Enabled = btnDownloadIntakePdf.Enabled = fileAllowed && _snapshot?.Basis.Intake.Evidence != null;
        btnOpenFile.Enabled = btnDownloadFile.Enabled = fileAllowed && _snapshot?.Version?.Evidence != null;
        btnOpenFileHistory.Enabled = btnDownloadHistoryFile.Enabled = fileAllowed
            && dgvActions.CurrentCell != null && dgvActions.CurrentRow?.Tag is ConcernResolutionAudit { Version.Evidence: not null };
        chkAcknowledged.Enabled = (radSave.Checked || radSubmit.Checked || radReturn.Checked || radDecide.Checked) && !isLocked;
    }

    private void UpdateFooterButton()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        btnExecute.Text = action switch
        {
            "Save" => isEn ? "Save Verification Dossier" : "Lưu",
            "Submit" => isEn ? "Submit to Independent Editor-in-Chief" : "Gửi Tổng biên tập",
            "Return" => isEn ? "Return to Editor" : "Yêu cầu bổ sung",
            "Decide" => ResolutionActionCaption(GetSelectedDecisionOutcome(),isEn),
            _ => isEn ? "Execute" : "Thực hiện"
        };

        if (_busy || _recovery != ConcernResolutionRecovery.None || tabControl.SelectedTab == tabHistory || string.IsNullOrEmpty(action))
        {
            btnExecute.Enabled = false;
            StyleResolutionButton(btnExecute);
            return;
        }

        var access = ConcernResolutionService.GetPermissions(_snapshot);
        bool permitted = action switch
        {
            "Save" => access.CanSave,
            "Submit" => access.CanSubmit && !IsDirtyComparedToSavedVersion() && cboAuthorities.Items.Count > 0,
            "Return" => access.CanReturn,
            "Decide" => access.CanDecide,
            _ => false
        };

        btnExecute.Enabled = permitted;
        StyleResolutionButton(btnExecute);
    }

    private static string StageText(string s,bool en)=>s switch {"Editing"=>en?"Draft":"Bản nháp","PendingAuthority"=>en?"Pending independent decision":"Chờ duyệt","Returned"=>en?"Returned":"Đã trả bổ sung","FollowUp"=>en?"Further verification":"Tạm dừng để kiểm tra thêm","Resolved"=>en?"Resolved":"Đã giải quyết",_=>en?"Preparing":"Chuẩn bị"};
    private static string TranslateType(string? type, bool isEn) => type switch
    {
        "Appeal" => isEn ? "Decision Appeal" : "Khiếu nại quyết định",
        "Conflict" => isEn ? "Authorship / Conflict of Interest" : "Xung đột / tranh chấp",
        "Ethics" => isEn ? "Research / Academic Ethics Concern" : "Nghi vấn đạo đức",
        _ => type ?? "—"
    };

    private static string TranslateAssessment(string? assessment, bool isEn) => assessment switch
    {
        "NeedClarification" => isEn ? "Request Clarification Statement" : "Yêu cầu giải trình",
        "ReferInvestigation" => isEn ? "Refer to Investigation" : "Chuyển xác minh",
        "ReadyForIndependentDecision" => isEn ? "Ready for Independent Decision" : "Đủ hồ sơ trình duyệt",
        _ => assessment ?? "—"
    };

    private static string TranslateResponseState(string state, bool isEn) => state switch
    {
        "Received" => isEn ? "Response Received" : "Đã nhận giải trình",
        "NotApplicableByPolicy" => isEn ? "Not Applicable by Policy" : "Không yêu cầu theo quy chế",
        "Pending" => isEn ? "Pending Response" : "Chưa hoàn tất giải trình",
        _ => state
    };

    private static string TranslateFinding(string finding, bool isEn) => finding switch
    {
        "NoViolation" => isEn ? "No Violation Identified" : "Không xác định có vi phạm",
        "AppealReviewed" => isEn ? "Appeal Grounds Reviewed" : "Đã xem xét căn cứ khiếu nại",
        "RemedyVerified" => isEn ? "Conflict Remedy Verified" : "Đã xác minh việc khắc phục",
        "ViolationConfirmed" => isEn ? "Ethics Violation Confirmed" : "Đã xác minh vi phạm",
        "Unresolved" => isEn ? "Inconclusive / Unresolved" : "Chưa đủ căn cứ",
        _ => finding
    };

    private static string TranslateOutcome(string? outcome, bool isEn) => outcome switch
    {
        "KeepSuspended" => isEn ? "Keep Suspended / Further Investigation" : "Tạm dừng để kiểm tra thêm",
        "CloseNoAction" => isEn ? "Close Case - No Action" : "Kết thúc phản ánh vì không có vi phạm cần xử lý",
        "UpholdDecision" => isEn ? "Uphold Appealed Decision" : "Giữ quyết định bị khiếu nại",
        "ReopenDecision" => isEn ? "Reopen Decision for Independent Review" : "Xem xét lại quyết định",
        "RejectForViolation" => isEn ? "Reject Article for Confirmed Violation" : "Từ chối bài do vi phạm đã được xác minh",
        "ResumeAfterRemedy" => isEn ? "Resume Article After Conflict Remedy" : "Tiếp tục xử lý sau khi khắc phục xung đột lợi ích",
        _ => outcome ?? "—"
    };

    private static string TranslateActionName(string action)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return action switch
        {
            "Save" => isEn ? "Save Dossier" : "Lưu",
            "Submit" => isEn ? "Submit to Editor-in-Chief" : "Gửi Tổng biên tập",
            "Return" => isEn ? "Return to Editor" : "Yêu cầu bổ sung",
            "Decide" => isEn ? "Independent Decision" : "Quyết định xử lý",
            _ => action
        };
    }
}
