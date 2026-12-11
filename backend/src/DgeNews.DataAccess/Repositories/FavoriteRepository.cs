using Dapper;
using DgeNews.DataAccess.Db;
using DgeNews.DataAccess.Entities;

namespace DgeNews.DataAccess.Repositories;

internal sealed class FavoriteRepository(IDbConnectionFactory connections) : IFavoriteRepository
{
    private const string Columns =
        "Username, ArticleId, Title, Summary, ImageUrl, Source, PublishedAt, Url, SavedAt";

    public async Task<IReadOnlyList<FavoriteEntity>> GetAllAsync(string username, CancellationToken ct)
    {
        await using var db = connections.Create();
        var rows = await db.QueryAsync<FavoriteEntity>(new CommandDefinition(
            $"SELECT {Columns} FROM Favorites WHERE Username = @username ORDER BY SavedAt DESC, Id DESC",
            new { username }, cancellationToken: ct));
        return rows.AsList();
    }

    public async Task<FavoriteEntity?> FindAsync(string username, string articleId, CancellationToken ct)
    {
        await using var db = connections.Create();
        return await db.QuerySingleOrDefaultAsync<FavoriteEntity>(new CommandDefinition(
            $"SELECT {Columns} FROM Favorites WHERE Username = @username AND ArticleId = @articleId",
            new { username, articleId }, cancellationToken: ct));
    }

    public async Task<bool> AddAsync(FavoriteEntity favorite, CancellationToken ct)
    {
        await using var db = connections.Create();
        var rows = await db.ExecuteAsync(new CommandDefinition(
            $"""
             INSERT OR IGNORE INTO Favorites ({Columns})
             VALUES (@Username, @ArticleId, @Title, @Summary, @ImageUrl, @Source, @PublishedAt, @Url, @SavedAt)
             """,
            favorite, cancellationToken: ct));
        return rows == 1;
    }

    public async Task<bool> RemoveAsync(string username, string articleId, CancellationToken ct)
    {
        await using var db = connections.Create();
        var rows = await db.ExecuteAsync(new CommandDefinition(
            "DELETE FROM Favorites WHERE Username = @username AND ArticleId = @articleId",
            new { username, articleId }, cancellationToken: ct));
        return rows == 1;
    }
}
