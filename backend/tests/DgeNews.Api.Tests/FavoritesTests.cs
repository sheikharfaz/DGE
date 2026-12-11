using System.Net;
using System.Net.Http.Json;
using DgeNews.Contracts;
using Microsoft.Data.Sqlite;

namespace DgeNews.Api.Tests;

public sealed class FavoritesTests : IDisposable
{
    private readonly ApiFactory _api = new();

    public void Dispose() => _api.Dispose();

    private static SaveFavoriteRequest Article(string id) =>
        new(id, "Title " + id, null, null, "Hacker News", DateTimeOffset.UnixEpoch, "https://a.test/" + id);

    private static async Task<List<FavoriteDto>> ListAsync(HttpClient client) =>
        (await client.GetFromJsonAsync<List<FavoriteDto>>("/api/favorites"))!;

    [Fact]
    public async Task F03_AC_01_1_and_01_2_Save_is_created_once_then_idempotent()
    {
        var alice = await _api.SignedInClientAsync("alice");

        var first = await alice.PostAsJsonAsync("/api/favorites", Article("hn-1"));
        var second = await alice.PostAsJsonAsync("/api/favorites", Article("hn-1"));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Single(await ListAsync(alice));
    }

    [Theory]
    [InlineData(null, "T", "https://a.test")]
    [InlineData("x", null, "https://a.test")]
    [InlineData("x", "T", "javascript:alert(1)")]
    [InlineData("x", "T", null)]
    public async Task F03_AC_01_3_Invalid_article_gets_400(string? id, string? title, string? url)
    {
        var alice = await _api.SignedInClientAsync("alice");

        var response = await alice.PostAsJsonAsync("/api/favorites",
            new SaveFavoriteRequest(id, title, null, null, null, null, url));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task F03_AC_02_1_and_02_2_Lists_newest_first_and_removes()
    {
        var alice = await _api.SignedInClientAsync("alice");
        await alice.PostAsJsonAsync("/api/favorites", Article("hn-1"));
        await Task.Delay(5);
        await alice.PostAsJsonAsync("/api/favorites", Article("hn-2"));

        Assert.Equal(["hn-2", "hn-1"], (await ListAsync(alice)).Select(f => f.Id));

        var removed = await alice.DeleteAsync("/api/favorites/hn-1");

        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal(["hn-2"], (await ListAsync(alice)).Select(f => f.Id));
    }

    [Fact]
    public async Task F03_AC_03_1_Bob_never_sees_alices_favourites()
    {
        var alice = await _api.SignedInClientAsync("alice");
        var bob = await _api.SignedInClientAsync("bob");
        await alice.PostAsJsonAsync("/api/favorites", Article("hn-1"));

        Assert.Empty(await ListAsync(bob));
    }

    [Fact]
    public async Task F03_AC_03_2_Bob_cannot_delete_alices_favourite()
    {
        var alice = await _api.SignedInClientAsync("alice");
        var bob = await _api.SignedInClientAsync("bob");
        await alice.PostAsJsonAsync("/api/favorites", Article("hn-1"));

        var response = await bob.DeleteAsync("/api/favorites/hn-1");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Single(await ListAsync(alice));
    }

    [Fact]
    public async Task F03_AC_03_3_Favourites_survive_a_restart()
    {
        var path = Path.Combine(Path.GetTempPath(), $"dge-{Guid.NewGuid():N}.db");
        using (var before = new ApiFactory { DbPath = path, KeepDatabase = true })
        {
            var alice = await before.SignedInClientAsync("alice");
            await alice.PostAsJsonAsync("/api/favorites", Article("hn-1"));
        }

        SqliteConnection.ClearAllPools();
        using var after = new ApiFactory { DbPath = path };

        Assert.Single(await ListAsync(await after.SignedInClientAsync("alice")));
    }
}
