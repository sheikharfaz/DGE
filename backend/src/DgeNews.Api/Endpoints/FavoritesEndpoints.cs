using System.Security.Claims;
using DgeNews.Business.Favorites;
using DgeNews.Contracts;

namespace DgeNews.Api.Endpoints;

public static class FavoritesEndpoints
{
    public static IEndpointRouteBuilder MapFavoritesEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/favorites");

        group.MapGet("/", async (ClaimsPrincipal user, IFavoriteService favorites, CancellationToken ct) =>
            Results.Ok(await favorites.ListAsync(user.Username(), ct)));

        group.MapPost("/", async (SaveFavoriteRequest request, ClaimsPrincipal user,
            IFavoriteService favorites, CancellationToken ct) =>
        {
            var result = await favorites.SaveAsync(user.Username(), request, ct);
            if (result.Errors is not null)
                return Results.ValidationProblem(result.Errors.ToDictionary());

            return result.Created
                ? Results.Created($"/api/favorites/{Uri.EscapeDataString(result.Favorite!.Id)}", result.Favorite)
                : Results.Ok(result.Favorite);
        });

        // 404 (not 403) for someone else's item, so we never confirm it exists.
        group.MapDelete("/{id}", async (string id, ClaimsPrincipal user,
            IFavoriteService favorites, CancellationToken ct) =>
            await favorites.RemoveAsync(user.Username(), id, ct) ? Results.NoContent() : Results.NotFound());

        return app;
    }

    /// <summary>Identity comes from the validated token only, never from the request.</summary>
    private static string Username(this ClaimsPrincipal user) =>
        user.FindFirstValue("sub") ?? throw new InvalidOperationException("Token has no sub claim.");
}
