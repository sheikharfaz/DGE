using DgeNews.Contracts;

namespace DgeNews.Business.News;

/// <summary>Pure merge rules from DATA-SPEC §3: de-duplicate, then sort newest first.</summary>
public static class NewsMerger
{
    /// <summary>Titles shorter than this are too generic to identify an article.</summary>
    private const int MinTitleKeyLength = 16;

    private static readonly HashSet<string> TrackingParameters = new(StringComparer.OrdinalIgnoreCase)
        { "fbclid", "gclid", "ref" };

    /// <param name="items">In source priority order: earlier items win ties.</param>
    public static IReadOnlyList<NewsItemDto> Merge(IReadOnlyList<NewsItemDto> items)
    {
        // Union-find: an item may share a URL with one article and a title with another,
        // which makes all three the same story.
        var parent = Enumerable.Range(0, items.Count).ToArray();
        var seen = new Dictionary<string, int>(StringComparer.Ordinal);

        int Root(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }

        for (var i = 0; i < items.Count; i++)
        {
            foreach (var key in Keys(items[i]))
            {
                if (seen.TryGetValue(key, out var other)) parent[Root(i)] = Root(other);
                else seen[key] = i;
            }
        }

        return Enumerable.Range(0, items.Count)
            .GroupBy(Root, i => items[i])
            .Select(PickWinner)
            .OrderByDescending(x => x.PublishedAt)
            .ThenBy(x => x.Id, StringComparer.Ordinal)
            .ToList();
    }

    public static string? UrlKey(string url)
    {
        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri)) return null;

        var host = uri.Host.ToLowerInvariant();
        if (host.StartsWith("www.", StringComparison.Ordinal)) host = host[4..];

        var query = string.Join('&', uri.Query.TrimStart('?')
            .Split('&', StringSplitOptions.RemoveEmptyEntries)
            .Where(p => !IsTracking(p.Split('=')[0]))
            .Order(StringComparer.Ordinal));

        var key = host + uri.AbsolutePath.TrimEnd('/');
        return query.Length == 0 ? key : $"{key}?{query}";
    }

    public static string? TitleKey(string title)
    {
        var key = new string(title.ToLowerInvariant().Where(char.IsLetterOrDigit).ToArray());
        return key.Length >= MinTitleKeyLength ? key : null;
    }

    private static bool IsTracking(string name) =>
        name.StartsWith("utm_", StringComparison.OrdinalIgnoreCase) || TrackingParameters.Contains(name);

    private static IEnumerable<string> Keys(NewsItemDto item)
    {
        if (UrlKey(item.Url) is { } url) yield return "url:" + url;
        if (TitleKey(item.Title) is { } title) yield return "title:" + title;
    }

    /// <summary>The copy with the most detail wins, but keeps the earliest publish date.</summary>
    private static NewsItemDto PickWinner(IEnumerable<NewsItemDto> duplicates)
    {
        var group = duplicates.ToList();
        // OrderByDescending is stable, so ties keep source priority order.
        var richest = group
            .OrderByDescending(x => (x.ImageUrl is null ? 0 : 1) + (x.Summary is null ? 0 : 1))
            .First();
        return richest with { PublishedAt = group.Min(x => x.PublishedAt) };
    }
}
