using DgeNews.Business.Auth;
using DgeNews.Business.Favorites;
using DgeNews.Business.News;
using DgeNews.DataAccess;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace DgeNews.Business;

public static class BusinessServiceCollectionExtensions
{
    public static IServiceCollection AddBusiness(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDataAccess(configuration);
        services.AddMemoryCache();
        services.AddSingleton(TimeProvider.System);

        services.AddOptions<JwtOptions>()
            .Bind(configuration.GetSection(JwtOptions.Section))
            .Validate(o => o.SigningKey.Length >= 32, "Jwt:SigningKey must be at least 32 characters.")
            .ValidateOnStart();
        services.AddOptions<NewsOptions>().Bind(configuration.GetSection(NewsOptions.Section));

        services.AddSingleton<JwtTokenService>();
        services.AddSingleton<IAuthService, AuthService>();
        services.AddScoped<INewsService, NewsService>();
        services.AddScoped<IFavoriteService, FavoriteService>();
        return services;
    }
}
