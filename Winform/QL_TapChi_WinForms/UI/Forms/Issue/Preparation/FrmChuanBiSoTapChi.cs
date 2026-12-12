using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Workflow;

namespace QL_TapChi_WinForms.UI.Forms;

public partial class FrmChuanBiSoTapChi : Form, IIssuePreparationView
{
    private void SetInputError(Control field,string message)
    {
        SetError(null);
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        if(!QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Show(this,field,message))SetError(message);
    }

    private IssuePreparationSnapshot? _snapshot;
    private IssuePreparationRecovery _recovery = IssuePreparationRecovery.None;
    private bool _busy;
    private bool _doiOperationRunning;
    // What the editor had confirmed before a batch DOI run; restored after the reload that follows it.
    private (int IssueId, bool ProofsChecked, string Note, string Rows)? _keepAfterDoi;
    private string DraftRowsKey() => string.Join(";", _draftRows.Select(r => $"{r.ArticleId}:{r.StartPage}-{r.EndPage}"));
    private bool _rendering;
    private bool _dirty;
    internal bool HasSavedDoi { get; private set; }
    private bool Editing => !_busy && _recovery == IssuePreparationRecovery.None && tabControl.SelectedTab != tabHistory && IssuePreparationService.GetPermissions(_snapshot).CanSave;
    private string? _selectedFileKey;
    private readonly List<IssuePreparationRow> _draftRows = new();
    private Action? _languageChangedHandler;
    private Form? _activeConfirmDialog;
    private readonly ToolTip _toolTip = new();
    private readonly Button _btnManageDoi=new QL_TapChi_WinForms.UI.Components.ActionButton(){Name="btnManageDoi",AutoSize=true,Height=36,Padding=new Padding(12,4,12,4),Margin=new Padding(6,0,0,0),BackColor=Color.White,FlatStyle=FlatStyle.Flat};
    private readonly Button _btnBatchDoi=new QL_TapChi_WinForms.UI.Components.ActionButton(){Name="btnBatchDoi",AutoSize=true,Height=36,Padding=new Padding(12,4,12,4),Margin=new Padding(6,0,0,0),BackColor=Color.White,FlatStyle=FlatStyle.Flat};

    #region IIssuePreparationView Events & Properties

    public event EventHandler? ReloadRequested;
    public event EventHandler? SaveRequested;
    public event EventHandler? RetryRequested;
    public event EventHandler? OpenFileRequested;
    public event EventHandler? DownloadFileRequested;

    public IssuePreparationDraft Draft
    {
        get
        {
            return new IssuePreparationDraft(_draftRows.ToArray(), chkProofsChecked.Checked, txtInternalNote.Text.Trim());
        }
    }

    public string? SelectedFileKey => _selectedFileKey;

    #endregion

    public FrmChuanBiSoTapChi()
    {
        InitializeComponent(); if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
        QL_TapChi_WinForms.UI.Components.WorkflowMessages.Attach(this);
        ConfigureCustomLayout();
        flpIssueArtButtons.Controls.Add(_btnManageDoi);
        flpIssueArtButtons.Controls.Add(_btnBatchDoi);
        _btnManageDoi.Click+=OnManageDoi;
        _btnBatchDoi.Click+=OnBatchDoiClicked;
        WireEvents();
        SetupLanguageSubscription();
        ApplyLocalizedTexts();
        ConfigureSmoothScrolling();
    }

    private void WireEvents()
    {
        Resize += (s, e) => HandleFormResize();

        // Header and banner buttons
        btnReload.Click += (s, e) => ReloadRequested?.Invoke(this, EventArgs.Empty);
        btnClose.Click += (s, e) => Close();
        btnCloseFooter.Click += (s, e) => Close();
        btnRetry.Click += (s, e) => RetryRequested?.Invoke(this, EventArgs.Empty);

        // Search & filter
        txtSearchCandidate.TextChanged += (s, e) => RenderCandidatesGrid();
        chkFilterAvailable.CheckedChanged += (s, e) => RenderCandidatesGrid();

        // Selection in grids
        dgvIssueArticles.SelectionChanged += OnIssueArticlesSelectionChanged;
        dgvCandidates.SelectionChanged += OnCandidatesSelectionChanged;
        dgvHistory.SelectionChanged += (s, e) =>
        {
            RenderHistoryDetails();
            UpdateControlPermissions();
        };
        dgvHistoryArticles.SelectionChanged += OnHistoryArticlesSelectionChanged;

        // Article composition actions
        btnAddToIssue.Click += OnAddToIssueClicked;
        btnRemoveFromIssue.Click += OnRemoveFromIssueClicked;
        btnMoveUp.Click += OnMoveUpClicked;
        btnMoveDown.Click += OnMoveDownClicked;

        // Page editor
        btnApplyPages.Click += OnApplyPagesClicked;
        btnClearPages.Click += OnClearPagesClicked;
        btnAutoFillPages.Click += OnAutoFillPagesClicked;

        // Note counter
        txtInternalNote.TextChanged += (s, e) => { if (!_rendering) _dirty = true; UpdateCounters(); UpdateStageBadge(); UpdateControlPermissions(); };
        chkProofsChecked.CheckedChanged += (s,e) => UpdateControlPermissions();
        txtStartPage.TextChanged += (s,e) => { if (!_rendering) UpdateControlPermissions(); };
        txtEndPage.TextChanged += (s,e) => { if (!_rendering) UpdateControlPermissions(); };
        tabControl.SelectedIndexChanged += (s,e) => { _selectedFileKey=null; UpdateControlPermissions(); };

        // Save action
        btnSave.Click += OnSaveClicked;

        // File download & open
        btnOpenFileIssue.Click += OnOpenFileClicked;
        btnDownloadFileIssue.Click += OnDownloadFileClicked;
        btnOpenFileCandidate.Click += OnOpenFileClicked;
        btnDownloadFileCandidate.Click += OnDownloadFileClicked;
        btnOpenFileHistory.Click += OnOpenFileClicked;
        btnDownloadHistoryFile.Click += OnDownloadFileClicked;
    }

    private void SetupLanguageSubscription()
    {
        _languageChangedHandler = () =>
        {
            if (IsDisposed) return;
            if (InvokeRequired)
            {
                try { BeginInvoke(new Action(ApplyLocalizedTexts)); }
                catch (InvalidOperationException) { }
            }
            else
            {
                ApplyLocalizedTexts();
            }
        };

        LanguageService.OnLanguageChanged += _languageChangedHandler;

        Disposed += (s, e) =>
        {
            if (_languageChangedHandler != null)
            {
                LanguageService.OnLanguageChanged -= _languageChangedHandler;
        _toolTip.Dispose();
                _languageChangedHandler = null;
            }
        };
    }

    #region Action Handlers

    public void SelectArticleInIssue(int articleId)
    {
        var row=dgvIssueArticles.Rows.Cast<DataGridViewRow>().FirstOrDefault(r=>r.Cells["colIssueArtId"].Value is int id&&id==articleId);
        if(row==null){SetError(LanguageService.CurrentLanguage=="en"?"The selected article is no longer in this issue. Review the current composition.":"Bài đã chọn không còn thuộc số này. Kiểm tra lại danh sách bài trong số.");return;}
        dgvIssueArticles.ClearSelection();dgvIssueArticles.CurrentCell=row.Cells["colIssueArtCode"];row.Selected=true;
    }

    internal Func<Task<bool>>? WorkspaceSave { get; set; }
    internal Func<IssuePreparationSnapshot, int, Task<bool>>? WorkspaceDoiOpener { get; set; }
    private async void OnManageDoi(object? sender, EventArgs e)
    {
        if (_doiOperationRunning || _busy || !Editing || _snapshot == null) return;
        _doiOperationRunning = true;
        try
        {
            var pin = new NguoiDungService.SelfProfilePin();
            var pinnedRole = AuthService.CurrentWorkRole;
            var pinnedUser = AuthService.CurrentUser;
            long pinnedSession = JournalApiClient.CurrentSessionGeneration;
            int id = GetSelectedIssueArticleId(); if (id <= 0) return;
            int issueId = _snapshot.IssueId;
            bool isEn = LanguageService.CurrentLanguage == "en";

            bool IsPinnedValid() =>
                !IsDisposed && !Disposing && pin.IsCurrent
                && AuthService.CurrentWorkRole == pinnedRole
                && ReferenceEquals(AuthService.CurrentUser, pinnedUser)
                && JournalApiClient.CurrentSessionGeneration == pinnedSession;

            if (_dirty || HasUnappliedPages())
            {
                string saveTitle = isEn ? "Save Before Managing DOI" : "Lưu số tạp chí trước khi quản lý DOI";
                string saveMsg = isEn
                    ? "The issue has unsaved changes (article composition or page numbers). The system will save the current article list, page numbers, and internal notes before managing the DOI.\n\nDo you want to save and proceed?"
                    : "Số tạp chí có thay đổi chưa lưu (danh sách bài báo hoặc số trang). Hệ thống cần lưu danh sách bài báo, số trang và ghi chú nội bộ hiện tại trước khi quản lý mã DOI.\n\nBạn có muốn lưu và tiếp tục không?";

                if (MessageBox.Show(this, saveMsg, saveTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (!await SaveWithConfirmationAsync()) return;
                if (!IsPinnedValid() || _snapshot?.IssueId != issueId || !IssuePreparationService.IsCurrent(_snapshot)) return;
                if (!_snapshot.Rows.Any(r => r.ArticleId == id))
                {
                    MessageBox.Show(this,
                        isEn ? "The selected article is no longer in this issue."
                             : "Bài báo đã chọn không còn thuộc số tạp chí này.",
                        isEn ? "Notice" : "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                SelectArticleInIssue(id);
            }

            if (!IsPinnedValid() || _snapshot == null || !IssuePreparationService.IsCurrent(_snapshot)) return;
            if (WorkspaceDoiOpener != null) { await WorkspaceDoiOpener(_snapshot, id); return; }
            using var dialog = new FrmQuanLyDoi(_snapshot, id);
            _activeConfirmDialog = dialog;
            try { dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)); } finally { _activeConfirmDialog = null; }
            if (!IsPinnedValid()) return;
            if (dialog.Changed && _snapshot is { } current && IssuePreparationService.IsCurrent(current))
            { HasSavedDoi = true; ReloadRequested?.Invoke(this, EventArgs.Empty); }
        }
        finally
        {
            _doiOperationRunning = false;
        }
    }

    private async void OnBatchDoiClicked(object? sender, EventArgs e)
    {
        if (_doiOperationRunning || _busy || !Editing || _snapshot == null) return;
        _doiOperationRunning = true;
        try
        {
            var pin = new NguoiDungService.SelfProfilePin();
            var pinnedRole = AuthService.CurrentWorkRole;
            var pinnedUser = AuthService.CurrentUser;
            long pinnedSession = JournalApiClient.CurrentSessionGeneration;
            int issueId = _snapshot.IssueId;
            bool isEn = LanguageService.CurrentLanguage == "en";

            bool IsPinnedValid() =>
                !IsDisposed && !Disposing && pin.IsCurrent
                && AuthService.CurrentWorkRole == pinnedRole
                && ReferenceEquals(AuthService.CurrentUser, pinnedUser)
                && JournalApiClient.CurrentSessionGeneration == pinnedSession;

            if (_dirty || HasUnappliedPages())
            {
                string saveTitle = isEn ? "Save Before Assigning DOIs" : "Lưu số tạp chí trước khi cấp DOI";
                string saveMsg = isEn
                    ? "The issue has unsaved changes (article composition or page numbers). The system will save the current article list, page numbers, and internal notes before batch DOI assignment.\n\nDo you want to save and proceed?"
                    : "Số tạp chí có thay đổi chưa lưu (danh sách bài báo hoặc số trang). Hệ thống cần lưu danh sách bài báo, số trang và ghi chú nội bộ hiện tại trước khi cấp mã DOI hàng loạt.\n\nBạn có muốn lưu và tiếp tục không?";

                if (MessageBox.Show(this, saveMsg, saveTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                    return;

                if (!await SaveWithConfirmationAsync()) return;
                if (!IsPinnedValid() || _snapshot?.IssueId != issueId || !IssuePreparationService.IsCurrent(_snapshot)) return;
            }

            if (!IsPinnedValid() || _snapshot == null || !IssuePreparationService.IsCurrent(_snapshot)) return;

            var snapshotToGenerate = _snapshot;
            var targetArticles = snapshotToGenerate.Candidates
                .Where(c => c.IssueId == issueId && snapshotToGenerate.Rows.Any(r => r.ArticleId == c.ArticleId) && string.IsNullOrWhiteSpace(c.Doi))
                .ToList();

            if (targetArticles.Count == 0)
            {
                MessageBox.Show(this,
                    isEn ? "All articles in this issue already have assigned DOIs." : "Tất cả bài báo trong số tạp chí hiện tại đều đã có mã DOI.",
                    isEn ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var targetArticleIds = targetArticles.Select(a => a.ArticleId).ToHashSet();

            string confirmTitle = isEn ? "Confirm Batch DOI Generation" : "Xác nhận cấp mã DOI tự động";
            string confirmMsg = isEn
                ? $"The system will automatically generate and assign DOIs for {targetArticles.Count} article(s) without a DOI in this issue.\n\nArticles with existing DOIs will remain unchanged.\n\nDo you want to proceed?"
                : $"Hệ thống sẽ tự động tạo và gán mã định danh số (DOI) cho {targetArticles.Count} bài báo chưa có mã trong số tạp chí này.\n\nCác bài đã có mã DOI từ trước sẽ được giữ nguyên 100%.\n\nBạn có muốn tiếp tục thực hiện không?";

            if (MessageBox.Show(this, confirmMsg, confirmTitle, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            if (!IsPinnedValid() || _snapshot == null || !ReferenceEquals(_snapshot, snapshotToGenerate)
                || !IssuePreparationService.IsCurrent(snapshotToGenerate)
                || !IssuePreparationService.GetPermissions(snapshotToGenerate).CanSave
                || AuthService.CurrentWorkRole != JournalWorkRole.Editor)
                return;

            var currentTargetIds = snapshotToGenerate.Candidates
                .Where(c => c.IssueId == issueId && snapshotToGenerate.Rows.Any(r => r.ArticleId == c.ArticleId) && string.IsNullOrWhiteSpace(c.Doi))
                .Select(c => c.ArticleId)
                .ToHashSet();

            if (!targetArticleIds.SetEquals(currentTargetIds))
            {
                MessageBox.Show(this,
                    isEn ? "Issue articles changed while confirmation was displayed. Please review and try again."
                         : "Danh sách bài trong số đã thay đổi trong lúc xác nhận. Vui lòng kiểm tra lại.",
                    isEn ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool needReload = false;
            _busy = true;
            UpdateControlPermissions();
            try
            {
                var result = await DoiManagementService.GenerateBatchAsync(snapshotToGenerate, false);
                if (!IsPinnedValid()) return;
                string msg = !string.IsNullOrWhiteSpace(result.Message) ? result.Message
                    : result.Success ? (isEn ? $"Successfully assigned DOIs for {result.GeneratedCount} article(s)." : $"Đã cấp mã định danh số (DOI) tự động thành công cho {result.GeneratedCount} bài báo.")
                    : (isEn ? "Failed to assign DOIs. Please try again." : "Chưa thể cấp mã DOI tự động. Vui lòng thử lại.");

                QL_TapChi_WinForms.UI.Components.WorkflowMessages.ShowWriteResult(this, msg, !result.Success);
                if (result.Success || result.ReloadRequired)
                {
                    HasSavedDoi = true;
                    needReload = true;
                }
            }
            finally
            {
                _busy = false;
                if (!IsDisposed) UpdateControlPermissions();
            }

            if (needReload && IsPinnedValid() && !IsDisposed)
            {
                _keepAfterDoi = (issueId, chkProofsChecked.Checked, txtInternalNote.Text, DraftRowsKey());
                ReloadRequested?.Invoke(this, EventArgs.Empty);
            }
        }
        finally
        {
            _doiOperationRunning = false;
        }
    }

    private void OnIssueArticlesSelectionChanged(object? sender, EventArgs e)
    {
        if (dgvIssueArticles.SelectedRows.Count > 0)
        {
            _selectedFileKey = dgvIssueArticles.SelectedRows[0].Cells["colIssueFileKey"].Value?.ToString();
        }
        UpdateSelectedIssueInputs();
        UpdateControlPermissions();
    }

    private void OnCandidatesSelectionChanged(object? sender, EventArgs e)
    {
        if (dgvCandidates.SelectedRows.Count > 0)
        {
            _selectedFileKey = dgvCandidates.SelectedRows[0].Cells["colCandFileKey"].Value?.ToString();
        }
        UpdateControlPermissions();
    }

    private void OnHistoryArticlesSelectionChanged(object? sender, EventArgs e)
    {
        if (dgvHistoryArticles.SelectedRows.Count > 0)
        {
            _selectedFileKey = dgvHistoryArticles.SelectedRows[0].Cells["colHistArtFileKey"].Value?.ToString();
        }
        UpdateControlPermissions();
    }

    private void UpdateSelectedIssueInputs()
    {
        var progressArticle = IssuePreparationService.GetPermissions(_snapshot).CanView
            ? _snapshot?.Candidates?.FirstOrDefault(c => c.ArticleId == GetSelectedIssueArticleId()) : null;
        articleProgress?.Bind(progressArticle?.ArticleId ?? 0, progressArticle?.Status);

        _rendering=true;
        try {
        int artId = GetSelectedIssueArticleId();
        var row = _draftRows.FirstOrDefault(r => r.ArticleId == artId);
        if (row != null)
        {
            txtStartPage.Text = row.StartPage?.ToString() ?? "";
            txtEndPage.Text = row.EndPage?.ToString() ?? "";
        }
        else
        {
            txtStartPage.Clear();
            txtEndPage.Clear();
        }
        } finally { _rendering=false; }
    }

    private bool HasUnappliedPages()
    {
        var r=_draftRows.FirstOrDefault(x=>x.ArticleId==GetSelectedIssueArticleId());
        return r!=null && (txtStartPage.Text.Trim()!=(r.StartPage?.ToString()??"") || txtEndPage.Text.Trim()!=(r.EndPage?.ToString()??""));
    }

    private void OnAddToIssueClicked(object? sender, EventArgs e)
    {
        if (!Editing) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        int candId = GetSelectedCandidateArticleId();
        if (candId <= 0) return;

        var perms = IssuePreparationService.GetPermissions(_snapshot);
        if (!perms.CanSave)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot modify issue composition." : "Không có quyền chỉnh sửa thành phần số báo."));
            return;
        }

        if (_draftRows.Count >= 200)
        {
            SetError(isEn ? "Maximum limit of 200 articles per issue reached." : "Số lượng bài trong số đã đạt giới hạn tối đa 200 bài.");
            return;
        }

        if (_draftRows.Any(r => r.ArticleId == candId))
        {
            SetError(isEn ? "Article is already added to this issue." : "Bài báo đã có trong danh sách số này.");
            return;
        }

        var cand = _snapshot?.Candidates?.FirstOrDefault(c => c.ArticleId == candId);
        if (cand?.CanSelect != true)
        {
            SetError(cand?.UnavailableReason ?? (isEn ? "Article is not eligible for issue scheduling." : "Bài báo không đủ điều kiện xếp số."));
            return;
        }

        _draftRows.Add(new IssuePreparationRow(cand.ArticleId, null, null, cand.EvidenceRevision));
        chkProofsChecked.Checked = false; // a newly added article has not been checked yet
        _dirty=true;

        RenderIssueArticlesGrid();
        RenderCandidatesGrid();
        UpdateControlPermissions();
        SetError(null);
    }

    private void OnRemoveFromIssueClicked(object? sender, EventArgs e)
    {
        if (!Editing) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        int artId = GetSelectedIssueArticleId();
        if (artId <= 0) return;

        var perms = IssuePreparationService.GetPermissions(_snapshot);
        if (!perms.CanSave)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot modify issue composition." : "Không có quyền chỉnh sửa thành phần số báo."));
            return;
        }

        int removed = _draftRows.RemoveAll(r => r.ArticleId == artId);
        if (removed > 0)
        {
                _dirty=true;
            RenderIssueArticlesGrid();
            RenderCandidatesGrid();
            UpdateControlPermissions();
            SetError(null);
        }
    }

    private void OnMoveUpClicked(object? sender, EventArgs e)
    {
        if (!Editing) return;
        int artId = GetSelectedIssueArticleId();
        int idx = _draftRows.FindIndex(r => r.ArticleId == artId);
        if (idx > 0)
        {
            var temp = _draftRows[idx];
            _draftRows[idx] = _draftRows[idx - 1];
            _draftRows[idx - 1] = temp;

            _dirty=true;
            RenderIssueArticlesGrid();
            UpdateControlPermissions();
        }
    }

    private void OnMoveDownClicked(object? sender, EventArgs e)
    {
        if (!Editing) return;
        int artId = GetSelectedIssueArticleId();
        int idx = _draftRows.FindIndex(r => r.ArticleId == artId);
        if (idx >= 0 && idx < _draftRows.Count - 1)
        {
            var temp = _draftRows[idx];
            _draftRows[idx] = _draftRows[idx + 1];
            _draftRows[idx + 1] = temp;

            _dirty=true;
            RenderIssueArticlesGrid();
            UpdateControlPermissions();
        }
    }

    private void OnApplyPagesClicked(object? sender, EventArgs e)
    {
        if (!Editing) return;
        bool isEn = LanguageService.CurrentLanguage == "en";
        int artId = GetSelectedIssueArticleId();
        int idx = _draftRows.FindIndex(r => r.ArticleId == artId);
        if (idx < 0) return;

        string startText = txtStartPage.Text.Trim();
        string endText = txtEndPage.Text.Trim();

        int? startVal = null;
        int? endVal = null;

        if (string.IsNullOrEmpty(startText) && string.IsNullOrEmpty(endText))
        {
            // Both empty: unpaged
            startVal = null;
            endVal = null;
        }
        else if (string.IsNullOrEmpty(startText) || string.IsNullOrEmpty(endText))
        {
            SetError(isEn
                ? "Please enter both start and end pages, or leave both blank."
                : "Vui lòng nhập đủ cả trang đầu và trang cuối, hoặc để trống cả hai.");
            return;
        }
        else
        {
            if (!int.TryParse(startText, out int s) || s < 1 || s > 1000000)
            {
                SetError(isEn
                    ? "Start page must be a positive integer between 1 and 1,000,000."
                    : "Trang đầu phải là số nguyên dương từ 1 đến 1.000.000.");
                txtStartPage.Focus();
                return;
            }

            if (!int.TryParse(endText, out int end) || end < 1 || end > 1000000)
            {
                SetError(isEn
                    ? "End page must be a positive integer between 1 and 1,000,000."
                    : "Trang cuối phải là số nguyên dương từ 1 đến 1.000.000.");
                txtEndPage.Focus();
                return;
            }

            if (end < s)
            {
                SetError(isEn
                    ? "End page must be greater than or equal to start page."
                    : "Trang cuối phải lớn hơn hoặc bằng trang đầu.");
                txtEndPage.Focus();
                return;
            }

            // Check overlap with other rows in draft
            for (int i = 0; i < _draftRows.Count; i++)
            {
                if (i == idx) continue;
                var other = _draftRows[i];
                if (other.StartPage.HasValue && other.EndPage.HasValue)
                {
                    bool overlap = !(end < other.StartPage.Value || s > other.EndPage.Value);
                    if (overlap)
                    {
                        var cand = _snapshot?.Candidates?.FirstOrDefault(c => c.ArticleId == other.ArticleId);
                        string otherCode = cand?.ArticleCode ?? $"JST-{other.ArticleId:D4}";
                        SetError(isEn
                            ? $"Page range [{s}–{end}] overlaps with article {otherCode} [{other.StartPage}–{other.EndPage}]."
                            : $"Khoảng trang [{s}–{end}] bị chồng lặp với bài {otherCode} [{other.StartPage}–{other.EndPage}].");
                        return;
                    }
                }
            }

            startVal = s;
            endVal = end;
        }

        _draftRows[idx] = _draftRows[idx] with { StartPage = startVal, EndPage = endVal };
        _dirty=true;

        RenderIssueArticlesGrid();
        UpdateControlPermissions();
        SetError(null);
    }

    private void OnClearPagesClicked(object? sender, EventArgs e)
    {
        if (!Editing) return;
        int artId = GetSelectedIssueArticleId();
        int idx = _draftRows.FindIndex(r => r.ArticleId == artId);
        if (idx < 0) return;

        _draftRows[idx] = _draftRows[idx] with { StartPage = null, EndPage = null };
        _dirty=true;

        RenderIssueArticlesGrid();
        UpdateControlPermissions();
        SetError(null);
    }


    private void OnAutoFillPagesClicked(object? sender, EventArgs e)
    {
        if (!Editing || _snapshot == null || _draftRows.Count == 0) return;
        bool isEn = LanguageService.CurrentLanguage == "en";

        var perms = IssuePreparationService.GetPermissions(_snapshot);
        if (!perms.CanSave || AuthService.CurrentWorkRole != JournalWorkRole.Editor)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot modify issue composition." : "Không có quyền chỉnh sửa thành phần số báo."));
            return;
        }

        if (HasUnappliedPages())
        {
            string unappliedMsg = isEn
                ? "Please click 'Apply' to save your manual page edits or click 'Clear' before using automatic pagination."
                : "Vui lòng bấm 'Áp dụng' để lưu số trang đang sửa tay hoặc bấm 'Xóa trang' trước khi phân trang tự động.";
            SetInputError(txtStartPage, unappliedMsg);
            MessageBox.Show(this, unappliedMsg, isEn ? "Unapplied Page Edits" : "Chưa áp dụng số trang", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        SetError(null);

        var pinnedSnapshot = _snapshot;
        var pin = new NguoiDungService.SelfProfilePin();
        var pinnedRole = AuthService.CurrentWorkRole;
        var pinnedUser = AuthService.CurrentUser;
        long pinnedSession = JournalApiClient.CurrentSessionGeneration;

        bool IsCurrent() =>
            !IsDisposed && !Disposing && pin.IsCurrent
            && AuthService.CurrentWorkRole == pinnedRole
            && ReferenceEquals(AuthService.CurrentUser, pinnedUser)
            && JournalApiClient.CurrentSessionGeneration == pinnedSession;

        var frozenRows = _draftRows.Select(r => r with { }).ToArray();

        using var dialog = new FrmXemTruocPhanTrang();
        dialog.SetContext(pinnedSnapshot, frozenRows);

        _activeConfirmDialog = dialog;
        DialogResult dr;
        try
        {
            dr = dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this));
        }
        finally
        {
            _activeConfirmDialog = null;
        }

        if (dr != DialogResult.OK || dialog.ConfirmedRows == null)
        {
            return;
        }

        // TÁI KIỂM TRA HỢP LỆ SAU KHI ĐÓNG MODAL DIALOG
        if (IsDisposed || Disposing || !IsCurrent()) return;

        if (!ReferenceEquals(_snapshot, pinnedSnapshot) || _snapshot.Revision != pinnedSnapshot.Revision)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "The issue dossier has changed. Please reload before applying pagination."
                    : "Hồ sơ số tạp chí đã thay đổi. Vui lòng tải lại trước khi phân trang.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        if (!IssuePreparationService.IsCurrent(_snapshot) || !IssuePreparationService.GetPermissions(_snapshot).CanSave || !Editing)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Session or permissions have changed. Please reload the issue dossier."
                    : "Phiên làm việc hoặc quyền đã thay đổi. Vui lòng tải lại hồ sơ số.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Draft vẫn bằng frozen input ban đầu
        bool draftMatched = _draftRows.Count == frozenRows.Length
            && _draftRows.Zip(frozenRows, (a, b) => a.ArticleId == b.ArticleId && a.StartPage == b.StartPage && a.EndPage == b.EndPage && a.EvidenceRevision == b.EvidenceRevision).All(x => x);

        if (!draftMatched)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Draft articles changed while pagination dialog was open. Please preview again."
                    : "Danh sách bài nháp đã thay đổi trong lúc mở hộp phân trang. Vui lòng xem trước lại.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Kiểm tra ConfirmedRows: số lượng, bộ mã bài không đổi/không trùng
        var confirmed = dialog.ConfirmedRows;
        if (confirmed.Count != frozenRows.Length)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "The number of paged articles does not match the issue. Please preview again."
                    : "Số lượng bài báo phân trang không khớp với số báo. Vui lòng xem trước lại.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        var confirmedIds = confirmed.Select(r => r.ArticleId).ToList();
        if (confirmedIds.Distinct().Count() != confirmedIds.Count
            || !confirmedIds.OrderBy(id => id).SequenceEqual(frozenRows.Select(r => r.ArticleId).OrderBy(id => id)))
        {
            MessageBox.Show(
                this,
                isEn
                    ? "The set of articles in the pagination result does not match the issue. Please preview again."
                    : "Tập hợp bài báo trong kết quả phân trang không khớp với số báo. Vui lòng xem trước lại.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        // Mỗi row EvidenceRevision đúng input, trang 1..1.000.000 và liên tục không chồng
        for (int i = 0; i < confirmed.Count; i++)
        {
            var cr = confirmed[i];
            var original = frozenRows.FirstOrDefault(fr => fr.ArticleId == cr.ArticleId);
            var cand = _snapshot.Candidates?.FirstOrDefault(c => c.ArticleId == cr.ArticleId);
            if (original == null || cand == null || cr.EvidenceRevision != original.EvidenceRevision || cr.EvidenceRevision != cand.EvidenceRevision)
            {
                MessageBox.Show(
                    this,
                    isEn
                        ? "Evidence revision has changed for one or more articles. Please reload before applying pagination."
                        : "Phiên bản chứng thực đã thay đổi ở một số bài báo. Vui lòng tải lại trước khi phân trang.",
                    isEn ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
        }

        int expectedNextStart = confirmed[0].StartPage ?? -1;
        if (expectedNextStart < 1)
        {
            MessageBox.Show(
                this,
                isEn
                    ? "Invalid start page in pagination result."
                    : "Trang bắt đầu trong kết quả phân trang không hợp lệ.",
                isEn ? "Notice" : "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
            return;
        }

        for (int i = 0; i < confirmed.Count; i++)
        {
            var cr = confirmed[i];
            if (!cr.StartPage.HasValue || !cr.EndPage.HasValue
                || cr.StartPage.Value != expectedNextStart
                || cr.EndPage.Value < cr.StartPage.Value
                || cr.EndPage.Value > 1000000)
            {
                MessageBox.Show(
                    this,
                    isEn
                        ? "Page ranges in pagination result are non-contiguous, invalid, or out of range (1..1,000,000)."
                        : "Khoảng trang trong kết quả phân trang không liên tục, không hợp lệ hoặc vượt ngưỡng (1..1.000.000).",
                    isEn ? "Notice" : "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }
            expectedNextStart = cr.EndPage.Value + 1;
        }

        // Hợp lệ -> áp dụng vào draft
        _draftRows.Clear();
        _draftRows.AddRange(confirmed);
        _dirty = true;

        RenderIssueArticlesGrid();
        OnIssueArticlesSelectionChanged(this, EventArgs.Empty);
        UpdateStageBadge();
        UpdateCounters();
        UpdateControlPermissions();

        string notice = isEn
            ? "Automatic pagination applied to the draft issue. Please verify and click 'Save Issue Draft' to complete."
            : "Đã áp dụng phân trang tự động vào hồ sơ số tạp chí. Vui lòng đối chiếu và bấm 'Lưu số tạp chí' để hoàn tất.";
        SetError(null);
        MessageBox.Show(this, notice, isEn ? "Pagination Applied" : "Đã áp dụng phân trang", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void SelectClickedFile(object? sender)
    {
        var grid=sender==btnOpenFileIssue||sender==btnDownloadFileIssue ? dgvIssueArticles
            : sender==btnOpenFileHistory||sender==btnDownloadHistoryFile ? dgvHistoryArticles : dgvCandidates;
        string column=grid==dgvIssueArticles?"colIssueFileKey":grid==dgvHistoryArticles?"colHistArtFileKey":"colCandFileKey";
        _selectedFileKey=grid.SelectedRows.Count>0?grid.SelectedRows[0].Cells[column].Value?.ToString():null;
    }
    private void OnOpenFileClicked(object? sender, EventArgs e)
    {
        SelectClickedFile(sender);
        if (!_busy && _recovery==IssuePreparationRecovery.None && IssuePreparationService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrWhiteSpace(_selectedFileKey)) OpenFileRequested?.Invoke(this,EventArgs.Empty);
    }
    private void OnDownloadFileClicked(object? sender, EventArgs e)
    {
        SelectClickedFile(sender);
        if (!_busy && _recovery==IssuePreparationRecovery.None && IssuePreparationService.GetPermissions(_snapshot).CanDownloadFile && !string.IsNullOrWhiteSpace(_selectedFileKey)) DownloadFileRequested?.Invoke(this,EventArgs.Empty);
    }

    private async void OnSaveClicked(object? sender, EventArgs e) => await SaveWithConfirmationAsync();
    internal async Task<bool> SaveWithConfirmationAsync()
    {
        if (!Editing) return false;
        bool isEn = LanguageService.CurrentLanguage == "en";
        if (HasUnappliedPages())
        {
            bool checkedProofs = chkProofsChecked.Checked;
            OnApplyPagesClicked(this, EventArgs.Empty);
            if (HasUnappliedPages()) return false;
            chkProofsChecked.Checked = checkedProofs;
        }
        if (_snapshot == null)
        {
            SetError(isEn ? "No issue loaded." : "Chưa tải được số báo.");
            return false;
        }

        var perms = IssuePreparationService.GetPermissions(_snapshot);
        if (!perms.CanSave)
        {
            SetError(perms.BlockReason ?? (isEn ? "Cannot save issue draft." : "Không có quyền lưu số tạp chí."));
            return false;
        }

        if (_draftRows.Count > 200)
        {
            SetError(isEn ? "The issue exceeds the maximum limit of 200 articles." : "Số lượng bài trong số vượt quá giới hạn 200 bài.");
            return false;
        }

        // Check for duplicates
        if (_draftRows.Select(r => r.ArticleId).Distinct().Count() != _draftRows.Count)
        {
            SetError(isEn ? "Duplicate articles detected in issue composition." : "Phát hiện bài báo trùng lặp trong thành phần số.");
            return false;
        }

        // Validate each row
        foreach (var r in _draftRows)
        {
            var cand = _snapshot.Candidates?.FirstOrDefault(c => c.ArticleId == r.ArticleId);
            if (cand?.CanSelect != true)
            {
                SetError(cand?.UnavailableReason ?? (isEn ? $"Article {cand?.ArticleCode} is no longer eligible." : $"Bài {cand?.ArticleCode} không đủ điều kiện xếp số."));
                return false;
            }

            if (r.StartPage.HasValue != r.EndPage.HasValue)
            {
                SetError(isEn
                    ? $"Article {cand.ArticleCode} has incomplete pages (both start and end pages required)."
                    : $"Bài {cand.ArticleCode} chưa nhập đủ cặp trang (phải có cả trang đầu và trang cuối hoặc để trống cả hai).");
                return false;
            }

            if (r.StartPage.HasValue)
            {
                if (r.StartPage < 1 || r.EndPage < r.StartPage || r.EndPage > 1000000)
                {
                    SetError(isEn
                        ? $"Article {cand.ArticleCode} has invalid page range [{r.StartPage}–{r.EndPage}]."
                        : $"Bài {cand.ArticleCode} có khoảng trang không hợp lệ [{r.StartPage}–{r.EndPage}].");
                    return false;
                }
            }
        }

        // Validate overlap
        var pages = _draftRows.Where(r => r.StartPage != null && r.EndPage != null).OrderBy(r => r.StartPage).ToArray();
        for (int n = 1; n < pages.Length; n++)
        {
            if (pages[n].StartPage <= pages[n - 1].EndPage)
            {
                var c1 = _snapshot.Candidates?.FirstOrDefault(c => c.ArticleId == pages[n - 1].ArticleId);
                var c2 = _snapshot.Candidates?.FirstOrDefault(c => c.ArticleId == pages[n].ArticleId);
                SetError(isEn
                    ? $"Page overlap between {c1?.ArticleCode} [{pages[n - 1].StartPage}–{pages[n - 1].EndPage}] and {c2?.ArticleCode} [{pages[n].StartPage}–{pages[n].EndPage}]."
                    : $"Khoảng trang bị chồng lặp giữa bài {c1?.ArticleCode} [{pages[n - 1].StartPage}–{pages[n - 1].EndPage}] và bài {c2?.ArticleCode} [{pages[n].StartPage}–{pages[n].EndPage}].");
                return false;
            }
        }

        if (!chkProofsChecked.Checked)
        {
            SetInputError(chkProofsChecked,isEn
                ? "Please verify PDF proofs and author responses for all articles before saving."
                : "Vui lòng xác nhận đã đối chiếu PDF và phản hồi tác giả cho các bài trong số.");
            chkProofsChecked.Focus();
            return false;
        }

        string note = txtInternalNote.Text?.Trim() ?? string.Empty;
        if (note.Length < 10 || note.Length > 2000)
        {
            SetInputError(txtInternalNote,isEn
                ? "Editor internal note must be between 10 and 2000 characters."
                : "Ghi chú nội bộ Biên tập viên phải từ 10 đến 2000 ký tự.");
            txtInternalNote.Focus();
            return false;
        }

        SetError(null);

        if (HasUnappliedPages()) { SetInputError(txtStartPage,isEn ? "Apply or clear the page edits before saving." : "Bấm Áp dụng để lưu số trang vừa nhập, hoặc bỏ thay đổi trước khi lưu."); return false; }

        var confirmedSnapshot=_snapshot;
        // Build frozen draft copy
        var frozenRows = _draftRows.Select(r =>
        {
            var cand = _snapshot.Candidates!.Single(c => c.ArticleId == r.ArticleId);
            return r with { EvidenceRevision = cand.EvidenceRevision };
        }).ToArray();
        var frozenDraft = new IssuePreparationDraft(frozenRows, true, note);

        using var dialog = new FrmXacNhanXepSo(_snapshot, frozenDraft);
        _activeConfirmDialog = dialog;
        try
        {
            if (dialog.ShowDialog(QL_TapChi_WinForms.UI.Components.WorkflowDialogOwner.Resolve(this)) == DialogResult.OK)
            {
                if (Editing && ReferenceEquals(_snapshot,confirmedSnapshot) && IssuePreparationService.IsCurrent(_snapshot))
                {
                    // Ensure content has not changed while dialog was open
                    bool match = chkProofsChecked.Checked
                        && (txtInternalNote.Text?.Trim() ?? string.Empty) == frozenDraft.Note
                        && _draftRows.Count == frozenDraft.Rows.Count
                        && _draftRows.Zip(frozenDraft.Rows, (a, b) => a.ArticleId == b.ArticleId && a.StartPage == b.StartPage && a.EndPage == b.EndPage && a.EvidenceRevision == b.EvidenceRevision).All(x => x);

                    if (match)
                    {
                        if (WorkspaceSave != null) return await WorkspaceSave();
                        SaveRequested?.Invoke(this, EventArgs.Empty);
                    }
                }
            }
        }
        finally
        {
            _activeConfirmDialog = null;
        }
        return false;
    }

    #endregion

    #region IIssuePreparationView Implementation

    private static bool SavedProofCheckStillValid(IssuePreparationSnapshot snapshot)
    {
        var version = snapshot.Version;
        if (version is not { ProofsChecked: true } || snapshot.Rows == null || version.Articles == null) return false;
        if (version.Articles.Count != snapshot.Rows.Count) return false;
        foreach (var saved in version.Articles)
        {
            var row = snapshot.Rows.FirstOrDefault(r => r.ArticleId == saved.ArticleId);
            var current = snapshot.Candidates?.FirstOrDefault(c => c.ArticleId == saved.ArticleId);
            if (row == null || current == null || current.EvidenceRevision != saved.EvidenceRevision
                || row.StartPage != saved.StartPage || row.EndPage != saved.EndPage) return false;
        }
        return true;
    }

    public void BindSnapshot(IssuePreparationSnapshot snapshot, bool preserveDraft = false)
    {
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        bool sourceChanged=_snapshot?.Revision!=snapshot.Revision;
        _snapshot = snapshot;
        _rendering=true;

        if (!preserveDraft)
        {
            _draftRows.Clear();
            if (snapshot.Rows != null)
            {
                foreach (var r in snapshot.Rows)
                {
                    var cand = snapshot.Candidates?.FirstOrDefault(c => c.ArticleId == r.ArticleId);
                    string rev = cand?.EvidenceRevision ?? r.EvidenceRevision;
                    _draftRows.Add(new IssuePreparationRow(r.ArticleId, r.StartPage, r.EndPage, rev));
                }
            }

            // Keep the saved confirmation while every article's evidence is unchanged since that save.
            chkProofsChecked.Checked = SavedProofCheckStillValid(snapshot);
            if (snapshot.Version != null)
            {
                txtInternalNote.Text = snapshot.Version.Note ?? string.Empty;
            }
            else
            {
                txtInternalNote.Clear();
            }
        }
        else if (sourceChanged && _recovery != IssuePreparationRecovery.RetryPending)
        {
            chkProofsChecked.Checked=false;
        }
        if (!preserveDraft) _dirty=false;
        if (!preserveDraft && _keepAfterDoi is { } keep && keep.IssueId == snapshot.IssueId)
        {
            _keepAfterDoi = null;
            // A DOI changes the article record but not its PDF or the author's feedback, so keep what the editor
            // already confirmed instead of making them tick and type it again. Saving is still required.
            if (DraftRowsKey() == keep.Rows)
            {
                bool restored = false;
                if (keep.ProofsChecked && !chkProofsChecked.Checked) { chkProofsChecked.Checked = true; restored = true; }
                if (!string.IsNullOrWhiteSpace(keep.Note) && txtInternalNote.Text != keep.Note) { txtInternalNote.Text = keep.Note; restored = true; }
                if (restored)
                {
                    _dirty = true;
                    SetOutcome(LanguageService.CurrentLanguage == "en"
                        ? "DOIs assigned. Your confirmation and note were kept; select Save issue to record them with the new DOIs."
                        : "Đã cấp DOI. Xác nhận đối chiếu và ghi chú được giữ nguyên; bấm Lưu số tạp chí để lưu kèm mã DOI mới.");
                }
            }
        }
        _rendering=false;

        UpdateStageBadge();
        RenderIssueArticlesGrid();
        RenderCandidatesGrid();
        RenderFindingsGrid();
        RenderHistoryGrid();
        UpdateControlPermissions();
        UpdateCounters();
        _btnManageDoi.Text = LanguageService.CurrentLanguage == "en" ? "Manage DOI" : "Quản lý DOI";
        _btnBatchDoi.Text = LanguageService.CurrentLanguage == "en" ? "Batch Assign DOIs" : "Cấp DOI hàng loạt";
    }

    public void ClearSnapshot()
    {
        articleProgress?.Clear();
        QL_TapChi_WinForms.UI.Components.InlineFieldErrors.Clear(this);
        _rendering=true;
        _snapshot = null;
        _dirty=false;
        _draftRows.Clear();
        _selectedFileKey = null;

        if (_activeConfirmDialog != null && !_activeConfirmDialog.IsDisposed)
        {
            _activeConfirmDialog.DialogResult = DialogResult.Cancel;
            _activeConfirmDialog.Close();
            _activeConfirmDialog = null;
        }

        lblIssueTitle.Text = "Số tạp chí: —";
        lblIssueMeta.Text = "Tập / Số / Năm: —";
        lblStatusBadge.Text = "Trạng thái số: —";
        lblStageBadge.Text = "XẾP SỐ: —";
        lblStageBadge.BackColor = System.Drawing.Color.Transparent;
        lblStageBadge.ForeColor = QL_TapChi_WinForms.UI.Styles.UITheme.TextPrimary;
        lblRoleBadge.Text = "Vai trò: —";

        chkProofsChecked.Checked = false;
        txtInternalNote.Clear();
        txtStartPage.Clear();
        txtEndPage.Clear();
        txtSearchCandidate.Clear();

        dgvIssueArticles.Rows.Clear();
        dgvCandidates.Rows.Clear();
        dgvFindings.Rows.Clear();
        dgvHistory.Rows.Clear();
        dgvHistoryArticles.Rows.Clear();

        pnlErrorBanner.Visible = false;
        pnlOutcomeBanner.Visible = false;
        pnlRecoveryBanner.Visible = false;
        pnlNoticeBanner.Visible = false;

        _rendering=false;
        UpdateControlPermissions();
        UpdateCounters();
    }

    public void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        UpdateControlPermissions();
    }

    public void SetRecovery(IssuePreparationRecovery recovery)
    {
        _recovery = recovery;
        UpdateControlPermissions();
    }

    public void SetError(string? message)
    {
        pnlErrorBanner.Visible = !string.IsNullOrWhiteSpace(message);
        lblErrorMessage.Text = message ?? string.Empty;
    }

    public void SetOutcome(string? message)
    {
        pnlOutcomeBanner.Visible = !string.IsNullOrWhiteSpace(message);
        lblOutcomeMessage.Text = message ?? string.Empty;
    }

    #endregion
}
