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
    public partial class DonutChartControl : UserControl
    {
        private Dictionary<string, int> _data = new();
        private readonly List<Color> _palette = new()
        {
            Color.FromArgb(10, 116, 183),  // Azure Brand Dark #0A74B7
            Color.FromArgb(16, 185, 129),  // Emerald Green #10B981
            Color.FromArgb(245, 158, 11),  // Amber #F59E0B
            Color.FromArgb(139, 92, 246),  // Violet #8B5CF6
            Color.FromArgb(244, 63, 94),   // Rose #F43F5E
            Color.FromArgb(2, 132, 199),   // Sky Blue #0284C7
            Color.FromArgb(100, 116, 139)  // Slate #64748B
        };

        public string CenterTitle { get; set; } = "Tổng bản thảo";
        private readonly List<(Rectangle Bounds, string Key, string DisplayName)> _hitRegions = new();
        private int _hoveredIndex = -1;
        private ToolTip? _toolTip;
        private string? _lastTooltipKey;

        public event Action<string>? OnCategoryClicked;

        public DonutChartControl()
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
            int padding = 12;
            int chartDiameter = Math.Min(Height - (padding * 2) - 8, 128);
            if (chartDiameter < 80) chartDiameter = 80;

            int chartX = padding + 2;
            int chartY = (Height - chartDiameter) / 2;
            var chartRect = new Rectangle(chartX, chartY, chartDiameter, chartDiameter);

            int holeDiameter = (int)(chartDiameter * 0.58);
            int holeX = chartX + (chartDiameter - holeDiameter) / 2;
            int holeY = chartY + (chartDiameter - holeDiameter) / 2;
            var holeRect = new Rectangle(holeX, holeY, holeDiameter, holeDiameter);

            if (total == 0 || _data.Count == 0)
            {
                using (var emptyTrackBrush = new SolidBrush(Color.FromArgb(241, 245, 249)))
                {
                    g.FillEllipse(emptyTrackBrush, chartRect);
                }
                using (var holeBrush = new SolidBrush(Color.White))
                {
                    g.FillEllipse(holeBrush, holeRect);
                }
                using (var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    g.DrawEllipse(borderPen, chartRect);
                    g.DrawEllipse(borderPen, holeRect);
                }
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    var centerValRect = new Rectangle(holeX, holeY + (holeDiameter / 2) - 18, holeDiameter, 22);
                    var centerTitleRect = new Rectangle(holeX, holeY + (holeDiameter / 2) + 2, holeDiameter, 16);
                    g.DrawString("0", UITheme.FontTitle, Brushes.Gray, centerValRect, sf);
                    g.DrawString(CenterTitle, UITheme.FontSmall, Brushes.Gray, centerTitleRect, sf);

                    int emptyLegendX = chartX + chartDiameter + 16;
                    var emptyTextRect = new Rectangle(emptyLegendX, chartY + (chartDiameter / 2) - 15, Math.Max(Width - emptyLegendX - padding, 100), 30);
                    using var sfNear = new StringFormat { Alignment = StringAlignment.Near, LineAlignment = StringAlignment.Center };
                    g.DrawString(LanguageService.Get("Reports_FieldEmpty"), UITheme.FontBody, Brushes.Gray, emptyTextRect, sfNear);
                }
                return;
            }

            // Draw Slices
            float currentAngle = -90f;
            int colorIdx = 0;
            var items = _data.ToList();

            for (int i = 0; i < items.Count; i++)
            {
                var kvp = items[i];
                float sweepAngle = (float)kvp.Value / total * 360f;
                if (sweepAngle <= 0.1f) sweepAngle = 0.5f;

                Color sliceColor = _palette[colorIdx % _palette.Count];
                using (var brush = new SolidBrush(sliceColor))
                {
                    g.FillPie(brush, chartRect, currentAngle, sweepAngle);
                }

                currentAngle += sweepAngle;
                colorIdx++;
            }

            // Draw Inner Circle (Donut Hole)
            using (var holeBrush = new SolidBrush(Color.White))
            {
                g.FillEllipse(holeBrush, holeRect);
            }
            using (var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1))
            {
                g.DrawEllipse(borderPen, holeRect);
            }

            // Center Text: Total number & Center title
            using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
            {
                var centerValRect = new Rectangle(holeX, holeY + (holeDiameter / 2) - 20, holeDiameter, 24);
                var centerTitleRect = new Rectangle(holeX, holeY + (holeDiameter / 2) + 2, holeDiameter, 18);

                g.DrawString(total.ToString("N0"), UITheme.FontTitle, Brushes.Black, centerValRect, sf);
                g.DrawString(CenterTitle, UITheme.FontSmall, Brushes.Gray, centerTitleRect, sf);
            }

            // Draw Legend on the Right
            int legendX = chartX + chartDiameter + 16;
            int legendW = Math.Max(Width - legendX - padding, 100);
            int legendY = padding + 6;
            int rowHeight = Math.Max(26, (Height - (padding * 2) - 12) / Math.Max(items.Count, 1));
            if (rowHeight > 34) rowHeight = 34;

            colorIdx = 0;
            for (int i = 0; i < items.Count; i++)
            {
                var kvp = items[i];
                Color itemColor = _palette[colorIdx % _palette.Count];
                float pct = (float)kvp.Value / total * 100f;
                int itemY = legendY + (i * rowHeight);

                if (itemY + rowHeight > Height) break; // prevent overflowing vertically

                string displayKey = LanguageService.TranslateField(kvp.Key);
                var fullRowRect = new Rectangle(legendX - 4, itemY, legendW + 8, rowHeight);
                _hitRegions.Add((fullRowRect, kvp.Key, displayKey));

                // Hiệu ứng tương tác hover nhẹ khi rê chuột qua dòng chuyên ngành
                if (i == _hoveredIndex)
                {
                    using var hoverBrush = new SolidBrush(Color.FromArgb(241, 245, 249));
                    using var hoverPen = new Pen(Color.FromArgb(203, 213, 225), 1);
                    using var hoverPath = new GraphicsPath();
                    hoverPath.AddRectangle(fullRowRect);
                    g.FillPath(hoverBrush, hoverPath);
                    g.DrawPath(hoverPen, hoverPath);
                }

                // 1. Color Pill / Bullet
                var bulletRect = new Rectangle(legendX, itemY + (rowHeight - 12) / 2, 12, 12);
                using (var bulletBrush = new SolidBrush(itemColor))
                {
                    g.FillEllipse(bulletBrush, bulletRect);
                }

                // 2. Count & Percentage (Right-aligned in legend, dynamically measured)
                string statStr = $"{kvp.Value} ({pct:0.0}%)";
                var statSize = g.MeasureString(statStr, UITheme.FontBodyBold);
                int statW = (int)Math.Ceiling(statSize.Width) + 8;
                var statRect = new Rectangle(legendX + legendW - statW, itemY, statW, rowHeight);
                using (var sfStat = new StringFormat { Alignment = StringAlignment.Far, LineAlignment = StringAlignment.Center, FormatFlags = StringFormatFlags.NoWrap })
                {
                    g.DrawString(statStr, UITheme.FontBodyBold, Brushes.Black, statRect, sfStat);
                }

                // 3. Category Name (Between bullet and stat, auto-fit font to eliminate clipping)
                int textX = legendX + 18;
                int textW = Math.Max(legendW - 18 - statW - 4, 60);
                var textRect = new Rectangle(textX, itemY, textW, rowHeight);
                using (var sfText = new StringFormat
                {
                    Alignment = StringAlignment.Near,
                    LineAlignment = StringAlignment.Center,
                    Trimming = StringTrimming.EllipsisCharacter,
                    FormatFlags = StringFormatFlags.NoWrap,
                    HotkeyPrefix = System.Drawing.Text.HotkeyPrefix.None
                })
                {
                    Font itemFont = (i == _hoveredIndex) ? UITheme.FontBodyBold : UITheme.FontBody;
                    bool fontCreated = false;
                    var measuredSize = g.MeasureString(displayKey, itemFont, new PointF(0, 0), sfText);
                    if (measuredSize.Width > textW && textW > 40)
                    {
                        float scaled = Math.Max(8.0f, itemFont.Size * (textW / measuredSize.Width));
                        itemFont = new Font(itemFont.FontFamily, scaled, itemFont.Style);
                        fontCreated = true;
                    }

                    try
                    {
                        g.DrawString(displayKey, itemFont, Brushes.Black, textRect, sfText);
                    }
                    finally
                    {
                        if (fontCreated) itemFont.Dispose();
                    }
                }

                colorIdx++;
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
                            ? $"Click to view manuscripts in field: {item.DisplayName}"
                            : $"Nhấp chuột để lọc danh sách bản thảo chuyên ngành: {item.DisplayName}";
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
                    OnCategoryClicked?.Invoke(_hitRegions[i].Key);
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
    }
}
