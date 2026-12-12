using System.Diagnostics.CodeAnalysis;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyPhanBien
{
    private bool _arrangingReceived, _restoringReviewFilters;
    private TableLayoutPanel? _reviewSearchRow;
    private ModernButton? _reviewFilterToggle;
    private ComboBox? _reviewDeadlineCombo;
    private Label? _reviewDeadlineLabel;
    private bool _reviewFiltersExpanded, _syncingReviewDeadline;
    private int? _refreshArticleId, _refreshReviewerId, _refreshAssignmentId;
    private readonly Dictionary<ReviewViewMode,(string Search,int Status,DeadlineFilterMode Deadline,bool Closed)> _viewFilters = new();
    private long _reviewDataRevision = -1;
    [MemberNotNullWhen(true,nameof(_snapshot))]
    private bool UsableReviewSource => _reviewDataRevision == JournalApiClient.CurrentDataRevision && !_isLoading && _loadError == null && _snapshot != null && ReviewWorkspaceService.IsCurrent(_snapshot);
    private void CancelReviewLoad()
    {
        var previous=_loadCts;_loadCts=null;
        if(previous==null)return;
        previous.Cancel();previous.Dispose();
    }

    private void ConfigureReceivedLayout()
    {
        foreach(var grid in new[]{dgvArticles,dgvReviewers,dgvReviews})
        {
            var readableFont = new Font("Segoe UI", 13F, FontStyle.Regular);
            var readableHeader = new Font("Segoe UI", 13F, FontStyle.Bold);
            grid.Font = readableFont;
            grid.DefaultCellStyle.Font = readableFont;
            grid.ColumnHeadersDefaultCellStyle.Font = readableHeader;
            grid.Disposed += (_, _) => { readableFont.Dispose(); readableHeader.Dispose(); };
            ManualGridColumnSizing.Configure(grid);
            GridHeaderWrapping.Apply(grid);
            bool resizing=false,scheduled=false;
            grid.ColumnWidthChanged+=(_,_)=>
            {
                if(resizing||scheduled||grid.IsDisposed||!grid.IsHandleCreated)return;scheduled=true;
                grid.BeginInvoke((Action)(()=>
                {
                    scheduled=false;if(grid.IsDisposed)return;resizing=true;
                    try{foreach(DataGridViewRow row in grid.Rows){if(grid==dgvArticles)FitReviewCaseRow(row);else FitReadableReviewRow(grid,row);}}
                    finally{resizing=false;}
                }));
            };
            if(grid==dgvArticles)grid.CellPainting-=DgvArticles_CellPainting;
            if(grid==dgvReviewers)grid.CellPainting-=DgvReviewers_CellPainting;
            if(grid==dgvReviews)grid.CellPainting-=DgvReviews_CellPainting;
            grid.CellPainting += (_,e) =>
            {
                if(e.Graphics==null || e.ColumnIndex<0 || e.RowIndex<0)return;
                if (grid == dgvArticles && grid.Columns[e.ColumnIndex].Name == "colAction")
                {
                    DgvArticles_CellPainting(grid, e);
                    return;
                }
                e.Paint(e.ClipBounds,DataGridViewPaintParts.Background|DataGridViewPaintParts.SelectionBackground|DataGridViewPaintParts.Border);
                int inset=(int)Math.Round(10*grid.DeviceDpi/96.0);
                var bounds=new Rectangle(e.CellBounds.Left+inset,e.CellBounds.Top+5,Math.Max(1,e.CellBounds.Width-2*inset),Math.Max(1,e.CellBounds.Height-10));
                Color attention=ReviewCellAttention(grid,e.RowIndex,e.ColumnIndex);
                bool marked=grid!=dgvArticles&&attention.ToArgb()==AttentionPresentation.Red.ToArgb();
                Color ink=marked?AttentionPresentation.Red:UITheme.TextPrimary;
                DrawReadableReviewCell(e.Graphics, Convert.ToString(e.Value) ?? "", grid.Font,
                    bounds, ink, grid.Columns[e.ColumnIndex].DefaultCellStyle.Alignment,
                    grid.Columns[e.ColumnIndex].Name == "Vong");
                e.Handled=true;
            };
            foreach(DataGridViewColumn column in grid.Columns)
            {
                column.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;
                column.MinimumWidth=Math.Max(column.MinimumWidth,
                    TextRenderer.MeasureText(column.HeaderText, readableHeader).Width + (int)Math.Ceiling(20 * grid.DeviceDpi / 96.0));
                column.DefaultCellStyle.Font=readableFont;
                column.DefaultCellStyle.WrapMode=DataGridViewTriState.True;
            }
            grid.CellToolTipTextNeeded+=(_,e)=>{if(e.RowIndex>=0&&e.ColumnIndex>=0)e.ToolTipText=grid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString()??"";};
            grid.CellMouseDown+=(_,e)=>
            {
                if(e.Button!=MouseButtons.Right)return;
                grid.ClearSelection();
                if(UsableReviewSource && e.RowIndex>=0 && e.RowIndex<grid.Rows.Count)
                {
                    var row=grid.Rows[e.RowIndex];grid.CurrentCell=row.Cells.Cast<DataGridViewCell>().First(c=>c.Visible);row.Selected=true;
                }
                else grid.CurrentCell=null;
                UpdateActionsState();
            };
        }
        dgvArticles.Columns["BaiBao"].FillWeight = 50;
        dgvArticles.Columns["BaiBao"].MinimumWidth = (int)Math.Ceiling(240 * dgvArticles.DeviceDpi / 96.0);
        dgvArticles.Columns["TienDo"].FillWeight = 26;
        dgvArticles.Columns["TienDo"].MinimumWidth = (int)Math.Ceiling(130 * dgvArticles.DeviceDpi / 96.0);
        dgvArticles.Columns["HanTheoDoi"].FillWeight = 24;
        dgvArticles.Columns["HanTheoDoi"].MinimumWidth = (int)Math.Ceiling(130 * dgvArticles.DeviceDpi / 96.0);
        dgvArticles.Columns["TienDo"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dgvArticles.Columns["TienDo"].Width = (int)Math.Ceiling(170 * DeviceDpi / 96.0);
        dgvArticles.Columns["HanTheoDoi"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dgvArticles.Columns["HanTheoDoi"].Width = (int)Math.Ceiling(190 * DeviceDpi / 96.0);
        dgvArticles.Columns["Vong"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dgvArticles.Columns["Vong"].Width = (int)Math.Ceiling(65 * dgvArticles.DeviceDpi / 96.0);
        dgvArticles.Columns["Vong"].MinimumWidth = (int)Math.Ceiling(60 * dgvArticles.DeviceDpi / 96.0);
        ConfigureReviewCasePresentation();
        dgvArticles.Columns["CanXuLy"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dgvArticles.Columns["CanXuLy"].Width = (int)Math.Ceiling(155 * dgvArticles.DeviceDpi / 96.0);
        dgvArticles.Columns["CanXuLy"].MinimumWidth = (int)Math.Ceiling(145 * dgvArticles.DeviceDpi / 96.0);
        dgvArticles.Columns["colAction"].AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
        dgvArticles.Columns["colAction"].Width = (int)Math.Ceiling(145 * dgvArticles.DeviceDpi / 96.0);
        dgvArticles.Columns["colAction"].MinimumWidth = (int)Math.Ceiling(135 * dgvArticles.DeviceDpi / 96.0);
        ConfigureReadableReviewColumns();
        GridTextAlignment.Set(dgvArticles, DataGridViewContentAlignment.MiddleLeft, "BaiBao", "TienDo", "HanTheoDoi", "CanXuLy");
        GridTextAlignment.Set(dgvArticles, DataGridViewContentAlignment.MiddleLeft, "Vong");
        GridTextAlignment.Set(dgvArticles, DataGridViewContentAlignment.MiddleCenter, "colAction");
        GridTextAlignment.Set(dgvReviewers, DataGridViewContentAlignment.MiddleLeft, "NguoiPhanBien", "DangNhan", "ChoDuPhong", "QuaHan");
        GridTextAlignment.Set(dgvReviews, DataGridViewContentAlignment.MiddleLeft, "BaiBao", "TrangThai", "KienNghi");
        GridTextAlignment.Set(dgvReviews, DataGridViewContentAlignment.MiddleLeft, "Vong", "HanPhanHoi", "HanNop", "Diem");
        GridTextAlignment.AlignHeaderTo(dgvArticles, 10, "BaiBao", "Vong", "TienDo", "HanTheoDoi", "CanXuLy");
        GridTextAlignment.AlignHeaderTo(dgvReviewers, 10, "NguoiPhanBien", "DangNhan", "ChoDuPhong", "QuaHan");
        GridTextAlignment.AlignHeaderTo(dgvReviews, 10, "BaiBao", "Vong", "TrangThai", "HanPhanHoi", "HanNop");
        dgvReviewers.Columns[0].FillWeight=35;dgvReviewers.Columns[1].FillWeight=24;dgvReviewers.Columns[2].FillWeight=25;dgvReviewers.Columns[3].FillWeight=16;
        dgvReviews.Columns["Diem"].Visible=false;dgvReviews.Columns["KienNghi"].Visible=false;
        dgvReviews.Columns["BaiBao"].FillWeight=34;dgvReviews.Columns["Vong"].FillWeight=10;dgvReviews.Columns["TrangThai"].FillWeight=20;dgvReviews.Columns["HanPhanHoi"].FillWeight=18;dgvReviews.Columns["HanNop"].FillWeight=18;
        foreach(var button in new[]{btnAssignNew,btnViewReviewerAssignments})
        {button.UseConfiguredColors=true;button.NormalColor=ButtonPalette.Primary;button.HoverColor=ButtonPalette.PrimaryHover;button.PressedColor=ButtonPalette.PrimaryPressed;button.ForeColor=Color.White;}
        lblReviewerDetailTitle.AutoSize=false;lblReviewerDetailTitle.Dock=DockStyle.Fill;lblReviewerDetailTitle.AutoEllipsis=true;
        pnlFilterRow.WrapContents=true;flpActions.WrapContents=true;
        ConfigureCompactReviewFilters();
        ConfigureReviewActionContext();
        ClientSizeChanged+=(_,_)=>ArrangeReceivedLayout();pnlFilterRow.Layout+=(_,_)=>ArrangeReceivedLayout();flpActions.Layout+=(_,_)=>ArrangeReceivedLayout();
        pnlHeaderActions.Layout+=(_,_)=>ArrangeReceivedLayout();VisibleChanged+=(_,_)=>ArrangeReceivedLayout();
        pnlReviewQuickFilters.Layout+=(_,_)=>ArrangeReceivedLayout();
        Disposed+=(_,_)=>ctxMoreActions?.Dispose();
        ctxMoreActions.Opening+=(_,e)=>
        {
            if(!UsableReviewSource){e.Cancel=true;return;}
            UpdateActionsState();
            ApplyReviewContextActionState();
        };
        pnlModeAndFilters.Controls.Add(pnlHeaderActions);
        pnlHeaderActions.Dock=DockStyle.None;pnlHeaderActions.BringToFront();
        ArrangeReceivedLayout();
    }

    private void ConfigureCompactReviewFilters()
    {
        _reviewFilterToggle = new ModernButton { Name = "btnReviewFilters", AutoSize = true, Font = UITheme.FontBody };
        UITheme.ApplySecondaryButton(_reviewFilterToggle);
        _reviewFilterToggle.Click += (_, _) =>
        {
            if(_reviewFiltersExpanded || _statusFilterIndex > 0 || _deadlineFilter != DeadlineFilterMode.All || _includeClosed || !string.IsNullOrWhiteSpace(_searchText)){ResetFilters();return;}
            _reviewFiltersExpanded = true;
            UpdateCompactReviewFilters();
            ArrangeReceivedLayout();
        };
        _reviewDeadlineCombo = new ComboBox
        {
            Name = "cboReviewDeadline", DropDownStyle = ComboBoxStyle.DropDownList,
            Font = UITheme.FontBody, Width = 200, Margin = new Padding(0, 0, 12, 0)
        };
        _reviewDeadlineCombo.SelectedIndexChanged += (_, _) =>
        {
            if (!_syncingReviewDeadline && _reviewDeadlineCombo.SelectedIndex >= 0)
                SetDeadlineFilter((DeadlineFilterMode)_reviewDeadlineCombo.SelectedIndex);
        };
        _reviewDeadlineLabel = new Label { Name = "lblReviewDeadline", AutoSize = true, Font = UITheme.FontBody, TextAlign = ContentAlignment.MiddleLeft };
        var statusGroup = new FlowLayoutPanel { Name = "pnlReviewStatusFilter", AutoSize = true, WrapContents = false, Margin = new Padding(0, 8, 16, 0) };
        statusGroup.Controls.AddRange(new Control[] { lblFilter, cboStatus });
        var deadlineGroup = new FlowLayoutPanel { Name = "pnlReviewDeadlineFilter", AutoSize = true, WrapContents = false, Margin = new Padding(0, 8, 16, 0) };
        deadlineGroup.Controls.AddRange(new Control[] { _reviewDeadlineLabel, _reviewDeadlineCombo });
        pnlFilterRow.Controls.Clear();
        pnlFilterRow.Controls.AddRange(new Control[] { statusGroup, deadlineGroup, chkIncludeClosed });
        chkIncludeClosed.Margin = new Padding(0, 10, 8, 8);
        lblFilter.Margin = new Padding(0, 4, 8, 0);
        _reviewDeadlineLabel.Margin = new Padding(0, 4, 8, 0);
        cboStatus.Margin = Padding.Empty;
        cboStatus.Width = 240;
        cboStatus.DropDownWidth = 400;
        _reviewSearchRow = new TableLayoutPanel
        {
            Name = "pnlReviewSearch", Dock = DockStyle.Top, ColumnCount = 3, RowCount = 1,
            Margin = Padding.Empty, Padding = Padding.Empty
        };
        _reviewSearchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        _reviewSearchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _reviewSearchRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        _reviewSearchRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        txtSearch.Dock = DockStyle.None;
        txtSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtSearch.Margin = new Padding(0, 0, 10, 0);
        _reviewFilterToggle.Anchor = btnResetFilter.Anchor = AnchorStyles.Right;
        _reviewFilterToggle.Margin = new Padding(0, 0, 8, 0);
        btnResetFilter.Margin = Padding.Empty;
        _reviewSearchRow.Controls.Add(txtSearch, 0, 0);
        _reviewSearchRow.Controls.Add(_reviewFilterToggle, 1, 0);
        _reviewSearchRow.Controls.Add(btnResetFilter, 2, 0);
        QL_TapChi_WinForms.UI.Components.SearchFieldLayout.AttachCell(txtSearch,_reviewSearchRow);
        pnlModeAndFilters.Controls.Add(_reviewSearchRow);
        pnlModeAndFilters.Controls.SetChildIndex(pnlReviewScope, 0);
        pnlModeAndFilters.Controls.SetChildIndex(pnlFilterRow, 1);
        pnlModeAndFilters.Controls.SetChildIndex(pnlReviewQuickFilters, 2);
        pnlModeAndFilters.Controls.SetChildIndex(_reviewSearchRow, 3);
        pnlModeAndFilters.Controls.SetChildIndex(pnlModeRow, 4);
        UpdateCompactReviewFilters();
    }

    private void UpdateCompactReviewFilters()
    {
        if (_reviewFilterToggle == null || _reviewDeadlineCombo == null || _reviewDeadlineLabel == null) return;
        bool en = LanguageService.CurrentLanguage == "en";
        int active = (_statusFilterIndex > 0 ? 1 : 0) + (_deadlineFilter != DeadlineFilterMode.All ? 1 : 0) + (_includeClosed ? 1 : 0) + (!string.IsNullOrWhiteSpace(_searchText) ? 1 : 0);
        FilterButtonStyle.ApplyToggle(_reviewFilterToggle,_reviewFiltersExpanded || active > 0);
        pnlFilterRow.Visible = _reviewFiltersExpanded;
        if (cboStatus.Parent is { } statusGroup) statusGroup.Visible = _viewMode != ReviewViewMode.ByArticle;
        _reviewDeadlineLabel.Text = en ? "Deadline:" : "Hạn:";
        chkIncludeClosed.Text = en ? "Include closed dossiers and assignment history" : "Hiện hồ sơ đóng và phân công cũ";
        _syncingReviewDeadline = true;
        try
        {
            string[] options = en ? new[] { "All deadlines", "Due within 3 days", "Overdue" }
                : new[] { "Tất cả hạn", "Sắp đến hạn (3 ngày)", "Đã quá hạn" };
            if(!_reviewDeadlineCombo.Items.Cast<object>().Select(x=>x.ToString()).SequenceEqual(options))
            {
                _reviewDeadlineCombo.Items.Clear();
                _reviewDeadlineCombo.Items.AddRange(options);
            }
            if(_reviewDeadlineCombo.SelectedIndex!=(int)_deadlineFilter)_reviewDeadlineCombo.SelectedIndex = (int)_deadlineFilter;
        }
        finally { _syncingReviewDeadline = false; }
        btnResetFilter.Visible = false;
        btnResetFilter.Enabled = !_isLoading && btnResetFilter.Visible;
        FilterButtonStyle.Apply(btnResetFilter);
    }

    private void ConfigureReviewGridColumns(DataGridView grid,params (string Name,int MinWidth,int FillWeight)[] columns)
    {
        grid.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill;
        grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.None;
        grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        foreach(var spec in columns)
            if(grid.Columns[spec.Name] is {} column){column.MinimumWidth=(int)Math.Ceiling(spec.MinWidth*grid.DeviceDpi/96.0);column.FillWeight=spec.FillWeight;column.AutoSizeMode=DataGridViewAutoSizeColumnMode.Fill;}
    }

    private void ArrangeReceivedLayout()
    {
        if(_arrangingReceived||IsDisposed)return;_arrangingReceived=true;
        try
        {
            int Px(int n)=>(int)Math.Round(n*DeviceDpi/96.0);
            foreach(var button in new[]{btnAssignNew,btnRefresh,btnModeByArticle,btnModeByReviewer,btnFilterAll,btnFilterUpcoming,btnFilterOverdue,btnResetFilter,btnBackToReviewers,btnViewReviewerAssignments,btnOpenArticle,btnViewScore,_monitoringButton,_initialReviewButton,_supplementalButton,_reviewFilterToggle})
                if(button!=null){button.MinimumSize=new Size(0,Px(40));button.Padding=new Padding(Px(12),Px(3),Px(12),Px(3));}
            pnlHeaderActions.Controls.SetChildIndex(btnOpenArticle, 0);
            int available=Math.Max(1,pnlHeader.ClientSize.Width-pnlHeader.Padding.Horizontal);
            var headerButtons=pnlHeaderActions.Controls.OfType<Button>().Where(b=>b.Visible).ToArray();
            foreach(var button in headerButtons)
            {
                button.Font=UITheme.FontBodyBold;button.AutoSize=false;
                button.Height=Px(40);
                button.Width=TextRenderer.MeasureText(button.Text,button.Font,Size.Empty,TextFormatFlags.SingleLine|TextFormatFlags.NoPrefix).Width+button.Padding.Horizontal+Px(16);
                button.Margin=new Padding(Px(8),0,0,Px(8));
            }
            int desired=headerButtons.Sum(b=>b.Width+b.Margin.Horizontal);
            lblTitle.MaximumSize=new Size(available,0);
            lblTitle.Location=new Point(pnlHeader.Padding.Left,pnlHeader.Padding.Top);
            pnlHeader.Height=Math.Max(Px(56),lblTitle.Bottom+pnlHeader.Padding.Bottom);
            // The action buttons share the row of the "By manuscript / By reviewer" tabs, flush right.
            int rowWidth=Math.Max(1,pnlModeAndFilters.ClientSize.Width-pnlModeAndFilters.Padding.Horizontal);
            int tabsWidth=btnModeByArticle.Width+btnModeByArticle.Margin.Horizontal+btnModeByReviewer.Width+btnModeByReviewer.Margin.Horizontal;
            int headerActionsWidth=Math.Max(1,Math.Min(desired,rowWidth-tabsWidth-Px(8)));
            pnlHeaderActions.Width=headerActionsWidth;
            int actionsHeight=desired==0?0:pnlHeaderActions.GetPreferredSize(new Size(headerActionsWidth,0)).Height;
            pnlModeRow.Height=Math.Max(Px(44),actionsHeight-Px(8));
            pnlHeaderActions.SetBounds(pnlModeAndFilters.Padding.Left+rowWidth-headerActionsWidth,pnlModeAndFilters.Padding.Top,headerActionsWidth,Math.Max(0,actionsHeight-Px(8)));
            int quickWidth = Math.Max(1, pnlModeAndFilters.ClientSize.Width - pnlModeAndFilters.Padding.Horizontal);
            pnlReviewQuickFilters.MaximumSize = new Size(quickWidth, 0);
            pnlReviewQuickFilters.Width = quickWidth;
            foreach (var button in QuickReviewChoices().Select(c => c.Button).Append(btnQuickReviewMore))
            {
                button.AutoSize = false;
                button.Height = Px(36);
                button.Padding = new Padding(Px(10), 0, Px(10), 0);
                button.Margin = new Padding(0, 0, Px(6), Px(6));
                button.Width = TextRenderer.MeasureText(button.Text, button.Font, Size.Empty,
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width + button.Padding.Horizontal + Px(12);
            }
            int quickContentWidth = QuickReviewChoices().Select(c => c.Button).Append(btnQuickReviewMore).Sum(b => b.Width + b.Margin.Horizontal);
            int quickContentHeight = pnlReviewQuickFilters.Controls.Cast<Control>().Where(c => c.Visible)
                .Select(c => c.Height + c.Margin.Vertical).DefaultIfEmpty(Px(42)).Max();
            pnlReviewQuickFilters.Height = quickContentHeight + Px(2) + (quickContentWidth > quickWidth ? SystemInformation.HorizontalScrollBarHeight : 0);

            int w=Math.Max(1,pnlModeAndFilters.ClientSize.Width-pnlModeAndFilters.Padding.Horizontal);
            pnlFilterRow.MaximumSize=new Size(w,0);pnlFilterRow.Width=w;
            pnlFilterRow.Height=pnlFilterRow.GetPreferredSize(new Size(w,0)).Height+Px(4);
            if(_reviewSearchRow!=null)_reviewSearchRow.Height=Px(46);
            int statusButtons = 0;
            foreach (var button in new[] { btnReviewRetry, btnReviewClear })
            {
                button.AutoSize = false; button.Height = Px(32);
                button.Width = TextRenderer.MeasureText(button.Text, button.Font).Width + Px(24);
                if (!button.Visible) continue;
                statusButtons += button.Width + Px(8);
                button.SetBounds(w - statusButtons, Px(4), button.Width, Px(32));
            }
            int scopeWidth = Math.Max(1, w - statusButtons - Px(8));
            int scopeHeight = lblReviewScope.Visible ? TextRenderer.MeasureText(lblReviewScope.Text, lblReviewScope.Font,
                new Size(scopeWidth, int.MaxValue), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + Px(8) : 0;
            lblReviewScope.SetBounds(0, Px(4), scopeWidth, scopeHeight);
            pnlReviewScope.Height = pnlReviewScope.Visible ? Math.Max(scopeHeight, statusButtons > 0 ? Px(40) : 0) + Px(8) : 0;
            pnlToolbar.Height=pnlHeader.Height+pnlModeRow.Height+(_reviewSearchRow?.Height??0)+(pnlReviewQuickFilters.Visible?pnlReviewQuickFilters.Height:0)+(_reviewFiltersExpanded?pnlFilterRow.Height:0)+pnlReviewScope.Height+pnlModeAndFilters.Padding.Vertical;
            pnlReviewerDetailHeader.Padding=new Padding(Px(12),Px(2),Px(12),Px(2));
            pnlReviewerDetailHeader.Height=Px(44);
            btnBackToReviewers.AutoSize=false;
            btnBackToReviewers.Width=TextRenderer.MeasureText(btnBackToReviewers.Text,btnBackToReviewers.Font).Width+btnBackToReviewers.Padding.Horizontal+Px(12);
            lblReviewerDetailTitle.Padding=new Padding(Px(12),0,0,0);
            pnlGrid.Padding=new Padding(Px(16),Px(4),Px(16),Px(4));
            int contextHeight=_reviewContextNotice?.Visible==true?
                TextRenderer.MeasureText(_reviewContextNotice.Text,_reviewContextNotice.Font,new Size(Math.Max(1,pnlFooter.ClientSize.Width-Px(32)),int.MaxValue),TextFormatFlags.WordBreak|TextFormatFlags.NoPrefix).Height+Px(8):0;
            if(_reviewContextNotice!=null)_reviewContextNotice.SetBounds(Px(16),Px(6),Math.Max(1,pnlFooter.ClientSize.Width-Px(32)),contextHeight);
            bool footerButtons=flpActions.Controls.Cast<Control>().Any(c=>c.Visible);
            pnlFooter.Padding=contextHeight>0||footerButtons?new Padding(Px(16),Px(4)+contextHeight,Px(16),Px(4)):Padding.Empty;
            int fw=Math.Max(1,pnlFooter.ClientSize.Width-pnlFooter.Padding.Horizontal);
            flpActions.MaximumSize=new Size(fw,0);
            foreach(Control action in flpActions.Controls)action.Margin=new Padding(0,0,Px(8),Px(4));
            pnlFooter.Height=(footerButtons?flpActions.GetPreferredSize(new Size(fw,0)).Height:0)+pnlFooter.Padding.Vertical;
            foreach(var grid in new[]{dgvArticles,dgvReviewers,dgvReviews})GridHeaderWrapping.Refresh(grid);
        }
        finally{_arrangingReceived=false;}
    }
}
