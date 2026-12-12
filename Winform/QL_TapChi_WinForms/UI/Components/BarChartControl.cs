using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public partial class BarChartControl : UserControl
    {
        private Dictionary<string, int> _data = new();
        private readonly List<(Rectangle Bounds, string Key, string DisplayName)> _hitRegions = new();
        private int _hoveredIndex = -1;
        private ToolTip? _toolTip;
        private string? _lastTooltipKey;

        public event Action<string>? OnBarClicked;

        public BarChartControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            BackColor = Color.White;
            Font = UITheme.FontBody;
            _toolTip = new ToolTip();
        }

        public void SetData(Dictionary<string, int> data)
        {
            _data = data ?? new Dictionary<string, int>();
            _hoveredIndex = -1;
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            _hitRegions.Clear();

            int total = _data.Values.Sum();
            if (total == 0 || _data.Count == 0)
            {
                using var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                g.DrawString(LanguageService.Get("Reports_StatusEmpty"), UITheme.FontBody, Brushes.Gray, ClientRectangle, sf);
                return;
            }

            int padding = 16;
            int labelWidth = LanguageService.CurrentLanguage == "en" ? 175 : 160; // width for status labels
            int statWidth = 115;  // width for count & percentage
            int barStartX = padding + labelWidth + 8;
            int barWidth = Math.Max(Width - barStartX - statWidth - padding - 4, 60);

            var items = _data.ToList();
            int maxVal = Math.Max(items.Max(x => x.Value), 1);
            int rowHeight = Math.Max(28, (Height - (padding * 2)) / Math.Max(items.Count, 1));
            if (rowHeight > 38) rowHeight = 38;

            int barHeight = Math.Min(rowHeight - 10, 20);
            if (barHeight < 12) barHeight = 12;

            for (int i = 0; i < items.Count; i++)
            {
                var kvp = items[i];
                int rowY = padding + (i * rowHeight);
                if (rowY + rowHeight > Height) break;

                var fullRowRect = new Rectangle(padding - 4, rowY, Width - (padding * 2) + 8, rowHeight);
                string displayLabel = LanguageService.TranslateStatus(kvp.Key);
                _hitRegions.Add((fullRowRect, kvp.Key, displayLabel));

                // Hiệu ứng tương tác hover nhẹ khi rê chuột qua dòng
                if (i == _hoveredIndex)
                {
                    using var hoverBrush = new SolidBrush(Color.FromArgb(241, 245, 249));
                    using var hoverPen = new Pen(Color.FromArgb(203, 213, 225), 1);
                    using var hoverPath = GetRoundedRect(fullRowRect, 6);
                    g.FillPath(hoverBrush, hoverPath);
                    g.DrawPath(hoverPen, hoverPath);
                }

                // 1. Stage Label on Left (Localized)
                var lblRect = new Rectangle(padding, rowY, labelWidth, rowHeight);
                using (var sfLbl = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center, Trimming = StringTrimming.EllipsisCharacter, FormatFlags = StringFormatFlags.NoWrap })
                {
                    Brush textBrush = (i == _hoveredIndex) ? Brushes.Black : new SolidBrush(Color.FromArgb(30, 41, 59));
                    g.DrawString(displayLabel, (i == _hoveredIndex) ? UITheme.FontBodyBold : UITheme.FontBody, textBrush, lblRect, sfLbl);
                    if (i != _hoveredIndex) textBrush.Dispose();
                }

                // 2. Bar Track (Light Gray background)
                int barY = rowY + (rowHeight - barHeight) / 2;
                var trackRect = new Rectangle(barStartX, barY, barWidth, barHeight);
                using (var trackPath = GetRoundedRect(trackRect, barHeight / 2))
                using (var trackBrush = new SolidBrush(Color.FromArgb(226, 232, 240)))
                {
                    g.FillPath(trackBrush, trackPath);
                }

                // 3. Filled Bar
                float ratio = (float)kvp.Value / maxVal;
                int fillWidth = Math.Max((int)(barWidth * ratio), barHeight);
                var fillRect = new Rectangle(barStartX, barY, fillWidth, barHeight);

                Color fgColor = UITheme.GetStageAccentColor(kvp.Key);
                using (var fillPath = GetRoundedRect(fillRect, barHeight / 2))
                using (var fillBrush = new SolidBrush(fgColor))
                {
                    g.FillPath(fillBrush, fillPath);
                }

                // 4. Stat Label on Right (Value + %)
                float pct = (float)kvp.Value / total * 100f;
                string statText = $"{kvp.Value} ({pct:0.0}%)";
                var statRect = new Rectangle(Width - padding - statWidth, rowY, statWidth, rowHeight);
                using (var sfStat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(statText, UITheme.FontBodyBold, Brushes.Black, statRect, sfStat);
                }
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            int hitIndex = -1;
            for (int i = 0; i < _hitRegions.Count; i++)
            {
                if (_hitRegions[i].Bounds.Contains(e.Location))
                {
                    hitIndex = i;
                    break;
                }
            }

            if (hitIndex != -1)
            {
                Cursor = Cursors.Hand;
                if (_hoveredIndex != hitIndex)
                {
                    _hoveredIndex = hitIndex;
                    Invalidate();

                    var item = _hitRegions[hitIndex];
                    if (_lastTooltipKey != item.Key)
                    {
                        _lastTooltipKey = item.Key;
                        string hint = LanguageService.CurrentLanguage == "en"
                            ? $"Click to view manuscript pipeline: {item.DisplayName}"
                            : $"Nhấp chuột để xem danh sách tiến độ: {item.DisplayName}";
                        _toolTip?.SetToolTip(this, hint);
                    }
                }
            }
            else
            {
                Cursor = Cursors.Default;
                if (_hoveredIndex != -1)
                {
                    _hoveredIndex = -1;
                    Invalidate();
                    _toolTip?.SetToolTip(this, null);
                    _lastTooltipKey = null;
                }
            }
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            Cursor = Cursors.Default;
            if (_hoveredIndex != -1)
            {
                _hoveredIndex = -1;
                Invalidate();
                _toolTip?.SetToolTip(this, null);
                _lastTooltipKey = null;
            }
        }

        protected override void OnMouseClick(MouseEventArgs e)
        {
            base.OnMouseClick(e);
            if (e.Button != MouseButtons.Left) return;

            for (int i = 0; i < _hitRegions.Count; i++)
            {
                if (_hitRegions[i].Bounds.Contains(e.Location))
                {
                    OnBarClicked?.Invoke(_hitRegions[i].Key);
                    break;
                }
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _toolTip?.Dispose();
                _toolTip = null;
            }
            components?.Dispose();
            base.Dispose(disposing);
        }

        private static GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int diameter = radius * 2;
            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

            // top left arc
            path.AddArc(arc, 180, 90);

            // top right arc
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);

            // bottom right arc
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);

            // bottom left arc
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);

            path.CloseFigure();
            return path;
        }
    }
}
