using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using DgeNews.Business.Auth;
using DgeNews.Contracts;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace DgeNews.Api.Tests;

public sealed class AuthTests : IDisposable
{
    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    [Theory]
    [InlineData("alice", "alice123")]
    [InlineData("bob", "bob123")]
    public async Task F01_AC_01_1_Demo_users_can_sign_in(string username, string password)
    {
        var response = await _api.CreateClient()
            .PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(username, body!.Username);
        Assert.NotEmpty(body.Token);
    }

    [Theory]
    [InlineData("alice", "wrong")]
    [InlineData("mallory", "alice123")]
    public async Task F01_AC_01_2_Wrong_credentials_get_401(string username, string password)
    {
        var response = await _api.CreateClient()
            .PostAsJsonAsync("/api/auth/login", new LoginRequest(username, password));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Contains("Invalid username or password", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task F01_AC_01_3_Missing_fields_get_400()
    {
        var response = await _api.CreateClient().PostAsJsonAsync("/api/auth/login", new { username = "alice" });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task F01_AC_01_4_Token_expires_in_15_minutes()
    {
        var before = DateTimeOffset.UtcNow;
        var response = await _api.CreateClient()
            .PostAsJsonAsync("/api/auth/login", new LoginRequest("alice", "alice123"));
        var body = await response.Content.ReadFromJsonAsync<LoginResponse>();

        Assert.InRange(body!.ExpiresAt - before, TimeSpan.FromMinutes(14.9), TimeSpan.FromMinutes(15.1));
    }

    [Theory]
    [InlineData("/api/news")]
    [InlineData("/api/favorites")]
    public async Task F01_AC_02_1_Protected_endpoints_need_a_token(string path)
    {
        var response = await _api.CreateClient().GetAsync(path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    private sealed class PastClock : TimeProvider
    {
        public override DateTimeOffset GetUtcNow() => DateTimeOffset.UtcNow.AddMinutes(-15).AddSeconds(-5);
    }

    [Fact]
    public async Task F01_AC_02_2_Token_expired_seconds_ago_is_rejected()
    {
        var client = _api.CreateClient();
        var options = _api.Services.GetRequiredService<IOptions<JwtOptions>>();
        var expired = new JwtTokenService(options, new PastClock()).Create("alice");
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", expired.Token);

        var response = await client.GetAsync("/api/news");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task F02_AC_01_1_Signed_in_user_gets_news()
    {
        var client = await _api.SignedInClientAsync("alice");

        var page = await client.GetFromJsonAsync<NewsPageDto>("/api/news?search=nasa");

        Assert.Single(page!.Items);
    }

    [Theory]
    [InlineData("/api/news?page=0")]
    [InlineData("/api/news?page=abc")]
    [InlineData("/api/news?pageSize=500")]
    [InlineData("/api/news?source=reddit")]
    public async Task F02_AC_03_2_Bad_query_gets_400(string path)
    {
        var client = await _api.SignedInClientAsync("alice");

        Assert.Equal(HttpStatusCode.BadRequest, (await client.GetAsync(path)).StatusCode);
    }
}
