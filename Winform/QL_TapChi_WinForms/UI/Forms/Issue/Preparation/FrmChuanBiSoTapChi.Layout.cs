using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Styles;

namespace QL_TapChi_WinForms.UI.Forms;

partial class FrmChuanBiSoTapChi
{
    private void ConfigureCustomLayout()
    {
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(980, 680);

        // Apply grid styles
        UITheme.ApplyModernGridStyle(dgvIssueArticles, enableContentSizing: false);
        dgvIssueArticles.RowTemplate.MinimumHeight = 30;
        dgvIssueArticles.RowTemplate.Height = 36;
        dgvIssueArticles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvIssueArticles.ColumnHeadersHeight = 38;
        foreach (DataGridViewColumn col in dgvIssueArticles.Columns)
        {
            col.SortMode = DataGridViewColumnSortMode.NotSortable;
        }

        UITheme.ApplyModernGridStyle(dgvCandidates, enableContentSizing: false);
        dgvCandidates.RowTemplate.MinimumHeight = 30;
        dgvCandidates.RowTemplate.Height = 36;
        dgvCandidates.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvCandidates.ColumnHeadersHeight = 38;

        UITheme.ApplyModernGridStyle(dgvFindings, enableContentSizing: false);
        dgvFindings.RowTemplate.MinimumHeight = 30;
        dgvFindings.RowTemplate.Height = 36;
        dgvFindings.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvHistory, enableContentSizing: false);
        dgvHistory.RowTemplate.MinimumHeight = 30;
        dgvHistory.RowTemplate.Height = 36;
        dgvHistory.ColumnHeadersHeight = 34;

        UITheme.ApplyModernGridStyle(dgvHistoryArticles, enableContentSizing: false);
        dgvHistoryArticles.RowTemplate.MinimumHeight = 30;
        dgvHistoryArticles.RowTemplate.Height = 36;
        dgvHistoryArticles.ColumnHeadersHeight = 34;

        foreach(var pair in new[]{(pnlIssueArticlesHeader,lblIssueArticlesTitle,flpIssueArtButtons),(pnlCandidatesHeader,lblCandidatesTitle,flpCandSearch)})
        {
            var (panel,label,flow)=pair;panel.Controls.Clear();panel.AutoSize=true;panel.AutoSizeMode=AutoSizeMode.GrowAndShrink;
            label.Dock=DockStyle.Top;flow.Dock=DockStyle.Top;flow.FlowDirection=FlowDirection.LeftToRight;flow.WrapContents=true;
            panel.Controls.Add(flow);panel.Controls.Add(label);
        }
        flpHeaderButtons.Dock=DockStyle.Top;flpHeaderButtons.FlowDirection=FlowDirection.LeftToRight;
        pnlFooter.AutoSize=true;pnlFooter.AutoSizeMode=AutoSizeMode.GrowAndShrink;
        flpFooterButtons.Dock=DockStyle.Top;flpFooterButtons.FlowDirection=FlowDirection.LeftToRight;
        lblFooterHint.Dock=DockStyle.Top;lblFooterHint.AutoSize=true;
        foreach(var grid in new[]{dgvIssueArticles,dgvCandidates,dgvHistoryArticles,dgvFindings})
        {
            grid.DefaultCellStyle.WrapMode=DataGridViewTriState.True;grid.AutoSizeRowsMode=DataGridViewAutoSizeRowsMode.AllCells;
            grid.ColumnHeadersHeightSizeMode=DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight=38;
            foreach(DataGridViewColumn col in grid.Columns)if(col.Visible)col.MinimumWidth=col.Name.Contains("Title")?180:col.Name.Contains("Doi")?160:90;
        }
        dgvIssueArticles.Height=130;
        colCandPdf.MinimumWidth=200;
        colCandPdf.Width=Math.Max(colCandPdf.Width,colCandPdf.MinimumWidth);
        // The Designer starts with a small temporary split; set bounds only after layout.
        pnlHistorySplit.SizeChanged += (_,_) => FitHistorySplit();
        tabControl.SelectedIndexChanged += (_,_) => FitHistorySplit();
        Shown += (_,_) => FitHistorySplit();
        pnlHistoryDetailCard.AutoScroll = true;
        dgvHistoryArticles.Dock=DockStyle.Top;dgvHistoryArticles.MinimumSize = new Size(0, 150);dgvHistoryArticles.Height=180;
        flpHistoryActions.Dock=DockStyle.Top;
        lblHistDetailTitle.MaximumSize=new Size(900,0);
        SizeChanged += (_, _) => HandleFormResize();
        HandleFormResize();
        ConfigureReadableIssueLayout();
    }

    private void HandleFormResize()
    {
        if (pnlHeader.Width > 280)
        {
            lblIssueTitle.MaximumSize = new Size(Math.Max(200, pnlHeader.ClientSize.Width - 60), 0);
            lblIssueMeta.MaximumSize = new Size(Math.Max(200, pnlHeader.ClientSize.Width - 60), 0);
        }
        if (pnlHistoryDetailCard.ClientSize.Width > 100)
        {
            lblHistNote.MaximumSize = new Size(Math.Max(200, pnlHistoryDetailCard.ClientSize.Width - 30), 0);
        }
        FitHistorySplit();
    }

    private bool _fittingHistorySplit;
    private void FitHistorySplit()
    {
        int available=pnlHistorySplit.ClientSize.Height-pnlHistorySplit.SplitterWidth;
        if(_fittingHistorySplit||available<80)return;
        _fittingHistorySplit=true;
        try
        {
            pnlHistorySplit.Panel1MinSize=0;pnlHistorySplit.Panel2MinSize=0;
            int top=Math.Min(160,Math.Max(80,available/3));
            pnlHistorySplit.SplitterDistance=Math.Min(available-40,top);
            pnlHistorySplit.Panel1MinSize=Math.Min(80,top);
            pnlHistorySplit.Panel2MinSize=Math.Min(140,available-top);
        }
        finally{_fittingHistorySplit=false;}
    }

    private void ApplyLocalizedTexts()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";

        Text = isEn ? "Journal Issue Composition & Pagination" : "Chuẩn bị số và phân trang";

        // Header
        btnClose.Text = isEn ? "Close" : "Đóng";
        btnReload.Text = isEn ? "Reload" : "Tải lại";
        _btnManageDoi.Text=isEn?"Manage DOI":"Quản lý DOI";
        _btnBatchDoi.Text=isEn?"Batch Assign DOIs":"Cấp DOI hàng loạt";
        _toolTip.SetToolTip(_btnBatchDoi, isEn
            ? "Automatically generate and assign DOIs to all articles lacking a DOI in this issue."
            : "Tự động tạo và gán mã định danh số (DOI) cho toàn bộ bài báo chưa có mã trong số tạp chí.");
        btnRetry.Text = isEn ? "Retry" : "Thử lại";

        // Tabs
        tabComposition.Text = isEn ? "Articles and Pagination" : "Xếp bài và Phân trang";
        tabVerification.Text = isEn ? "Issue Verification" : "Kiểm tra số tạp chí";
        tabHistory.Text = isEn ? "Version history" : "Lịch sử phiên bản";

        // Section 1: Issue Articles
        btnMoveUp.Text = isEn ? "▲ Up" : "▲ Lên";
        btnMoveDown.Text = isEn ? "▼ Down" : "▼ Xuống";
        btnRemoveFromIssue.Text = isEn ? "Remove" : "Gỡ khỏi số";
        btnOpenFileIssue.Text = isEn ? "Open PDF" : "Mở PDF";
        btnDownloadFileIssue.Text = isEn ? "Download PDF" : "Tải về";

        colIssueArtCode.HeaderText = isEn ? "Code" : "Mã bài";
        colIssueArtTitle.HeaderText = isEn ? "Article Title" : "Tiêu đề bài báo";
        colIssueStartPage.HeaderText = isEn ? "Start Page" : "Trang đầu";
        colIssueEndPage.HeaderText = isEn ? "End Page" : "Trang cuối";
        colIssuePageCount.HeaderText = isEn ? "Pages" : "Số trang";
        colIssueDoi.HeaderText = isEn ? "DOI Code" : "Mã DOI";
        colIssueDoiState.HeaderText = isEn ? "DOI Status" : "Trạng thái DOI";

        // Page editor
        lblEditPageTitle.Text = isEn ? "Update Pages:" : "Cập nhật trang:";
        lblStartPage.Text = isEn ? "Start:" : "Từ:";
        lblEndPage.Text = isEn ? "End:" : "Đến:";
        btnApplyPages.Text = isEn ? "Apply" : "Áp dụng";
        btnClearPages.Text = isEn ? "Clear" : "Xóa trang";
        btnAutoFillPages.Text = isEn ? "Automatic pagination…" : "Phân trang tự động…";

        // Section 2: Candidates
        lblCandidatesTitle.Text = isEn ? "Articles available for this issue" : "Bài sẵn sàng xếp số";
        chkFilterAvailable.Text = isEn ? "Selectable only" : "Chỉ hiện bài có thể chọn";
        btnAddToIssue.Text = isEn ? "+ Add to Issue" : "+ Thêm vào số";
        btnOpenFileCandidate.Text = isEn ? "Open PDF" : "Mở PDF";
        btnDownloadFileCandidate.Text = isEn ? "Download PDF" : "Tải về";

        colCandArtCode.HeaderText = isEn ? "Code" : "Mã bài";
        colCandTitle.HeaderText = isEn ? "Article Title" : "Tiêu đề bài báo";
        colCandPdf.HeaderText = isEn ? "Proof (PDF)" : "Bản in thử (PDF)";
        colCandDoi.HeaderText = isEn ? "DOI Code" : "Mã DOI";
        colCandDoiState.HeaderText = isEn ? "DOI Status" : "Trạng thái DOI";
        colCandStatus.HeaderText = isEn ? "Status" : "Tình trạng";

        // Section 3: Verification & Note
        chkProofsChecked.Text = isEn
            ? "Verified PDF galleys and author responses for all articles in this issue"
            : "Đã đối chiếu PDF và phản hồi tác giả cho các bài trong số";
        lblNoteTitle.Text = isEn ? "Editorial note" : "Ghi chú biên tập";

        // Tab 2: Findings
        lblFindingsHeader.Text = isEn
            ? "Issue Verification Findings and Procedural Notes:"
            : "Kết quả kiểm tra số tạp chí";
        colFindingCode.HeaderText = isEn ? "Category" : "Phân loại";
        colFindingArticle.HeaderText = isEn ? "Related Article" : "Bài liên quan";
        colFindingMessage.HeaderText = isEn ? "Finding Description" : "Nội dung cần kiểm tra";

        // Tab 3: History
        colHistVersion.HeaderText = isEn ? "Version" : "Phiên bản";
        colHistEditor.HeaderText = isEn ? "Editor" : "Biên tập viên";
        colHistAt.HeaderText = isEn ? "Saved At" : "Thời điểm lưu";
        colHistArticlesCount.HeaderText = isEn ? "Articles" : "Số bài";
        colHistProofsChecked.HeaderText = isEn ? "Verified" : "Đối chiếu";
        colHistNote.HeaderText = isEn ? "Internal Note" : "Ghi chú nội bộ";

        lblHistDetailTitle.Text = isEn
            ? "Composition of Selected History Version:"
            : "Chi tiết thành phần phiên bản được chọn:";
        colHistArtCode.HeaderText = isEn ? "Code" : "Mã bài";
        colHistArtTitle.HeaderText = isEn ? "Title" : "Tiêu đề";
        colHistArtPages.HeaderText = isEn ? "Pages" : "Khoảng trang";
        colHistArtDoi.HeaderText = isEn ? "DOI Code" : "Mã DOI";
        btnOpenFileHistory.Text = isEn ? "Open Selected PDF" : "Mở PDF bài được chọn";
        btnDownloadHistoryFile.Text = isEn ? "Download Selected PDF" : "Tải PDF bài được chọn";

        // Footer
        btnCloseFooter.Text = isEn ? "Close" : "Đóng";
        btnSave.Text = isEn ? "Save Issue Draft" : "Lưu số tạp chí";

        UpdateCounters();

        if (_snapshot != null)
        {
            UpdateStageBadge();
            UpdateControlPermissions();
            var start=txtStartPage.Text; var end=txtEndPage.Text;
            RenderIssueArticlesGrid();
            _rendering=true; txtStartPage.Text=start;txtEndPage.Text=end;_rendering=false;
            RenderCandidatesGrid();
            RenderFindingsGrid();
            RenderHistoryGrid();
            RenderHistoryDetails();
        }
    }

    private void UpdateCounters()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        lblNoteCounter.Text = $"{txtInternalNote.TextLength} / 2000 {(isEn ? "chars" : "ký tự")}";
    }

    private string TranslateStage(string? stage)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return stage switch
        {
            "Draft" => isEn ? "Draft" : "Nháp",
            "NeedsAttention" => isEn ? "Needs Attention" : "Cần kiểm tra",
            "ContentsReady" => isEn ? "Contents Ready" : "Đã kiểm tra đầy đủ",
            "ReadOnly" => isEn ? "Read Only" : "Chỉ xem",
            _ => stage ?? "—"
        };
    }

    private string TranslateDoiState(string? state)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return state switch
        {
            "Verified" => isEn ? "Assigned" : "Đã gán",
            "Pending" => isEn ? "Assigned" : "Đã gán",
            "Failed" => isEn ? "Assigned; registry not confirmed" : "Đã nhập DOI, chưa xác nhận đăng ký",
            "Superseded" => isEn ? "Superseded" : "Đã thay thế",
            "Unassigned" => isEn ? "Unassigned" : "Chưa cấp DOI",
            _ => state ?? "—"
        };
    }

    private string TranslateFindingCode(string? code)
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        return code switch
        {
            "Empty" => isEn ? "No Articles" : "Thiếu bài",
            "Proof" => isEn ? "Galley Proof" : "Chế bản",
            "MissingPages" => isEn ? "Missing Pages" : "Thiếu trang",
            "Doi" => isEn ? "Missing or invalid DOI" : "DOI thiếu hoặc sai định dạng",
            "DuplicateDoi" => isEn ? "Duplicate DOI" : "Trùng DOI",
            "PageOverlap" => isEn ? "Page Overlap" : "Các bài trùng số trang",
            "PageGap" => isEn ? "Page Gap" : "Thiếu số trang giữa các bài",
            _ => code ?? "—"
        };
    }

    private void UpdateStageBadge()
    {
        if (_snapshot == null) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        string targetStageText;
        if (_dirty)
        {
            targetStageText = isEn ? "UNSAVED DRAFT" : "NHÁP CHƯA LƯU";
        }
        else
        {
            string stageText = TranslateStage(_snapshot.Stage);
            targetStageText = isEn ? $"STAGE: {stageText.ToUpperInvariant()}" : $"XẾP SỐ: {stageText.ToUpperInvariant()}";
        }

        if (lblStageBadge.Text != targetStageText)
        {
            lblStageBadge.Text = targetStageText;
        }
        if (lblStageBadge.BackColor != System.Drawing.Color.Transparent)
            lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        if (lblStageBadge.ForeColor != QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary)
            lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;

        string targetStatusText = isEn
            ? $"Issue Status: {LanguageService.TranslateStatus(_snapshot.Status)}"
            : $"Trạng thái số: {(_snapshot.Status == "Draft" ? "Đang biên tập" : LanguageService.TranslateStatus(_snapshot.Status))}";
        if (lblStatusBadge.Text != targetStatusText)
        {
            lblStatusBadge.Text = targetStatusText;
        }

        bool isEic = _snapshot.WorkRole == "EIC";
        string targetRoleText = isEic
            ? (isEn ? "Role: Editor-in-Chief" : "Vai trò: Tổng biên tập")
            : (isEn ? "Role: Managing Editor" : "Vai trò: Biên tập viên");
        if (lblRoleBadge.Text != targetRoleText)
        {
            lblRoleBadge.Text = targetRoleText;
        }

        string targetIssueTitle = isEn
            ? $"Journal Issue: {_snapshot.Title}"
            : $"Số tạp chí: {_snapshot.Title}";
        if (lblIssueTitle.Text != targetIssueTitle)
        {
            lblIssueTitle.Text = targetIssueTitle;
        }

        string plannedStr = _snapshot.PlannedDate.HasValue
            ? (isEn ? $" · Planned: {_snapshot.PlannedDate:dd/MM/yyyy}" : $" · Ngày dự kiến: {_snapshot.PlannedDate:dd/MM/yyyy}")
            : "";
        string targetIssueMeta = isEn
            ? $"Volume {_snapshot.Volume}, Issue {_snapshot.Number} (Year {_snapshot.Year}){plannedStr}"
            : $"Tập {_snapshot.Volume}, Số {_snapshot.Number} (Năm {_snapshot.Year}){plannedStr}";
        if (lblIssueMeta.Text != targetIssueMeta)
        {
            lblIssueMeta.Text = targetIssueMeta;
        }

        // Status indicator in Tab 2
        string targetContentsStatusText;
        if (_dirty)
        {
            targetContentsStatusText = isEn
                ? "Unsaved draft: findings below describe the last saved dossier."
                : "Nháp chưa lưu: kết quả bên dưới thuộc hồ sơ đã lưu trước đó.";
        }
        else if (_snapshot.ContentsComplete)
        {
            targetContentsStatusText = isEn
                ? "Issue preparation is complete and ready for release submission."
                : "Hồ sơ xếp số đủ điều kiện trình duyệt phát hành.";
        }
        else
        {
            targetContentsStatusText = isEn
                ? "Issue preparation incomplete (Resolve findings below before submission)"
                : "Chưa thể trình duyệt. Kiểm tra các mục bên dưới.";
        }

        if (pnlContentsStatus.BackColor != System.Drawing.Color.White)
            pnlContentsStatus.BackColor = System.Drawing.Color.White;
        if (lblContentsCompleteStatus.ForeColor != QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary)
            lblContentsCompleteStatus.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        if (lblContentsCompleteStatus.Text != targetContentsStatusText)
            lblContentsCompleteStatus.Text = targetContentsStatusText;
    }

    private void UpdateControlPermissions()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        var perms = IssuePreparationService.GetPermissions(_snapshot);

        bool recovering=_recovery!=IssuePreparationRecovery.None;
        pnlRecoveryBanner.Visible=recovering;
        lblRecoveryMessage.Text=_recovery==IssuePreparationRecovery.RetryPending
            ? (isEn?"Result unconfirmed. Retry the exact request.":"Chưa xác nhận kết quả. Bấm Thử lại để kiểm tra yêu cầu vừa gửi.")
            : (isEn?"Data changed. Close and reopen the dossier to continue.":"Dữ liệu đã thay đổi. Đóng và mở lại hồ sơ để tiếp tục.");
        btnRetry.Visible=_recovery==IssuePreparationRecovery.RetryPending;
        btnRetry.Enabled=btnRetry.Visible&&!_busy;
        txtStartPage.ReadOnly=txtEndPage.ReadOnly=!Editing;
        // Normal permissions
        btnReload.Enabled = !_busy;

        bool canSave = Editing;
        bool editMode = perms.CanSave;
        pnlPageEditor.Visible = editMode;
        pnlCandidatesCard.Visible = editMode;
        pnlNoteFooter.Visible = editMode;
        foreach (var button in new[] {btnRemoveFromIssue,btnMoveUp,btnMoveDown}) button.Visible = editMode;
        btnSave.Visible = editMode && tabControl.SelectedTab != tabHistory;
        btnSave.Enabled = canSave;
        chkProofsChecked.Enabled = canSave;
        txtInternalNote.ReadOnly = !canSave;

        // Issue articles grid actions
        bool hasIssueSelection = dgvIssueArticles.SelectedRows.Count > 0;
        _btnManageDoi.Visible=editMode && AuthService.CurrentWorkRole==JournalWorkRole.Editor;
        _btnManageDoi.Enabled=canSave&&hasIssueSelection;
        _btnBatchDoi.Visible=editMode && AuthService.CurrentWorkRole==JournalWorkRole.Editor;
        _btnBatchDoi.Enabled=canSave&&_draftRows.Count>0;
        int selIssueIdx = hasIssueSelection ? dgvIssueArticles.SelectedRows[0].Index : -1;
        btnRemoveFromIssue.Enabled = canSave && hasIssueSelection;
        btnMoveUp.Enabled = canSave && selIssueIdx > 0;
        btnMoveDown.Enabled = canSave && selIssueIdx >= 0 && selIssueIdx < dgvIssueArticles.Rows.Count - 1;
        btnApplyPages.Enabled = canSave && hasIssueSelection;
        btnClearPages.Enabled = canSave && hasIssueSelection;
        btnAutoFillPages.Visible = editMode && AuthService.CurrentWorkRole == JournalWorkRole.Editor && tabControl.SelectedTab != tabHistory;
        btnAutoFillPages.Enabled = canSave && _draftRows.Count > 0;

        // Candidates actions
        bool canAdd = canSave && CanAddSelectedCandidate();
        btnAddToIssue.Enabled = canAdd;

        // File download / open buttons
        btnOpenFileIssue.Enabled = !_busy && !recovering && perms.CanDownloadFile && HasSelectedIssueFileKey();
        btnDownloadFileIssue.Enabled = !_busy && !recovering && perms.CanDownloadFile && HasSelectedIssueFileKey();

        btnOpenFileCandidate.Enabled = !_busy && !recovering && perms.CanDownloadFile && HasSelectedCandFileKey();
        btnDownloadFileCandidate.Enabled = !_busy && !recovering && perms.CanDownloadFile && HasSelectedCandFileKey();

        btnOpenFileHistory.Enabled = !_busy && _recovery==IssuePreparationRecovery.None && perms.CanDownloadFile && HasSelectedHistoryFileKey();
        btnDownloadHistoryFile.Enabled = !_busy && _recovery==IssuePreparationRecovery.None && perms.CanDownloadFile && HasSelectedHistoryFileKey();

        // Footer hint
        if (_snapshot == null)
        {
            lblFooterHint.Text = isEn ? "No issue loaded." : "Chưa tải được số báo.";
        }
        else if (!string.IsNullOrWhiteSpace(perms.BlockReason))
        {
            lblFooterHint.Text = perms.BlockReason;
            pnlNoticeBanner.Visible = true;
            lblNoticeMessage.Text = perms.BlockReason;
        }
        else if (canSave)
        {
            int pagedCount = _draftRows.Count(r => r.StartPage.HasValue && r.EndPage.HasValue);
            lblFooterHint.Text = isEn
                ? $"Editing issue composition ({_draftRows.Count} articles, {pagedCount} paged). Click 'Save Issue Draft' when ready."
                : $"Đang xếp số ({_draftRows.Count} bài, {pagedCount} bài đã phân trang). Nhấn 'Lưu số tạp chí' để lưu nháp.";
            pnlNoticeBanner.Visible = false;
        }
        else
        {
            lblFooterHint.Text = isEn ? "" : "";
            pnlNoticeBanner.Visible = false;
        }
        ArrangeReadableIssueLayout();
    }

    private void RenderIssueArticlesGrid()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        int currentArtId = GetSelectedIssueArticleId();

        dgvIssueArticles.Rows.Clear();
        int pagedCount = 0;

        for (int i = 0; i < _draftRows.Count; i++)
        {
            var r = _draftRows[i];
            var cand = _snapshot?.Candidates?.FirstOrDefault(c => c.ArticleId == r.ArticleId);

            string code = cand?.ArticleCode ?? $"JST-{r.ArticleId:D4}";
            string title = cand?.Title ?? "—";
            string missingPage = isEn ? "Not set" : "Chưa nhập";
            string startStr = r.StartPage?.ToString() ?? missingPage;
            string endStr = r.EndPage?.ToString() ?? missingPage;
            string pagesCountStr = "—";

            if (r.StartPage.HasValue && r.EndPage.HasValue)
            {
                pagedCount++;
                pagesCountStr = (r.EndPage.Value - r.StartPage.Value + 1).ToString();
            }

            string doiStr = !string.IsNullOrWhiteSpace(cand?.Doi) ? cand.Doi : (isEn ? "(None)" : "(Chưa có)");
            string doiStateStr = TranslateDoiState(cand?.DoiState);
            string fileKey = cand?.FileKey ?? "";

            int rowIdx = dgvIssueArticles.Rows.Add(
                r.ArticleId,
                code,
                title,
                startStr,
                endStr,
                pagesCountStr,
                doiStr,
                doiStateStr,
                fileKey
            );

            // Highlight problematic articles
            if (cand != null && !cand.CanSelect)
            {
                var cell=dgvIssueArticles.Rows[rowIdx].Cells["colIssueArtTitle"];
                cell.Style.BackColor=Color.White;
                cell.Style.ForeColor=UITheme.TextPrimary;
                cell.ErrorText=cand.UnavailableReason ?? (isEn?"Article requires verification before scheduling.":"Cần kiểm tra bài trước khi xếp số.");
                cell.ToolTipText=title+Environment.NewLine+cell.ErrorText;
            }
            else if (r.StartPage == null || r.EndPage == null)
            {
                foreach(string column in new[]{"colIssueStartPage","colIssueEndPage"})
                {
                    var cell=dgvIssueArticles.Rows[rowIdx].Cells[column];
                    cell.Style.BackColor=Color.White;
                cell.Style.ForeColor=UITheme.TextPrimary;
                    cell.ErrorText=isEn?"Pagination is incomplete.":"Chưa phân trang đầy đủ.";
                }
            }
        }

        int minArticles = SoTapChiService.GetMinimumArticles();
        lblIssueArticlesTitle.Text = isEn
            ? (_draftRows.Count < minArticles
                ? $"Articles in Issue ({_draftRows.Count}/{minArticles} minimum, {pagedCount} paged):"
                : $"Articles in Issue ({_draftRows.Count} articles, {pagedCount} paged):")
            : (_draftRows.Count < minArticles
                ? $"Bài báo trong số ({_draftRows.Count}/{minArticles} bài tối thiểu, {pagedCount} đã phân trang):"
                : $"Bài báo trong số ({_draftRows.Count} bài, {pagedCount} đã phân trang):");

        // Restore selection
        if (currentArtId > 0)
        {
            for (int i = 0; i < dgvIssueArticles.Rows.Count; i++)
            {
                if ((int)dgvIssueArticles.Rows[i].Cells["colIssueArtId"].Value == currentArtId)
                {
                    dgvIssueArticles.ClearSelection();
                    dgvIssueArticles.Rows[i].Selected = true;
                    break;
                }
            }
        }
        else if (dgvIssueArticles.Rows.Count > 0)
        {
            dgvIssueArticles.ClearSelection();
            dgvIssueArticles.Rows[0].Selected = true;
        }

        UpdateSelectedIssueInputs();
        UpdateStageBadge();
    }

    private void RenderCandidatesGrid()
    {
        bool isEn = LanguageService.CurrentLanguage == "en";
        string query = txtSearchCandidate.Text?.Trim() ?? string.Empty;
        bool onlySelectable = chkFilterAvailable.Checked;
        int currentCandId = GetSelectedCandidateArticleId();

        dgvCandidates.Rows.Clear();
        if (_snapshot?.Candidates == null) return;

        var selectedArtIds = _draftRows.Select(r => r.ArticleId).ToHashSet();

        foreach (var c in _snapshot.Candidates)
        {
            bool inIssue = selectedArtIds.Contains(c.ArticleId);
            // The lower table owns articles already selected for this issue.
            if (inIssue || onlySelectable && !c.CanSelect) continue;
            // Articles placed in another issue cannot be chosen here; listing them only buries the usable ones.
            if (c.IssueId.HasValue && c.IssueId.Value != _snapshot.IssueId) continue;

            if (!string.IsNullOrEmpty(query))
            {
                bool match = c.ArticleCode.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0
                    || (!string.IsNullOrEmpty(c.Title) && c.Title.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0);
                if (!match) continue;
            }

            string pdfStr = !string.IsNullOrWhiteSpace(c.PdfName)
                ? (c.ProofNumber.HasValue ? $"v{c.ProofNumber.Value}\r\n{c.PdfName}" : c.PdfName)
                : (isEn ? "No PDF" : "Chưa có PDF");

            string doiStr = !string.IsNullOrWhiteSpace(c.Doi) ? c.Doi : (isEn ? "(None)" : "(Chưa có)");
            string doiStateStr = TranslateDoiState(c.DoiState);

            string statusStr;
            if (inIssue)
            {
                statusStr = isEn ? "Already in issue" : "Đã ở trong số";
            }
            else if (c.CanSelect)
            {
                statusStr = isEn ? "Selectable" : "Có thể xếp số";
            }
            else
            {
                statusStr = c.UnavailableReason ?? (isEn ? "Unavailable" : "Không thể chọn");
            }

            int rowIdx = dgvCandidates.Rows.Add(
                c.ArticleId,
                c.ArticleCode,
                c.Title,
                pdfStr,
                doiStr,
                doiStateStr,
                statusStr,
                c.FileKey ?? ""
            );

            if (inIssue)
            {
                dgvCandidates.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.FromArgb(148, 163, 184);
            }
            else if (!c.CanSelect)
            {
                dgvCandidates.Rows[rowIdx].DefaultCellStyle.ForeColor = Color.FromArgb(185, 28, 28);
            }
        }

        // Restore selection
        if (currentCandId > 0)
        {
            for (int i = 0; i < dgvCandidates.Rows.Count; i++)
            {
                if ((int)dgvCandidates.Rows[i].Cells["colCandArtId"].Value == currentCandId)
                {
                    dgvCandidates.ClearSelection();
                    dgvCandidates.Rows[i].Selected = true;
                    break;
                }
            }
        }
        else if (dgvCandidates.Rows.Count > 0)
        {
            dgvCandidates.ClearSelection();
            dgvCandidates.Rows[0].Selected = true;
        }
    }

    private void RenderFindingsGrid()
    {
        dgvFindings.Rows.Clear();
        if (_snapshot?.Findings == null) return;

        foreach (var f in _snapshot.Findings)
        {
            string cat = TranslateFindingCode(f.Code);
            string artStr = f.ArticleId.HasValue
                ? (_snapshot.Candidates?.FirstOrDefault(c => c.ArticleId == f.ArticleId.Value)?.ArticleCode ?? $"JST-{f.ArticleId.Value:D4}")
                : "Toàn số báo";

            int idx = dgvFindings.Rows.Add(cat, artStr, f.Message);

            if (f.Code is "Proof" or "PageOverlap" or "DuplicateDoi")
            {
                dgvFindings.Rows[idx].DefaultCellStyle.BackColor = Color.FromArgb(254, 242, 242);
            }
        }
    }

    private void RenderHistoryGrid()
    {
        Guid? previous=dgvHistory.SelectedRows.Count>0?(Guid)dgvHistory.SelectedRows[0].Cells["colHistId"].Value:null;
        dgvHistory.Rows.Clear();
        if (_snapshot?.History == null || _snapshot.History.Count == 0)
        {
            RenderHistoryDetails();
            return;
        }

        bool isEn = LanguageService.CurrentLanguage == "en";
        foreach (var v in _snapshot.History.OrderByDescending(h => h.Number))
        {
            var atVn = v.AtUtc.UtcToVietnamTime();
            dgvHistory.Rows.Add(
                v.Id,
                $"v{v.Number}",
                !string.IsNullOrWhiteSpace(v.EditorName) ? v.EditorName : $"Editor #{v.EditorId}",
                $"{atVn:dd/MM/yyyy HH:mm}",
                $"{v.Articles.Count} {(isEn?"articles":"bài")}",
                v.ProofsChecked ? (isEn ? "Yes" : "Đạt") : "—",
                v.Note
            );
        }

        if (dgvHistory.Rows.Count > 0)
        {
            dgvHistory.ClearSelection();
            var row=dgvHistory.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>(Guid)r.Cells["colHistId"].Value==previous)??dgvHistory.Rows[0];
            dgvHistory.CurrentCell=row.Cells["colHistVersion"];row.Selected=true;
        }

        RenderHistoryDetails();
    }

    private void RenderHistoryDetails()
    {
        string? previousKey=dgvHistoryArticles.SelectedRows.Count>0?dgvHistoryArticles.SelectedRows[0].Cells["colHistArtFileKey"].Value?.ToString():null;
        dgvHistoryArticles.Rows.Clear();
        bool isEn = LanguageService.CurrentLanguage == "en";

        if (_snapshot?.History == null || dgvHistory.SelectedRows.Count == 0)
        {
            lblHistNote.Text = isEn ? "Note: (No version selected)" : "Ghi chú: (Chưa chọn phiên bản)";
            btnDownloadHistoryFile.Enabled = false;
            btnOpenFileHistory.Enabled = false;
            return;
        }

        var selId = (Guid)dgvHistory.SelectedRows[0].Cells["colHistId"].Value;
        var version = _snapshot.History.FirstOrDefault(v => v.Id == selId);
        if (version == null) return;

        lblHistNote.Text = isEn
            ? $"{version.IssueTitle} · {version.Volume}/{version.IssueNumber}/{version.Year} · {version.PlannedDate:dd/MM/yyyy}\nEditor Note: {version.Note}"
            : $"{version.IssueTitle} · {version.Volume}/{version.IssueNumber}/{version.Year} · {version.PlannedDate:dd/MM/yyyy}\nGhi chú nội bộ Biên tập viên: {version.Note}";

        foreach (var a in version.Articles)
        {
            string pageStr = a.StartPage.HasValue && a.EndPage.HasValue
                ? $"{a.StartPage} – {a.EndPage}"
                : (isEn ? "Not paged" : "Chưa phân trang");

            dgvHistoryArticles.Rows.Add(
                a.ArticleCode,
                a.Title,
                pageStr,
                !string.IsNullOrWhiteSpace(a.Doi) ? a.Doi : (isEn ? "(None)" : "(Chưa có)"),
                a.FileKey ?? ""
            );
        }

        if (dgvHistoryArticles.Rows.Count > 0)
        {
            dgvHistoryArticles.ClearSelection();
            var row=dgvHistoryArticles.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.Cells["colHistArtFileKey"].Value?.ToString()==previousKey)??dgvHistoryArticles.Rows[0];
            dgvHistoryArticles.CurrentCell=row.Cells["colHistArtCode"];row.Selected=true;
        }

        var perms = IssuePreparationService.GetPermissions(_snapshot);
        btnDownloadHistoryFile.Enabled = !_busy && _recovery==IssuePreparationRecovery.None && perms.CanDownloadFile && HasSelectedHistoryFileKey();
        btnOpenFileHistory.Enabled = !_busy && _recovery==IssuePreparationRecovery.None && perms.CanDownloadFile && HasSelectedHistoryFileKey();
    }

    #region Grid Selection Helpers

    private int GetSelectedIssueArticleId()
    {
        if (dgvIssueArticles.SelectedRows.Count > 0)
        {
            return (int)dgvIssueArticles.SelectedRows[0].Cells["colIssueArtId"].Value;
        }
        return 0;
    }

    private int GetSelectedCandidateArticleId()
    {
        if (dgvCandidates.SelectedRows.Count > 0)
        {
            return (int)dgvCandidates.SelectedRows[0].Cells["colCandArtId"].Value;
        }
        return 0;
    }

    private bool CanAddSelectedCandidate()
    {
        int candId = GetSelectedCandidateArticleId();
        if (candId <= 0) return false;
        if (_draftRows.Any(r => r.ArticleId == candId)) return false;
        var cand = _snapshot?.Candidates?.FirstOrDefault(c => c.ArticleId == candId);
        return cand?.CanSelect == true;
    }

    private bool HasSelectedIssueFileKey()
    {
        if (dgvIssueArticles.SelectedRows.Count > 0)
        {
            string? key = dgvIssueArticles.SelectedRows[0].Cells["colIssueFileKey"].Value?.ToString();
            return !string.IsNullOrWhiteSpace(key);
        }
        return false;
    }

    private bool HasSelectedCandFileKey()
    {
        if (dgvCandidates.SelectedRows.Count > 0)
        {
            string? key = dgvCandidates.SelectedRows[0].Cells["colCandFileKey"].Value?.ToString();
            return !string.IsNullOrWhiteSpace(key);
        }
        return false;
    }

    private bool HasSelectedHistoryFileKey()
    {
        if (dgvHistoryArticles.SelectedRows.Count > 0)
        {
            string? key = dgvHistoryArticles.SelectedRows[0].Cells["colHistArtFileKey"].Value?.ToString();
            return !string.IsNullOrWhiteSpace(key);
        }
        return false;
    }

    #endregion
}

