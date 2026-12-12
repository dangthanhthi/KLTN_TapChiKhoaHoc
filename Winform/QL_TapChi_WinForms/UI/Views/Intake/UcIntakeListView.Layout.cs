using System;
using System.Drawing;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcIntakeListView
    {
        private bool _advancedFiltersExpanded = false;
        private bool _arrangingStatusBanners;
        private readonly Panel _intakeSearchFrame = new() { Name="pnlIntakeSearch", Dock=DockStyle.Fill, BackColor=Color.White };

        private void ConfigureLayout()
        {
            btnReceiveArticle.Visible = false;
            btnReceiveArticle.Enabled = false;
            btnReceiveArticle.TabStop = false;
            lblHeaderTitle.Font = UITheme.FontTitle;
            lblHeaderSubtitle.Visible = false;
            pnlFooter.Visible = false;

            foreach (Control field in new Control[] { txtSearch, cboCategory, cboReceivedPeriod, dtpReceivedFrom, dtpReceivedTo,
                lblCategory, lblReceivedPeriod, lblReceivedDate, lblTo }) field.Font = UITheme.FontBody;

            pnlStatusBanners.AutoSize = false;
            pnlHeaderTitles.Controls.SetChildIndex(lblHeaderTitle, 1);
            var errorLayout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty
            };
            errorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            errorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            errorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            lblError.Dock = DockStyle.Fill;
            lblError.Margin = Padding.Empty;
            lblError.AutoSize = false;
            lblError.AutoEllipsis = false;
            lblError.MaximumSize = Size.Empty;
            lblError.Font = new Font("Segoe UI", 11F, FontStyle.Regular);
            btnRetry.Anchor = AnchorStyles.Right;
            errorLayout.Controls.Add(lblError, 0, 0);
            errorLayout.Controls.Add(btnRetry, 1, 0);
            pnlError.Controls.Add(errorLayout);
            pnlError.SizeChanged += (_, _) => UpdateStatusBannersLayout();
            lblError.TextChanged += (_, _) => UpdateStatusBannersLayout();
            btnRetry.TextChanged += (_, _) => UpdateStatusBannersLayout();
            UpdateStatusBannersLayout();

            // Cấu hình bảng dữ liệu theo 4 cột đọc chính
            UITheme.ApplyModernGridStyle(dgvArticles, enableContentSizing: false);
            ManualGridColumnSizing.Configure(dgvArticles);
            ConfigureColumnsLayout();

            EditorialLayout.ShowEmptyState(dgvArticles, GetEmptyGridMessage);

            dgvArticles.CellPainting += DgvArticles_CellPainting;
            dgvArticles.CellFormatting += DgvArticles_CellFormatting;
            dgvArticles.CellToolTipTextNeeded += DgvArticles_CellToolTipTextNeeded;

            // Đặt các kiểu nút bấm ModernButton
            UITheme.ApplySecondaryButton(btnSearch);
            UITheme.ApplySecondaryButton(btnMoreFilters);
            UITheme.ApplySecondaryButton(btnClearFilters);
            UITheme.ApplySecondaryButton(btnRetry);

            btnOpenDossier.UseConfiguredColors = true;
            btnOpenDossier.NormalColor = ButtonPalette.Primary;
            btnOpenDossier.HoverColor = Color.FromArgb(10, 98, 155);
            btnOpenDossier.PressedColor = Color.FromArgb(8, 80, 128);
            btnOpenDossier.BorderColor = Color.Transparent;
            btnOpenDossier.ForeColor = Color.White;
            btnOpenDossier.Font = UITheme.FontBodyBold;
            foreach(var button in new[]{btnSearch,btnMoreFilters,btnClearFilters,btnRetry,btnNeedsAction,btnWaitingAuthor})
            {
                button.Font=UITheme.FontBodyBold;
                button.Padding=new Padding((int)Math.Round(14*DeviceDpi/96.0),0,(int)Math.Round(14*DeviceDpi/96.0),0);
                button.MinimumSize=new Size(0,(int)Math.Round(40*DeviceDpi/96.0));
            }

            ConfigureIntakeRows();

            dtpReceivedFrom.Width = Math.Max(160, dtpReceivedFrom.Width);
            dtpReceivedTo.Width = Math.Max(160, dtpReceivedTo.Width);

            foreach (DataGridViewColumn col in dgvArticles.Columns)
            {
                col.Resizable = DataGridViewTriState.True;
                col.SortMode = DataGridViewColumnSortMode.Programmatic;
            }

            UpdateGroupButtons();
            UpdateFooterCount();
            UpdateOpenAction();
            UpdateFilterClearState();
            ApplyLanguage();
        }

        private void ConfigureColumnsLayout()
        {
            dgvArticles.SuspendLayout();
            try
            {
                colArticleCode.Visible = false;
                colField.Visible = false;
                colNextAction.Visible = false;

                colTitle.Visible = true;
                colAuthor.Visible = true;
                colReceivedAt.Visible = true;
                colStatus.Visible = true;
                colAction.Visible = true;

                int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);

                if(!ManualGridColumnSizing.IsManual(dgvArticles))colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colTitle.FillWeight = 58F;

                if(!ManualGridColumnSizing.IsManual(dgvArticles))colAuthor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colAuthor.FillWeight = 42F;

                if(!ManualGridColumnSizing.IsManual(dgvArticles))colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colStatus.Width = Px(155);

                if(!ManualGridColumnSizing.IsManual(dgvArticles))colReceivedAt.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colReceivedAt.Width = Px(160);

                colArticleCode.DisplayIndex = 0;
                colField.DisplayIndex = 1;
                colNextAction.DisplayIndex = 2;
                colTitle.DisplayIndex = 3;
                colAuthor.DisplayIndex = 4;
                colStatus.DisplayIndex = 5;
                colReceivedAt.DisplayIndex = 6;
                colAction.DisplayIndex = 7;
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colAction.Width = Px(145);
                colAction.MinimumWidth = Px(135);
                colAction.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                colAction.SortMode = DataGridViewColumnSortMode.NotSortable;

                colTitle.MinimumWidth = Px(240);
                colAuthor.MinimumWidth = Px(150);
                colStatus.MinimumWidth = Px(145);
                colReceivedAt.MinimumWidth = Px(150);

                GridTextAlignment.Set(dgvArticles, DataGridViewContentAlignment.MiddleLeft, colTitle.Name, colAuthor.Name, colStatus.Name, colReceivedAt.Name);
                GridTextAlignment.AlignHeaderTo(dgvArticles, 10, colTitle.Name, colAuthor.Name, colStatus.Name, colReceivedAt.Name);
                GridTextAlignment.Set(dgvArticles, DataGridViewContentAlignment.MiddleCenter, colAction.Name);
                dgvArticles.RowTemplate.Height = Px(64);
                dgvArticles.RowTemplate.MinimumHeight = Px(64);
                dgvArticles.ColumnHeadersHeight = Px(40);
                dgvArticles.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                dgvArticles.ScrollBars = ScrollBars.Both;
                dgvArticles.ShowCellToolTips = true;
            }
            finally
            {
                dgvArticles.ResumeLayout(true);
            }
        }

        private void DgvArticles_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
            if (e.RowIndex >= dgvArticles.Rows.Count) return;
            if (dgvArticles.Rows[e.RowIndex].DataBoundItem is not IntakeListItem item) return;

            var col = dgvArticles.Columns[e.ColumnIndex];
            if (col == null || !col.Visible) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border | DataGridViewPaintParts.SelectionBackground);

            bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;
            Color primaryColor = UITheme.TextPrimary;
            Color secondaryColor = isSelected ? Color.FromArgb(71, 85, 105) : UITheme.TextSecondary;

            int padL = (int)Math.Round(10 * DeviceDpi / 96.0);
            int padR = (int)Math.Round(10 * DeviceDpi / 96.0);
            int padT = (int)Math.Round(8 * DeviceDpi / 96.0);
            int padB = (int)Math.Round(8 * DeviceDpi / 96.0);

            var contentRect = new Rectangle(
                e.CellBounds.Left + padL,
                e.CellBounds.Top + padT,
                Math.Max(1, e.CellBounds.Width - padL - padR),
                Math.Max(1, e.CellBounds.Height - padT - padB)
            );

            void DrawStack(string first, Font firstFont, string second, Font secondFont, int gap)
            {
                var flags = TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;
                int Measure(string text, Font font) => TextRenderer.MeasureText(e.Graphics,
                    string.IsNullOrEmpty(text) ? "Ag" : text, font, new Size(contentRect.Width, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
                int firstHeight = Measure(first, firstFont), secondHeight = Measure(second, secondFont);
                int needed = firstHeight + gap + secondHeight;
                int top = contentRect.Height >= needed
                    ? contentRect.Top + (contentRect.Height - needed) / 2
                    : contentRect.Top;
                TextRenderer.DrawText(e.Graphics, first, firstFont,
                    new Rectangle(contentRect.Left, top, contentRect.Width, firstHeight), primaryColor, flags);
                TextRenderer.DrawText(e.Graphics, second, secondFont,
                    new Rectangle(contentRect.Left, top + firstHeight + gap, contentRect.Width, secondHeight), secondaryColor, flags);
            }

            if (col == colTitle)
            {
                using var fontTitle = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontCode = new Font("Segoe UI", 11F, FontStyle.Regular);

                DrawStack(item.ArticleCode, fontCode, item.Title, fontTitle, (int)Math.Ceiling(2 * DeviceDpi / 96.0));

                e.Handled = true;
            }
            else if (col == colAuthor)
            {
                using var fontAuthor = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontField = new Font("Segoe UI", 11F, FontStyle.Regular);

                DrawStack(item.Author, fontAuthor, item.Field, fontField, (int)Math.Ceiling(4 * DeviceDpi / 96.0));

                e.Handled = true;
            }
            else if (col == colReceivedAt)
            {
                using var fontDate = new Font("Segoe UI", 11F, FontStyle.Regular);
                string dateStr = item.ReceivedAt?.ToString("dd/MM/yyyy HH:mm") ?? "—";

                TextRenderer.DrawText(e.Graphics, dateStr, fontDate, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);

                e.Handled = true;
            }
            else if (col == colStatus)
            {
                using var fontStatus = new Font("Segoe UI", 11F, FontStyle.Regular);

                bool isEn = LanguageService.CurrentLanguage == "en";
                string handlerText = WorkflowHandlerText.Resolve(item, isEn);

                TextRenderer.DrawText(e.Graphics, handlerText, fontStatus, contentRect, primaryColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

                e.Handled = true;
            }
            else if (col == colAction)
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                bool isPendingEic = item.ScreeningStage is "PendingEic" or "HeldForVerification"
                    || (!string.IsNullOrEmpty(item.StatusText) && (item.StatusText.Contains("Tổng biên tập") || item.StatusText.Contains("Editor-in-Chief") || item.StatusText.Contains("xác minh") || item.StatusText.Contains("verification")))
                    || (!string.IsNullOrEmpty(item.NextActionText) && (item.NextActionText.Contains("Tổng biên tập") || item.NextActionText.Contains("Editor-in-Chief")));

                string btnText = item.Group == IntakeGroup.WaitingAuthor
                    ? (isEn ? "View dossier" : "Xem hồ sơ")
                    : isPendingEic
                    ? (isEn ? "View screening" : "Xem sơ duyệt")
                    : (isEn ? "Screening" : "Sơ duyệt");

                var font = UITheme.FontSmallBold;
                int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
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

        private void DgvArticles_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
            if (e.ColumnIndex == colStatus.Index)
            {
                if (dgvArticles.Rows[e.RowIndex].DataBoundItem is IntakeListItem item)
                {
                    bool isEn = LanguageService.CurrentLanguage == "en";
                    e.Value = WorkflowHandlerText.Resolve(item, isEn);
                    e.FormattingApplied = true;
                }
            }
        }

        private void DgvArticles_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvArticles.Rows.Count) return;
            if (dgvArticles.Rows[e.RowIndex].DataBoundItem is not IntakeListItem item) return;

            if (e.ColumnIndex == colStatus.Index)
            {
                e.ToolTipText = item.StatusText;
                return;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            string dateStr = item.ReceivedAt?.ToString("dd/MM/yyyy HH:mm") ?? "—";

            string handler = WorkflowHandlerText.Resolve(item, isEn);
            e.ToolTipText = isEn
                ? $"[{item.ArticleCode}] {item.Title}\nAuthor: {item.Author}\nField: {item.Field}\nReceived: {dateStr}\nStatus: {item.StatusText}\nNext handler: {handler}\nNext: {item.NextActionText}"
                : $"[{item.ArticleCode}] {item.Title}\nTác giả: {item.Author}\nChuyên ngành: {item.Field}\nNgày nhận: {dateStr}\nTình trạng: {item.StatusText}\nNgười xử lý: {handler}\nViệc tiếp: {item.NextActionText}";
        }

        private void ConfigureIntakeRows()
        {
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            pnlGroups.AutoSize = false;
            pnlGroups.Height = Px(56);
            tlpGroups.AutoSize = false;
            tlpGroups.RowStyles[0].SizeType = SizeType.Percent;
            tlpGroups.RowStyles[0].Height = 100;
            flpGroups.AutoSize = false;
            flpGroups.Dock = DockStyle.Fill;
            flpGroups.WrapContents = false;
            btnOpenDossier.Visible = false;
            foreach (var button in new[] { btnNeedsAction, btnWaitingAuthor, btnOpenDossier })
                button.MinimumSize = new Size(0, Px(40));

            tlpSearchRow.AutoSize = true;
            tlpSearchRow.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpSearchRow.RowStyles[0].SizeType = SizeType.AutoSize;
            txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Dock = DockStyle.None;
            _intakeSearchFrame.Margin=new Padding(0,0,Px(8),0);
            _intakeSearchFrame.MinimumSize=new Size(0,Px(40));
            _intakeSearchFrame.MaximumSize=new Size(0,Px(40));
            _intakeSearchFrame.Height=Px(40);
            txtSearch.Parent=_intakeSearchFrame;txtSearch.BorderStyle=BorderStyle.None;txtSearch.Margin=Padding.Empty;
            tlpSearchRow.Controls.Add(_intakeSearchFrame,0,0);
            void FitSearchField()
            {
                int inset=Px(10);
                txtSearch.SetBounds(inset,Math.Max(0,(_intakeSearchFrame.ClientSize.Height-txtSearch.PreferredHeight)/2),Math.Max(1,_intakeSearchFrame.ClientSize.Width-2*inset),txtSearch.PreferredHeight);
            }
            _intakeSearchFrame.Paint+=(_,e)=>{using var pen=new Pen(UITheme.BorderColorStrong);e.Graphics.DrawRectangle(pen,0,0,Math.Max(0,_intakeSearchFrame.Width-1),Math.Max(0,_intakeSearchFrame.Height-1));};
            _intakeSearchFrame.SizeChanged+=(_,_)=>FitSearchField();
            FitSearchField();
            btnSearch.Margin = new Padding(0, 0, (int)Math.Round(8 * DeviceDpi / 96.0), 0);
            btnMoreFilters.Margin = new Padding(0, 0, (int)Math.Round(8 * DeviceDpi / 96.0), 0);
            btnClearFilters.Margin = Padding.Empty;

            CenterFilterControls(pnlFilterRow1);
            CenterFilterControls(pnlCustomDateRange);

            void FitFilterRows(object? sender, EventArgs args)
            {
                int width = Math.Max(1, pnlAdvancedFilters.ClientSize.Width - pnlAdvancedFilters.Padding.Horizontal);
                foreach (var row in new[] { pnlFilterRow1, pnlCustomDateRange })
                    if (row.MaximumSize.Width != width)
                        row.MaximumSize = new Size(width, 0);
            }
            pnlAdvancedFilters.SizeChanged += FitFilterRows;
            FitFilterRows(null, EventArgs.Empty);
        }

        private static void CenterFilterControls(FlowLayoutPanel row)
        {
            bool arranging = false;
            row.Layout += (_, _) =>
            {
                if (arranging || row.IsDisposed) return;
                arranging = true;
                row.SuspendLayout();
                try
                {
                    int height = 0;
                    foreach (Control control in row.Controls)
                        height = Math.Max(height, control.AutoSize
                            ? control.GetPreferredSize(Size.Empty).Height : control.Height);

                    foreach (Control control in row.Controls)
                    {
                        int controlHeight = control.AutoSize
                            ? control.GetPreferredSize(Size.Empty).Height : control.Height;
                        int space = Math.Max(0, height - controlHeight);
                        var margin = control.Margin;
                        control.Margin = new Padding(margin.Left, space / 2,
                            margin.Right, space - space / 2);
                    }
                }
                finally
                {
                    row.ResumeLayout(true);
                    arranging = false;
                }
            };
            row.PerformLayout();
        }

        private string GetEmptyGridMessage()
        {
            if (_hasError || _isBusy) return " ";
            if (!string.IsNullOrEmpty(_customEmptyMessage)) return _customEmptyMessage;
            return LanguageService.CurrentLanguage == "en" ? "No manuscripts in this group" : "Chưa có bản thảo trong nhóm này";
        }

        private void UpdateStatusBannersLayout()
        {
            if (_arrangingStatusBanners || IsDisposed) return;
            _arrangingStatusBanners = true;
            try
            {
                pnlLoading.Height = Math.Max(pnlLoading.Height, Font.Height + 20);
                var buttonSize = btnRetry.GetPreferredSize(Size.Empty);
                int width = Math.Max(1, pnlError.ClientSize.Width - pnlError.Padding.Horizontal
                    - Math.Max(btnRetry.Width, buttonSize.Width) - btnRetry.Margin.Horizontal);
                int textHeight = string.IsNullOrEmpty(lblError.Text) ? lblError.Font.Height
                    : TextRenderer.MeasureText(lblError.Text, lblError.Font, new Size(width, int.MaxValue),
                        TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix | TextFormatFlags.TextBoxControl).Height;
                pnlError.Height = Math.Max(textHeight, Math.Max(btnRetry.Height, buttonSize.Height) + btnRetry.Margin.Vertical)
                    + pnlError.Padding.Vertical + 4;
                pnlStatusBanners.Height = (_isBusy ? pnlLoading.Height : 0) + (_hasError ? pnlError.Height : 0);
                pnlStatusBanners.Visible = _isBusy || _hasError;
                pnlError.PerformLayout();
                pnlStatusBanners.PerformLayout();
            }
            finally { _arrangingStatusBanners = false; }
        }

        public void ApplyLanguage()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";

            lblHeaderTitle.Text = isEn ? "Manuscripts and Screening" : "Bản thảo và Sơ duyệt";
            pnlHeader.Height = Math.Max((int)Math.Round(56 * DeviceDpi / 96.0),
                TextRenderer.MeasureText(lblHeaderTitle.Text, lblHeaderTitle.Font).Height + pnlHeader.Padding.Vertical + 4);
            lblHeaderSubtitle.Text = isEn
                ? ""
                : "";
            lblHeaderSubtitle.Visible = false;

            btnReceiveArticle.Text = isEn ? "Receive manuscript" : "Tiếp nhận bài";
            btnReceiveArticle.Visible = false;
            btnReceiveArticle.Enabled = false;

            btnOpenDossier.Text = isEn ? "Open manuscript" : "Mở bài báo";

            btnSearch.Text = isEn ? "Search" : "Tìm kiếm";
            txtSearch.PlaceholderText = isEn
                ? "Search by article code, title or author..."
                : "Tìm theo mã bài, tiêu đề hoặc tác giả...";

            btnMoreFilters.Text = isEn
                ? (_advancedFiltersExpanded ? "Clear" : "Filters")
                : (_advancedFiltersExpanded ? "Bỏ lọc" : "Bộ lọc");

            btnClearFilters.Text = isEn ? "Clear filters" : "Bỏ lọc";
            FilterButtonStyle.Apply(btnClearFilters);

            lblCategory.Text = isEn ? "Field:" : "Chuyên ngành:";
            lblReceivedPeriod.Text = isEn ? "Received date:" : "Ngày nhận:";

            int curPeriod = cboReceivedPeriod.SelectedIndex;
            cboReceivedPeriod.Items[0] = isEn ? "All time" : "Tất cả thời gian";
            cboReceivedPeriod.Items[1] = isEn ? "Date range" : "Khoảng ngày";
            cboReceivedPeriod.SelectedIndex = curPeriod >= 0 ? curPeriod : 0;

            lblReceivedDate.Text = isEn ? "From date:" : "Từ ngày:";
            lblTo.Text = isEn ? "to:" : "đến:";

            lblLoading.Text = isEn ? "Loading manuscripts…" : "Đang tải danh sách bản thảo…";
            btnRetry.Text = isEn ? "Retry" : "Thử lại";

            // DataGridView columns
            colArticleCode.HeaderText = isEn ? "Article ID" : "Mã bài";
            colTitle.HeaderText = isEn ? "Manuscript" : "Bản thảo";
            colAuthor.HeaderText = isEn ? "Author / Field" : "Tác giả / Chuyên ngành";
            colField.HeaderText = isEn ? "Field" : "Chuyên ngành";
            colReceivedAt.HeaderText = isEn ? "Received" : "Ngày nhận";
            colStatus.HeaderText = WorkflowHandlerText.Header(isEn);
            colNextAction.HeaderText = isEn ? "Next action" : "Việc tiếp theo";
            colAction.HeaderText = isEn ? "Action" : "Thao tác";

            // Context menu
            tsmiOpen.Text = isEn ? "Open manuscript" : "Mở bài báo";
            tsmiCopyCode.Text = isEn ? "Copy article code" : "Sao chép mã bài";
            tsmiSortBy.Text = isEn ? "Sort by" : "Sắp xếp theo";
            tsmiSortReceivedAt.Text = isEn ? "Received date" : "Ngày nhận";
            tsmiSortArticleCode.Text = isEn ? "Article ID" : "Mã bài";
            tsmiSortTitle.Text = isEn ? "Title" : "Tiêu đề";
            tsmiSortAuthor.Text = isEn ? "Author" : "Tác giả";
            tsmiSortField.Text = isEn ? "Field" : "Chuyên ngành";
            tsmiSortStatus.Text = isEn ? "Status" : "Tình trạng";
            tsmiSortNextAction.Text = isEn ? "Next action" : "Việc tiếp theo";

            lblFooterHint.Text = isEn
                ? ""
                : "";

            UpdateGroupButtons();
            UpdateFooterCount();
            UpdateOpenAction();
            UpdateFilterClearState();
            dgvArticles.Invalidate();
        }

        private void ToggleAdvancedFilters()
        {
            if(_advancedFiltersExpanded){ClearAdvancedFilters();return;}
            _advancedFiltersExpanded = true;
            pnlAdvancedFilters.Visible = _advancedFiltersExpanded;
            UpdateFilterClearState();
            bool isEn = LanguageService.CurrentLanguage == "en";
            btnMoreFilters.Text = isEn
                ? (_advancedFiltersExpanded ? "Clear" : "Filters")
                : (_advancedFiltersExpanded ? "Bỏ lọc" : "Bộ lọc");
        }

        private void UpdateGroupButtons()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            string needsActionText = isEn ? "Needs action" : "Cần xử lý";
            string waitingAuthorText = isEn ? "Awaiting / Tracking" : "Đang theo dõi";

            string countNeeds = _needsActionCount.HasValue ? _needsActionCount.Value.ToString() : "—";
            string countWaiting = _waitingAuthorCount.HasValue ? _waitingAuthorCount.Value.ToString() : "—";

            btnNeedsAction.Text = $"{needsActionText} ({countNeeds})";
            btnWaitingAuthor.Text = $"{waitingAuthorText} ({countWaiting})";

            QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(btnNeedsAction, _selectedGroupIndex == 0);
            QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(btnWaitingAuthor, _selectedGroupIndex != 0);
            btnNeedsAction.UseConfiguredColors = true;
            btnWaitingAuthor.UseConfiguredColors = true;

            Color brandBlue = Color.FromArgb(29, 161, 242);
            Color activeBg = Color.FromArgb(228, 239, 250);
            Color activeHover = Color.FromArgb(212, 231, 247);
            Color activePressed = Color.FromArgb(196, 222, 244);

            Color inactiveBg = Color.White;
            Color inactiveHover = Color.FromArgb(243, 248, 253);
            Color inactivePressed = Color.FromArgb(228, 239, 250);
            Color inactiveBorder = Color.FromArgb(225, 233, 241);

            if (_selectedGroupIndex == 0)
            {
                btnNeedsAction.NormalColor = activeBg;
                btnNeedsAction.HoverColor = activeHover;
                btnNeedsAction.PressedColor = activePressed;
                btnNeedsAction.BorderColor = brandBlue;
                btnNeedsAction.ForeColor = UITheme.TextPrimary;
                btnNeedsAction.Font = UITheme.FontBodyBold;

                btnWaitingAuthor.NormalColor = inactiveBg;
                btnWaitingAuthor.HoverColor = inactiveHover;
                btnWaitingAuthor.PressedColor = inactivePressed;
                btnWaitingAuthor.BorderColor = inactiveBorder;
                btnWaitingAuthor.ForeColor = UITheme.TextSecondary;
                btnWaitingAuthor.Font = UITheme.FontBodyBold;
            }
            else
            {
                btnWaitingAuthor.NormalColor = activeBg;
                btnWaitingAuthor.HoverColor = activeHover;
                btnWaitingAuthor.PressedColor = activePressed;
                btnWaitingAuthor.BorderColor = brandBlue;
                btnWaitingAuthor.ForeColor = UITheme.TextPrimary;
                btnWaitingAuthor.Font = UITheme.FontBodyBold;

                btnNeedsAction.NormalColor = inactiveBg;
                btnNeedsAction.HoverColor = inactiveHover;
                btnNeedsAction.PressedColor = inactivePressed;
                btnNeedsAction.BorderColor = inactiveBorder;
                btnNeedsAction.ForeColor = UITheme.TextSecondary;
                btnNeedsAction.Font = UITheme.FontBodyBold;
            }
        }

        private void UpdateFooterCount()
        {
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (_visibleCount.HasValue)
            {
                lblCount.Text = isEn
                    ? $"Total: {_visibleCount.Value} manuscript(s)"
                    : $"Tổng số: {_visibleCount.Value} bản thảo";
            }
            else
            {
                lblCount.Text = isEn ? "Total: —" : "Tổng số: —";
            }
        }
    }
}
