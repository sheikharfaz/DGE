using DgeNews.Business.News;
using DgeNews.Contracts;
using DgeNews.DataAccess.NewsSources;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace DgeNews.Business.Tests;

public class NewsServiceTests
{
    private sealed class FakeSource(string key, Func<int, CancellationToken, Task<SourceFetchResult>> fetch) : INewsSource
    {
        public int Calls { get; private set; }
        public string Key => key;
        public string Name => key + " name";

        public Task<SourceFetchResult> FetchAsync(string search, int count, CancellationToken ct)
        {
            Calls++;
            return fetch(count, ct);
        }
    }

    private static FakeSource Healthy(string key, bool hasMore = false) => new(key, (count, _) =>
        Task.FromResult(new SourceFetchResult(
            Enumerable.Range(0, count)
                .Select(i => new NewsItemDto($"{key}-{i}", $"{key} headline number {i:000}", null, null, key,
                    DateTimeOffset.UnixEpoch.AddHours(1000 - i), $"https://{key}.test/{i}"))
                .ToList(),
            hasMore)));

    private static FakeSource Broken(string key) =>
        new(key, (_, _) => throw new HttpRequestException("boom"));

    private static NewsService Service(NewsOptions? options = null, params INewsSource[] sources) =>
        new(sources, new MemoryCache(new MemoryCacheOptions()),
            Options.Create(options ?? new NewsOptions()), NullLogger<NewsService>.Instance);

    private static NewsQuery Query(int page = 1, int pageSize = 10, string? source = null) =>
        new("nasa", page, pageSize, source);

    [Fact]
    public async Task F02_AC_02_1_One_failing_source_still_returns_the_other()
    {
        var result = await Service(null, Healthy("ok"), Broken("bad")).GetAsync(Query(), default);

        Assert.False(result.AllSourcesFailed);
        Assert.Equal(10, result.Page!.Items.Count);
        Assert.Equal(["bad name"], result.Page.FailedSources);
    }

    [Fact]
    public async Task F02_AC_02_2_Slow_source_is_cut_off_even_if_it_ignores_cancellation()
    {
        var stuck = new FakeSource("slow", (_, _) => new TaskCompletionSource<SourceFetchResult>().Task);

        var result = await Service(new NewsOptions { TimeoutSeconds = 0.1 }, Healthy("ok"), stuck)
            .GetAsync(Query(), default);

        Assert.Equal(["slow name"], result.Page!.FailedSources);
    }

    [Fact]
    public async Task F02_AC_02_3_Reports_when_every_source_fails()
    {
        var result = await Service(null, Broken("a"), Broken("b")).GetAsync(Query(), default);

        Assert.True(result.AllSourcesFailed);
    }

    [Fact]
    public async Task F02_AC_03_1_Second_page_continues_where_first_ended()
    {
        var service = Service(null, Healthy("a"), Healthy("b"));

        var first = (await service.GetAsync(Query(page: 1), default)).Page!;
        var second = (await service.GetAsync(Query(page: 2), default)).Page!;

        Assert.Equal(10, second.Items.Count);
        Assert.Empty(first.Items.Select(i => i.Id).Intersect(second.Items.Select(i => i.Id)));
        Assert.True(first.HasMore);
    }

    [Theory]
    [InlineData(0, 10, null)]
    [InlineData(1, 0, null)]
    [InlineData(1, 51, null)]
    [InlineData(21, 10, null)]
    [InlineData(int.MaxValue, 50, null)]
    [InlineData(1, 10, "reddit")]
    public async Task F02_AC_03_2_Rejects_invalid_queries(int page, int pageSize, string? source)
    {
        var result = await Service(null, Healthy("a")).GetAsync(Query(page, pageSize, source), default);

        Assert.NotNull(result.Errors);
    }

    [Fact]
    public async Task F02_AC_03_3_No_next_page_beyond_the_fetch_cap()
    {
        var result = await Service(null, Healthy("a", hasMore: true)).GetAsync(Query(page: 20), default);

        Assert.False(result.Page!.HasMore);
    }

    [Fact]
    public async Task F02_AC_04_1_Repeated_query_is_served_from_cache()
    {
        var source = Healthy("a");
        var service = Service(null, source);

        await service.GetAsync(Query(), default);
        await service.GetAsync(Query(), default);

        Assert.Equal(1, source.Calls);
    }

    [Fact]
    public async Task F02_AC_04_2_Failures_are_not_cached()
    {
        var source = Broken("a");
        var service = Service(null, source);

        await service.GetAsync(Query(), default);
        await service.GetAsync(Query(), default);

        Assert.Equal(2, source.Calls);
    }

    [Fact]
    public async Task F02_AC_05_1_Source_filter_only_calls_that_source()
    {
        var a = Healthy("a");
        var b = Healthy("b");

        var result = await Service(null, a, b).GetAsync(Query(source: "b"), default);

        Assert.All(result.Page!.Items, i => Assert.Equal("b", i.Source));
        Assert.Equal(0, a.Calls);
    }
}
