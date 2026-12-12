using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public class ModernButton : Button
    {
        private Color _normalColor = UITheme.PrimaryDark;
        private Color _hoverColor = Color.FromArgb(45, 80, 125);
        private Color _pressedColor = Color.FromArgb(30, 60, 100);
        private Color _borderColor = Color.Transparent;
        private int _borderRadius = 5;
        private bool _isHovered = false;
        private bool _isPressed = false;

        internal bool? ChoiceSelected { get; set; }
        public bool UseConfiguredColors { get; set; }

        public Color NormalColor
        {
            get => _normalColor;
            set { _normalColor = value; Invalidate(); }
        }

        public Color HoverColor
        {
            get => _hoverColor;
            set { _hoverColor = value; Invalidate(); }
        }

        public Color PressedColor
        {
            get => _pressedColor;
            set { _pressedColor = value; Invalidate(); }
        }

        public Color BorderColor
        {
            get => _borderColor;
            set { _borderColor = value; Invalidate(); }
        }

        public int BorderRadius
        {
            get => _borderRadius;
            set { _borderRadius = Math.Max(0, value); Invalidate(); }
        }

        public override Color ForeColor
        {
            get => base.ForeColor;
            set
            {
                base.ForeColor = value;
                if ((value.R > 180 && value.G < 100 && value.B < 100) && _normalColor == UITheme.Primary)
                {
                    _normalColor = Color.FromArgb(254, 242, 242);
                    _hoverColor = Color.FromArgb(254, 226, 226);
                    _pressedColor = Color.FromArgb(254, 202, 202);
                    _borderColor = Color.FromArgb(254, 202, 202);
                }
                Invalidate();
            }
        }

        public ModernButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.Transparent;
            ForeColor = Color.White;
            Font = UITheme.FontBodyBold;
            Cursor = Cursors.Hand;
            Size = new Size(130, 40);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(16, 0, 16, 0);

            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);

            MouseEnter += (s, e) => { _isHovered = true; Invalidate(); };
            MouseLeave += (s, e) => { _isHovered = false; _isPressed = false; Invalidate(); };
            MouseDown += (s, e) => { _isPressed = true; Invalidate(); };
            MouseUp += (s, e) => { _isPressed = false; Invalidate(); };
            GotFocus += (s, e) => Invalidate();
            LostFocus += (s, e) => Invalidate();
        }

        private bool _settingBoldFont;
        protected override void OnFontChanged(EventArgs e)
        {
            if (!_settingBoldFont && !Font.Bold)
            {
                _settingBoldFont = true;
                try { Font = new Font(Font, Font.Style | FontStyle.Bold); }
                finally { _settingBoldFont = false; }
            }
            base.OnFontChanged(e);
        }

        private Color GetParentBackgroundColor()
        {
            Control? p = Parent;
            while (p != null)
            {
                if (p.BackColor != Color.Transparent && p.BackColor.A == 255)
                    return p.BackColor;
                p = p.Parent;
            }
            return Color.White;
        }

        protected override void OnPaintBackground(PaintEventArgs pevent)
        {
            Color parentBg = GetParentBackgroundColor();
            using var brush = new SolidBrush(parentBg);
            pevent.Graphics.Clear(parentBg);
        }

        private bool IsCloseAction => Text == "Đóng" || Text.StartsWith("Đóng (") || Text == "Đóng đối chiếu" || Text == "Close";

        public override Size GetPreferredSize(Size proposedSize)
        {
            var measured = TextRenderer.MeasureText(Text ?? string.Empty, Font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            int horizontalPadding = Math.Max(Padding.Horizontal, (int)Math.Round(24 * DeviceDpi / 96f));
            int verticalPadding = Math.Max(Padding.Vertical, (int)Math.Round(10 * DeviceDpi / 96f));
            int targetWidth = Math.Max((int)Math.Round(80 * DeviceDpi / 96f), measured.Width + horizontalPadding);
            int targetHeight = Math.Max((int)Math.Round(40 * DeviceDpi / 96f), measured.Height + verticalPadding);
            if (Height > targetHeight && !AutoSize)
            {
                targetHeight = Height;
            }
            if (IsCloseAction)
            {
                targetWidth = Math.Max(targetWidth, (int)Math.Round(100 * DeviceDpi / 96f));
                targetHeight = Math.Max(targetHeight, (int)Math.Round(40 * DeviceDpi / 96f));
            }
            return new Size(targetWidth, targetHeight);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color parentBg = GetParentBackgroundColor();
            using (var bgBrush = new SolidBrush(parentBg))
            {
                g.Clear(parentBg);
            }

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            Color normal = _normalColor;
            Color hover = _hoverColor;
            Color pressed = _pressedColor;
            Color border = _borderColor;
            Color textColor;

            var colors = UseConfiguredColors && Enabled
                ? new ButtonPalette.Colors(normal, hover, pressed, ForeColor, border)
                : ButtonPalette.Resolve(normal, Enabled,
                    DialogResult == DialogResult.Cancel || ButtonPalette.IsDismiss(Text), ChoiceSelected);
            if (!UseConfiguredColors) colors = ButtonPalette.Display(colors,DialogResult==DialogResult.Cancel||ButtonPalette.IsDismiss(Text),ChoiceSelected);
            normal = colors.Fill; hover = colors.Hover; pressed = colors.Pressed;
            border = colors.Border; textColor = colors.Ink;

            Color fill = _isPressed ? pressed : (_isHovered ? hover : normal);

            if (_borderRadius > 0)
            {
                using var path = UITheme.CreateRoundedRectangle(rect, _borderRadius);
                using var brush = new SolidBrush(fill);
                g.FillPath(brush, path);

                if (border != Color.Transparent)
                {
                    using var pen = new Pen(border, 1);
                    g.DrawPath(pen, path);
                }

                if (Focused && Enabled)
                {
                    using var focusPen = new Pen(Color.FromArgb(147, 197, 253), 1.5f);
                    var focusRect = new Rectangle(rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
                    using var focusPath = UITheme.CreateRoundedRectangle(focusRect, Math.Max(2, _borderRadius - 1));
                    g.DrawPath(focusPen, focusPath);
                }
            }
            else
            {
                using var brush = new SolidBrush(fill);
                g.FillRectangle(brush, rect);

                if (border != Color.Transparent)
                {
                    using var pen = new Pen(border, 1);
                    g.DrawRectangle(pen, rect);
                }

                if (Focused && Enabled)
                {
                    using var focusPen = new Pen(Color.FromArgb(147, 197, 253), 1.5f);
                    g.DrawRectangle(focusPen, rect.X + 2, rect.Y + 2, rect.Width - 4, rect.Height - 4);
                }
            }

            int inset = Math.Max(Padding.Left, (int)Math.Round(12 * DeviceDpi / 96f));
            TextRenderer.DrawText(g, Text, Font, new Rectangle(inset, 0, Math.Max(1, Width - inset * 2), Height), textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
        }
    }
}
