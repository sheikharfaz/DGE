namespace DgeNews.Business.News;

public sealed class NewsOptions
{
    public const string Section = "News";

    public double TimeoutSeconds { get; set; } = 5;
    public int CacheMinutes { get; set; } = 3;
    public int MaxPageSize { get; set; } = 50;
    public int MaxFetch { get; set; } = 200;
}
