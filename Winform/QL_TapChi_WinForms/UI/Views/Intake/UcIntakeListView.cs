using System;
using System.Windows.Forms;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views
{
    public partial class UcIntakeListView : UserControl
    {
        private int _selectedGroupIndex = 0; // 0 = Cần xử lý, 1 = Chờ tác giả
        private int? _needsActionCount = null;
        private int? _waitingAuthorCount = null;
        private int? _visibleCount = null;
        private string? _customEmptyMessage = null;
        private bool _isBusy = false;
        private bool _hasError;
        private bool _isInitializing = false;
        private bool _isResetting = false;

        private readonly Action _languageChangedHandler;

        #region Public Events

#pragma warning disable CS0067 // Giữ event để tương thích hợp đồng Presenter; đường tiếp nhận thủ công đã ẩn trong P01R
        public event EventHandler? ReceiveArticleRequested;
#pragma warning restore CS0067
        public event EventHandler? SearchRequested;
        public event EventHandler? FiltersChanged;
        public event EventHandler? GroupChanged;
        public event EventHandler? OpenArticleRequested;
        public event EventHandler? RetryRequested;
        public event EventHandler? SortRequested;

        #endregion

        #region Public Properties for Presenter

        public string SearchText => txtSearch?.Text?.Trim() ?? string.Empty;

        public int SelectedGroupIndex => _selectedGroupIndex;

        public string? RequestedSortProperty { get; private set; }

        public bool RequestedSortDescending { get; private set; }

        public int? SelectedCategoryId
        {
            get
            {
                if (cboCategory?.SelectedValue == null) return null;
                if (cboCategory.SelectedValue is int intVal) return intVal > 0 ? intVal : null;
                if (int.TryParse(cboCategory.SelectedValue.ToString(), out int parsed)) return parsed > 0 ? parsed : null;
                return null;
            }
        }

        public DateTime? ReceivedFrom => (cboReceivedPeriod != null && cboReceivedPeriod.SelectedIndex == 1)
            ? dtpReceivedFrom?.Value.Date
            : null;

        public DateTime? ReceivedTo => (cboReceivedPeriod != null && cboReceivedPeriod.SelectedIndex == 1)
            ? dtpReceivedTo?.Value.Date
            : null;

        public DataGridView ArticlesGrid => dgvArticles;

        public ComboBox CategoryComboBox => cboCategory;

        #endregion

        public UcIntakeListView()
        {
            _isInitializing = true;
            try
            {
                InitializeComponent(); _languageChangedHandler = static () => { }; if (QL_TapChi_WinForms.UI.UiDesignMode.IsActive) return;
            ConfigureWorkflowRows();
                AttachEvents();
                ConfigureLayout();
            }
            finally
            {
                _isInitializing = false;
            }

            _languageChangedHandler = () =>
            {
                if (IsDisposed) return;
                if (IsHandleCreated)
                {
                    try { BeginInvoke(new Action(() => { if (!IsDisposed) ApplyLanguage(); })); }
                    catch (InvalidOperationException) { }
                }
                else ApplyLanguage();
            };
            LanguageService.OnLanguageChanged += _languageChangedHandler;
        }

        #region Presentation Methods

        public void SetSelectedGroup(int index)
        {
            if (index is not (0 or 1)) throw new ArgumentOutOfRangeException(nameof(index));
            _selectedGroupIndex = index;
            UpdateGroupButtons();
        }

        public void SetBusy(bool busy)
        {
            _isBusy = busy;
            pnlLoading.Visible = busy;
            UpdateStatusBannersLayout();

            btnReceiveArticle.Visible = false;
            btnReceiveArticle.Enabled = false;

            btnRetry.Enabled = !busy;
            btnSearch.Enabled = !busy;
            UpdateFilterClearState();
            UpdateOpenAction();
            dgvArticles.Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
            Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        }

        public void SetError(string? message)
        {
            _hasError = !string.IsNullOrWhiteSpace(message);
            if (string.IsNullOrWhiteSpace(message))
            {
                pnlError.Visible = false;
                lblError.Text = string.Empty;
            }
            else
            {
                pnlError.Visible = true;
                lblError.Text = message;
            }
            UpdateStatusBannersLayout();
            UpdateOpenAction();
            dgvArticles.Invalidate();
        }

        public void SetEmptyMessage(string? message)
        {
            _customEmptyMessage = message;
            dgvArticles.Invalidate();
        }

        public void SetCounts(int? needsAction, int? waitingAuthor, int? visibleCount)
        {
            _needsActionCount = needsAction;
            _waitingAuthorCount = waitingAuthor;
            _visibleCount = visibleCount;
            UpdateGroupButtons();
            UpdateFooterCount();
            UpdateOpenAction();
        }

        public void SetSortIndicator(string? propertyName, bool descending)
        {
            RequestedSortProperty = propertyName;
            RequestedSortDescending = descending;

            foreach (DataGridViewColumn col in dgvArticles.Columns)
            {
                if (!string.IsNullOrEmpty(propertyName) && col.DataPropertyName == propertyName)
                {
                    col.HeaderCell.SortGlyphDirection = descending
                        ? SortOrder.Descending
                        : SortOrder.Ascending;
                }
                else
                {
                    col.HeaderCell.SortGlyphDirection = SortOrder.None;
                }
            }

            UpdateSortMenuChecks(propertyName, descending);
        }

        public void ResetView()
        {
            _isResetting = true;
            try
            {
                RequestedSortProperty = null;
                RequestedSortDescending = false;
                SetSortIndicator(null, false);
                dgvArticles.DataSource = null;
                if (dgvArticles.Rows.Count > 0)
                {
                    dgvArticles.Rows.Clear();
                }

                txtSearch.Clear();
                if (cboCategory.Items.Count > 0)
                {
                    cboCategory.SelectedIndex = 0;
                }

                if (cboReceivedPeriod != null && cboReceivedPeriod.Items.Count > 0)
                {
                    cboReceivedPeriod.SelectedIndex = 0;
                }
                pnlCustomDateRange.Visible = false;

                btnReceiveArticle.Visible = false;
                btnReceiveArticle.Enabled = false;

                _needsActionCount = null;
                _waitingAuthorCount = null;
                _visibleCount = null;
                _customEmptyMessage = null;
                _selectedGroupIndex = 0;

                SetError(null);
                SetBusy(false);
                UpdateGroupButtons();
                UpdateFooterCount();
                UpdateOpenAction();
                UpdateFilterClearState();
                dgvArticles.Invalidate();
            }
            finally
            {
                _isResetting = false;
            }
        }

        #endregion

        #region Event Wiring

        private void AttachEvents()
        {
            btnOpenDossier.Click += (s, e) => OpenSelectedDossier();

            dgvArticles.SelectionChanged += (s, e) => UpdateOpenAction();
            dgvArticles.CurrentCellChanged += (s, e) => UpdateOpenAction();

            dgvArticles.CellClick += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex] == colAction)
                {
                    dgvArticles.ClearSelection();
                    dgvArticles.Rows[e.RowIndex].Selected = true;
                    dgvArticles.CurrentCell = dgvArticles.Rows[e.RowIndex].Cells[e.ColumnIndex];
                    OpenSelectedDossier();
                }
            };

            dgvArticles.CellMouseMove += (s, e) =>
            {
                if (e.RowIndex >= 0 && e.ColumnIndex >= 0 && dgvArticles.Columns[e.ColumnIndex] == colAction)
                    dgvArticles.Cursor = Cursors.Hand;
                else
                    dgvArticles.Cursor = Cursors.Default;
            };
            dgvArticles.CellMouseLeave += (s, e) => dgvArticles.Cursor = Cursors.Default;

            txtSearch.TextChanged += (s, e) => UpdateFilterClearState();

            btnSearch.Click += (s, e) =>
            {
                if (_isBusy) return;
                SearchRequested?.Invoke(this, EventArgs.Empty);
            };

            txtSearch.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    if (!_isBusy)
                    {
                        SearchRequested?.Invoke(this, EventArgs.Empty);
                    }
                }
            };

            btnMoreFilters.Click += (s, e) => ToggleAdvancedFilters();

            cboCategory.SelectedIndexChanged += (s, e) =>
            {
                UpdateFilterClearState();
                if (_isInitializing || _isResetting || _isBusy) return;
                FiltersChanged?.Invoke(this, EventArgs.Empty);
            };

            cboReceivedPeriod.SelectedIndexChanged += (s, e) =>
            {
                bool isCustom = cboReceivedPeriod.SelectedIndex == 1;
                pnlCustomDateRange.Visible = isCustom;
                UpdateFilterClearState();

                if (_isInitializing || _isResetting || _isBusy) return;
                FiltersChanged?.Invoke(this, EventArgs.Empty);
            };

            dtpReceivedFrom.ValueChanged += (s, e) =>
            {
                UpdateFilterClearState();
                if (_isInitializing || _isResetting || _isBusy) return;
                if (cboReceivedPeriod.SelectedIndex == 1)
                {
                    FiltersChanged?.Invoke(this, EventArgs.Empty);
                }
            };

            dtpReceivedTo.ValueChanged += (s, e) =>
            {
                UpdateFilterClearState();
                if (_isInitializing || _isResetting || _isBusy) return;
                if (cboReceivedPeriod.SelectedIndex == 1)
                {
                    FiltersChanged?.Invoke(this, EventArgs.Empty);
                }
            };

            btnClearFilters.Click += (_,_) => ClearAdvancedFilters();

            btnNeedsAction.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_selectedGroupIndex != 0)
                {
                    _selectedGroupIndex = 0;
                    UpdateGroupButtons();
                    GroupChanged?.Invoke(this, EventArgs.Empty);
                }
            };

            btnWaitingAuthor.Click += (s, e) =>
            {
                if (_isBusy) return;
                if (_selectedGroupIndex != 1)
                {
                    _selectedGroupIndex = 1;
                    UpdateGroupButtons();
                    GroupChanged?.Invoke(this, EventArgs.Empty);
                }
            };

            btnRetry.Click += (s, e) =>
            {
                if (_isBusy) return;
                RetryRequested?.Invoke(this, EventArgs.Empty);
            };

            dgvArticles.CellDoubleClick += (s, e) =>
            {
                if (_isBusy || _hasError) return;
                if (e.RowIndex < 0 || e.RowIndex >= dgvArticles.Rows.Count) return;
                if (dgvArticles.Rows[e.RowIndex].IsNewRow) return;

                dgvArticles.ClearSelection();
                dgvArticles.Rows[e.RowIndex].Selected = true;
                var row = dgvArticles.Rows[e.RowIndex];
                dgvArticles.CurrentCell = e.ColumnIndex >= 0 && e.ColumnIndex < dgvArticles.Columns.Count && dgvArticles.Columns[e.ColumnIndex].Visible
                    ? row.Cells[e.ColumnIndex] : row.Cells["colTitle"];
                OpenSelectedDossier();
            };

            dgvArticles.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    e.SuppressKeyPress = true;
                    OpenSelectedDossier();
                }
            };

            dgvArticles.CellMouseDown += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                {
                    if (e.RowIndex >= 0 && e.RowIndex < dgvArticles.Rows.Count && !dgvArticles.Rows[e.RowIndex].IsNewRow)
                    {
                        dgvArticles.ClearSelection();
                        dgvArticles.Rows[e.RowIndex].Selected = true;
                        var row = dgvArticles.Rows[e.RowIndex];
                        dgvArticles.CurrentCell = e.ColumnIndex >= 0 && e.ColumnIndex < dgvArticles.Columns.Count && dgvArticles.Columns[e.ColumnIndex].Visible
                            ? row.Cells[e.ColumnIndex] : row.Cells["colTitle"];
                    }
                    else
                    {
                        dgvArticles.ClearSelection();
                        dgvArticles.CurrentCell = null;
                    }
                    UpdateOpenAction();
                }
            };

            ctxGrid.Opening += (s, e) =>
            {
                if (_isBusy || _hasError || dgvArticles.Rows.Count == 0)
                {
                    e.Cancel = true;
                    return;
                }

                bool hasValidRow = dgvArticles.CurrentRow != null &&
                                   dgvArticles.CurrentRow.Index >= 0 &&
                                   !dgvArticles.CurrentRow.IsNewRow &&
                                   dgvArticles.SelectedRows.Count == 1 &&
                                   dgvArticles.CurrentRow.DataBoundItem is IntakeListItem;

                tsmiOpen.Enabled = hasValidRow;
                tsmiCopyCode.Enabled = hasValidRow;
                tsmiSortBy.Enabled = true;
            };

            tsmiOpen.Click += (s, e) => OpenSelectedDossier();

            tsmiCopyCode.Click += (s, e) =>
            {
                if (_isBusy || _hasError) return;
                if (dgvArticles.CurrentRow != null && dgvArticles.CurrentRow.Index >= 0 && !dgvArticles.CurrentRow.IsNewRow && dgvArticles.SelectedRows.Count == 1)
                {
                    var code = (dgvArticles.CurrentRow.DataBoundItem as IntakeListItem)?.ArticleCode
                        ?? dgvArticles.CurrentRow.Cells["colArticleCode"].Value?.ToString();
                    if (!string.IsNullOrWhiteSpace(code))
                    {
                        try { Clipboard.SetText(code); }
                        catch (Exception) { }
                    }
                }
            };

            foreach (ToolStripItem item in tsmiSortBy.DropDownItems)
            {
                if (item is ToolStripMenuItem mi && mi.Tag is string prop)
                {
                    mi.Click += (s, e) => OnSortMenuItemClicked(prop);
                }
            }

            dgvArticles.ColumnHeaderMouseClick += (s, e) =>
            {
                if (_isBusy || _hasError || e.ColumnIndex < 0 || e.ColumnIndex >= dgvArticles.Columns.Count) return;
                var col = dgvArticles.Columns[e.ColumnIndex];
                if (string.IsNullOrEmpty(col.DataPropertyName)) return;

                bool descending = col.HeaderCell.SortGlyphDirection == SortOrder.Ascending;
                RequestedSortProperty = col.DataPropertyName;
                RequestedSortDescending = descending;

                SortRequested?.Invoke(this, EventArgs.Empty);
            };
        }

        private void OnSortMenuItemClicked(string propertyName)
        {
            if (_isBusy || _hasError) return;
            bool descending = false;
            if (string.Equals(RequestedSortProperty, propertyName, StringComparison.OrdinalIgnoreCase))
            {
                descending = !RequestedSortDescending;
            }
            RequestedSortProperty = propertyName;
            RequestedSortDescending = descending;
            SortRequested?.Invoke(this, EventArgs.Empty);
        }

        private void UpdateSortMenuChecks(string? propertyName, bool descending)
        {
            foreach (ToolStripItem item in tsmiSortBy.DropDownItems)
            {
                if (item is ToolStripMenuItem mi && mi.Tag is string prop)
                {
                    mi.Checked = !string.IsNullOrEmpty(propertyName) &&
                                 string.Equals(prop, propertyName, StringComparison.OrdinalIgnoreCase);
                }
            }
        }

        private void UpdateOpenAction()
        {
            bool hasSelection = !_isBusy && !_hasError &&
                                dgvArticles.SelectedRows.Count == 1 &&
                                dgvArticles.CurrentRow != null &&
                                dgvArticles.CurrentRow.Selected &&
                                dgvArticles.CurrentRow.Index >= 0 &&
                                !dgvArticles.CurrentRow.IsNewRow &&
                                dgvArticles.CurrentRow.DataBoundItem is IntakeListItem;

            btnOpenDossier.Enabled = hasSelection;
            btnOpenDossier.Visible = false;
            tsmiOpen.Enabled = hasSelection;
            tsmiCopyCode.Enabled = hasSelection;
        }

        private void OpenSelectedDossier()
        {
            UpdateOpenAction();
            if (dgvArticles.CurrentRow?.DataBoundItem is IntakeListItem item && item.ArticleId > 0) OpenArticleRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ClearAdvancedFilters()
        {
            if(_isBusy)return;
            _isResetting=true;
            try
            {
                txtSearch.Clear();
                if(cboCategory.Items.Count>0)cboCategory.SelectedIndex=0;
                if(cboReceivedPeriod.Items.Count>0)cboReceivedPeriod.SelectedIndex=0;
                pnlCustomDateRange.Visible=false;
                _advancedFiltersExpanded=false;pnlAdvancedFilters.Visible=false;
            }
            finally{_isResetting=false;}
            UpdateFilterClearState();
            FiltersChanged?.Invoke(this,EventArgs.Empty);
        }

        private void UpdateFilterClearState()
        {
            bool hasFilter = !string.IsNullOrWhiteSpace(txtSearch?.Text) ||
                             (cboCategory != null && cboCategory.SelectedIndex > 0) ||
                             (cboReceivedPeriod != null && cboReceivedPeriod.SelectedIndex > 0);
            QL_TapChi_WinForms.UI.Styles.FilterButtonStyle.ApplyToggle(btnMoreFilters,_advancedFiltersExpanded);
            if (btnClearFilters != null)
            {
                btnClearFilters.Visible = false;
                btnClearFilters.Enabled = !_isBusy && hasFilter;
                QL_TapChi_WinForms.UI.Styles.FilterButtonStyle.Apply(btnClearFilters);
            }
        }

        private void DetachEvents()
        {
            LanguageService.OnLanguageChanged -= _languageChangedHandler;
        }

        #endregion
    }
}
