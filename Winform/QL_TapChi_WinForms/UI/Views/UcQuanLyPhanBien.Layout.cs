using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Views;

public enum ReviewViewMode { ByArticle, ByReviewer, ReviewerDetail }

public partial class UcQuanLyPhanBien
{
    private ReviewViewMode _viewMode = ReviewViewMode.ByArticle;
    private ReviewWorkspaceReviewer? _selectedReviewer;

    private void ConfigureWorkspaceLayout()
    {
        lblTitle.Font = UITheme.FontTitle;
        lblTitle.ForeColor = UITheme.TextPrimary;

        pnlHeaderActions.Controls.SetChildIndex(btnOpenArticle, 0);
        UITheme.ApplyPrimaryButton(btnAssignNew);
        UITheme.ApplySecondaryButton(btnRefresh);

        btnAssignNew.Height = 38;
        btnRefresh.Height = 38;
        btnAssignNew.Margin = new Padding(0, 0, 8, 0);
        btnRefresh.Margin = new Padding(0);
        btnModeByArticle.Height = 36;
        btnModeByReviewer.Height = 36;
        btnModeByArticle.Margin = new Padding(0, 0, 8, 0);
        btnModeByReviewer.Margin = new Padding(0, 0, 8, 0);
        UpdateTabStyles();
        txtSearch.Font = UITheme.FontBody;
        txtSearch.Height = 34;
        txtSearch.Width = 260;
        txtSearch.Margin = new Padding(0, 4, 8, 0);

        lblFilter.Font = UITheme.FontBody;
        lblFilter.ForeColor = UITheme.TextSecondary;
        lblFilter.Margin = new Padding(4, 8, 4, 0);

        cboStatus.Font = UITheme.FontBody;
        cboStatus.Height = 34;
        cboStatus.Width = 160;
        cboStatus.Margin = new Padding(0, 4, 8, 0);

        btnFilterAll.Height = 34;
        btnFilterUpcoming.Height = 34;
        btnFilterOverdue.Height = 34;
        btnFilterAll.Margin = new Padding(0, 4, 4, 0);
        btnFilterUpcoming.Margin = new Padding(0, 4, 4, 0);
        btnFilterOverdue.Margin = new Padding(0, 4, 8, 0);
        UpdateDeadlineFilterStyles();

        chkIncludeClosed.Font = UITheme.FontSmall;
        chkIncludeClosed.ForeColor = UITheme.TextPrimary;
        chkIncludeClosed.Height = 34;
        chkIncludeClosed.Margin = new Padding(4, 6, 8, 0);

        btnResetFilter.Height = 34;
        btnResetFilter.Margin = new Padding(0, 4, 0, 0);
        UITheme.ApplySecondaryButton(btnResetFilter);
        pnlReviewerDetailHeader.BackColor = Color.FromArgb(241, 245, 249);
        btnBackToReviewers.Height = 32;
        btnBackToReviewers.Margin = new Padding(0, 4, 16, 0);
        UITheme.ApplySecondaryButton(btnBackToReviewers);
        lblReviewerDetailTitle.Font = UITheme.FontBodyBold;
        lblReviewerDetailTitle.ForeColor = UITheme.TextPrimary;
        lblReviewerDetailTitle.Margin = new Padding(0, 6, 0, 0);
        btnViewReviewerAssignments.Height = 40;
        btnOpenArticle.Height = 40;
        btnViewScore.Height = 40;
        UITheme.ApplyPrimaryButton(btnViewReviewerAssignments);
        UITheme.ApplySecondaryButton(btnOpenArticle);
        UITheme.ApplySecondaryButton(btnViewScore);
        ConfigureGrids();
        ConfigureArticleSorting();
        EditorialLayout.ShowEmptyState(dgvArticles, () =>
        {
            if (_isLoading) return LanguageService.CurrentLanguage == "en" ? "Loading review data..." : "Đang tải dữ liệu phản biện...";
            if (!string.IsNullOrEmpty(_loadError)) return _loadError;
            return LanguageService.CurrentLanguage == "en" ? "No manuscripts match the filter." : "Không có bản thảo nào phù hợp bộ lọc.";
        });

        EditorialLayout.ShowEmptyState(dgvReviewers, () =>
        {
            if (_isLoading) return LanguageService.CurrentLanguage == "en" ? "Loading reviewer workload..." : "Đang tải số bài mỗi người đang phản biện...";
            if (!string.IsNullOrEmpty(_loadError)) return _loadError;
            return LanguageService.CurrentLanguage == "en" ? "No reviewers match the filter." : "Không có người phản biện nào phù hợp bộ lọc.";
        });

        EditorialLayout.ShowEmptyState(dgvReviews, () =>
        {
            if (_isLoading) return LanguageService.CurrentLanguage == "en" ? "Loading assignments..." : "Đang tải phân công...";
            if (!string.IsNullOrEmpty(_loadError)) return _loadError;
            return LanguageService.CurrentLanguage == "en" ? "No review assignments found for this reviewer." : "Không có phân công phản biện nào của chuyên gia này.";
        });
    }

    private void ConfigureGrids()
    {
        UITheme.ApplyModernGridStyle(dgvArticles, enableContentSizing: false);
        dgvArticles.RowTemplate.Height = 76;
        dgvArticles.ReadOnly = true;
        dgvArticles.EditMode = DataGridViewEditMode.EditProgrammatically;
        dgvArticles.Columns.Clear();
        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "BaiBao",
            HeaderText = "Bản thảo",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
        });
        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Vong",
            HeaderText = "Vòng",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
        });
        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TienDo",
            HeaderText = "Tiến độ",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
        });
        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "HanTheoDoi",
            HeaderText = "Thứ tự mời và thời hạn",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
        });
        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "CanXuLy",
            HeaderText = WorkflowHandlerText.Header(LanguageService.CurrentLanguage == "en"),
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
        });
        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "colAction",
            HeaderText = "Thao tác",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            Width = 145,
            MinimumWidth = 135,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleCenter },
            HeaderCell = { Style = { Alignment = DataGridViewContentAlignment.MiddleCenter } }
        });

        ConfigureReviewGridColumns(dgvArticles,
            ("BaiBao", 240, 100));

        dgvArticles.CellPainting += DgvArticles_CellPainting;
        UITheme.ApplyModernGridStyle(dgvReviewers, enableContentSizing: false);
        dgvReviewers.RowTemplate.Height = 74;
        dgvReviewers.ReadOnly = true;
        dgvReviewers.EditMode = DataGridViewEditMode.EditProgrammatically;
        dgvReviewers.Columns.Clear();
        dgvReviewers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "NguoiPhanBien",
            HeaderText = "Người phản biện",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { WrapMode = DataGridViewTriState.True }
        });
        dgvReviewers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "DangNhan",
            HeaderText = "Đang nhận",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
        });
        dgvReviewers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ChoDuPhong",
            HeaderText = "Chờ trả lời / Dự phòng",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
        });
        dgvReviewers.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "QuaHan",
            HeaderText = "Quá hạn",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = { Alignment = DataGridViewContentAlignment.MiddleLeft }
        });

        ConfigureReviewGridColumns(dgvReviewers,
            ("NguoiPhanBien", 240, 38),
            ("DangNhan", 140, 22),
            ("ChoDuPhong", 150, 22),
            ("QuaHan", 110, 18));

        dgvReviewers.CellPainting += DgvReviewers_CellPainting;
        UITheme.ApplyModernGridStyle(dgvReviews, enableContentSizing: false);
        dgvReviews.RowTemplate.Height = 74;
        dgvReviews.ReadOnly = true;
        dgvReviews.EditMode = DataGridViewEditMode.EditProgrammatically;
        SetupGridColumns();

        ConfigureReviewGridColumns(dgvReviews,
            ("BaiBao", 220, 32),
            ("Vong", 70, 10),
            ("TrangThai", 120, 16),
            ("HanPhanHoi", 110, 14),
            ("HanNop", 110, 14),
            ("Diem", 60, 7),
            ("KienNghi", 80, 7));

        dgvReviews.CellPainting += DgvReviews_CellPainting;
    }

    private void SetupGridColumns()
    {
        dgvReviews.Columns.Clear();

        dgvReviews.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "BaiBao",
            HeaderText = LanguageService.CurrentLanguage == "en" ? "Manuscript" : "Bản thảo",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
        });

        dgvReviews.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Vong",
            HeaderText = LanguageService.Get("Col_Round") ?? "Vòng",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Font = UITheme.FontBody }
        });

        dgvReviews.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TrangThai",
            HeaderText = LanguageService.Get("Col_Stage") ?? "Trạng thái",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
        });

        dgvReviews.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "HanPhanHoi",
            HeaderText = LanguageService.CurrentLanguage == "en" ? "Response due" : "Hạn trả lời",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, WrapMode = DataGridViewTriState.True }
        });

        dgvReviews.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "HanNop",
            HeaderText = LanguageService.CurrentLanguage == "en" ? "Completion due" : "Hạn nộp",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, WrapMode = DataGridViewTriState.True }
        });

        dgvReviews.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Diem",
            HeaderText = LanguageService.Get("Col_Score") ?? "Điểm",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft, Font = UITheme.FontBodyBold }
        });

        dgvReviews.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "KienNghi",
            HeaderText = LanguageService.Get("Col_Recommendation") ?? "Kiến nghị",
            SortMode = DataGridViewColumnSortMode.NotSortable,
            DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
        });
    }

    private void UpdateTabStyles()
    {
        bool isArticle = _viewMode == ReviewViewMode.ByArticle;
        bool isReviewer = _viewMode is ReviewViewMode.ByReviewer or ReviewViewMode.ReviewerDetail;

        ApplyTabButtonStyle(btnModeByArticle, isArticle);
        ApplyTabButtonStyle(btnModeByReviewer, isReviewer);
    }

    private void ApplyTabButtonStyle(ModernButton btn, bool active)
    {
        QL_TapChi_WinForms.UI.Styles.ButtonPalette.SetChoice(btn, active);
        btn.UseConfiguredColors = true;
        if (active)
        {
            btn.NormalColor = Color.FromArgb(228, 239, 250); // #E4EFFA
            btn.BorderColor = Color.FromArgb(29, 161, 242);  // #1DA1F2
            btn.ForeColor = Color.FromArgb(15, 23, 42);     // #0F172A
            btn.HoverColor = Color.FromArgb(214, 232, 248);
            btn.PressedColor = Color.FromArgb(193, 220, 244);
            btn.Font = UITheme.FontBodyBold;
        }
        else
        {
            btn.NormalColor = Color.White;
            btn.BorderColor = Color.FromArgb(226, 232, 240); // #E2E8F0
            btn.ForeColor = Color.FromArgb(71, 85, 105);    // #475569
            btn.HoverColor = Color.FromArgb(248, 250, 252);
            btn.PressedColor = Color.FromArgb(241, 245, 249);
            btn.Font = UITheme.FontBody;
        }
        btn.Invalidate();
    }

    public void SetViewMode(ReviewViewMode mode)
    {
        if(mode!=_viewMode)
        {
            _viewFilters[_viewMode]=(_searchText,_statusFilterIndex,_deadlineFilter,_includeClosed);
            _restoringReviewFilters=true;
            var saved=_viewFilters.GetValueOrDefault(mode,("",0,DeadlineFilterMode.All,false));
            _searchText=saved.Item1;_statusFilterIndex=saved.Item2;_deadlineFilter=saved.Item3;_includeClosed=saved.Item4;
            txtSearch.Text=_searchText;chkIncludeClosed.Checked=_includeClosed;
            _restoringReviewFilters=false;
            SetReviewOverviewSelection(_snapshot,null);
        }
        _viewMode = mode;
        UpdateTabStyles();

        pnlReviewerDetailHeader.Visible = (mode == ReviewViewMode.ReviewerDetail);
        dgvArticles.Visible = (mode == ReviewViewMode.ByArticle);
        dgvReviewers.Visible = (mode == ReviewViewMode.ByReviewer);
        dgvReviews.Visible = (mode == ReviewViewMode.ReviewerDetail);

        if (mode == ReviewViewMode.ByArticle)
        {
            dgvArticles.BringToFront();
        }
        else if (mode == ReviewViewMode.ByReviewer)
        {
            dgvReviewers.BringToFront();
        }
        else if (mode == ReviewViewMode.ReviewerDetail)
        {
            pnlReviewerDetailHeader.BringToFront();
            dgvReviews.BringToFront();
        }

        UpdateSearchPlaceholder();
        UpdateStatusFilterDropdownItems();
        UpdateActionsState();
        RefreshActiveGrid();
        ArrangeReceivedLayout();
    }

    private void UpdateSearchPlaceholder()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (_viewMode == ReviewViewMode.ByArticle)
        {
            txtSearch.PlaceholderText = isEn ? "Search manuscript code, title..." : "Tìm mã bài, tiêu đề...";
        }
        else if (_viewMode == ReviewViewMode.ByReviewer)
        {
            txtSearch.PlaceholderText = isEn ? "Search reviewer name, affiliation..." : "Tìm tên, cơ quan chuyên gia...";
        }
        else
        {
            txtSearch.PlaceholderText = isEn ? "Search in reviewer assignments..." : "Tìm bài của chuyên gia...";
        }
    }

    private void UpdateStatusFilterDropdownItems()
    {
        _isUpdatingStatusFilter = true;
        try
        {
            cboStatus.Items.Clear();
            bool isEn = LanguageService.CurrentLanguage == "en";
            lblFilter.Text = _viewMode switch
            {
                ReviewViewMode.ByArticle => isEn ? "Filter manuscripts:" : "Lọc bài:",
                ReviewViewMode.ByReviewer => isEn ? "Filter reviewers:" : "Lọc người:",
                _ => isEn ? "Assignment status:" : "Trạng thái phân công:"
            };
            cboStatus.AccessibleName = lblFilter.Text.TrimEnd(':');

            if (_viewMode == ReviewViewMode.ByArticle)
            {
                cboStatus.Items.AddRange(new object[]
                {
                    isEn ? "All manuscripts" : "Tất cả bài báo",
                    isEn ? "Has unanswered invitations" : "Có lời mời chưa trả lời",
                    isEn ? "Has reviewers working" : "Có người đang phản biện",
                    isEn ? "Has completed review assignments" : "Có người đã đánh giá",
                    isEn ? "Has assignments needing attention" : "Có phân công cần xử lý",
                    isEn ? "Has overdue assignments" : "Có phân công quá hạn",
                    isEn ? "Missing reviewers" : "Thiếu phản biện",
                    isEn ? "Reviews ready to summarize" : "Đủ phiếu chờ tổng hợp",
                    isEn ? "Conflicting reviews" : "Phản biện bất đồng",
                    isEn ? "Invitation expired" : "Lời mời quá hạn",
                    isEn ? "Not yet invited" : "Chưa mời phản biện",
                    isEn ? "Post-review dossier" : "Có tờ trình hoặc phản biện bổ sung",

                });
            }
            else if(_viewMode==ReviewViewMode.ReviewerDetail)
            {
                cboStatus.Items.AddRange(isEn
                    ?new object[]{"All assignments","Awaiting invitation response","Under peer review","Reserve","Completed","Declined","Cancelled","Unknown status"}
                    :new object[]{"Tất cả phân công","Chờ trả lời lời mời","Đang phản biện","Dự phòng","Đã đánh giá","Đã từ chối","Đã hủy","Trạng thái chưa rõ"});
            }
            else
            {
                cboStatus.Items.AddRange(new object[]
                {
                    isEn ? "All reviewers" : "Tất cả người phản biện",
                    isEn ? "Has reviews in progress" : "Có bài đang phản biện",
                    isEn ? "Has unanswered invitations" : "Có lời mời chưa trả lời",
                    isEn ? "Has reserve assignments" : "Có phân công dự phòng",
                    isEn ? "Has overdue assignments" : "Có phân công quá hạn"
                });
            }
            cboStatus.DropDownWidth = Math.Max(cboStatus.Width,
                cboStatus.Items.Cast<object>().Select(item => TextRenderer.MeasureText(
                    cboStatus.GetItemText(item), cboStatus.Font).Width + EditorialDialogLayout.Px(cboStatus, 32)).DefaultIfEmpty(0).Max());
            cboStatus.SelectedIndex = Math.Clamp(ReviewFilterIndex(_statusFilterIndex), 0, Math.Max(0, cboStatus.Items.Count - 1));
        }
        finally
        {
            _isUpdatingStatusFilter = false;
        }
    }

    private void DgvArticles_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        string colName = dgvArticles.Columns[e.ColumnIndex].Name;
        if(colName=="TienDo"&&dgvArticles.Rows[e.RowIndex].Tag is ReviewWorkspaceArticle{AwaitingInvitation:true})
        {
            e.Paint(e.ClipBounds,DataGridViewPaintParts.Background|DataGridViewPaintParts.SelectionBackground|DataGridViewPaintParts.Border);
            if(e.Graphics!=null)TextRenderer.DrawText(e.Graphics,Convert.ToString(e.Value)??"",UITheme.FontBodyBold,Rectangle.Inflate(e.CellBounds,-8,-4),AttentionPresentation.Gold,TextFormatFlags.WordBreak|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
            e.Handled=true;return;
        }

        if (colName == "HanTheoDoi")
        {
            if (dgvArticles.Rows[e.RowIndex].Tag is ReviewWorkspaceArticle article && (article.AwaitingInvitation || article.OverdueAssignments > 0 || article.QueueAttention || article.Assignments.Any(a=>a.IsDueSoon)))
            {
                e.Paint(e.ClipBounds,DataGridViewPaintParts.Background|DataGridViewPaintParts.SelectionBackground|DataGridViewPaintParts.Border);
                var ink=article.OverdueAssignments>0||article.QueueAttention?AttentionPresentation.Red:AttentionPresentation.Gold;
                if(e.Graphics!=null)TextRenderer.DrawText(e.Graphics,Convert.ToString(e.Value)??"",UITheme.FontBodyBold,Rectangle.Inflate(e.CellBounds,-8,-4),ink,TextFormatFlags.WordBreak|TextFormatFlags.VerticalCenter|TextFormatFlags.NoPrefix);
                e.Handled=true;return;
            }
            string text = e.Value?.ToString() ?? "";
            bool isWarning = text.IndexOf("⚠️", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.IndexOf("quá hạn", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.IndexOf("overdue", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isUpcoming = text.IndexOf("Sắp", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              text.IndexOf("soon", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isWarning || isUpcoming)
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                if (e.Graphics == null) return;

                Color textColor = isWarning ? Color.FromArgb(185, 28, 28) : AttentionPresentation.Gold;
                Color bgColor = isWarning ? Color.FromArgb(254, 242, 242) : Color.FromArgb(255, 251, 235);
                Color borderColor = isWarning ? Color.FromArgb(254, 202, 202) : Color.FromArgb(253, 230, 138);

                int Px(int n) => (int)Math.Round(n * dgvArticles.DeviceDpi / 96.0);
                int badgeHeight = Math.Min(Px(30), e.CellBounds.Height - Px(14));
                var font = UITheme.FontSmallBold;
                var size = e.Graphics.MeasureString(text, font);
                int badgeWidth = Math.Min(e.CellBounds.Width - Px(14), (int)size.Width + Px(18));

                int x = e.CellBounds.X + Px(8);
                int y = e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2;
                var rect = new Rectangle(x, y, badgeWidth, badgeHeight);

                using (var path = UITheme.CreateRoundedRectangle(rect, 4))
                using (var brush = new SolidBrush(bgColor))
                using (var pen = new Pen(borderColor, 1))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.DrawPath(pen, path);
                }

                TextRenderer.DrawText(e.Graphics, text, font, rect, textColor,
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

                e.Handled = true;
            }
        }

        if (colName == "colAction")
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
            if (e.Graphics == null) return;
            var article = (e.RowIndex >= 0 && e.RowIndex < dgvArticles.Rows.Count ? dgvArticles.Rows[e.RowIndex].Tag : null) as ReviewWorkspaceArticle;

            bool isEn = LanguageService.CurrentLanguage == "en";
            string btnText = GetReviewActionText(article, isEn);

            int Px(int n) => (int)Math.Round(n * dgvArticles.DeviceDpi / 96.0);
            using var font = new Font(dgvArticles.Font, FontStyle.Bold);
            int textWidth = TextRenderer.MeasureText(e.Graphics, btnText, font, Size.Empty, TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix).Width;
            int btnWidth = Math.Max(Px(130), textWidth + Px(16));
            btnWidth = Math.Min(btnWidth, Math.Max(Px(90), e.CellBounds.Width - Px(8)));
            int btnHeight = Math.Max(Px(40), font.Height + Px(12));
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
            return;
        }
    }

    private void DgvReviewers_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        string colName = dgvReviewers.Columns[e.ColumnIndex].Name;

        if (colName == "QuaHan")
        {
            string text = e.Value?.ToString() ?? "";
            bool isWarning = text.IndexOf("⚠️", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.IndexOf("quá hạn", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.IndexOf("overdue", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isWarning)
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                if (e.Graphics == null) return;

                Color textColor = Color.FromArgb(185, 28, 28);
                Color bgColor = Color.FromArgb(254, 242, 242);
                Color borderColor = Color.FromArgb(254, 202, 202);

                int Px(int n) => (int)Math.Round(n * dgvReviewers.DeviceDpi / 96.0);
                int badgeHeight = Math.Min(Px(28), e.CellBounds.Height - Px(14));
                var font = UITheme.FontSmallBold;
                var size = e.Graphics.MeasureString(text, font);
                int badgeWidth = Math.Min(e.CellBounds.Width - Px(12), (int)size.Width + Px(18));

                int x = e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2;
                var rect = new Rectangle(x, y, badgeWidth, badgeHeight);

                using (var path = UITheme.CreateRoundedRectangle(rect, 4))
                using (var brush = new SolidBrush(bgColor))
                using (var pen = new Pen(borderColor, 1))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.DrawPath(pen, path);
                }

                TextRenderer.DrawText(e.Graphics, text, font, rect, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

                e.Handled = true;
            }
        }
    }

    private void DgvReviews_CellPainting(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        string colName = dgvReviews.Columns[e.ColumnIndex].Name;

        if (colName == "TrangThai")
        {
            e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
            if (e.Graphics == null) return;

            string statusText = e.Value?.ToString() ?? "";
            var (textColor, bgColor, borderColor) = UITheme.GetStageColors(statusText);

            int Px(int n) => (int)Math.Round(n * dgvReviews.DeviceDpi / 96.0);
            int badgeHeight = Math.Min(Px(28), e.CellBounds.Height - Px(12));
            var font = UITheme.FontSmallBold;
            var size = e.Graphics.MeasureString(statusText, font);
            int badgeWidth = Math.Min(e.CellBounds.Width - Px(12), (int)size.Width + Px(20));

            int x = e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2;
            int y = e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2;
            var rect = new Rectangle(x, y, badgeWidth, badgeHeight);

            using (var path = UITheme.CreateRoundedRectangle(rect, 4))
            using (var brush = new SolidBrush(bgColor))
            using (var pen = new Pen(borderColor, 1))
            {
                e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                e.Graphics.FillPath(brush, path);
                e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(e.Graphics, statusText, font, rect, textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);

            e.Handled = true;
        }
        else if (colName is "HanPhanHoi" or "HanNop")
        {
            string text = e.Value?.ToString() ?? "";
            bool isOverdue = text.IndexOf("Quá hạn", StringComparison.OrdinalIgnoreCase) >= 0 ||
                             text.IndexOf("Overdue", StringComparison.OrdinalIgnoreCase) >= 0;
            bool isUpcoming = text.IndexOf("Còn", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              text.IndexOf("left", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              text.IndexOf("hôm nay", StringComparison.OrdinalIgnoreCase) >= 0 ||
                              text.IndexOf("today", StringComparison.OrdinalIgnoreCase) >= 0;

            if (isOverdue || isUpcoming)
            {
                e.Paint(e.ClipBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);
                if (e.Graphics == null) return;

                var lines = text.Split(new[] { "\r\n", "\n" }, StringSplitOptions.None);
                var font = UITheme.FontSmallBold;

                float maxW = 0;
                foreach (var l in lines)
                {
                    var s = e.Graphics.MeasureString(l, font);
                    if (s.Width > maxW) maxW = s.Width;
                }

                int badgeWidth = Math.Min(e.CellBounds.Width - 10, (int)maxW + 20);
                int badgeHeight = lines.Length > 1 
                    ? Math.Min(48, e.CellBounds.Height - 10) 
                    : Math.Min(26, e.CellBounds.Height - 12);

                int x = e.CellBounds.X + (e.CellBounds.Width - badgeWidth) / 2;
                int y = e.CellBounds.Y + (e.CellBounds.Height - badgeHeight) / 2;
                var rect = new Rectangle(x, y, badgeWidth, badgeHeight);

                Color bgColor = isOverdue ? Color.FromArgb(254, 242, 242) : Color.FromArgb(255, 251, 235);
                Color borderColor = isOverdue ? Color.FromArgb(254, 202, 202) : Color.FromArgb(253, 230, 138);
                Color textColor = isOverdue ? Color.FromArgb(185, 28, 28) : AttentionPresentation.Gold;

                using (var path = UITheme.CreateRoundedRectangle(rect, 4))
                using (var brush = new SolidBrush(bgColor))
                using (var pen = new Pen(borderColor, 1))
                {
                    e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.None;
                    e.Graphics.FillPath(brush, path);
                    e.Graphics.DrawPath(pen, path);
                }

                TextRenderer.DrawText(e.Graphics, text, font, rect, textColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (lines.Length <= 1 ? TextFormatFlags.SingleLine : TextFormatFlags.WordBreak));

                e.Handled = true;
            }
        }
    }

    private void ApplyLanguage()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblTitle.Text = LanguageService.Get("Reviews_Title") ?? (isEn ? "Peer Review Management" : "Quản lý phản biện");
        btnAssignNew.Text = isEn ? "Prepare review" : "Chọn và mời phản biện";
        btnRefresh.Text = LanguageService.Get("Refresh") ?? (isEn ? "Refresh" : "Làm mới");

        btnModeByArticle.Text = isEn ? "By manuscript" : "Theo bài";
        btnModeByReviewer.Text = isEn ? "By reviewer" : "Theo người";

        lblFilter.Text = isEn ? "Status:" : "Trạng thái:";
        btnFilterAll.Text = isEn ? "All" : "Tất cả hạn";
        btnFilterUpcoming.Text = isEn ? "Due soon (≤ 3d)" : "Sắp đến hạn (≤ 3 ngày)";
        btnFilterOverdue.Text = isEn ? "Overdue" : "Đã quá hạn";
        chkIncludeClosed.Text = isEn ? "Include closed / history" : "Bao gồm hồ sơ đã đóng / lịch sử";
        btnResetFilter.Text = isEn ? "Clear filters" : "Bỏ lọc";
        FilterButtonStyle.Apply(btnResetFilter);

        btnBackToReviewers.Text = isEn ? "← Back to reviewers" : "← Danh sách phản biện";

        btnViewReviewerAssignments.Text = isEn ? "View active assignments" : "Xem bài đang nhận";
        btnOpenArticle.Text = LanguageService.Get("Reviews_BtnOpenArticle") ?? (isEn ? "View manuscript" : "Xem bài báo");
        btnViewScore.Text = LanguageService.Get("Reviews_BtnScore") ?? (isEn ? "View review report" : "Xem phiếu phản biện");

        UpdateSearchPlaceholder();
        UpdateStatusFilterDropdownItems();

        if (dgvArticles.Columns["BaiBao"] != null) dgvArticles.Columns["BaiBao"].HeaderText = isEn ? "Manuscript" : "Bản thảo";
        if (dgvArticles.Columns["Vong"] != null) dgvArticles.Columns["Vong"].HeaderText = isEn ? "Round" : "Vòng";
        if (dgvArticles.Columns["TienDo"] != null) dgvArticles.Columns["TienDo"].HeaderText = isEn ? "Progress" : "Tiến độ";
        if (dgvArticles.Columns["HanTheoDoi"] != null) dgvArticles.Columns["HanTheoDoi"].HeaderText = isEn ? "Invitation order and deadlines" : "Thứ tự mời và thời hạn";
        if (dgvArticles.Columns["CanXuLy"] != null) dgvArticles.Columns["CanXuLy"].HeaderText = WorkflowHandlerText.Header(isEn);
        if (dgvArticles.Columns["colAction"] != null) dgvArticles.Columns["colAction"].HeaderText = isEn ? "Action" : "Thao tác";

        if (dgvReviewers.Columns["NguoiPhanBien"] != null) dgvReviewers.Columns["NguoiPhanBien"].HeaderText = isEn ? "Reviewer" : "Người phản biện";
        if (dgvReviewers.Columns["DangNhan"] != null) dgvReviewers.Columns["DangNhan"].HeaderText = isEn ? "Reviews in progress" : "Đang đánh giá";
        if (dgvReviewers.Columns["ChoDuPhong"] != null) dgvReviewers.Columns["ChoDuPhong"].HeaderText = isEn ? "Pending / Reserve" : "Chờ trả lời / Dự phòng";
        if (dgvReviewers.Columns["QuaHan"] != null) dgvReviewers.Columns["QuaHan"].HeaderText = isEn ? "Overdue" : "Quá hạn";

        if (dgvReviews.Columns["BaiBao"] != null) dgvReviews.Columns["BaiBao"].HeaderText = isEn ? "Manuscript" : "Bản thảo";
        if (dgvReviews.Columns["Vong"] != null) dgvReviews.Columns["Vong"].HeaderText = isEn ? "Round" : "Vòng";
        if (dgvReviews.Columns["TrangThai"] != null) dgvReviews.Columns["TrangThai"].HeaderText = isEn ? "Stage" : "Trạng thái";
        if (dgvReviews.Columns["HanPhanHoi"] != null) dgvReviews.Columns["HanPhanHoi"].HeaderText = isEn ? "Response due" : "Hạn trả lời";
        if (dgvReviews.Columns["HanNop"] != null) dgvReviews.Columns["HanNop"].HeaderText = isEn ? "Completion due" : "Hạn nộp";
        if (dgvReviews.Columns["Diem"] != null) dgvReviews.Columns["Diem"].HeaderText = isEn ? "Score" : "Điểm";
        if (dgvReviews.Columns["KienNghi"] != null) dgvReviews.Columns["KienNghi"].HeaderText = isEn ? "Recommendation" : "Kiến nghị";

        ApplyPermissions();
        RefreshActiveGrid();
    }
}
