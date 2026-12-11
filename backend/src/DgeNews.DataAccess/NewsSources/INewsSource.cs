using DgeNews.Contracts;

namespace DgeNews.DataAccess.NewsSources;

public sealed record SourceFetchResult(IReadOnlyList<NewsItemDto> Items, bool HasMore);

/// <summary>A remote, read-only news provider. Throws on failure; the caller decides what that means.</summary>
public interface INewsSource
{
    /// <summary>Filter key used in the API, e.g. "spaceflight".</summary>
    string Key { get; }

    /// <summary>Display name, e.g. "Spaceflight News".</summary>
    string Name { get; }

    /// <summary>Returns the newest <paramref name="count"/> items matching <paramref name="search"/>.</summary>
    Task<SourceFetchResult> FetchAsync(string search, int count, CancellationToken ct);
}
