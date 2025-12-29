namespace MauiApp4.Pages;

public partial class SettingsPage : ContentPage
{
    public SettingsPage()
    {
        InitializeComponent();

        // 🔹 Kayıtlı tema varsa yükle
        bool isDark = Preferences.Get("dark_theme", false);
        DarkThemeSwitch.IsToggled = isDark;

        ApplyTheme(isDark);
    }

    // 🌙 Koyu Tema Switch
    private void DarkTheme_Toggled(object sender, ToggledEventArgs e)
    {
        bool isDark = e.Value;

        Preferences.Set("dark_theme", isDark);
        ApplyTheme(isDark);
    }

    // 🎨 Tema uygula
    private void ApplyTheme(bool dark)
    {
        Application.Current.UserAppTheme =
            dark ? AppTheme.Dark : AppTheme.Light;
    }
}
