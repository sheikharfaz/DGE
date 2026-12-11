using Microsoft.Extensions.Configuration;

namespace DgeNews.DataAccess.Repositories;

/// <summary>Demo users from configuration (Auth:Users). Swap for a table without touching callers.</summary>
internal sealed class ConfigUserRepository(IConfiguration configuration) : IUserRepository
{
    public UserRecord? FindByUsername(string username) =>
        (configuration.GetSection("Auth:Users").Get<List<UserRecord>>() ?? [])
            .FirstOrDefault(u => string.Equals(u.Username, username, StringComparison.Ordinal));
}
