using Dapper;
using Microsoft.Extensions.Hosting;

namespace DgeNews.DataAccess.Db;

/// <summary>Creates the schema at startup (ADR-0009). Safe to run repeatedly.</summary>
internal sealed class DbInitializer(IDbConnectionFactory connections) : IHostedService
{
    private const string Schema = """
        CREATE TABLE IF NOT EXISTS Favorites (
            Id          INTEGER PRIMARY KEY AUTOINCREMENT,
            Username    TEXT NOT NULL,
            ArticleId   TEXT NOT NULL,
            Title       TEXT NOT NULL,
            Summary     TEXT NULL,
            ImageUrl    TEXT NULL,
            Source      TEXT NOT NULL,
            PublishedAt TEXT NOT NULL,
            Url         TEXT NOT NULL,
            SavedAt     TEXT NOT NULL,
            UNIQUE (Username, ArticleId)
        );
        CREATE INDEX IF NOT EXISTS IX_Favorites_Username ON Favorites (Username);
        """;

    public async Task StartAsync(CancellationToken cancellationToken)
    {
        await using var connection = connections.Create();
        await connection.ExecuteAsync(new CommandDefinition(Schema, cancellationToken: cancellationToken));
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}
