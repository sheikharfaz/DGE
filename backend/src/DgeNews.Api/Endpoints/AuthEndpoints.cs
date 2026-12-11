using DgeNews.Business.Auth;
using DgeNews.Contracts;

namespace DgeNews.Api.Endpoints;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGroup("/api/auth").MapPost("/login", (LoginRequest request, IAuthService auth) =>
        {
            if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            {
                return Results.ValidationProblem(new Dictionary<string, string[]>
                {
                    ["credentials"] = ["Username and password are required."],
                });
            }

            return auth.Login(request.Username.Trim(), request.Password) is { } response
                ? Results.Ok(response)
                : Results.Problem(title: "Invalid username or password", statusCode: StatusCodes.Status401Unauthorized);
        }).AllowAnonymous();

        return app;
    }
}
