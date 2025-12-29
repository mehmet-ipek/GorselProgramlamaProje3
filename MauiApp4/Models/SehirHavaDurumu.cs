namespace MauiApp4.Models;

public class SehirHavaDurumu
{
    public string Name { get; set; }

    // ✅ MGM GÖRSEL KAYNAĞI
    public string Source =>
        $"https://www.mgm.gov.tr/sunum/tahmin-klasik-5070.aspx?m={Convert(Name)}&basla=1&bitir=5&rC=111&rZ=fff";

    // ✅ TÜRKÇE KARAKTER DÖNÜŞÜMÜ
    private static string Convert(string city)
    {
        return city
            .Replace("ç", "c").Replace("Ç", "C")
            .Replace("ğ", "g").Replace("Ğ", "G")
            .Replace("ı", "i").Replace("İ", "I")
            .Replace("ö", "o").Replace("Ö", "O")
            .Replace("ş", "s").Replace("Ş", "S")
            .Replace("ü", "u").Replace("Ü", "U");
    }
}
