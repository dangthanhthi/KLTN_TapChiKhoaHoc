using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmSoTapChiDialog : Form
    {
        private SoTapChi _issue;
        private string? _selectedCoverPath;
        private string? _temporaryCroppedCoverPath;
        private bool _loadFailed = false;

        public FrmSoTapChiDialog() : this(null)
        {
        }

        public FrmSoTapChiDialog(SoTapChi? issue = null)
        {
            _issue = new SoTapChi { MaSoTapChi=issue?.MaSoTapChi??0, Tap=1, Nam=TimeZoneHelper.VietnamToday.Year };
            _loadFailed = true;
            InitializeComponent();
            Disposed += (_, _) => DeleteTemporaryCroppedCover();
            SetupCustomStyles();
            ConfigureMetadataLayout();
            if (!DesignMode && System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && !global::QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
                InitializeMetadataLifecycle();
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (!RecreatingHandle && Disposing) LanguageService.OnLanguageChanged -= ApplyLanguage;
            base.OnHandleDestroyed(e);
        }

        private void SetupCustomStyles()
        {
            if (_issue != null && _issue.MaSoTapChi > 0)
            {
                Text = "Chỉnh sửa thông tin số tạp chí";
                lblTitle.Text = "CHỈNH SỬA SỐ TẠP CHÍ";
            }

            chkCoPhatHanh.CheckedChanged += (s, e) =>
            {
                var p = SoTapChiService.GetPermissions(_issue);
                bool canModify = (_issue == null || _issue.MaSoTapChi <= 0) ? p.CanCreate : p.CanEdit;
                dtpPhatHanh.Enabled = CanEditMetadata && canModify && chkCoPhatHanh.Checked;
            };
            btnChonBia.Click += BtnChonBia_Click;
            btnXoaBia.Click += BtnXoaBia_Click;
            btnSave.Click += BtnSave_Click;
            btnCancel.Click += (s, e) => Close();

            pnlFooter.Paint += (s, e) =>
            {
                using var pen = new Pen(Color.FromArgb(226, 232, 240), 1);
                e.Graphics.DrawLine(pen, 0, 0, pnlFooter.Width, 0);
            };

            picBiaPreview.Paint += (s, e) =>
            {
                if (picBiaPreview.Image == null)
                {
                    string emptyText = LanguageService.CurrentLanguage == "en" ? "No cover image" : "Chưa có ảnh bìa";
                    using var font = new Font("Segoe UI", 11F, FontStyle.Regular);
                    using var brush = new SolidBrush(Color.FromArgb(148, 163, 184));
                    using var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    e.Graphics.DrawString(emptyText, font, brush, picBiaPreview.ClientRectangle, sf);
                }
            };
        }

        private void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            var perm = SoTapChiService.GetPermissions(_issue);
            bool isNew = (_issue == null || _issue.MaSoTapChi <= 0);

            if (!isNew)
            {
                if (_issue!.TrangThai == "Đã xuất bản")
                {
                    Text = isEn ? "View Published Issue" : "Xem số tạp chí đã xuất bản";
                    lblTitle.Text = isEn ? "VIEW PUBLISHED JOURNAL ISSUE" : "XEM SỐ TẠP CHÍ ĐÃ XUẤT BẢN";
                }
                else if (!perm.CanEdit)
                {
                    Text = isEn ? "View Journal Issue" : "Xem thông tin số báo";
                    lblTitle.Text = isEn ? "VIEW JOURNAL ISSUE" : "XEM THÔNG TIN SỐ BÁO";
                }
                else
                {
                    Text = isEn ? "Edit Journal Issue" : "Chỉnh sửa thông tin số tạp chí";
                    lblTitle.Text = isEn ? "EDIT JOURNAL ISSUE" : "CHỈNH SỬA SỐ TẠP CHÍ";
                }
            }
            else
            {
                Text = isEn ? "Prepare New Issue" : "Chuẩn bị số báo mới";
                lblTitle.Text = isEn ? "PREPARE NEW JOURNAL ISSUE" : "CHUẨN BỊ SỐ BÁO MỚI";
            }

            lblTen.Text = isEn ? "Issue Title *:" : "Tên số tạp chí *:";
            lblTap.Text = isEn ? "Volume *:" : "Tập *:";
            lblSo.Text = isEn ? "Issue number:" : "Số tạp chí:";
            lblNam.Text = isEn ? "Year *:" : "Năm xuất bản *:";
            lblTrangThai.Text = isEn ? "Status:" : "Trạng thái:";
            lblBia.Text = isEn ? "Cover Image *:" : "Ảnh bìa số tạp chí *:";
            chkCoPhatHanh.Text = isEn ? "Planned publication date" : "Có ngày dự kiến phát hành";
            btnChonBia.Text = isEn ? "Choose Image..." : "Chọn ảnh bìa...";
            btnXoaBia.Text = isEn ? "Remove" : "Gỡ bỏ";
            btnSave.Text = isNew ? (isEn ? "Create issue and prepare contents" : "Tạo số và chuẩn bị nội dung") : (isEn ? "Save Issue" : "Lưu số tạp chí");
            btnCancel.Text = isEn ? "Close" : "Đóng";
            lblTitle.Text = Text;
            cboTrangThai.Items.Clear();cboTrangThai.Items.Add(LanguageService.TranslateStatus(_issue!.TrangThai));cboTrangThai.SelectedIndex=0;
            if(_metadataReady)ArrangeMetadataLayout();
            ApplyPermissions();
        }

        public void ApplyPermissions()
        {
            var perm = SoTapChiService.GetPermissions(_issue);
            bool isNew = (_issue == null || _issue.MaSoTapChi <= 0);
            bool canModify = CanEditMetadata && (isNew ? perm.CanCreate : perm.CanEdit);

            txtTenSo.ReadOnly = !canModify;
            numTap.Enabled = canModify;
            numNam.Enabled = canModify;
            chkCoPhatHanh.Enabled = canModify;
            dtpPhatHanh.Enabled = canModify && chkCoPhatHanh.Checked;
            btnChonBia.Enabled = canModify;
            btnXoaBia.Enabled = canModify;
            cboTrangThai.Enabled = false; // Trạng thái do quy trình / workflow quyết định
            btnSave.Visible = isNew ? perm.CanCreate : perm.CanEdit;
            btnSave.Enabled = canModify && !_loadFailed;
        }
        private void BindData()
        {
            txtTenSo.Text = _issue.TenSo;
            numTap.Value = _issue.Tap;
            numSo.Minimum = 0;
            numSo.Maximum = int.MaxValue;
            numSo.Value = _issue.So;
            numSo.Enabled = false; // Số lấy tự động từ dữ liệu API, không nhập tay.
            numNam.Value = _issue.Nam;
            if (_loadFailed)
            {
                btnSave.Enabled = false;
                txtTenSo.Enabled = false;
                lblTitle.Text = LanguageService.CurrentLanguage == "en" ? "ERROR LOADING ISSUES" : "LỖI TẢI DỮ LIỆU SỐ TẠP CHÍ";
            }

            chkCoPhatHanh.Checked = _issue.NgayPhatHanh.HasValue;
            if (_issue.NgayPhatHanh.HasValue)
            {
                dtpPhatHanh.Value = _issue.NgayPhatHanh.Value;
                dtpPhatHanh.Enabled = true;
            }
            else chkCoPhatHanh.Checked = false;

            cboTrangThai.Items.Clear();
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (_issue.TrangThai == "Đã xuất bản")
            {
                cboTrangThai.Items.Add(isEn ? "Published" : "Đã xuất bản");
                cboTrangThai.SelectedIndex = 0;
                cboTrangThai.Enabled = false;
                chkCoPhatHanh.Enabled = false;
                dtpPhatHanh.Enabled = false;

                // Khóa toàn bộ các trường nhập liệu đối với số đã phát hành (niêm phong học thuật)
                txtTenSo.ReadOnly = true;
                numTap.Enabled = false;
                numNam.Enabled = false;
                btnChonBia.Enabled = false;
                btnXoaBia.Enabled = false;
                btnSave.Visible = false;
                lblTitle.Text = isEn ? "VIEW PUBLISHED ISSUE" : "SỐ ĐÃ PHÁT HÀNH";
            }
            else
            {
                string statusEditing = isEn ? "In Progress" : "Đang biên tập";
                string statusClosed = isEn ? "Closed" : "Đã đóng";
                cboTrangThai.Items.AddRange(new object[] { statusEditing, statusClosed });
                if (_issue.TrangThai == "Đã đóng" || _issue.TrangThai == "Closed")
                {
                    cboTrangThai.SelectedIndex = 1;
                }
                else
                {
                    cboTrangThai.SelectedIndex = 0;
                }
            }

            if (!string.IsNullOrEmpty(_selectedCoverPath))
            {
                lblTenAnhBia.Text = Path.GetFileName(_selectedCoverPath);
                LoadCoverImage(_selectedCoverPath);
            }
            ApplyLanguage();ApplyPermissions();
        }

        private void BtnChonBia_Click(object? sender, EventArgs e)
        {
            if(!CanEditMetadata)return;
            if (_issue.TrangThai == "Đã xuất bản")
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Cannot change cover image of a published issue." : "Không thể thay đổi ảnh bìa của số tạp chí đã xuất bản chính thức.",
                    LanguageService.CurrentLanguage == "en" ? "Operation Blocked" : "Chưa thể thực hiện",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using var ofd = new OpenFileDialog
            {
                Title = LanguageService.CurrentLanguage == "en" ? "Select issue cover image" : "Chọn ảnh bìa số tạp chí",
                Filter = LanguageService.CurrentLanguage == "en" ? "Image Files (*.png;*.jpg;*.jpeg;*.webp;*.svg;*.bmp)|*.png;*.jpg;*.jpeg;*.webp;*.svg;*.bmp|All Files (*.*)|*.*" : "File hình ảnh (*.png;*.jpg;*.jpeg;*.webp;*.svg;*.bmp)|*.png;*.jpg;*.jpeg;*.webp;*.svg;*.bmp|Tất cả file (*.*)|*.*",
                RestoreDirectory = true
            };

            if (ofd.ShowDialog(this) == DialogResult.OK)
            {
                if(!CanEditMetadata)return;
                if (!File.Exists(ofd.FileName)) return;

                // Validate extension
                string ext = Path.GetExtension(ofd.FileName).ToLowerInvariant();
                string[] validExts = { ".jpg", ".jpeg", ".png", ".webp", ".svg", ".bmp" };
                if (!validExts.Contains(ext))
                {
                    MessageBox.Show(
                        LanguageService.CurrentLanguage == "en" ? "Unsupported image format. Please select JPG, PNG, WEBP, SVG, or BMP." : "Định dạng ảnh không được hỗ trợ. Vui lòng chọn file JPG, PNG, WEBP, SVG hoặc BMP.",
                        LanguageService.CurrentLanguage == "en" ? "Invalid Format" : "Định dạng không hợp lệ",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate size (max 10MB)
                var fileInfo = new FileInfo(ofd.FileName);
                if (fileInfo.Length <= 0 || fileInfo.Length > 10 * 1024 * 1024)
                {
                    MessageBox.Show(
                        LanguageService.CurrentLanguage == "en" ? "Image size exceeds 10MB limit." : "Kích thước file ảnh vượt quá giới hạn cho phép (tối đa 10MB).",
                        LanguageService.CurrentLanguage == "en" ? "File Too Large" : "File quá lớn",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Validate image content
                if (ext != ".svg")
                {
                    try
                    {
                        using var stream = File.OpenRead(ofd.FileName);
                        using var img = Image.FromStream(stream);
                        if (img.Width <= 0 || img.Height <= 0 || (long)img.Width * img.Height > 20_000_000) throw new Exception();
                    }
                    catch
                    {
                        MessageBox.Show(
                            LanguageService.CurrentLanguage == "en" ? "Cannot open this image for cropping. Use JPG, PNG or BMP, up to 20 megapixels." : "Không mở được ảnh để cắt. Hãy dùng JPG, PNG hoặc BMP, tối đa 20 triệu điểm ảnh.",
                            LanguageService.CurrentLanguage == "en" ? "Corrupted Image" : "Ảnh không hợp lệ",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                if (ext != ".svg")
                {
                    try
                    {
                        using var stream = File.OpenRead(ofd.FileName);
                        using var source = Image.FromStream(stream);
                        using var oriented = new Bitmap(source);
                        ApplyCoverOrientation(source, oriented);
                        using var crop = FrmCatAnhDaiDienDialog.CreateIssueCover(oriented);
                        if (crop.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) != DialogResult.OK || crop.CroppedImage == null) return;
                        using var croppedImage = crop.CroppedImage;
                        ApplyCroppedCover(croppedImage, Path.GetFileNameWithoutExtension(ofd.FileName));
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(this,
                            (LanguageService.CurrentLanguage == "en" ? "Cannot prepare cover image: " : "Không thể chuẩn bị ảnh bìa: ") + ex.Message,
                            LanguageService.CurrentLanguage == "en" ? "Cover image" : "Ảnh bìa", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return;
                }

                // Keep existing SVG support; vector files are not decoded by GDI+.
                if (MessageBox.Show(this,
                    LanguageService.CurrentLanguage == "en"
                        ? "SVG covers cannot be cropped here. Use the original SVG? Choose PNG or JPG to crop to the web ratio."
                        : "Không cắt trực tiếp được ảnh SVG. Bạn muốn dùng nguyên ảnh SVG? Chọn PNG hoặc JPG nếu cần cắt đúng tỷ lệ web.",
                    LanguageService.CurrentLanguage == "en" ? "Use original cover" : "Dùng ảnh bìa gốc",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes || !CanEditMetadata) return;
                DeleteTemporaryCroppedCover();
                _selectedCoverPath = ofd.FileName;
                lblTenAnhBia.Text = Path.GetFileName(_selectedCoverPath);
                LoadCoverImage(_selectedCoverPath);
            }
        }

        public bool IsRealCoverLoaded { get; private set; } = false;
        public Image? CoverImage => picBiaPreview.Image;
        internal void LoadCoverImageForTesting(string? path) => LoadCoverImage(path);

        private static void ApplyCoverOrientation(Image source, Bitmap image)
        {
            if (!source.PropertyIdList.Contains(0x0112)) return;
            var bytes = source.GetPropertyItem(0x0112)?.Value;
            if (bytes == null || bytes.Length < 2) return;
            var rotation = BitConverter.ToUInt16(bytes, 0) switch
            {
                2 => RotateFlipType.RotateNoneFlipX,
                3 => RotateFlipType.Rotate180FlipNone,
                4 => RotateFlipType.Rotate180FlipX,
                5 => RotateFlipType.Rotate90FlipX,
                6 => RotateFlipType.Rotate90FlipNone,
                7 => RotateFlipType.Rotate270FlipX,
                8 => RotateFlipType.Rotate270FlipNone,
                _ => RotateFlipType.RotateNoneFlipNone
            };
            image.RotateFlip(rotation);
        }

        internal bool ApplyCroppedCover(Image image, string sourceName)
        {
            if (!CanEditMetadata || _issue.TrangThai == "Đã xuất bản") return false;
            string directory = Path.Combine(Path.GetTempPath(), "JST", "IssueCovers");
            Directory.CreateDirectory(directory);
            string path = Path.Combine(directory, "cover-" + Guid.NewGuid().ToString("N") + ".png");
            image.Save(path, System.Drawing.Imaging.ImageFormat.Png);
            DeleteTemporaryCroppedCover();
            _temporaryCroppedCoverPath = path;
            _selectedCoverPath = path;
            lblTenAnhBia.Text = sourceName + " (12x17).png";
            LoadCoverImage(path);
            return true;
        }

        private void DeleteTemporaryCroppedCover()
        {
            if (_temporaryCroppedCoverPath == null) return;
            try { File.Delete(_temporaryCroppedCoverPath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            _temporaryCroppedCoverPath = null;
        }

        private void BtnXoaBia_Click(object? sender, EventArgs e)
        {
            if(!CanEditMetadata)return;
            if (_issue.TrangThai == "Đã xuất bản")
            {
                MessageBox.Show(
                    LanguageService.CurrentLanguage == "en" ? "Cannot remove cover image of a published issue." : "Không thể gỡ bỏ ảnh bìa của số tạp chí đã xuất bản chính thức.",
                    LanguageService.CurrentLanguage == "en" ? "Operation Blocked" : "Chưa thể thực hiện",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _coverCts?.Cancel();
            DeleteTemporaryCroppedCover();
            _selectedCoverPath = null;
            lblTenAnhBia.Text = string.Empty;
            picBiaPreview.Image?.Dispose();
            picBiaPreview.Image = null;
            IsRealCoverLoaded = false;
        }

        private System.Threading.CancellationTokenSource? _coverCts;

        private void LoadCoverImage(string? path)
        {
            _coverCts?.Cancel();
            _coverCts?.Dispose();
            _coverCts = new System.Threading.CancellationTokenSource();
            var ct = _coverCts.Token;

            picBiaPreview.Image?.Dispose();
            picBiaPreview.Image = null;
            IsRealCoverLoaded = false;
            if (string.IsNullOrWhiteSpace(path)) return;

            // Generate an initial placeholder bitmap so UI displays immediate preview feedback
            try
            {
                var bmp = new Bitmap(120, 160);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.FromArgb(241, 245, 249));
                    using var pen = new Pen(Color.FromArgb(203, 213, 225), 2);
                    g.DrawRectangle(pen, 2, 2, 115, 155);
                    using var font = new Font("Segoe UI", 8F, FontStyle.Regular);
                    using var brush = new SolidBrush(Color.FromArgb(100, 116, 139));
                    using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    string label = LanguageService.CurrentLanguage == "en" ? "Cover Image\nPreview" : "Bản xem trước\nẢnh bìa";
                    g.DrawString(label, font, brush, new RectangleF(0, 0, 120, 160), sf);
                }
                picBiaPreview.Image = bmp;
                IsRealCoverLoaded = false;
            }
            catch { }

            // Check if local file exists
            string localTarget = path;
            if (!File.Exists(localTarget))
            {
                string baseDir = AppDomain.CurrentDomain.BaseDirectory;
                string rel = Path.Combine(baseDir, path.TrimStart('/', '\\'));
                if (File.Exists(rel)) localTarget = rel;
                else
                {
                    string inCovers = Path.Combine(baseDir, "Covers", Path.GetFileName(path));
                    if (File.Exists(inCovers)) localTarget = inCovers;
                }
            }

            if (File.Exists(localTarget))
            {
                try
                {
                    using var stream = new MemoryStream(File.ReadAllBytes(localTarget));
                    using var decoded = Image.FromStream(stream);
                    var localImg = new Bitmap(decoded);
                    picBiaPreview.Image?.Dispose();
                    picBiaPreview.Image = localImg;
                    IsRealCoverLoaded = true;
                    return;
                }
                catch { }
            }

            // Resolve URL if remote or relative web asset
            string targetUrl = path;
            if (!targetUrl.StartsWith("http://", StringComparison.OrdinalIgnoreCase) &&
                !targetUrl.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
            {
                string baseUrl = AppConfig.ApiBaseUrl;
                if (string.IsNullOrWhiteSpace(baseUrl)) baseUrl = "https://huit-journal-api.runasp.net";
                targetUrl = $"{baseUrl.TrimEnd('/')}/{targetUrl.TrimStart('/')}";
            }

            // Remote async load with timeout and cancellation
            Task.Run(async () =>
            {
                try
                {
                    using var hc = new System.Net.Http.HttpClient { Timeout = TimeSpan.FromSeconds(5) };
                    var bytes = await hc.GetByteArrayAsync(targetUrl, ct);
                    if (ct.IsCancellationRequested) return;
                    using var ms = new MemoryStream(bytes);
                    using var decoded = Image.FromStream(ms);
                    var img = new Bitmap(decoded);
                    if (!IsDisposed && !picBiaPreview.IsDisposed && !ct.IsCancellationRequested)
                    {
                        Invoke(new Action(() =>
                        {
                            if (!IsDisposed && !picBiaPreview.IsDisposed && !ct.IsCancellationRequested)
                            {
                                picBiaPreview.Image?.Dispose();
                                picBiaPreview.Image = img;
                                IsRealCoverLoaded = true;
                            }
                            else
                            {
                                img.Dispose();
                            }
                        }));
                    }
                    else
                    {
                        img.Dispose();
                    }
                }
                catch
                {
                    // Keep placeholder or handle network failure gracefully without freezing UI
                }
            }, ct);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            _coverCts?.Cancel();
            _coverCts?.Dispose();
            _coverCts = null;
            IsRealCoverLoaded = false;
            picBiaPreview?.Image?.Dispose();
            base.OnFormClosed(e);
        }

        private async void BtnSave_Click(object? sender, EventArgs e)
        {
            if(!CanEditMetadata)return;
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (_loadFailed || numSo.Value <= 0)
            {
                MessageBox.Show(
                    isEn ? "Cannot save issue: unable to load issue sequence." : "Không thể lưu số tạp chí do chưa tải được dữ liệu số.",
                    isEn ? "Error" : "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTenSo.Text))
            {
                MessageBox.Show(
                    isEn ? "Please enter issue title." : "Vui lòng nhập tên số tạp chí.",
                    isEn ? "Missing Information" : "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Every issue is shown with its cover on the website, so a cover is required before saving.
            if (_issue.TrangThai != "Đã xuất bản" && string.IsNullOrWhiteSpace(_selectedCoverPath))
            {
                MessageBox.Show(
                    isEn ? "Please choose a cover image for this issue (PNG or JPG)." : "Vui lòng chọn ảnh bìa cho số tạp chí (PNG hoặc JPG).",
                    isEn ? "Missing Information" : "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnChonBia.Focus();
                return;
            }

            _issue.TenSo = txtTenSo.Text.Trim();
            _issue.Tap = (int)numTap.Value;
            _issue.So = (int)numSo.Value;
            _issue.Nam = (int)numNam.Value;
            _issue.NgayPhatHanh = chkCoPhatHanh.Checked ? TimeZoneHelper.CalendarDate(dtpPhatHanh.Value) : null;
            string? prevCover = _issue.HinhAnhBia;
            _issue.HinhAnhBia = _selectedCoverPath;
            _issue.AnhBia = _selectedCoverPath;
            _issue.AnhBiaUrl = _selectedCoverPath;
            if (_issue.TrangThai == "Đã xuất bản")
            {
                _issue.HinhAnhBia = prevCover;
                _issue.AnhBia = prevCover;
                _issue.AnhBiaUrl = prevCover;
                MessageBox.Show(
                    isEn
                        ? "Cannot edit an already published issue. Published data is sealed."
                        : "Không thể sửa số tạp chí đã phát hành.",
                    isEn ? "Locked Data" : "Số đã phát hành", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _metadataSaving=true;ApplyPermissions();btnCancel.Enabled=false;
            var result=await Task.Run(()=>{try{bool success=SoTapChiService.SaveMetadataPinned(_issue,MetadataSessionCurrent,out string? error);return(success,error,uncertain:JournalApiClient.IsLastCallTimeout||error?.Contains("500")==true||error?.StartsWith("Chưa xác nhận kết quả lưu", StringComparison.Ordinal)==true);}catch(Exception ex){return(success:false,error:(string?)ex.Message,uncertain:true);}});
            _metadataSaving=false;
            if(IsDisposed||Disposing)return;
            btnCancel.Enabled=true;ApplyPermissions();if(!MetadataSessionCurrent())return;bool ok=result.success;string? saveErr=result.error;
            if(result.uncertain){_loadFailed=true;ApplyPermissions();ShowMetadataNotice(isEn?"Save outcome unconfirmed. Close and reopen to check before saving again.":"Chưa xác nhận kết quả lưu. Đóng và mở lại để kiểm tra trước khi gửi tiếp.",false);}
            if (ok)
            {
                QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, isEn ? "Issue information saved." : "Đã lưu thông tin số tạp chí.");
                SavedIssueId = _issue.MaSoTapChi > 0 ? _issue.MaSoTapChi : null;
                _workspaceMetadata.Accept(MetadataDraft);
                if (WorkspaceMetadataMode)
                {
                    ShowMetadataNotice(isEn ? "Issue information saved." : "Đã lưu thông tin số.", false);
                    return;
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            else
            {
                _issue.HinhAnhBia = prevCover;
                _issue.AnhBia = prevCover;
                _issue.AnhBiaUrl = prevCover;

                string msg = !string.IsNullOrWhiteSpace(saveErr)
                    ? saveErr
                    : (isEn
                        ? "Failed to save journal issue. The combination of Volume, Issue, and Year may already exist or conflict. Please refresh and try again."
                        : "Không lưu được số tạp chí. Có thể đã trùng tập, số và năm. Kiểm tra danh sách rồi thử lại.");
                MessageBox.Show(msg, isEn ? "Error" : "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
