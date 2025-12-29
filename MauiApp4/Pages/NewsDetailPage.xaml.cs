using MauiApp4.Models;

namespace MauiApp4.Pages;

[QueryProperty(nameof(News), "news")]
public partial class NewsDetailPage : ContentPage
{
    private NewsModel _news;

    public NewsModel News
    {
        get => _news;
        set
        {
            _news = value;
            // XAML tarafındaki {Binding ...} ifadelerinin çalışması için bu şart:
            BindingContext = _news;
        }
    }

    public NewsDetailPage()
    {
        InitializeComponent();
    }

    // ✅  PAYLAŞMA KODU
    private async void Share_Clicked(object sender, EventArgs e)
    {
        if (_news == null || string.IsNullOrEmpty(_news.Link))
            return;

        await Share.Default.RequestAsync(new ShareTextRequest
        {
            Uri = _news.Link,
            Title = _news.Title
        });
    }
}