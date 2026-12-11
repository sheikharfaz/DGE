using System.Net.Http.Json;
using System.Text.Json.Serialization;
using DgeNews.Contracts;

namespace DgeNews.DataAccess.NewsSources;

public sealed class SpaceflightNewsSource(HttpClient http) : INewsSource
{
    private const int MaxPerCall = 100;

    public string Key => "spaceflight";
    public string Name => "Spaceflight News";

    public async Task<SourceFetchResult> FetchAsync(string search, int count, CancellationToken ct)
    {
        var items = new List<NewsItemDto>(count);
        var hasMore = false;

        for (var offset = 0; offset < count; offset += MaxPerCall)
        {
            var limit = Math.Min(MaxPerCall, count - offset);
            // The trailing slash matters: without it the API redirects.
            var path = $"v4/articles/?limit={limit}&offset={offset}&ordering=-published_at"
                       + (search.Length > 0 ? $"&search={Uri.EscapeDataString(search)}" : "");
            var response = await http.GetFromJsonAsync<Response>(path, ct)
                           ?? throw new HttpRequestException("Empty response");

            items.AddRange((response.Results ?? []).Select(Map).OfType<NewsItemDto>());
            hasMore = response.Next is not null;
            if (!hasMore) break;
        }

        return new SourceFetchResult(items, hasMore);
    }

    private NewsItemDto? Map(Article a)
    {
        var url = TextCleaner.HttpUrlOrNull(a.Url);
        if (string.IsNullOrWhiteSpace(a.Title) || url is null) return null;

        return new NewsItemDto(
            $"sfn-{a.Id}",
            a.Title.Trim(),
            TextCleaner.ToPlainText(a.Summary),
            TextCleaner.HttpUrlOrNull(a.ImageUrl),
            Name,
            a.PublishedAt.ToUniversalTime(),
            url);
    }

    private sealed record Response(string? Next, List<Article>? Results);

    private sealed record Article(
        long Id,
        string? Title,
        string? Url,
        string? Summary,
        [property: JsonPropertyName("image_url")] string? ImageUrl,
        [property: JsonPropertyName("published_at")] DateTimeOffset PublishedAt);
}
