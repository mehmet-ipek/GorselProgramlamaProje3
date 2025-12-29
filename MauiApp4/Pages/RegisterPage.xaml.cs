using MauiApp4.Services;

namespace MauiApp4.Pages;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
    }

    private async void Register_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(UsernameEntry.Text) ||
            string.IsNullOrWhiteSpace(EmailEntry.Text) ||
            string.IsNullOrWhiteSpace(PasswordEntry.Text))
        {
            await DisplayAlert("Hata", "Tüm alanları doldurun", "OK");
            return;
        }

        bool result = await FirebaseServices.Register(
            UsernameEntry.Text,
            EmailEntry.Text,
            PasswordEntry.Text,
            async (err) =>
            {
                await DisplayAlert("Hata", err, "OK");
            });

        if (result)
        {
            await DisplayAlert("Başarılı", "Kayıt oluşturuldu", "OK");

            // ✅ REGISTER → LOGIN’E DÖN
            Application.Current.MainPage = new LoginPage();
        }
    }

    private void GoLogin_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new LoginPage();
    }
}
