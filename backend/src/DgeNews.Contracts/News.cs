namespace DgeNews.Contracts;

/// <summary>Our own article model. Every source is mapped into this shape.</summary>
public sealed record NewsItemDto(
    string Id,
    string Title,
    string? Summary,
    string? ImageUrl,
    string Source,
    DateTimeOffset PublishedAt,
    string Url);

public sealed record NewsPageDto(
    IReadOnlyList<NewsItemDto> Items,
    int Page,
    int PageSize,
    bool HasMore,
    IReadOnlyList<string> FailedSources);
