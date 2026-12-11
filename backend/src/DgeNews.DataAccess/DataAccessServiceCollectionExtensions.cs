using DgeNews.DataAccess.Db;
using DgeNews.DataAccess.NewsSources;
using DgeNews.DataAccess.Repositories;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DgeNews.DataAccess;

public static class DataAccessServiceCollectionExtensions
{
    public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IDbConnectionFactory, SqliteConnectionFactory>();
        services.AddHostedService<DbInitializer>();
        services.AddSingleton<IFavoriteRepository, FavoriteRepository>();
        services.AddSingleton<IUserRepository, ConfigUserRepository>();

        services.AddHttpClient<SpaceflightNewsSource>(c => c.BaseAddress = new Uri(
            configuration["News:Spaceflight:BaseUrl"] ?? "https://api.spaceflightnewsapi.net/"));
        services.AddHttpClient<HackerNewsSource>(c => c.BaseAddress = new Uri(
            configuration["News:HackerNews:BaseUrl"] ?? "https://hn.algolia.com/"));

        // Registration order is the dedupe tiebreak order (DATA-SPEC §3).
        services.AddTransient<INewsSource>(sp => sp.GetRequiredService<SpaceflightNewsSource>());
        services.AddTransient<INewsSource>(sp => sp.GetRequiredService<HackerNewsSource>());
        return services;
    }
}
