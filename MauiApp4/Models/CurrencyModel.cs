namespace MauiApp4.Models;

public class CurrencyModel
{
    public string Name { get; set; } = "";
    public string Buy { get; set; } = "";
    public string Sell { get; set; } = "";

    // Doviz / Altin / Borsa
    public string Category { get; set; } = "";

   
    public string ChangeText { get; set; } = "";   // +7.25 / -1.36
    public string Arrow { get; set; } = "";        // ↑ ↓
    public string ArrowColor { get; set; } = "Black";
}
