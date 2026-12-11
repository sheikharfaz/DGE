using DgeNews.Business.News;

namespace DgeNews.Api.Endpoints;

public static class NewsEndpoints
{
    public static IEndpointRouteBuilder MapNewsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapGet("/api/news", async (
            INewsService news, CancellationToken ct,
            string? search, string? source, int page = 1, int pageSize = 10) =>
        {
            var result = await news.GetAsync(new NewsQuery(search, page, pageSize, source), ct);

            if (result.Errors is not null)
                return Results.ValidationProblem(result.Errors.ToDictionary());

            if (result.AllSourcesFailed)
            {
                return Results.Problem(
                    title: "News sources are unavailable",
                    statusCode: StatusCodes.Status503ServiceUnavailable,
                    extensions: new Dictionary<string, object?> { ["failedSources"] = result.Page!.FailedSources });
            }

            return Results.Ok(result.Page);
        });

        return app;
    }
}
