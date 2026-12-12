using System;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcAdminDashboard : UserControl
    {
        public event Action<string>? OnNavigateRequested;
        private CancellationTokenSource? _loadCts;
        private string? _loadError;
        private bool _hasLoadedAdminData;
        private bool _loading;

        public UcAdminDashboard()
        {
            InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            QL_TapChi_WinForms.UI.Workflow.ThesisUiScope.Apply(this);


            btnViewAllAudit.Visible = WorkspaceService.CanOpen(WorkspaceSection.AuditLog);
            if (btnBackupQuick != null)
            {
                btnBackupQuick.Visible = BackupRestoreService.HasAuthorizedBackupApi();
            }

            SetupCustomStyles();
            SetupCustomEvents();

            ConfigureLocalMetricsLayout();

            pnlTop.Resize += (_, _) => ArrangeTopHeader();
            pnlActionBar.Resize += (_, _) => ArrangeActionBar();
            split.SizeChanged += (_, _) => AdjustSplitter();

            ArrangeTopHeader();
            ArrangeActionBar();
            AdjustSplitter();

            if (!DesignMode)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
                Disposed += (_, _) => LanguageService.OnLanguageChanged -= ApplyLanguage;
            }
        }

        protected override void OnHandleDestroyed(EventArgs e)
        {
            if (RecreatingHandle)
            {
                base.OnHandleDestroyed(e);
                return;
            }
            LanguageService.OnLanguageChanged -= ApplyLanguage;
            CancelPendingRead();
            base.OnHandleDestroyed(e);
        }

        private void CancelPendingRead()
        {
            var previous = _loadCts;
            _loadCts = null;
            if (previous == null) return;
            try { previous.Cancel(); }
            catch (ObjectDisposedException) { }
        }

        private void SetupCustomStyles()
        {
            lblHeaderTitle.Font = UITheme.FontTitle;
            lblHeaderTitle.AutoSize = false;
            lblHeaderTitle.ForeColor = UITheme.TextPrimary;
            lblHeaderTitle.UseMnemonic = false;

            lblAdminGreeting.Font = UITheme.FontSmall;
            lblAdminGreeting.AutoSize = false;
            lblAdminGreeting.ForeColor = UITheme.TextSecondary;
            lblAdminGreeting.UseMnemonic = false;
            lblAdminGreeting.Visible = false;

            lblEyebrow.UseMnemonic = false;
            lblEyebrow.Visible = false;

            UITheme.ApplySecondaryButton(btnRefresh);
            btnRefresh.BorderRadius = 6;
            btnRefresh.Font = UITheme.FontSmallBold;

            btnGoUsers.NormalColor = ButtonPalette.Primary;
            btnGoUsers.UseConfiguredColors = true;
            btnGoUsers.HoverColor = ButtonPalette.PrimaryHover;
            btnGoUsers.PressedColor = Color.FromArgb(10, 116, 183);
            btnGoUsers.BorderColor = Color.Transparent;
            btnGoUsers.ForeColor = Color.White;
            btnGoUsers.Font = UITheme.FontBodyBold;
            btnGoUsers.BorderRadius = 6;

            lblRightTitle.Font = UITheme.FontSection;
            lblRightTitle.ForeColor = UITheme.TextPrimary;
            lblRightTitle.UseMnemonic = false;

            lblLeftTitle.Font = UITheme.FontSection;
            lblLeftTitle.ForeColor = UITheme.TextPrimary;
            lblLeftTitle.UseMnemonic = false;

            pnlTop.BackColor = Color.White;
            pnlLeftCard.BackColor = Color.White;
            pnlRightCard.BackColor = Color.White;
            pnlContent.BackColor = UITheme.AppBackground;
            pnlActionBar.BackColor = UITheme.AppBackground;

            UITheme.ApplyModernGridStyle(dgvRolesDistribution, enableContentSizing: false);
            dgvRolesDistribution.RowTemplate.Height = 44;
            colVaiTro.DefaultCellStyle.Font = UITheme.FontBody;
            colVaiTro.DefaultCellStyle.ForeColor = UITheme.TextPrimary;
            colVaiTro.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colSoLuong.DefaultCellStyle.Font = UITheme.FontBodyBold;
            colSoLuong.DefaultCellStyle.ForeColor = UITheme.TextPrimary;
            colSoLuong.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;

            UITheme.ApplyModernGridStyle(dgvRecentAudit, enableContentSizing: false);
            dgvRecentAudit.RowTemplate.Height = 52;
            colThoiGian.DefaultCellStyle.Font = UITheme.FontSmallBold;
            colThoiGian.DefaultCellStyle.ForeColor = UITheme.TextSecondary;
            colThoiGian.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            colNguoiThucHien.DefaultCellStyle.Font = UITheme.FontBodyBold;
            colNguoiThucHien.DefaultCellStyle.ForeColor = UITheme.TextPrimary;
            colHanhDong.DefaultCellStyle.Font = UITheme.FontBody;
            colHanhDong.DefaultCellStyle.ForeColor = UITheme.TextPrimary;
            colHanhDong.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvRecentAudit.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            foreach (var grid in new[] { dgvRecentAudit, dgvRolesDistribution })
            {
                grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
                grid.ColumnHeadersHeight = (int)Math.Round(48 * DeviceDpi / 96.0);
                grid.DpiChangedAfterParent += (_, _) => grid.ColumnHeadersHeight = (int)Math.Round(48 * DeviceDpi / 96.0);
                grid.CellPainting += (_, args) =>
                {
                    if (args.RowIndex != -1 || args.ColumnIndex < 0 || args.Graphics == null) return;
                    args.Paint(args.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.Border);
                    var bounds = Rectangle.Inflate(args.CellBounds, -8, -4);
                    var direction = grid.Columns[args.ColumnIndex].HeaderCell.SortGlyphDirection;
                    if (direction != SortOrder.None)
                    {
                        bounds.Width = Math.Max(1, bounds.Width - 14);
                        int x = args.CellBounds.Right - 9;
                        int y = args.CellBounds.Top + args.CellBounds.Height / 2;
                        using var brush = new SolidBrush(UITheme.TextPrimary);
                        args.Graphics.FillPolygon(brush, direction == SortOrder.Ascending
                            ? new[] { new Point(x - 4, y + 2), new Point(x + 4, y + 2), new Point(x, y - 3) }
                            : new[] { new Point(x - 4, y - 2), new Point(x + 4, y - 2), new Point(x, y + 3) });
                    }
                    TextRenderer.DrawText(args.Graphics, args.FormattedValue?.ToString() ?? "",
                        args.CellStyle?.Font ?? grid.Font, bounds, UITheme.TextPrimary,
                        TextFormatFlags.WordBreak | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix
                        | TextFormatFlags.PreserveGraphicsClipping);
                    args.Handled = true;
                };
                foreach (DataGridViewColumn column in grid.Columns)
                {
                    column.MinimumWidth = 30;
                    column.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                }
                grid.CellToolTipTextNeeded += (_, args) =>
                {
                    if (args.RowIndex >= 0 && args.ColumnIndex >= 0)
                        args.ToolTipText = grid.Rows[args.RowIndex].Cells[args.ColumnIndex].Value?.ToString() ?? "";
                };
            }
            colThoiGian.FillWeight = 23;
            colNguoiThucHien.FillWeight = 28;
            colHanhDong.FillWeight = 49;
            colVaiTro.FillWeight = 68;
            colSoLuong.FillWeight = 32;

            EditorialLayout.ShowEmptyState(dgvRolesDistribution, () =>
            {
                bool en = LanguageService.CurrentLanguage == "en";
                if (_loading) return en ? "Loading roles…" : "Đang tải vai trò…";
                if (_loadError != null) return en ? "Unable to load roles. Close and reopen this screen." : "Chưa tải được vai trò. Đóng và mở lại màn này.";
                return en ? "No role data." : "Chưa có dữ liệu vai trò.";
            });

            EditorialLayout.ShowEmptyState(dgvRecentAudit, () =>
            {
                bool isEn = LanguageService.CurrentLanguage == "en";
                if (_loading) return isEn ? "Loading recent events…" : "Đang tải hoạt động gần đây…";
                if (_loadError != null)
                    return isEn ? "Unable to load recent events. Close and reopen this screen." : "Chưa tải được hoạt động gần đây. Đóng và mở lại màn này.";
                return isEn ? "No recent events." : "Chưa có hoạt động nào gần đây.";
            });
        }

        private void SetupCustomEvents()
        {
            pnlTop.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
            };

            pnlLeftCard.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawRectangle(p, 0, 0, pnlLeftCard.Width - 1, pnlLeftCard.Height - 1);
            };

            pnlRightCard.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawRectangle(p, 0, 0, pnlRightCard.Width - 1, pnlRightCard.Height - 1);
            };

            btnRefresh.Click += (s, e) => LoadData();
            btnGoUsers.Click += (s, e) => OnNavigateRequested?.Invoke("NguoiDung");
        }

        private void ConfigureLocalMetricsLayout()
        {
            bool arranging = false;
            void Arrange()
            {
                if (arranging || tblMetrics.IsDisposed) return;
                arranging = true;
                try
                {
                    int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
                    int available = tblMetrics.ClientSize.Width - tblMetrics.Padding.Horizontal;
                    int columns = available < Px(560) ? 1 : 3;
                    int rows = (3 + columns - 1) / columns;
                    tblMetrics.SuspendLayout();
                    tblMetrics.ColumnCount = columns;
                    tblMetrics.RowCount = rows;
                    tblMetrics.ColumnStyles.Clear();
                    tblMetrics.RowStyles.Clear();
                    for (int i = 0; i < columns; i++)
                        tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
                    for (int i = 0; i < rows; i++)
                        tblMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

                    var cards = new[] { cardUsers, cardReviewers, cardAuditCount };
                    for (int i = 0; i < cards.Length; i++)
                    {
                        tblMetrics.SetCellPosition(cards[i], new TableLayoutPanelCellPosition(i % columns, i / columns));
                        cards[i].AccentColor = Color.Transparent;
                        cards[i].ValueFontSize = 20F;
                        cards[i].BoldTitle = true;
                        cards[i].Cursor = Cursors.Default;
                        cards[i].Margin = new Padding(
                            i % columns == 0 ? 0 : Px(4),
                            i / columns == 0 ? 0 : Px(4),
                            i % columns == columns - 1 ? 0 : Px(4),
                            i / columns == rows - 1 ? 0 : Px(4)
                        );
                    }
                    int cardH = Px(106);
                    tblMetrics.Height = rows * cardH + (rows - 1) * Px(8) + tblMetrics.Padding.Vertical;
                }
                finally
                {
                    tblMetrics.ResumeLayout(true);
                    arranging = false;
                }
            }
            tblMetrics.ClientSizeChanged += (_, _) => Arrange();
            tblMetrics.DpiChangedAfterParent += (_, _) => Arrange();
            Arrange();
        }

        private void ArrangeTopHeader()
        {
            if (pnlTop == null || pnlTop.IsDisposed) return;
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int padX = Px(24);
            int availW = pnlTop.ClientSize.Width;

            int btnH = Px(38);
            int btnW = Px(110);

            if (lblAdminGreeting.Visible && !string.IsNullOrWhiteSpace(lblAdminGreeting.Text))
            {
                int h = Px(76);
                pnlTop.Height = h;
                btnRefresh.SetBounds(availW - padX - btnW, (h - btnH) / 2, btnW, btnH);
                int textW = Math.Max(1, availW - padX * 2);
                lblHeaderTitle.SetBounds(padX, Px(10), textW, Px(28));
                lblAdminGreeting.SetBounds(padX, Px(40), textW, Px(22));
            }
            else
            {
                int h = Px(56);
                pnlTop.Height = h;
                btnRefresh.SetBounds(availW - padX - btnW, (h - btnH) / 2, btnW, btnH);
                int textW = Math.Max(1, availW - padX * 2);
                lblHeaderTitle.SetBounds(padX, (h - Px(28)) / 2, textW, Px(28));
            }
        }

        private void ArrangeActionBar()
        {
            if (pnlActionBar == null || pnlActionBar.IsDisposed) return;
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int padX = Px(24);
            int h = Px(46);
            pnlActionBar.Height = h;

            int btnH = Px(38);
            int goUsersW = Math.Max(Px(150), TextRenderer.MeasureText(btnGoUsers.Text, btnGoUsers.Font).Width + Px(32));
            btnGoUsers.SetBounds(padX, Px(4), goUsersW, btnH);

        }

        private void AdjustSplitter()
        {
            if (split != null) { split.Panel1Collapsed = true; split.IsSplitterFixed = true; return; }
            if (split == null || split.IsDisposed) return;
            int w = split.ClientSize.Width;
            int h = split.ClientSize.Height;
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            if (w < Px(120) || h < Px(120)) return;

            if (w < Px(700))
            {
                if (split.Orientation != Orientation.Horizontal)
                    split.Orientation = Orientation.Horizontal;
                int targetDist = Math.Max(Px(180), (int)(h * 0.60));
                if (targetDist > 0 && targetDist < h - Px(120))
                {
                    try { split.SplitterDistance = targetDist; } catch { }
                }
            }
            else
            {
                if (split.Orientation != Orientation.Vertical)
                    split.Orientation = Orientation.Vertical;
                int targetDist = (int)(w * 0.66);
                if (targetDist > Px(300) && targetDist < w - Px(200))
                {
                    try { split.SplitterDistance = targetDist; } catch { }
                }
            }
        }

        public void ApplyLanguage()
        {
            if (DesignMode) return;
            bool isEn = LanguageService.CurrentLanguage == "en";

            if (lblHeaderTitle != null)
                lblHeaderTitle.Text = isEn ? "System Overview" : "Tổng quan hệ thống";

            if (btnRefresh != null)
                btnRefresh.Text = isEn ? "Refresh" : "Làm mới";

            if (btnGoUsers != null)
                btnGoUsers.Text = isEn ? "Manage accounts" : "Quản lý tài khoản";


            if (cardUsers != null)
            {
                cardUsers.Title = isEn ? "Total accounts" : "Tổng tài khoản";
                cardUsers.Subtext = "";
            }

            if (cardReviewers != null)
            {
                cardReviewers.Title = isEn ? "Active accounts" : "Đang hoạt động";
                cardReviewers.Subtext = "";
            }

            if (cardAuditCount != null)
            {
                cardAuditCount.Title = isEn ? "Locked accounts" : "Đã khóa";
                cardAuditCount.Subtext = "";
            }

            if (cardDatabase != null)
            {
                cardDatabase.Title = isEn ? "API data" : "Dữ liệu hệ thống";
                cardDatabase.Value = _hasLoadedAdminData ? "API" : "—";
                cardDatabase.Subtext = "";
            }

            if (lblRightTitle != null)
                lblRightTitle.Text = isEn ? "Recent Activities" : "Hoạt động gần đây";

            if (lblLeftTitle != null)
                lblLeftTitle.Text = isEn ? "Role Distribution" : "Số tài khoản theo vai trò";

            if (dgvRolesDistribution != null)
            {
                if (dgvRolesDistribution.Columns["colVaiTro"] != null)
                    dgvRolesDistribution.Columns["colVaiTro"].HeaderText = isEn ? "System Role" : "Vai trò";
                if (dgvRolesDistribution.Columns["colSoLuong"] != null)
                    dgvRolesDistribution.Columns["colSoLuong"].HeaderText = isEn ? "Count" : "Số lượng";
            }

            if (dgvRecentAudit != null)
            {
                if (dgvRecentAudit.Columns["colThoiGian"] != null)
                    dgvRecentAudit.Columns["colThoiGian"].HeaderText = isEn ? "Timestamp" : "Thời điểm";
                if (dgvRecentAudit.Columns["colNguoiThucHien"] != null)
                    dgvRecentAudit.Columns["colNguoiThucHien"].HeaderText = isEn ? "User" : "Người thực hiện";
                if (dgvRecentAudit.Columns["colHanhDong"] != null)
                    dgvRecentAudit.Columns["colHanhDong"].HeaderText = isEn ? "Action Details" : "Nội dung";
            }

            if (btnViewAllAudit != null)
                btnViewAllAudit.Text = isEn ? "Audit Log" : "Xem nhật ký";

            if (btnBackupQuick != null)
                btnBackupQuick.Text = isEn ? "Backup" : "Sao lưu";

            if (dgvRolesDistribution != null && dgvRolesDistribution.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvRolesDistribution.Rows)
                {
                    if (row.Tag is string roleName)
                    {
                        row.Cells[0].Value = LanguageService.TranslateRole(roleName);
                    }
                }
            }

            if (dgvRecentAudit != null && dgvRecentAudit.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgvRecentAudit.Rows)
                {
                    if (row.Tag is QL_TapChi_WinForms.Models.RecentHistoryItem item)
                    {
                        row.Cells["colHanhDong"].Value = $"{LanguageService.TranslateStatus(item.TrangThaiMoi)} - {item.GhiChu}";
                    }
                }
            }

            if (_loadError != null)
                ShowLoadError(_loadError);
            else
                ArrangeTopHeader();
            ArrangeActionBar();
        }

        public void LoadData() => _ = LoadDataAsync();

        public async Task LoadDataAsync()
        {
            if (DesignMode || IsDisposed || Disposing || !WorkspaceService.CanOpen(WorkspaceSection.AdminOverview)) return;
            CancelPendingRead();
            var request = new CancellationTokenSource();
            _loadCts = request;
            var token = request.Token;
            long generation = JournalApiClient.CurrentSessionGeneration;
            var userId = AuthService.CurrentUser?.MaNguoiDung;
            _hasLoadedAdminData = false;
            _loading = true;
            _loadError = null;
            lblAdminGreeting.Visible = false;
            ArrangeTopHeader();
            dgvRolesDistribution.Rows.Clear();
            dgvRecentAudit.Rows.Clear();
            cardUsers.Value = cardReviewers.Value = cardDatabase.Value = cardAuditCount.Value = "—";
            btnRefresh.Enabled = false;
            btnGoUsers.Enabled = false;

            try
            {
                var usersTask = Task.Run(() => WorkspaceService.GetAccounts(WorkspaceSection.AdminOverview), token);
                var rolesTask = Task.Run(() => WorkspaceService.GetAdminRoleDistribution(), token);
                var historyTask = Task.FromResult(WorkspaceDataResult<QL_TapChi_WinForms.Models.RecentHistoryItem>.Loaded([]));
                await Task.WhenAll(usersTask, rolesTask, historyTask);

                if (token.IsCancellationRequested || IsDisposed || !WorkspaceService.CanOpen(WorkspaceSection.AdminOverview)
                    || JournalApiClient.CurrentSessionGeneration != generation || AuthService.CurrentUser?.MaNguoiDung != userId) return;

                if (!usersTask.Result.Success || !rolesTask.Result.Success || !historyTask.Result.Success)
                    throw new InvalidOperationException(usersTask.Result.Error ?? rolesTask.Result.Error ?? historyTask.Result.Error);

                _loadError = null;
                _hasLoadedAdminData = true;

                lblAdminGreeting.Text = "";
                lblAdminGreeting.Visible = false;

                var accounts=usersTask.Result.Items.DistinctBy(u=>u.MaNguoiDung).ToList();
                cardUsers.Value = accounts.Count.ToString();
                cardReviewers.Value = accounts.Count(u=>u.TrangThai).ToString();
                cardDatabase.Value = "API";
                cardDatabase.Subtext = "";
                cardAuditCount.Value = accounts.Count(u=>!u.TrangThai).ToString();

                dgvRolesDistribution.Rows.Clear();
                foreach (var role in rolesTask.Result.Items)
                {
                    int index = dgvRolesDistribution.Rows.Add(LanguageService.TranslateRole(role.TenVaiTro), role.SoLuong.ToString());
                    dgvRolesDistribution.Rows[index].Tag = role.TenVaiTro;
                }

                dgvRecentAudit.Rows.Clear();
                foreach (var item in historyTask.Result.Items.OrderByDescending(item => item.NgayChuyen))
                {
                    int index = dgvRecentAudit.Rows.Add(
                        item.NgayChuyen == default ? "—" : item.NgayChuyen.ToString("dd/MM/yyyy HH:mm"),
                        item.HoTen,
                        $"{LanguageService.TranslateStatus(item.TrangThaiMoi)} - {item.GhiChu}");
                    dgvRecentAudit.Rows[index].Tag = item;
                }
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested && !IsDisposed && WorkspaceService.CanOpen(WorkspaceSection.AdminOverview)
                    && JournalApiClient.CurrentSessionGeneration == generation && AuthService.CurrentUser?.MaNguoiDung == userId)
                    ShowLoadError(ex.Message);
            }
            finally
            {
                if (ReferenceEquals(_loadCts, request))
                {
                    _loadCts = null;
                    _loading = false;
                    if (!IsDisposed)
                    {
                        bool allowed = WorkspaceService.CanOpen(WorkspaceSection.AdminOverview)
                            && JournalApiClient.CurrentSessionGeneration == generation && AuthService.CurrentUser?.MaNguoiDung == userId;
                        btnRefresh.Enabled = allowed;
                        btnGoUsers.Enabled = allowed;
                        ArrangeTopHeader();
                        ArrangeActionBar();
                    }
                }
                request.Dispose();
            }
        }

        private void ShowLoadError(string error)
        {
            _loadError = error;
            _hasLoadedAdminData = false;
            cardUsers.Value = cardReviewers.Value = cardDatabase.Value = cardAuditCount.Value = "—";
            cardDatabase.Subtext = "";
            dgvRolesDistribution.Rows.Clear();
            dgvRecentAudit.Rows.Clear();
            lblAdminGreeting.Text = LanguageService.CurrentLanguage == "en"
                ? "Unable to load system data. Close and reopen this screen."
                : "Chưa tải được dữ liệu hệ thống. Đóng và mở lại màn này.";
            lblAdminGreeting.ForeColor = UITheme.Danger;
            lblAdminGreeting.Visible = true;
            ArrangeTopHeader();
        }
    }
}
