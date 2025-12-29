using MauiApp4.Models;
using System.Collections.ObjectModel;
using System.Text.Json;

namespace MauiApp4.Pages;

public partial class WeatherPage : ContentPage
{
    // Şehir listesi
    private ObservableCollection<SehirHavaDurumu> Cities =
        new ObservableCollection<SehirHavaDurumu>();

    // JSON dosya yolu 
    private string FilePath =>
        Path.Combine(FileSystem.AppDataDirectory, "weather.json");

    public WeatherPage()
    {
        InitializeComponent();

        LoadCities();
        CityList.ItemsSource = Cities;
    }

    // ➕ ŞEHİR EKLE
    private async void AddCity_Clicked(object sender, EventArgs e)
    {
        string city = await DisplayPromptAsync(
            "Şehir Ekle",
            "Şehir adını giriniz");

        if (string.IsNullOrWhiteSpace(city))
            return;

        Cities.Add(new SehirHavaDurumu
        {
            Name = city.ToUpper()
        });

        SaveCities();
    }

    // ❌ ŞEHİR SİL
    private async void DeleteCity_Clicked(object sender, EventArgs e)
    {
        if (sender is Button btn &&
            btn.BindingContext is SehirHavaDurumu city)
        {
            bool ok = await DisplayAlert(
                "Sil",
                $"{city.Name} silinsin mi?",
                "Evet",
                "Hayır");

            if (!ok) return;

            Cities.Remove(city);
            SaveCities();
        }
    }

    // 🔄 REFRESH (MGM görselleri yeniden yüklenir)
    private void Refresh_Clicked(object sender, EventArgs e)
    {
        CityList.ItemsSource = null;
        CityList.ItemsSource = Cities;
    }

    // 💾 JSON’A KAYDET
    private void SaveCities()
    {
        var json = JsonSerializer.Serialize(Cities);
        File.WriteAllText(FilePath, json);
    }

    // 📂 JSON’DAN OKU
    private void LoadCities()
    {
        if (!File.Exists(FilePath))
            return;

        var json = File.ReadAllText(FilePath);
        var list = JsonSerializer.Deserialize<List<SehirHavaDurumu>>(json);

        Cities.Clear();
        foreach (var city in list)
            Cities.Add(city);
    }
}
