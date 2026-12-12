using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcQuanLySoTapChi
    {
        private bool _advancedFiltersExpanded;

        private int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);

        private static void ApplyPrimaryStyle(ModernButton btn)
        {
            btn.UseConfiguredColors = true;
            btn.NormalColor = ButtonPalette.Primary;
            btn.HoverColor = ButtonPalette.PrimaryHover;
            btn.PressedColor = ButtonPalette.PrimaryPressed;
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
            btn.Font = UITheme.FontBody;
        }

        internal void ConfigureLayout()
        {
            txtSearch.Font = UITheme.FontBody;
            cboYear.Font = UITheme.FontBody;
            cboStatus.Font = UITheme.FontBody;
            lblYear.Font = UITheme.FontBody;
            lblStatus.Font = UITheme.FontBody;

            lblTitle.Font = UITheme.FontTitle;
            lblSelectedIssueHeading.Font = UITheme.FontBodyBold;
            lblIssueArticlesTitle.Font = UITheme.FontSection;

            ApplySecondaryStyle(btnRefresh);
            ApplySecondaryStyle(btnToggleFilters);
            ApplySecondaryStyle(btnResetFilter);
            ApplyPrimaryStyle(btnAdd);

            pnlAdvancedFilters.Visible = _advancedFiltersExpanded;
            pnlIssueActions.Visible = false;

            // Setup _btnPreparation
            _btnPreparation.Name = "btnPreparation";
            _btnPreparation.Text = LanguageService.CurrentLanguage == "en" ? "Issue preparation" : "Chuẩn bị số phát hành";
            _btnPreparation.AutoSize = true;
            _btnPreparation.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            _btnPreparation.Padding = new Padding(Px(14), 0, Px(14), 0);
            _btnPreparation.Margin = new Padding(0, 0, Px(8), 0);
            _btnPreparation.Height = Px(38);
            ApplyPrimaryStyle(_btnPreparation);

            if (!flpActions.Controls.Contains(_btnPreparation))
            {
                flpActions.Controls.Add(_btnPreparation);
                flpActions.Controls.SetChildIndex(_btnPreparation, 0);
            }

            // Grid styling
            UITheme.ApplyModernGridStyle(dgvIssues, enableContentSizing: false);
            dgvIssues.ReadOnly = true;
            dgvIssues.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvIssues.RowTemplate.Height = Px(70);
            dgvIssues.RowTemplate.MinimumHeight = Px(68);
            dgvIssues.ColumnHeadersHeight = Px(40);
            dgvIssues.CellPainting += DgvIssues_CellPainting;
            dgvIssues.CellToolTipTextNeeded += DgvIssues_CellToolTipTextNeeded;
            dgvIssues.ShowCellToolTips = true;

            EditorialLayout.ShowEmptyState(dgvIssues, GetIssueEmptyMessage);

            UITheme.ApplyModernGridStyle(dgvArticlesInIssue, enableContentSizing: false);
            dgvArticlesInIssue.ReadOnly = true;
            dgvArticlesInIssue.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgvArticlesInIssue.RowTemplate.Height = Px(70);
            dgvArticlesInIssue.RowTemplate.MinimumHeight = Px(68);
            dgvArticlesInIssue.ColumnHeadersHeight = Px(40);
            dgvArticlesInIssue.CellPainting += DgvArticlesInIssue_CellPainting;
            dgvArticlesInIssue.CellToolTipTextNeeded += DgvArticlesInIssue_CellToolTipTextNeeded;
            dgvArticlesInIssue.ShowCellToolTips = true;

            EditorialLayout.ShowEmptyState(dgvArticlesInIssue, () => dgvIssues.CurrentRow?.Tag is not SoTapChi
                ? (LanguageService.CurrentLanguage == "en" ? "Select an issue above to view articles." : "Chọn số tạp chí ở bảng trên để xem bài báo.")
                : (LanguageService.CurrentLanguage == "en" ? "No articles assigned to this issue." : "Số tạp chí này chưa có bài báo nào."));

            SetupGridColumns();
            SetupIssueContextMenu();
            SetupArticleContextMenu();
            EditorialLayout.SelectContextMenuRow(dgvIssues);
            EditorialLayout.SelectContextMenuRow(dgvArticlesInIssue);

            UpdateFilterToggleState();
        }

        private void SetupGridColumns()
        {
            // 8 columns for dgvIssues (4 visible reading zones)
            dgvIssues.Columns.Clear();
            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ma",
                HeaderText = LanguageService.Get("Col_Id"),
                Visible = false
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TenSo",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Journal Issue / Volume" : "Số tạp chí / Ký hiệu",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 100f,
                MinimumWidth = Px(240),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Tap",
                HeaderText = LanguageService.Get("Col_Volume"),
                Visible = false
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "So",
                HeaderText = LanguageService.Get("Col_Number"),
                Visible = false
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Nam",
                HeaderText = LanguageService.Get("Col_Year"),
                Visible = false
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = WorkflowHandlerText.Header(LanguageService.CurrentLanguage == "en"),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(155),
                MinimumWidth = Px(145),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "SoLuongBai",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Articles" : "Số bài",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(90),
                MinimumWidth = Px(80),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Font = UITheme.FontBodyBold }
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NgayPhatHanh",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Publish Date" : "Ngày phát hành",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(135),
                MinimumWidth = Px(130),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            dgvIssues.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAction",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Action" : "Thao tác",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(145),
                MinimumWidth = Px(135),
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });

            var statusColumn=dgvIssues.Columns["TrangThai"];
            dgvIssues.Columns.Remove(statusColumn);
            dgvIssues.Columns.Add(statusColumn);
            dgvIssues.Columns["TenSo"].DisplayIndex=0;
            statusColumn.DisplayIndex=1;
            dgvIssues.Columns["SoLuongBai"].DisplayIndex=2;
            dgvIssues.Columns["NgayPhatHanh"].DisplayIndex=3;
            dgvIssues.Columns["colAction"].DisplayIndex=4;

            // Article metadata and its current workflow are displayed separately.
            dgvArticlesInIssue.Columns.Clear();
            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Ma",
                HeaderText = LanguageService.Get("Col_ArticleCode"),
                Visible = false
            });

            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TieuDe",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Manuscript" : "Bản thảo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 58f,
                MinimumWidth = Px(240),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });

            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TacGia",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Author / Field" : "Tác giả / Chuyên ngành",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 42f,
                MinimumWidth = Px(150),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });

            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ChuyenNganh",
                HeaderText = LanguageService.Get("Col_Field"),
                Visible = false
            });

            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Trang",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Pages" : "Trang",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(75),
                MinimumWidth = Px(65),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "DOI",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "DOI" : "Mã DOI",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(140),
                MinimumWidth = Px(130),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
            });
            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TinhTrang",
                HeaderText = WorkflowHandlerText.Header(LanguageService.CurrentLanguage == "en"),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(155),
                MinimumWidth = Px(145),
                SortMode = DataGridViewColumnSortMode.Automatic,
                DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True,
                    Alignment = DataGridViewContentAlignment.MiddleLeft }
            });

            dgvArticlesInIssue.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAction",
                HeaderText = LanguageService.CurrentLanguage == "en" ? "Action" : "Thao tác",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = Px(145),
                MinimumWidth = Px(135),
                SortMode = DataGridViewColumnSortMode.NotSortable,
                DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter }
            });
            AlignIssueColumns();
        }

        private void AlignIssueColumns()
        {
            GridTextAlignment.Set(dgvIssues, DataGridViewContentAlignment.MiddleLeft, "TenSo", "TrangThai");
            GridTextAlignment.Set(dgvIssues, DataGridViewContentAlignment.MiddleLeft, "SoLuongBai", "NgayPhatHanh");
            GridTextAlignment.Set(dgvIssues, DataGridViewContentAlignment.MiddleCenter, "colAction");
            GridTextAlignment.Set(dgvArticlesInIssue, DataGridViewContentAlignment.MiddleLeft, "TieuDe", "TacGia");
            GridTextAlignment.Set(dgvArticlesInIssue, DataGridViewContentAlignment.MiddleLeft, "Trang", "DOI");
            GridTextAlignment.Set(dgvArticlesInIssue, DataGridViewContentAlignment.MiddleCenter, "colAction");
            // Cell text starts 10px from the cell edge; start the left-aligned headers at the same place.
            GridTextAlignment.AlignHeaderTo(dgvIssues, 10, "TenSo", "TrangThai", "SoLuongBai", "NgayPhatHanh");
            GridTextAlignment.AlignHeaderTo(dgvArticlesInIssue, 10, "TieuDe", "TacGia", "Trang", "DOI", "TinhTrang");
        }

        private void DgvIssues_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
            if (e.RowIndex >= dgvIssues.Rows.Count) return;
            if (dgvIssues.Rows[e.RowIndex].Tag is not SoTapChi so) return;

            var col = dgvIssues.Columns[e.ColumnIndex];
            if (col == null || !col.Visible) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            Color primaryColor = UITheme.TextPrimary;
            Color secondaryColor = UITheme.TextSecondary;

            int padL = Px(10);
            int padR = Px(10);
            int padT = Px(6);
            int padB = Px(6);

            var contentRect = new Rectangle(
                e.CellBounds.Left + padL,
                e.CellBounds.Top + padT,
                Math.Max(1, e.CellBounds.Width - padL - padR),
                Math.Max(1, e.CellBounds.Height - padT - padB)
            );

            if (col.Name == "TenSo")
            {
                using var fontTitle = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontMeta = new Font("Segoe UI", 11F, FontStyle.Regular);

                var (titleRect, metaRect) = IssueTitleRectangles(e.Graphics, contentRect, fontMeta);

                string titleText = string.IsNullOrWhiteSpace(so.TenSoSach) ? (so.TenSo ?? string.Empty) : so.TenSoSach;
                string metaText = LanguageService.CurrentLanguage == "en" ? $"#STC-{so.MaSoTapChi:D2} · Vol. {so.Tap} · No. {so.So} ({so.Nam})" : $"#STC-{so.MaSoTapChi:D2} · Tập {so.Tap} · Số {so.So} ({so.Nam})";

                TextRenderer.DrawText(e.Graphics, titleText, fontTitle, titleRect, primaryColor,
                    IssueTitleFlags | TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping);

                TextRenderer.DrawText(e.Graphics, metaText, fontMeta, metaRect, secondaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "TrangThai")
            {
                using var fontHandler = new Font("Segoe UI", 11F, FontStyle.Regular);
                bool isEn = LanguageService.CurrentLanguage == "en";
                string handlerText = WorkflowHandlerText.Resolve(so, isEn);

                TextRenderer.DrawText(e.Graphics, handlerText, fontHandler, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "SoLuongBai")
            {
                using var fontCount = new Font("Segoe UI", 11F, FontStyle.Regular);
                string countText = so.SoLuongBai > 0
                    ? (LanguageService.CurrentLanguage == "vi" ? $"{so.SoLuongBai} bài" : $"{so.SoLuongBai} articles")
                    : (LanguageService.CurrentLanguage == "vi" ? "0 bài" : "0");

                TextRenderer.DrawText(e.Graphics, countText, fontCount, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "NgayPhatHanh")
            {
                using var fontDate = new Font("Segoe UI", 11F, FontStyle.Regular);
                string dateText = so.NgayPhatHanh?.ToString("dd/MM/yyyy") ?? "—";

                TextRenderer.DrawText(e.Graphics, dateText, fontDate, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                e.Handled = true;
            }
            else if (col.Name == "colAction")
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                string btnText = GetIssueActionText(so, isEn);

                var font = UITheme.FontSmallBold;
                int textWidth = TextRenderer.MeasureText(e.Graphics, btnText, font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
                int btnWidth = Math.Max(Px(130), textWidth + Px(16));
                btnWidth = Math.Min(btnWidth, Math.Max(Px(90), e.CellBounds.Width - Px(8)));
                int btnHeight = Px(30);
                int btnX = e.CellBounds.X + (e.CellBounds.Width - btnWidth) / 2;
                int btnY = e.CellBounds.Y + (e.CellBounds.Height - btnHeight) / 2;
                var btnRect = new Rectangle(btnX, btnY, btnWidth, btnHeight);

                using (var path = UITheme.CreateRoundedRectangle(btnRect, 5))
                using (var bgBrush = new SolidBrush(Color.FromArgb(243, 248, 253)))
                using (var borderPen = new Pen(Color.FromArgb(29, 161, 242), 1))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                    e.Graphics.FillPath(bgBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }

                TextRenderer.DrawText(e.Graphics, btnText, font, btnRect, Color.FromArgb(29, 161, 242),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
        }

        private void DgvIssues_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvIssues.Rows.Count) return;
            if (dgvIssues.Rows[e.RowIndex].Tag is not SoTapChi so) return;

            bool isEn = LanguageService.CurrentLanguage == "en";
            string code = $"#STC-{so.MaSoTapChi:D2}";
            string name = so.TenSoSach;
            string volNoYear = isEn
                ? $"Vol. {so.Tap} · No. {so.So} ({so.Nam})"
                : $"Tập {so.Tap} · Số {so.So} ({so.Nam})";
            string status = LanguageService.TranslateStatus(so.TrangThai);
            string count = isEn ? $"{so.SoLuongBai} articles" : $"{so.SoLuongBai} bài báo";
            string pubDate = so.NgayPhatHanh?.ToString("dd/MM/yyyy") ?? (isEn ? "Not recorded" : "Chưa ghi nhận");
            bool published = IssueWorkflowPolicy.GetStage(so.TrangThai) == IssueWorkflowStage.Published;
            string dateLabel = published ? (isEn ? "Issue date" : "Ngày phát hành")
                : (isEn ? "Planned issue date" : "Ngày phát hành dự kiến");

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"[{code}] {name}");
            sb.AppendLine(volNoYear);
            sb.AppendLine(isEn ? $"Stage: {status}" : $"Trạng thái: {status}");
            sb.AppendLine(isEn ? $"Articles: {count}" : $"Số lượng bài: {count}");
            sb.AppendLine($"{dateLabel}: {pubDate}");

            e.ToolTipText = sb.ToString().TrimEnd();
        }

        private void DgvArticlesInIssue_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
            if (e.RowIndex >= dgvArticlesInIssue.Rows.Count) return;
            if (dgvArticlesInIssue.Rows[e.RowIndex].Tag is not BaiBao b) return;

            var col = dgvArticlesInIssue.Columns[e.ColumnIndex];
            if (col == null || !col.Visible) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            Color primaryColor = UITheme.TextPrimary;
            Color secondaryColor = UITheme.TextSecondary;

            int padL = Px(10);
            int padR = Px(10);
            int padT = Px(6);
            int padB = Px(6);

            var contentRect = new Rectangle(
                e.CellBounds.Left + padL,
                e.CellBounds.Top + padT,
                Math.Max(1, e.CellBounds.Width - padL - padR),
                Math.Max(1, e.CellBounds.Height - padT - padB)
            );

            if (col.Name == "TieuDe")
            {
                using var fontTitle = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontCode = new Font("Segoe UI", 11F, FontStyle.Regular);
                int codeHeight = TextRenderer.MeasureText(e.Graphics, "Ag", fontCode).Height;
                var codeRect = new Rectangle(contentRect.Left, contentRect.Top, contentRect.Width, codeHeight);
                var titleRect = new Rectangle(contentRect.Left, codeRect.Bottom + Px(2), contentRect.Width,
                    Math.Max(1, contentRect.Height - codeHeight - Px(2)));

                string titleText = b.TieuDe ?? string.Empty;
                string codeText = string.IsNullOrWhiteSpace(b.MaDinhDanh) ? $"JST-{b.MaBaiBao:D4}" : b.MaDinhDanh;

                TextRenderer.DrawText(e.Graphics, titleText, fontTitle, titleRect, primaryColor,
                    IssueTitleFlags | TextFormatFlags.PreserveGraphicsClipping);

                TextRenderer.DrawText(e.Graphics, codeText, fontCode, codeRect, secondaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "TacGia")
            {
                using var fontAuthor = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontField = new Font("Segoe UI", 11F, FontStyle.Regular);

                string authorText = string.IsNullOrWhiteSpace(b.TenTacGia) ? "—" : b.TenTacGia;
                string fieldText = string.IsNullOrWhiteSpace(b.TenChuyenNganh) ? "—" : LanguageService.TranslateField(b.TenChuyenNganh);
                int authorHeight = TextRenderer.MeasureText(e.Graphics, authorText, fontAuthor,
                    new Size(contentRect.Width, int.MaxValue), IssueTitleFlags).Height;
                var r1 = new Rectangle(contentRect.Left, contentRect.Top, contentRect.Width, authorHeight);
                var r2 = new Rectangle(contentRect.Left, r1.Bottom + Px(2), contentRect.Width,
                    Math.Max(1, contentRect.Height - authorHeight - Px(2)));

                TextRenderer.DrawText(e.Graphics, authorText, fontAuthor, r1, primaryColor,
                    IssueTitleFlags | TextFormatFlags.PreserveGraphicsClipping);

                TextRenderer.DrawText(e.Graphics, fieldText, fontField, r2, secondaryColor,
                    IssueTitleFlags | TextFormatFlags.PreserveGraphicsClipping);

                e.Handled = true;
            }
            else if (col.Name == "Trang")
            {
                using var fontPage = new Font("Segoe UI", 11F, FontStyle.Regular);
                string pageText = (b.TrangBatDau.HasValue && b.TrangKetThuc.HasValue)
                    ? $"{b.TrangBatDau:D2} - {b.TrangKetThuc:D2}"
                    : "—";

                TextRenderer.DrawText(e.Graphics, pageText, fontPage, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

                e.Handled = true;
            }
            else if (col.Name == "TinhTrang")
            {
                using var fontHandler = new Font("Segoe UI", 11F, FontStyle.Regular);
                bool isEn = LanguageService.CurrentLanguage == "en";
                string handlerText = WorkflowHandlerText.Resolve(b, isEn);

                TextRenderer.DrawText(e.Graphics, handlerText, fontHandler, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);
                e.Handled = true;
            }
            else if (col.Name == "DOI")
            {
                using var fontDoi = new Font("Segoe UI", 11F, FontStyle.Regular);
                string doiText = string.IsNullOrWhiteSpace(b.MaDOI) ? "—" : b.MaDOI;

                TextRenderer.DrawText(e.Graphics, doiText, fontDoi, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col.Name == "colAction")
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                string btnText = isEn ? "Open manuscript" : "Mở bài báo";

                var font = UITheme.FontSmallBold;
                int textWidth = TextRenderer.MeasureText(e.Graphics, btnText, font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
                int btnWidth = Math.Max(Px(130), textWidth + Px(16));
                btnWidth = Math.Min(btnWidth, Math.Max(Px(90), e.CellBounds.Width - Px(8)));
                int btnHeight = Px(30);
                int btnX = e.CellBounds.X + (e.CellBounds.Width - btnWidth) / 2;
                int btnY = e.CellBounds.Y + (e.CellBounds.Height - btnHeight) / 2;
                var btnRect = new Rectangle(btnX, btnY, btnWidth, btnHeight);

                using (var path = UITheme.CreateRoundedRectangle(btnRect, 5))
                using (var bgBrush = new SolidBrush(Color.FromArgb(243, 248, 253)))
                using (var borderPen = new Pen(Color.FromArgb(29, 161, 242), 1))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                    e.Graphics.FillPath(bgBrush, path);
                    e.Graphics.DrawPath(borderPen, path);
                }

                TextRenderer.DrawText(e.Graphics, btnText, font, btnRect, Color.FromArgb(29, 161, 242),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
        }

        private void DgvArticlesInIssue_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvArticlesInIssue.Rows.Count) return;
            if (dgvArticlesInIssue.Rows[e.RowIndex].Tag is not BaiBao b) return;

            bool isEn = LanguageService.CurrentLanguage == "en";
            string code = string.IsNullOrWhiteSpace(b.MaDinhDanh) ? $"JST-{b.MaBaiBao:D4}" : b.MaDinhDanh;
            string title = b.TieuDe ?? string.Empty;
            string author = string.IsNullOrWhiteSpace(b.TenTacGia) ? "—" : b.TenTacGia;
            string field = string.IsNullOrWhiteSpace(b.TenChuyenNganh) ? "—" : LanguageService.TranslateField(b.TenChuyenNganh);
            string pages = (b.TrangBatDau.HasValue && b.TrangKetThuc.HasValue) ? $"{b.TrangBatDau:D2} - {b.TrangKetThuc:D2}" : "—";
            string doi = string.IsNullOrWhiteSpace(b.MaDOI) ? "—" : b.MaDOI;
            string status = LanguageService.TranslateStatus(b.TrangThai);

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"[{code}] {title}");
            sb.AppendLine(isEn ? $"Author: {author}" : $"Tác giả: {author}");
            sb.AppendLine(isEn ? $"Field: {field}" : $"Chuyên ngành: {field}");
            sb.AppendLine(isEn ? $"Pages: {pages}" : $"Trang: {pages}");
            sb.AppendLine($"DOI: {doi}");
            if (!string.IsNullOrWhiteSpace(status))
            {
                sb.AppendLine(isEn ? $"Status: {status}" : $"Trạng thái: {status}");
            }

            e.ToolTipText = sb.ToString().TrimEnd();
        }

        private void SetupIssueContextMenu() => BindReceivedIssueMenu(dgvIssues, false);
        private void SetupArticleContextMenu() => BindReceivedIssueMenu(dgvArticlesInIssue, true);

        private void ToggleAdvancedFilters()
        {
            if (_advancedFiltersExpanded) { ResetFilters(); return; }
            _advancedFiltersExpanded = true;
            pnlAdvancedFilters.Visible = _advancedFiltersExpanded;
            UpdateFilterToggleState();
            ArrangeReceivedIssueLayout();
        }

        private void ResetFilters()
        {
            _advancedFiltersExpanded=false; pnlAdvancedFilters.Visible=false;
            _syncingIssueFilters=true;
            txtSearch.Text = string.Empty;
            if (cboYear.Items.Count > 0) cboYear.SelectedIndex = 0;
            if (cboStatus.Items.Count > 0) cboStatus.SelectedIndex = 0;
            _syncingIssueFilters=false;
            SwitchTab(IssueTabMode.AllIssues);
            PopulateIssuesGrid();
            UpdateFilterToggleState();
        }

        private void UpdateFilterToggleState()
        {
            int activeFilters = 0;
            if (cboYear.SelectedIndex > 0) activeFilters++;
            if (cboStatus.SelectedIndex > 0) activeFilters++;

            bool isEn = LanguageService.CurrentLanguage == "en";
            FilterButtonStyle.ApplyToggle(btnToggleFilters,_advancedFiltersExpanded);
            btnResetFilter.Visible=false;
            btnResetFilter.Enabled=false;
            ArrangeReceivedIssueLayout();
        }

        private void PopulateFilterDropdowns()
        {
            _syncingIssueFilters=true;
            var filterSource = _allIssuesCache.Where(s => _currentTab != IssueTabMode.PendingPublish || IsPendingIssueState(s)).ToArray();
            // Populate cboYear
            object? prevYear = cboYear.SelectedItem;
            cboYear.Items.Clear();
            string allYearsText = LanguageService.CurrentLanguage == "en" ? "All Years" : "Tất cả các năm";
            cboYear.Items.Add(allYearsText);

            var years = filterSource.Select(s => s.Nam).Distinct().OrderByDescending(y => y).ToList();
            foreach (var y in years)
            {
                cboYear.Items.Add(y);
            }

            if (prevYear != null && cboYear.Items.Contains(prevYear))
            {
                cboYear.SelectedItem = prevYear;
            }
            else
            {
                cboYear.SelectedIndex = 0;
            }

            // Populate cboStatus
            PopulateIssueStatusFilters(filterSource.Select(s => s.TrangThai));

            _syncingIssueFilters=false;
            UpdateFilterToggleState();
        }

        internal static string GetIssueActionText(SoTapChi? so, bool isEn)
        {
            if (so == null) return isEn ? "View issue" : "Xem số";
            var stage = IssueWorkflowPolicy.GetStage(so.TrangThai);
            if (stage is IssueWorkflowStage.Draft or IssueWorkflowStage.Returned)
                return isEn ? "Prepare issue" : "Chuẩn bị số";
            if (stage == IssueWorkflowStage.PendingApproval)
                return AuthService.CurrentWorkRole == JournalWorkRole.EditorInChief ? (isEn ? "Approve release" : "Duyệt phát hành") : (isEn ? "View dossier" : "Xem hồ sơ");
            if (stage == IssueWorkflowStage.Published)
                return isEn ? "View issue" : "Xem số";
            return isEn ? "Prepare issue" : "Chuẩn bị số";
        }
    }
}
