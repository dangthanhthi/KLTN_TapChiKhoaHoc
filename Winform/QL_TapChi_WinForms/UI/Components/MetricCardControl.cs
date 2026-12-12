using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public partial class MetricCardControl : UserControl
    {
        private string _title = "CHỈ SỐ";
        private string _value = "0";
        private string _subtext = "";
        private Color _accentColor = UITheme.PrimaryDark;
        private bool _showAccentBar = true;
        private bool _isHovered = false;
        private bool _isSelected = false;

        private float _titleFontSize = 11F;
        [System.ComponentModel.DefaultValue(11F)]
        public float TitleFontSize
        {
            get => _titleFontSize;
            set { _titleFontSize = Math.Clamp(value, 9F, 24F); Invalidate(); }
        }
        public float ValueFontSize { get; set; } = 25f;
        public Color ValueColor { get; set; } = ButtonPalette.Primary;
        public bool BoldTitle { get; set; } = true;
        public bool InlineValue { get; set; }

        public bool IsSelected
        {
            get => _isSelected;
            set { _isSelected = value; Invalidate(); }
        }

        public string Title
        {
            get => _title;
            set { _title = value; Invalidate(); }
        }

        public string Value
        {
            get => _value;
            set { _value = value; Invalidate(); }
        }

        public string Subtext
        {
            get => _subtext;
            set { _subtext = value; Invalidate(); }
        }

        public Color AccentColor
        {
            get => _accentColor;
            set { _accentColor = value; Invalidate(); }
        }

        public bool ShowAccentBar
        {
            get => _showAccentBar;
            set { _showAccentBar = value; Invalidate(); }
        }

        public MetricCardControl()
        {
            InitializeComponent();
            DoubleBuffered = true;
            Size = new Size(240, 104);
            BackColor = Color.White;
            Cursor = Cursors.Hand;
            Margin = new Padding(0, 0, 16, 0);

            MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            MouseLeave += (s, e) => { _isHovered = false; Invalidate(); };
            GotFocus += (s, e) => Invalidate();
            LostFocus += (s, e) => Invalidate();
        }

        public override Size GetPreferredSize(Size proposedSize)
        {
            int w = Math.Max((int)Math.Round(240 * DeviceDpi / 96f), Width);
            int h = Math.Max((int)Math.Round(104 * DeviceDpi / 96f), Height);
            return new Size(w, h);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96f);
            var g = e.Graphics;
            var rect = new Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1));
            using var fill = new SolidBrush(_isSelected ? UITheme.Sky100 : _isHovered ? UITheme.PrimaryLight : UITheme.CardBackground);
            g.FillRectangle(fill, rect);
            using var border = new Pen(_isSelected ? UITheme.PrimaryDark : UITheme.BorderColor, _isSelected ? 2 : 1);
            g.DrawRectangle(border, rect);
            if (_showAccentBar && _accentColor != Color.Transparent && _accentColor.A > 0)
            {
                using var accent = new SolidBrush(_accentColor);
                g.FillRectangle(accent, 0, 0, Px(4), Height);
            }
            int left = Px(16), width = Math.Max(1, Width - Px(32));
            var flags = TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis;
            using var titleFont = new Font("Segoe UI", TitleFontSize, BoldTitle ? FontStyle.Bold : FontStyle.Regular);
            if (InlineValue)
            {
                using var numberFont = new Font("Segoe UI", ValueFontSize, FontStyle.Bold);
                int numberWidth = TextRenderer.MeasureText(g, _value, numberFont).Width + Px(8);
                int labelWidth = Math.Max(1, width - numberWidth - Px(12));
                TextRenderer.DrawText(g, _title, titleFont, new Rectangle(left, Px(10), labelWidth, Math.Max(1, Height-Px(20))), UITheme.TextPrimary,
                    TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                TextRenderer.DrawText(g, _value, numberFont, new Rectangle(left+labelWidth+Px(12), Px(10), numberWidth, Math.Max(1, Height-Px(20))), ValueColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                if(Focused)ControlPaint.DrawFocusRectangle(g,Rectangle.Inflate(rect,-Px(3),-Px(3)));
                return;
            }
            int twoTitleLines = TextRenderer.MeasureText(g, "Ag\nAg", titleFont,
                new Size(width, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            int titleHeight = Math.Min(Math.Max(Px(40), twoTitleLines),
                TextRenderer.MeasureText(g, _title, titleFont, new Size(width, int.MaxValue), flags).Height);
            TextRenderer.DrawText(g, _title, titleFont, new Rectangle(left, Px(10), width, titleHeight), UITheme.TextSecondary, flags);
            bool hasSubtext = !string.IsNullOrWhiteSpace(_subtext);
            int subtextHeight = hasSubtext ? Math.Min(Px(36), TextRenderer.MeasureText(g, _subtext, UITheme.FontSmall, new Size(width, int.MaxValue), flags).Height) : 0;
            int valueTop = Px(10) + titleHeight + Px(4);
            int valueBottom = Height - Px(10) - (hasSubtext ? subtextHeight + Px(5) : 0);
            int availHeight = Math.Max(1, valueBottom - valueTop);

            float targetFontSize = _value.Length > 12 ? 13F : _value.Length > 7 ? 17F : ValueFontSize;
            using var baseFont = new Font("Segoe UI", targetFontSize, FontStyle.Bold);
            Size measuredNum = TextRenderer.MeasureText(g, _value, baseFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);

            Font drawFont = baseFont;
            Font? scaledFont = null;
            if (measuredNum.Height > availHeight && targetFontSize > 13F)
            {
                float adjustedSize = targetFontSize;
                while (adjustedSize > 12F && measuredNum.Height > availHeight)
                {
                    adjustedSize -= 1.5F;
                    scaledFont?.Dispose();
                    scaledFont = new Font("Segoe UI", adjustedSize, FontStyle.Bold);
                    measuredNum = TextRenderer.MeasureText(g, _value, scaledFont, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
                }
                drawFont = scaledFont ?? baseFont;
            }

            int drawHeight = measuredNum.Height;
            int drawY = valueTop + Math.Max(0, (availHeight - measuredNum.Height) / 2);
            var valueRect = new Rectangle(left, drawY, width, drawHeight);

            TextRenderer.DrawText(g, _value, drawFont, valueRect,
                ValueColor, TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);

            scaledFont?.Dispose();

            if (hasSubtext)
                TextRenderer.DrawText(g, _subtext, UITheme.FontSmall, new Rectangle(left, Height - Px(10) - subtextHeight, width, subtextHeight), UITheme.TextSecondary, flags);
            if (Focused) ControlPaint.DrawFocusRectangle(g, Rectangle.Inflate(rect, -Px(3), -Px(3)));
        }
    }
}
