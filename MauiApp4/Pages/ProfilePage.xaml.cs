using MauiApp4.Services;

namespace MauiApp4.Pages;

public partial class ProfilePage : ContentPage
{
    public ProfilePage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        var profile = await FirebaseServices.GetProfile();
        UsernameLabel.Text = profile.Username;
        EmailLabel.Text = profile.Email;
    }

    private void Logout_Clicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new LoginPage();
    }
}
