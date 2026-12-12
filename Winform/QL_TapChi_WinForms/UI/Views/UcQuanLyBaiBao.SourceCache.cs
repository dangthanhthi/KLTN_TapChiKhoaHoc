using QL_TapChi_WinForms.Models;
using QL_TapChi_WinForms.Services;

namespace QL_TapChi_WinForms.UI.Views;

public partial class UcQuanLyBaiBao
{
    private sealed record ArticleReadSource(long Session,int? Actor,JournalWorkRole Role,long Epoch,long DataRevision,
        IReadOnlyList<BaiBao> Articles,IReadOnlyList<PhanCongPhanBien> Assignments);
    private readonly Dictionary<WorkspaceSection,ArticleReadSource> _articleReadSources = new();
    private long _articleReadEpoch;

    private void ConfigureArticleReadCache()
    {
        AuthService.OnRoleModeChanged+=InvalidateArticleReadCache;
        JournalApiClient.OnSessionExpired+=InvalidateArticleReadCache;
        Disposed+=(_,_)=>
        {
            AuthService.OnRoleModeChanged-=InvalidateArticleReadCache;
            JournalApiClient.OnSessionExpired-=InvalidateArticleReadCache;
            _articleReadSources.Clear();
        };
    }

    private void InvalidateArticleReadCache()
    {
        Interlocked.Increment(ref _articleReadEpoch);
        if(IsDisposed)return;
        if(InvokeRequired){if(IsHandleCreated)BeginInvoke((Action)ClearArticleReadCache);return;}
        ClearArticleReadCache();
    }

    private void ClearArticleReadCache()
    {
        _articleReadSources.Clear();_articleSourceGeneration=-1;
    }

    public void EnsureArticlesLoaded()
    {
        LoadCategories();
        bool identity=_articleSourceGeneration==JournalApiClient.CurrentSessionGeneration
            &&_articleSourceRole==AuthService.CurrentWorkRole&&_articleSourceUser==AuthService.CurrentUser?.MaNguoiDung
            &&_articleSourceSection==_currentSection&&AuthService.IsLoggedIn;
        if (_loadingArticles) return;
        if (identity) { _ = RefreshFromServerAsync(); return; }
        _=LoadArticlesCoreAsync(true);
    }

    private ArticleReadSource ReadArticleSource(WorkspaceSection section,long session,int? actor,JournalWorkRole role,long epoch,long dataRevision)
    {
        var result=WorkspaceService.GetArticles(section);
        if(!result.Success)throw new InvalidOperationException(result.Error);
        var articles=result.Items.ToArray();
        // The assignment list does not depend on the work states, so read both at the same time.
        var assignmentRead=articles.Length==0||section==WorkspaceSection.Published ? null
            : Task.Run(()=>JournalApiClient.Read<List<PhanCongPhanBien>>("/api/desktop-editorial/assignments"));
        WorkflowListService.EnrichArticles(articles);
        var assignments=assignmentRead==null
            ? Array.Empty<PhanCongPhanBien>() : (assignmentRead.GetAwaiter().GetResult()
                ?? throw new InvalidOperationException("Chưa tải được phân công phản biện.")).ToArray();
        return new(session,actor,role,epoch,dataRevision,articles,assignments);
    }

    private static List<BaiBao> FilterArticleSource(IReadOnlyList<BaiBao> articles,string keyword,int? categoryId,List<string> statuses)
        => articles.Where(b=>(!categoryId.HasValue||b.MaChuyenNganh==categoryId)
            &&statuses.Contains(b.TrangThai)
            &&(string.IsNullOrWhiteSpace(keyword)||b.TieuDe.Contains(keyword,StringComparison.OrdinalIgnoreCase)
                ||(b.TieuDeTiengAnh?.Contains(keyword,StringComparison.OrdinalIgnoreCase)??false)
                ||(b.TenTacGia?.Contains(keyword,StringComparison.OrdinalIgnoreCase)??false)
                ||(b.TuKhoa?.Contains(keyword,StringComparison.OrdinalIgnoreCase)??false)
                ||(b.MaDOI?.Contains(keyword,StringComparison.OrdinalIgnoreCase)??false)
                ||b.MaDinhDanh.Contains(keyword,StringComparison.OrdinalIgnoreCase)||b.MaBaiBao.ToString()==keyword)).ToList();
}
