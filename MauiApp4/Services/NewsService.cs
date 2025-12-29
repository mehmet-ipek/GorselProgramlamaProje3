using MauiApp4.Models;
using System.Text.Json;

namespace MauiApp4.Services;

public static class NewsService
{
    private static readonly Dictionary<string, string> RssMap = new()
    {
        { "gundem", "https://www.trthaber.com/gundem_articles.rss" },
        { "ekonomi", "https://www.trthaber.com/ekonomi_articles.rss" },
        { "spor", "https://www.trthaber.com/spor_articles.rss" },
        { "bilim", "https://www.trthaber.com/bilim_teknoloji_articles.rss" },
        { "sondakika", "https://www.trthaber.com/sondakika_articles.rss" }
    };

    public static async Task<List<NewsModel>> GetNews(string category)
    {
        var list = new List<NewsModel>();
        var rss = RssMap[category];

        using var client = new HttpClient();
        var url = $"https://api.rss2json.com/v1/api.json?rss_url={rss}";
        var json = await client.GetStringAsync(url);

        using var doc = JsonDocument.Parse(json);
        var items = doc.RootElement.GetProperty("items");

        foreach (var item in items.EnumerateArray())
        {
            list.Add(new NewsModel
            {
                Title = item.GetProperty("title").GetString() ?? "",
                PubDate = item.GetProperty("pubDate").GetString() ?? "",
                Description = item.GetProperty("description").GetString() ?? "",
                Link = item.GetProperty("link").GetString() ?? "",
                ImageUrl = item.TryGetProperty("enclosure", out var enc)
                    ? enc.GetProperty("link").GetString() ?? ""
                    : "",
                Category = category
            });
        }

        return list;
    }
}
