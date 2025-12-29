using MauiApp4.Models;
using MauiApp4.Services;

namespace MauiApp4.Pages;

public partial class CurrencyPage : ContentPage
{
    private List<CurrencyModel> allCurrencies = new();

    public CurrencyPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadCurrencies();
    }

    private async Task LoadCurrencies()
    {
        allCurrencies = await FirebaseServices.GetCurrencies();
        CurrencyList.ItemsSource = allCurrencies;

        LastUpdateLabel.Text =
            "Son güncelleme: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm:ss");
    }

    private async void Refresh_Clicked(object sender, EventArgs e)
    {
        await LoadCurrencies();
    }

    private void All_Clicked(object sender, EventArgs e)
    {
        CurrencyList.ItemsSource = allCurrencies;
    }

    private void Doviz_Clicked(object sender, EventArgs e)
    {
        CurrencyList.ItemsSource =
            allCurrencies.Where(x => x.Category == "Doviz").ToList();
    }

    private void Altin_Clicked(object sender, EventArgs e)
    {
        CurrencyList.ItemsSource =
            allCurrencies.Where(x => x.Category == "Altin").ToList();
    }

    private void Borsa_Clicked(object sender, EventArgs e)
    {
        CurrencyList.ItemsSource =
            allCurrencies.Where(x => x.Category == "Borsa").ToList();
    }
}
