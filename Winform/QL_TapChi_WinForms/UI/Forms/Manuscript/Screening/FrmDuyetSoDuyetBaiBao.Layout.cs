using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmDuyetSoDuyetBaiBao
    {
        private void ConfigureFormLayout()
        {
            BackColor = UITheme.AppBackground;
            ReadOnlyDocumentLayout.Configure(txtAbstract);

            ApplyCardStyle(pnlHeader);
            ApplyCardStyle(pnlLeftCard);
            ApplyCardStyle(pnlRightCard);
            ApplyCardStyle(pnlSimilarityCard);
            ApplyCardStyle(pnlFooter);

            // Prevent content from slipping under header
            pnlHeader.SendToBack();
            pnlFooter.SendToBack();
            pnlScrollContainer.BringToFront();

            // Dynamic wrapping for article title
            lblArticleTitle.UseMnemonic = false;
            UpdateTitleWrapping();
            pnlHeader.Resize += (s, e) => UpdateTitleWrapping();
            Resize += (s, e) => UpdateTitleWrapping();

            // Configure Files Grid
            UITheme.ApplyModernGridStyle(dgvFiles, enableContentSizing: false);
            dgvFiles.RowTemplate.Height = 34;
            dgvFiles.ColumnHeadersHeight = 36;
            dgvFiles.Font = new Font("Segoe UI", 12F, FontStyle.Regular);

            foreach (DataGridViewColumn col in dgvFiles.Columns)
            {
                col.Resizable = DataGridViewTriState.True;
                col.SortMode = DataGridViewColumnSortMode.Automatic;
            }

            colFileName.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colFileName.MinimumWidth = 180;
            IntakeGridColumnLayout.Configure(dgvFiles, "colFileName", 220, ("colFileType", 130), ("colFileRound", 80));

            // Cell formatting for file type and round
            dgvFiles.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvFiles.Rows.Count) return;

                if (dgvFiles.Columns[e.ColumnIndex] == colFileName && e.Value != null)
                {
                    dgvFiles.Rows[e.RowIndex].Cells[e.ColumnIndex].ToolTipText = e.Value.ToString();
                }
                else if (dgvFiles.Columns[e.ColumnIndex] == colFileType && e.Value != null)
                {
                    e.Value = LanguageService.TranslateFileType(e.Value.ToString() ?? "");
                    e.FormattingApplied = true;
                }
                else if (dgvFiles.Columns[e.ColumnIndex] == colFileRound)
                {
                    if (e.Value is int round)
                    {
                        e.Value = LanguageService.TranslateRound(round);
                        e.FormattingApplied = true;
                    }
                    else if (e.Value == null)
                    {
                        e.Value = "—";
                        e.FormattingApplied = true;
                    }
                }
            };

            // Buttons styling
            UITheme.ApplyPrimaryButton(btnConfirm);
            btnConfirm.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnReload);
            btnReload.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnClose);
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplyPrimaryButton(btnOpenFile);
            btnOpenFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnDownloadFile);
            btnDownloadFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            // Toggle and collapsible buttons
            ConfigureFlatToggleButton(btnToggleAbstract);
            ConfigureFlatToggleButton(btnToggleCoauthors);
            ConfigureFlatToggleButton(btnToggleHistory);
            ConfigureFlatToggleButton(btnToggleReason);

            btnAbstractVi.BorderRadius = 4;
            btnAbstractEn.BorderRadius = 4;
            UpdateAbstractButtonsStyle();
        }

        private void UpdateTitleWrapping()
        {
            if (pnlHeader == null || lblArticleTitle == null) return;
            int availWidth = Math.Max(200, pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal - 20);
            if (lblArticleTitle.MaximumSize.Width != availWidth)
            {
                lblArticleTitle.MaximumSize = new Size(availWidth, 0);
            }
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

        private static void ConfigureFlatToggleButton(ModernButton btn)
        {
            btn.Cursor = Cursors.Hand;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.NormalColor = Color.Transparent;
            btn.HoverColor = Color.FromArgb(243, 248, 253);
            btn.BorderColor = Color.Transparent;
            btn.ForeColor = Color.FromArgb(29, 161, 242);
        }

        private void UpdateAbstractButtonsStyle()
        {
            if (_currentAbstractLang == "vi")
            {
                btnAbstractVi.NormalColor = UITheme.Primary;
                btnAbstractVi.ForeColor = Color.White;
                btnAbstractEn.NormalColor = Color.White;
                btnAbstractEn.ForeColor = Color.FromArgb(61, 74, 87);
            }
            else
            {
                btnAbstractVi.NormalColor = Color.White;
                btnAbstractVi.ForeColor = Color.FromArgb(61, 74, 87);
                btnAbstractEn.NormalColor = UITheme.Primary;
                btnAbstractEn.ForeColor = Color.White;
            }
            FitReadableDecision();
        }

        public void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";

            // Form Title
            Text = isEn
                ? "Editor-in-Chief Screening Review"
                : "Tổng biên tập duyệt sơ bộ bài báo";

            // Header
            lblLeftTitle.Text = isEn ? "Files and manuscript" : "Bản thảo và file đính kèm";
            lblRightTitle.Text = isEn ? "Editor Screening Results" : "Kết quả sơ duyệt của Biên tập viên";
            btnOpenFile.Text = isEn ? "Open File" : "Mở file";
            btnDownloadFile.Text = isEn ? "Download" : "Tải xuống";

            // Columns
            colFileName.HeaderText = isEn ? "File Name" : "Tên file";
            colFileType.HeaderText = isEn ? "File Type" : "Loại file";
            colFileRound.HeaderText = isEn ? "Round" : "Vòng";

            // Abstract section
            btnToggleAbstract.Text = _isAbstractExpanded
                ? (isEn ? "▾ Manuscript Abstract" : "▾ Tóm tắt bản thảo")
                : (isEn ? "▸ Manuscript Abstract" : "▸ Tóm tắt bản thảo");
            btnAbstractVi.Text = isEn ? "Vietnamese" : "Tiếng Việt";
            btnAbstractEn.Text = isEn ? "English" : "English";

            // Coauthors & History headers
            int coauthorCount = _snapshot?.Coauthors?.Items?.Count ?? 0;
            btnToggleCoauthors.Text = _isCoauthorsExpanded
                ? (isEn ? $"▾ Co-authors ({coauthorCount})" : $"▾ Đồng tác giả ({coauthorCount})")
                : (isEn ? $"▸ Co-authors ({coauthorCount})" : $"▸ Đồng tác giả ({coauthorCount})");

            int historyCount = _snapshot?.History?.Items?.Count ?? 0;
            btnToggleHistory.Text = _isHistoryExpanded
                ? (isEn ? $"▾ Manuscript History ({historyCount})" : $"▾ Lịch sử xử lý ({historyCount})")
                : (isEn ? $"▸ Manuscript History ({historyCount})" : $"▸ Lịch sử xử lý ({historyCount})");

            // Editor review section
            lblEditorRecHeader.Text = isEn ? "Recommendation:" : "Đề xuất:";
            lblEditorNotesHeader.Text = isEn ? "Comments:" : "Nhận xét:";
            lblChecklistHeader.Text = isEn ? "Screening Checklist:" : "Kết quả kiểm tra điều kiện sơ duyệt:";
            chkMetadataReviewed.Text = isEn
                ? "Verified manuscript metadata (title, abstract, keywords)"
                : "Đã kiểm tra thông tin bài báo";
            chkOriginalFileReviewed.Text = isEn
                ? "Verified original manuscript (full text, structure)"
                : "Đã kiểm tra bản thảo gốc";
            chkAttachmentsReviewed.Text = isEn
                ? "Verified attachments and supplements (guarantee, appendices)"
                : "Đã kiểm tra file kèm theo";

            lblSimilarityHeader.Text = isEn
                ? "Similarity Check Results:"
                : "Kết quả kiểm tra tương đồng:";

            // Decision section
            lblDecisionHeader.Text = isEn
                ? "Editor-in-Chief Decision:"
                : "Quyết định của Tổng biên tập:";
            btnToggleReason.Text = _isReasonExpanded
                ? (isEn ? "— Collapse reason" : "— Thu gọn lý do")
                : (isEn ? "+ Enter decision reason" : "+ Nhập lý do quyết định");
            lblReasonHeader.Text = isEn
                ? "Editor-in-Chief Reason (min 10 characters):"
                : "Lý do của Tổng biên tập:";
            lblDecisionResultReasonHeader.Text = isEn
                ? "Editor-in-Chief Decision Reason:"
                : "Lý do của Tổng biên tập:";

            // Footer buttons
            btnReload.Text = isEn ? "Reload" : "Tải lại";
            btnClose.Text = isEn ? "Close" : "Đóng";
            btnConfirm.Text = isEn ? "Confirm Decision" : "Xác nhận";

            // Re-render bound details
            if (_snapshot != null && _document != null && _access != null)
            {
                string author = _snapshot.Article?.SubmitterName ?? "—";
                string field = _snapshot.Article?.FieldName ?? "—";
                string received = _snapshot.Article?.ReceivedAt.HasValue == true
                    ? _snapshot.Article.ReceivedAt.Value.ToString("dd/MM/yyyy")
                    : "—";

                lblMetaSummary.Text = isEn
                    ? $"Author: {author} • Field: {field}"
                    : $"Tác giả: {author} • Chuyên ngành: {field}";
                lblReceivedAt.Text = isEn ? $"Received: {received}" : $"Ngày nhận: {received}";

                UpdateStageLabel(_document.Stage ?? _snapshot.Article?.Status);
                UpdateEditorScreeningSection();
                UpdateAbstractContent();
                UpdateCoauthorsContent();
                UpdateHistoryContent();

                if (_isDecided)
                {
                    UpdateDecisionResultBanner(_document);
                }

                // Preserve decision code when language changes
                PopulateDecisions(_access);
            }
            FitReadableDecision();
        }

        private static string FormatStage(string? stage)
        {
            if (string.IsNullOrWhiteSpace(stage)) return "—";
            bool isEn = LanguageService.CurrentLanguage == "en";
            return stage switch
            {
                "PendingEic" => isEn ? "Pending Editor-in-Chief Review" : "Chờ Tổng biên tập duyệt",
                "HeldForVerification" => isEn ? "On Hold for Further Checks" : "Tạm dừng để kiểm tra thêm",
                "ApprovedForReview" => isEn ? "Approved for peer review" : "Đã duyệt chuyển phản biện",
                "Editing" => isEn ? "Editor screening" : "Biên tập viên sơ duyệt",
                "InReview" => isEn ? "Transferred to Review" : "Đã chuyển phản biện",
                "ReturnedToEditor" => isEn ? "Returned to Editor" : "Đã trả Biên tập viên kiểm tra lại",
                "Rejected" => isEn ? "Rejected" : "Đã từ chối bản thảo",
                _ => LanguageService.TranslateStatus(stage)
            };
        }

        private static string FormatRecommendation(string? rec)
        {
            if (string.IsNullOrWhiteSpace(rec) || rec == "-")
                return LanguageService.CurrentLanguage == "en" ? "No recommendation" : "Chưa có đề xuất";
            bool isEn = LanguageService.CurrentLanguage == "en";
            return rec switch
            {
                "TransferToReview" => isEn ? "Send for peer review" : "Đưa bài đi phản biện",
                "RecommendRejection" => isEn ? "Recommend rejection" : "Đề xuất từ chối",
                "RequestException" => isEn ? "Request exception" : "Đề nghị xem xét trường hợp ngoại lệ",
                "RequestSupplement" => isEn ? "Request supplement" : "Yêu cầu bổ sung",
                "HoldForVerification" => isEn ? "Hold for verification" : "Tạm dừng để kiểm tra thêm",
                _ => rec
            };
        }

        private static string FormatDecision(string? dec)
        {
            if (string.IsNullOrWhiteSpace(dec)) return "—";
            bool isEn = LanguageService.CurrentLanguage == "en";
            return dec switch
            {
                "ApproveReview" => isEn ? "Approved for Peer Review" : "Duyệt chuyển phản biện",
                "ReturnToEditor" => isEn ? "Returned to Editor for Re-checking" : "Trả Biên tập viên kiểm tra lại",
                "Reject" => isEn ? "Rejected Manuscript" : "Từ chối bản thảo",
                "ContinueVerification" => isEn ? "Hold for Further Checks" : "Tạm dừng để kiểm tra thêm",
                _ => dec
            };
        }

        private static string FormatFileSize(long bytes)
        {
            if (bytes < 1024) return $"{bytes} B";
            if (bytes < 1048576) return $"{bytes / 1024.0:F1} KB";
            return $"{bytes / 1048576.0:F1} MB";
        }
    }
}
