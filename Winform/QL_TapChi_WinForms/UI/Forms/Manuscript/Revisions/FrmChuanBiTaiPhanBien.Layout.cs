using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiTaiPhanBien
{
    #region Layout & Styling Initialization

    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(880, 600);

        // Configure modern grids
        UITheme.ApplyModernGridStyle(dgvSourceFiles, enableContentSizing: false);
        dgvSourceFiles.RowTemplate.Height = 32;
        dgvSourceFiles.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvPackageFiles, enableContentSizing: false);
        dgvPackageFiles.RowTemplate.Height = 32;
        dgvPackageFiles.ColumnHeadersHeight = 34;

        IntakeGridColumnLayout.Configure(dgvSourceFiles, colSrcName.Name, 240, (colSrcKind.Name, 190), (colSrcSize.Name, 100));
        IntakeGridColumnLayout.Configure(dgvPackageFiles, colPkgName.Name, 240, (colPkgKind.Name, 190), (colPkgSize.Name, 100));
        dgvSourceFiles.Height = dgvPackageFiles.Height = EditorialDialogLayout.Px(this, 150);
        ConfigureAssignmentAction();

        HandleFormResize();
    }

    private void HandleFormResize()
    {
        // Left/right docked labels do not contribute a useful preferred height to an autosized panel.
        pnlInstructionsHeader.AutoSize = false;
        pnlInstructionsHeader.Height = Math.Max(lblInstructionsTitle.PreferredHeight, lblInstructionsTime.PreferredHeight)
            + EditorialDialogLayout.Px(this, 8);
        if (pnlHeader.Width > 280)
        {
            int width = pnlHeader.ClientSize.Width - pnlHeader.Padding.Horizontal;
            lblArticleTitle.MaximumSize = Size.Empty;

        }

        foreach (var label in new[] { lblRecoveryNotice, lblOutcomeMessage, lblErrorMessage, lblNoticeBannerText })
        {
            if (label.Parent != null)
            {
                int subtract = (label == lblRecoveryNotice && btnRetry.Visible) ? btnRetry.Width + 24 : 0;
                label.MaximumSize = new Size(Math.Max(100, label.Parent.ClientSize.Width - label.Parent.Padding.Horizontal - subtract), 0);
            }
        }

        foreach (var chk in new[] { chkAuthorsRemoved, chkMetadataRemoved, chkResponseAnonymized, chkContentMatched })
        {
            if (chk.Parent != null)
            {
                chk.MaximumSize = new Size(Math.Max(100, chk.Parent.ClientSize.Width - chk.Parent.Padding.Horizontal), 0);
            }
        }
        FitReadableRereviewPackage();
    }

    #endregion

    #region Grid Rendering Helpers

    private void RenderSourceFilesGrid()
    {
        _isBindingGrids = true;
        try
        {
            dgvSourceFiles.Rows.Clear();
            if (_snapshot?.Files == null) return;

            bool isEn = LanguageService.CurrentLanguage == "en";
            var sourceFiles = _snapshot.Files
                .Where(f => f.Kind is "SourceManuscript" or "SourceResponse")
                .ToList();

            int selectedRowIdx = -1;
            for (int i = 0; i < sourceFiles.Count; i++)
            {
                var file = sourceFiles[i];
                string kindText = GetKindDisplayName(file.Kind, isEn);
                string sizeText = FormatFileSize(file.Size);
                string fileName = Path.GetFileName(file.Name.Replace('\\', '/'));

                int rowIdx = dgvSourceFiles.Rows.Add(file.Key, fileName, kindText, sizeText);
                dgvSourceFiles.Rows[rowIdx].Tag = file;

                if (file.Key == _selectedFileKey)
                {
                    selectedRowIdx = rowIdx;
                }
            }

            if (selectedRowIdx >= 0)
            {
                dgvSourceFiles.Rows[selectedRowIdx].Selected = true;
                dgvSourceFiles.CurrentCell = dgvSourceFiles.Rows[selectedRowIdx].Cells["colSrcName"];
            }
            else
            {
                dgvSourceFiles.CurrentCell=null;dgvSourceFiles.ClearSelection();
            }
        }
        finally
        {
            _isBindingGrids = false;
        }
    }

    private void RenderPackageFilesGrid()
    {
        _isBindingGrids = true;
        try
        {
            dgvPackageFiles.Rows.Clear();
            bool isEn = LanguageService.CurrentLanguage == "en";

            if (_snapshot?.Package != null)
            {
                pnlPackageFilesCard.Visible = true;
                string atTime = _snapshot.Package.AtUtc==default?"—":_snapshot.Package.AtUtc.ToVietnamTime().ToString("dd/MM/yyyy HH:mm");
                string editor = !string.IsNullOrWhiteSpace(_snapshot.Package.EditorName)
                    ? _snapshot.Package.EditorName
                    : $"#{_snapshot.Package.EditorId}";

                lblPackageFilesMeta.Text = isEn
                    ? $"Saved by: {editor} · Saved at: {atTime}"
                    : $"Người lưu: {editor} · Thời gian: {atTime}";

                var packageFiles = _snapshot.Files
                    .Where(f => f.Kind is "RereviewManuscript" or "RereviewResponse")
                    .ToList();

                int selectedRowIdx = -1;
                for (int i = 0; i < packageFiles.Count; i++)
                {
                    var file = packageFiles[i];
                    string kindText = GetKindDisplayName(file.Kind, isEn);
                    string sizeText = FormatFileSize(file.Size);
                    string fileName = Path.GetFileName(file.Name.Replace('\\', '/'));

                    int rowIdx = dgvPackageFiles.Rows.Add(file.Key, fileName, kindText, sizeText);
                    dgvPackageFiles.Rows[rowIdx].Tag = file;

                    if (file.Key == _selectedFileKey)
                    {
                        selectedRowIdx = rowIdx;
                    }
                }

                if (selectedRowIdx >= 0)
                {
                    dgvPackageFiles.Rows[selectedRowIdx].Selected = true;
                    dgvPackageFiles.CurrentCell = dgvPackageFiles.Rows[selectedRowIdx].Cells["colPkgName"];
                }
                else
                {
                    dgvPackageFiles.CurrentCell=null;dgvPackageFiles.ClearSelection();
                }
            }
            else
            {
                pnlPackageFilesCard.Visible = false;
                dgvPackageFiles.CurrentCell=null;dgvPackageFiles.ClearSelection();
            }
        }
        finally
        {
            _isBindingGrids = false;
        }
    }

    private static string GetKindDisplayName(string kind, bool isEn)
    {
        return (kind, isEn) switch
        {
            ("SourceManuscript", true) => "Clean Manuscript (Author)",
            ("SourceManuscript", false) => "Bản đã sửa (tác giả)",
            ("SourceResponse", true) => "Original Author Response",
            ("SourceResponse", false) => "Bản giải trình gốc",
            ("RereviewManuscript", true) => "Anonymous Manuscript (Saved)",
            ("RereviewManuscript", false) => "Bản sửa ẩn danh đã lưu",
            ("RereviewResponse", true) => "Anonymous Author Response PDF (Saved)",
            ("RereviewResponse", false) => "Bản giải trình dạng PDF ẩn danh đã lưu",
            _ => kind
        };
    }

    private static string FormatFileSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:F1} KB";
        return $"{bytes / (1024.0 * 1024.0):F2} MB";
    }

    #endregion

    #region Stage Badge & Notices

    private void UpdateStageBadge()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_snapshot == null)
        {
            lblStageBadge.Text = isEn ? "Not loaded" : "Chưa tải";
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            pnlNoticeBanner.Visible = false;
            return;
        }

        if (_snapshot.PackageCurrent && _snapshot.Stage == "Ready")
        {
            lblStageBadge.Text = isEn ? "Files ready" : "Đã chuẩn bị file";
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

            pnlNoticeBanner.BackColor = Color.FromArgb(240, 249, 255);
            lblNoticeBannerText.ForeColor = Color.FromArgb(3, 105, 161);
            lblNoticeBannerText.Text = isEn
                ? "No review invitations have been sent yet."
                : "Chưa gửi lời mời phản biện.";
            pnlNoticeBanner.Visible = true;
        }
        else if (_snapshot.Stage != "Blocked"&&(_snapshot.Stage == "Stale" || (!_snapshot.PackageCurrent && _snapshot.Package != null)))
        {
            lblStageBadge.Text = isEn ? "Files need updating" : "Cần cập nhật file";
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

            pnlNoticeBanner.BackColor = System.Drawing.Color.White;
            lblNoticeBannerText.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            string reason = !string.IsNullOrWhiteSpace(_snapshot.Access.BlockReason)
                ? _snapshot.Access.BlockReason
                : (isEn ? "The source has changed. Prepare the files again before continuing." : "Thông tin đã thay đổi. Chuẩn bị lại file trước khi tiếp tục.");
            lblNoticeBannerText.Text = reason;
            pnlNoticeBanner.Visible = true;
        }
        else if (_snapshot.Stage == "Blocked")
        {
            lblStageBadge.Text = isEn ? "Cannot continue" : "Chưa thể tiếp tục";
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

            if (!string.IsNullOrWhiteSpace(_snapshot.Access.BlockReason))
            {
                pnlNoticeBanner.BackColor = Color.FromArgb(254, 242, 242);
                lblNoticeBannerText.ForeColor = Color.FromArgb(185, 28, 28);
                lblNoticeBannerText.Text = _snapshot.Access.BlockReason;
                pnlNoticeBanner.Visible = true;
            }
            else
            {
                pnlNoticeBanner.Visible = false;
            }
        }
        else // Preparing
        {
            lblStageBadge.Text = isEn ? "Preparing files" : "Đang chuẩn bị";
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
            pnlNoticeBanner.Visible = false;
        }
    }

    #endregion

    #region File Pickers

    private void SetLocalFile(bool response, string path)
    {
        if(_isBusy||_recovery!=RereviewPackageRecovery.None||!RereviewPackageService.GetPermissions(_snapshot).CanUpload)return;
        try
        {
            string ext=Path.GetExtension(path).ToLowerInvariant();var file=new FileInfo(path);
            if((response?ext!=".pdf":!new[]{".pdf",".doc",".docx"}.Contains(ext))||!file.Exists||file.Length is <1 or >30L*1024*1024)
            {SetError(LanguageService.CurrentLanguage=="en"?"Choose a nonempty file up to 30 MB. Manuscript: PDF/DOC/DOCX; response: PDF.":"Chọn file lớn hơn 0 và không quá 30 MB. Bản sửa: PDF/DOC/DOCX; giải trình: PDF.");return;}
        }
        catch(Exception ex)when(ex is IOException or UnauthorizedAccessException or ArgumentException or NotSupportedException){SetError(LanguageService.CurrentLanguage=="en"?"Cannot read the selected file.":"Không đọc được file đã chọn.");return;}
        if (response) { _responsePath = path; txtResponsePath.Text = Path.GetFileName(path); }
        else { _manuscriptPath = path; txtManuscriptPath.Text = Path.GetFileName(path); }
        chkAuthorsRemoved.Checked=chkMetadataRemoved.Checked=chkResponseAnonymized.Checked=chkContentMatched.Checked=false;SetError(null);
        UpdateControlPermissions();
    }

    private void BrowseManuscriptFile()
    {
        if (_isBusy || _recovery != RereviewPackageRecovery.None||!RereviewPackageService.GetPermissions(_snapshot).CanUpload) return;
        var expected=_snapshot;
        bool isEn = LanguageService.CurrentLanguage == "en";

        using var dlg = new OpenFileDialog
        {
            Title = isEn ? "Select Anonymous Revised Manuscript" : "Chọn bản sửa ẩn danh",
            Filter = isEn
                ? "Manuscript Files (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|All Files (*.*)|*.*"
                : "File văn bản (*.pdf;*.doc;*.docx)|*.pdf;*.doc;*.docx|Tất cả file (*.*)|*.*",
            Multiselect = false
        };

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK&&ReferenceEquals(expected,_snapshot)&&expected!=null&&RereviewPackageService.IsCurrent(expected)&&RereviewPackageService.GetPermissions(expected).CanUpload)
        {
            SetLocalFile(false, dlg.FileName);
        }
    }

    private void BrowseResponseFile()
    {
        if (_isBusy || _recovery != RereviewPackageRecovery.None||!RereviewPackageService.GetPermissions(_snapshot).CanUpload) return;
        var expected=_snapshot;
        bool isEn = LanguageService.CurrentLanguage == "en";

        using var dlg = new OpenFileDialog
        {
            Title = isEn ? "Select Anonymous Author Response PDF" : "Chọn bản giải trình ẩn danh",
            Filter = isEn
                ? "PDF Files (*.pdf)|*.pdf|All Files (*.*)|*.*"
                : "File PDF (*.pdf)|*.pdf|Tất cả file (*.*)|*.*",
            Multiselect = false
        };

        if (dlg.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK&&ReferenceEquals(expected,_snapshot)&&expected!=null&&RereviewPackageService.IsCurrent(expected)&&RereviewPackageService.GetPermissions(expected).CanUpload)
        {
            SetLocalFile(true, dlg.FileName);
        }
    }

    #endregion

    #region Localization

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn
            ? "Re-review Preparation · JST HUIT"
            : "Chuẩn bị tái phản biện · Tạp chí Khoa học và Công nghệ HUIT";

        btnReload.Text = isEn ? "Reload" : "Tải lại";
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        lblInstructionsTitle.Text = isEn ? "Editor-in-Chief Instructions:" : "Yêu cầu của Tổng biên tập:";
        lblSourceFilesTitle.Text = isEn ? "Reference files" : "File đối chiếu";
        lblSourceFilesSubtitle.Text = isEn ? "Clean revised manuscript and original author response" : "Bản đã sửa và bản giải trình gốc từ tác giả";

        colSrcName.HeaderText = isEn ? "File Name" : "Tên file";
        colSrcKind.HeaderText = isEn ? "Kind" : "Phân loại";
        colSrcSize.HeaderText = isEn ? "Size" : "Dung lượng";

        colPkgName.HeaderText = isEn ? "File Name" : "Tên file";
        colPkgKind.HeaderText = isEn ? "Kind" : "Phân loại";
        colPkgSize.HeaderText = isEn ? "Size" : "Dung lượng";

        btnOpenSourceFile.Text = isEn ? "Open Source File" : "Mở file nguồn";
        btnDownloadSourceFile.Text = isEn ? "Download Source File" : "Tải file nguồn";

        lblPackageFilesTitle.Text = isEn ? "Saved Anonymous Files for Re-review" : "Bộ file đã lưu";
        btnOpenPackageFile.Text = isEn ? "Open file" : "Mở file";
        btnDownloadPackageFile.Text = isEn ? "Download" : "Tải về";
        btnRepreparePackage.Text = isEn ? "Prepare files again" : "Chuẩn bị lại bộ file";

        lblPrepareTitle.Text = isEn ? "Anonymous Files for Reviewers" : "Bộ file gửi phản biện";
        lblPrepareSubtitle.Text = isEn
            ? ""
            : "";

        lblManuscriptLabel.Text = isEn ? "Anonymous Manuscript (PDF/DOC/DOCX):" : "Bản sửa ẩn danh (PDF/DOC/DOCX):";
        lblResponseLabel.Text = isEn ? "Anonymous Author Response (PDF):" : "Bản giải trình ẩn danh (PDF):";

        btnBrowseManuscript.Text = isEn ? "Browse..." : "Chọn file...";
        btnBrowseResponse.Text = isEn ? "Browse..." : "Chọn file...";
        txtManuscriptPath.PlaceholderText=txtResponsePath.PlaceholderText=isEn?"No file selected":"Chưa chọn file";

        lblChecklistTitle.Text = isEn ? "Check before saving:" : "Kiểm tra trước khi lưu:";
        chkAuthorsRemoved.Text = isEn
            ? "Removed author names, affiliations, and identifying information from revised manuscript."
            : "Đã bỏ tên, đơn vị và thông tin nhận diện trong bản sửa.";
        chkMetadataRemoved.Text = isEn
            ? "Scanned document properties, comments, and tracked changes for author identity."
            : "Đã xóa thông tin nhận diện tác giả trong thuộc tính file, chú thích và dấu sửa.";
        chkResponseAnonymized.Text = isEn
            ? "author response PDF has author names, signatures, emails, and identifying info removed."
            : "Bản giải trình dạng PDF đã bỏ tên, chữ ký, email và thông tin nhận diện.";
        chkContentMatched.Text = isEn
            ? "Content in both files matches author source submission and Editor-in-Chief instructions."
            : "Nội dung hai file khớp bản nguồn và yêu cầu Tổng biên tập.";

        btnSavePackage.Text = isEn ? "Save Anonymous Files" : "Lưu";

        lblFooterHint.Text = isEn
            ? "Select both files and check all 4 confirmations to save package."
            : "Chọn 2 file và xác nhận đủ 4 mục để lưu.";

        if (_snapshot != null)
        {
            lblArticleStatus.Text = LanguageService.TranslateStatus(_snapshot.ArticleStatus);
            lblRoundTransition.Text = RereviewRoundCaption(_snapshot);

            bool isEic = _snapshot.WorkRole == "EIC";
            lblRoleNotice.Text = isEic
                ? (isEn ? "Editor-in-Chief (Read-only)" : "Tổng biên tập: Chỉ đọc hồ sơ")
                : (isEn ? "Editor" : "Biên tập viên");

            UpdateStageBadge();
            RenderSourceFilesGrid();
            RenderPackageFilesGrid();
        }
        else
        {
            lblArticleCode.Text = "—";
            lblArticleStatus.Text = "—";
            lblRoundTransition.Text = "—";
            lblRoleNotice.Text = string.Empty;
            lblArticleTitle.Text = isEn ? "No article loaded." : "Chưa tải bản thảo.";
        }

        UpdateControlPermissions();
    }

    #endregion
}
