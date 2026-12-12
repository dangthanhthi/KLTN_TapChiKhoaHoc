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

partial class FrmDinhChinhThuHoi
{
    private sealed record DropdownItem(string Value, string Text)
    {
        public override string ToString() => Text;
    }

    private sealed record AuthorityItem(int Id, string Name, string Email)
    {
        public override string ToString() => $"{Name} ({Email})";
    }

    private void ConfigureCustomLayout()
    {
        foreach(var flow in new[]{flpOriginalPdfButtons,flpEvidenceButtons,flpNoticePdfButtons,flpCorrectedPdfButtons}) WorkflowFileActionsLayout.Configure(flow);
        WorkflowFileActionsLayout.Configure(flpHistFiles,false);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(1060, 750);

        // Apply modern grid style to grids
        UITheme.ApplyModernGridStyle(dgvAuthors, enableContentSizing: false);
        dgvAuthors.RowTemplate.MinimumHeight = 30;
        dgvAuthors.RowTemplate.Height = 36;
        dgvAuthors.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvActions, enableContentSizing: false);
        dgvActions.RowTemplate.MinimumHeight = 30;
        dgvActions.RowTemplate.Height = 36;
        dgvActions.ColumnHeadersHeight = 34;

        foreach (var grid in new[] { dgvAuthors, dgvActions })
        {
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        }

        dgvActions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        foreach (DataGridViewColumn col in dgvActions.Columns)
        {
            col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }
        dgvActions.Font = new Font("Segoe UI", 11F);
        dgvActions.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
        dgvActions.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
        dgvActions.RowTemplate.Height = 38;

        pnlHeader.AutoSize = false;
        lblArticleTitle.AutoSize = lblArticleCodeAndStatus.AutoSize = false;
        flpHeaderButtons.FlowDirection = FlowDirection.LeftToRight;
        flpEvidenceButtons.WrapContents = false;
        flpNoticePdfButtons.WrapContents = false;
        flpCorrectedPdfButtons.WrapContents = false;
        flpOriginalPdfButtons.WrapContents = false;
        flpHistFiles.WrapContents = false;

        pnlFooter.AutoSize = true;
        pnlFooter.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Dock = DockStyle.Top;
        flpFooterButtons.FlowDirection = FlowDirection.LeftToRight;
        lblFooterHint.Dock = DockStyle.Top;
        lblFooterHint.AutoSize = true;

        txtProcessBasis.MaxLength = 4000;
        txtResponseNote.MaxLength = 4000;
        txtFindings.MaxLength = 4000;
        txtPublicTitle.MaxLength = 250;
        txtPublicText.MaxLength = 10000;
        txtAuthorMessage.MaxLength = 4000;
        txtSaveNote.MaxLength = 4000;
        txtSubmitNote.MaxLength = 4000;
        txtReturnNote.MaxLength = 4000;
        txtApproveNote.MaxLength = 4000;
        txtPublishNote.MaxLength = 4000;

        PopulateDropdownItems();
        SizeChanged += (_, _) => HandleFormResize();

        pnlHistorySplit.Orientation = Orientation.Horizontal;
        pnlHistorySplit.SplitterDistance = 240;
        pnlHistorySplit.SizeChanged += (_, _) =>
        {
            if (pnlHistorySplit.Height > 360)
            {
                pnlHistorySplit.SplitterDistance = Math.Max(180, Math.Min(280, pnlHistorySplit.Height / 2));
            }
        };

        tblHistoryMeta.RowCount = 6;
        tblHistoryMeta.RowStyles.Clear();
        for(int i=0;i<6;i++) tblHistoryMeta.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        foreach(var label in tblHistoryMeta.Controls.OfType<Label>()) {label.AutoSize=true;label.Dock=DockStyle.Fill;label.Margin=new Padding(0,4,12,4);label.UseMnemonic=false;}
        UpdateActionNoteVisibility();
    }

    private void HandleFormResize()
    {
        pnlPublishedCard.Width = pnlPublishedScroll.ClientSize.Width - 40;
        pnlAuthorsCard.Width = pnlPublishedScroll.ClientSize.Width - 40;

        int dossierCardWidth = pnlDossierScroll.ClientSize.Width - 40;
        pnlKindCard.Width = dossierCardWidth;
        pnlAuthorityCard.Width = dossierCardWidth;
        pnlProcessBasisCard.Width = dossierCardWidth;
        pnlFindingsCard.Width = dossierCardWidth;
        pnlEvidenceCard.Width = dossierCardWidth;
        pnlPublicBlockCard.Width = dossierCardWidth;
        pnlAuthorMessageCard.Width = dossierCardWidth;
        pnlActionCard.Width = dossierCardWidth;
    }

    private void PopulateDropdownItems()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string? currentKind = (cboKind.SelectedItem as DropdownItem)?.Value;
        string? currentResponseState = (cboResponseState.SelectedItem as DropdownItem)?.Value;

        cboKind.Items.Clear();
        cboKind.Items.Add(new DropdownItem("Correction", isEn ? "Correction (Amendment)" : "Đính chính bài báo"));
        cboKind.Items.Add(new DropdownItem("Retraction", isEn ? "Retraction (Post-publication)" : "Thu hồi sau xuất bản"));

        int kindIdx = 0;
        if (!string.IsNullOrEmpty(currentKind))
        {
            for (int i = 0; i < cboKind.Items.Count; i++)
            {
                if ((cboKind.Items[i] as DropdownItem)?.Value == currentKind)
                {
                    kindIdx = i;
                    break;
                }
            }
        }
        cboKind.SelectedIndex = kindIdx;

        cboResponseState.Items.Clear();
        cboResponseState.Items.Add(new DropdownItem("Received", isEn ? "Received / Compared Explanation" : "Đã nhận và kiểm tra giải trình"));
        cboResponseState.Items.Add(new DropdownItem("NotApplicableByPolicy", isEn ? "Not Applicable by Policy / Regulations" : "Không yêu cầu theo căn cứ quy chế"));
        cboResponseState.Items.Add(new DropdownItem("Pending", isEn ? "Pending / Incomplete Explanation" : "Chưa hoàn tất giải trình"));

        int respIdx = 0;
        if (!string.IsNullOrEmpty(currentResponseState))
        {
            for (int i = 0; i < cboResponseState.Items.Count; i++)
            {
                if ((cboResponseState.Items[i] as DropdownItem)?.Value == currentResponseState)
                {
                    respIdx = i;
                    break;
                }
            }
        }
        cboResponseState.SelectedIndex = respIdx;
    }

    private void PopulateAuthorities()
    {
        cboAuthorities.Items.Clear();
        if (_snapshot?.Authorities != null)
            foreach (var auth in _snapshot.Authorities)
                cboAuthorities.Items.Add(new AuthorityItem(auth.Id, auth.Name, auth.Email));

        int authorityId=GetSelectedAuthorityId();
        cboAuthorities.SelectedIndex=-1;
        for(int index=0;index<cboAuthorities.Items.Count;index++)
            if(cboAuthorities.Items[index] is AuthorityItem item && item.Id==authorityId){cboAuthorities.SelectedIndex=index;break;}
        pnlAuthorityCard.Visible=false;
        lblAuthorityStatus.Text=string.Empty;
        lblAuthorityStatus.Visible=false;
}

    private void ApplyLocalizedTexts()
    {
        bool wasRendering = _rendering; _rendering = true;
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Post-Publication Amendment Dossier (Correction / Retraction)"
            : "Đính chính và thu hồi";

        // Tabs
        tabPublishedBasis.Text = isEn ? "Published Basis" : "Bài đã xuất bản";
        tabDossier.Text = isEn ? "Dossier and notice" : "Hồ sơ và thông báo";
        tabHistory.Text = isEn ? "Processing history" : "Lịch sử xử lý";

        // Header buttons
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";
        btnNewDossier.Text = isEn ? "Start Next Dossier" : "Lập hồ sơ tiếp theo";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        // Tab 1: Published Basis
        lblPublishedBasisTitle.Text = isEn
            ? "Published Article Metadata and Verification Basis"
            : "Thông tin bài đã xuất bản";
        lblMetaIssueTitle.Text = isEn ? "Published Issue:" : "Số tạp chí:";
        lblMetaDoiTitle.Text = isEn ? "Assigned DOI:" : "Mã DOI:";
        lblMetaPagesTitle.Text = isEn ? "Issue Pagination:" : "Trang:";
        lblMetaPublishedTitle.Text = isEn ? "Publication Status:" : "Xuất bản:";
        lblMetaHoldTitle.Text = isEn ? "Processing hold:" : "Tạm dừng xử lý:";
        lblMetaRetractedTitle.Text = isEn ? "Retraction status:" : "Thu hồi:";
        lblOriginalPdfSectionTitle.Text = isEn
            ? "Original Published PDF (Retained on Retraction):"
            : "Bài đã xuất bản (PDF):";
        btnOpenOriginalPdf.Text = isEn ? "Open PDF" : "Mở PDF";
        btnDownloadOriginalPdf.Text = isEn ? "Download" : "Tải về";
        lblAuthorsTitle.Text = isEn ? "Authors" : "Tác giả";
        colAuthorName.HeaderText = isEn ? "Full Name" : "Họ và tên";
        colAuthorEmail.HeaderText = isEn ? "Email" : "Email";

        // Tab 2: Dossier
        lblKindTitle.Text = isEn
            ? "1. Action after publication:"
            : "1. Hình thức xử lý sau xuất bản:";
        lblKindNotice.Text = isEn
            ? "A correction includes a revised PDF. A retraction retains the original article and shows its retracted status."
            : "Đính chính kèm bản sửa. Thu hồi giữ bài gốc và hiển thị trạng thái thu hồi.";

        lblAuthorityTitle.Text = isEn
            ? "2. Independent editor-in-chief:"
            : "Tổng biên tập duyệt";

        lblProcessBasisCardTitle.Text = isEn
            ? "2. Grounds and author response:"
            : "Căn cứ và giải trình";
        lblProcessBasisTitle.Text = isEn
            ? "Policy Grounds / Procedure Basis (20–4000):"
            : "Căn cứ xử lý:";
        lblResponseStateTitle.Text = isEn
            ? "Author response status:"
            : "Tình trạng giải trình tác giả:";
        lblResponseNoteTitle.Text = isEn
            ? "Response Details / Exemption Grounds (20–4000):"
            : "Giải trình hoặc lý do không yêu cầu:";

        lblFindingsCardTitle.Text = isEn
            ? "3. Verification Findings and Conclusion:"
            : "Kết quả xác minh";
        lblFindingsTitle.Text = isEn
            ? "Verification Findings (20–4000):"
            : "Nội dung xác minh:";

        lblEvidenceTitle.Text = isEn
            ? "4. Internal Evidence and Working Documents (PDF - Not Public):"
            : "Tài liệu nội bộ";
        lblEvidenceSubTitle.Text = isEn
            ? "Internal working minutes, evidence files (max 30MB). Kept internal only."
            : "PDF, tối đa 30 MB. Không công khai.";
        btnBrowseEvidence.Text = isEn ? "Browse..." : "Chọn file...";
        btnClearEvidence.Text = isEn ? "Clear" : "Bỏ chọn";
        btnOpenEvidence.Text = isEn ? "Open" : "Mở";
        btnDownloadEvidence.Text = isEn ? "Download" : "Tải về";

        // Public block
        lblPublicBlockHeader.Text = isEn
            ? "Public notice"
            : "Thông báo công khai";
        lblPublicBlockSubtitle.Text = isEn
            ? "Important: This block is published publicly. Accessible by readers and authors alike."
            : "Nội dung này sẽ hiển thị công khai.";
        lblPublicTitleLabel.Text = isEn
            ? "Notice title:"
            : "Tiêu đề thông báo:";
        lblPublicTextLabel.Text = isEn
            ? "Notice content:"
            : "Nội dung thông báo:";
        lblNoticePdfTitle.Text = isEn
            ? "Public notice PDF:"
            : "PDF thông báo công khai:";
        btnBrowseNoticePdf.Text = isEn ? "Browse..." : "Chọn file...";
        btnClearNoticePdf.Text = isEn ? "Clear" : "Bỏ chọn";
        btnOpenNoticePdf.Text = isEn ? "Open" : "Mở";
        btnDownloadNoticePdf.Text = isEn ? "Download" : "Tải về";

        lblCorrectedPdfTitle.Text = isEn
            ? "Corrected article PDF:"
            : "PDF bài đã sửa:";
        btnBrowseCorrectedPdf.Text = isEn ? "Browse..." : "Chọn file...";
        btnClearCorrectedPdf.Text = isEn ? "Clear" : "Bỏ chọn";
        btnOpenCorrectedPdf.Text = isEn ? "Open" : "Mở";
        btnDownloadCorrectedPdf.Text = isEn ? "Download" : "Tải về";

        // Author Message
        lblAuthorMessageCardTitle.Text = isEn
            ? "Email to the author:"
            : "Thư gửi tác giả:";
        lblAuthorMessageSubtitle.Text = isEn
            ? "Separate author notification. Do not copy internal findings or mechanism basis here."
            : "Thư gửi tác giả riêng biệt. Không sao chép kết luận nội bộ hoặc căn cứ xử lý vào đây.";

        // Action card
        lblActionCardTitle.Text = isEn
            ? "Dossier action:"
            : "Xử lý hồ sơ:";
        radSave.Text = isEn ? "Save Dossier" : "Lưu hồ sơ";
        radSubmit.Text = isEn ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập";
        radReturn.Text = isEn ? "Return for Correction" : "Trả Biên tập viên kiểm tra lại";
        radApprove.Text = isEn ? "Approve Dossier" : "Phê duyệt hồ sơ";
        radPublish.Text = isEn ? "Publish Notice" : "Ban hành thông báo công khai";

        lblSaveNoteTitle.Text = isEn ? "Save note:" : "Ghi chú lưu hồ sơ:";
        lblSubmitNoteTitle.Text = isEn ? "Note to the Editor-in-Chief:" : "Ý kiến gửi Tổng biên tập:";
        lblReturnNoteTitle.Text = isEn ? "Return for Revision Reason (10-4000):" : "Lý do trả hồ sơ yêu cầu chỉnh sửa:";
        lblApproveNoteTitle.Text = isEn ? "Approval note:" : "Ý kiến duyệt:";
        lblPublishNoteTitle.Text = isEn ? "Publication note:" : "Ghi chú công bố:";

        chkPublicFilesReviewed.Text = isEn
            ? "I have thoroughly reviewed all public contents and PDF files, verifying their strict separation from internal evidence."
            : "Tôi đã kiểm tra nội dung, PDF sẽ công khai và không đưa tài liệu nội bộ vào đó.";
        chkAcknowledged.Text = isEn
            ? "I confirm the accuracy of all dossier records, assignment authority, and workflow consequences of this action."
            : "Tôi đã kiểm tra hồ sơ, người phê duyệt và hiểu kết quả của thao tác này.";

        lblActionDirtyHint.Text = isEn
            ? "Dossier has unsaved modifications. Please save dossier before submitting."
            : "Lưu thay đổi trước khi trình duyệt.";

        // History
        colActionName.HeaderText = isEn ? "Action" : "Thao tác";
        colActorName.HeaderText = isEn ? "Actor" : "Người thực hiện";
        colAtUtc.HeaderText = isEn ? "Time" : "Thời gian";
        colActionNote.HeaderText = isEn ? "Action Note" : "Ghi chú thao tác";

        lblHistoryDetailTitle.Text = isEn
            ? "Dossier details:"
            : "Chi tiết hồ sơ:";
        lblHistMetaVersionTitle.Text = isEn ? "Version:" : "Phiên bản:";
        lblHistMetaKindTitle.Text = isEn ? "Kind:" : "Phân loại:";
        lblHistMetaEditorTitle.Text = isEn ? "Editor:" : "Biên tập viên:";
        lblHistMetaAuthorityTitle.Text = isEn ? "Editor-in-Chief:" : "Tổng biên tập:";
        lblHistMetaSavedTitle.Text = isEn ? "Saved At:" : "Thời điểm lưu:";
        lblHistMetaStateTitle.Text = isEn ? "State:" : "Trạng thái:";

        lblHistProcessBasisTitle.Text = isEn ? "Process Basis:" : "Căn cứ xử lý:";
        lblHistResponseTitle.Text = isEn ? "Response Note:" : "Chi tiết giải trình:";
        lblHistFindingsTitle.Text = isEn ? "Verification Findings:" : "Kết luận xác minh:";
        lblHistPublicTitleLabel.Text = isEn ? "Public Notice Title:" : "Tiêu đề thông báo:";
        lblHistPublicTextLabel.Text = isEn ? "Public Notice Text:" : "Nội dung thông báo:";
        lblHistAuthorMessageTitle.Text = isEn ? "Author Message:" : "Thông báo gửi tác giả:";
        lblHistActionNoteTitle.Text = isEn ? "Action Note:" : "Ý kiến xử lý:";
        lblHistFilesTitle.Text = isEn ? "PDF Files Attached to this Version:" : "Các file PDF đính kèm tại phiên này:";

        btnHistEvidence.Text = isEn ? "Open Evidence PDF" : "Mở file tài liệu xác minh (PDF)";
        btnHistNoticePdf.Text = isEn ? "Open Notice PDF" : "Mở file thông báo (PDF)";
        btnHistCorrectedPdf.Text = isEn ? "Open Corrected PDF" : "Mở file bản thảo sửa (PDF)";

        PopulateDropdownItems();
        RenderPublishedMetadata();
        UpdateBadges();
        UpdateControlPermissions();
        UpdateFooterButton();
        UpdateFileLabels();
        _rendering = wasRendering;
    }

    private void RenderPublishedMetadata()
    {
        if (_snapshot == null) return;
        bool en = LanguageService.CurrentLanguage == "en";
        var basis = _snapshot.Basis;
        lblMetaIssueValue.Text = string.IsNullOrEmpty(basis.IssueTitle) ? "—" : basis.IssueTitle;
        lblMetaPublishedValue.Text = basis.Published ? (en ? "Published" : "Đã xuất bản") : (en ? "Not published" : "Chưa xuất bản");
        lblMetaHoldValue.Text = basis.HasHold ? (en ? "On hold" : "Đang tạm dừng") : (en ? "None" : "Không");
        lblMetaRetractedValue.Text = basis.Retracted ? (en ? "Retracted" : "Đã thu hồi") : (en ? "No" : "Không");
    }

    private void UpdateBadges()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string stage = _snapshot?.Stage ?? "Draft";
        string kind = GetSelectedKind();

        lblStageBadge.Text = stage switch
        {
            "NoDossier" => isEn ? "No dossier" : "Chưa có hồ sơ",
            "Editing" => isEn ? "Editing" : "Đang soạn",
            "PendingAuthority" => isEn ? "Pending Editor-in-Chief Approval" : "Chờ Tổng biên tập duyệt",
            "Returned" => isEn ? "Returned for Correction" : "Yêu cầu bổ sung",
            "Approved" => isEn ? "Approved" : "Đã duyệt phát hành",
            "Published" => isEn ? "Published" : "Đã công bố",
            _ => stage
        };

        lblStageBadge.BackColor = System.Drawing.Color.Transparent;

        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        lblKindBadge.Text = kind switch
        {
            "Retraction" => isEn ? "Retraction" : "Thu hồi sau xuất bản",
            _ => isEn ? "Correction" : "Đính chính"
        };

        lblKindBadge.BackColor = System.Drawing.Color.Transparent;

        lblKindBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        string role = _snapshot?.WorkRole ?? AuthService.CurrentWorkRole.ToString();
        lblRoleBadge.Text = role switch
        {
            "EditorInChief" or "EIC" => isEn ? "Editor-in-Chief" : "Tổng biên tập",
            "Editor" => isEn ? "Editor" : "Biên tập viên",
            _ => role
        };

        bool isRetracted = _snapshot?.Basis.Retracted == true;
        lblRetractedBadge.Visible = isRetracted;
        if (isRetracted)
        {
            lblRetractedBadge.Text = isEn ? "RETRACTED" : "ĐÃ THU HỒI";
        }
    }

    private void UpdateControlPermissions()
    {
        var access = PublicationAmendmentService.GetPermissions(_snapshot);
        bool isEn = LanguageService.CurrentLanguage == "en";
        bool hasRecovery = _recovery != PublicationAmendmentRecovery.None;
        bool isBusyOrRecovery = _busy || hasRecovery || tabControl.SelectedTab == tabHistory;
        bool isPublished = _snapshot?.Version?.State == "Published" && !_newDossier;
        bool isDirty = IsDirtyComparedToSavedVersion();
        lblNoticeMessage.Text = _snapshot != null ? access.BlockReason ?? string.Empty : string.Empty;
        pnlNoticeBanner.Visible = !string.IsNullOrWhiteSpace(lblNoticeMessage.Text);

        // Radios
        radSave.Visible = access.CanSave;
        radSubmit.Visible = access.CanSubmit;
        radReturn.Visible = access.CanReturn;
        radApprove.Visible = access.CanApprove;
        radPublish.Visible = access.CanPublish;

        radSave.Enabled = !isBusyOrRecovery && access.CanSave && !isPublished;
        radSubmit.Enabled = !isBusyOrRecovery && access.CanSubmit && !isDirty && !isPublished;
        radReturn.Enabled = !isBusyOrRecovery && access.CanReturn;
        radApprove.Enabled = !isBusyOrRecovery && access.CanApprove && _snapshot?.Version?.ResponseState != "Pending";
        radPublish.Enabled = !isBusyOrRecovery && access.CanPublish;

        // Dirty hint
        if (isDirty && access.CanSubmit && !isPublished)
        {
            lblActionDirtyHint.Visible = true;
        }
        else
        {
            lblActionDirtyHint.Visible = false;
        }

        // Editable fields: only BTV when CanSave and not published
        bool canEditFields = !isBusyOrRecovery && access.CanSave && !isPublished;
        cboKind.Enabled = canEditFields;
        cboAuthorities.Enabled = canEditFields;
        txtProcessBasis.ReadOnly = !canEditFields;
        cboResponseState.Enabled = canEditFields;
        txtResponseNote.ReadOnly = !canEditFields;
        txtFindings.ReadOnly = !canEditFields;
        txtPublicTitle.ReadOnly = !canEditFields;
        txtPublicText.ReadOnly = !canEditFields;
        txtAuthorMessage.ReadOnly = !canEditFields;

        // File buttons
        btnBrowseEvidence.Enabled = canEditFields;
        btnClearEvidence.Enabled = canEditFields && !string.IsNullOrEmpty(_localEvidencePath);

        btnBrowseNoticePdf.Enabled = canEditFields;
        btnClearNoticePdf.Enabled = canEditFields && !string.IsNullOrEmpty(_localNoticePdfPath);

        string kind = GetSelectedKind();
        bool isCorrection = kind == "Correction";
        lblCorrectedPdfTitle.Visible = isCorrection;
        pnlCorrectedPdfRow.Visible = isCorrection;

        btnBrowseCorrectedPdf.Enabled = canEditFields && isCorrection;
        btnClearCorrectedPdf.Enabled = canEditFields && isCorrection && !string.IsNullOrEmpty(_localCorrectedPdfPath);

        // Note textboxes & checkboxes
        string currentAction = GetSelectedAction();
        txtSaveNote.ReadOnly = !radSave.Enabled;
        txtSubmitNote.ReadOnly = !radSubmit.Enabled;
        txtReturnNote.ReadOnly = !radReturn.Enabled;
        txtApproveNote.ReadOnly = !radApprove.Enabled;
        txtPublishNote.ReadOnly = !radPublish.Enabled;

        chkAcknowledged.Enabled = !isBusyOrRecovery && !string.IsNullOrEmpty(currentAction);
        chkPublicFilesReviewed.Enabled = !isBusyOrRecovery && !string.IsNullOrEmpty(currentAction) && currentAction != "Return";
        chkPublicFilesReviewed.Visible = currentAction != "Return";

        // New Dossier button: visible when published and user is BTV with CanSave
        btnNewDossier.Visible = isPublished && access.CanSave;
        btnNewDossier.Enabled = !isBusyOrRecovery;

        bool filesAllowed = !_busy && access.CanDownloadFile;
        btnOpenOriginalPdf.Enabled = btnDownloadOriginalPdf.Enabled = filesAllowed && _snapshot?.Basis.OriginalPdf != null;
        btnOpenEvidence.Enabled = !_busy && access.CanView && (!string.IsNullOrEmpty(_localEvidencePath) || filesAllowed && _snapshot?.Version?.Evidence != null);
        btnOpenNoticePdf.Enabled = !_busy && access.CanView && (!string.IsNullOrEmpty(_localNoticePdfPath) || filesAllowed && _snapshot?.Version?.NoticePdf != null);
        btnOpenCorrectedPdf.Enabled = !_busy && access.CanView && (!string.IsNullOrEmpty(_localCorrectedPdfPath) || filesAllowed && _snapshot?.Version?.CorrectedPdf != null);
        btnDownloadEvidence.Enabled = filesAllowed && _snapshot?.Version?.Evidence != null;
        btnDownloadNoticePdf.Enabled = filesAllowed && _snapshot?.Version?.NoticePdf != null;
        btnDownloadCorrectedPdf.Enabled = filesAllowed && _snapshot?.Version?.CorrectedPdf != null;
        foreach (var button in new[] { btnHistEvidence, btnHistNoticePdf, btnHistCorrectedPdf })
            button.Enabled = filesAllowed && dgvActions.CurrentCell != null && button.Tag is string key && !string.IsNullOrWhiteSpace(key);

        // Banners
        pnlRecoveryBanner.Visible = hasRecovery;
        if (_recovery == PublicationAmendmentRecovery.RetryPending)
        {
            lblRecoveryMessage.Text = isEn
                ? "Previous request outcome uncertain. Use Retry to check the previous request."
                : "Yêu cầu trước đó chưa rõ kết quả. Vui lòng bấm 'Thử lại' để kiểm tra yêu cầu trước.";
            btnRetry.Visible = true;
        }
        else if (_recovery == PublicationAmendmentRecovery.ReloadRequired)
        {
            lblRecoveryMessage.Text = isEn
                ? "Dossier data has been modified. Close and reopen to continue."
                : "Dữ liệu đã được cập nhật. Vui lòng đóng và mở lại để tiếp tục.";
            btnRetry.Visible = false;
        }

        pnlErrorBanner.Visible = !string.IsNullOrEmpty(_errorMessage);
        lblErrorMessage.Text = _errorMessage ?? string.Empty;

        pnlOutcomeBanner.Visible = !string.IsNullOrEmpty(_outcomeMessage);
        lblOutcomeMessage.Text = _outcomeMessage ?? string.Empty;
    }

    private void UpdateActionNoteVisibility()
    {
        pnlSaveNote.Visible = radSave.Checked;
        pnlSubmitNote.Visible = radSubmit.Checked;
        pnlReturnNote.Visible = radReturn.Checked;
        pnlApproveNote.Visible = radApprove.Checked;
        pnlPublishNote.Visible = radPublish.Checked;

        string action = GetSelectedAction();
        chkPublicFilesReviewed.Visible = action != "Return";
    }

    private void UpdateFooterButton()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        btnExecute.Visible = tabControl.SelectedTab == tabDossier;
        if (_viewDossierButton != null)
        {
            _viewDossierButton.Text = isEn ? "Open processing dossier" : "Mở hồ sơ xử lý";
            _viewDossierButton.Visible = _snapshot != null && tabControl.SelectedTab == tabPublishedBasis;
            _viewDossierButton.Enabled = !_busy && _snapshot != null;
        }
        string action = GetSelectedAction();

        btnExecute.Text = action switch
        {
            "Save" => isEn ? "Save Dossier" : "Lưu",
            "Submit" => isEn ? "Submit to Editor-in-Chief" : "Gửi Tổng biên tập",
            "Return" => isEn ? "Return for Correction" : "Yêu cầu bổ sung",
            "Approve" => isEn ? "Approve Dossier" : "Duyệt",
            "Publish" => isEn ? "Publish Notice" : "Công bố thông báo",
            _ => isEn ? "Select Action" : "Chọn thao tác"
        };

        bool noteValid = GetSelectedNote().Trim().Length is >=10 and <=4000;
        bool filesReviewedValid = action == "Return" || chkPublicFilesReviewed.Checked;
        bool acknowledgedValid = chkAcknowledged.Checked;

        btnExecute.Enabled = tabControl.SelectedTab != tabHistory && _snapshot != null && PublicationAmendmentService.Permitted(_snapshot,action) && !(action=="Submit" && IsDirtyComparedToSavedVersion()) && !(action=="Save" && _snapshot?.Version?.State=="Published" && !_newDossier) && !_busy &&
                             _recovery == PublicationAmendmentRecovery.None &&
                             !string.IsNullOrEmpty(action);

        if (_draftConfirmationNotice && btnExecute.Enabled)
        {
            _draftConfirmationNotice = false;
            _errorMessage = null;
            lblErrorMessage.Text = string.Empty;
            pnlErrorBanner.Visible = false;
        }

        if (string.IsNullOrEmpty(action))
        {
            lblFooterHint.Text = isEn ? "" : "";
        }
        else if (!filesReviewedValid)
        {
            lblFooterHint.Text = isEn
                ? "Please check the confirmation for public files and public contents."
                : "Vui lòng đánh dấu xác nhận đã kiểm tra các nội dung và file PDF sẽ công khai.";
        }
        else if (!acknowledgedValid)
        {
            lblFooterHint.Text = isEn
                ? "Please check the confirmation of grounds, authority, and consequences."
                : "Đánh dấu xác nhận sau khi kiểm tra hồ sơ, người phê duyệt và kết quả thao tác.";
        }
        else if (!noteValid)
        {
            lblFooterHint.Text = isEn
                ? "Please enter an action note between 10 and 4000 characters."
                : "Vui lòng nhập ý kiến xử lý từ 10 đến 4000 ký tự.";
        }
        else
        {
            lblFooterHint.Text = string.Empty;
        }

        StyleAmendmentButton(btnExecute);
    }

    private void UpdateCounters()
    {
        lblProcessBasisCounter.Text = $"{txtProcessBasis.Text.Length} / 4000";
        lblResponseNoteCounter.Text = $"{txtResponseNote.Text.Length} / 4000";
        lblFindingsCounter.Text = $"{txtFindings.Text.Length} / 4000";
        lblPublicTitleCounter.Text = $"{txtPublicTitle.Text.Length} / 250";
        lblPublicTextCounter.Text = $"{txtPublicText.Text.Length} / 10000";
        lblAuthorMessageCounter.Text = $"{txtAuthorMessage.Text.Length} / 4000";

        lblSaveNoteCounter.Text = $"{txtSaveNote.Text.Length} / 4000 · {(LanguageService.CurrentLanguage == "en" ? "minimum 10" : "ít nhất 10 ký tự")}";
        lblSubmitNoteCounter.Text = $"{txtSubmitNote.Text.Length} / 4000 · {(LanguageService.CurrentLanguage == "en" ? "minimum 10" : "ít nhất 10 ký tự")}";
        lblReturnNoteCounter.Text = $"{txtReturnNote.Text.Length} / 4000 · {(LanguageService.CurrentLanguage == "en" ? "minimum 10" : "ít nhất 10 ký tự")}";
        lblApproveNoteCounter.Text = $"{txtApproveNote.Text.Length} / 4000 · {(LanguageService.CurrentLanguage == "en" ? "minimum 10" : "ít nhất 10 ký tự")}";
        lblPublishNoteCounter.Text = $"{txtPublishNote.Text.Length} / 4000 · {(LanguageService.CurrentLanguage == "en" ? "minimum 10" : "ít nhất 10 ký tự")}";
        foreach (var counter in new[] { lblSaveNoteCounter, lblSubmitNoteCounter, lblReturnNoteCounter, lblApproveNoteCounter, lblPublishNoteCounter })
            counter.Width = TextRenderer.MeasureText(counter.Text, counter.Font).Width + EditorialDialogLayout.Px(this,12);
    }

    private void UpdateFileLabels()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        // Evidence
        if (!string.IsNullOrEmpty(_localEvidencePath))
        {
            string name = Path.GetFileName(_localEvidencePath);
            long len = File.Exists(_localEvidencePath) ? new FileInfo(_localEvidencePath).Length : 0;
            lblEvidenceInfo.Text = isEn
                ? $"Local File: {name} ({len / 1024.0:F1} KB) - Unsaved"
                : $"File trên máy: {name} ({len / 1024.0:F1} KB) - Chưa lưu";
            lblEvidenceInfo.ForeColor = Color.FromArgb(2, 132, 199);
            btnOpenEvidence.Visible = true;
            btnDownloadEvidence.Visible = false;
        }
        else if (_snapshot?.Version?.Evidence != null)
        {
            var e = _snapshot.Version.Evidence;
            lblEvidenceInfo.Text = isEn
                ? $"Saved File: {e.Name} ({e.Size / 1024.0:F1} KB)"
                : $"File đã lưu: {e.Name} ({e.Size / 1024.0:F1} KB)";
            lblEvidenceInfo.ForeColor = Color.FromArgb(51, 65, 85);
            btnOpenEvidence.Visible = true;
            btnDownloadEvidence.Visible = true;
        }
        else
        {
            lblEvidenceInfo.Text = isEn ? "No internal evidence PDF selected." : "Chưa chọn file PDF bằng chứng.";
            lblEvidenceInfo.ForeColor = Color.FromArgb(100, 116, 139);
            btnOpenEvidence.Visible = false;
            btnDownloadEvidence.Visible = false;
        }

        // Notice PDF
        if (!string.IsNullOrEmpty(_localNoticePdfPath))
        {
            string name = Path.GetFileName(_localNoticePdfPath);
            long len = File.Exists(_localNoticePdfPath) ? new FileInfo(_localNoticePdfPath).Length : 0;
            lblNoticePdfInfo.Text = isEn
                ? $"Local File: {name} ({len / 1024.0:F1} KB) - Unsaved"
                : $"File trên máy: {name} ({len / 1024.0:F1} KB) - Chưa lưu";
            lblNoticePdfInfo.ForeColor = Color.FromArgb(2, 132, 199);
            btnOpenNoticePdf.Visible = true;
            btnDownloadNoticePdf.Visible = false;
        }
        else if (_snapshot?.Version?.NoticePdf != null)
        {
            var e = _snapshot.Version.NoticePdf;
            lblNoticePdfInfo.Text = isEn
                ? $"Saved File: {e.Name} ({e.Size / 1024.0:F1} KB)"
                : $"File đã lưu: {e.Name} ({e.Size / 1024.0:F1} KB)";
            lblNoticePdfInfo.ForeColor = Color.FromArgb(51, 65, 85);
            btnOpenNoticePdf.Visible = true;
            btnDownloadNoticePdf.Visible = true;
        }
        else
        {
            lblNoticePdfInfo.Text = isEn ? "No public notice PDF selected." : "Chưa chọn file PDF thông báo.";
            lblNoticePdfInfo.ForeColor = Color.FromArgb(100, 116, 139);
            btnOpenNoticePdf.Visible = false;
            btnDownloadNoticePdf.Visible = false;
        }

        // Corrected PDF
        if (!string.IsNullOrEmpty(_localCorrectedPdfPath))
        {
            string name = Path.GetFileName(_localCorrectedPdfPath);
            long len = File.Exists(_localCorrectedPdfPath) ? new FileInfo(_localCorrectedPdfPath).Length : 0;
            lblCorrectedPdfInfo.Text = isEn
                ? $"Local File: {name} ({len / 1024.0:F1} KB) - Unsaved"
                : $"File trên máy: {name} ({len / 1024.0:F1} KB) - Chưa lưu";
            lblCorrectedPdfInfo.ForeColor = Color.FromArgb(2, 132, 199);
            btnOpenCorrectedPdf.Visible = true;
            btnDownloadCorrectedPdf.Visible = false;
        }
        else if (_snapshot?.Version?.CorrectedPdf != null)
        {
            var e = _snapshot.Version.CorrectedPdf;
            lblCorrectedPdfInfo.Text = isEn
                ? $"Saved File: {e.Name} ({e.Size / 1024.0:F1} KB)"
                : $"File đã lưu: {e.Name} ({e.Size / 1024.0:F1} KB)";
            lblCorrectedPdfInfo.ForeColor = Color.FromArgb(51, 65, 85);
            btnOpenCorrectedPdf.Visible = true;
            btnDownloadCorrectedPdf.Visible = true;
        }
        else
        {
            lblCorrectedPdfInfo.Text = isEn ? "No corrected manuscript PDF selected." : "Chưa chọn file PDF bản sửa.";
            lblCorrectedPdfInfo.ForeColor = Color.FromArgb(100, 116, 139);
            btnOpenCorrectedPdf.Visible = false;
            btnDownloadCorrectedPdf.Visible = false;
        }

        // Original PDF
        if (_snapshot?.Basis?.OriginalPdf != null)
        {
            var orig = _snapshot.Basis.OriginalPdf;
            lblOriginalPdfInfo.Text = isEn
                ? $"Original PDF: {orig.Name} ({orig.Size / 1024.0:F1} KB)"
                : $"PDF gốc: {orig.Name} ({orig.Size / 1024.0:F1} KB)";
            lblOriginalPdfInfo.ForeColor = Color.FromArgb(51, 65, 85);
            btnOpenOriginalPdf.Visible = true;
            btnDownloadOriginalPdf.Visible = true;
        }
        else
        {
            lblOriginalPdfInfo.Text = isEn ? "Original PDF not available." : "Chưa có thông tin PDF gốc.";
            lblOriginalPdfInfo.ForeColor = Color.FromArgb(100, 116, 139);
            btnOpenOriginalPdf.Visible = false;
            btnDownloadOriginalPdf.Visible = false;
        }
    }
}
