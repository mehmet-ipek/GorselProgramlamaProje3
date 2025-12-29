using MauiApp4.Services;

namespace MauiApp4.Pages;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

    private async void Login_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Hata", "Email ve parola girin", "OK");
            return;
        }

        bool result = await FirebaseServices.Login(
            EmailEntry.Text,
            PasswordEntry.Text,
            async (err) =>
            {
                await DisplayAlert("Hata", err, "OK");
            });

        if (result)
        {
            // ✅ LOGIN BAŞARILI → TAB BAR AÇILIR
            Application.Current.MainPage = new AppShell();
        }
    }

    private void GoRegister_Clicked(object sender, EventArgs e)
    {
        // ❌ PushAsync YOK
        // ✅ DOĞRUDAN REGISTER SAYFASINA GEÇ
        Application.Current.MainPage = new RegisterPage();
    }
}
