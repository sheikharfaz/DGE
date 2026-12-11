using System.Net.Http.Headers;
using System.Net.Http.Json;
using DgeNews.Contracts;
using DgeNews.DataAccess.NewsSources;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace DgeNews.Api.Tests;

/// <summary>Real API, temporary SQLite file, fake news source (no network).</summary>
public sealed class ApiFactory : WebApplicationFactory<Program>
{
    public string DbPath { get; init; } = Path.Combine(Path.GetTempPath(), $"dge-{Guid.NewGuid():N}.db");
    public bool KeepDatabase { get; init; }

    private sealed class FakeSource : INewsSource
    {
        public string Key => "spaceflight";
        public string Name => "Spaceflight News";

        public Task<SourceFetchResult> FetchAsync(string search, int count, CancellationToken ct) =>
            Task.FromResult(new SourceFetchResult(
                [new NewsItemDto("sfn-1", "A test launch happened", null, null, Name,
                    DateTimeOffset.UnixEpoch, "https://a.test/1")], false));
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");
        builder.UseSetting("ConnectionStrings:Favorites", $"Data Source={DbPath}");
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<INewsSource>();
            services.AddTransient<INewsSource, FakeSource>();
        });
    }

    public async Task<HttpClient> SignedInClientAsync(string username)
    {
        var client = CreateClient();
        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest(username, username + "123"));
        response.EnsureSuccessStatusCode();
        var login = (await response.Content.ReadFromJsonAsync<LoginResponse>())!;
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", login.Token);
        return client;
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (!disposing || KeepDatabase) return;
        SqliteConnection.ClearAllPools();
        File.Delete(DbPath);
    }
}
