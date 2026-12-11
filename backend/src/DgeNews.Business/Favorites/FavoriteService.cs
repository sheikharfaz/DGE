using System.Globalization;
using DgeNews.Contracts;
using DgeNews.DataAccess.Entities;
using DgeNews.DataAccess.NewsSources;
using DgeNews.DataAccess.Repositories;

namespace DgeNews.Business.Favorites;

public sealed record SaveFavoriteResult(
    FavoriteDto? Favorite,
    bool Created = false,
    IReadOnlyDictionary<string, string[]>? Errors = null);

public interface IFavoriteService
{
    Task<IReadOnlyList<FavoriteDto>> ListAsync(string username, CancellationToken ct);
    Task<SaveFavoriteResult> SaveAsync(string username, SaveFavoriteRequest request, CancellationToken ct);
    Task<bool> RemoveAsync(string username, string articleId, CancellationToken ct);
}

public sealed class FavoriteService(IFavoriteRepository repository, TimeProvider clock) : IFavoriteService
{
    public async Task<IReadOnlyList<FavoriteDto>> ListAsync(string username, CancellationToken ct) =>
        (await repository.GetAllAsync(username, ct)).Select(ToDto).ToList();

    public async Task<SaveFavoriteResult> SaveAsync(string username, SaveFavoriteRequest request, CancellationToken ct)
    {
        var url = TextCleaner.HttpUrlOrNull(request.Url);
        var errors = new Dictionary<string, string[]>();
        if (string.IsNullOrWhiteSpace(request.Id) || request.Id.Length > 100)
            errors["id"] = ["id is required (up to 100 characters)."];
        if (string.IsNullOrWhiteSpace(request.Title) || request.Title.Length > 500)
            errors["title"] = ["title is required (up to 500 characters)."];
        if (url is null)
            errors["url"] = ["url must be an absolute http or https URL."];
        if (errors.Count > 0) return new SaveFavoriteResult(null, Errors: errors);

        var now = clock.GetUtcNow();
        var entity = new FavoriteEntity
        {
            Username = username,
            ArticleId = request.Id!,
            Title = request.Title!.Trim(),
            Summary = request.Summary,
            ImageUrl = TextCleaner.HttpUrlOrNull(request.ImageUrl),
            Source = request.Source ?? "Unknown",
            PublishedAt = Format(request.PublishedAt ?? now),
            Url = url!,
            SavedAt = Format(now),
        };

        var created = await repository.AddAsync(entity, ct);
        var stored = created ? entity : await repository.FindAsync(username, entity.ArticleId, ct) ?? entity;
        return new SaveFavoriteResult(ToDto(stored), created);
    }

    public Task<bool> RemoveAsync(string username, string articleId, CancellationToken ct) =>
        repository.RemoveAsync(username, articleId, ct);

    private static string Format(DateTimeOffset value) =>
        value.UtcDateTime.ToString("yyyy-MM-dd'T'HH:mm:ss.fff'Z'", CultureInfo.InvariantCulture);

    private static DateTimeOffset Parse(string value) =>
        DateTimeOffset.Parse(value, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal);

    private static FavoriteDto ToDto(FavoriteEntity e) => new(
        e.ArticleId, e.Title, e.Summary, e.ImageUrl, e.Source, Parse(e.PublishedAt), e.Url, Parse(e.SavedAt));
}
