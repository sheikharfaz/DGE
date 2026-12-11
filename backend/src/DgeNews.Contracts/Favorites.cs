namespace DgeNews.Contracts;

/// <summary>Article snapshot sent by the client. Nullable so missing fields can be reported as 400.</summary>
public sealed record SaveFavoriteRequest(
    string? Id,
    string? Title,
    string? Summary,
    string? ImageUrl,
    string? Source,
    DateTimeOffset? PublishedAt,
    string? Url);

public sealed record FavoriteDto(
    string Id,
    string Title,
    string? Summary,
    string? ImageUrl,
    string Source,
    DateTimeOffset PublishedAt,
    string Url,
    DateTimeOffset SavedAt);
