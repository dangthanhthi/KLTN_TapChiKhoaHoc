using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms
{
    public partial class FrmChiTietBaiBao
    {
        private static void ApplyPrimaryStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.FromArgb(29, 161, 242);
            btn.HoverColor = Color.FromArgb(13, 141, 220);
            btn.PressedColor = Color.FromArgb(10, 116, 183);
            btn.BorderColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = UITheme.FontBodyBold;
        }

        private static void ApplySecondaryStyle(ModernButton btn)
        {
            UITheme.ApplySecondaryButton(btn);
            btn.UseConfiguredColors = false;
            btn.Font = UITheme.FontBody;
        }

        private static void ApplyDangerStyle(ModernButton btn)
        {
            UITheme.ApplyDangerButton(btn);
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.FromArgb(220, 38, 38);
            btn.HoverColor = Color.FromArgb(185, 28, 28);
            btn.PressedColor = Color.FromArgb(153, 27, 27);
            btn.BorderColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = UITheme.FontBodyBold;
        }

        private static void ApplyWarningStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = System.Drawing.Color.White;
            btn.HoverColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryHover;
            btn.PressedColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.PrimaryPressed;
            btn.BorderColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btn.ForeColor = QL_TapChi_WinForms.UI.Styles.ButtonPalette.Primary;
            btn.Font = UITheme.FontBodyBold;
        }

        private static void ApplySkySoftStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.FromArgb(240, 249, 255);
            btn.HoverColor = Color.FromArgb(224, 242, 254);
            btn.PressedColor = Color.FromArgb(186, 230, 253);
            btn.BorderColor = Color.FromArgb(186, 230, 253);
            btn.ForeColor = Color.FromArgb(2, 132, 199);
            btn.Font = UITheme.FontBodyBold;
        }

        private static void ApplyDisabledStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = Color.FromArgb(241, 245, 249);
            btn.HoverColor = Color.FromArgb(241, 245, 249);
            btn.PressedColor = Color.FromArgb(241, 245, 249);
            btn.BorderColor = Color.FromArgb(203, 213, 225);
            btn.ForeColor = Color.FromArgb(148, 163, 184);
            btn.Font = UITheme.FontBody;
        }

        private readonly Label _englishAbstractHeading = new()
        {
            Name = "lblEnglishAbstract", AutoSize = true, Font = UITheme.FontBodyBold,
            ForeColor = UITheme.TextPrimary, UseMnemonic = false
        };
        private readonly TextBox _englishAbstract = new()
        {
            Name = "txtEnglishAbstract", Multiline = true, ReadOnly = true,
            ScrollBars = ScrollBars.Vertical, Height = 110, Font = UITheme.FontBody,
            BackColor = UITheme.AppBackground, ForeColor = UITheme.TextPrimary
        };
        private readonly Label _authorRevisionHeading = new()
        {
            Name = "lblAuthorRevisionHeading", AutoSize = true, Font = UITheme.FontBodyBold,
            ForeColor = UITheme.TextPrimary, UseMnemonic = false
        };
        private readonly TextBox _authorRevisionTextBox = new()
        {
            Name = "txtAuthorRevision", Multiline = true, ReadOnly = true,
            ScrollBars = ScrollBars.Vertical, Height = 95, Font = UITheme.FontBody,
            BackColor = Color.FromArgb(248, 250, 252), ForeColor = UITheme.TextPrimary
        };

        private readonly GroupBox _grpRevisionChecklist = new()
        {
            Name = "grpRevisionChecklist",
            Text = "Kiểm tra bản sửa",
            Font = UITheme.FontBodyBold,
            ForeColor = Color.FromArgb(30, 64, 175),
            Dock = DockStyle.Top,
            Padding = new Padding(14, 10, 14, 12),
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            Visible = false
        };

        private readonly CheckBox _chkPointByPoint = new()
        {
            Name = "chkPointByPoint",
            Text = "Tác giả đã nộp bản giải trình từng ý kiến phản biện",
            Font = UITheme.FontBody,
            ForeColor = UITheme.TextPrimary,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(4, 3, 4, 3)
        };

        private readonly CheckBox _chkTrackChanges = new()
        {
            Name = "chkTrackChanges",
            Text = "Bản sửa đã đánh dấu các chỗ thay đổi",
            Font = UITheme.FontBody,
            ForeColor = UITheme.TextPrimary,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(4, 3, 4, 3)
        };

        private readonly CheckBox _chkAcademicQuality = new()
        {
            Name = "chkAcademicQuality",
            Text = "Các ý kiến cốt lõi của chuyên gia phản biện đã được chỉnh sửa thỏa đáng",
            Font = UITheme.FontBody,
            ForeColor = UITheme.TextPrimary,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(4, 3, 4, 3)
        };

        private readonly CheckBox _chkFormatting = new()
        {
            Name = "chkFormatting",
            Text = "Bản thảo tuân thủ đúng định dạng, trích dẫn chuẩn APA/IEEE của Tạp chí HUIT",
            Font = UITheme.FontBody,
            ForeColor = UITheme.TextPrimary,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(4, 3, 4, 3)
        };

        private readonly Label _lblChecklistStatus = new()
        {
            Name = "lblChecklistStatus",
            Text = "Đang kiểm tra (0/4 tiêu chí). Biên tập viên cần xác nhận trước khi duyệt tiếp.",
            Font = UITheme.FontBodyBold,
            ForeColor = UITheme.TextPrimary,
            AutoSize = true,
            Dock = DockStyle.Top,
            Padding = new Padding(4, 6, 4, 2)
        };

        private void BuildRevisionChecklistLayout()
        {
            _grpRevisionChecklist.Controls.Clear();
            var flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                Padding = new Padding(4)
            };

            var chks = new CheckBox[] { _chkPointByPoint, _chkTrackChanges, _chkAcademicQuality, _chkFormatting };
            foreach (var chk in chks)
            {
                chk.CheckedChanged += (_, _) => UpdateChecklistStatus();
                flow.Controls.Add(chk);
            }
            flow.Controls.Add(_lblChecklistStatus);
            _grpRevisionChecklist.Controls.Add(flow);
        }

        private void UpdateChecklistStatus()
        {
            bool allChecked = _chkPointByPoint.Checked && _chkTrackChanges.Checked && _chkAcademicQuality.Checked && _chkFormatting.Checked;
            bool isEn = LanguageService.CurrentLanguage == "en";
            int activeRound = Math.Max(GetCurrentRound(), GetFileRound());
            if (allChecked)
            {
                _lblChecklistStatus.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                _lblChecklistStatus.Text = isEn
                    ? $"All revision criteria verified for Round {activeRound}."
                    : $"Đã đạt toàn bộ tiêu chí kiểm tra sửa đổi Vòng {activeRound}!";
            }
            else
            {
                int count = (_chkPointByPoint.Checked ? 1 : 0) + (_chkTrackChanges.Checked ? 1 : 0) + (_chkAcademicQuality.Checked ? 1 : 0) + (_chkFormatting.Checked ? 1 : 0);
                _lblChecklistStatus.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
                _lblChecklistStatus.Text = isEn
                    ? $"Verification in progress ({count}/4 checked). Confirm criteria before proceeding."
                    : $"Đang kiểm tra ({count}/4 tiêu chí). Biên tập viên cần xác nhận trước khi duyệt tiếp.";
            }
        }

        private void BuildScrollableContentLayout()
        {
            BuildRevisionChecklistLayout();
            tabContent.Padding = Padding.Empty;
            tabContent.AutoScroll = true;
            var body = new TableLayoutPanel { Name = "contentBody", ColumnCount = 1, Padding = new Padding(24), AutoSize = false };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            int btnH = Math.Max(40, (int)Math.Round(40 * DeviceDpi / 96f));
            var actions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel
            {
                AutoSize = true,
                WrapContents = true,
                Dock = DockStyle.Top,
                Margin = new Padding(0, 0, 0, 8),
                Padding = Padding.Empty
            };

            foreach (var button in new Control?[] { btnPreviewFile, btnDownloadFile, btnUploadNewRevision, _btnPlagTab1 })
            {
                if (button == null) continue;
                button.Dock = DockStyle.None;
                button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                button.Margin = new Padding(0, 0, 10, 8);
                if (button is ModernButton mb)
                {
                    mb.Height = btnH;
                    mb.Padding = new Padding(14, 0, 14, 0);
                    mb.Font = UITheme.FontBody;
                }
                actions.Controls.Add(button);
            }

            if (btnPreviewFile != null) ApplySecondaryStyle(btnPreviewFile);
            if (btnDownloadFile != null) ApplySecondaryStyle(btnDownloadFile);
            if (btnUploadNewRevision != null) ApplySecondaryStyle(btnUploadNewRevision);
            if (_btnPlagTab1 != null) ApplySecondaryStyle(_btnPlagTab1);

            lblAbstractHead.Font = UITheme.FontBodyBold;
            lblAbstractHead.ForeColor = UITheme.TextPrimary;

            txtAbstract.Multiline = true;
            txtAbstract.ScrollBars = ScrollBars.Vertical;
            txtAbstract.Height = 110;
            txtAbstract.Font = UITheme.FontBody;
            txtAbstract.BackColor = UITheme.AppBackground;
            txtAbstract.ForeColor = UITheme.TextPrimary;

            lblKwHead.Font = UITheme.FontBodyBold;
            lblKwHead.ForeColor = UITheme.TextPrimary;

            txtKeywords.Font = UITheme.FontBody;
            txtKeywords.Height = 34;
            txtKeywords.BackColor = UITheme.AppBackground;
            txtKeywords.ForeColor = UITheme.TextPrimary;

            lblFilesHead.Font = UITheme.FontBodyBold;
            lblFilesHead.ForeColor = UITheme.TextPrimary;

            dgvFiles.Height = 220;

            foreach (var control in new Control[] {
                lblFilesHead, actions, dgvFiles,
                lblAbstractHead, txtAbstract,
                _englishAbstractHeading, _englishAbstract,
                lblKwHead, txtKeywords,
                _authorRevisionHeading, _authorRevisionTextBox,
                _grpRevisionChecklist })
            {
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                control.Dock = DockStyle.Top;
                control.Margin = new Padding(0, 0, 0, 10);
                body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                body.Controls.Add(control, 0, body.RowCount++);
            }

            tabContent.Controls.Add(body);

            bool arranging = false;
            void Arrange()
            {
                if (arranging) return;
                arranging = true;
                body.Width = Math.Max(100, tabContent.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
                body.Height = body.GetPreferredSize(new Size(body.Width, 0)).Height;
                arranging = false;
            }
            tabContent.ClientSizeChanged += (_, _) => Arrange();
            tabContent.Enter += (_, _) => Arrange();
            foreach (Control button in actions.Controls)
            {
                button.VisibleChanged += (_, _) => Arrange();
                button.TextChanged += (_, _) => Arrange();
            }
            Arrange();
            UpdateFileSelectionState();
        }

        private void BuildScrollablePublicationLayout()
        {
            tabPublish.AutoScroll = true;
            tabPublish.Padding = Padding.Empty;
            var body = new TableLayoutPanel
            {
                Name = "publicationBody", AutoSize = false,
                AutoSizeMode = AutoSizeMode.GrowAndShrink, ColumnCount = 1,
                Padding = new Padding(24), Margin = Padding.Empty
            };
            body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            lblPubTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPubTitle.ForeColor = UITheme.TextPrimary;

            lblIssueSelect.Font = UITheme.FontBodyBold;
            lblIssueSelect.ForeColor = Color.FromArgb(51, 65, 85);

            cboIssues.Font = UITheme.FontBody;
            cboIssues.DropDownWidth = 520;
            cboIssues.Height = 34;

            var issueName = new Label
            {
                Name = "selectedIssueFullName", AutoSize = true, Dock = DockStyle.Top,
                ForeColor = UITheme.TextSecondary, Font = UITheme.FontBody,
                UseMnemonic = false, Margin = new Padding(0, 4, 0, 16)
            };
            void UpdateIssueName() => issueName.Text = cboIssues.SelectedItem == null ? "" : cboIssues.GetItemText(cboIssues.SelectedItem);
            cboIssues.SelectedIndexChanged += (_, _) => UpdateIssueName();
            cboIssues.TextChanged += (_, _) => UpdateIssueName();

            lblPageStart.Font = UITheme.FontBodyBold;
            lblPageStart.ForeColor = Color.FromArgb(51, 65, 85);

            numPageStart.Font = UITheme.FontBody;
            numPageStart.Height = 32;
            numPageStart.Width = 180;
            numPageStart.Dock = DockStyle.None;

            lblPageEnd.Font = UITheme.FontBodyBold;
            lblPageEnd.ForeColor = Color.FromArgb(51, 65, 85);

            numPageEnd.Font = UITheme.FontBody;
            numPageEnd.Height = 32;
            numPageEnd.Width = 180;
            numPageEnd.Dock = DockStyle.None;

            lblDoiInput.Font = UITheme.FontBodyBold;
            lblDoiInput.ForeColor = Color.FromArgb(51, 65, 85);

            txtDoi.Font = UITheme.FontBody;
            txtDoi.Height = 32;

            btnPublish.Height = Math.Max(40, (int)Math.Round(40 * DeviceDpi / 96f));
            btnPublish.Padding = new Padding(16, 0, 16, 0);
            btnPublish.Dock = DockStyle.None;
            btnPublish.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            ApplyPrimaryStyle(btnPublish);

            foreach (var control in new Control[] { lblPubTitle, lblIssueSelect, cboIssues, issueName,
                lblPageStart, numPageStart, lblPageEnd, numPageEnd, lblDoiInput, txtDoi, btnPublish })
            {
                control.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                control.Dock = DockStyle.Top;
                control.Margin = new Padding(0, 0, 0, control is Label ? 6 : 16);
                if (control is Label label) label.AutoSize = true;
                body.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                body.Controls.Add(control, 0, body.RowCount++);
            }

            tabPublish.Controls.Add(body);
            bool arranging = false;
            void FitBody()
            {
                if (arranging) return;
                arranging = true;
                body.Width = Math.Max(100, tabPublish.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
                issueName.MaximumSize = new Size(Math.Max(1, body.Width - body.Padding.Horizontal), 0);
                body.Height = body.GetPreferredSize(new Size(body.Width, 0)).Height;
                arranging = false;
            }
            issueName.TextChanged += (_, _) => FitBody();
            body.FontChanged += (_, _) => FitBody();
            btnPublish.VisibleChanged += (_, _) => FitBody();
            tabPublish.ClientSizeChanged += (_, _) => FitBody();
            tabPublish.Enter += (_, _) => FitBody();
            FitBody();
            UpdateIssueName();
        }

        private readonly ToolTip _authorToolTip = new ToolTip { ShowAlways = true, AutoPopDelay = 12000 };

        private void BuildHeaderLayout()
        {
            pnlTop.SuspendLayout();
            pnlTop.Controls.Clear();
            pnlTop.AutoSize = true;
            pnlTop.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlTop.Padding = new Padding(24, 14, 24, 14);

            var flpStatusMeta = new FlowLayoutPanel
            {
                Name = "flpStatusMeta",
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                WrapContents = true,
                Margin = new Padding(0, 0, 0, 8),
                Padding = Padding.Empty
            };

            lblStatusBadge.Dock = DockStyle.None;
            lblStatusBadge.AutoSize = true;
            lblStatusBadge.Margin = new Padding(0, 0, 12, 0);
            lblStatusBadge.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblStatusBadge.Padding = new Padding(10, 4, 10, 4);

            lblCode.Dock = DockStyle.None;
            lblCode.AutoSize = true;
            lblCode.Margin = new Padding(0, 4, 16, 0);
            lblCode.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCode.ForeColor = Color.FromArgb(30, 41, 59);

            lblCategory.Dock = DockStyle.None;
            lblCategory.AutoSize = true;
            lblCategory.Margin = new Padding(0, 4, 16, 0);
            lblCategory.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblCategory.ForeColor = Color.FromArgb(71, 85, 105);

            lblDoi.Dock = DockStyle.None;
            lblDoi.AutoSize = true;
            lblDoi.Margin = new Padding(0, 4, 0, 0);
            lblDoi.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblDoi.ForeColor = Color.FromArgb(71, 85, 105);

            flpStatusMeta.Controls.AddRange(new Control[] { lblStatusBadge, lblCode, lblCategory, lblDoi });

            var table = new TableLayoutPanel
            {
                Name = "headerTable",
                ColumnCount = 1,
                Dock = DockStyle.Top,
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

            lblTitleVn.Dock = DockStyle.Top;
            lblTitleVn.AutoSize = true;
            lblTitleVn.Margin = new Padding(0, 0, 0, 4);
            lblTitleVn.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            lblTitleVn.ForeColor = Color.FromArgb(15, 23, 42);

            lblTitleEn.Dock = DockStyle.Top;
            lblTitleEn.AutoSize = true;
            lblTitleEn.Margin = new Padding(0, 0, 0, 6);
            lblTitleEn.Font = new Font("Segoe UI", 11F, FontStyle.Italic);
            lblTitleEn.ForeColor = Color.FromArgb(100, 116, 139);

            lblAuthor.Dock = DockStyle.Top;
            lblAuthor.AutoSize = true;
            lblAuthor.Margin = new Padding(0, 0, 0, 2);
            lblAuthor.ForeColor = Color.FromArgb(51, 65, 85);
            lblAuthor.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            lblAuthor.Cursor = Cursors.Hand;

            table.Controls.Add(flpStatusMeta, 0, 0);
            table.Controls.Add(lblTitleVn, 0, 1);
            table.Controls.Add(lblTitleEn, 0, 2);
            table.Controls.Add(lblAuthor, 0, 3);

            pnlTop.Controls.Add(table);
            pnlTop.ResumeLayout(true);

            void UpdateHeaderWrapWidth()
            {
                int available = Math.Max(200, pnlTop.ClientSize.Width - pnlTop.Padding.Horizontal);
                lblTitleVn.MaximumSize = new Size(available, DPx(64));
                lblTitleEn.MaximumSize = new Size(available, DPx(28));
                lblAuthor.MaximumSize = new Size(available, DPx(30));
            }

            pnlTop.ClientSizeChanged += (_, _) => UpdateHeaderWrapWidth();
            UpdateHeaderWrapWidth();
        }

        private void BuildReviewTopLayout()
        {
            if (pnlReviewTop == null) return;

            var actions = new QL_TapChi_WinForms.UI.Components.RightAlignedFlowLayoutPanel
            {
                Name = "reviewActions", Margin = Padding.Empty
            };
            foreach (var button in new Button?[] { _btnCompareReviews, btnAssignPbTab, btnViewScore })
            {
                if (button == null) continue;
                button.Dock = DockStyle.None;
                button.Margin = new Padding(0, 0, 10, 6);
                actions.Controls.Add(button);
            }
            if (btnAssignPbTab != null) ApplyPrimaryStyle(btnAssignPbTab);
            if (btnViewScore != null) ApplySecondaryStyle(btnViewScore);
            if (_btnCompareReviews != null) ApplySecondaryStyle(_btnCompareReviews);
            lblReviewList.Font = UITheme.FontBodyBold;
            lblReviewList.TextAlign = ContentAlignment.MiddleLeft;
            EditorialLayout.ConfigureToolbar(pnlReviewTop, lblReviewList, actions);
        }

        private void ArrangeReviewTopButtons()
        {
            if (pnlReviewTop == null || pnlReviewTop.IsDisposed) return;
            pnlReviewTop.PerformLayout();
        }

        private void UpdateReviewerSelectionState() => BeginReadSelectedEvaluation();
        private void UpdateFileSelectionState() => ApplyFileActions();
    }
}
