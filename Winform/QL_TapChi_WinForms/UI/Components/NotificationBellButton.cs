using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public class NotificationBellButton : Control
    {
        private int _badgeCount = 0;
        private bool _isHovered = false;
        private bool _isPressed = false;

        public int BadgeCount
        {
            get => _badgeCount;
            set
            {
                if (_badgeCount != value)
                {
                    _badgeCount = Math.Max(0, value);
                    Invalidate();
                }
            }
        }

        public NotificationBellButton()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor |
                     ControlStyles.UserPaint, true);

            Size = new Size(48, 36);
            BackColor = Color.Transparent;
            Cursor = Cursors.Hand;
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovered = false;
            _isPressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _isPressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _isPressed = false;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            // Nền nút khi hover / press
            if (_isPressed)
            {
                using var bgBrush = new SolidBrush(Color.FromArgb(60, 255, 255, 255));
                using var path = UITheme.CreateRoundedRectangle(new Rectangle(2, 2, Width - 4, Height - 4), 6);
                g.FillPath(bgBrush, path);
            }
            else if (_isHovered)
            {
                using var bgBrush = new SolidBrush(Color.FromArgb(35, 255, 255, 255));
                using var path = UITheme.CreateRoundedRectangle(new Rectangle(2, 2, Width - 4, Height - 4), 6);
                g.FillPath(bgBrush, path);
            }

            // Vẽ biểu tượng chiếc chuông
            int bellCenterX = Width / 2 - 2;
            int bellCenterY = Height / 2;

            using (var bellBrush = new SolidBrush(Color.White))
            using (var bellPen = new Pen(Color.White, 1.8f))
            {
                bellPen.StartCap = LineCap.Round;
                bellPen.EndCap = LineCap.Round;

                // Quai chuông nhỏ ở đỉnh
                g.DrawArc(bellPen, bellCenterX - 3, bellCenterY - 11, 6, 6, 180, 180);

                // Thân chuông hình thang cong
                using var bellPath = new GraphicsPath();
                bellPath.StartFigure();
                bellPath.AddLine(bellCenterX - 3, bellCenterY - 7, bellCenterX + 3, bellCenterY - 7);
                bellPath.AddBezier(
                    (float)(bellCenterX + 3), (float)(bellCenterY - 7),
                    (float)(bellCenterX + 4), (float)(bellCenterY - 2),
                    (float)(bellCenterX + 6), (float)(bellCenterY + 2),
                    (float)(bellCenterX + 8), (float)(bellCenterY + 5)
                );
                bellPath.AddLine(bellCenterX + 8, bellCenterY + 5, bellCenterX - 8, bellCenterY + 5);
                bellPath.AddBezier(
                    (float)(bellCenterX - 8), (float)(bellCenterY + 5),
                    (float)(bellCenterX - 6), (float)(bellCenterY + 2),
                    (float)(bellCenterX - 4), (float)(bellCenterY - 2),
                    (float)(bellCenterX - 3), (float)(bellCenterY - 7)
                );
                bellPath.CloseFigure();
                g.FillPath(bellBrush, bellPath);

                // Vành chuông dưới (đế)
                g.DrawLine(bellPen, bellCenterX - 9, bellCenterY + 6, bellCenterX + 9, bellCenterY + 6);

                // Vẽ quả lắc chuông
                g.FillEllipse(bellBrush, bellCenterX - 2, bellCenterY + 7, 4, 3);
            }

            // Vẽ số lượng thông báo chưa đọc
            if (_badgeCount > 0)
            {
                string text = _badgeCount > 99 ? "99+" : _badgeCount.ToString();
                using var badgeFont = new Font("Segoe UI", text.Length >= 3 ? 6.8f : 7.2f, FontStyle.Bold);
                var textSize = g.MeasureString(text, badgeFont);

                int badgeW = Math.Max(18, (int)Math.Ceiling(textSize.Width) + 6);
                int badgeH = 17;
                int badgeX = Width - badgeW - 2;
                int badgeY = 2;

                var badgeRect = new Rectangle(badgeX, badgeY, badgeW, badgeH);

                // Vòng hào quang / viền trắng
                using (var whitePen = new Pen(Color.White, 1.5f))
                using (var badgePath = UITheme.CreateRoundedRectangle(badgeRect, badgeH / 2))
                using (var redBrush = new SolidBrush(Color.FromArgb(239, 68, 68)))
                {
                    g.FillPath(redBrush, badgePath);
                    g.DrawPath(whitePen, badgePath);

                    using var textBrush = new SolidBrush(Color.White);
                    using var sf = new StringFormat
                    {
                        Alignment = StringAlignment.Center,
                        LineAlignment = StringAlignment.Center
                    };
                    g.DrawString(text, badgeFont, textBrush, badgeRect, sf);
                }
            }
        }
    }
}
