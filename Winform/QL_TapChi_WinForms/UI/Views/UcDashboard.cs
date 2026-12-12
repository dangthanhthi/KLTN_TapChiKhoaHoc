using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Forms;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcDashboard : UserControl
    {
        private string? _loadError;
        private bool _loading;
        private bool _deltaOverviewRows;
        private int? _restoreSelectionId;
        private long _sourceGeneration = -1;
        private long _dataRevision = -1;
        private Task _overviewReadTask = Task.CompletedTask;
        private NguoiDungService.SelfProfilePin? _overviewReadPin, _overviewSourcePin;
        private long _overviewReadRevision = -1;
        private long _overviewReadAt;
        private string? _overviewSignature;
        public void EnsureLoaded() => _ = RequestOverviewRead(force: false);
        private int? _sourceUserId;
        private CancellationTokenSource? _loadCts;
        private WorkspaceSection? _selectedSectionFilter;
        private string _searchKeyword = "";
        private List<BaiBao> _allArticles = new();
        private List<PhanCongPhanBien> _allAssignments = new();
        private ILookup<int, PhanCongPhanBien> _assignmentsLookup = Enumerable.Empty<PhanCongPhanBien>().ToLookup(x => x.MaBaiBao);

#pragma warning disable CS0067
        public event Action<string>? OnNavigateRequested;
#pragma warning restore CS0067

        public UcDashboard()
        {
            InitializeComponent();
        if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            SetupCustomStyles();
            SetupCustomEvents();
            SetupGridColumns();
            AlignOverviewColumns();
            ConfigureLocalMetricsLayout();
            ConfigureOverviewFilters();
            AutoScroll = false;
            pnlContent.Padding = new Padding(16, 4, 16, 4);
            pnlCard.Padding = new Padding(8);
            EditorialLayout.ConfigureProportionalGrid(dgvRecent,
                ("TieuDe", 220, 58), ("TacGia", 150, 42));
            dgvRecent.RowsDefaultCellStyle.Padding = dgvRecent.AlternatingRowsDefaultCellStyle.Padding = new Padding(8, 2, 8, 2);
            dgvRecent.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;
            WorkspaceRowDensity.BindRows(dgvRecent, MeasureOverviewRow);

            if (!DesignMode)
            {
                ApplyLanguage();
                LanguageService.OnLanguageChanged += ApplyLanguage;
            }
        }

        private void SetupCustomStyles()
        {
            lblHeaderTitle.Font = UITheme.FontTitle;
            lblHeaderTitle.ForeColor = UITheme.TextPrimary;
            lblHeaderTitle.UseMnemonic = false;

            lblUserGreeting.Font = UITheme.FontSmall;
            lblUserGreeting.ForeColor = UITheme.TextSecondary;
            lblUserGreeting.UseMnemonic = false;

            lblEyebrow.Visible = false;

            UITheme.ApplySecondaryButton(btnRefresh);
            btnRefresh.Visible = false;
            btnRefresh.TabStop = false;
            btnRefresh.BorderRadius = 6;
            btnRefresh.Font = UITheme.FontSmallBold;

            lblGridTitle.Font = UITheme.FontSection;
            lblGridTitle.ForeColor = UITheme.TextPrimary;
            lblGridTitle.UseMnemonic = false;

            lblTableCount.Font = UITheme.FontSmall;
            lblTableCount.ForeColor = UITheme.TextSecondary;
            lblTableCount.UseMnemonic = false;

            pnlFilterPill.BackColor = Color.White;
            lblFilterBadge.Font = UITheme.FontSmallBold;
            lblFilterBadge.ForeColor = Color.Black;
            lblFilterBadge.BackColor = Color.Transparent;

            btnResetFilter.FlatStyle = FlatStyle.Flat;
            btnResetFilter.FlatAppearance.BorderSize = 0;
            btnResetFilter.BackColor = Color.Transparent;
            btnResetFilter.ForeColor = Color.Black;
            btnResetFilter.Font = UITheme.FontSmallBold;
            btnResetFilter.Cursor = Cursors.Hand;
            btnResetFilter.AutoSize = true;

            txtSearch.Font = UITheme.FontBody;
            txtSearch.ForeColor = UITheme.TextPrimary;
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.FixedSingle;

            btnOpenDossier.NormalColor = UITheme.Primary;
            btnOpenDossier.UseConfiguredColors = true;
            btnOpenDossier.HoverColor = UITheme.PrimaryHover;
            btnOpenDossier.PressedColor = Color.FromArgb(10, 116, 183);
            btnOpenDossier.BorderColor = Color.Transparent;
            btnOpenDossier.ForeColor = Color.White;
            btnOpenDossier.Font = UITheme.FontBodyBold;
            btnOpenDossier.BorderRadius = 6;
            btnOpenDossier.Enabled = false;
            btnOpenDossier.Visible = false;

            pnlCard.BackColor = Color.White;
            pnlCardHeader.BackColor = Color.White;
            pnlContent.BackColor = UITheme.AppBackground;

            UITheme.ApplyModernGridStyle(dgvRecent, enableContentSizing: false);
            dgvRecent.RowTemplate.Height = (int)Math.Ceiling(64 * DeviceDpi / 96.0);
            dgvRecent.RowTemplate.MinimumHeight = (int)Math.Ceiling(60 * DeviceDpi / 96.0);
            dgvRecent.ColumnHeadersHeight = (int)Math.Ceiling(40 * DeviceDpi / 96.0);
            dgvRecent.ShowCellToolTips = true;
            EditorialLayout.ShowEmptyState(dgvRecent, () =>
            {
                if (_loading) return LanguageService.CurrentLanguage == "en" ? "Loading manuscripts…" : "Đang tải bản thảo…";
                if (_loadError != null)
                    return LanguageService.CurrentLanguage == "en"
                        ? "Unable to load work data. Reopen this section to retry."
                        : "Chưa tải được công việc. Mở lại mục này để thử lại.";
                if (_allArticles.Count == 0)
                    return LanguageService.CurrentLanguage == "en"
                        ? "No manuscripts available in your editorial scope."
                        : "Chưa có bản thảo nào trong phạm vi biên tập.";
                return LanguageService.CurrentLanguage == "en"
                    ? "No manuscripts match the current filter or search criteria."
                    : "Không có bản thảo nào phù hợp với bộ lọc hoặc từ khóa tìm kiếm.";
            });

            pnlTop.Resize += (_, _) => ArrangeTopHeader();
            pnlCardHeader.Resize += (_, _) => ArrangeCardHeader();
        }

        private void SetupCustomEvents()
        {
            pnlTop.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawLine(p, 0, pnlTop.Height - 1, pnlTop.Width, pnlTop.Height - 1);
            };

            pnlCard.Paint += (s, e) =>
            {
                using var p = new Pen(UITheme.BorderColor, 1);
                e.Graphics.DrawRectangle(p, 0, 0, pnlCard.Width - 1, pnlCard.Height - 1);
            };

            btnRefresh.Click += (s, e) => LoadData();

            cardScreening.Click += (s, e) => ToggleSectionFilter(WorkspaceSection.Intake);
            cardReview.Click += (s, e) => ToggleSectionFilter(WorkspaceSection.PeerReview);
            cardDecision.Click += (s, e) => ToggleSectionFilter(WorkspaceSection.Revisions);
            cardPublished.Click += (s, e) => ToggleSectionFilter(WorkspaceSection.Copyediting);

            btnResetFilter.Click += (s, e) => ResetOverviewFilters();

            txtSearch.TextChanged += (s, e) =>
            {
                _searchKeyword = txtSearch.Text;
                ApplyTableFilterAndRender();
            };

            btnOpenDossier.Click += (s, e) => OpenSelectedArticleDetail();

            dgvRecent.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex >= 0) BeginInvoke(new Action(OpenSelectedArticleDetail));
            };

            dgvRecent.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.Handled = true;
                    BeginInvoke(new Action(OpenSelectedArticleDetail));
                }
            };

            void UpdateOpenAction()
            {
                bool hasSelection = dgvRecent.CurrentRow != null && dgvRecent.CurrentRow.Tag is BaiBao b && b.MaBaiBao > 0;
                btnOpenDossier.Enabled = hasSelection && dgvRecent.CurrentRow!.Selected && CanUseLoadedOverview;
                btnOpenDossier.Visible = false;
            }
            dgvRecent.SelectionChanged += (s, e) => UpdateOpenAction();
            dgvRecent.CurrentCellChanged += (s, e) => UpdateOpenAction();

            dgvRecent.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvRecent.Columns[e.ColumnIndex].Name == "colAction")
                {
                    dgvRecent.ClearSelection();
                    dgvRecent.Rows[e.RowIndex].Selected = true;
                    dgvRecent.CurrentCell = dgvRecent.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    BeginInvoke(new Action(OpenSelectedArticleDetail));
                }
            };

            dgvRecent.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvRecent.Columns[e.ColumnIndex].Name == "colAction")
                    dgvRecent.Cursor = Cursors.Hand;
                else
                    dgvRecent.Cursor = Cursors.Default;
            };
            dgvRecent.CellMouseLeave += (s, e) => dgvRecent.Cursor = Cursors.Default;

            dgvRecent.CellPainting += DgvRecent_CellPainting;
            dgvRecent.CellToolTipTextNeeded += (s, e) =>
            {
                if (e.RowIndex < 0 || e.RowIndex >= dgvRecent.Rows.Count) return;
                if (dgvRecent.Rows[e.RowIndex].Tag is not BaiBao b) return;

                bool isEn = LanguageService.CurrentLanguage == "en";
                string dateStr = (b.HasUpdatedDate && b.NgayCapNhat != default && b.NgayCapNhat.Year > 1900)
                    ? b.NgayCapNhat.ToString("dd/MM/yyyy HH:mm")
                    : "—";
                string author = string.IsNullOrWhiteSpace(b.TenTacGia) ? "—" : b.TenTacGia;
                string field = string.IsNullOrWhiteSpace(b.TenChuyenNganh) ? "—" : LanguageService.TranslateField(b.TenChuyenNganh);
                string status = ArticleListStatus.Display(b);
                string handler = WorkflowHandlerText.Resolve(b, isEn);
                string nextAction = GetNextActionText(b, isEn);

                e.ToolTipText = isEn
                    ? $"[{b.MaDinhDanh}] {b.TieuDe}\nAuthor: {author}\nField: {field}\nUpdated: {dateStr}\nStatus: {status}\nNext handler: {handler}\nNext: {nextAction}"
                    : $"[{b.MaDinhDanh}] {b.TieuDe}\nTác giả: {author}\nChuyên ngành: {field}\nCập nhật: {dateStr}\nTình trạng: {status}\nNgười xử lý: {handler}\nViệc tiếp: {nextAction}";
            };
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
                    int columns = available < Px(640) ? 2 : 4;
                    int rows = (4 + columns - 1) / columns;
                    tblMetrics.SuspendLayout();
                    tblMetrics.ColumnCount = columns;
                    tblMetrics.RowCount = rows;
                    tblMetrics.ColumnStyles.Clear();
                    tblMetrics.RowStyles.Clear();
                    for (int i = 0; i < columns; i++)
                        tblMetrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / columns));
                    for (int i = 0; i < rows; i++)
                        tblMetrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100f / rows));

                    var cards = new[] { cardScreening, cardReview, cardDecision, cardPublished };
                    for (int i = 0; i < cards.Length; i++)
                    {
                        tblMetrics.SetCellPosition(cards[i], new TableLayoutPanelCellPosition(i % columns, i / columns));
                        cards[i].AccentColor = Color.Transparent;
                        cards[i].ValueFontSize = 24f;
                        cards[i].InlineValue = true;
                        cards[i].BoldTitle = true;
                        cards[i].Margin = new Padding(
                            0,
                            0,
                            i % columns == columns - 1 ? 0 : Px(10),
                            i < cards.Length - columns ? Px(8) : 0
                        );
                    }
                    int cardH = Px(72);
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
            int h = Px(48);
            pnlTop.Height = h;
            int padX = Px(24);
            int availW = pnlTop.ClientSize.Width;

            int btnH = Px(40);
            int btnW = Px(110);
            btnRefresh.SetBounds(availW - padX - btnW, (h - btnH) / 2, btnW, btnH);

            int textW = Math.Max(1, availW - padX * 2);
            int titleH = TextRenderer.MeasureText("Ag", lblHeaderTitle.Font).Height + Px(2);
            int topY = Math.Max(0, (h - titleH) / 2);
            lblHeaderTitle.SetBounds(padX, topY, textW, titleH);
        }

        private void ArrangeCardHeader()
        {
            if (pnlCardHeader == null || pnlCardHeader.IsDisposed) return;
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int availW = pnlCardHeader.ClientSize.Width;

            int row1Y = Px(6);
            lblGridTitle.Location = new Point(0, row1Y + Math.Max(0, (Px(30) - lblGridTitle.PreferredHeight) / 2));
            int countW = lblTableCount.PreferredWidth;
            lblTableCount.SetBounds(Math.Max(lblGridTitle.Right + Px(16), availW - countW), row1Y + Math.Max(0, (Px(30) - lblTableCount.PreferredHeight) / 2), countW, Px(30));

            int row2Y = Px(38);
            int btnH = Px(40);
            int btnW = btnOpenDossier != null && btnOpenDossier.Visible ? Math.Max(Px(130), btnOpenDossier.PreferredSize.Width) : 0;

            pnlFilterPill.AutoSize = false;
            lblFilterBadge.Location = new Point(0, Math.Max(0, (btnH - lblFilterBadge.PreferredHeight) / 2));
            btnResetFilter.AutoSize = false;
            btnResetFilter.SetBounds(lblFilterBadge.Right + Px(12), 0,
                TextRenderer.MeasureText(btnResetFilter.Text, btnResetFilter.Font).Width + Px(24), btnH);
            int statusWidth = btnResetFilter.Visible ? btnResetFilter.Right : lblFilterBadge.Right;
            int filterWidth = TextRenderer.MeasureText(_overviewFilterButton.Text, _overviewFilterButton.Font).Width + Px(28);
            int gap = Px(10);
            int searchW = Math.Min(availW, Math.Min(Px(320), Math.Max(Px(200), availW - statusWidth - filterWidth - btnW - 3 * gap)));
            _overviewSearchFrame.SetBounds(0, row2Y, searchW, btnH);
            txtSearch.SetBounds(Px(10), Math.Max(0, (btnH - txtSearch.PreferredHeight) / 2), Math.Max(1, searchW - Px(20)), txtSearch.PreferredHeight);
            int x = searchW + gap, y = row2Y;
            void Place(Control control, int width)
            {
                if (x > 0 && x + width > availW) { x = 0; y += btnH + gap; }
                control.SetBounds(x, y, width, btnH);
                x = control.Right + gap;
            }
            // The existing toggle becomes Clear while filtering, so keep it after the status.
            if (!HasOverviewFilters) Place(_overviewFilterButton, filterWidth);
            Place(pnlFilterPill, statusWidth);
            if (HasOverviewFilters) Place(_overviewFilterButton, filterWidth);
            if (btnOpenDossier != null && btnOpenDossier.Visible)
            {
                if (x > 0 && x + btnW > availW) { x = 0; y += btnH + gap; }
                btnOpenDossier.SetBounds(Math.Max(x, availW - btnW), y, btnW, btnH);
            }
            _overviewSearchFrame.TabIndex = 0;
            _overviewFilterButton.TabIndex = HasOverviewFilters ? 2 : 1;
            pnlFilterPill.TabIndex = HasOverviewFilters ? 1 : 2;
            pnlCardHeader.Height = y + btnH + Px(8);
        }

        private void SetupGridColumns()
        {
            dgvRecent.Columns.Clear();
            bool isEn = LanguageService.CurrentLanguage == "en";
            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);

            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MaDinhDanh",
                HeaderText = LanguageService.Get("Col_ArticleCode"),
                Visible = false
            });

            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TieuDe",
                HeaderText = isEn ? "Manuscript" : "Bản thảo",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 58f,
                MinimumWidth = Px(220),
                Visible = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True
                }
            });

            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ChuyenNganh",
                HeaderText = LanguageService.Get("Col_Field"),
                Visible = false
            });

            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TacGia",
                HeaderText = isEn ? "Author / Field" : "Tác giả / Chuyên ngành",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
                FillWeight = 42f,
                MinimumWidth = Px(150),
                Visible = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    WrapMode = DataGridViewTriState.True
                }
            });

            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TrangThai",
                HeaderText = WorkflowHandlerText.Header(isEn),
                Width = Px(155),
                MinimumWidth = Px(145),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Visible = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                }
            });

            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "NgayCapNhat",
                HeaderText = LanguageService.Get("Col_UpdatedDate"),
                Width = Px(160),
                MinimumWidth = Px(150),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Visible = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = UITheme.FontSmall,
                    ForeColor = UITheme.TextSecondary,
                    Alignment = DataGridViewContentAlignment.MiddleLeft
                }
            });

            dgvRecent.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colAction",
                HeaderText = isEn ? "Action" : "Thao tác",
                Width = Px(145),
                MinimumWidth = Px(135),
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Visible = true,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            });

            AlignOverviewColumns();
        }

        private void AlignOverviewColumns()
        {
            GridTextAlignment.Set(dgvRecent, DataGridViewContentAlignment.MiddleLeft, "TieuDe", "TacGia", "TrangThai", "NgayCapNhat");
            GridTextAlignment.Set(dgvRecent, DataGridViewContentAlignment.MiddleCenter, "colAction");
            GridTextAlignment.AlignHeaderTo(dgvRecent, 10, "TieuDe", "TacGia", "TrangThai", "NgayCapNhat");
        }

        private static string GetNextActionText(BaiBao b, bool en)
        {
            string work = QL_TapChi_WinForms.UI.Workflow.ThesisWorkflowText.Describe(b.WorkflowState, en);
            if (!string.IsNullOrWhiteSpace(work)) return work;
            return b.TrangThai switch
            {
                "Mới nộp" or "Chờ sơ duyệt" => en ? "Check manuscript" : "Kiểm tra hồ sơ ban đầu",
                "Đang sơ duyệt" => en ? "Continue screening" : "Tiếp tục kiểm tra hồ sơ",
                "Chờ phản biện" => en ? "Assign reviewer" : "Phân công phản biện",
                "Đang phản biện" => en ? "Track review progress" : "Theo dõi tiến độ phản biện",
                "Chờ quyết định" => en ? "Review proposal" : "Xem xét kết quả phản biện",
                "Yêu cầu chỉnh sửa" => en ? "Await author revisions" : "Chờ tác giả nộp bản sửa",
                "Đang chế bản" => en ? "Prepare publication" : "Kiểm tra bản in thử",
                "Chấp nhận đăng" => en ? "Ready to publish" : "Chuẩn bị xuất bản",
                "Xuất bản" => en ? "Published" : "Đã phát hành",
                _ => en ? "Check dossier" : "Kiểm tra hồ sơ"
            };
        }

        private int MeasureOverviewRow(DataGridViewRow row)
        {
            int Px(int value) => (int)Math.Ceiling(value * dgvRecent.DeviceDpi / 96.0);
            if (row.Tag is not BaiBao b) return Px(64);
            using var graphics = dgvRecent.CreateGraphics();
            int Measure(string? text, Font font, string colName)
            {
                var col = dgvRecent.Columns[colName];
                if (col == null || !col.Visible) return 0;
                return TextRenderer.MeasureText(
                    graphics, string.IsNullOrEmpty(text) ? "Ag" : text, font,
                    new Size(Math.Max(1, col.Width - Px(20)), int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            }
            using var fRegular = new Font("Segoe UI", 11F, FontStyle.Regular);
            using var fBold = new Font("Segoe UI", 11F, FontStyle.Bold);
            int title = Measure(b.MaDinhDanh, fRegular, "TieuDe")
                + Measure(b.TieuDe, fRegular, "TieuDe") + Px(4);
            int author = Measure(b.TenTacGia, fRegular, "TacGia")
                + Measure(LanguageService.TranslateField(b.TenChuyenNganh), fRegular, "TacGia") + Px(4);
            bool en = LanguageService.CurrentLanguage == "en";
            int status = Measure(WorkflowHandlerText.Resolve(b, en), fRegular, "TrangThai");
            return Math.Max(Px(64), Math.Max(title, Math.Max(author, status)) + Px(16));
        }

        private void DgvRecent_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) return;
            if (e.RowIndex >= dgvRecent.Rows.Count) return;
            if (dgvRecent.Rows[e.RowIndex].Tag is not BaiBao b) return;

            var col = dgvRecent.Columns[e.ColumnIndex];
            if (col == null || !col.Visible) return;

            e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

            bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;
            Color primaryColor = UITheme.TextPrimary;
            Color secondaryColor = isSelected ? Color.FromArgb(71, 85, 105) : UITheme.TextSecondary;

            int Px(int n) => (int)Math.Round(n * DeviceDpi / 96.0);
            int padL = Px(10);
            int padR = Px(10);
            int padT = Px(8);
            int padB = Px(8);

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

            if (col.Name == "TieuDe")
            {
                using var fontTitle = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontCode = new Font("Segoe UI", 11F, FontStyle.Regular);

                string title = b.TieuDe ?? string.Empty;
                string code = string.IsNullOrWhiteSpace(b.MaDinhDanh) ? $"JST-{b.MaBaiBao:D4}" : b.MaDinhDanh;

                DrawStack(code, fontCode, title, fontTitle, Px(2));
                e.Handled = true;
            }
            else if (col.Name == "TacGia")
            {
                using var fontAuthor = new Font("Segoe UI", 11F, FontStyle.Regular);
                using var fontField = new Font("Segoe UI", 11F, FontStyle.Regular);

                string author = string.IsNullOrWhiteSpace(b.TenTacGia) ? "—" : b.TenTacGia;
                string field = string.IsNullOrWhiteSpace(b.TenChuyenNganh) ? "—" : LanguageService.TranslateField(b.TenChuyenNganh);

                DrawStack(author, fontAuthor, field, fontField, Px(4));
                e.Handled = true;
            }
            else if (col.Name == "TrangThai")
            {
                using var fontHandler = new Font("Segoe UI", 11F, FontStyle.Regular);

                bool en = LanguageService.CurrentLanguage == "en";
                string handlerText = WorkflowHandlerText.Resolve(b, en);

                TextRenderer.DrawText(e.Graphics, handlerText, fontHandler, contentRect, primaryColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
                e.Handled = true;
            }
            else if (col.Name == "NgayCapNhat")
            {
                using var fontDate = new Font("Segoe UI", 11F, FontStyle.Regular);
                string dateStr = (b.HasUpdatedDate && b.NgayCapNhat != default && b.NgayCapNhat.Year > 1900)
                    ? b.NgayCapNhat.ToString("dd/MM/yyyy HH:mm")
                    : "—";

                TextRenderer.DrawText(e.Graphics, dateStr, fontDate, contentRect, primaryColor,
                    TextFormatFlags.SingleLine | TextFormatFlags.VerticalCenter | TextFormatFlags.Left);
                e.Handled = true;
            }
            else if (col.Name == "colAction")
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

                bool isEn = LanguageService.CurrentLanguage == "en";
                string btnText = UcQuanLyBaiBao.GetEditorActionText(b, isEn);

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

        private void ApplyLanguage()
        {
            if (IsDisposed) return;
            bool isEn = LanguageService.CurrentLanguage == "en";
            if (dgvRecent.Columns["MaDinhDanh"] is { } colCode) colCode.HeaderText = LanguageService.Get("Col_ArticleCode");
            if (dgvRecent.Columns["TieuDe"] is { } colTitle) colTitle.HeaderText = isEn ? "Manuscript" : "Bản thảo";
            if (dgvRecent.Columns["ChuyenNganh"] is { } colField) colField.HeaderText = LanguageService.Get("Col_Field");
            if (dgvRecent.Columns["TacGia"] is { } colAuthor) colAuthor.HeaderText = isEn ? "Author / Field" : "Tác giả / Chuyên ngành";
            if (dgvRecent.Columns["TrangThai"] is { } colStage) colStage.HeaderText = WorkflowHandlerText.Header(isEn);
            if (dgvRecent.Columns["NgayCapNhat"] is { } colDate) colDate.HeaderText = LanguageService.Get("Col_UpdatedDate");
            if (dgvRecent.Columns["colAction"] is { } colAct) colAct.HeaderText = isEn ? "Action" : "Thao tác";
            UpdateSummaryLanguage();
            if (_loadError != null)
            {
                ShowLoadError(_loadError);
            }
            else
            {
                ApplyTableFilterAndRender();
            }
        }

        private void ToggleSectionFilter(WorkspaceSection section)
        {
            if (_selectedSectionFilter == section)
            {
                _selectedSectionFilter = null;
            }
            else
            {
                _selectedSectionFilter = section;
            }
            UpdateCardSelectionVisuals();
            ApplyTableFilterAndRender();
        }

        private void UpdateCardSelectionVisuals()
        {
            cardScreening.IsSelected = (_selectedSectionFilter == WorkspaceSection.Intake);
            cardReview.IsSelected = (_selectedSectionFilter == WorkspaceSection.PeerReview);
            cardDecision.IsSelected = (_selectedSectionFilter == WorkspaceSection.Revisions);
            cardPublished.IsSelected = (_selectedSectionFilter == WorkspaceSection.Copyediting);
        }

        private void ApplyTableFilterAndRender()
        {
            int? prevSelectedId = _restoreSelectionId ?? (dgvRecent.CurrentRow is { Selected: true, Tag: BaiBao selected } ? selected.MaBaiBao : null);

            IEnumerable<BaiBao> filtered = _allArticles;

            if (_selectedSectionFilter.HasValue)
            {
                var statuses = WorkspacePolicy.GetArticleStatuses(_selectedSectionFilter.Value);
                filtered = filtered.Where(b => statuses.Contains(b.TrangThai) ||
                    (_selectedSectionFilter.Value == WorkspaceSection.Intake && b.TrangThai == "Mới nộp") ||
                    (_selectedSectionFilter.Value == WorkspaceSection.Copyediting && b.TrangThai == "Chấp nhận đăng"));
            }

            if (_selectedStatusFilter != null)
                filtered = filtered.Where(b => string.Equals(ArticleListStatus.Key(b), _selectedStatusFilter, StringComparison.Ordinal));

            if (_selectedWorkFilter.HasValue)
                filtered = filtered.Where(b => b.WorkflowState?.Cases.Any(c => (int)c == _selectedWorkFilter.Value) == true);

            if (!string.IsNullOrWhiteSpace(_searchKeyword))
            {
                string kw = _searchKeyword.Trim();
                filtered = filtered.Where(b =>
                    (b.MaDinhDanh != null && (b.MaDinhDanh.Contains(kw, StringComparison.OrdinalIgnoreCase) || kw.Contains(b.MaDinhDanh, StringComparison.OrdinalIgnoreCase) || kw.EndsWith(b.MaBaiBao.ToString("D4")) || b.MaBaiBao.ToString() == kw)) ||
                    (b.TieuDe != null && b.TieuDe.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                    (b.TenTacGia != null && b.TenTacGia.Contains(kw, StringComparison.OrdinalIgnoreCase)) ||
                    (b.TenChuyenNganh != null && b.TenChuyenNganh.Contains(kw, StringComparison.OrdinalIgnoreCase))
                );
            }

            var displayList = filtered
                .OrderByDescending(b => ArticleRecency.Stamp(b) ?? DateTime.MinValue)
                .ThenByDescending(b => b.MaBaiBao)
                .ToList();

            dgvRecent.SuspendLayout();
            using var delta = new QL_TapChi_WinForms.UI.Components.GridDeltaUpdate(dgvRecent, _deltaOverviewRows, r => (r.Tag as BaiBao)?.MaBaiBao.ToString());

            int reselectIdx = -1;
            for (int i = 0; i < displayList.Count; i++)
            {
                var b = displayList[i];
                bool isEn = LanguageService.CurrentLanguage == "en";
                string displayStatus = QL_TapChi_WinForms.UI.Workflow.ThesisWorkflowText.Append(ArticleListStatus.Display(b), b.WorkflowState, isEn);
                string handlerRole = WorkflowHandlerText.Resolve(b, isEn);
                string dateStr = (b.HasUpdatedDate && b.NgayCapNhat != default && b.NgayCapNhat.Year > 1900)
                    ? b.NgayCapNhat.ToString("dd/MM/yyyy HH:mm")
                    : "—";

                int rowIdx = delta.Row(b.MaBaiBao.ToString(), b,
                    b.MaDinhDanh,
                    b.TieuDe,
                    LanguageService.TranslateField(b.TenChuyenNganh),
                    b.TenTacGia,
                    handlerRole,
                    dateStr,
                    string.Empty
                );

                var row = dgvRecent.Rows[rowIdx];
                row.Tag = b;
                row.Cells["TrangThai"].ToolTipText = displayStatus;
                if (b.LaBaiMoi)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(243, 249, 255);
                }

                if (prevSelectedId.HasValue && b.MaBaiBao == prevSelectedId.Value)
                {
                    reselectIdx = rowIdx;
                }
            }

            delta.Complete();
            if (_deltaOverviewRows && prevSelectedId.HasValue) reselectIdx = dgvRecent.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as BaiBao)?.MaBaiBao == prevSelectedId)?.Index ?? -1;
            dgvRecent.ResumeLayout();

            try
            {
                if (reselectIdx >= 0)
                {
                    dgvRecent.ClearSelection();
                    dgvRecent.Rows[reselectIdx].Selected = true;
                    dgvRecent.CurrentCell = dgvRecent.Rows[reselectIdx].Cells["TieuDe"];
                    btnOpenDossier.Enabled = true;
                }
                else
                {
                    dgvRecent.ClearSelection();
                    dgvRecent.CurrentCell = null;
                    btnOpenDossier.Enabled = false;
                }
            }
            catch (InvalidOperationException)
            {
                BeginInvoke(new Action(() =>
                {
                    if (dgvRecent.IsDisposed) return;
                    try
                    {
                        if (reselectIdx >= 0 && reselectIdx < dgvRecent.Rows.Count)
                        {
                            dgvRecent.ClearSelection();
                            dgvRecent.Rows[reselectIdx].Selected = true;
                            dgvRecent.CurrentCell = dgvRecent.Rows[reselectIdx].Cells["TieuDe"];
                            btnOpenDossier.Enabled = true;
                        }
                        else
                        {
                            dgvRecent.ClearSelection();
                            dgvRecent.CurrentCell = null;
                            btnOpenDossier.Enabled = false;
                        }
                    }
                    catch { }
                }));
            }

            if (!_loading) _restoreSelectionId = null;

            UpdateFilterPillAndCount();
        }

        public void LoadData()
        {
            _ = LoadDataAsync();
        }

        private void CancelPendingRead()
        {
            var previous = _loadCts;
            _loadCts = null;
            previous?.Cancel();
        }

        public Task RefreshFromServerAsync() => IsDisposed || !Visible || !Enabled
            ? Task.CompletedTask : RequestOverviewRead(force: false);

        public Task LoadDataAsync() => RequestOverviewRead(force: true);

        private Task RequestOverviewRead(bool force)
        {
            if (IsDisposed || Disposing || !WorkspaceService.CanOpen(WorkspaceSection.EditorOverview)) return Task.CompletedTask;
            long revision = JournalApiClient.CurrentDataRevision;
            if (_loading && _overviewReadPin?.IsCurrent == true && _overviewReadRevision == revision)
                return _overviewReadTask;
            bool preserveRows = _overviewSourcePin?.IsCurrent == true;
            if (!force && preserveRows && _loadError == null && _dataRevision == revision
                && Environment.TickCount64 - _overviewReadAt < 15000) return Task.CompletedTask;
            var pin = new NguoiDungService.SelfProfilePin();
            if (!pin.IsCurrent) return Task.CompletedTask;
            _overviewReadPin = pin;
            _overviewReadRevision = revision;
            return _overviewReadTask = LoadDataCoreAsync(preserveRows, pin);
        }

        private async Task LoadDataCoreAsync(bool preserveRows, NguoiDungService.SelfProfilePin pin)
        {
            if (IsDisposed || Disposing) return;
            using var fresh = JournalApiClient.FreshCollectionReads();
            _deltaOverviewRows = preserveRows;
            CancelPendingRead();
            _loadCts = new System.Threading.CancellationTokenSource();
            var request = _loadCts;
            var token = request.Token;
            long generation = JournalApiClient.CurrentSessionGeneration;
            long dataRevision = JournalApiClient.CurrentDataRevision;
            var userId = AuthService.CurrentUser?.MaNguoiDung;

            _restoreSelectionId = !preserveRows && dgvRecent.CurrentRow is { Selected: true, Tag: BaiBao selected } ? selected.MaBaiBao : null;
            _loading = true;
            _loadError = null;
            if (!preserveRows)
            {
                _sourceGeneration = -1;
                _allArticles.Clear();
                dgvRecent.Rows.Clear();
                UpdateFilterPillAndCount();

                btnRefresh.Enabled = false;
                btnOpenDossier.Enabled = false;
                cardScreening.Value = cardReview.Value = cardDecision.Value = cardPublished.Value = "—";
                _summary = null;
            }

            try
            {
                var taskArticles = Task.Run(() =>
                {
                    var result = WorkspaceService.GetArticles(WorkspaceSection.EditorOverview);
                    if (result.Success) WorkflowListService.EnrichArticles(result.Items);
                    return result;
                }, token);
                var taskAssignments = Task.Run(() => WorkspaceService.GetAssignments(WorkspaceSection.EditorOverview), token);

                await Task.WhenAll(taskArticles, taskAssignments);
                if (token.IsCancellationRequested || IsDisposed || !pin.IsCurrent || !WorkspaceService.CanOpen(WorkspaceSection.EditorOverview)
                    || JournalApiClient.CurrentSessionGeneration != generation || dataRevision != JournalApiClient.CurrentDataRevision || AuthService.CurrentUser?.MaNguoiDung != userId) return;

                if (!taskArticles.Result.Success || !taskAssignments.Result.Success)
                    throw new InvalidOperationException(taskArticles.Result.Error ?? taskAssignments.Result.Error);

                _loadError = null;
                _sourceGeneration = generation;
                _dataRevision = dataRevision;
                _sourceUserId = userId;
                _overviewSourcePin = pin;
                _overviewReadAt = Environment.TickCount64;
                _loading = false;

                // Danh sách bài duy nhất theo MaBaiBao
                var rawList = taskArticles.Result.Items.GroupBy(b => b.MaBaiBao).Select(g => g.First()).ToList();
                _allAssignments = taskAssignments.Result.Items.ToList();
                _assignmentsLookup = _allAssignments.ToLookup(a => a.MaBaiBao);
                string signature = JsonSerializer.Serialize(new
                {
                    Articles = rawList.OrderBy(b => b.MaBaiBao).Select(b =>
                    {
                        var value = JsonSerializer.SerializeToNode(b)!;
                        if (!b.HasReceivedDate) value[nameof(b.NgayGui)] = null;
                        if (!b.HasUpdatedDate) value[nameof(b.NgayCapNhat)] = null;
                        return value;
                    }),
                    Assignments = _allAssignments.OrderBy(a => a.MaPhanCong).Select(a =>
                    {
                        var value = JsonSerializer.SerializeToNode(a)!;
                        if (!a.HasAssignedDate) value[nameof(a.NgayPhanCong)] = null;
                        return value;
                    }),
                    Work = rawList.OrderBy(b => b.MaBaiBao).Select(b => b.WorkflowState?.Signature)
                });
                if (preserveRows && _overviewSignature == signature)
                {
                    var freshArticles = rawList.ToDictionary(b => b.MaBaiBao);
                    foreach (var article in _allArticles)
                        if (freshArticles.TryGetValue(article.MaBaiBao, out var current))
                            WorkflowListService.RenewVerification(article.WorkflowState, current.WorkflowState);
                    return;
                }
                _overviewSignature = signature;

                // Mapping 4 nhóm theo đúng WorkspacePolicy
                var intakeStatuses = WorkspacePolicy.GetArticleStatuses(WorkspaceSection.Intake);
                var peerReviewStatuses = WorkspacePolicy.GetArticleStatuses(WorkspaceSection.PeerReview);
                var revisionsStatuses = WorkspacePolicy.GetArticleStatuses(WorkspaceSection.Revisions);
                var copyeditingStatuses = WorkspacePolicy.GetArticleStatuses(WorkspaceSection.Copyediting);

                int soDuyetCount = rawList.Count(b => intakeStatuses.Contains(b.TrangThai) || b.TrangThai == "Mới nộp");
                int phanBienCount = rawList.Count(b => peerReviewStatuses.Contains(b.TrangThai));
                int banSuaCount = rawList.Count(b => revisionsStatuses.Contains(b.TrangThai));
                int cheBanCount = rawList.Count(b => copyeditingStatuses.Contains(b.TrangThai) || b.TrangThai == "Chấp nhận đăng");

                // Cập nhật số thống kê toàn nhóm cho 4 thẻ
                cardScreening.Value = soDuyetCount.ToString();
                cardReview.Value = phanBienCount.ToString();
                cardDecision.Value = banSuaCount.ToString();
                cardPublished.Value = cheBanCount.ToString();

                _summary = new DashboardSummary(soDuyetCount, phanBienCount, banSuaCount, cheBanCount);

                // Lọc danh sách bài đang theo dõi (loại bỏ bài đã kết thúc: Đã xuất bản, Từ chối, Đã rút)
                _allArticles = rawList
                    .Where(b => b.TrangThai != "Đã xuất bản" &&
                                b.TrangThai != "Từ chối" &&
                                b.TrangThai != "Đã từ chối" &&
                                b.TrangThai != "Đã rút" &&
                                b.TrangThai != "Rút bài" &&
                                !b.TrangThai.Contains("rút", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                ApplyTableFilterAndRender();
            }
            catch (OperationCanceledException) { }
            catch (Exception ex)
            {
                if (!token.IsCancellationRequested && !IsDisposed && pin.IsCurrent && JournalApiClient.CurrentSessionGeneration == generation
                    && AuthService.CurrentUser?.MaNguoiDung == userId && WorkspaceService.CanOpen(WorkspaceSection.EditorOverview))
                { if (preserveRows) _loadError = ex.Message; else ShowLoadError(ex.Message); }
            }
            finally
            {
                if (!IsDisposed && ReferenceEquals(_loadCts, request))
                {
                    _loading = false;
                    _deltaOverviewRows = false;
                    _restoreSelectionId = null;
                    btnRefresh.Enabled = true;
                    btnOpenDossier.Enabled = dgvRecent.CurrentRow is { Selected: true, Tag: BaiBao } && CanUseLoadedOverview; btnOpenDossier.Visible = false;
                    UpdateFilterPillAndCount();
                }
                if (ReferenceEquals(_loadCts, request)) _loadCts = null;
                request.Dispose();
            }
        }

        private void ShowLoadError(string error)
        {
            _loadError = error;
            _allArticles.Clear();
            dgvRecent.Rows.Clear();
            cardScreening.Value = cardReview.Value = cardDecision.Value = cardPublished.Value = "—";
            btnOpenDossier.Enabled = false; btnOpenDossier.Visible = false;
            btnRefresh.Enabled = true;
            lblTableCount.Text = LanguageService.CurrentLanguage == "en" ? "Unable to load data" : "Chưa tải được dữ liệu";
            lblTableCount.ForeColor = UITheme.Danger;
            dgvRecent.Invalidate();
        }

        private bool _openingWorkDossier;
        private async void OpenSelectedArticleDetail()
        {
            if (!CanUseLoadedOverview || _openingWorkDossier) return;
            var targetRow = (dgvRecent.CurrentRow is { Selected: true } ? dgvRecent.CurrentRow : null)
                ?? (dgvRecent.SelectedRows.Count > 0 ? dgvRecent.SelectedRows[0] : null);
            if (targetRow is { Selected: true, Tag: BaiBao b } && b.MaBaiBao > 0)
            {
                _openingWorkDossier = true;
                try
                {
                    if (await QL_TapChi_WinForms.UI.Workflow.WorkflowListNavigation.OpenAsync(this, b.MaBaiBao,
                        b.WorkflowState, LoadData)) return;
                    if (CanUseLoadedOverview && targetRow.Tag is BaiBao current && current.MaBaiBao == b.MaBaiBao)
                        OpenArticleDetail(b.MaBaiBao);
                }
                finally { _openingWorkDossier = false; }
            }
        }

        private bool CanUseLoadedOverview => (!_loading || _deltaOverviewRows) && !IsDisposed && _loadError == null
            && _overviewSourcePin?.IsCurrent == true
            && WorkspaceService.CanOpen(WorkspaceSection.EditorOverview)
            && _dataRevision == JournalApiClient.CurrentDataRevision
            && JournalApiClient.CurrentSessionGeneration == _sourceGeneration && AuthService.CurrentUser?.MaNguoiDung == _sourceUserId;

        private void OpenArticleDetail(int maBaiBao)
        {
            var pin = new NguoiDungService.SelfProfilePin();
            using var frm = new FrmChiTietBaiBao(maBaiBao);
            var result = frm.ShowDialog(FindForm());
            RefreshAfterArticleDialog(result, frm.ParentRefreshRequired, pin);
        }

        private void RefreshAfterArticleDialog(DialogResult result, bool changed, NguoiDungService.SelfProfilePin pin)
        {
            if (!IsDisposed && pin.IsCurrent && (result == DialogResult.OK || changed))
                LoadData();
        }
    }
}
