using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmSoDuyetBaiBao
    {
        private string _currentAbstractLang = "vi";

        private void ConfigureFormLayout()
        {
            // Form background and sizing
            BackColor = UITheme.AppBackground;

            // Apply card styling (clean borders, white backgrounds)
            ApplyCardStyle(pnlHeader);
            ApplyCardStyle(pnlFilesCard);
            ApplyCardStyle(pnlAbstractCard);
            ApplyCardStyle(pnlCoauthorsCard);
            ApplyCardStyle(pnlHistory);
            ApplyCardStyle(pnlRightScreening);
            ApplyCardStyle(pnlSimilarityWebCard);
            ApplyCardStyle(pnlManualSimilarityCard);
            ApplyCardStyle(pnlManualSimilarityResult);
            ApplyCardStyle(pnlSimilarityActions);
            ApplyCardStyle(pnlFooter);

            // Configure Files Grid
            UITheme.ApplyModernGridStyle(dgvDossierFiles, enableContentSizing: false);
            dgvDossierFiles.RowTemplate.Height = 40;
            dgvDossierFiles.RowTemplate.MinimumHeight = 38;
            dgvDossierFiles.ColumnHeadersHeight = 38;

            foreach (DataGridViewColumn col in dgvDossierFiles.Columns)
            {
                col.Resizable = DataGridViewTriState.True;
                col.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFileName.MinimumWidth = 200;

            // Format cell values (Size -> KB/MB, Round -> Vòng n, File tooltip)
            dgvDossierFiles.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvDossierFiles.Rows.Count) return;

                if (dgvDossierFiles.Columns[e.ColumnIndex].Name == "colFileName" && e.Value != null)
                {
                    dgvDossierFiles.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = e.Value.ToString();
                }
                else if (dgvDossierFiles.Columns[e.ColumnIndex].Name == "colFileSize" && e.Value != null)
                {
                    if (long.TryParse(e.Value.ToString(), out long bytes))
                    {
                        e.Value = FormatFileSize(bytes);
                        e.FormattingApplied = true;
                    }
                }
                else if (dgvDossierFiles.Columns[e.ColumnIndex].Name == "colFileRound")
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    if (e.Value == null || string.IsNullOrWhiteSpace(e.Value.ToString()))
                    {
                        e.Value = "—";
                    }
                    else
                    {
                        e.Value = isEn ? $"Round {e.Value}" : $"Vòng {e.Value}";
                    }
                    e.FormattingApplied = true;
                }
            };

            // Modern Buttons Styling
            UITheme.ApplySecondaryButton(btnReload);
            UITheme.ApplyPrimaryButton(btnOpenFile);
            UITheme.ApplySecondaryButton(btnDownloadFile);
            UITheme.ApplySecondaryButton(btnBack);
            UITheme.ApplyPrimaryButton(btnNext);
            UITheme.ApplyPrimaryButton(btnSubmit);
            UITheme.ApplySecondaryButton(btnClose);
            UITheme.ApplySecondaryButton(btnRequestSupplement);
            UITheme.ApplySecondaryButton(btnOpenSimilarityWebsite);
            UITheme.ApplySecondaryButton(btnSelectSimilarityReport);
            UITheme.ApplyPrimaryButton(btnSaveSimilarity);

            // Coauthors & History headers
            lblCoauthorsHeader.ForeColor = UITheme.Primary;
            lblCoauthorsHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);
            lblHistoryHeader.ForeColor = UITheme.Primary;
            lblHistoryHeader.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);

            // Abstract toggles
            UpdateAbstractButtons();

            // Stepper styling
            UpdateStepButtons();
            UpdateStepContentPanels();
            UpdateStep3Summary();
            ConfigureResponsiveDossier();
        }

        private static void ApplyCardStyle(Panel pnl)
        {
            pnl.BackColor = UITheme.CardBackground;
            pnl.Paint += (s, e) =>
            {
                using var pen = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
            };
        }

        private void StyleDossierTab(QL_TapChi_WinForms.UI.Components.ModernButton button, bool selected)
        {
            button.UseConfiguredColors = true;
            QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(button, selected);
            button.NormalColor = selected ? UITheme.Sky100 : Color.White;
            button.HoverColor = UITheme.Sky050;
            button.PressedColor = UITheme.Sky100;
            button.BorderColor = selected ? ButtonPalette.Primary : UITheme.BorderColor;
            button.ForeColor = selected ? ButtonPalette.Primary : UITheme.TextPrimary;
            if (button.Font.SizeInPoints != 11F || !button.Font.Bold)
                button.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            button.Invalidate();
        }

        private void UpdateStepButtons()
        {
            var buttons = new[] { btnStepProfile, btnStepSimilarity, btnStepProposal };
            for (int i = 0; i < buttons.Length; i++) StyleDossierTab(buttons[i], i == _selectedStepIndex);
        }
        private void UpdateStepContentPanels()
        {
            pnlStep0Profile.Visible = (_selectedStepIndex == 0);
            pnlStep1Similarity.Visible = (_selectedStepIndex == 1);
            pnlStep2Proposal.Visible = (_selectedStepIndex == 2);
            pnlStep3Submit.Visible = false;

            // Footer button states
            btnBack.Enabled = (_selectedStepIndex > 0) && !_isBusy;
            btnNext.Visible = (_selectedStepIndex < 2);
            btnSubmit.Visible = _selectedStepIndex == 2 && _access?.CanSubmitToEic == true;

            // Request Supplement in footer is removed/hidden; integrated into Step 3 routing
            btnRequestSupplement.Visible = false;
        }

        private void UpdateAbstractButtons()
        {
            StyleDossierTab(btnAbstractVi, _currentAbstractLang == "vi");
            StyleDossierTab(btnAbstractEn, _currentAbstractLang != "vi");
        }
        private void UpdateStep3Summary()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";

            if (_access is { CanView: true, CanEditLocalDraft: false }
                && _workflowStage is "PendingEic" or "PendingAuthor" or "HeldForVerification" or "ApprovedForReview" or "Rejected")
            {
                pnlStep3Notice.Visible = false;
                lblStep3Notice.Text = "";
                tipDetails.SetToolTip(lblStep3Notice, "");
                tipDetails.SetToolTip(btnSubmit, "");
                return;
            }
            var routing = ScreeningRoutingPolicy.Evaluate(_snapshot, Draft, TimeZoneHelper.VietnamToday, isEn);
            var requirements = string.Join(Environment.NewLine, routing.Errors.Select(e => "• " + e));
            lblStep3Notice.Text = _showScreeningRequirements
                ? (isEn ? "Hide details" : "Thu gọn") + Environment.NewLine + requirements
                : (isEn ? $"{routing.Errors.Count} requirements remaining · Show details" : $"Còn {routing.Errors.Count} điều kiện cần hoàn tất · Xem chi tiết");
            pnlStep3Notice.Visible = !routing.InputReady;
            tipDetails.SetToolTip(lblStep3Notice, requirements);
            tipDetails.SetToolTip(btnSubmit, requirements);

            btnSubmit.Text = _rdoRequestSupplement.Checked
                ? (isEn ? "Request supplement" : "Gửi yêu cầu")
                : (isEn ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập");
        }

        public void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            UpdateSubmissionMetadata();
            UpdateRoutingFields();

            Text = (isEn ? "Manuscript Screening Dossier" : "Sơ duyệt bản thảo")
                + (_isPreviewMode ? (isEn ? " · Preview" : " · Chạy thử") : "");

            // Header labels
            btnReload.Text = isEn ? "Reload" : "Tải lại";
            lblWorkflowStageTitle.Text = isEn ? "Publication workflow:" : "Tiến độ xử lý bài báo:";
            lblFilesCardTitle.Text = isEn ? "Manuscript Files and Attachments" : "File bản thảo && Phụ lục";
            btnOpenFile.Text = isEn ? "Open file" : "Mở file";
            btnDownloadFile.Text = isEn ? "Download" : "Tải xuống";

            colFileName.HeaderText = isEn ? "File name" : "Tên file";
            colFileType.HeaderText = isEn ? "File type" : "Loại file";
            colFileRound.HeaderText = isEn ? "Round" : "Vòng";
            colFileSize.HeaderText = isEn ? "Size" : "Dung lượng";

            lblAbstractCardTitle.Text = isEn ? "Abstract and Keywords" : "Tóm tắt && Từ khóa";
            btnAbstractVi.Text = "Tiếng Việt";
            btnAbstractEn.Text = "English";

            // Steps Tab Bar
            btnStepProfile.Text = isEn ? "1. Dossier" : "1. Hồ sơ";
            btnStepSimilarity.Text = isEn ? "2. Similarity" : "2. Tương đồng";
            btnStepProposal.Text = isEn ? "3. Screening conclusion" : "3. Kết luận";
            btnStepSubmit.Text = isEn ? "4. Review" : "4. Rà soát";

            // Step 0: Profile
            lblStep0Title.Text = isEn ? "Dossier Checklist" : "Kiểm tra hồ sơ";
            lblStep0Desc.Text = isEn
                ? "Verify author metadata and submitted files:"
                : "Kiểm tra thông tin tác giả nộp và file đính kèm:";
            chkMetadataReviewed.Text = isEn
                ? "Verified manuscript metadata"
                : "Đã kiểm tra thông tin bài";
            chkOriginalFileReviewed.Text = isEn
                ? "Verified original manuscript"
                : "Đã kiểm tra bản thảo gốc";
            chkAttachmentsReviewed.Text = isEn
                ? "Verified attachments and supplements"
                : "Đã kiểm tra file kèm theo";

            tipDetails.SetToolTip(chkMetadataReviewed, isEn
                ? "Verify title, abstract, field, keywords, and author contact information."
                : "Kiểm tra tiêu đề, tóm tắt, chuyên ngành, từ khóa và thông tin liên hệ tác giả.");
            tipDetails.SetToolTip(chkOriginalFileReviewed, isEn
                ? "Open and review the original manuscript full text, format, layout, and document structure."
                : "Mở đọc file toàn văn gốc, kiểm tra định dạng, font chữ, bố cục và cấu trúc bản thảo.");
            tipDetails.SetToolTip(chkAttachmentsReviewed, isEn
                ? "Verify cover letter, supplemental data files, and attached declarations (if any)."
                : "Đối chiếu thư cam đoan, dữ liệu phụ lục và tài liệu kèm theo (nếu có).");

            lblStep0Notice.Text = isEn
                ? "Checklist selections and notes are temporary. Closing the window will discard them."
                : "Nội dung kiểm tra này chưa được lưu. Đóng cửa sổ sẽ xóa nội dung đã nhập.";

            // Step 1: Similarity
            lblStep1Title.Text = isEn ? "Record similarity results" : "Ghi nhận kết quả tương đồng";
            lblStep1Desc.Text = isEn
                ? "Check externally, then enter the percentage and attach the report."
                : "Kiểm tra bằng công cụ bên ngoài, nhập tỷ lệ và đính kèm báo cáo.";

            btnOpenSimilarityWebsite.Text = isEn ? "Open similarity checker" : "Mở trang kiểm tra tương đồng";
            lblOpenSimilarityDesc.Text = isEn
                ? "Open external similarity tool in web browser for manuscript analysis."
                : "Mở công cụ trực tuyến trên trình duyệt để kiểm tra trùng lặp bản thảo.";

            lblSimilarityCheckerTitle.Text = isEn ? "Checker tool:" : "Công cụ:";
            txtSimilarityCheckerName.PlaceholderText = isEn
                ? "E.g.: Turnitin, iThenticate..."
                : "Ví dụ: Turnitin, iThenticate...";

            lblSimilarityPercentTitle.Text = isEn ? "Similarity (%):" : "Tỷ lệ tương đồng (%):";
            txtSimilarityPercent.PlaceholderText = isEn ? "E.g.: 12.5" : "Ví dụ: 12.5";
            lblPercentHint.Text = isEn ? "Peer review: below 20%" : "Chuyển phản biện: dưới 20%";

            lblSimilarityReportTitle.Text = isEn ? "Similarity report:" : "Báo cáo kiểm tra tương đồng:";
            btnSelectSimilarityReport.Text = isEn ? "Select file..." : "Chọn file...";
            txtSimilarityReportPath.PlaceholderText = isEn ? "No report file selected" : "Chưa chọn file báo cáo";

            btnSaveSimilarity.Text = isEn ? "Save similarity results" : "Lưu kết quả kiểm tra";
            lblSaveSimilarityHint.Text = isEn
                ? ""
                : "";

            lblSimilarityStatus.Text = isEn
                ? "No similarity results recorded"
                : "Chưa ghi nhận kết quả tương đồng";
            lblSimilarityNote.Text = isEn
                ? "Open external similarity checker to scan files, then enter percentage rate and attach verification report."
                : "Mở trang kiểm tra, tải file lên, rồi nhập tỷ lệ (%) và đính kèm báo cáo.";



            // Step 2: Proposal
            lblStep2Title.Text = isEn ? "Editor Recommendation" : "Đề xuất của Biên tập viên";
            lblStep2Desc.Text = isEn
                ? "Choose action:"
                : "Chọn phương án đề xuất:";
            rdoTransferToReview.Text = isEn
                ? "Recommend transfer to peer review"
                : "Đề xuất chuyển sang phản biện";
            rdoRecommendRejection.Text = isEn
                ? "Recommend rejection"
                : "Đề xuất từ chối bản thảo";
            rdoRequestException.Text = isEn
                ? "Hold for verification"
                : "Đề nghị Tổng biên tập tạm dừng để kiểm tra thêm";
            lblProposalNotesTitle.Text = isEn ? "Comment / reason" : "Nhận xét / Lý do";
            txtProposalNotes.PlaceholderText = isEn
                ? "Enter recommendation notes or justification..."
                : "Nhập ý kiến đề xuất hoặc lý do...";

            // Step 3: Review & Submit
            lblStep3Title.Text = isEn ? "Summary Review and Submission" : "Tổng hợp hồ sơ và trình duyệt";
            lblStep3Desc.Text = isEn
                ? "Review status before submission:"
                : "Kiểm tra lại toàn bộ kết quả trước khi hoàn tất:";
            lblStep3Notice.Text = isEn
                ? "Review the summary information above before completing the screening."
                : "Kiểm tra kỹ các thông tin tổng hợp trên trước khi hoàn tất sơ duyệt.";

            // Footer
            btnRequestSupplement.Text = isEn ? "Request supplement" : "Yêu cầu bổ sung";
            btnBack.Text = isEn ? "Back" : "Quay lại";
            btnNext.Text = isEn ? "Next" : "Tiếp tục";
            btnSubmit.Text = _rdoRequestSupplement.Checked
                ? (isEn ? "Request supplement" : "Gửi yêu cầu")
                : (isEn ? "Submit to Editor-in-Chief" : "Trình Tổng biên tập");
            btnClose.Text = isEn ? "Close" : "Đóng";

            // Update dynamic text
            UpdateStep3Summary();
            UpdateAbstractDisplay();
            UpdateArticleInfoDisplay();
            UpdateActionAvailabilityText();
            UpdateCoauthorsHeaderText();
            UpdateHistoryHeaderText();
            UpdateManualSimilarityResult();
            UpdateSimilarityActionButtons();

            if (_snapshot?.Success == true && _access?.CanView == true)
            {
                RenderCoauthors(_snapshot.Coauthors);
                RenderHistory(_snapshot.History);
            }
            FitDossierLayout();

            dgvDossierFiles.Invalidate();
        }

        private static string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1024 * 1024) return $"{(bytes / 1024.0):F1} KB";
            return $"{(bytes / (1024.0 * 1024.0)):F2} MB";
        }
    }
}
