using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    /// <summary>
    /// Hộp thoại xem trước và cắt ảnh đại diện chuẩn hình tròn (tương tự Facebook/Google Profile).
    /// Hỗ trợ thu phóng, kéo di chuyển, xoay 90 độ và xuất ảnh vuông chuẩn xác.
    /// </summary>
    public partial class FrmCatAnhDaiDienDialog : Form
    {
        private Bitmap? _workingImage;
        private readonly bool _isIssueCover;
        private Rectangle _lastCircle;
        private float _zoom = 1.0f;
        private float _minZoom = 0.2f;
        private float _maxZoom = 4.0f;
        private PointF _panOffset = PointF.Empty;
        private bool _isDragging = false;
        private Point _dragStart = Point.Empty;
        private PointF _panOffsetStart = PointF.Empty;

        // Kích thước khung tròn cắt
        private const int CropCircleDiameter = 280;

        public Image? CroppedImage { get; private set; }

        public FrmCatAnhDaiDienDialog() : this(null)
        {
        }

        public FrmCatAnhDaiDienDialog(Image? sourceImage) : this(sourceImage, false)
        {
        }

        // The web's recent-issue-cover cards use aspect-ratio: 3 / 4.25 (12:17).
        public static FrmCatAnhDaiDienDialog CreateIssueCover(Image sourceImage)
            => new FrmCatAnhDaiDienDialog(sourceImage, true);

        private FrmCatAnhDaiDienDialog(Image? sourceImage, bool isIssueCover)
        {
            _isIssueCover = isIssueCover;
            try
            {
                if (sourceImage != null && sourceImage.Width > 0 && sourceImage.Height > 0 && (long)sourceImage.Width * sourceImage.Height <= 20_000_000)
                    _workingImage = new Bitmap(sourceImage);
            }
            catch (ArgumentException) { _workingImage = null; }

            InitializeComponent();
            SetupCustomEvents();
            ConfigureCropLayout();
            pbCanvas.SizeChanged += (_, _) => ResizeCrop();
            Disposed += (_, _) => LanguageService.OnLanguageChanged -= ApplyLanguage;

            if (!DesignMode && System.ComponentModel.LicenseManager.UsageMode != System.ComponentModel.LicenseUsageMode.Designtime && !global::QL_TapChi_WinForms.UI.UiDesignMode.IsActive)
            {
                ResetCropToFit();
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
            }
        }

        private void SetupCustomEvents()
        {
            pnlHeader.Paint += (s, e) =>
            {
                using var p = new Pen(Color.FromArgb(226, 232, 240));
                e.Graphics.DrawLine(p, 0, pnlHeader.Height - 1, pnlHeader.Width, pnlHeader.Height - 1);
            };

            pnlFooter.Paint += (s, e) =>
            {
                using var p = new Pen(Color.FromArgb(226, 232, 240));
                e.Graphics.DrawLine(p, 0, 0, pnlFooter.Width, 0);
            };

            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };
            btnSave.Click += BtnSave_Click;

            btnZoomOut.Click += (s, e) => AdjustZoom(-0.15f);
            btnZoomIn.Click += (s, e) => AdjustZoom(0.15f);
            btnRotate.Click += BtnRotate_Click;
            btnCenter.Click += (s, e) => ResetCropToFit();

            tbZoom.Scroll += (s, e) =>
            {
                SetRelativeZoom(tbZoom.Value / 100f);
            };

            pbCanvas.Paint += PbCanvas_Paint;
            pbCanvas.MouseDown += PbCanvas_MouseDown;
            pbCanvas.MouseMove += PbCanvas_MouseMove;
            pbCanvas.MouseUp += PbCanvas_MouseUp;
            pbCanvas.MouseWheel += PbCanvas_MouseWheel;
        }

        private void ResetCropToFit()
        {
            if (_workingImage == null) return;

            // Tính toán tỷ lệ zoom để ảnh bao trùm tối thiểu hình tròn cắt
            float scaleW = (float)GetCircleRect().Width / _workingImage.Width;
            float scaleH = (float)GetCircleRect().Height / _workingImage.Height;
            _zoom = Math.Max(scaleW, scaleH);
            _minZoom = _zoom;
            _maxZoom = _zoom * 4.0f;

            // Căn giữa ảnh vào tâm hình tròn
            Rectangle circleRect = GetCircleRect();
            PointF circleCenter = new PointF(circleRect.X + circleRect.Width / 2f, circleRect.Y + circleRect.Height / 2f);

            float imgDrawW = _workingImage.Width * _zoom;
            float imgDrawH = _workingImage.Height * _zoom;

            _panOffset = new PointF(circleCenter.X - imgDrawW / 2f, circleCenter.Y - imgDrawH / 2f);

            _lastCircle = circleRect; tbZoom.Value = 100; ClampPan();

            pbCanvas?.Invalidate();
        }

        private Rectangle GetCircleRect()
        {
            if (_isIssueCover)
            {
                int padding = EditorialDialogLayout.Px(this, 24);
                int unit = Math.Max(1, Math.Min((pbCanvas.ClientSize.Width - padding) / 12,
                    (pbCanvas.ClientSize.Height - padding) / 17));
                int width = unit * 12, height = unit * 17;
                return new Rectangle((pbCanvas.ClientSize.Width - width) / 2,
                    (pbCanvas.ClientSize.Height - height) / 2, width, height);
            }
            int diameter = Math.Max(1, Math.Min(EditorialDialogLayout.Px(this, CropCircleDiameter), Math.Min(pbCanvas.ClientSize.Width, pbCanvas.ClientSize.Height) - EditorialDialogLayout.Px(this, 24)));
            int cx = (pbCanvas.ClientSize.Width - diameter) / 2;
            int cy = (pbCanvas.ClientSize.Height - diameter) / 2;
            return new Rectangle(cx, cy, diameter, diameter);
        }

        private void AdjustZoom(float delta)
            => SetRelativeZoom(_minZoom <= 0 ? 1 : _zoom / _minZoom + delta);

        private void SetRelativeZoom(float relative)
        {
            if (_workingImage == null || _minZoom <= 0) return;
            Rectangle circle = GetCircleRect();
            PointF center = new PointF(circle.X + circle.Width / 2f, circle.Y + circle.Height / 2f);

            float oldZoom = _zoom;
            _zoom = Math.Clamp(relative * _minZoom, _minZoom, _maxZoom);

            // Điều chỉnh panOffset để zoom quanh tâm hình tròn
            float ratio = _zoom / oldZoom;
            _panOffset.X = center.X - (center.X - _panOffset.X) * ratio;
            _panOffset.Y = center.Y - (center.Y - _panOffset.Y) * ratio;

            tbZoom.Value = Math.Clamp((int)Math.Round(_zoom / _minZoom * 100), 100, 400);
            ClampPan();

            pbCanvas.Invalidate();
        }

        private void ClampPan()
        {
            if (_workingImage == null) return;
            var circle = GetCircleRect();
            _panOffset.X = Math.Clamp(_panOffset.X, Math.Min(circle.Left, circle.Right - _workingImage.Width * _zoom), circle.Left);
            _panOffset.Y = Math.Clamp(_panOffset.Y, Math.Min(circle.Top, circle.Bottom - _workingImage.Height * _zoom), circle.Top);
        }

        private void ResizeCrop()
        {
            if (_workingImage == null) return;
            if (_lastCircle.Width <= 0 || _zoom <= 0) { ResetCropToFit(); return; }
            var center = new PointF((_lastCircle.X + _lastCircle.Width / 2f - _panOffset.X) / _zoom,
                (_lastCircle.Y + _lastCircle.Height / 2f - _panOffset.Y) / _zoom);
            float relative = _zoom / _minZoom;
            var circle = GetCircleRect(); _lastCircle = circle;
            _minZoom = Math.Max((float)circle.Width / _workingImage.Width, (float)circle.Height / _workingImage.Height);
            _maxZoom = _minZoom * 4; _zoom = _minZoom * relative;
            _panOffset = new PointF(circle.X + circle.Width / 2f - center.X * _zoom, circle.Y + circle.Height / 2f - center.Y * _zoom);
            ClampPan(); pbCanvas.Invalidate();
        }

        private void PbCanvas_MouseWheel(object? sender, MouseEventArgs e)
        {
            float delta = e.Delta > 0 ? 0.1f : -0.1f;
            AdjustZoom(delta);
        }

        private void PbCanvas_MouseDown(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = true;
                pbCanvas.Capture = true;
                _dragStart = e.Location;
                _panOffsetStart = _panOffset;
            }
        }

        private void PbCanvas_MouseMove(object? sender, MouseEventArgs e)
        {
            if (_isDragging)
            {
                float dx = e.X - _dragStart.X;
                float dy = e.Y - _dragStart.Y;
                _panOffset = new PointF(_panOffsetStart.X + dx, _panOffsetStart.Y + dy);
                ClampPan();
                pbCanvas.Invalidate();
            }
        }

        private void PbCanvas_MouseUp(object? sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                _isDragging = false;
                pbCanvas.Capture = false;
            }
        }

        private void BtnRotate_Click(object? sender, EventArgs e)
        {
            if (_workingImage == null) return;
            _workingImage.RotateFlip(RotateFlipType.Rotate90FlipNone);
            ResetCropToFit();
        }

        private void PbCanvas_Paint(object? sender, PaintEventArgs e)
        {
            if (_workingImage == null) return;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // 1. Vẽ ảnh nguồn tại vị trí pan và zoom
            float drawW = _workingImage.Width * _zoom;
            float drawH = _workingImage.Height * _zoom;
            g.DrawImage(_workingImage, _panOffset.X, _panOffset.Y, drawW, drawH);

            // 2. Vẽ lớp phủ tối ngoại trừ hình tròn cắt
            Rectangle circle = GetCircleRect();
            using var fullPath = new GraphicsPath();
            fullPath.AddRectangle(new Rectangle(0, 0, pbCanvas.Width, pbCanvas.Height));

            using var circlePath = new GraphicsPath();
            if (_isIssueCover) circlePath.AddRectangle(circle);
            else circlePath.AddEllipse(circle);

            using var region = new Region(fullPath);
            region.Exclude(circlePath);

            using var darkBrush = new SolidBrush(Color.FromArgb(170, 15, 23, 42));
            g.FillRegion(darkBrush, region);

            // 3. Vẽ viền tròn chỉ dẫn và lưới bố cục một phần ba
            using var borderPen = new Pen(Color.FromArgb(255, 255, 255), 2.5f);
            if (_isIssueCover) g.DrawRectangle(borderPen, circle);
            else g.DrawEllipse(borderPen, circle);

            // Đường chỉ dẫn mảnh
            using var gridPen = new Pen(Color.FromArgb(60, 255, 255, 255), 1f) { DashStyle = DashStyle.Dash };
            g.DrawLine(gridPen, circle.X + circle.Width / 3f, circle.Y, circle.X + circle.Width / 3f, circle.Bottom);
            g.DrawLine(gridPen, circle.X + 2 * circle.Width / 3f, circle.Y, circle.X + 2 * circle.Width / 3f, circle.Bottom);
            g.DrawLine(gridPen, circle.X, circle.Y + circle.Height / 3f, circle.Right, circle.Y + circle.Height / 3f);
            g.DrawLine(gridPen, circle.X, circle.Y + 2 * circle.Height / 3f, circle.Right, circle.Y + 2 * circle.Height / 3f);
        }

        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (_workingImage == null) return;

            try
            {
                Rectangle circle = GetCircleRect();

                // Chuyển đổi vùng cắt từ tọa độ màn hình sang tọa độ ảnh gốc
                float cropXOnImage = (circle.X - _panOffset.X) / _zoom;
                float cropYOnImage = (circle.Y - _panOffset.Y) / _zoom;
                float cropWidthOnImage = circle.Width / _zoom;
                float cropHeightOnImage = circle.Height / _zoom;

                // Xuất ảnh vuông chất lượng cao
                int outputWidth = _isIssueCover ? 1200 : 500;
                int outputHeight = _isIssueCover ? 1700 : 500;
                var croppedBmp = new Bitmap(outputWidth, outputHeight, PixelFormat.Format32bppArgb);
                using (var g = Graphics.FromImage(croppedBmp))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                    g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                    g.Clear(_isIssueCover ? Color.White : Color.Transparent);

                    var srcRect = new RectangleF(cropXOnImage, cropYOnImage, cropWidthOnImage, cropHeightOnImage);
                    var destRect = new Rectangle(0, 0, outputWidth, outputHeight);

                    using var attributes = new ImageAttributes(); attributes.SetWrapMode(WrapMode.TileFlipXY);
                    g.DrawImage(_workingImage, destRect, srcRect.X, srcRect.Y, srcRect.Width, srcRect.Height, GraphicsUnit.Pixel, attributes);
                }

                CroppedImage?.Dispose(); CroppedImage = croppedBmp;
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception ex)
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                MessageBox.Show(
                    isEn ? "Error processing image crop: " + ex.Message : "Lỗi khi xử lý cắt ảnh: " + ex.Message,
                    isEn ? "Error" : "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            Text = lblTitle.Text = _isIssueCover ? (isEn ? "Crop issue cover" : "Cắt ảnh bìa số tạp chí")
                : (isEn ? "Crop profile photo" : "Cắt ảnh đại diện");
            lblSubtitle.Text = _workingImage == null ? (isEn ? "Unable to read the photo. Choose another photo." : "Không đọc được ảnh. Hãy chọn ảnh khác.") : "";
            lblSubtitle.Visible = _workingImage == null;
            btnRotate.Text = isEn ? "Rotate 90°" : "Xoay 90°";
            btnCenter.Text = isEn ? "Center" : "Căn giữa";
            btnCancel.Text = isEn ? "Close" : "Đóng";
            btnSave.Text = isEn ? "Use photo" : "Sử dụng ảnh";
            btnSave.Enabled = btnZoomOut.Enabled = btnZoomIn.Enabled = btnRotate.Enabled = btnCenter.Enabled = tbZoom.Enabled = _workingImage != null;
            LayoutCropToolbar();
        }
    }
}
