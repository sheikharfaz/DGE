using System.Net;
using System.Text;
using DgeNews.DataAccess.NewsSources;

namespace DgeNews.Business.Tests;

public class SourceMappingTests
{
    private sealed class Canned(string json) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(json, Encoding.UTF8, "application/json"),
            });
    }

    private static HttpClient Client(string json) =>
        new(new Canned(json)) { BaseAddress = new Uri("https://source.test/") };

    [Fact]
    public async Task F02_AC_01_2_HackerNews_missing_url_links_to_discussion_and_html_is_stripped()
    {
        var source = new HackerNewsSource(Client("""
            {"page":0,"nbPages":1,"hits":[
              {"objectID":"42","title":"Ask HN: why?","url":null,"story_text":"<p>Hello &amp; <i>bye</i></p>","created_at":"2026-12-11T00:00:00Z"},
              {"objectID":"43","title":null,"created_at":"2026-12-11T00:00:00Z"}
            ]}
            """));

        var item = Assert.Single((await source.FetchAsync("", 10, default)).Items);

        Assert.Equal("https://news.ycombinator.com/item?id=42", item.Url);
        Assert.Equal("Hello & bye", item.Summary);
        Assert.Null(item.ImageUrl);
    }

    [Fact]
    public async Task F02_AC_01_2_Spaceflight_empty_strings_become_null()
    {
        var source = new SpaceflightNewsSource(Client("""
            {"next":null,"results":[
              {"id":7,"title":"Launch","url":"https://a.test/7","summary":"","image_url":"","published_at":"2026-12-11T00:00:00Z"}
            ]}
            """));

        var item = Assert.Single((await source.FetchAsync("", 10, default)).Items);

        Assert.Equal("sfn-7", item.Id);
        Assert.Null(item.Summary);
        Assert.Null(item.ImageUrl);
    }
}
