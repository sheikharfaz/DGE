using DgeNews.DataAccess.Entities;

namespace DgeNews.DataAccess.Repositories;

/// <summary>Every operation is scoped to a user. There is deliberately no unscoped query.</summary>
public interface IFavoriteRepository
{
    Task<IReadOnlyList<FavoriteEntity>> GetAllAsync(string username, CancellationToken ct);

    Task<FavoriteEntity?> FindAsync(string username, string articleId, CancellationToken ct);

    /// <returns>true if inserted, false if this user had already saved the article.</returns>
    Task<bool> AddAsync(FavoriteEntity favorite, CancellationToken ct);

    /// <returns>false if this user has no such favourite.</returns>
    Task<bool> RemoveAsync(string username, string articleId, CancellationToken ct);
}
