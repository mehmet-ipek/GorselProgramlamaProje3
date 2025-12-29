using System.Text.RegularExpressions;
using System.Net; // WebUtility için gerekli

namespace MauiApp4.Models;

public class NewsModel
{
    public string Title { get; set; }
    public string Description { get; set; }
    public string PubDate { get; set; }
    public string ImageUrl { get; set; }
    public string Link { get; set; }
    public string Category { get; set; }

    
    public string CleanDescription
    {
        get
        {
            if (string.IsNullOrEmpty(Description))
                return "";

            
            string decoded = WebUtility.HtmlDecode(Description);

            
            string noTags = Regex.Replace(decoded, "<.*?>", "");

            // 3. Baştaki ve sondaki boşlukları temizle
            return noTags.Trim();
        }
    }
}