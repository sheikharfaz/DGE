namespace DgeNews.DataAccess.Entities;

/// <summary>Database row. Dates are ISO-8601 UTC strings, which sort correctly as text.</summary>
public sealed class FavoriteEntity
{
    public string Username { get; set; } = "";
    public string ArticleId { get; set; } = "";
    public string Title { get; set; } = "";
    public string? Summary { get; set; }
    public string? ImageUrl { get; set; }
    public string Source { get; set; } = "";
    public string PublishedAt { get; set; } = "";
    public string Url { get; set; } = "";
    public string SavedAt { get; set; } = "";
}
