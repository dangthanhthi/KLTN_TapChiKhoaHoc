using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public partial class TrendChartControl : UserControl
    {
        private int _total = 260;
        private int _accepted = 238;
        private int _rejected = 1;
        private int _underReview = 13;
        private int _inRevision = 8;

        public TrendChartControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.White;
            Font = UITheme.FontBody;
        }

        public void SetMetrics(int total, int accepted, int rejected, int underReview, int inRevision)
        {
            _total = Math.Max(total, 1);
            _accepted = accepted;
            _rejected = rejected;
            _underReview = underReview;
            _inRevision = inRevision;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int padding = 16;
            int availW = Width - (padding * 2);

            // 1. Title section (Localized)
            using (var sfNear = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center })
            {
                g.DrawString(LanguageService.Get("Reports_ChartTrendTitle"), UITheme.FontSection, Brushes.Black, new Rectangle(padding, padding, availW, 24), sfNear);
            }

            // 2. Segmented Progress Bar (Accepted vs In-Review vs Revisions vs Rejected)
            int barY = padding + 34;
            int barH = 24;
            var barRect = new Rectangle(padding, barY, availW, barH);

            float pctAccepted = (float)_accepted / _total;
            float pctReview = (float)_underReview / _total;
            float pctRevision = (float)_inRevision / _total;
            float pctRejected = (float)_rejected / _total;

            int wAcc = (int)(availW * pctAccepted);
            int wRev = (int)(availW * pctReview);
            int wRvs = (int)(availW * pctRevision);
            int wRej = (int)(availW * pctRejected);

            // Draw segmented bar
            int curX = padding;
            using (var pTrack = GetRoundedRect(barRect, 6))
            {
                g.SetClip(pTrack);

                // 1. Fill neutral track background (Light Gray)
                using (var bTrack = new SolidBrush(Color.FromArgb(241, 245, 249)))
                {
                    g.FillRectangle(bTrack, barRect);
                }

                // 2. Accepted segment (Green)
                if (wAcc > 0)
                {
                    using var b = new SolidBrush(Color.FromArgb(22, 163, 74));
                    g.FillRectangle(b, curX, barY, wAcc, barH);
                    curX += wAcc;
                }

                // 3. In-Review segment (Blue)
                if (wRev > 0)
                {
                    using var b = new SolidBrush(Color.FromArgb(2, 132, 199));
                    g.FillRectangle(b, curX, barY, wRev, barH);
                    curX += wRev;
                }

                // 4. Revision segment (Amber)
                if (wRvs > 0)
                {
                    using var b = new SolidBrush(Color.FromArgb(245, 158, 11));
                    g.FillRectangle(b, curX, barY, wRvs, barH);
                    curX += wRvs;
                }

                // 5. Rejected segment (Red) - only if rejected > 0
                if (_rejected > 0 && wRej > 0)
                {
                    using var b = new SolidBrush(Color.FromArgb(220, 38, 38));
                    g.FillRectangle(b, curX, barY, wRej, barH);
                    curX += wRej;
                }

                g.ResetClip();
            }

            // Draw border
            using (var pen = new Pen(Color.FromArgb(226, 232, 240), 1))
            using (var pTrack = GetRoundedRect(barRect, 6))
            {
                g.DrawPath(pen, pTrack);
            }

            // 3. Legend for the Progress Bar (Localized)
            int legY = barY + barH + 12;
            int curLegX = padding;
            string legPub = string.Format(LanguageService.Get("Reports_LegendPublished"), _accepted, pctAccepted * 100);
            string legRev = string.Format(LanguageService.Get("Reports_LegendReview"), _underReview, pctReview * 100);
            string legRvs = string.Format(LanguageService.Get("Reports_LegendRevision"), _inRevision, pctRevision * 100);
            string legRej = string.Format(LanguageService.Get("Reports_LegendRejected"), _rejected, pctRejected * 100);

            curLegX = DrawLegendItem(g, curLegX, legY, Color.FromArgb(22, 163, 74), legPub) + 24;
            curLegX = DrawLegendItem(g, curLegX, legY, Color.FromArgb(2, 132, 199), legRev) + 24;
            curLegX = DrawLegendItem(g, curLegX, legY, Color.FromArgb(245, 158, 11), legRvs) + 24;
            DrawLegendItem(g, curLegX, legY, Color.FromArgb(220, 38, 38), legRej);
        }

        private static int DrawLegendItem(Graphics g, int x, int y, Color color, string text)
        {
            var dotRect = new Rectangle(x, y + 3, 10, 10);
            using (var b = new SolidBrush(color))
            {
                g.FillEllipse(b, dotRect);
            }
            g.DrawString(text, UITheme.FontSmall, Brushes.Black, x + 15, y);
            Size sz = TextRenderer.MeasureText(text, UITheme.FontSmall);
            return x + 15 + sz.Width;
        }

        private static GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }
            int d = radius * 2;
            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
