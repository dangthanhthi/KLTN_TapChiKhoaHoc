using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcSaoLuuPhucHoi : UserControl
    {
        public UcSaoLuuPhucHoi()
        {
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            SetupCustomStyles();
            SetupCustomEvents();

            if (!DesignMode)
            {
                txtBackupFolder.Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "DatabaseBackups");
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
                PrintPolicyLog();
                UpdateContentLayout();
            }
        }

        private void PrintPolicyLog()
        {
            if (txtLog == null) return;
            txtLog.Clear();
            if (LanguageService.CurrentLanguage == "en")
            {
                Log("BACKUP AND RESTORE:");
                Log("• Backup: exports all database tables as one .zip file (articles, reviews, accounts, history).");
                Log("• Full restore (Rollback): reverts database to backup state (removes post-backup records, reverts edits, restores deleted data).");
                Log("• Scope notice: uploaded article files (PDF/Word) on the server disk are preserved and not deleted or changed.");
            }
            else
            {
                Log("SAO LƯU VÀ KHÔI PHỤC DỮ LIỆU:");
                Log("• Sao lưu: tải toàn bộ các bảng dữ liệu (bài báo, phản biện, tài khoản, lịch sử) về một file .zip.");
                Log("• Khôi phục toàn bộ về bản sao lưu: đưa CSDL về mốc sao lưu (xóa dòng mới tạo, hoàn tác chỉnh sửa, thêm dòng bị xóa).");
                Log("• Lưu ý phạm vi: File đính kèm bài báo trên máy chủ được giữ nguyên. Bản sao lưu dữ liệu không chứa các file này.");
            }
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            UpdateContentLayout();
        }

        private void UpdateContentLayout()
        {
            if (pnlContent == null || pnlContent.IsDisposed) return;

            int leftMargin = txtLog != null ? (txtLog.Left - pnlContent.AutoScrollPosition.X) : 27;
            leftMargin = Math.Max(20, leftMargin);
            int layoutWidth = Math.Max(720, pnlContent.ClientSize.Width - (leftMargin * 2));

            if (flpBackupRow != null) flpBackupRow.Width = layoutWidth;
            if (flpRestoreRow != null) flpRestoreRow.Width = layoutWidth;
            if (flpFullRestoreRow != null) flpFullRestoreRow.Width = layoutWidth;

            if (lblFolderDesc != null) lblFolderDesc.Width = layoutWidth;
            if (lblRestoreDesc != null) lblRestoreDesc.Width = layoutWidth;
            if (lblFullRestoreDesc != null) lblFullRestoreDesc.Width = layoutWidth;
            if (lblFullRestoreWarn != null) lblFullRestoreWarn.Width = layoutWidth;

            if (txtLog != null)
            {
                txtLog.Width = layoutWidth;
                int unScrolledTop = txtLog.Top - pnlContent.AutoScrollPosition.Y;
                int availableHeight = pnlContent.ClientSize.Height - unScrolledTop - 32;
                txtLog.Height = Math.Max(100, availableHeight);
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            base.OnHandleDestroyed(e);
        }

        private void SetupCustomStyles()
        {
            if (btnBrowseFolder != null) UITheme.ApplySecondaryButton(btnBrowseFolder);
            if (btnBackup != null)
            {
                UITheme.ApplyPrimaryButton(btnBackup);
            }
            if (btnBrowseFile != null) UITheme.ApplySecondaryButton(btnBrowseFile);
            if (btnRestore != null)
            {
                btnRestore.Visible = false;
            }
            if (lblRestoreSection != null) lblRestoreSection.Visible = false;
            if (lblRestoreDesc != null) lblRestoreDesc.Visible = false;
            DoubleBuffered = true;
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            if (pnlContent != null)
            {
                typeof(Panel).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)
                    ?.SetValue(pnlContent, true);
            }
            if (btnFullRestore != null)
            {
                btnFullRestore.AutoSize = true;
                btnFullRestore.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                btnFullRestore.MinimumSize = new Size(260, 45);
                btnFullRestore.NormalColor = Color.FromArgb(220, 38, 38);
                btnFullRestore.HoverColor = Color.FromArgb(185, 28, 28);
                btnFullRestore.PressedColor = Color.FromArgb(153, 27, 27);
                btnFullRestore.BorderColor = Color.Transparent;
                btnFullRestore.ForeColor = Color.White;
                btnFullRestore.Font = UITheme.FontBodyBold;
                btnFullRestore.UseConfiguredColors = true;
            }
        }

        private void SetupCustomEvents()
        {
            btnNativeBak.Click += (_, _) =>
            {
                using var dialog = new FrmNativeBak();
                dialog.ShowDialog(FindForm());
                if(dialog.RestoreCompleted) { AuthService.Logout(); FindForm()?.Close(); }
            };
            if (pnlToolbar != null)
            {
                pnlToolbar.Paint += (s, e) =>
                {
                    using var p = new Pen(UITheme.BorderColor);
                    e.Graphics.DrawRectangle(p, 0, 0, pnlToolbar.Width - 1, pnlToolbar.Height - 1);
                };
            }

            if (pnlContent != null)
            {
                pnlContent.Resize += (s, e) => UpdateContentLayout();
            }

            if (btnBrowseFolder != null)
            {
                btnBrowseFolder.Click += (s, e) =>
                {
                    using var fbd = new FolderBrowserDialog();
                    if (fbd.ShowDialog(FindForm()) == DialogResult.OK && txtBackupFolder != null)
                    {
                        txtBackupFolder.Text = fbd.SelectedPath;
                    }
                };
            }

            if (btnBackup != null)
            {
                btnBackup.Click += BtnBackup_Click;
            }

            if (btnBrowseFile != null)
            {
                btnBrowseFile.Click += (s, e) =>
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    using var ofd = new OpenFileDialog
                    {
                        Filter = isEn ? "Backup Files (*.zip)|*.zip" : "File sao lưu (*.zip)|*.zip"
                    };
                    if (ofd.ShowDialog(FindForm()) == DialogResult.OK && txtRestoreFile != null)
                    {
                        txtRestoreFile.Text = ofd.FileName;
                    }
                };
            }

            if (btnFullRestore != null)
            {
                btnFullRestore.Click += BtnFullRestore_Click;
            }
        }

        private void ApplyLanguage()
        {
            if (DesignMode) return;
            bool isEn = LanguageService.CurrentLanguage == "en";

            if (lblTitle != null) lblTitle.Text = LanguageService.Get("Backup_Title");
            btnNativeBak.Text = isEn ? "Manage server BAK backups" : "Quản lý bản BAK trên máy chủ";
            if (lblBackupSection != null) lblBackupSection.Text = isEn ? "1. ZIP data backup" : "1. Sao lưu dữ liệu bằng ZIP";
            if (lblFolderDesc != null) lblFolderDesc.Text = isEn ? "Download all current data into a single backup file." : "Tải toàn bộ dữ liệu hiện tại về một file sao lưu.";
            if (lblFolder != null) lblFolder.Text = isEn ? "Folder for the backup file:" : "Thư mục lưu file sao lưu:";
            if (btnBrowseFolder != null) btnBrowseFolder.Text = isEn ? "Select folder..." : "Chọn thư mục...";

            if (lblFullRestoreSection != null) lblFullRestoreSection.Text = isEn ? "2. Restore all data from ZIP" : "2. Khôi phục toàn bộ dữ liệu từ ZIP";
            if (lblFullRestoreDesc != null) lblFullRestoreDesc.Text = isEn ? "Rolls back the entire database to the backup state (removes new data, reverts edits, restores deleted rows)." : "Đưa toàn bộ cơ sở dữ liệu về trạng thái tại thời điểm sao lưu (xóa dòng mới tạo, hoàn tác thay đổi, thêm dòng bị xóa).";
            if (lblFullRestoreWarn != null) lblFullRestoreWarn.Text = isEn ? "Scope notice: Uploaded article files (PDF/Word) on the server disk are preserved and not deleted or changed." : "Lưu ý phạm vi: File đính kèm bài báo trên máy chủ được giữ nguyên. Bản sao lưu dữ liệu không chứa các file này.";
            if (lblFile != null) lblFile.Text = isEn ? "Backup file to restore (.zip):" : "File sao lưu cần khôi phục (.zip):";
            if (txtRestoreFile != null) NetCompatibility.SetPlaceholder(txtRestoreFile, isEn ? "Choose the .zip backup file..." : "Chọn file sao lưu .zip cần khôi phục...");
            if (btnBrowseFile != null) btnBrowseFile.Text = isEn ? "Select file..." : "Chọn file...";

            if (btnBackup != null) btnBackup.Text = isEn ? "Back up data" : "Sao lưu dữ liệu";
            if (btnFullRestore != null) btnFullRestore.Text = LanguageService.Get("Backup_BtnFullRestore");

            if (lblLog != null) lblLog.Text = LanguageService.Get("Backup_LogLabel");

            PrintPolicyLog();
        }

        private void Log(string msg)
        {
            if (txtLog != null)
            {
                txtLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {msg}\r\n");
            }
        }

        private void SetBusy(bool busy)
        {
            foreach (var button in new Control?[] { btnBackup, btnFullRestore, btnBrowseFolder, btnBrowseFile })
                if (button != null) button.Enabled = !busy;
            UseWaitCursor = busy;
        }

        private static string NoticeTitle => LanguageService.CurrentLanguage == "en" ? "Backup and restore" : "Sao lưu và khôi phục dữ liệu";

        private async void BtnBackup_Click(object? sender, EventArgs e)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            SetBusy(true);
            try
            {
                Log(isEn ? "Creating the backup..." : "Đang tạo bản sao lưu...");
                var (ok, msg) = await BackupRestoreService.BackupDatabaseAsync(txtBackupFolder.Text.Trim());
                if (IsDisposed) return;
                Log(msg.Replace("\r\n", " "));
                MessageBox.Show(this, msg, NoticeTitle, MessageBoxButtons.OK, ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally { if (!IsDisposed) SetBusy(false); }
        }

        private async void BtnRestore_Click(object? sender, EventArgs e)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            string file = txtRestoreFile?.Text.Trim() ?? "";
            SetBusy(true);
            try
            {
                Log(isEn ? "Checking the backup file..." : "Đang kiểm tra file sao lưu...");
                var preview = await BackupRestoreService.PreviewRestoreAsync(file);
                if (IsDisposed) return;
                if (!preview.Success)
                {
                    Log(preview.Message);
                    MessageBox.Show(this, preview.Message, NoticeTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                LogOutcome(preview, isEn);
                if (preview.Missing == 0)
                {
                    string none = isEn ? "The system already contains all the data in this backup. Nothing to restore."
                        : "Hệ thống đã có đầy đủ dữ liệu trong bản sao lưu này. Không có gì cần khôi phục.";
                    Log(none);
                    MessageBox.Show(this, none, NoticeTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                int tables = preview.Tables.Count(t => t.Missing > 0);
                string created = preview.CreatedUtc?.ToLocalTime().ToString("dd/MM/yyyy HH:mm") ?? "?";
                string question = isEn
                    ? $"This backup was created on {created}.\r\n\r\n{preview.Missing} missing rows in {tables} tables will be added. Existing data is not overwritten or deleted.\r\n\r\nContinue restoring?"
                    : $"Bản sao lưu được tạo lúc {created}.\r\n\r\nSẽ bổ sung {preview.Missing} dòng còn thiếu vào {tables} bảng. Dữ liệu đang có không bị ghi đè hoặc xóa.\r\n\r\nTiếp tục khôi phục?";
                if (MessageBox.Show(this, question, NoticeTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                {
                    Log(isEn ? "Restore cancelled. Nothing was changed." : "Đã hủy khôi phục. Không có gì bị thay đổi.");
                    return;
                }

                Log(isEn ? "Restoring data..." : "Đang khôi phục dữ liệu...");
                var applied = await BackupRestoreService.ApplyRestoreAsync(file);
                if (IsDisposed) return;
                string result = applied.Success
                    ? (isEn ? $"Restore completed: {applied.Missing} rows were added." : $"Khôi phục hoàn tất: đã bổ sung {applied.Missing} dòng.")
                    : (isEn ? "Restore failed, nothing was changed: " : "Khôi phục không thành công, dữ liệu không bị thay đổi: ") + applied.Message;
                Log(result);
                MessageBox.Show(this, result, NoticeTitle, MessageBoxButtons.OK, applied.Success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
            }
            finally { if (!IsDisposed) SetBusy(false); }
        }

        private async void BtnFullRestore_Click(object? sender, EventArgs e)
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            string file = txtRestoreFile?.Text.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(file) || !File.Exists(file))
            {
                using var ofd = new OpenFileDialog
                {
                    Filter = isEn ? "Backup Files (*.zip)|*.zip" : "File sao lưu (*.zip)|*.zip",
                    Title = isEn ? "Select backup file to restore" : "Chọn file sao lưu cần khôi phục toàn bộ"
                };
                if (ofd.ShowDialog(FindForm()) != DialogResult.OK) return;
                file = ofd.FileName;
                if (txtRestoreFile != null) txtRestoreFile.Text = file;
            }

            SetBusy(true);
            try
            {
                Log(isEn ? "Phase 1: Previewing full restore impact..." : "Bước 1: Đang phân tích tác động khôi phục toàn bộ...");
                var preview = await BackupRestoreService.PreviewFullRestoreAsync(file);
                if (IsDisposed) return;
                if (!preview.Success)
                {
                    Log(preview.Message);
                    MessageBox.Show(this, preview.Message, NoticeTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Log(isEn ? $"Analysis complete: +{preview.TotalInserted} inserts, ~{preview.TotalUpdated} updates, -{preview.TotalDeleted} deletes."
                         : $"Phân tích xong: Thêm mới {preview.TotalInserted}, Cập nhật {preview.TotalUpdated}, Xóa bỏ {preview.TotalDeleted} dòng.");

                // Bước xác nhận 1: Modal Xem trước & Đánh giá tác động
                using (var previewDialog = new FrmXemTruocKhoiPhucDialog(preview))
                {
                    if (previewDialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        Log(isEn ? "Full restore cancelled at Step 1 (Preview). No data was changed."
                                 : "Đã hủy khôi phục toàn bộ tại Bước 1 (Xem trước). Dữ liệu không bị thay đổi.");
                        return;
                    }
                }

                // Bước xác nhận 2: Modal Cảnh báo & Thử thách nhập liệu explicit
                using (var confirmDialog = new FrmXacNhanKhoiPhucDialog())
                {
                    if (confirmDialog.ShowDialog(FindForm()) != DialogResult.OK)
                    {
                        Log(isEn ? "Full restore cancelled at Step 2 (Final confirmation). No data was changed."
                                 : "Đã hủy khôi phục toàn bộ tại Bước 2 (Xác nhận cuối). Dữ liệu không bị thay đổi.");
                        return;
                    }
                }

                // Thực hiện khôi phục toàn bộ
                Log(isEn ? "Phase 2: Applying full restore to database..." : "Đang thực hiện KHÔI PHỤC TOÀN BỘ dữ liệu...");
                Log(isEn ? "• Creating automatic pre-restore safety snapshot..." : "• Đang sao lưu dữ liệu hiện tại trước khi khôi phục...");

                var applied = await BackupRestoreService.ApplyFullRestoreAsync(file);
                if (IsDisposed) return;

                if (!applied.Success)
                {
                    string err = isEn
                        ? $"The server did not confirm that the full restore completed. Check the current data before retrying:\r\n{applied.Message}"
                        : $"Chưa nhận được xác nhận khôi phục toàn bộ thành công. Vui lòng kiểm tra dữ liệu hiện tại trước khi thử lại:\r\n{applied.Message}";
                    Log(err);
                    MessageBox.Show(this, err, NoticeTitle, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Log(isEn ? "FULL RESTORE COMPLETED SUCCESSFULLY:" : "KHÔI PHỤC TOÀN BỘ THÀNH CÔNG:");
                Log(isEn ? $"• Inserted: {applied.TotalInserted} rows" : $"• Đã thêm mới: {applied.TotalInserted} dòng");
                Log(isEn ? $"• Updated: {applied.TotalUpdated} rows" : $"• Đã cập nhật: {applied.TotalUpdated} dòng");
                Log(isEn ? $"• Deleted: {applied.TotalDeleted} rows" : $"• Đã xóa bỏ: {applied.TotalDeleted} dòng");

                if (!string.IsNullOrWhiteSpace(applied.PreRestoreBackupPath))
                {
                    Log(isEn ? $"• Automatic snapshot saved to: {applied.PreRestoreBackupPath}"
                             : $"• Bản sao lưu trước khi khôi phục được lưu tại: {applied.PreRestoreBackupPath}");
                }
                foreach (var w in applied.Warnings) Log("! " + w);

                string successMsg = isEn
                    ? $"Full database restore completed successfully!\r\n\r\n• Added: {applied.TotalInserted} rows\r\n• Reverted/Updated: {applied.TotalUpdated} rows\r\n• Removed excess: {applied.TotalDeleted} rows\r\n\r\nAutomatic safety snapshot created before restore.\r\nUploaded article files on server disk were preserved."
                    : $"Khôi phục toàn bộ về bản sao lưu thành công!\r\n\r\n• Đã thêm mới: {applied.TotalInserted} dòng\r\n• Đã cập nhật: {applied.TotalUpdated} dòng\r\n• Đã xóa bỏ: {applied.TotalDeleted} dòng\r\n\r\nĐã sao lưu dữ liệu hiện tại trước khi khôi phục.\r\nFile đính kèm bài báo trên máy chủ được giữ nguyên.";

                MessageBox.Show(this, successMsg, NoticeTitle, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            finally { if (!IsDisposed) SetBusy(false); }
        }

        private void LogOutcome(RestoreOutcome outcome, bool isEn)
        {
            foreach (var t in outcome.Tables.Where(t => t.Missing > 0))
                Log(isEn ? $"• {t.Table}: {t.Missing} missing of {t.InFile} rows" : $"• {t.Table}: thiếu {t.Missing}/{t.InFile} dòng");
            foreach (var warning in outcome.Warnings) Log("! " + warning);
        }
    }
}
