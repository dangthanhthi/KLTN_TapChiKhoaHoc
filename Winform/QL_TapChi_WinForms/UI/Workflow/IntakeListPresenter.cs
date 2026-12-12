using System.Diagnostics.CodeAnalysis;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Views;

namespace QL_TapChi_WinForms.UI.Workflow;

/// <summary>Binds the passive intake view; owns reads, filtering and stale-response rejection.</summary>
public sealed class IntakeListPresenter : IDisposable
{
    private readonly UcIntakeListView _view;
    private readonly Func<IntakeListSnapshot> _load;
    private IntakeListSnapshot? _snapshot;
    private IReadOnlyList<IntakeListItem> _visibleItems = Array.Empty<IntakeListItem>();
    private long _request;
    private bool _binding;
    private bool _busy;
    private bool _disposed;
    private Task? _loadTask;
    private readonly QL_TapChi_WinForms.UI.Components.WorkspaceListRead _reads = new();
    private NguoiDungService.SelfProfilePin? _loadPin;
    private long _loadRevision;
    private long _dataRevision=-1;
    private IntakeSortField _sortBy = IntakeSortField.ReceivedAt;
    private bool _sortDescending = true;

    public event Action<int>? ArticleOpenRequested;
    public event Action? ReceiveArticleRequested;
    [MemberNotNullWhen(true,nameof(_snapshot))]
    public bool HasLoadedData => _dataRevision==JournalApiClient.CurrentDataRevision && !_disposed && _snapshot?.Success == true && IntakeListService.IsCurrent(_snapshot);

    public IntakeListPresenter(UcIntakeListView view) : this(view, IntakeListService.Load) { }

    internal IntakeListPresenter(UcIntakeListView view, Func<IntakeListSnapshot> load)
    {
        _view = view;
        _load = load;
        // Ensure BeginInvoke has a UI-thread handle even before the host first shows the view.
        _ = _view.Handle;
        _view.ArticlesGrid.AutoGenerateColumns = false;
        _view.ArticlesGrid.Columns["colReceivedAt"].DefaultCellStyle.Format = "dd/MM/yyyy";
        _view.ArticlesGrid.Columns["colReceivedAt"].DefaultCellStyle.NullValue = "—";
        _view.SearchRequested += FilterChanged;
        _view.FiltersChanged += FilterChanged;
        _view.GroupChanged += FilterChanged;
        _view.SortRequested += SortChanged;
        QL_TapChi_WinForms.UI.Styles.GridSortDefaults.SetResetAction(_view.ArticlesGrid, () =>
        {
            if (_disposed || _busy || !HasLoadedData) return;
            _sortBy = IntakeSortField.ReceivedAt; _sortDescending = true;
            ApplyFiltersCore(preserveSelection: true);
        });
        _view.RetryRequested += Retry;
        _view.OpenArticleRequested += OpenSelected;
        _view.ReceiveArticleRequested += Receive;
        _view.Disposed += ViewDisposed;
        AuthService.OnRoleModeChanged += RoleChanged;
        JournalApiClient.OnSessionExpired += RoleChanged;
        LanguageService.OnLanguageChanged += LanguageChanged;
    }

    public Task EnsureLoadedAsync()
    {
        if (_disposed || _view.IsDisposed) return Task.CompletedTask;
        if (_busy && _loadTask != null) return _loadTask;
        return _snapshot?.Success == true && IntakeListService.IsCurrent(_snapshot)
            ? RefreshFromServerAsync() : LoadAsync();
    }

    public Task LoadAsync()
    {
        if (_disposed || _view.IsDisposed) return Task.CompletedTask;
        if (_busy && _loadTask != null && _loadPin?.IsCurrent == true && _loadRevision == JournalApiClient.CurrentDataRevision)
            return _loadTask;
        if (_snapshot?.Success == true && IntakeListService.IsCurrent(_snapshot))
            return _loadTask = _reads.RunAsync(true, RefreshCoreAsync);
        _loadPin = new NguoiDungService.SelfProfilePin();
        _loadRevision = JournalApiClient.CurrentDataRevision;
        return _loadTask = LoadCoreAsync();
    }

    public Task RefreshFromServerAsync()
    {
        if (_disposed || _view.IsDisposed || !_view.Visible || !_view.Enabled) return Task.CompletedTask;
        if (_busy && _loadTask != null) return _loadTask;
        if (_snapshot?.Success != true || !IntakeListService.IsCurrent(_snapshot)) return LoadAsync();
        return _reads.RunAsync(false, RefreshCoreAsync);
    }

    private async Task<bool> RefreshCoreAsync()
    {
        using var freshRead = JournalApiClient.FreshCollectionReads();
        long request = ++_request, revision = JournalApiClient.CurrentDataRevision;
        var pin = new NguoiDungService.SelfProfilePin();
        try
        {
            var snapshot = await Task.Run(_load);
            if (_disposed || _view.IsDisposed || _busy
                || request != _request || revision != JournalApiClient.CurrentDataRevision || !pin.IsCurrent) return false;
            if (!snapshot.Success) { _view.SetError(snapshot.Error); return false; }
            if (!IntakeListService.IsCurrent(snapshot)) return false;
            _dataRevision = revision;
            if (_snapshot != null && System.Text.Json.JsonSerializer.Serialize(new { _snapshot.Articles, _snapshot.Categories })
                == System.Text.Json.JsonSerializer.Serialize(new { snapshot.Articles, snapshot.Categories }))
            {
                var fresh = snapshot.Articles.ToDictionary(a => a.Id);
                foreach (var article in _snapshot.Articles)
                    if (fresh.TryGetValue(article.Id, out var current))
                        WorkflowListService.RenewVerification(article.Work, current.Work);
                _view.SetError(null); return true;
            }
            var state = new QL_TapChi_WinForms.UI.Components.GridReadState(_view.ArticlesGrid,
                r => (r.DataBoundItem as IntakeListItem)?.ArticleId);
            bool categoriesChanged = _snapshot == null || !_snapshot.Categories.SequenceEqual(snapshot.Categories);
            _snapshot = snapshot; _dataRevision = revision;
            if (categoriesChanged) BindCategories();
            ApplyFiltersCore(preserveSelection: true); state.Restore();
            return true;
        }
        catch (Exception)
        {
            if (!_disposed && !_view.IsDisposed && pin.IsCurrent && request == _request)
                _view.SetError(LanguageService.CurrentLanguage == "en" ? "Could not update the list. It will retry automatically."
                    : "Chưa cập nhật được danh sách. Hệ thống sẽ tự thử lại.");
        }
        return false;
    }

    private async Task LoadCoreAsync()
    {
        using var fresh = JournalApiClient.FreshCollectionReads();
        if (_disposed || _view.IsDisposed) return;
        long request = ++_request;
        long dataRevision=JournalApiClient.CurrentDataRevision;
        _snapshot = null;
        ClearRows();
        _view.SetError(null);
        _view.SetEmptyMessage(" ");
        _busy = false;
        if (!IntakeListService.CanOpen)
        {
            _view.ResetView();
            _view.CategoryComboBox.DataSource = null;
            _view.SetError(DeniedMessage());
            return;
        }
        _busy = true;
        _view.SetBusy(true);
        try
        {
            var snapshot = await Task.Run(_load).ConfigureAwait(false);
            await OnUiAsync(() =>
            {
                if (_disposed || _view.IsDisposed || request != _request) return;
                if(dataRevision!=JournalApiClient.CurrentDataRevision)
                { _view.SetError(LanguageService.CurrentLanguage=="en"?"Data changed. Refresh the list.":"Dữ liệu đã thay đổi. Mở lại danh sách để cập nhật."); return; }
                if (!IntakeListService.IsCurrent(snapshot))
                {
                    _view.ResetView();
                    _view.CategoryComboBox.DataSource = null;
                    _view.SetError(DeniedMessage());
                    return;
                }
                if (!snapshot.Success)
                {
                    _view.SetError(snapshot.Error);
                    return;
                }
                _snapshot = snapshot;
                _dataRevision = dataRevision;
                _reads.Confirm();
                BindCategories();
                ApplyFilters();
            }).ConfigureAwait(false);
        }
        catch (Exception ex)
        {
            await OnUiAsync(() =>
            {
                if (!_disposed && !_view.IsDisposed && request == _request)
                {
                    ClearRows();
                    _view.SetError(ex.Message);
                }
            }).ConfigureAwait(false);
        }
        finally
        {
            await OnUiAsync(() =>
            {
                if (!_disposed && !_view.IsDisposed && request == _request)
                {
                    _busy = false;
                    _view.SetBusy(false);
                }
            }).ConfigureAwait(false);
        }
    }

    public void SetStatusContext(string? status)
    {
        var group = IntakeListService.GetGroupForStatus(status);
        if (!group.HasValue || _disposed) return;
        _view.ResetView();
        _view.SetSelectedGroup((int)group.Value);
        if (HasLoadedData && !_busy) ApplyFilters();
    }

    public void ApplyFilters() => ApplyFiltersCore(preserveSelection: false);

    private void ApplyFiltersCore(bool preserveSelection)
    {
        if (_disposed || _binding || _snapshot == null) return;
        if(!HasLoadedData){ClearRows();_view.SetError(LanguageService.CurrentLanguage=="en"?"Data changed. Refresh the list.":"Dữ liệu đã thay đổi. Mở lại danh sách để cập nhật.");return;}
        int? selectedId = preserveSelection && _view.ArticlesGrid.SelectedRows.Count > 0
            ? (_view.ArticlesGrid.CurrentRow?.DataBoundItem as IntakeListItem)?.ArticleId : null;
        var result = IntakeListService.Select(_snapshot, new IntakeListFilter(
            (IntakeGroup)_view.SelectedGroupIndex, _view.SearchText, _view.SelectedCategoryId,
            _view.ReceivedFrom, _view.ReceivedTo, _sortBy, _sortDescending), LanguageService.CurrentLanguage);
        bool incremental = preserveSelection && _view.ArticlesGrid.DataSource is System.ComponentModel.BindingList<IntakeListItem>;
        if (!incremental) ClearRows();
        _view.SetError(result.Error);
        if (!result.Success)
        {
            _view.SetEmptyMessage(" ");
            return;
        }
        _visibleItems = result.Items;
        if (incremental)
            QL_TapChi_WinForms.UI.Components.BoundListDelta.Apply((System.ComponentModel.BindingList<IntakeListItem>)_view.ArticlesGrid.DataSource!, result.Items, item => item.ArticleId);
        else _view.ArticlesGrid.DataSource = new System.ComponentModel.BindingList<IntakeListItem>(result.Items.ToList());
        _view.ArticlesGrid.ClearSelection();
        if (selectedId.HasValue)
        {
            var selectedRow = _view.ArticlesGrid.Rows.Cast<DataGridViewRow>()
                .FirstOrDefault(r => r.DataBoundItem is IntakeListItem item && item.ArticleId == selectedId);
            if (selectedRow != null)
            {
                _view.ArticlesGrid.CurrentCell = selectedRow.Cells.Cast<DataGridViewCell>().First(c => c.Visible);
                selectedRow.Selected = true;
            }
        }
        _view.SetSortIndicator(_sortBy.ToString(), _sortDescending);
        _view.SetCounts(result.NeedsActionCount, result.WaitingAuthorCount, result.VisibleCount);
        bool filtered = _view.SearchText.Length > 0 || _view.SelectedCategoryId.HasValue
            || _view.ReceivedFrom.HasValue || _view.ReceivedTo.HasValue;
        _view.SetEmptyMessage(result.Items.Count == 0 ? (LanguageService.CurrentLanguage == "en"
            ? filtered ? "No manuscripts match these filters." : "No manuscripts in this group."
            : filtered ? "Không có bản thảo khớp bộ lọc." : "Chưa có bản thảo trong nhóm này.") : null);
    }

    public async Task OpenArticleAsync(int articleId)
    {
        if (!HasLoadedData) await LoadAsync();
        await OnUiAsync(() =>
        {
            if (_disposed || _busy || !HasLoadedData) return;
            // Notifications may refer to either group, independent of the visible filters.
            if (_snapshot.Articles.Any(a => a.Id == articleId)) ArticleOpenRequested?.Invoke(articleId);
        });
    }

    private void BindCategories()
    {
        if (_snapshot == null) return;
        int? selected = _view.SelectedCategoryId;
        _binding = true;
        try
        {
            var categories = new[] { new IntakeCategory(0, LanguageService.CurrentLanguage == "en" ? "All fields" : "Tất cả chuyên ngành") }
                .Concat(_snapshot.Categories.OrderBy(c => c.Name)).ToList();
            _view.CategoryComboBox.DisplayMember = nameof(IntakeCategory.Name);
            _view.CategoryComboBox.ValueMember = nameof(IntakeCategory.Id);
            _view.CategoryComboBox.DataSource = categories;
            _view.CategoryComboBox.SelectedValue = selected.HasValue && categories.Any(c => c.Id == selected) ? selected.Value : 0;
        }
        finally { _binding = false; }
    }

    private void ClearRows()
    {
        _visibleItems = Array.Empty<IntakeListItem>();
        _view.ArticlesGrid.DataSource = null;
        _view.ArticlesGrid.ClearSelection();
        _view.SetCounts(null, null, null);
        _view.SetSortIndicator(null, false);
    }

    private void SortChanged(object? sender, EventArgs e)
    {
        if (_disposed || _busy || !HasLoadedData) return;
        if (!Enum.TryParse<IntakeSortField>(_view.RequestedSortProperty, out var field) || !Enum.IsDefined(field)) return;
        _sortBy = field;
        _sortDescending = _view.RequestedSortDescending;
        ApplyFiltersCore(preserveSelection: true);
    }

    private void FilterChanged(object? sender, EventArgs e) { if (!_busy) ApplyFilters(); }
    private async void Retry(object? sender, EventArgs e) => await LoadAsync();
    private bool _openingWork;
    private async void OpenSelected(object? sender, EventArgs e)
    {
        if (_disposed || _busy || _openingWork || !HasLoadedData) return;
        if (_view.ArticlesGrid.CurrentRow?.DataBoundItem is not IntakeListItem item
            || !_visibleItems.Any(a => a.ArticleId == item.ArticleId)) return;
        _openingWork = true;
        try
        {
            if (await WorkflowListNavigation.OpenAsync(_view, item.ArticleId, item.Work, () => _ = LoadAsync())) return;
            if (!_disposed && HasLoadedData && _view.ArticlesGrid.CurrentRow?.DataBoundItem is IntakeListItem current
                && current.ArticleId == item.ArticleId) ArticleOpenRequested?.Invoke(item.ArticleId);
        }
        finally { _openingWork = false; }
    }
    private void Receive(object? sender, EventArgs e)
    {
        if (!_disposed && !_busy && IntakeListService.CanOpen) ReceiveArticleRequested?.Invoke();
    }

    private void RoleChanged() => OnUi(() =>
    {
        ++_request;
        _snapshot = null;
        _sortBy = IntakeSortField.ReceivedAt;
        _sortDescending = true;
        _busy = false;
        ClearRows();
        _view.ResetView();
        _view.CategoryComboBox.DataSource = null;
    });

    private void LanguageChanged() => OnUi(() =>
    {
        if (_snapshot != null) { BindCategories(); ApplyFilters(); }
    });

    private void OnUi(Action action)
    {
        if (_disposed || _view.IsDisposed) return;
        if (_view.InvokeRequired)
        {
            if (!_view.IsHandleCreated) return;
            try { _view.BeginInvoke(new Action(() => { if (!_disposed && !_view.IsDisposed) action(); })); }
            catch (InvalidOperationException) { }
        }
        else action();
    }

    private Task OnUiAsync(Action action)
    {
        if (_disposed || _view.IsDisposed) return Task.CompletedTask;
        if (!_view.InvokeRequired) { action(); return Task.CompletedTask; }
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        EventHandler disposed = (_, _) => completion.TrySetResult();
        _view.Disposed += disposed;
        try
        {
            _view.BeginInvoke(new Action(() =>
            {
                try
                {
                    if (!_disposed && !_view.IsDisposed) action();
                    completion.TrySetResult();
                }
                catch (Exception ex) { completion.TrySetException(ex); }
                finally { _view.Disposed -= disposed; }
            }));
        }
        catch (InvalidOperationException)
        {
            _view.Disposed -= disposed;
            completion.TrySetResult();
        }
        return completion.Task;
    }

    private static string DeniedMessage() => LanguageService.CurrentLanguage == "en"
        ? "Session or role changed. Reopen this workspace."
        : "Thông tin đăng nhập hoặc vai trò đang dùng đã thay đổi. Vui lòng mở lại mục công việc.";

    private void ViewDisposed(object? sender, EventArgs e) => Dispose();
    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        ++_request;
        _snapshot = null;
        _visibleItems = Array.Empty<IntakeListItem>();
        _view.SearchRequested -= FilterChanged;
        _view.FiltersChanged -= FilterChanged;
        _view.GroupChanged -= FilterChanged;
        _view.SortRequested -= SortChanged;
        _view.RetryRequested -= Retry;
        _view.OpenArticleRequested -= OpenSelected;
        _view.ReceiveArticleRequested -= Receive;
        _view.Disposed -= ViewDisposed;
        AuthService.OnRoleModeChanged -= RoleChanged;
        JournalApiClient.OnSessionExpired -= RoleChanged;
        LanguageService.OnLanguageChanged -= LanguageChanged;
    }
}
