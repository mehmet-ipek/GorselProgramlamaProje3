using MauiApp4.Pages;

namespace MauiApp4.Pages;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private void Logout_Clicked(object sender, EventArgs e)
    {
        // 🔁 Shell'den çık → Login'e dön
        Application.Current.MainPage = new LoginPage();
    }
}
