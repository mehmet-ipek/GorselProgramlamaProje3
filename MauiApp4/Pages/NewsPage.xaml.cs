using MauiApp4.Models;
using System.Text.Json;

namespace MauiApp4.Pages;

public partial class NewsPage : ContentPage
{
    // ✅  6 RSS KAYNAĞI
    private readonly Dictionary<string, string> RssUrls = new()
    {
        { "gundem", "https://www.trthaber.com/gundem_articles.rss" },
        { "ekonomi", "https://www.trthaber.com/ekonomi_articles.rss" },
        { "spor", "https://www.trthaber.com/spor_articles.rss" },
        { "bilim", "https://www.trthaber.com/bilim_teknoloji_articles.rss" },
        { "sondakika", "https://www.trthaber.com/sondakika_articles.rss" },
        { "manset", "https://www.trthaber.com/manset_articles.rss" }
    };

    public NewsPage()
    {
        InitializeComponent();
        LoadNews("gundem");
    }

    private async void LoadNews(string category)
    {
        if (!RssUrls.ContainsKey(category))
            return;

        var rssUrl = RssUrls[category];
        var jsonUrl =
            $"https://api.rss2json.com/v1/api.json?rss_url={rssUrl}";

        using var client = new HttpClient();
        var json = await client.GetStringAsync(jsonUrl);

        using var doc = JsonDocument.Parse(json);
        var items = doc.RootElement.GetProperty("items");

        var list = new List<NewsModel>();

        foreach (var item in items.EnumerateArray())
        {
            // ✅ RESİM SORUNU FIX
            string imageUrl =
                item.TryGetProperty("enclosure", out var enc)
                    ? enc.GetProperty("link").GetString()
                    : item.GetProperty("thumbnail").GetString();

            list.Add(new NewsModel
            {
                Title = item.GetProperty("title").GetString(),
                Description = item.GetProperty("description").GetString(),
                PubDate = item.GetProperty("pubDate").GetString(),
                ImageUrl = imageUrl,
                Link = item.GetProperty("link").GetString(),
                Category = category
            });
        }

        NewsList.ItemsSource = list;
    }

    // ✅ HABER SEÇİLİNCE DETAY SAYFASI
    private async void News_Selected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not NewsModel news)
            return;

        await Shell.Current.GoToAsync(
            "newsdetail",
            new Dictionary<string, object>
            {
                ["news"] = news
            });

        ((CollectionView)sender).SelectedItem = null;
    }

    // ✅ KATEGORİ EVENTLERİ
    private void Gundem_Clicked(object sender, EventArgs e) => LoadNews("gundem");
    private void Ekonomi_Clicked(object sender, EventArgs e) => LoadNews("ekonomi");
    private void Spor_Clicked(object sender, EventArgs e) => LoadNews("spor");
    private void Bilim_Clicked(object sender, EventArgs e) => LoadNews("bilim");
    private void SonDakika_Clicked(object sender, EventArgs e) => LoadNews("sondakika");
    private void Manset_Clicked(object sender, EventArgs e) => LoadNews("manset");
    private void Refresh_Clicked(object sender, EventArgs e) => LoadNews("gundem");
}
