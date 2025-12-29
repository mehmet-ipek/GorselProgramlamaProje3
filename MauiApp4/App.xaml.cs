using MauiApp4.Pages;   // 🔴 BUNU EKLE

namespace MauiApp4;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        bool isDark = Preferences.Get("dark_theme", false);
        UserAppTheme = isDark ? AppTheme.Dark : AppTheme.Light;

        // ✅ UYGULAMA LOGIN İLE BAŞLAR
        MainPage = new LoginPage();
    }
}
