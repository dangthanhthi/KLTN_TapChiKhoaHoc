using System.Text.Json;
using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;
using QL_TapChi_WinForms.UI.Components;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private readonly WorkspaceListRead _articleReads = new();
    public Task RefreshFromServerAsync()
    {
        if (IsDisposed || !Visible || !Enabled || _currentSection == null) return Task.CompletedTask;
        if (_categorySource == null) LoadCategories();
        return _articleReads.RunAsync(false, RefreshArticleSourceAsync, _currentSection.ToString());
    }

    private async Task<bool> RefreshArticleSourceAsync()
    {
        if (_loadingArticles || IsDisposed || _currentSection == null) return false;
        var section = _currentSection.Value;
        if (!_articleReadSources.TryGetValue(section, out var previous)) return false;
        using var freshRead = JournalApiClient.FreshCollectionReads();
        long version = _articleLoadVersion, epoch = _articleReadEpoch, revision = JournalApiClient.CurrentDataRevision;
        var pin = new NguoiDungService.SelfProfilePin();
        try
        {
            var source = await Task.Run(() => ReadArticleSource(section, previous.Session, previous.Actor, previous.Role, epoch, revision));
            if (IsDisposed || !pin.IsCurrent || _loadingArticles || version != _articleLoadVersion
                || epoch != _articleReadEpoch || revision != JournalApiClient.CurrentDataRevision || _currentSection != section) return false;
            if (_articleCasesAsOfDate == TimeZoneHelper.VietnamToday
                && WorkspaceListRead.Signature(new { previous.Articles, previous.Assignments, Work = previous.Articles.Select(a => a.WorkflowState?.Signature) }) == WorkspaceListRead.Signature(new { source.Articles, source.Assignments, Work = source.Articles.Select(a => a.WorkflowState?.Signature) }))
            {
                var fresh = source.Articles.ToDictionary(a => a.MaBaiBao);
                foreach (var article in previous.Articles.Concat(dgvArticles.Rows.Cast<DataGridViewRow>().Select(r => r.Tag).OfType<BaiBao>()))
                    if (fresh.TryGetValue(article.MaBaiBao, out var current))
                        WorkflowListService.RenewVerification(article.WorkflowState, current.WorkflowState);
                _articleReadSources[section] = source; _articleDataRevision = revision; _articleLoadFailed = false;
                UpdateSectionPresentation(); return true;
            }
            var state = new GridReadState(dgvArticles, r => (r.Tag as BaiBao)?.MaBaiBao);
            _articleReadSources[section] = source;
            await LoadArticlesCoreAsync(preserveRows: true);
            if (!IsDisposed && pin.IsCurrent && _currentSection == section && version + 1 == _articleLoadVersion) state.Restore();
            return !IsDisposed && pin.IsCurrent && !_articleLoadFailed && _articleDataRevision == revision;
        }
        catch (Exception)
        {
            if (!IsDisposed && pin.IsCurrent && version == _articleLoadVersion)
            { _articleLoadFailed = true; UpdateSectionPresentation(); }
        }
        return false;
    }
}
