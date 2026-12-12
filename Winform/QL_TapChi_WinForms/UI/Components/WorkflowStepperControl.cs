using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Components
{
    public partial class WorkflowStepperControl : UserControl
    {
        private static string[] Stages = GetDefaultStages();

        private static string[] GetDefaultStages()
        {
            bool isEn = Services.LanguageService.CurrentLanguage == "en";
            return isEn ? new[]
            {
                "1. Initial",
                "2. Review",
                "3. Revision",
                "4. Decision",
                "5. Editing",
                "6. Publish"
            } : new[]
            {
                "1. Sơ duyệt",
                "2. Phản biện",
                "3. Chỉnh sửa",
                "4. Quyết định",
                "5. Chế bản",
                "6. Xuất bản"
            };
        }

        static WorkflowStepperControl()
        {
            UpdateStagesForLanguage();
            Services.LanguageService.OnLanguageChanged += UpdateStagesForLanguage;
        }

        private static void UpdateStagesForLanguage()
        {
            Stages = GetDefaultStages();
        }

        private string _currentStatus = "Chờ sơ duyệt";

        public string CurrentStatus
        {
            get => _currentStatus;
            set
            {
                _currentStatus = value;
                Invalidate();
            }
        }

        private readonly Action _langHandler;

        public WorkflowStepperControl()
        {
            InitializeComponent();
            SetStyle(ControlStyles.ResizeRedraw | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint, true);
            UpdateStyles();
            DoubleBuffered = true;
            Height = 100;
            MinimumSize = new Size(0, 100);
            BackColor = Color.FromArgb(248, 250, 252);
            Padding = new Padding(16, 10, 16, 14);
            _langHandler = () => Invalidate();
            Services.LanguageService.OnLanguageChanged += _langHandler;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                Services.LanguageService.OnLanguageChanged -= _langHandler;
            }
            components?.Dispose();
            base.Dispose(disposing);
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            Invalidate();
        }

        public static int GetCurrentStageIndex(string? status)
        {
            if (string.IsNullOrWhiteSpace(status)) return -1;
            return status.Trim() switch
            {
                "Chờ sơ duyệt" or "Chờ sửa hình thức" or "Đang sơ duyệt" or "Mới nộp"
                    or "Initial Review" or "Format Revision"
                    or "Awaiting Screening" or "Awaiting Formal Revision" or "Under Screening" => 0,

                "Đang phản biện" or "Chờ phản biện" or "Chờ phân công" or "Trong hàng đợi"
                    or "HangDoiCanKiet" or "Cần bổ sung phản biện" or "Cạn kiệt hàng đợi"
                    or "Under Review" or "Awaiting Review" or "Reviewing" or "In Queue" or "Queued"
                    or "Queue Exhausted" or "Additional Reviewer Needed" => 1,

                "Chờ chỉnh sửa" or "Chờ nộp bản sửa" or "Yêu cầu chỉnh sửa"
                    or "Đã gửi bản sửa" or "Đã nộp bản sửa" or "Bản sửa đã gửi"
                    or "Revisions" or "Revisions Pending" or "Revision Submitted"
                    or "Revised Manuscript Submitted" or "Revised Manuscript"
                    or "Awaiting Revision" or "Awaiting Author Revision" => 2,

                "Chờ quyết định" or "Đã chấp nhận" or "Chấp nhận đăng" or "Chấp nhận"
                    or "Awaiting Decision" or "Pending Decision" or "Decision Pending" or "Accepted" => 3,

                "Đang chế bản" or "Bản in thử" or "Duyệt in thử" or "Đang biên tập"
                    or "Copyediting" or "Typesetting" or "Galley Proof" or "Proof" or "Proof Approval"
                    or "In Typesetting" or "In Editing" or "In Editorial" => 4,

                "Chờ xuất bản" or "Chờ duyệt xuất bản" or "Đã xuất bản" or "Sẵn sàng xuất bản"
                    or "Chờ phát hành" or "Chờ duyệt phát hành" or "Đã phát hành" or "Đã duyệt phát hành"
                    or "Đang lên số" or "Đang chuẩn bị số phát hành" or "In Preparation"
                    or "Awaiting Publication" or "Awaiting Issue Approval" or "Published"
                    or "Pending Publication" or "Pending Publication Approval"
                    or "Ready to Publish" or "Ready for Publication" => 5,

                _ => -1
            };
        }

        private int GetCurrentStageIndex() => GetCurrentStageIndex(_currentStatus);

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            var g = e.Graphics;
            g.Clear(BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var borderPen = new Pen(UITheme.BorderColor))
            {
                g.DrawRectangle(borderPen, bounds);
            }

            int activeIdx = GetCurrentStageIndex();
            int stepCount = Stages.Length;
            int stepWidth = Width / stepCount;

            // Vẽ đường nối các bước quy trình
            int lineY = 24;
            using (var linePen = new Pen(Color.FromArgb(226, 232, 240), 2))
            {
                g.DrawLine(linePen, stepWidth / 2, lineY, Width - (stepWidth / 2), lineY);
            }

            for (int i = 0; i < stepCount; i++)
            {
                int centerX = (i * stepWidth) + (stepWidth / 2);
                int centerY = lineY;
                int dotSize = 24;
                var dotRect = new Rectangle(centerX - (dotSize / 2), centerY - (dotSize / 2), dotSize, dotSize);

                Color dotColor;
                Color textColor;
                string symbol = (i + 1).ToString();

                if (i < activeIdx)
                {
                    dotColor = UITheme.TextSecondary;
                    textColor = UITheme.TextSecondary;
                    symbol = (i + 1).ToString();
                }
                else if (i == activeIdx)
                {
                    dotColor = UITheme.Primary;
                    textColor = UITheme.Primary;

                    // Vòng tròn hiệu ứng viền ngoài
                    using (var ringBrush = new SolidBrush(Color.FromArgb(40, dotColor)))
                    {
                        g.FillEllipse(ringBrush, dotRect.X - 4, dotRect.Y - 4, dotSize + 8, dotSize + 8);
                    }
                }
                else
                {
                    dotColor = Color.FromArgb(203, 213, 225);
                    textColor = UITheme.TextSecondary;
                }

                // Fill dot
                using (var brush = new SolidBrush(dotColor))
                {
                    g.FillEllipse(brush, dotRect);
                }

                // Biểu tượng đánh dấu bên trong nút bước
                using (var brush = new SolidBrush(Color.White))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                {
                    g.DrawString(symbol, UITheme.FontSmallBold, brush, dotRect, sf);
                }

                // Stage Title text below
                int labelTop = centerY + 18;
                int bottomInset = Math.Max(Padding.Bottom, (int)Math.Ceiling(10 * DeviceDpi / 96f));
                int labelHeight = Math.Max(0, ClientSize.Height - labelTop - bottomInset);
                var labelRect = new Rectangle(i * stepWidth, labelTop, stepWidth, labelHeight);
                using (var brush = new SolidBrush(textColor))
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Near })
                {
                    Font stageFont = (i == activeIdx) ? UITheme.FontSmallBold : UITheme.FontSmall;
                    g.DrawString(Stages[i], stageFont, brush, labelRect, sf);
                }
            }
        }
    }
}
