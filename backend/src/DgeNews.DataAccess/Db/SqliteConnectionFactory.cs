using System.Data.Common;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;

namespace DgeNews.DataAccess.Db;

internal sealed class SqliteConnectionFactory(IConfiguration configuration) : IDbConnectionFactory
{
    public DbConnection Create() => new SqliteConnection(
        configuration.GetConnectionString("Favorites") ?? "Data Source=news.db");
}
