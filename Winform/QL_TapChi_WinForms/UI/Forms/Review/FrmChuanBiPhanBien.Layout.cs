using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmChuanBiPhanBien
    {
        private void ConfigureFormLayout()
        {
            BackColor = UITheme.AppBackground;
            Shown += (_, _) => FitReviewerLabels();
            DpiChanged += (_, _) => FitReviewerLabels();

            ApplyCardStyle(pnlHeader);
            ApplyCardStyle(pnlStep1);
            ApplyCardStyle(pnlStep2);
            ApplyCardStyle(pnlFooter);

            // Give the badge row a measured height; fill + AutoSize collapses during VI/EN reflow.
            pnlHeaderTop.Controls.Clear();pnlHeaderTop.AutoSize=false;
            flpHeaderBadges.AutoSize=false;flpHeaderBadges.Dock=DockStyle.None;
            btnReload.AutoSize=false;btnReload.Dock=DockStyle.None;
            pnlHeaderTop.Controls.Add(flpHeaderBadges);pnlHeaderTop.Controls.Add(btnReload);
            bool fittingBadges=false;
            void FitBadges()
            {
                if (_readablePreparationReady) { FitReadablePreparation(); return; }
                if(fittingBadges)return;fittingBadges=true;
                try
                {
                    var text=TextRenderer.MeasureText(btnReload.Text,btnReload.Font);
                    btnReload.Size=new Size(text.Width+btnReload.Padding.Horizontal+24,text.Height+btnReload.Padding.Vertical+16);
                    btnReload.Location=new Point(Math.Max(0,pnlHeaderTop.Width-btnReload.Width),0);
                    int width=Math.Max(160,pnlHeaderTop.Width-btnReload.Width-10),x=0,rowHeight=0,total=0;
                    foreach(Control badge in flpHeaderBadges.Controls)
                    {
                        var preferred=badge.GetPreferredSize(Size.Empty);
                        int w=preferred.Width+badge.Margin.Horizontal,h=preferred.Height+badge.Margin.Vertical;
                        if(x>0&&x+w>width){total+=rowHeight;rowHeight=0;x=0;}
                        x+=w;rowHeight=Math.Max(rowHeight,h);
                    }
                    flpHeaderBadges.Bounds=new Rectangle(0,0,width,total+rowHeight);
                    pnlHeaderTop.Height=Math.Max(btnReload.Height,total+rowHeight)+4;
                }
                finally{fittingBadges=false;}
                FitReadablePreparation();
            }
            pnlHeaderTop.SizeChanged+=(_,_)=>FitBadges();
            foreach(var label in new[]{lblArticleCode,lblRound,lblStage})label.TextChanged+=(_,_)=>FitBadges();

            // Step tabs
            btnStep1.BorderRadius = 4;
            btnStep2.BorderRadius = 4;

            pnlUploadRow.AutoSize=true;pnlUploadRow.AutoSizeMode=AutoSizeMode.GrowAndShrink;
            pnlUploadRow.RowStyles.Clear();pnlUploadRow.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            btnBrowseFile.AutoSize=false;btnBrowseFile.MinimumSize=Size.Empty;btnBrowseFile.Dock=DockStyle.Fill;
            pnlUploadRow.ColumnStyles[1].SizeType=SizeType.Absolute;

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
            colFileId.Visible = false;
            IntakeGridColumnLayout.Configure(dgvFiles, "colFileName", 220,
                ("colFileType", 130), ("colFileRound", 80), ("colFileSize", 110));
            dgvFiles.DataBindingComplete += (_, _) => FitFileRows();
            dgvFiles.SizeChanged += (_, _) => FitFileRows();
            dgvFiles.RowHeightChanged += (_, _) => FitFileRows();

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
                else if (dgvFiles.Columns[e.ColumnIndex] == colFileSize && e.Value != null)
                {
                    if (long.TryParse(e.Value.ToString(), out long bytes))
                    {
                        e.Value = FormatFileSize(bytes);
                        e.FormattingApplied = true;
                    }
                }
            };

            // Configure Assignments Grid
            UITheme.ApplyModernGridStyle(dgvAssignments, enableContentSizing: false);
            dgvAssignments.RowTemplate.Height = 44;
            dgvAssignments.ColumnHeadersHeight = 44;
            dgvAssignments.Font = new Font("Segoe UI", 12F, FontStyle.Regular);
            dgvAssignments.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            dgvAssignments.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvAssignments.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvAssignments.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            foreach (DataGridViewColumn col in dgvAssignments.Columns)
            {
                col.Resizable = DataGridViewTriState.True;
                col.SortMode = DataGridViewColumnSortMode.Automatic;
                col.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
            }

            IntakeGridColumnLayout.Configure(dgvAssignments, "colAssigneeName", 220,
                ("colAssigneeRole", 140), ("colAssigneeStatus", 190),
                ("colAssigneeResponseDue", 150), ("colAssigneeCompletionDue", 150));
            dgvAssignments.DataBindingComplete += (_, _) => FitAssignmentRows();
            dgvAssignments.SizeChanged += (_, _) => FitAssignmentRows();
            dgvAssignments.RowHeightChanged += (_, _) => FitAssignmentRows();

            Resize += (s, e) =>
            {
                lblArticleTitle.MaximumSize = Size.Empty;
                lblErrorMessage.MaximumSize = new Size(Math.Max(200, pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal - 30), 0);
            };

            dgvAssignments.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvAssignments.Rows.Count) return;
                if (dgvAssignments.Rows[e.RowIndex].DataBoundItem is ReviewPreparationAssignment a)
                {
                    if (dgvAssignments.Columns[e.ColumnIndex] == colAssigneeRole)
                    {
                        e.Value = FormatRole(a.Priority);
                        e.FormattingApplied = true;
                    }
                    else if (dgvAssignments.Columns[e.ColumnIndex] == colAssigneeStatus)
                    {
                        e.Value = FormatAssignmentStatus(a.Status);
                        e.FormattingApplied = true;
                    }
                    else if (dgvAssignments.Columns[e.ColumnIndex] == colAssigneeResponseDue)
                    {
                        e.Value = a.ResponseDue.HasValue ? a.ResponseDue.Value.ToString("dd/MM/yyyy") : "—";
                        e.FormattingApplied = true;
                    }
                    else if (dgvAssignments.Columns[e.ColumnIndex] == colAssigneeCompletionDue)
                    {
                        e.Value = a.CompletionDue.HasValue ? a.CompletionDue.Value.ToString("dd/MM/yyyy") : "—";
                        e.FormattingApplied = true;
                    }
                }
            };

            // Buttons styling
            UITheme.ApplyPrimaryButton(btnPrimaryAction);
            btnPrimaryAction.Font = new Font("Segoe UI", 12.5F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnBack);
            btnBack.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnClose);
            btnClose.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnNext);
            btnNext.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplyPrimaryButton(btnOpenFile);
            btnOpenFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnDownloadFile);
            btnDownloadFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnBrowseFile);
            btnBrowseFile.Font = new Font("Segoe UI", 12F, FontStyle.Bold);

            UITheme.ApplySecondaryButton(btnReload);
            btnReload.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        }

        private bool _fittingFileRows;
        internal void FitFileRows()
        {
            if (_fittingFileRows) return;
            _fittingFileRows = true;
            try
            {
                int Px(int value) => (int)Math.Round(value * DeviceDpi / 96.0);
                int minimumRow = Math.Max(dgvFiles.RowTemplate.Height, dgvFiles.RowTemplate.MinimumHeight);
                if (minimumRow < Px(34)) minimumRow = Px(34);
                int rowCount = Math.Max(dgvFiles.Rows.Count, _snapshot?.Files?.Count ?? 0);
                int rowsHeight = dgvFiles.Rows.Count > 0
                    ? dgvFiles.Rows.Cast<DataGridViewRow>().Sum(row => row.Height)
                    : rowCount * minimumRow;
                bool horizontal = dgvFiles.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Sum(c => c.Width) > dgvFiles.ClientSize.Width;
                int baseHeight = dgvFiles.ColumnHeadersHeight + rowsHeight + Px(8)
                    + (horizontal ? SystemInformation.HorizontalScrollBarHeight : 0);
                int minHeight = Px(210);
                int height = Math.Max(minHeight, baseHeight);
                if (dgvFiles.Height != height || dgvFiles.MinimumSize.Height != height)
                {
                    dgvFiles.MinimumSize = new Size(0, height);
                    dgvFiles.Height = height;
                }
            }
            finally { _fittingFileRows = false; }
        }

        private bool _fittingAssignmentRows;
        private void FitAssignmentRows()
        {
            if (_fittingAssignmentRows || _snapshot?.Assignments.Count is not > 0) return;
            _fittingAssignmentRows = true;
            try
            {
                int minimumRow = Math.Max(dgvAssignments.RowTemplate.Height, dgvAssignments.RowTemplate.MinimumHeight);
                int rowsHeight = dgvAssignments.Rows.Count > 0
                    ? dgvAssignments.Rows.Cast<DataGridViewRow>().Sum(row => row.Height)
                    : _snapshot.Assignments.Count * minimumRow;
                bool horizontal = dgvAssignments.Columns.Cast<DataGridViewColumn>().Where(c => c.Visible).Sum(c => c.Width) > dgvAssignments.ClientSize.Width;
                int height = dgvAssignments.ColumnHeadersHeight + rowsHeight + 6
                    + (horizontal ? SystemInformation.HorizontalScrollBarHeight : 0);
                dgvAssignments.MinimumSize = new Size(0, height);
                dgvAssignments.Height = height;
            }
            finally { _fittingAssignmentRows = false; }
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

        public void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";

            Text = isEn
                ? "Review Preparation & Invitations"
                : "Chọn và mời phản biện";

            // Header
            lblRound.Text = isEn ? $"Round {_snapshot?.Round ?? 1}" : $"Vòng {_snapshot?.Round ?? 1}";
            lblStage.Text = FormatStage(_snapshot?.Stage);
            btnReload.Text = isEn ? "Reload" : "Tải lại";

            // Tabs
            btnStep1.Text = isEn ? "1. Anonymous Manuscript" : "1. Bản ẩn danh";
            btnStep2.Text = isEn ? "2. Select reviewers" : "2. Chọn phản biện";

            // Step 1
            lblStep1Title.Text = isEn
                ? "Anonymous Manuscript"
                : "Bản thảo ẩn danh";
            btnOpenFile.Text = isEn ? "Open File" : "Mở file";
            btnDownloadFile.Text = isEn ? "Download" : "Tải xuống";
            colFileId.HeaderText = "ID";
            colFileName.HeaderText = isEn ? "File Name" : "Tên file";
            colFileType.HeaderText = isEn ? "File Type" : "Loại file";
            colFileRound.HeaderText = isEn ? "Round" : "Vòng";
            colFileSize.HeaderText = isEn ? "Size" : "Kích thước";

            lblUploadHeader.Text = isEn
                ? "Upload New Anonymous Manuscript (PDF / DOC / DOCX, max 30MB):"
                : "Tải lên bản ẩn danh mới (PDF / DOC / DOCX, tối đa 30MB):";
            btnBrowseFile.Text = isEn ? "Browse..." : "Chọn file...";

            lblChecklistHeader.Text = isEn
                ? "Confirm Anonymous Manuscript Verification Checklist:"
                : "Kiểm tra bản ẩn danh:";
            chkAuthorsRemoved.Text = isEn
                ? "Authors and affiliations removed"
                : "Đã bỏ tên và đơn vị của tác giả";
            chkMetadataRemoved.Text = isEn
                ? "Metadata, properties, and comments cleared"
                : "Đã kiểm tra thông tin tác giả trong thuộc tính file và chú thích";
            chkManuscriptChecked.Text = isEn
                ? "Manuscript text and content verified"
                : "Đã đối chiếu nội dung bản thảo";

            // Step 2
            lblStep2Title.UseMnemonic = false;
            lblStep2Title.Text = isEn
                ? $"Select reviewers (Round {_snapshot?.Round ?? 1})"
                : $"Chọn phản biện (Vòng {_snapshot?.Round ?? 1})";
            lblInviteSummary.Text = isEn
                ? "Workflow: Invite 2 primary reviewers · 2 standby reviewers (Target: 2 accepted)"
                : "Mời 2 chuyên gia, 2 người dự phòng; cần 2 người nhận lời.";
            lblInviteSummary.Tag=lblInviteSummary.Text;
            UpdateCandidateAvailabilityHint();

            txtSearchReviewer.PlaceholderText = isEn
                ? "Search reviewer by name, affiliation, or field..."
                : "Tìm theo tên, đơn vị, chuyên ngành...";

            lblReviewer1.Text = isEn ? "Invited 1:" : "Mời trước 1:";
            lblReviewer2.Text = isEn ? "Invited 2:" : "Mời trước 2:";
            lblReviewer3.Text = isEn ? "Standby 1:" : "Dự phòng 1:";
            lblReviewer4.Text = isEn ? "Standby 2:" : "Dự phòng 2:";

            lblResponseDue.Text = isEn ? "Response Due:" : "Hạn trả lời:";
            lblCompletionDue.Text = isEn ? "Review due:" : "Hạn nộp phiếu:";

            lblAssignmentsHeader.Text = isEn
                ? "Review Invitations Status:"
                : "Lời mời đã tạo:";

            if (_snapshot?.Assignments != null && _snapshot.Assignments.Count > 0)
            {
                lblAssignmentsNotice.Text = isEn
                    ? "Review invitations created."
                    : "Đã tạo lời mời phản biện.";
                lblInviteSummary.Visible = false;
            }
            else
            {
                lblInviteSummary.Visible = true;
            }

            colAssigneeName.HeaderText = isEn ? "Reviewer" : "Chuyên gia";
            colAssigneeRole.HeaderText = isEn ? "Role" : "Vai trò";
            colAssigneeStatus.HeaderText = isEn ? "Status" : "Trạng thái";
            colAssigneeResponseDue.HeaderText = isEn ? "Response Due" : "Hạn trả lời";
            colAssigneeCompletionDue.HeaderText = isEn ? "Review due" : "Hạn nộp phiếu";

            // Footer
            btnBack.Text = isEn ? "← Back" : "← Quay lại";
            btnNext.Text = isEn ? "Next →" : "Tiếp tục →";
            btnClose.Text = isEn ? "Close" : "Đóng";

            UpdatePrimaryButtonText();
            UpdateAnonymousStatusBadge();

            if (_snapshot != null)
            {
                lblMetaSummary.Text = isEn
                    ? $"Field: {_snapshot.Field}"
                    : $"Chuyên ngành: {_snapshot.Field}";

                // Refresh candidates in comboboxes with new language
                PopulateCandidateComboboxes(_snapshot.Candidates, preserveSelection: true);
            }
            SetBusy(_isBusy);
            pnlUploadRow.ColumnStyles[1].Width=Math.Max(140*DeviceDpi/96,btnBrowseFile.GetPreferredSize(Size.Empty).Width)+btnBrowseFile.Margin.Horizontal+8;
            dgvAssignments.Invalidate();
            FitReviewerLabels();
            FitReadablePreparation();
        }

        private void FitReviewerLabels()
        {
            int LabelWidth(params Label[] labels) => labels.Max(label =>
                TextRenderer.MeasureText(label.Text, label.Font).Width + label.Margin.Horizontal)
                + (int)Math.Round(12 * DeviceDpi / 96.0);
            tblReviewers.ColumnStyles[0].Width = LabelWidth(lblReviewer1, lblReviewer2);
            tblReviewers.ColumnStyles[2].Width = LabelWidth(lblReviewer3, lblReviewer4);
            tblDates.ColumnStyles[0].Width = LabelWidth(lblResponseDue);
            tblDates.ColumnStyles[2].Width = LabelWidth(lblCompletionDue);
        }

        private static string FormatStage(string? stage)
        {
            if (string.IsNullOrWhiteSpace(stage)) return "—";
            bool isEn = LanguageService.CurrentLanguage == "en";
            return stage switch
            {
                "Preparing" => isEn ? "Preparing invitations" : "Chuẩn bị lời mời",
                "InvitationsQueued" => isEn ? "Invitations queued" : "Đã tạo lời mời",
                "PendingReviewPreparation" => isEn ? "Pending Review Preparation" : "Chờ chuẩn bị phản biện",
                "InReview" => isEn ? "In Peer Review" : "Đang phản biện",
                "Invited" => isEn ? "Invitations Sent" : "Đã tạo lời mời",
                "ApprovedReview" => isEn ? "Approved for Review" : "Đã duyệt phản biện",
                _ => LanguageService.TranslateStatus(stage)
            };
        }

        private static string FormatRole(int? priority)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            return priority switch
            {
                1 => isEn ? "Primary 1" : "Phản biện 1",
                2 => isEn ? "Primary 2" : "Phản biện 2",
                3 => isEn ? "Reserve 1" : "Dự phòng 1",
                4 => isEn ? "Reserve 2" : "Dự phòng 2",
                null => "—",
                _ => isEn ? $"Priority {priority}" : $"Ưu tiên {priority}"
            };
        }

        private static string FormatAssignmentStatus(string? status)
        {
            if (string.IsNullOrWhiteSpace(status)) return "—";
            bool isEn = LanguageService.CurrentLanguage == "en";
            return status switch
            {
                "PendingResponse" => isEn ? "Pending Response" : "Chờ phản hồi",
                "Queued" => isEn ? "Queued (Standby)" : "Dự phòng",
                "Accepted" => isEn ? "Accepted" : "Đang đánh giá",
                "Declined" => isEn ? "Declined" : "Đã từ chối",
                "Expired" => isEn ? "Expired" : "Quá hạn phản hồi",
                "Completed" => isEn ? "Completed" : "Đã hoàn tất đánh giá",
                _ => LanguageService.TranslateStatus(status)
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
