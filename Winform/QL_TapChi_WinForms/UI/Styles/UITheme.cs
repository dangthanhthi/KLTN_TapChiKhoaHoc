using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace QL_TapChi_WinForms.UI.Styles
{
    public static class UITheme
    {
        // Web Palette Tokens:
        // Azure Brand / Header: #1DA1F2
        // Deep Indigo/Navy contrast: #3A6497
        // Soft Sky App Background: #F3F8FD
        // Surface: #FFFFFF, Selected: #E4EFFA, Line/Border: #E1E9F1
        // Typography: TextPrimary #16202B, TextSecondary #3D4A57, TextMuted #6B7684

        public static readonly Color Primary = Color.FromArgb(29, 161, 242);        // #1DA1F2
        public static readonly Color PrimaryHover = Color.FromArgb(13, 141, 220);   // #0D8DDC
        public static readonly Color PrimaryDark = Color.FromArgb(58, 100, 151);    // Deep Contrast Azure/Navy #3A6497
        public static readonly Color PrimaryLight = Color.FromArgb(243, 248, 253); // Soft Sky Tint #F3F8FD

        public static readonly Color HeaderBg = Color.FromArgb(29, 161, 242);       // #1DA1F2
        public static readonly Color HeaderBar = Color.FromArgb(29, 161, 242);

        public static readonly Color SidebarBg = Color.FromArgb(255, 255, 255);        // #FFFFFF
        public static readonly Color SidebarHover = Color.FromArgb(243, 248, 253);     // Soft Sky Hover #F3F8FD
        public static readonly Color SidebarActive = Color.FromArgb(228, 239, 250); // Pale selection; blue text requested
        public static readonly Color SidebarBorder = Color.FromArgb(225, 233, 241);    // Web Line #E1E9F1
        public static readonly Color SidebarText = Color.Black; // Projector-readable inactive menu
        public static readonly Color SidebarTextActive = ButtonPalette.Primary; // Selected menu text matches blue actions

        public static readonly Color AppBackground = Color.FromArgb(243, 248, 253);// Web AppBackground #F3F8FD
        public static readonly Color CardBackground = Color.White;
        public static readonly Color BorderColor = Color.FromArgb(225, 233, 241);  // Web Line #E1E9F1
        public static readonly Color BorderColorStrong = Color.FromArgb(201, 223, 244); // Web Sky-200 #C9DFF4

        public static readonly Color Sky050 = Color.FromArgb(243, 248, 253);       // #F3F8FD
        public static readonly Color Sky100 = Color.FromArgb(228, 239, 250);       // #E4EFFA
        public static readonly Color Sky200 = Color.FromArgb(201, 223, 244);       // #C9DFF4

        public static readonly Color TextPrimary = Color.FromArgb(22, 32, 43);      // Web Ink #16202B
        public static readonly Color TextSecondary = Color.FromArgb(61, 74, 87);    // Web Slate #3D4A57
        public static readonly Color TextMuted = Color.FromArgb(107, 118, 132);    // Web Muted #6B7684
        // Màu chữ, nền và viền của trạng thái.
        public static readonly Color Success = Color.FromArgb(22, 163, 74);        // Green-600 #16A34A
        public static readonly Color SuccessBg = Color.FromArgb(220, 252, 231);    // Green-100 #DCFCE7
        public static readonly Color SuccessBorder = Color.FromArgb(134, 239, 172); // Green-300 #86EFAC

        public static readonly Color Warning = Color.FromArgb(120, 53, 15);        // Amber-900 #78350F (Tương phản cao trên nền cam nhạt, không bị trùng màu)
        public static readonly Color WarningBg = Color.FromArgb(254, 243, 199);    // Amber-100 #FEF3C7
        public static readonly Color WarningBorder = Color.FromArgb(251, 191, 36);// Amber-400 #FBBF24

        public static readonly Color Danger = Color.FromArgb(220, 38, 38);         // Red-600 #DC2626
        public static readonly Color DangerBg = Color.FromArgb(254, 226, 226);     // Red-100 #FEE2E2
        public static readonly Color DangerBorder = Color.FromArgb(254, 202, 202); // Red-200 #FECACA

        public static readonly Color Info = Color.FromArgb(2, 132, 199);           // Sky-600 #0284C7
        public static readonly Color InfoBg = Color.FromArgb(224, 242, 254);       // Sky-100 #E0F2FE
        public static readonly Color InfoBorder = Color.FromArgb(186, 230, 253);   // Sky-200 #BAE6FD

        public static readonly Color Purple = Color.FromArgb(124, 58, 237);        // Violet-600 #7C3AED
        public static readonly Color PurpleBg = Color.FromArgb(245, 243, 255);     // Violet-100 #F5F3FF
        public static readonly Color PurpleBorder = Color.FromArgb(221, 214, 254); // Violet-200 #DDD6FE

        public static readonly Font FontBody = new Font("Segoe UI", 11f, FontStyle.Regular);
        public static readonly Font FontBodyBold = new Font("Segoe UI", 11f, FontStyle.Bold);
        public static readonly Font FontTitle = new Font("Segoe UI", 17f, FontStyle.Bold);
        public static readonly Font FontSection = new Font("Segoe UI", 12.5f, FontStyle.Bold);
        public static readonly Font FontSmall = new Font("Segoe UI", 11f, FontStyle.Regular);
        public static readonly Font FontSmallBold = new Font("Segoe UI", 11f, FontStyle.Bold);

        public static Color GetStageAccentColor(string? trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai))
                return Primary;

            return trangThai switch
            {
                "Đã xuất bản" or "Sẵn sàng xuất bản" or "Published" or "Ready to Publish" => Success,
                "Đã chấp nhận" or "Accepted" => Success,
                "Đang phản biện" or "Under Review" or "Review Accepted" or "Đồng ý phản biện" => Info,
                "Chờ sơ duyệt" or "Initial Review" => Info,
                "Chờ chỉnh sửa" or "Chờ sửa hình thức" or "Revisions" or "Format Revision" => Info,
                "Chờ quyết định" or "Decision Pending" => PrimaryDark,
                "Đang chế bản" or "Copyediting" => Info,
                "Từ chối" or "Rejected" => Danger,
                "Review Declined" or "Từ chối phản biện" => TextMuted,
                "Đang đánh giá" or "In Progress" => Info,
                "Đã đánh giá" or "Completed" => Success,
                "Quá hạn" or "Overdue" => Warning,
                _ => Primary
            };
        }

        public static (Color TextColor, Color BgColor, Color BorderColor) GetStageColors(string? trangThai)
        {
            if (string.IsNullOrWhiteSpace(trangThai))
                return (TextPrimary, Sky050, BorderColor);

            return trangThai switch
            {
                "Đã xuất bản" or "Sẵn sàng xuất bản" or "Published" or "Ready to Publish" => (TextPrimary, SuccessBg, SuccessBorder),
                "Đã chấp nhận" or "Accepted" => (TextPrimary, SuccessBg, SuccessBorder),
                "Đang phản biện" or "Under Review" or "Review Accepted" or "Đồng ý phản biện" => (TextPrimary, InfoBg, InfoBorder),
                "Chờ sơ duyệt" or "Initial Review" => (TextPrimary, Sky050, BorderColor),
                "Chờ chỉnh sửa" or "Chờ sửa hình thức" or "Revisions" or "Format Revision" => (TextPrimary, Sky050, BorderColor),
                "Chờ quyết định" or "Decision Pending" => (TextPrimary, Sky100, BorderColorStrong),
                "Đang chế bản" or "Copyediting" => (TextPrimary, InfoBg, InfoBorder),
                "Từ chối" or "Rejected" => (TextPrimary, DangerBg, DangerBorder),
                "Review Declined" or "Từ chối phản biện" => (TextSecondary, Sky050, BorderColor),
                "Đang đánh giá" or "In Progress" => (TextPrimary, InfoBg, InfoBorder),
                "Đã đánh giá" or "Completed" => (TextPrimary, SuccessBg, SuccessBorder),
                "Quá hạn" or "Overdue" => (TextPrimary, WarningBg, WarningBorder),
                _ => (TextPrimary, Sky050, BorderColor)
            };
        }

        public static void ApplyModernGridStyle(DataGridView dgv, bool enableContentSizing = true)
        {
            GridSortDefaults.Configure(dgv);
            typeof(DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(dgv, true);
            dgv.Scroll += (_, _) => dgv.Invalidate();
            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(241, 245, 249);
            dgv.RowHeadersVisible = false;
            dgv.EnableHeadersVisualStyles = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoGenerateColumns = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = true;
            dgv.AllowUserToResizeColumns = true;
            ManualGridColumnSizing.Configure(dgv);
            dgv.ReadOnly = true;
            dgv.EditMode = DataGridViewEditMode.EditProgrammatically;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            dgv.ScrollBars = ScrollBars.Both;
            dgv.Font = FontBody;

            // Đảm bảo chuột phải luôn chọn đúng dòng được click trước khi mở ContextMenuStrip
            dgv.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
                {
                    dgv.ClearSelection();
                    dgv.Rows[e.RowIndex].Selected = true;
                    int targetCol = (e.ColumnIndex >= 0 && e.ColumnIndex < dgv.Columns.Count && dgv.Columns[e.ColumnIndex].Visible)
                        ? e.ColumnIndex
                        : (dgv.FirstDisplayedCell?.ColumnIndex ?? 0);
                    if (targetCol >= 0 && targetCol < dgv.Columns.Count && dgv.Columns[targetCol].Visible)
                    {
                        dgv.CurrentCell = dgv.Rows[e.RowIndex].Cells[targetCol];
                    }
                }
            };

            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.EnableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(248, 250, 252);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.Font = FontBodyBold;
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            int Px(int n) => (int)Math.Round(n * dgv.DeviceDpi / 96.0);
            dgv.ColumnHeadersHeight = Px(42);
            dgv.DpiChangedAfterParent += (_, _) => dgv.ColumnHeadersHeight = (int)Math.Round(42 * dgv.DeviceDpi / 96.0);

            // Vẽ tiêu đề bảng dữ liệu đồng bộ màu sắc và căn lề
            dgv.CellPainting += (s, e) =>
            {
                if (e.RowIndex == -1 && e.ColumnIndex >= 0)
                {
                    if (e.Graphics == null) return;
                    e.PaintBackground(e.CellBounds, true);
                    using var brush = new SolidBrush(Color.FromArgb(248, 250, 252));
                    e.Graphics.FillRectangle(brush, e.CellBounds);
                    using var borderPen = new Pen(Color.FromArgb(226, 232, 240), 1);
                    e.Graphics.DrawLine(borderPen, e.CellBounds.Left, e.CellBounds.Bottom - 1, e.CellBounds.Right, e.CellBounds.Bottom - 1);

                    Font headerFont = dgv.Columns[e.ColumnIndex].HeaderCell.InheritedStyle.Font ?? dgv.ColumnHeadersDefaultCellStyle.Font ?? FontBodyBold;
                    string headerText = dgv.Columns[e.ColumnIndex].HeaderText;
                    if (!string.IsNullOrEmpty(headerText))
                    {
                        var cellAlign = dgv.Columns[e.ColumnIndex].HeaderCell.Style.Alignment != DataGridViewContentAlignment.NotSet
                            ? dgv.Columns[e.ColumnIndex].HeaderCell.Style.Alignment
                            : dgv.Columns[e.ColumnIndex].DefaultCellStyle.Alignment;

                        var flags = TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis | TextFormatFlags.PreserveGraphicsClipping;
                        if (cellAlign == DataGridViewContentAlignment.MiddleCenter || cellAlign == DataGridViewContentAlignment.TopCenter || cellAlign == DataGridViewContentAlignment.BottomCenter)
                        {
                            flags |= TextFormatFlags.HorizontalCenter;
                        }
                        else if (cellAlign == DataGridViewContentAlignment.MiddleRight || cellAlign == DataGridViewContentAlignment.TopRight || cellAlign == DataGridViewContentAlignment.BottomRight)
                        {
                            flags |= TextFormatFlags.Right;
                        }
                        else
                        {
                            flags |= TextFormatFlags.Left;
                        }

                        var direction = dgv.Columns[e.ColumnIndex].HeaderCell.SortGlyphDirection;
                        bool isSorted = direction != SortOrder.None;
                        int pad = (cellAlign == DataGridViewContentAlignment.MiddleCenter || cellAlign == DataGridViewContentAlignment.TopCenter || cellAlign == DataGridViewContentAlignment.BottomCenter) ? 2 : 6;
                        // GridTextAlignment.AlignHeaderTo stores the cell text inset (in 96-dpi pixels) here.
                        int cellInset = dgv.Columns[e.ColumnIndex].HeaderCell.Style.Padding.Left;
                        if (pad == 6 && cellInset > 0) pad = (int)Math.Round(cellInset * dgv.DeviceDpi / 96.0);
                        var textRect = new Rectangle(e.CellBounds.Left + pad, e.CellBounds.Top, Math.Max(0, e.CellBounds.Width - (pad * 2) - (isSorted ? 12 : 0)), e.CellBounds.Height);
                        if (GridHeaderWrapping.IsEnabled(dgv))
                        {
                            flags &= ~(TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                            flags |= TextFormatFlags.WordBreak | TextFormatFlags.TextBoxControl;
                            int textHeight = TextRenderer.MeasureText(e.Graphics, headerText, headerFont,
                                new Size(Math.Max(1, textRect.Width), int.MaxValue), flags).Height;
                            textRect.Y += Math.Max(0, (textRect.Height - textHeight) / 2);
                            textRect.Height = textHeight;
                        }
                        TextRenderer.DrawText(e.Graphics, headerText, headerFont, textRect, Color.FromArgb(51, 65, 85), flags);

                        if (isSorted)
                        {
                            int arrowX = e.CellBounds.Right - 8;
                            int arrowY = e.CellBounds.Top + (e.CellBounds.Height / 2);
                            using var arrowBrush = new SolidBrush(Color.FromArgb(10, 116, 183));
                            Point[] pts = direction == SortOrder.Ascending
                                ? new Point[] { new Point(arrowX - 4, arrowY + 2), new Point(arrowX + 4, arrowY + 2), new Point(arrowX, arrowY - 3) }
                                : new Point[] { new Point(arrowX - 4, arrowY - 3), new Point(arrowX + 4, arrowY - 3), new Point(arrowX, arrowY + 2) };
                            e.Graphics.FillPolygon(arrowBrush, pts);
                        }
                    }

                    e.Handled = true;
                }
            };

            // So sánh giá trị gốc trong các ô có định dạng số, ngày hoặc hậu tố.
            dgv.SortCompare += (s, e) =>
            {
                if (e.CellValue1 == null && e.CellValue2 == null) { e.SortResult = 0; e.Handled = true; return; }
                if (e.CellValue1 == null) { e.SortResult = -1; e.Handled = true; return; }
                if (e.CellValue2 == null) { e.SortResult = 1; e.Handled = true; return; }

                string s1 = e.CellValue1.ToString()?.Trim() ?? "";
                string s2 = e.CellValue2.ToString()?.Trim() ?? "";

                if (e.CellValue1 is DateTime date1 && e.CellValue2 is DateTime date2)
                { e.SortResult = date1.CompareTo(date2); e.Handled = true; return; }
                string[] dateFormats = { "dd/MM/yyyy HH:mm:ss", "dd/MM/yyyy HH:mm", "dd/MM/yyyy", "yyyy-MM-dd HH:mm:ss", "yyyy-MM-dd" };
                if (DateTime.TryParseExact(s1, dateFormats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var fullDate1)
                    && DateTime.TryParseExact(s2, dateFormats, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out var fullDate2))
                { e.SortResult = fullDate1.CompareTo(fullDate2); e.Handled = true; return; }

                // 1. Direct or localized decimal/number comparison
                if (double.TryParse(s1.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double d1) &&
                    double.TryParse(s2.Replace(',', '.'), System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out double d2))
                {
                    e.SortResult = d1.CompareTo(d2);
                    e.Handled = true;
                    return;
                }

                // 2. Dates in format dd/MM/yyyy
                if (DateTime.TryParseExact(s1, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dt1) &&
                    DateTime.TryParseExact(s2, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dt2))
                {
                    e.SortResult = dt1.CompareTo(dt2);
                    e.Handled = true;
                    return;
                }

                // 2b. Dates with text suffix like "05/12/2026 (Còn 76 ngày)"
                if (s1.Length >= 10 && s2.Length >= 10 &&
                    DateTime.TryParseExact(s1.Substring(0, 10), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dtSub1) &&
                    DateTime.TryParseExact(s2.Substring(0, 10), "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out DateTime dtSub2))
                {
                    e.SortResult = dtSub1.CompareTo(dtSub2);
                    e.Handled = true;
                    return;
                }

                // 3. Formatted integers like "3 bài" or "5 articles"
                var m1 = System.Text.RegularExpressions.Regex.Match(s1, @"^(\d+)");
                var m2 = System.Text.RegularExpressions.Regex.Match(s2, @"^(\d+)");
                if (m1.Success && m2.Success && int.TryParse(m1.Groups[1].Value, out int n1) && int.TryParse(m2.Groups[1].Value, out int n2))
                {
                    e.SortResult = n1.CompareTo(n2);
                    e.Handled = true;
                    return;
                }

                // 4. Fallback string compare
                e.SortResult = string.Compare(s1, s2, StringComparison.CurrentCultureIgnoreCase);
                e.Handled = true;
            };

            dgv.RowsDefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.RowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.RowsDefaultCellStyle.Padding = new Padding(8, 6, 8, 6);
            dgv.RowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254); // Soft Sky Tint #E0F2FE
            dgv.RowsDefaultCellStyle.SelectionForeColor = TextPrimary;
            dgv.RowTemplate.Height = Px(72);
            dgv.RowTemplate.MinimumHeight = Px(48);
            dgv.ShowCellToolTips = true;
            if (enableContentSizing) EnableContentSizing(dgv);

            // Alternating rows
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(250, 251, 253);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 242, 254);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;
        }

        private static void EnableContentSizing(DataGridView grid)
        {
            bool queued = false;
            bool applying = false;
            bool manualWidths = false;
            bool dragging = false;
            var resizeTimer = new System.Windows.Forms.Timer { Interval = 160 };
            void Schedule()
            {
                if (queued || applying || grid.IsDisposed || !grid.IsHandleCreated) return;
                queued = true;
                grid.BeginInvoke(new Action(() =>
                {
                    queued = false;
                    if (grid.IsDisposed || dragging) return;
                    applying = true;
                    try
                    {
                        foreach (DataGridViewColumn column in grid.Columns)
                        {
                            string name = column.Name;
                            bool title = name == "TieuDe" || name == "BaiBao" || name == "TenSo";
                            bool singleLine = name == "TacGia" || name == "TenTacGia" || name == "TrangThai" || name == "DOI" || name == "Vong"
                                || (name == "PhanBien" && grid.Name == "dgvReviews");
                            if (title && !manualWidths)
                            {
                                column.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
                                column.Width = Math.Max(column.MinimumWidth, Math.Min(column.Width, (int)(grid.ClientSize.Width * 0.40)));
                            }
                            if (singleLine && !manualWidths)
                            {
                                column.DefaultCellStyle.WrapMode = DataGridViewTriState.False;
                                int width = TextRenderer.MeasureText(column.HeaderText, grid.ColumnHeadersDefaultCellStyle.Font ?? grid.Font).Width + 30;
                                foreach (DataGridViewRow row in grid.Rows)
                                {
                                    var cell = row.Cells[column.Index];
                                    width = Math.Max(width, TextRenderer.MeasureText(cell.FormattedValue?.ToString() ?? "", cell.InheritedStyle.Font ?? grid.Font).Width + 36);
                                }
                                column.Width = Math.Max(column.MinimumWidth, width);
                            }
                        }
                        DataGridViewColumn? titleColumn = null;
                        int occupied = SystemInformation.VerticalScrollBarWidth + 4;
                        foreach (DataGridViewColumn column in grid.Columns)
                        {
                            if (!column.Visible) continue;
                            if (column.Name == "TieuDe" || column.Name == "BaiBao" || column.Name == "TenSo") titleColumn = column;
                            else occupied += column.Width;
                        }
                        if (titleColumn != null && !manualWidths)
                            titleColumn.Width = Math.Max(Math.Max(titleColumn.MinimumWidth, 180), Math.Min(titleColumn.Width, grid.ClientSize.Width - occupied));
                        grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                        int minHeight = (int)Math.Round(48 * grid.DeviceDpi / 96.0);
                        grid.RowTemplate.MinimumHeight = minHeight;
                        foreach (DataGridViewRow row in grid.Rows) row.MinimumHeight = minHeight;
                        grid.AutoResizeRows(DataGridViewAutoSizeRowsMode.AllCells);
                        grid.Invalidate();
                    }
                    finally { applying = false; }
                }));
            }
            grid.HandleCreated += (_, _) => Schedule();
            grid.RowsAdded += (_, _) => Schedule();
            grid.DataBindingComplete += (_, _) => Schedule();
            resizeTimer.Tick += (_, _) => { resizeTimer.Stop(); Schedule(); };
            grid.MouseDown += (_, e) =>
            {
                if (e.Button == MouseButtons.Left && grid.HitTest(e.X, e.Y).Type == DataGridViewHitTestType.ColumnHeader)
                {
                    dragging = true;
                    grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
                }
            };
            grid.MouseUp += (_, _) => { if (dragging) { dragging = false; Schedule(); } };
            grid.ColumnWidthChanged += (_, _) =>
            {
                if (applying) return;
                if (dragging) { manualWidths = true; return; }
                resizeTimer.Stop();
                resizeTimer.Start();
            };
            grid.Disposed += (_, _) => resizeTimer.Dispose();
            grid.SizeChanged += (_, _) => Schedule();
            grid.CellValueChanged += (_, _) => Schedule();
            Schedule();
        }

        public static void ApplyCompactGridStyle(DataGridView dgv, int rowHeight = 66)
        {
            ApplyModernGridStyle(dgv, enableContentSizing: false);
            int Px(int n) => (int)Math.Round(n * dgv.DeviceDpi / 96.0);
            dgv.RowTemplate.Height = Px(rowHeight);
            dgv.RowTemplate.MinimumHeight = Px(44);
            dgv.RowsDefaultCellStyle.Padding = new Padding(6, 5, 6, 5);
            dgv.AlternatingRowsDefaultCellStyle.Padding = new Padding(6, 5, 6, 5);
        }

        public static void ApplyPrimaryButton(QL_TapChi_WinForms.UI.Components.ModernButton btn)
        {
            btn.NormalColor = ButtonPalette.Primary;
            btn.HoverColor = ButtonPalette.PrimaryHover;
            btn.PressedColor = ButtonPalette.PrimaryPressed;
            btn.BorderColor = Color.Transparent;
            btn.ForeColor = Color.White;
            btn.Font = FontBodyBold;
        }

        public static void ApplySecondaryButton(QL_TapChi_WinForms.UI.Components.ModernButton btn)
        {
            btn.NormalColor = ButtonPalette.Neutral;
            btn.HoverColor = Color.FromArgb(243, 248, 253);
            btn.BorderColor = Color.FromArgb(203, 213, 225);
            btn.ForeColor = TextPrimary;
            btn.Font = FontBodyBold;
        }

        public static void ApplyDangerButton(QL_TapChi_WinForms.UI.Components.ModernButton btn)
        {
            btn.NormalColor = Color.FromArgb(254, 242, 242);
            btn.HoverColor = Color.FromArgb(254, 226, 226);
            btn.PressedColor = Color.FromArgb(254, 202, 202);
            btn.BorderColor = Color.FromArgb(254, 202, 202);
            btn.ForeColor = Color.FromArgb(220, 38, 38);
            btn.Font = FontBodyBold;
        }

        // The order is the visual order, left to right. Re-measure after translation or DPI changes.
        public static void ArrangeFooterButtons(Panel panel, params Button[] buttons)
        {
            bool arranging = false;
            void Arrange()
            {
                if (arranging || panel.IsDisposed || panel.ClientSize.Width <= 0) return;
                arranging = true;
                try
                {
                    int Px(int n) => (int)Math.Round(n * panel.DeviceDpi / 96f);
                    int gap = Px(10), edge = Px(16), top = Px(10);
                    int available = Math.Max(1, panel.ClientSize.Width - edge * 2);
                    var rows = new System.Collections.Generic.List<System.Collections.Generic.List<Button>>();
                    var row = new System.Collections.Generic.List<Button>();
                    int used = 0, height = Px(40);
                    foreach (var button in buttons)
                    {
                        if (!button.Visible) continue;
                        button.Dock = DockStyle.None;
                        button.Anchor = AnchorStyles.Top | AnchorStyles.Left;
                        button.AutoSize = false;
                        var size = button.GetPreferredSize(Size.Empty);
                        int width = Math.Min(available, Math.Max(Px(90), size.Width));
                        height = Math.Max(height, size.Height);
                        if (row.Count > 0 && used + gap + width > available)
                        {
                            rows.Add(row);
                            row = new System.Collections.Generic.List<Button>();
                            used = 0;
                        }
                        button.Width = width;
                        used += (row.Count > 0 ? gap : 0) + width;
                        row.Add(button);
                    }
                    if (row.Count > 0) rows.Add(row);
                    foreach (var current in rows)
                    {
                        int width = gap * (current.Count - 1);
                        foreach (var button in current) width += button.Width;
                        int left = panel.ClientSize.Width - edge - width;
                        foreach (var button in current)
                        {
                            button.SetBounds(left, top, button.Width, height);
                            left += button.Width + gap;
                        }
                        top += height + gap;
                    }
                    if (rows.Count > 0) panel.Height = top + Px(10) - gap;
                }
                finally { arranging = false; }
            }
            panel.Layout += (_, _) => Arrange();
            panel.DpiChangedAfterParent += (_, _) => Arrange();
            foreach (var button in buttons)
            {
                button.TextChanged += (_, _) => Arrange();
                button.FontChanged += (_, _) => Arrange();
                button.VisibleChanged += (_, _) => Arrange();
            }
            Arrange();
        }

        public static GraphicsPath CreateRoundedRectangle(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            var arc = new Rectangle(bounds.Location, new Size(diameter, diameter));

            if (bounds.Width <= 0 || bounds.Height <= 0) return path;

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
