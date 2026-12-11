using DgeNews.Business.News;
using DgeNews.Contracts;

namespace DgeNews.Business.Tests;

public class NewsMergerTests
{
    private static readonly DateTimeOffset Noon = new(2026, 12, 11, 12, 0, 0, TimeSpan.Zero);

    private static NewsItemDto Item(string id, string title, string url, int minutesAgo = 0,
        string? summary = null, string? image = null) =>
        new(id, title, summary, image, "Test", Noon.AddMinutes(-minutesAgo), url);

    [Fact]
    public void F02_AC_01_1_Sorts_newest_first_with_stable_tiebreak()
    {
        var merged = NewsMerger.Merge(
        [
            Item("b", "Second article title here", "https://x.test/2", minutesAgo: 5),
            Item("c", "Third article title here ok", "https://x.test/3", minutesAgo: 10),
            Item("a", "First article title here ok", "https://x.test/1", minutesAgo: 5),
        ]);

        Assert.Equal(["a", "b", "c"], merged.Select(x => x.Id));
    }

    [Theory]
    [InlineData("http://www.example.com/story/")]
    [InlineData("https://EXAMPLE.com/story#comments")]
    [InlineData("https://example.com/story?utm_source=hn&fbclid=abc")]
    public void F02_AC_01_3_Treats_url_variants_as_one_article(string variant)
    {
        var merged = NewsMerger.Merge(
        [
            Item("a", "A completely different headline", "https://example.com/story"),
            Item("b", "Another headline altogether now", variant),
        ]);

        Assert.Single(merged);
    }

    [Fact]
    public void F02_AC_01_3_Keeps_articles_that_differ_only_by_meaningful_query()
    {
        var merged = NewsMerger.Merge(
        [
            Item("a", "Ask HN: first question about rockets", "https://news.ycombinator.com/item?id=1"),
            Item("b", "Ask HN: second question about orbits", "https://news.ycombinator.com/item?id=2"),
        ]);

        Assert.Equal(2, merged.Count);
    }

    [Fact]
    public void F02_AC_01_4_Matches_titles_ignoring_case_and_punctuation()
    {
        var merged = NewsMerger.Merge(
        [
            Item("a", "NASA's Artemis III: crew announced", "https://a.test/1"),
            Item("b", "nasas artemis iii crew announced", "https://b.test/2"),
        ]);

        Assert.Single(merged);
    }

    [Fact]
    public void F02_AC_01_4_Does_not_merge_short_generic_titles()
    {
        var merged = NewsMerger.Merge(
            [Item("a", "NASA update", "https://a.test/1"), Item("b", "NASA update", "https://b.test/2")]);

        Assert.Equal(2, merged.Count);
    }

    [Fact]
    public void F02_AC_01_5_Richer_copy_wins_and_keeps_earliest_date()
    {
        var merged = NewsMerger.Merge(
        [
            Item("bare", "Same story from two places", "https://a.test/s", minutesAgo: 60),
            Item("rich", "Same story from two places", "https://a.test/s", summary: "S", image: "https://i.test/1.jpg"),
        ]);

        var winner = Assert.Single(merged);
        Assert.Equal("rich", winner.Id);
        Assert.Equal(Noon.AddMinutes(-60), winner.PublishedAt);
    }

    [Fact]
    public void F02_AC_01_4_Chains_url_and_title_matches_into_one_group()
    {
        var merged = NewsMerger.Merge(
        [
            Item("a", "Original headline for the story", "https://a.test/s"),
            Item("b", "Rewritten headline for the story", "https://a.test/s"),
            Item("c", "Rewritten headline for the story", "https://c.test/other"),
        ]);

        Assert.Single(merged);
    }
}
