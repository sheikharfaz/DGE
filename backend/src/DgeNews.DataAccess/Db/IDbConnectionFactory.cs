using System.Data.Common;

namespace DgeNews.DataAccess.Db;

/// <summary>Hands out a new, unopened connection per operation. Callers dispose it.</summary>
public interface IDbConnectionFactory
{
    DbConnection Create();
}
