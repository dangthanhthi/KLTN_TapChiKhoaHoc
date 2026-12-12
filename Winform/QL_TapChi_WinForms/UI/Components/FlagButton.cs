using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public class FlagButton : Control
    {
        public string LanguageCode { get; set; } = "vi";
        private bool _isActive = false;
        private bool _isHovered = false;

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; Invalidate(); }
        }

        public FlagButton() : this("vi")
        {
        }

        public FlagButton(string langCode)
        {
            LanguageCode = langCode;
            Size = new Size(34, 24);
            Cursor = Cursors.Hand;
            DoubleBuffered = true;

            MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

            var flagRect = new Rectangle(1, 1, Width - 3, Height - 3);

            if (LanguageCode == "vi")
            {
                // Màu nền cờ đỏ
                using var redBrush = new SolidBrush(Color.FromArgb(218, 37, 29));
                g.FillRectangle(redBrush, flagRect);

                // Ngôi sao vàng ở giữa
                float cx = flagRect.X + flagRect.Width / 2f;
                float cy = flagRect.Y + flagRect.Height / 2f;
                float rOuter = flagRect.Height * 0.35f;
                float rInner = rOuter * 0.382f;
                PointF[] pts = new PointF[10];
                for (int i = 0; i < 10; i++)
                {
                    float r = (i % 2 == 0) ? rOuter : rInner;
                    double angle = -Math.PI / 2 + i * Math.PI / 5;
                    pts[i] = new PointF(cx + (float)(r * Math.Cos(angle)), cy + (float)(r * Math.Sin(angle)));
                }
                using var goldBrush = new SolidBrush(Color.FromArgb(255, 255, 0));
                g.FillPolygon(goldBrush, pts);
            }
            else
            {
                // UK Union Jack flag
                using var navyBrush = new SolidBrush(Color.FromArgb(1, 33, 105));
                g.FillRectangle(navyBrush, flagRect);

                using (var whitePen = new Pen(Color.White, 4f))
                {
                    g.DrawLine(whitePen, flagRect.Left, flagRect.Top, flagRect.Right, flagRect.Bottom);
                    g.DrawLine(whitePen, flagRect.Left, flagRect.Bottom, flagRect.Right, flagRect.Top);
                }
                using (var redPen = new Pen(Color.FromArgb(200, 16, 46), 2f))
                {
                    g.DrawLine(redPen, flagRect.Left, flagRect.Top, flagRect.Right, flagRect.Bottom);
                    g.DrawLine(redPen, flagRect.Left, flagRect.Bottom, flagRect.Right, flagRect.Top);
                }

                // White cross
                int midX = flagRect.X + flagRect.Width / 2;
                int midY = flagRect.Y + flagRect.Height / 2;
                using (var whiteCrossPen = new Pen(Color.White, 6f))
                {
                    g.DrawLine(whiteCrossPen, midX, flagRect.Top, midX, flagRect.Bottom);
                    g.DrawLine(whiteCrossPen, flagRect.Left, midY, flagRect.Right, midY);
                }
                // Red cross
                using (var redCrossPen = new Pen(Color.FromArgb(200, 16, 46), 3.5f))
                {
                    g.DrawLine(redCrossPen, midX, flagRect.Top, midX, flagRect.Bottom);
                    g.DrawLine(redCrossPen, flagRect.Left, midY, flagRect.Right, midY);
                }
            }

            // Đường viền lá cờ (viền vàng nếu đang kích hoạt)
            Color borderColor = _isActive ? Color.FromArgb(251, 191, 36) : (_isHovered ? Color.White : Color.FromArgb(180, 255, 255, 255));
            float borderWidth = _isActive ? 2f : 1f;
            using var borderPen = new Pen(borderColor, borderWidth);
            g.DrawRectangle(borderPen, flagRect);
        }
    }
}
