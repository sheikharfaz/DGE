using DgeNews.Contracts;
using DgeNews.DataAccess.NewsSources;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace DgeNews.Business.News;

public sealed record NewsQuery(string? Search, int Page, int PageSize, string? Source);

/// <param name="Errors">Set when the query is invalid.</param>
/// <param name="Page">Set when the query is valid. Check <paramref name="AllSourcesFailed"/>.</param>
public sealed record NewsResult(
    NewsPageDto? Page,
    bool AllSourcesFailed = false,
    IReadOnlyDictionary<string, string[]>? Errors = null);

public interface INewsService
{
    Task<NewsResult> GetAsync(NewsQuery query, CancellationToken ct);
}

public sealed class NewsService(
    IEnumerable<INewsSource> sources,
    IMemoryCache cache,
    IOptions<NewsOptions> options,
    ILogger<NewsService> logger) : INewsService
{
    private const int MaxSearchLength = 100;

    private sealed record Outcome(string Name, SourceFetchResult? Result);

    public async Task<NewsResult> GetAsync(NewsQuery query, CancellationToken ct)
    {
        var all = sources.ToList();
        var search = query.Search?.Trim() ?? "";
        var errors = Validate(query, search, all);
        if (errors.Count > 0) return new NewsResult(null, Errors: errors);

        var selected = string.IsNullOrEmpty(query.Source)
            ? all
            : all.Where(s => s.Key.Equals(query.Source, StringComparison.OrdinalIgnoreCase)).ToList();

        // Over-fetch from the start so the merged order is correct (TAD §6).
        var count = query.Page * query.PageSize;
        var outcomes = await Task.WhenAll(selected.Select(s => FetchAsync(s, search, count, ct)));

        var failed = outcomes.Where(o => o.Result is null).Select(o => o.Name).ToList();
        var merged = NewsMerger.Merge(outcomes.SelectMany(o => o.Result?.Items ?? []).ToList());

        var items = merged.Skip((query.Page - 1) * query.PageSize).Take(query.PageSize).ToList();
        var moreExists = merged.Count > count || outcomes.Any(o => o.Result?.HasMore == true);
        var nextPageAllowed = (query.Page + 1) * query.PageSize <= options.Value.MaxFetch;

        var page = new NewsPageDto(items, query.Page, query.PageSize, moreExists && nextPageAllowed, failed);
        return new NewsResult(page, AllSourcesFailed: failed.Count == selected.Count);
    }

    private Dictionary<string, string[]> Validate(NewsQuery query, string search, List<INewsSource> all)
    {
        var o = options.Value;
        var errors = new Dictionary<string, string[]>();

        if (query.Page < 1)
            errors["page"] = ["page must be 1 or more."];
        if (query.PageSize < 1 || query.PageSize > o.MaxPageSize)
            errors["pageSize"] = [$"pageSize must be between 1 and {o.MaxPageSize}."];
        if (errors.Count == 0 && (long)query.Page * query.PageSize > o.MaxFetch)
            errors["page"] = [$"Only the first {o.MaxFetch} results can be paged through."];
        if (search.Length > MaxSearchLength)
            errors["search"] = [$"search must be at most {MaxSearchLength} characters."];
        if (!string.IsNullOrEmpty(query.Source)
            && !all.Any(s => s.Key.Equals(query.Source, StringComparison.OrdinalIgnoreCase)))
            errors["source"] = [$"source must be one of: {string.Join(", ", all.Select(s => s.Key))}."];

        return errors;
    }

    /// <summary>Never throws for an upstream problem: a null result means "this source failed".</summary>
    private async Task<Outcome> FetchAsync(INewsSource source, string search, int count, CancellationToken ct)
    {
        var cacheKey = $"news:{source.Key}:{count}:{search.ToLowerInvariant()}";
        if (cache.TryGetValue(cacheKey, out SourceFetchResult? cached)) return new Outcome(source.Name, cached);

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeout.CancelAfter(TimeSpan.FromSeconds(options.Value.TimeoutSeconds));
        try
        {
            var result = await source.FetchAsync(search, count, timeout.Token).WaitAsync(timeout.Token);
            if (options.Value.CacheMinutes > 0)
                cache.Set(cacheKey, result, TimeSpan.FromMinutes(options.Value.CacheMinutes));
            return new Outcome(source.Name, result);
        }
        catch (Exception ex) when (!ct.IsCancellationRequested)
        {
            logger.LogWarning(ex, "News source {Source} failed", source.Name);
            return new Outcome(source.Name, null);
        }
    }
}
