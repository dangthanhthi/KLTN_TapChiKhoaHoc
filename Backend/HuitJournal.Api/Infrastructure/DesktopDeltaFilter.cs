using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace HuitJournal.Api.Infrastructure;

/// <summary>Opt-in transport for existing authorized collection reads; no workflow writes.</summary>
public sealed class DesktopDeltaFilter(IOptions<JsonOptions> options) : IAsyncResultFilter
{
    private static readonly MemoryCache Snapshots = new(new MemoryCacheOptions { SizeLimit = 200_000 });
    private sealed record Snapshot(string Scope, Dictionary<string, string> Hashes, string[] Order);
    private sealed record Row(string Key, JsonElement Value);
    private static readonly HashSet<string> Collections = new(StringComparer.OrdinalIgnoreCase)
    {
        "/api/desktop-editorial/articles", "/api/desktop-editorial/assignments", "/api/desktop-editorial/issues", "/api/desktop-editorial/categories",
        "/api/workflows/screening-queue", "/api/workflows/review-preparation-queue", "/api/workflows/initial-review-decision-queue",
        "/api/workflows/revision-decision-queue", "/api/workflows/rereview-assignment-queue", "/api/workflows/supplemental-review-queue",
        "/api/workflows/publication-amendment-queue", "/api/workflows/publication-amendment-inbox",
        "/api/workflows/concern-intake-queue", "/api/workflows/concern-intake-inbox",
        "/api/workflows/concern-resolution-queue", "/api/workflows/concern-resolution-inbox",
        "/api/workflows/withdrawal-dossier-queue", "/api/workflows/withdrawal-dossier-inbox", "/api/workflows/issue/release-queue"
    };
    private static readonly HashSet<string> IdentityFields = new(StringComparer.OrdinalIgnoreCase)
    { "maBaiBao", "maPhanCong", "maSoTapChi", "maChuyenNganh", "articleId", "issueId", "planId", "proposalId", "versionId", "requestId", "caseId", "id" };

    public async Task OnResultExecutionAsync(ResultExecutingContext context, ResultExecutionDelegate next)
    {
        var request = context.HttpContext.Request;
        if (!HttpMethods.IsGet(request.Method) || request.Headers["X-Desktop-Delta"] != "1" || !Collections.Contains(request.Path.Value ?? "")
            || context.Result is not ObjectResult { Value: not null } result || (result.StatusCode ?? 200) != 200
            || context.HttpContext.User.Identity?.IsAuthenticated != true)
        { await next(); return; }
        var user = context.HttpContext.User;
        string role = request.Headers["X-Desktop-Role"].ToString();
        string? required = role switch { "Editor" => "Ban biên tập", "EIC" => "Tổng biên tập", "Admin" => "Quản trị hệ thống", _ => null };
        if (required == null || !user.IsInRole(required)) { context.Result = new ForbidResult(); await next(); return; }
        string? actor = user.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(actor)) { context.Result = new UnauthorizedResult(); await next(); return; }
        var array = JsonSerializer.SerializeToElement(result.Value, options.Value.JsonSerializerOptions);
        if (array.ValueKind != JsonValueKind.Array || array.GetArrayLength() > 20_000) { await next(); return; }
        var rows = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var value in array.EnumerateArray())
        {
            if (value.ValueKind != JsonValueKind.Object) { await next(); return; }
            string key = string.Join("|", value.EnumerateObject().Where(p => IdentityFields.Contains(p.Name) && p.Value.ValueKind is JsonValueKind.Number or JsonValueKind.String)
                .OrderBy(p => p.Name, StringComparer.Ordinal).Select(p => p.Name + ":" + p.Value.GetRawText()));
            if (key.Length == 0 || !rows.TryAdd(key, value.Clone())) { await next(); return; }
        }
        string scope = actor + "\n" + role + "\n" + string.Join("|", user.FindAll(ClaimTypes.Role).Select(c => c.Value).Order())
            + "\n" + request.Path + request.QueryString;
        string cursor = request.Headers["X-Desktop-Cursor"].ToString();
        Snapshot? previous = null;
        if (cursor.Length <= 64 && cursor.Length > 0 && Snapshots.TryGetValue(cursor, out Snapshot? saved) && saved?.Scope == scope) previous = saved;
        var hashes = rows.ToDictionary(p => p.Key, p => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(p.Value.GetRawText()))), StringComparer.Ordinal);
        string[] order = rows.Keys.ToArray();
        var upserts = rows.Where(p => previous == null || !previous.Hashes.TryGetValue(p.Key, out var hash) || hash != hashes[p.Key])
            .Select(p => new Row(p.Key, p.Value)).ToArray();
        string[] removed = previous?.Hashes.Keys.Except(rows.Keys, StringComparer.Ordinal).ToArray() ?? [];
        bool reordered = previous == null || !previous.Order.SequenceEqual(order, StringComparer.Ordinal);
        bool changed = previous == null || upserts.Length > 0 || removed.Length > 0 || reordered;
        string nextCursor = changed ? Guid.NewGuid().ToString("N") : cursor;
        Snapshots.Set(nextCursor, new Snapshot(scope, hashes, order), new MemoryCacheEntryOptions { SlidingExpiration = TimeSpan.FromMinutes(10), Size = rows.Count + 1 });
        context.HttpContext.Response.Headers.CacheControl = "no-store";
        result.DeclaredType = null;
        result.Value = new { desktopDeltaVersion = 1, cursor = nextCursor, reset = previous == null, upserts, removed, order = reordered ? order : null };
        await next();
    }
}
