using System.Net.Http.Json;
using System.Text.Json.Serialization;
using DgeNews.Contracts;

namespace DgeNews.DataAccess.NewsSources;

public sealed class HackerNewsSource(HttpClient http) : INewsSource
{
    public string Key => "hackernews";
    public string Name => "Hacker News";

    public async Task<SourceFetchResult> FetchAsync(string search, int count, CancellationToken ct)
    {
        var path = $"api/v1/search_by_date?tags=story&query={Uri.EscapeDataString(search)}&hitsPerPage={count}&page=0";
        var response = await http.GetFromJsonAsync<Response>(path, ct)
                       ?? throw new HttpRequestException("Empty response");

        var items = (response.Hits ?? []).Select(Map).OfType<NewsItemDto>().ToList();
        return new SourceFetchResult(items, response.Page + 1 < response.NbPages);
    }

    private NewsItemDto? Map(Hit h)
    {
        if (string.IsNullOrWhiteSpace(h.Title) || string.IsNullOrWhiteSpace(h.ObjectId)) return null;

        // Ask HN / Show HN posts have no URL: link to the discussion instead.
        var url = TextCleaner.HttpUrlOrNull(h.Url)
                  ?? $"https://news.ycombinator.com/item?id={Uri.EscapeDataString(h.ObjectId)}";

        return new NewsItemDto(
            $"hn-{h.ObjectId}",
            h.Title.Trim(),
            TextCleaner.ToPlainText(h.StoryText),
            ImageUrl: null,
            Name,
            h.CreatedAt.ToUniversalTime(),
            url);
    }

    private sealed record Response(List<Hit>? Hits, int Page, int NbPages);

    private sealed record Hit(
        [property: JsonPropertyName("objectID")] string? ObjectId,
        string? Title,
        string? Url,
        [property: JsonPropertyName("story_text")] string? StoryText,
        [property: JsonPropertyName("created_at")] DateTimeOffset CreatedAt);
}
