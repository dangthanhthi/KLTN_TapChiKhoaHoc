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

partial class FrmXuLyYeuCauRutBai
{
    private void ConfigureCustomLayout()
    {
        foreach(var flow in new[]{flpEvidenceButtons,flpHistEvidenceButtons}) WorkflowFileActionsLayout.Configure(flow);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1020, 720);

        // Apply grid styles
        UITheme.ApplyModernGridStyle(dgvAuthors, enableContentSizing: false);
        dgvAuthors.RowTemplate.MinimumHeight = 30;
        dgvAuthors.RowTemplate.Height = 36;
        dgvAuthors.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvActions, enableContentSizing: false);
        dgvActions.RowTemplate.MinimumHeight = 42;
        dgvActions.ColumnHeadersHeight = 36;

        UITheme.ApplyModernGridStyle(dgvHistoryAuthors, enableContentSizing: false);
        dgvHistoryAuthors.RowTemplate.MinimumHeight = 30;
        dgvHistoryAuthors.RowTemplate.Height = 36;
        dgvHistoryAuthors.ColumnHeadersHeight = 34;

        foreach (var grid in new[] { dgvAuthors, dgvActions, dgvHistoryAuthors })
        {
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            foreach (DataGridViewColumn col in grid.Columns)
            {
                if (col.Visible)
                {
                    col.MinimumWidth = col.Name.Contains("Name") ? 180
                        : col.Name.Contains("Email") ? 180
                        : col.Name.Contains("Note") ? 160
                        : 80;
                }
            }
        }

        dgvActions.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        foreach(DataGridViewColumn col in dgvActions.Columns)col.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
        dgvActions.Font = UITheme.FontBody;
        dgvActions.DefaultCellStyle.Font = UITheme.FontBody;
        dgvActions.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        dgvActions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        dgvActions.RowTemplate.MinimumHeight = 42;
        colActAt.DefaultCellStyle.Font = UITheme.FontBody;
        colActRole.DefaultCellStyle.Font = UITheme.FontBody;
        colActName.DefaultCellStyle.Font = UITheme.FontBody;
        colActActor.DefaultCellStyle.Font = UITheme.FontBody;
        colActNote.DefaultCellStyle.Font = UITheme.FontBody;
        colActNote.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
        colActAt.MinimumWidth = 140;
        colActName.MinimumWidth = 140;
        colActActor.MinimumWidth = 140;
        colActRole.MinimumWidth = 90;
        colActNote.MinimumWidth = 180;
        colActNote.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        ConfigureActionHistoryDensity();
        flpHeaderButtons.Dock = DockStyle.Top;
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

        PopulateDropdownItems();
        SizeChanged+=(_,_)=>HandleFormResize();
        pnlHistorySplit.Orientation=Orientation.Horizontal;
        pnlHistorySplit.SizeChanged+=(_,_)=>{if(pnlHistorySplit.Height>360)pnlHistorySplit.SplitterDistance=pnlHistorySplit.Height/2;};
        pnlHistoryDetailCard.AutoScroll=true;
        foreach(var label in ControlsRecursive(this).OfType<Label>())label.UseMnemonic=false;
        HandleFormResize();
    }

    private void ConfigureActionHistoryDensity()
    {
        bool queued = false;
        void Schedule()
        {
            if (queued || dgvActions.IsDisposed || !dgvActions.IsHandleCreated) return;
            queued = true;
            dgvActions.BeginInvoke((Action)(() =>
            {
                queued = false;
                if (dgvActions.IsDisposed) return;
                foreach (DataGridViewRow row in dgvActions.Rows)
                {
                    WorkspaceRowDensity.FitReviewRow(dgvActions, row);
                    foreach (DataGridViewCell cell in row.Cells)
                        cell.ToolTipText = cell.Value?.ToString() ?? string.Empty;
                }
            }));
        }
        dgvActions.RowsAdded += (_, _) => Schedule();
        dgvActions.ColumnWidthChanged += (_, _) => Schedule();
        dgvActions.SizeChanged += (_, _) => Schedule();
        dgvActions.HandleCreated += (_, _) => Schedule();
    }

    private void PopulateDropdownItems()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        int prevConsentIdx = cboConsentStatus.SelectedIndex;
        int prevRecIdx = cboRecommendation.SelectedIndex;

        cboConsentStatus.Items.Clear();
        cboConsentStatus.Items.Add(new DropdownItem("AllAgreed", isEn ? "All Authors Agreed" : "Tất cả tác giả đã đồng ý"));
        cboConsentStatus.Items.Add(new DropdownItem("Incomplete", isEn ? "Incomplete Consent" : "Chưa đủ ý kiến đồng ý"));
        cboConsentStatus.Items.Add(new DropdownItem("Disputed", isEn ? "Disputed Consent" : "Có ý kiến không đồng ý"));
        cboConsentStatus.SelectedIndex = prevConsentIdx >= 0 && prevConsentIdx < cboConsentStatus.Items.Count ? prevConsentIdx : 0;

        cboRecommendation.Items.Clear();
        cboRecommendation.Items.Add(new DropdownItem("ApproveWithdrawal", isEn ? "Recommend Approval" : "Đề nghị cho rút bài"));
        cboRecommendation.Items.Add(new DropdownItem("RejectWithdrawal", isEn ? "Recommend Rejection" : "Đề nghị không cho rút bài"));
        cboRecommendation.SelectedIndex = prevRecIdx >= 0 && prevRecIdx < cboRecommendation.Items.Count ? prevRecIdx : 0;
    }

    private void HandleFormResize()
    {
        if (pnlHeader.Width > 280)
        {
            lblArticleTitle.MaximumSize = Size.Empty;
        }
        foreach(var label in new[]{lblHistDetailTitle,lblHistDecisionNote,lblHistAuthorMessage,lblHistEvidenceInfo})label.MaximumSize=new Size(Math.Max(300,pnlHistoryDetailCard.ClientSize.Width-50),0);
        lblFooterHint.MaximumSize=new Size(Math.Max(300,ClientSize.Width-50),0);
    }
    private static System.Collections.Generic.IEnumerable<Control> ControlsRecursive(Control c){foreach(Control child in c.Controls){yield return child;foreach(var descendant in ControlsRecursive(child))yield return descendant;}}

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        bool reviewed=chkRequestReviewed.Checked;_rendering=true;
        Text = isEn
            ? "Pre-publication Article Withdrawal Dossier"
            : "Hồ sơ Xử lý Yêu cầu Rút bài trước xuất bản";

        // Header buttons
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        // Tabs
        tabBasisAndEvidence.Text = isEn ? "Request and Evidence" : "Yêu cầu và Bằng chứng";
        tabProcessing.Text = isEn ? "Dossier Processing" : "Xử lý hồ sơ";
        tabHistory.Text = isEn ? "Processing history" : "Lịch sử xử lý";

        // Tab 1: Request Card
        lblBasisCardTitle.Text = isEn
            ? "Author Official Withdrawal Request Basis:"
            : "Yêu cầu rút bài chính thức từ tác giả:";
        lblMetaRequestStateTitle.Text = isEn ? "Request State:" : "Tình trạng yêu cầu:";
        lblMetaRequestedByTitle.Text = isEn ? "Requested By:" : "Người gửi yêu cầu:";
        lblMetaRequestedTimeTitle.Text = isEn ? "Request Time:" : "Thời điểm gửi:";
        lblMetaArticleStatusTitle.Text = isEn ? "Article Workflow Stage:" : "Tiến trình bài lúc gửi:";
        lblMetaSourceStatusTitle.Text = isEn ? "Source Integrity Check:" : "Kiểm tra thông tin bài:";
        lblMetaReasonTitle.Text = isEn ? "Author's Stated Reason:" : "Lý do tác giả nêu:";

        // Tab 1: Authors Card
        lblAuthorsCardTitle.Text = isEn
            ? "Authors and Contributor Roles:"
            : "Danh sách nhóm tác giả và vai trò:";
        colAuthorName.HeaderText = isEn ? "Full Name" : "Họ và tên";
        colAuthorEmail.HeaderText = isEn ? "Email" : "Email";
        colAuthorRole.HeaderText = isEn ? "Role" : "Vai trò";

        // Tab 1: Evidence Card
        lblEvidenceCardTitle.Text = isEn
            ? "Consent and Verification Evidence File (PDF):"
            : "PDF ghi nhận ý kiến của các tác giả:";
        btnOpenFile.Text = isEn ? "Open PDF" : "Mở PDF";
        btnDownloadFile.Text = isEn ? "Download PDF" : "Tải về";
        lblLocalEvidenceTitle.Text = isEn
            ? "Select New Evidence PDF (max 30 MB):"
            : "Thay file bằng chứng:";
        btnBrowseLocalPdf.Text = isEn ? "Browse PDF..." : "Chọn file";
        btnClearLocalPdf.Text = isEn ? "Clear" : "Bỏ chọn";

        // Tab 2: Version Info Card
        lblVersionInfoHeader.Text = isEn
            ? "Active Evidence Dossier Version:"
            : "Thông tin phiên bản đối chiếu:";
        lblMetaVersionNumTitle.Text = isEn ? "Dossier Version:" : "Phiên bản hồ sơ:";
        lblMetaSavedInfoTitle.Text = isEn ? "Reviewed By:" : "Lưu kết quả kiểm tra bởi:";
        lblMetaSubmissionInfoTitle.Text = isEn ? "Submission Info:" : "Thông tin gửi duyệt:";
        lblMetaDecisionInfoTitle.Text = isEn ? "Editor-in-Chief Decision Info:" : "Quyết định của Tổng biên tập:";

        // Tab 2: Action Card
        lblActionCardTitle.Text = isEn
            ? "Editorial Action on Withdrawal Request:"
            : "Thao tác xử lý hồ sơ yêu cầu rút bài:";
        radSave.Text = isEn ? "Save Evidence" : "Lưu bằng chứng";
        radSubmit.Text = isEn ? "Send for approval" : "Trình Tổng biên tập phê duyệt";
        radReturn.Text = isEn ? "Request dossier updates" : "Trả hồ sơ yêu cầu xác minh lại";
        radApprove.Text = isEn ? "Allow withdrawal" : "Đồng ý cho rút bài";
        radReject.Text = isEn ? "Decline withdrawal" : "Không đồng ý rút bài";

        lblConsentStatusTitle.Text = isEn
            ? "Co-Authors Consent Verification Status:"
            : "Ý kiến của các tác giả:";
        lblConsentNoteTitle.Text = isEn
            ? "Consent Verification Findings Note (20 – 2000 chars):"
            : "Ghi nhận ý kiến tác giả:";
        lblRecommendationTitle.Text = isEn
            ? "Editor Recommendation to Editor-in-Chief:"
            : "Đề xuất của Biên tập viên gửi Tổng biên tập:";

        lblActionNoteTitle.Text = isEn
            ? "Internal Grounds and Decision Note (10 – 2000 chars):"
            : "Ghi chú / Căn cứ nội bộ:";
        lblAuthorMessageTitle.Text = isEn
            ? "Official Decision Message to Author (10 – 2000 chars):"
            : "Thông báo chính thức gửi tác giả:";

        chkRequestReviewed.Text = isEn
            ? "I have verified the withdrawal request, author list, and evidence documents"
            : "Đã đối chiếu đúng yêu cầu, danh sách tác giả và bằng chứng";

        // Tab 3: History & Audits
        lblActionsHeader.Text = isEn
            ? "Immutable Editorial Actions and Decision Audit Log:"
            : "Lịch sử xử lý";
        colActAt.HeaderText = isEn ? "Time" : "Thời điểm";
        colActName.HeaderText = isEn ? "Action" : "Thao tác";
        colActActor.HeaderText = isEn ? "Actor" : "Người thực hiện";
        colActRole.HeaderText = isEn ? "Role" : "Vai trò";
        colActNote.HeaderText = isEn ? "Decision Note" : "Ghi chú";

        lblHistDetailTitle.Text = isEn
            ? "Dossier at the time of this action:"
            : "Hồ sơ khi xử lý:";
        btnOpenFileHistory.Text = isEn ? "Open PDF" : "Mở PDF";
        btnDownloadHistoryFile.Text = isEn ? "Download PDF" : "Tải về";
        lblHistAuthorsTitle.Text = isEn
            ? "Authors in the saved dossier:"
            : "Danh sách tác giả tại thời điểm đó:";
        colHistAuthorName.HeaderText = isEn ? "Full Name" : "Họ và tên";
        colHistAuthorEmail.HeaderText = isEn ? "Email" : "Email";
        colHistAuthorRole.HeaderText = isEn ? "Role" : "Vai trò";

        // Footer
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";

        PopulateDropdownItems();
        UpdateCounters();

        if (_snapshot != null)
        {
            UpdateHeaderInfo();
            UpdateStageBadge();
            UpdateControlPermissions();
            RenderBasisAndEvidence();
            RenderVersionInfo();
            RenderActionsGrid();
            RenderHistoryDetails();
        }

        _rendering=false;UpdateControlPermissions();chkRequestReviewed.Checked=reviewed;
        UpdateEvidenceButtons();UpdateHistoryEvidenceButtons();HandleFormResize();
        UpdateFooterButton();
    }

    private void UpdateCounters()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblConsentNoteCounter.Text = $"{txtConsentNote.TextLength} / 2000 {(isEn ? "chars" : "ký tự")}";
        lblActionNoteCounter.Text = $"{CurrentNote.TextLength} / 2000 {(isEn ? "chars" : "ký tự")}";
        lblAuthorMessageCounter.Text = $"{txtAuthorMessage.TextLength} / 2000 {(isEn ? "chars" : "ký tự")}";
    }

    private string TranslateStage(string? stage, bool isEn) => stage switch
    {
        "NoRequest" => isEn ? "No Withdrawal Request" : "Chưa có yêu cầu",
        "Preparing" => isEn ? "Preparing Dossier" : "Chuẩn bị hồ sơ",
        "Editing" => isEn ? "Editing Dossier" : "Đang đối chiếu",
        "PendingEic" => isEn ? "Pending Editor-in-Chief Review" : "Chờ Tổng biên tập thẩm định",
        "Returned" => isEn ? "Returned for Correction" : "Yêu cầu bổ sung",
        "Approved" => isEn ? "Withdrawal Approved" : "Đã đồng ý cho rút bài",
        "Rejected" => isEn ? "Withdrawal Not Approved" : "Không đồng ý rút bài",
        _ => stage ?? "—"
    };

    private string TranslateAction(string? action, bool isEn) => action switch
    {
        "Save" => isEn ? "Save Evidence" : "Lưu bằng chứng",
        "Submit" => isEn ? "Send for approval" : "Gửi Tổng biên tập",
        "Return" => isEn ? "Request dossier updates" : "Yêu cầu bổ sung",
        "Approve" => isEn ? "Allow withdrawal" : "Đồng ý cho rút bài",
        "Reject" => isEn ? "Decline withdrawal" : "Không đồng ý rút bài",
        _ => action ?? "—"
    };

    private void UpdateHeaderInfo()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        lblArticleCodeAndStatus.Text = isEn
            ? $"{_snapshot.ArticleCode} · Article Status: {_snapshot.ArticleStatus}"
            : $"{_snapshot.ArticleCode} · Trạng thái bài hiện tại: {_snapshot.ArticleStatus}";
        lblArticleTitle.Text = _snapshot.Title;

        string role = _snapshot.WorkRole;
        lblRoleBadge.Text = role == "Editor" ? "Biên tập viên" : role == "EIC" ? "Tổng biên tập" : role;
        lblRoleBadge.BackColor = System.Drawing.Color.Transparent;
        lblRoleBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
    }

    private void UpdateStageBadge()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        string stageText = TranslateStage(_snapshot.Stage, isEn);
        lblStageBadge.Text = isEn ? $"STAGE: {stageText.ToUpperInvariant()}" : $"GIAI ĐOẠN: {stageText.ToUpperInvariant()}";

        switch (_snapshot.Stage)
        {
            case "Preparing":
            case "Editing":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "PendingEic":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Returned":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Approved":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            case "Rejected":
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
            default:
                lblStageBadge.BackColor = System.Drawing.Color.Transparent;
                lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                break;
        }

        lblStatusBadge.Text = isEn ? $"STATUS: {_snapshot.ArticleStatus.ToUpperInvariant()}" : $"TRẠNG THÁI: {_snapshot.ArticleStatus.ToUpperInvariant()}";
        lblStatusBadge.BackColor = System.Drawing.Color.Transparent;
        lblStatusBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
    }

    private void UpdateControlPermissions()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var access = WithdrawalService.GetPermissions(_snapshot);
        bool canOperate = _snapshot!=null && !_busy && _recovery == WithdrawalRecovery.None && tabControl.SelectedTab!=tabHistory;

        radSave.Enabled = canOperate && access.CanSave;
        radSubmit.Enabled = canOperate && access.CanSubmit;
        radReturn.Enabled = canOperate && access.CanReturn;
        radApprove.Enabled = canOperate && access.CanApprove;
        radReject.Enabled = canOperate && access.CanReject;
        radSave.Visible=access.CanSave;radSubmit.Visible=access.CanSubmit;radReturn.Visible=access.CanReturn;radApprove.Visible=access.CanApprove;radReject.Visible=access.CanReject;

        // Auto-select preferred action if current selection is not enabled
        string selectedAction = GetSelectedAction();
        bool selectedEnabled = selectedAction switch
        {
            "Save" => access.CanSave,
            "Submit" => access.CanSubmit,
            "Return" => access.CanReturn,
            "Approve" => access.CanApprove,
            "Reject" => access.CanReject,
            _ => false
        };

        if (!selectedEnabled && canOperate && !_rendering)
        {
            if (radApprove.Enabled) radApprove.Checked = true;
            else if (radSave.Enabled) radSave.Checked = true;
            else if (radSubmit.Enabled) radSubmit.Checked = true;
            else if (radReturn.Enabled) radReturn.Checked = true;
            else if (radReject.Enabled) radReject.Checked = true;
        }

        selectedAction=GetSelectedAction();
        bool hasAnyAction = access.CanSave || access.CanSubmit || access.CanReturn || access.CanApprove || access.CanReject;
        pnlActionCard.Visible = hasAnyAction;

        // BTV fields visibility & enablement
        bool isEditorSaving = selectedAction == "Save" || (selectedAction == "Submit" && _snapshot?.WorkRole == "Editor");
        pnlBtvEvaluation.Visible = isEditorSaving || (_snapshot?.WorkRole == "Editor" && radSave.Enabled);
        cboConsentStatus.Enabled = canOperate && access.CanSave && selectedAction == "Save";
        txtConsentNote.ReadOnly = !(canOperate && access.CanSave && selectedAction == "Save");
        txtConsentNote.BackColor = txtConsentNote.ReadOnly ? Color.FromArgb(248, 250, 252) : Color.White;
        cboRecommendation.Enabled = canOperate && access.CanSave && selectedAction == "Save";

        btnBrowseLocalPdf.Enabled = canOperate && access.CanSave;
        btnClearLocalPdf.Enabled = canOperate && access.CanSave && !string.IsNullOrEmpty(_localPdfPath);

        // Author message visibility
        bool requiresAuthorMessage = selectedAction is "Approve" or "Reject";
        pnlAuthorMessageSection.Visible = requiresAuthorMessage;

        // Checkbox & Note enablement
        foreach(var note in new[]{txtActionNote,txtSubmissionNote,txtDecisionNote}){note.Visible=ReferenceEquals(note,CurrentNote);note.ReadOnly=!canOperate||!hasAnyAction;}
        txtActionNote.ReadOnly = !canOperate || !hasAnyAction;
        txtActionNote.BackColor = txtActionNote.ReadOnly ? Color.FromArgb(248, 250, 252) : Color.White;
        txtAuthorMessage.ReadOnly = !canOperate || !requiresAuthorMessage;
        txtAuthorMessage.BackColor = txtAuthorMessage.ReadOnly ? Color.FromArgb(248, 250, 252) : Color.White;
        chkRequestReviewed.Enabled = canOperate && hasAnyAction;

        // Banners
        if (_recovery == WithdrawalRecovery.RetryPending)
        {
            pnlRecoveryBanner.Visible = true;
            btnRetry.Visible = true;
            lblRecoveryMessage.Text = isEn
                ? "A command confirmation is pending from the server. Click Retry to re-verify safely."
                : "Chưa rõ kết quả thao tác. Bấm Thử lại để kiểm tra yêu cầu trước.";
        }
        else if (_recovery == WithdrawalRecovery.ReloadRequired)
        {
            pnlRecoveryBanner.Visible = true;
            btnRetry.Visible = false;
            lblRecoveryMessage.Text = isEn
                ? "Dossier or session generation has changed. Close and reopen the dossier before continuing."
                : "Thông tin đăng nhập hoặc hồ sơ đã thay đổi. Đóng và mở lại hồ sơ để tiếp tục.";
        }
        else
        {
            pnlRecoveryBanner.Visible = false;
        }

        // Informational notice banner
        pnlNoticeBanner.Visible = false;
        if (_snapshot?.Stage == "Approved")
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Notice: Article withdrawal has been approved. The article is marked 'Withdrawn' and all active tasks are cancelled."
                : "Lưu ý: Yêu cầu rút bài đã được Tổng biên tập chấp thuận. Bài báo chuyển sang trạng thái 'Đã rút', các công việc đang xử lý bị hủy.";
        }
        else if (_snapshot?.Stage == "Rejected")
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Notice: Article withdrawal was NOT approved. The existing academic workflow remains in place (NOT an academic rejection)."
                : "Tổng biên tập không đồng ý cho rút bài. Tiến trình bài giữ nguyên; đây không phải quyết định từ chối đăng.";
        }
        else if (_snapshot?.Stage == "Returned" && _snapshot?.WorkRole == "Editor")
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Notice: Editor-in-Chief returned this dossier for evidence correction. Please re-verify author consent, update PDF, and save a new version."
                : "Tổng biên tập yêu cầu chỉnh sửa. Biên tập viên kiểm tra lại ý kiến tác giả và PDF bằng chứng, rồi lưu phiên bản mới.";
        }
        else if (_snapshot?.Basis != null && _snapshot.Version != null && _snapshot.Basis.SourceRevision != _snapshot.Version.Basis.SourceRevision)
        {
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = isEn
                ? "Notice: Article source revision has changed since this dossier version was saved. Please review and save an updated version."
                : "Bài đã thay đổi so với hồ sơ đã lưu. Kiểm tra lại và lưu hồ sơ mới.";
        }

        if(_snapshot?.Version!=null){cboConsentStatus.Visible=true;txtConsentNote.Visible=true;pnlBtvEvaluation.Visible=true;}
        txtActionNote.Visible=ReferenceEquals(CurrentNote,txtActionNote);txtSubmissionNote.Visible=ReferenceEquals(CurrentNote,txtSubmissionNote);txtDecisionNote.Visible=ReferenceEquals(CurrentNote,txtDecisionNote);
        lblActionNoteTitle.Text=selectedAction=="Save"?(isEn?"Internal verification note":"Ghi chú kiểm tra nội bộ"):selectedAction=="Submit"?(isEn?"Submission grounds to Editor-in-Chief":"Ghi chú gửi Tổng biên tập"):(isEn?"Internal decision grounds":"Căn cứ quyết định nội bộ");
        if(_snapshot?.Access.BlockReason is string reason)lblFooterHint.Text=reason;
        UpdateFooterButton();
    }

    private void UpdateFooterButton()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string action = GetSelectedAction();

        btnExecute.Text = action switch
        {
            "Save" => isEn ? "Save Evidence Dossier" : "Lưu",
            "Submit" => isEn ? "Send for approval" : "Gửi Tổng biên tập",
            "Return" => isEn ? "Request dossier updates" : "Yêu cầu bổ sung",
            "Approve" => isEn ? "Allow withdrawal" : "Đồng ý cho rút bài",
            "Reject" => isEn ? "Decline withdrawal" : "Không đồng ý rút bài",
            _ => isEn ? "Execute Action" : "Thực hiện thao tác"
        };

        if (tabControl.SelectedTab == tabHistory)
        {
            btnExecute.Visible = false;
            btnExecute.Enabled = false;
            lblFooterHint.Text = isEn
                ? "Select an action to view its recorded details."
                : "Chọn một thao tác để xem chi tiết đã ghi nhận.";
            return;
        }

        var access = _snapshot == null ? new WithdrawalAccess(false, false, false, false, false, false, false, null) : WithdrawalService.GetPermissions(_snapshot);
        bool canAct = action switch
        {
            "Save" => access.CanSave,
            "Submit" => access.CanSubmit,
            "Return" => access.CanReturn,
            "Approve" => access.CanApprove,
            "Reject" => access.CanReject,
            _ => false
        };

        bool canOperate = _snapshot!=null && !_busy && _recovery == WithdrawalRecovery.None && tabControl.SelectedTab!=tabHistory;
        btnExecute.Visible = canAct;
        bool savedMatches=_snapshot?.Version is {} v&&v.Basis.RequestId==_snapshot.Basis?.RequestId&&string.IsNullOrEmpty(_localPdfPath)&&v.ConsentNote==txtConsentNote.Text.Trim()&&v.ConsentStatus==GetSelectedConsentStatus()&&v.Recommendation==GetSelectedRecommendation();
        btnExecute.Enabled = canOperate && canAct && pnlActionCard.Visible&&(action!="Submit"||savedMatches);

        if (!pnlActionCard.Visible)
        {
            lblFooterHint.Text = isEn
                ? "No pending withdrawal actions available for your current role on this dossier."
                : "Hiện bạn chỉ có thể xem hồ sơ rút bài này.";
        }
        else if (_recovery != WithdrawalRecovery.None)
        {
            lblFooterHint.Text = isEn
                ? "The previous result still needs checking. Click Retry before starting another action."
                : "Chưa rõ kết quả. Bấm 'Thử lại' để kiểm tra yêu cầu trước.";
        }
        else
        {
            lblFooterHint.Text = isEn
                ? "Verify the dossier, author consent, and confirmation checkbox before executing."
                : "Vui lòng kiểm tra kỹ hồ sơ, đồng thuận của tác giả và đánh dấu xác nhận trước khi thực hiện.";
        }
    }

    private void RenderBasisAndEvidence()
    {
        if (_snapshot == null)
        {
            lblMetaRequestStateValue.Text = "—";
            lblMetaRequestedByValue.Text = "—";
            lblMetaRequestedTimeValue.Text = "—";
            lblMetaArticleStatusValue.Text = "—";
            lblMetaSourceStatusValue.Text = "—";
            txtBasisReason.Text = string.Empty;
            dgvAuthors.Rows.Clear();
            lblServerEvidenceInfo.Text = "—";
            btnOpenFile.Enabled = false;
            btnDownloadFile.Enabled = false;
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        var basis = _snapshot.Basis;

        if (basis != null)
        {
            lblMetaRequestStateValue.Text = TranslateStage(_snapshot.Stage,isEn);
            var reqAuthor = basis.Authors.FirstOrDefault(a => a.UserId == basis.RequestedBy);
            string reqName = reqAuthor != null ? $"{reqAuthor.Name} ({reqAuthor.Email})" : (isEn ? $"User #{basis.RequestedBy}" : $"Tác giả #{basis.RequestedBy}");
            lblMetaRequestedByValue.Text = reqName;
            lblMetaRequestedTimeValue.Text = basis.RequestedUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
            lblMetaArticleStatusValue.Text = basis.ArticleStatus;

            if (_snapshot.Version != null && basis.SourceRevision != _snapshot.Version.Basis.SourceRevision)
            {
                lblMetaSourceStatusValue.Text = isEn ? "Source changed since reviewed version" : "Thông tin bài đã thay đổi so với phiên bản đã lưu";
                lblMetaSourceStatusValue.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }
            else
            {
                lblMetaSourceStatusValue.Text = isEn ? "Source matches current revision" : "Thông tin bài khớp bản đã lưu";
                lblMetaSourceStatusValue.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            }

            txtBasisReason.Text = basis.Reason;

            dgvAuthors.Rows.Clear();
            foreach (var auth in basis.Authors)
            {
                string role = auth.Primary
                    ? (isEn ? "Primary Author" : "Tác giả chính")
                    : (isEn ? "Co-Author" : "Đồng tác giả");

                int rIdx = dgvAuthors.Rows.Add(auth.Name, auth.Email, role);
                if (auth.Primary)
                {
                    dgvAuthors.Rows[rIdx].DefaultCellStyle.Font = new Font(dgvAuthors.Font, FontStyle.Bold);
                }
            }
        }
        else
        {
            lblMetaRequestStateValue.Text = isEn ? "No Request" : "Chưa có yêu cầu rút bài";
            lblMetaRequestedByValue.Text = "—";
            lblMetaRequestedTimeValue.Text = "—";
            lblMetaArticleStatusValue.Text = _snapshot.ArticleStatus;
            lblMetaSourceStatusValue.Text = "—";
            txtBasisReason.Text = isEn ? "(No active withdrawal request)" : "(Chưa có yêu cầu rút bài)";
            dgvAuthors.Rows.Clear();
        }

        // Server Evidence info
        var ev = _snapshot.Version?.Evidence;
        if (ev != null)
        {
            lblServerEvidenceInfo.Text = isEn
                ? $"Saved PDF: {ev.Name} ({ev.Size / 1024} KB) · Saved by {_snapshot.Version?.EditorName} at {_snapshot.Version?.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm}"
                : $"File đã lưu: {ev.Name} ({ev.Size / 1024} KB) · Biên tập viên {_snapshot.Version?.EditorName} lưu lúc {_snapshot.Version?.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm}";
        }
        else
        {
            lblServerEvidenceInfo.Text = isEn ? "No server evidence file saved yet." : "Chưa có file bằng chứng lưu trên hệ thống.";
        }

        lblLocalPdfStatus.Text=!string.IsNullOrEmpty(_localPdfPath)?Path.GetFileName(_localPdfPath)+(isEn?" · Unsaved":" · Chưa lưu"):(ev!=null?(isEn?"Using saved PDF":"Giữ PDF đã lưu"):(isEn?"No local PDF selected":"Chưa chọn PDF trên máy"));
        UpdateEvidenceButtons();
    }

    private void UpdateEvidenceButtons()
    {
        var access = _snapshot == null ? new WithdrawalAccess(false, false, false, false, false, false, false, null) : WithdrawalService.GetPermissions(_snapshot);
        bool hasServerFile = !string.IsNullOrEmpty(_snapshot?.Version?.Evidence?.Key);
        bool canDownload = access.CanDownloadFile && hasServerFile && !_busy && _recovery == WithdrawalRecovery.None;

        btnOpenFile.Enabled = canDownload;
        btnDownloadFile.Enabled = canDownload;
    }

    private void RenderVersionInfo()
    {
        if (_snapshot == null)
        {
            lblMetaVersionNumValue.Text = "—";
            lblMetaSavedInfoValue.Text = "—";
            lblMetaSubmissionInfoValue.Text = "—";
            lblMetaDecisionInfoValue.Text = "—";
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        var v = _snapshot.Version;

        if (v != null)
        {
            lblMetaVersionNumValue.Text = isEn
                ? $"Version #{v.Number} (State: {TranslateStage(v.State, isEn)})"
                : $"Phiên bản #{v.Number} (Trạng thái: {TranslateStage(v.State, isEn)})";

            lblMetaSavedInfoValue.Text = isEn
                ? $"{v.EditorName} at {v.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm} · Grounds: {v.Note}"
                : $"{v.EditorName} lúc {v.SavedUtc.ToVietnamTime():dd/MM/yyyy HH:mm} · Căn cứ: {v.Note}";

            if (v.SubmittedUtc.HasValue)
            {
                lblMetaSubmissionInfoValue.Text = isEn
                    ? $"Submitted at {v.SubmittedUtc.Value.ToVietnamTime():dd/MM/yyyy HH:mm}: {v.SubmissionNote}"
                    : $"Đã gửi duyệt lúc {v.SubmittedUtc.Value.ToVietnamTime():dd/MM/yyyy HH:mm}: {v.SubmissionNote}";
            }
            else
            {
                lblMetaSubmissionInfoValue.Text = isEn ? "Not yet submitted to Editor-in-Chief" : "Chưa trình Tổng biên tập phê duyệt";
            }

            if (v.DecisionUtc.HasValue && v.DecisionActorId.HasValue)
            {
                string dec = TranslateStage(v.State,isEn);
                lblMetaDecisionInfoValue.Text = isEn
                    ? $"{dec} by {v.DecisionActorName} at {v.DecisionUtc.Value.ToVietnamTime():dd/MM/yyyy HH:mm}: {v.DecisionNote}"
                    : $"{dec} bởi {v.DecisionActorName} lúc {v.DecisionUtc.Value.ToVietnamTime():dd/MM/yyyy HH:mm}: {v.DecisionNote}";
            }
            else
            {
                lblMetaDecisionInfoValue.Text = isEn ? "Pending Editor-in-Chief Decision" : "Đang chờ Tổng biên tập quyết định";
            }
        }
        else
        {
            lblMetaVersionNumValue.Text = isEn ? "No version saved yet" : "Chưa có kết quả đối chiếu đã lưu";
            lblMetaSavedInfoValue.Text = "—";
            lblMetaSubmissionInfoValue.Text = isEn ? "Not yet submitted" : "Chưa gửi duyệt";
            lblMetaDecisionInfoValue.Text = isEn ? "No decision" : "Chưa có quyết định";
        }
    }

    private void RenderActionsGrid()
    {
        var selected=(dgvActions.CurrentRow?.Tag as WithdrawalAudit);
        dgvActions.Rows.Clear();
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        foreach (var act in _snapshot.Actions)
        {
            int rIdx = dgvActions.Rows.Add(
                act.AtUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm"),
                TranslateAction(act.Action, isEn),
                act.ActorName,
                act.Version.EditorId == act.ActorId ? "Biên tập viên" : "Tổng biên tập",
                act.Note
            );
            dgvActions.Rows[rIdx].Tag = act;
        }

        dgvActions.ClearSelection();dgvActions.CurrentCell=null;
        if(selected!=null)foreach(DataGridViewRow row in dgvActions.Rows)if(row.Tag is WithdrawalAudit a&&a.AtUtc==selected.AtUtc&&a.Action==selected.Action&&a.Version.Id==selected.Version.Id)dgvActions.CurrentCell=row.Cells[0];
        RenderHistoryDetails();
    }

    private void RenderHistoryDetails()
    {
        dgvHistoryAuthors.Rows.Clear();
        var selectedAudit = dgvActions.CurrentRow?.Tag as WithdrawalAudit;
        bool isEn = LanguageService.CurrentLanguage == "en";

        if (selectedAudit == null)
        {
            lblHistDetailTitle.Text = isEn ? "Saved dossier details: (None selected)" : "Hồ sơ khi xử lý: (Chưa chọn)";
            lblHistDecisionNote.Text = "—";
            lblHistAuthorMessage.Text = "—";
            lblHistEvidenceInfo.Text = "—";
            btnOpenFileHistory.Enabled = false;
            btnDownloadHistoryFile.Enabled = false;
            return;
        }

        string actionName = TranslateAction(selectedAudit.Action, isEn);
        lblHistDetailTitle.Text = isEn
            ? $"Snapshot of {actionName} by {selectedAudit.ActorName} at {selectedAudit.AtUtc.ToVietnamTime():dd/MM/yyyy HH:mm}:"
            : $"Hồ sơ lúc {actionName} bởi {selectedAudit.ActorName} lúc {selectedAudit.AtUtc.ToVietnamTime():dd/MM/yyyy HH:mm}:";

        lblHistDecisionNote.Text = isEn
            ? $"Grounds / Note: {selectedAudit.Note}"
            : $"Căn cứ / Ghi chú: {selectedAudit.Note}";

        lblHistAuthorMessage.Text = !string.IsNullOrEmpty(selectedAudit.Version.AuthorMessage)
            ? (isEn ? $"Author Message: {selectedAudit.Version.AuthorMessage}" : $"Thông báo tác giả: {selectedAudit.Version.AuthorMessage}")
            : (isEn ? "Author Message: (None)" : "Thông báo tác giả: (Không có)");

        var ev = selectedAudit.Version.Evidence;
        if (ev != null)
        {
            lblHistEvidenceInfo.Text = $"{ev.Name} ({ev.Size / 1024} KB)";
        }
        else
        {
            lblHistEvidenceInfo.Text = isEn ? "No evidence file attached" : "Không có file bằng chứng";
        }

        var authors = selectedAudit.Version.Basis.Authors ?? [];
        foreach (var auth in authors)
        {
            string role = auth.Primary
                ? (isEn ? "Primary Author" : "Tác giả chính")
                : (isEn ? "Co-Author" : "Đồng tác giả");

            int rIdx = dgvHistoryAuthors.Rows.Add(auth.Name, auth.Email, role);
            if (auth.Primary)
            {
                dgvHistoryAuthors.Rows[rIdx].DefaultCellStyle.Font = new Font(dgvHistoryAuthors.Font, FontStyle.Bold);
            }
        }

        var v=selectedAudit.Version;
        lblHistDecisionNote.Text += $"\n{v.Basis.Title} · {v.Basis.ArticleStatus}\n{v.Basis.Reason}\n{(v.ConsentStatus=="AllAgreed"?(isEn?"All authors agreed":"Tất cả tác giả đã đồng ý"):v.ConsentStatus)}: {v.ConsentNote}\n{TranslateAction("Save",isEn)}: {v.Note}\n{v.SubmissionNote}";
        HandleFormResize();
        UpdateHistoryEvidenceButtons();
    }

    private void UpdateHistoryEvidenceButtons()
    {
        var access = _snapshot == null ? new WithdrawalAccess(false, false, false, false, false, false, false, null) : WithdrawalService.GetPermissions(_snapshot);
        var selectedAudit = dgvActions.CurrentRow?.Tag as WithdrawalAudit;
        bool hasFile = !string.IsNullOrEmpty(selectedAudit?.Version?.Evidence?.Key);
        bool canDownload = access.CanDownloadFile && hasFile && !_busy && _recovery == WithdrawalRecovery.None;

        btnOpenFileHistory.Enabled = canDownload;
        btnDownloadHistoryFile.Enabled = canDownload;
    }

    private sealed record DropdownItem(string Value, string Text)
    {
        public override string ToString() => Text;
    }
}
