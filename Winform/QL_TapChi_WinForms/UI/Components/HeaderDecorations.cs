using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public class JournalBadgePanel : Panel
    {
        private static Bitmap? _cachedLogo;
        private static bool _logoSearched;

        public JournalBadgePanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        private static Bitmap? GetLogo()
        {
            if (_logoSearched) return _cachedLogo;
            _logoSearched = true;
            try
            {
                string[] roots =
                {
                    AppDomain.CurrentDomain.BaseDirectory,
                    Directory.GetCurrentDirectory(),
                    @"c:\Users\ADMIN\Desktop\KLCN_WF"
                };
                foreach (var root in roots)
                {
                    if (string.IsNullOrWhiteSpace(root)) continue;
                    var dir = new DirectoryInfo(root);
                    for (int depth = 0; depth < 6 && dir != null; depth++, dir = dir.Parent)
                    {
                        string candidate = Path.Combine(dir.FullName, "Resources", "huit_logo.png");
                        if (File.Exists(candidate))
                        {
                            using var stream = new MemoryStream(File.ReadAllBytes(candidate));
                            using var img = Image.FromStream(stream);
                            _cachedLogo = new Bitmap(img);
                            return _cachedLogo;
                        }
                    }
                }
            }
            catch
            {
            }
            return null;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;
            e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            int size = Math.Min(Width, Height) - 4;
            if (size < 10) return;
            int x = (Width - size) / 2;
            int y = (Height - size) / 2;
            var circleRect = new Rectangle(x, y, size, size);

            using (var brush = new SolidBrush(Color.White))
            {
                e.Graphics.FillEllipse(brush, circleRect);
            }

            var logo = GetLogo();
            if (logo != null)
            {
                var state = e.Graphics.Save();
                using var clipPath = new GraphicsPath();
                clipPath.AddEllipse(circleRect);
                e.Graphics.SetClip(clipPath);
                int pad = 2;
                e.Graphics.DrawImage(logo, x + pad, y + pad, size - pad * 2, size - pad * 2);
                e.Graphics.Restore(state);
            }
            else
            {
                using var font = new Font("Segoe UI", 10F, FontStyle.Bold);
                TextRenderer.DrawText(e.Graphics, "HUIT", font, circleRect, UITheme.PrimaryDark, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }

            using (var pen = new Pen(Color.FromArgb(186, 230, 253), 2F))
            {
                e.Graphics.DrawEllipse(pen, circleRect);
            }
        }
    }

    public class HeaderAvatarPanel : Panel
    {
        public HeaderAvatarPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;

            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int size = Math.Min(Width, Height) - 6;
            if (size < 12) return;
            int x = (Width - size) / 2;
            int y = (Height - size) / 2;
            var rect = new Rectangle(x, y, size, size);

            using (var fill = new SolidBrush(Color.FromArgb(2, 132, 199)))
            {
                e.Graphics.FillEllipse(fill, rect);
            }
            using (var ring = new Pen(Color.FromArgb(224, 242, 254), 2F))
            {
                e.Graphics.DrawEllipse(ring, rect);
            }
            using (var font = new Font("Segoe UI", 11F, FontStyle.Bold))
            {
                TextRenderer.DrawText(e.Graphics, "B", font, rect, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }
    }
}
