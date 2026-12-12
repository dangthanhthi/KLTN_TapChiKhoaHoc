using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.Services.Utilities;
using QL_TapChi_WinForms.UI.Components;
using QL_TapChi_WinForms.UI.Styles;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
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

    internal void ConfigureLayout()
    {
        lblTitle.Font = UITheme.FontTitle;
        txtSearch.Font = UITheme.FontBody;
        cboCategory.Font = UITheme.FontBody;
        cboSpecialFilter.Font = UITheme.FontBody;
        cboArticleStatus.Font = UITheme.FontBody;
        lblCategory.Font = UITheme.FontBody;
        lblSpecialFilter.Font = UITheme.FontBody;
        lblArticleStatus.Font = UITheme.FontBody;

        UITheme.ApplySecondaryButton(btnRefresh);
        UITheme.ApplySecondaryButton(btnToggleFilters);
        UITheme.ApplySecondaryButton(btnResetFilter);

        btnRefresh.Font = UITheme.FontBody;
        btnToggleFilters.Font = UITheme.FontBody;
        btnResetFilter.Font = UITheme.FontBody;

        pnlAdvancedFilters.Visible = _advancedFiltersExpanded;

        UITheme.ApplyModernGridStyle(dgvArticles, enableContentSizing: false);
        dgvArticles.ReadOnly = true;
        dgvArticles.EditMode = DataGridViewEditMode.EditProgrammatically;
        dgvArticles.CellPainting += DgvArticles_CellPainting;
        dgvArticles.CellToolTipTextNeeded += DgvArticles_CellToolTipTextNeeded;

        EditorialLayout.ShowEmptyState(dgvArticles, () => _loadingArticles
            ? (LanguageService.CurrentLanguage == "en" ? "Loading manuscripts…" : "Đang tải bản thảo…")
            : _articleLoadFailed
                ? (LanguageService.CurrentLanguage == "en" ? "Unable to load data. Reopen this section to try again." : "Không tải được dữ liệu. Mở lại mục này để thử lại.")
                : (LanguageService.CurrentLanguage == "en" ? "No manuscripts match the current filter." : "Không có bản thảo phù hợp với bộ lọc hiện tại."));

        SetupGridColumns();
        BuildArticleActionsLayout();
        SetupContextMenu();
        UpdateFilterToggleState();
        UpdateSectionPresentation();
    }

    private void SetupGridColumns()
    {
        dgvArticles.Columns.Clear();

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "MaDinhDanh",
            HeaderText = LanguageService.Get("Col_ArticleCode"),
            Visible = false
        });

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TieuDe",
            HeaderText = LanguageService.CurrentLanguage == "en" ? "Manuscript" : "Bản thảo",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = 58f,
            MinimumWidth = Px(240),
            SortMode = DataGridViewColumnSortMode.Automatic,
            DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
        });

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "ChuyenNganh",
            HeaderText = LanguageService.Get("Col_Field"),
            Visible = false
        });

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TacGia",
            HeaderText = LanguageService.CurrentLanguage == "en" ? "Author / Field" : "Tác giả / Chuyên ngành",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill,
            FillWeight = 42f,
            MinimumWidth = Px(150),
            SortMode = DataGridViewColumnSortMode.Automatic,
            DefaultCellStyle = new DataGridViewCellStyle { WrapMode = DataGridViewTriState.True }
        });

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "TrangThai",
            HeaderText = WorkflowHandlerText.Header(LanguageService.CurrentLanguage == "en"),
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = Px(155),
            MinimumWidth = Px(145),
            SortMode = DataGridViewColumnSortMode.Automatic,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
        });

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "PhanBien",
            HeaderText = LanguageService.Get("Col_Reviews"),
            Visible = false
        });

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "NgayCapNhat",
            HeaderText = LanguageService.CurrentLanguage == "en" ? "Updated" : "Cập nhật",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = Px(135),
            MinimumWidth = Px(130),
            SortMode = DataGridViewColumnSortMode.Automatic,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleLeft }
        });

        dgvArticles.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "CanXuLy",
            HeaderText = LanguageService.CurrentLanguage == "en" ? "Action" : "Thao tác",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = Px(145),
            MinimumWidth = Px(135),
            SortMode = DataGridViewColumnSortMode.Automatic,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = DataGridViewContentAlignment.MiddleCenter, WrapMode = DataGridViewTriState.False }
        });
        dgvArticles.Columns["CanXuLy"].DisplayIndex = 4;
        ConfigureColumnsLayout();
    }

    private void ConfigureColumnsLayout()
    {
        if (dgvArticles == null || dgvArticles.IsDisposed) return;
        dgvArticles.SuspendLayout();
        try
        {
            if (dgvArticles.Columns["MaDinhDanh"] is { } colCode) colCode.Visible = false;
            if (dgvArticles.Columns["ChuyenNganh"] is { } colField) colField.Visible = false;
            if (dgvArticles.Columns["PhanBien"] is { } colReviews) colReviews.Visible = false;

            bool isEn = LanguageService.CurrentLanguage == "en";
            if (dgvArticles.Columns["TieuDe"] is { } colTitle)
            {
                colTitle.Visible = true;
                colTitle.DisplayIndex = 0;
                colTitle.HeaderText = isEn ? "Manuscript" : "Bản thảo";
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colTitle.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colTitle.FillWeight = 58f;
                colTitle.MinimumWidth = Px(240);
                colTitle.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            if (dgvArticles.Columns["TacGia"] is { } colAuthor)
            {
                colAuthor.Visible = true;
                colAuthor.DisplayIndex = 1;
                colAuthor.HeaderText = isEn ? "Author / Field" : "Tác giả / Chuyên ngành";
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colAuthor.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                colAuthor.FillWeight = 42f;
                colAuthor.MinimumWidth = Px(150);
                colAuthor.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            }

            if (dgvArticles.Columns["TrangThai"] is { } colStatus)
            {
                colStatus.Visible = true;
                colStatus.DisplayIndex = 2;
                colStatus.HeaderText = WorkflowHandlerText.Header(isEn);
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colStatus.Width = Px(155);
                colStatus.MinimumWidth = Px(145);
                colStatus.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            if (dgvArticles.Columns["NgayCapNhat"] is { } colDate)
            {
                colDate.Visible = true;
                colDate.DisplayIndex = 3;
                colDate.HeaderText = isEn ? "Updated" : "Cập nhật";
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) colDate.Width = Px(160);
                colDate.MinimumWidth = Px(150);
                colDate.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft;
            }

            if (dgvArticles.Columns["CanXuLy"] is { } casesColumn)
            {
                casesColumn.Visible = true;
                casesColumn.DisplayIndex = 4;
                casesColumn.HeaderText = isEn ? "Action" : "Thao tác";
                if (!ManualGridColumnSizing.IsManual(dgvArticles)) casesColumn.Width = Px(145);
                casesColumn.MinimumWidth = Px(135);
                casesColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
                casesColumn.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            GridTextAlignment.Set(dgvArticles, DataGridViewContentAlignment.MiddleLeft, "TieuDe", "TacGia", "TrangThai", "NgayCapNhat");
            GridTextAlignment.Set(dgvArticles, DataGridViewContentAlignment.MiddleCenter, "CanXuLy");
            GridTextAlignment.AlignHeaderTo(dgvArticles, 10, "TieuDe", "TacGia", "TrangThai", "NgayCapNhat");
            dgvArticles.RowTemplate.Height = Px(74);
            dgvArticles.RowTemplate.MinimumHeight = Px(68);
            dgvArticles.ColumnHeadersHeight = Px(40);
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
        if (dgvArticles.Rows[e.RowIndex].Tag is not BaiBao b) return;

        var col = dgvArticles.Columns[e.ColumnIndex];
        if (col == null || !col.Visible) return;

        e.Paint(e.CellBounds, DataGridViewPaintParts.Background | DataGridViewPaintParts.SelectionBackground | DataGridViewPaintParts.Border);

        bool isSelected = (e.State & DataGridViewElementStates.Selected) != 0;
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

            string codeText = string.IsNullOrWhiteSpace(b.MaDinhDanh) ? $"ID: {b.MaBaiBao}" : b.MaDinhDanh;
            string titleText = b.TieuDe ?? string.Empty;

            int codeH = TextRenderer.MeasureText("A", fontCode).Height;
            int gap = Px(2);
            int titleH = Math.Min(Math.Max(1, contentRect.Height - codeH - gap),
                TextRenderer.MeasureText(titleText, fontTitle, new Size(contentRect.Width, int.MaxValue),
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height);
            int top = contentRect.Top + Math.Max(0, (contentRect.Height - codeH - titleH - gap) / 2);
            var codeRect = new Rectangle(contentRect.Left, top, contentRect.Width, codeH);
            var titleRect = new Rectangle(contentRect.Left, top + codeH + gap, contentRect.Width, titleH);

            TextRenderer.DrawText(e.Graphics, codeText, fontCode, codeRect, secondaryColor,
                TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            TextRenderer.DrawText(e.Graphics, titleText, fontTitle, titleRect, primaryColor,
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            e.Handled = true;
        }
        else if (col.Name == "TacGia")
        {
            using var fontAuthor = new Font("Segoe UI", 11F, FontStyle.Regular);
            using var fontField = new Font("Segoe UI", 11F, FontStyle.Regular);

            string authorText = string.IsNullOrWhiteSpace(b.TenTacGia) ? "—" : b.TenTacGia;
            string fieldText = string.IsNullOrWhiteSpace(b.TenChuyenNganh) ? "—" : LanguageService.TranslateField(b.TenChuyenNganh);
            int gap = Px(2);
            int authorH = TextRenderer.MeasureText(authorText, fontAuthor, new Size(contentRect.Width, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            int fieldH = TextRenderer.MeasureText(fieldText, fontField, new Size(contentRect.Width, int.MaxValue),
                TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height;
            int top = contentRect.Top + Math.Max(0, (contentRect.Height - authorH - fieldH - gap) / 2);
            var r1 = new Rectangle(contentRect.Left, top, contentRect.Width, authorH);
            var r2 = new Rectangle(contentRect.Left, top + authorH + gap, contentRect.Width, fieldH);

            TextRenderer.DrawText(e.Graphics, authorText, fontAuthor, r1, primaryColor,
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            TextRenderer.DrawText(e.Graphics, fieldText, fontField, r2, secondaryColor,
                TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix);

            e.Handled = true;
        }
        else if (col.Name == "TrangThai")
        {
            using var fontHandler = new Font("Segoe UI", 11F, FontStyle.Regular);

            bool en = LanguageService.CurrentLanguage == "en";
            string handlerText = WorkflowHandlerText.Resolve(b, en);

            TextRenderer.DrawText(e.Graphics, handlerText, fontHandler,
                contentRect, primaryColor,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            e.Handled = true;
        }
        else if (col.Name == "NgayCapNhat")
        {
            using var fontDate = new Font("Segoe UI", 11F, FontStyle.Regular);
            string dateStr = b.HasUpdatedDate && b.NgayCapNhat > DateTime.MinValue ? b.NgayCapNhat.ToString("dd/MM/yyyy HH:mm") : "—";

            TextRenderer.DrawText(e.Graphics, dateStr, fontDate, contentRect, primaryColor,
                TextFormatFlags.SingleLine | TextFormatFlags.Left | TextFormatFlags.VerticalCenter);

            e.Handled = true;
        }
        else if (col.Name == "CanXuLy")
        {
            PaintArticleCases(e, contentRect);
            e.Handled = true;
        }
    }

    private void DgvArticles_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= dgvArticles.Rows.Count) return;
        if (dgvArticles.Rows[e.RowIndex].Tag is not BaiBao b) return;

        bool isEn = LanguageService.CurrentLanguage == "en";
        string code = string.IsNullOrWhiteSpace(b.MaDinhDanh) ? $"ID: {b.MaBaiBao}" : b.MaDinhDanh;
        string title = b.TieuDe ?? string.Empty;
        string author = string.IsNullOrWhiteSpace(b.TenTacGia) ? "—" : b.TenTacGia;
        string field = string.IsNullOrWhiteSpace(b.TenChuyenNganh) ? "—" : LanguageService.TranslateField(b.TenChuyenNganh);
        string status = LanguageService.TranslateStatus(b.TrangThai);
        if (e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex].Name == "TrangThai")
        {
            e.ToolTipText = status;
            return;
        }
        if (e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex].Name == "CanXuLy")
        {
            e.ToolTipText = dgvArticles.Rows[e.RowIndex].Cells["CanXuLy"].Value?.ToString() ?? "";
            return;
        }
        string dateStr = b.HasUpdatedDate && b.NgayCapNhat > DateTime.MinValue ? b.NgayCapNhat.ToString("dd/MM/yyyy HH:mm") : "—";

        var sb = new System.Text.StringBuilder();
        sb.AppendLine($"[{code}] {title}");
        sb.AppendLine(isEn ? $"Author: {author}" : $"Tác giả: {author}");
        sb.AppendLine(isEn ? $"Field: {field}" : $"Chuyên ngành: {field}");
        string handler = WorkflowHandlerText.Resolve(b, isEn);
        sb.AppendLine(isEn ? $"Stage: {status}" : $"Tình trạng: {status}");
        sb.AppendLine(isEn ? $"Next handler: {handler}" : $"Người xử lý: {handler}");
        sb.AppendLine(isEn ? $"Updated: {dateStr}" : $"Cập nhật: {dateStr}");

        if (b.SoPhanBienDaGiao > 0)
        {
            string revText = isEn ? $"Reviews: {b.SoPhanBienDaDanhGia}/{b.SoPhanBienDaGiao}" : $"Phản biện: {b.SoPhanBienDaDanhGia}/{b.SoPhanBienDaGiao} phiếu";
            sb.AppendLine(revText);
        }

        if (!string.IsNullOrWhiteSpace(b.MaDOI))
        {
            sb.AppendLine($"DOI: {b.MaDOI}");
        }

        if (!string.IsNullOrWhiteSpace(b.TenSoTapChi))
        {
            sb.Append(isEn ? $"Issue: {b.TenSoTapChi}" : $"Số tạp chí: {b.TenSoTapChi}");
            if (b.TrangBatDau > 0 && b.TrangKetThuc >= b.TrangBatDau)
            {
                sb.Append(isEn ? $" (pp. {b.TrangBatDau}-{b.TrangKetThuc})" : $" (trang {b.TrangBatDau}-{b.TrangKetThuc})");
            }
            sb.AppendLine();
        }

        if (b.HasRevisionSubmission)
        {
            sb.AppendLine(isEn ? "• Author has submitted revision" : "• Tác giả đã nộp bản sửa");
        }

        e.ToolTipText = sb.ToString().TrimEnd();
    }

    private void BuildArticleActionsLayout()
    {
        components ??= new System.ComponentModel.Container();
        foreach (var control in new Control[] { btnRevisionProposal, btnRereviewAssignment,
            btnWithdrawal, btnConcern, btnConcernResolution, btnPublicationAmendment,
            btnExportCsv, btnAdd, btnEdit, btnDelete })
        {
            control.Parent?.Controls.Remove(control);
            components.Add(control);
        }
    }

    private void UpdateFilterToggleState()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        int activeCount = (cboCategory.SelectedIndex > 0 ? 1 : 0) + (cboSpecialFilter != null && cboSpecialFilter.SelectedIndex > 0 ? 1 : 0);

        FilterButtonStyle.ApplyToggle(btnToggleFilters,_advancedFiltersExpanded);
        btnResetFilter.Visible=false;
        ArrangeReceivedArticleLayout();
        NetCompatibility.SetSearchPlaceholder(txtSearch, isEn
            ? "Search by code, title, author or DOI..."
            : "Tìm mã bài, tiêu đề, tác giả hoặc DOI...");
    }

    private void BtnToggleFilters_Click(object? sender, EventArgs e)
    {
        if(_advancedFiltersExpanded){BtnResetFilter_Click(sender,e);return;}
        _advancedFiltersExpanded = true;
        pnlAdvancedFilters.Visible = _advancedFiltersExpanded;
        UpdateFilterToggleState();
        ArrangeReceivedArticleLayout();
    }

    private void BtnResetFilter_Click(object? sender, EventArgs e)
    {
        _advancedFiltersExpanded = false;
        pnlAdvancedFilters.Visible = false;
        bool was = _isInitializing;
        bool wasUpdating = _updatingFilters;
        _isInitializing = true;
        _updatingFilters = true;
        try
        {
            txtSearch.Clear();
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            if (cboSpecialFilter != null && cboSpecialFilter.Items.Count > 0) cboSpecialFilter.SelectedIndex = 0;
            if (cboArticleStatus.Items.Count > 0) cboArticleStatus.SelectedIndex = 0;
        }
        finally
        {
            _isInitializing = was;
            _updatingFilters = wasUpdating;
        }
        UpdateFilterToggleState();
        _ = LoadArticlesCoreAsync(false);
    }

    public void UpdateSectionPresentation()
    {
        if (IsDisposed) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        var currentArticle = dgvArticles.CurrentRow?.Tag as BaiBao;
        bool hasArticle = CanUseSelectedArticle();
        bool isEditor = AuthService.IsActingAsEditor();

        ConfigureColumnsLayout();

        if (_currentSection == WorkspaceSection.Revisions)
        {
            lblTitle.Text = isEn ? "Revisions and Proposals" : "Bản sửa và Tờ trình";
            flpPipelineTabs.Visible = true;
            btnTab0.Visible = true;
            btnTab1.Visible = true;
            btnTab0.Text = (isEn ? "Action required" : "Cần xử lý") + (_cachedActionableCount >= 0 ? $" ({_cachedActionableCount})" : "");
            btnTab1.Text = (isEn ? "Awaiting / Tracking" : "Đang theo dõi") + (_cachedMonitoringCount >= 0 ? $" ({_cachedMonitoringCount})" : "");
            for (int i = 2; i < _pipelineTabButtons.Count; i++) _pipelineTabButtons[i].Visible = false;

            ApplyPrimaryStyle(btnDetail);
            btnDetail.Visible = false;
            btnDetail.Enabled = hasArticle;
            btnDetail.Text = isEn ? "Open manuscript" : "Mở bài báo";

            if (_revisionProposalButton != null)
            {
                ApplySecondaryStyle(_revisionProposalButton);
                _revisionProposalButton.Visible = false;
                _revisionProposalButton.Enabled = false;
                _revisionProposalButton.Text = isEn ? "Revision proposal" : "Tờ trình bản sửa";
            }

            if (_rereviewPackageButton != null)
            {
                ApplySecondaryStyle(_rereviewPackageButton);
                _rereviewPackageButton.Visible = false;
                _rereviewPackageButton.Enabled = false;
                _rereviewPackageButton.Text = isEn ? "Re-review" : "Tái phản biện";
            }

            if (_rereviewAssignmentButton != null)
            {
                ApplySecondaryStyle(_rereviewAssignmentButton);
                _rereviewAssignmentButton.Visible = false;
                _rereviewAssignmentButton.Enabled = false;
                _rereviewAssignmentButton.Text = isEn ? "Re-review assignments" : "Phân công tái phản biện";
            }

            if (_productionButton != null) _productionButton.Visible = false;
            btnAdd.Visible = false;
            btnDelete.Visible = false;

            btnEdit.Visible = false;
            btnEdit.Enabled = false;

            if (_publicationAmendmentButton != null) _publicationAmendmentButton.Visible = false;
        }
        else if (_currentSection == WorkspaceSection.Copyediting)
        {
            lblTitle.Text = isEn ? "Copyediting and Proofs" : "Chế bản và Bản in thử";
            flpPipelineTabs.Visible = true;
            btnTab0.Visible = true;
            btnTab1.Visible = true;
            btnTab0.Text = (isEn ? "Action required" : "Cần xử lý") + (_cachedActionableCount >= 0 ? $" ({_cachedActionableCount})" : "");
            btnTab1.Text = (isEn ? "Awaiting / Tracking" : "Đang theo dõi") + (_cachedMonitoringCount >= 0 ? $" ({_cachedMonitoringCount})" : "");
            for (int i = 2; i < _pipelineTabButtons.Count; i++) _pipelineTabButtons[i].Visible = false;

            if (_productionButton != null)
            {
                ApplyPrimaryStyle(_productionButton);
                _productionButton.Visible = false;
                _productionButton.Enabled = false;
            }

            ApplyPrimaryStyle(btnDetail);
            btnDetail.Visible = false;
            btnDetail.Enabled = hasArticle;
            btnDetail.Text = isEn ? "Open manuscript" : "Mở bài báo";

            if (_revisionProposalButton != null) _revisionProposalButton.Visible = false;
            if (_rereviewPackageButton != null) _rereviewPackageButton.Visible = false;
            if (_rereviewAssignmentButton != null) _rereviewAssignmentButton.Visible = false;
            btnAdd.Visible = false;
            btnDelete.Visible = false;

            btnEdit.Visible = false;
            btnEdit.Enabled = false;

            if (_publicationAmendmentButton != null) _publicationAmendmentButton.Visible = false;
        }
        else if (_currentSection == WorkspaceSection.Published || _isPublishedOnlyMode)
        {
            lblTitle.Text = isEn ? "Published Articles" : "Bài báo đã xuất bản";
            flpPipelineTabs.Visible = false;

            ApplyPrimaryStyle(btnDetail);
            btnDetail.Visible = false;
            btnDetail.Enabled = hasArticle;
            btnDetail.Text = isEn ? "Open manuscript" : "Mở bài báo";

            btnAdd.Visible = false;
            btnEdit.Visible = false;
            btnDelete.Visible = false;

            if (_productionButton != null) _productionButton.Visible = false;
            if (_revisionProposalButton != null) _revisionProposalButton.Visible = false;
            if (_rereviewPackageButton != null) _rereviewPackageButton.Visible = false;
            if (_rereviewAssignmentButton != null) _rereviewAssignmentButton.Visible = false;
            if (_withdrawalButton != null) _withdrawalButton.Visible = false;

            if (_publicationAmendmentButton != null)
            {
                _publicationAmendmentButton.Visible = false;
                _publicationAmendmentButton.Enabled = false;
            }
        }
        else
        {
            flpPipelineTabs.Visible = true;
        }

        btnDetail.Visible = false;
        btnDetail.Enabled = hasArticle && !_openingRevisionIntake;
        btnEdit.Enabled = hasArticle;
        foreach (var action in new[] { _withdrawalButton, _concernButton, _concernResolutionButton, _publicationAmendmentButton })
            if (action != null && !hasArticle) action.Enabled = false;
        lblSpecialFilter.Visible = cboSpecialFilter.Visible = cboSpecialFilter.Items.Count > 1;
        UpdateFilterToggleState();
        UpdateWithdrawalAction();
        UpdateConcernResolutionAction();
        ApplySelectedArticleContext();
        ArrangeReceivedArticleLayout();
    }

    private void SetupContextMenu()
    {
        var ctxArticles = new QL_TapChi_WinForms.UI.Components.JournalContextMenu { Font = UITheme.FontBody };
        ctxArticles.Opening += (s, e) =>
        {
            if (!CanUseSelectedArticle() || dgvArticles.CurrentRow?.Tag is not BaiBao article)
            {
                e.Cancel = true;
                return;
            }

            bool isEn = LanguageService.CurrentLanguage == "en";
            e.Cancel = false;
            ctxArticles.Items.Clear();

            if (_currentSection == WorkspaceSection.Published || _isPublishedOnlyMode)
            {
                ctxArticles.Items.Add(new ToolStripMenuItem(
                    isEn ? "View Manuscript Details" : "Xem chi tiết bài báo",
                    null, (sender, args) => BtnDetail_Click(sender, args)));

                if (_publicationAmendmentButton != null && _publicationAmendmentButton.Visible && _publicationAmendmentButton.Enabled)
                {
                    ctxArticles.Items.Add(new ToolStripMenuItem(
                        _publicationAmendmentButton.Text,
                        null, (sender, args) => _publicationAmendmentButton.PerformClick()));
                }
            }
            else if (_currentSection == WorkspaceSection.Copyediting)
            {
                if (_productionButton != null && _productionButton.Visible)
                {
                    ctxArticles.Items.Add(new ToolStripMenuItem(
                        _productionButton.Text,
                        null, (sender, args) => _productionButton.PerformClick()) { Enabled = _productionButton.Enabled });
                }

                if (AuthService.IsActingAsEditor() && btnEdit.Visible)
                {
                    ctxArticles.Items.Add(new ToolStripMenuItem(
                        isEn ? "Edit Article Information" : "Sửa thông tin bài",
                        null, (sender, args) => BtnEdit_Click(sender, args)));
                }
            }
            else
            {
                if (article.HasRevisionSubmission)
                {
                    ctxArticles.Items.Add(new ToolStripMenuItem(
                        isEn ? "Revision dossier" : "Xử lý bản sửa",
                        null, (sender, args) => BtnDetail_Click(sender, args)));

                    if (_revisionProposalButton != null && _revisionProposalButton.Visible)
                    {
                        ctxArticles.Items.Add(new ToolStripMenuItem(
                            _revisionProposalButton.Text,
                            null, (sender, args) => _revisionProposalButton.PerformClick()) { Enabled = _revisionProposalButton.Enabled });
                    }

                    if (_rereviewPackageButton != null && _rereviewPackageButton.Visible)
                    {
                        ctxArticles.Items.Add(new ToolStripMenuItem(
                            _rereviewPackageButton.Text,
                            null, (sender, args) => _rereviewPackageButton.PerformClick()) { Enabled = _rereviewPackageButton.Enabled });
                    }

                    if (_rereviewAssignmentButton != null && _rereviewAssignmentButton.Visible)
                    {
                        ctxArticles.Items.Add(new ToolStripMenuItem(
                            _rereviewAssignmentButton.Text,
                            null, (sender, args) => _rereviewAssignmentButton.PerformClick()) { Enabled = _rereviewAssignmentButton.Enabled });
                    }
                }
                else
                {
                    ctxArticles.Items.Add(new ToolStripMenuItem(
                        isEn ? "View Manuscript Dossier" : "Xem hồ sơ bài",
                        null, (sender, args) => BtnDetail_Click(sender, args)));
                }

                if (AuthService.IsActingAsEditor() && btnEdit.Visible)
                {
                    ctxArticles.Items.Add(new ToolStripMenuItem(
                        isEn ? "Edit Article Information" : "Sửa thông tin bài",
                        null, (sender, args) => BtnEdit_Click(sender, args)));
                }
            }

            if (article.WorkflowState is { Cases.Count: > 0 })
                ctxArticles.Items.Add(new ToolStripMenuItem(isEn ? "Open pending work" : "Mở việc cần xử lý", null,
                    async (_, _) => await OpenSelectedListWorkAsync()));
            foreach (var action in new[] { _withdrawalButton, _concernButton, _concernResolutionButton })
                if (action?.Visible == true)
                    ctxArticles.Items.Add(new ToolStripMenuItem(action.Text, null, (_, _) => action.PerformClick()) { Enabled = action.Enabled });
            if (btnDelete.Visible && btnDelete.Enabled && AuthService.IsActingAsEIC())
                ctxArticles.Items.Add(new ToolStripMenuItem(isEn ? "Delete manuscript…" : "Xóa bản thảo…", null,
                    (sender,args) => { if(CanUseSelectedArticle() && ReferenceEquals(dgvArticles.CurrentRow?.Tag,article)) BtnDelete_Click(sender,args); }));
            ctxArticles.Items.Add(new ToolStripSeparator());
            ctxArticles.Items.Add(new ToolStripMenuItem(
                isEn ? "Download current list…" : "Tải danh sách đang xem…",
                null, (sender, args) => DataExportHelper.ExportToCsv(dgvArticles, "JST_DanhSachBaiBao", isEn ? "MANUSCRIPT LIST - JST EDITORIAL" : "DANH SÁCH BẢN THẢO BÀI BÁO - TÒA SOẠN JST")));
        };

        var previousMenu = dgvArticles.ContextMenuStrip;
        dgvArticles.ContextMenuStrip = ctxArticles;
        previousMenu?.Dispose();
        Disposed += (_, _) => ctxArticles.Dispose();
        dgvArticles.MouseDown += (_, e) =>
        {
            if (e.Button != MouseButtons.Right) return;
            int index = dgvArticles.HitTest(e.X, e.Y).RowIndex;
            dgvArticles.ClearSelection();
            dgvArticles.CurrentCell = index < 0 ? null : dgvArticles.Rows[index].Cells["TieuDe"];
            if (index >= 0) dgvArticles.Rows[index].Selected = true;
            UpdateSectionPresentation();
        };
    }
}
