using Firebase.Auth;
using Firebase.Auth.Providers;
using Firebase.Database;
using Firebase.Database.Query;
using MauiApp4.Models;
using System.Globalization;
using System.Text.Json;

namespace MauiApp4.Services;

public static class FirebaseServices
{
    // ================= AUTH =================
    private static FirebaseAuthClient authClient =
        new FirebaseAuthClient(new FirebaseAuthConfig
        {
            ApiKey = "AIzaSyA-ot8cf-2cBqurs1tGijxwFTrhGHDFfYA",
            AuthDomain = "mauiapp4-be270.firebaseapp.com",
            Providers = new FirebaseAuthProvider[]
            {
                new EmailProvider()
            }
        });

    // ================= DATABASE =================
    private static FirebaseClient db =
        new FirebaseClient("https://mauiapp4-be270-default-rtdb.firebaseio.com/");

    // ================= REGISTER =================
    public static async Task<bool> Register(
        string username,
        string email,
        string password,
        Action<string> onError)
    {
        try
        {
            var cred = await authClient
                .CreateUserWithEmailAndPasswordAsync(email, password);

            await db.Child("users")
                    .Child(cred.User.Uid)
                    .PutAsync(new UserModel
                    {
                        Username = username,
                        Email = email
                    });

            return true;
        }
        catch (Exception ex)
        {
            onError(ex.Message);
            return false;
        }
    }

    // ================= LOGIN =================
    public static async Task<bool> Login(
        string email,
        string password,
        Action<string> onError)
    {
        try
        {
            await authClient.SignInWithEmailAndPasswordAsync(email, password);
            return true;
        }
        catch (Exception ex)
        {
            onError(ex.Message);
            return false;
        }
    }

    // ================= PROFILE =================
    public static async Task<(string Username, string Email)> GetProfile()
    {
        var uid = authClient.User?.Uid;
        if (uid == null) return ("-", "-");

        var user = await db.Child("users")
                           .Child(uid)
                           .OnceSingleAsync<UserModel>();

        return user == null
            ? ("-", "-")
            : (user.Username, user.Email);
    }

    // ================= TODO =================
    public static async Task<List<TodoModel>> GetTodos()
    {
        var uid = authClient.User?.Uid;
        if (uid == null) return new();

        var items = await db.Child("todos")
                            .Child(uid)
                            .OnceAsync<TodoModel>();

        return items.Select(x => new TodoModel
        {
            Id = x.Key,
            Title = x.Object.Title,
            Detail = x.Object.Detail,
            Date = x.Object.Date,
            Time = x.Object.Time,
            IsDone = x.Object.IsDone
        }).ToList();
    }

    public static async Task AddTodo(TodoModel todo)
    {
        var uid = authClient.User?.Uid;
        if (uid == null) return;

        await db.Child("todos")
                .Child(uid)
                .PostAsync(todo);
    }

    // 🔴 EKSİK OLAN METOT (EDIT İÇİN ŞART)
    public static async Task UpdateTodo(TodoModel todo)
    {
        var uid = authClient.User?.Uid;
        if (uid == null) return;

        await db.Child("todos")
                .Child(uid)
                .Child(todo.Id)
                .PutAsync(new TodoModel
                {
                    Title = todo.Title,
                    Detail = todo.Detail,
                    Date = todo.Date,
                    Time = todo.Time,
                    IsDone = todo.IsDone
                });
    }

    public static async Task UpdateTodoDone(string todoId, bool isDone)
    {
        var uid = authClient.User?.Uid;
        if (uid == null) return;

        await db.Child("todos")
                .Child(uid)
                .Child(todoId)
                .PatchAsync(new { IsDone = isDone });
    }

    public static async Task DeleteTodo(string todoId)
    {
        var uid = authClient.User?.Uid;
        if (uid == null) return;

        await db.Child("todos")
                .Child(uid)
                .Child(todoId)
                .DeleteAsync();
    }

    // ================= CURRENCY + ALTIN + BORSA =================
    public static async Task<List<CurrencyModel>> GetCurrencies()
    {
        var list = new List<CurrencyModel>();

        // ---------- DÖVİZ & ALTIN (TRUNCGIL) ----------
        using (var client = new HttpClient())
        {
            var json = await client.GetStringAsync(
                "https://finans.truncgil.com/today.json");

            using var doc = JsonDocument.Parse(json);
            var root = doc.RootElement;

            void Add(string key, string name, string category)
            {
                if (!root.TryGetProperty(key, out var item))
                    return;

                var buyStr = item.GetProperty("Alış").GetString() ?? "0";
                var sellStr = item.GetProperty("Satış").GetString() ?? "0";

                decimal buy = ParseMoney(buyStr);
                decimal sell = ParseMoney(sellStr);
                decimal diff = sell - buy;

                list.Add(new CurrencyModel
                {
                    Name = name,
                    Buy = buy.ToString("N2", new CultureInfo("tr-TR")),
                    Sell = sell.ToString("N2", new CultureInfo("tr-TR")),
                    ChangeText = Math.Abs(diff)
                        .ToString("N2", new CultureInfo("tr-TR")),
                    Arrow = diff >= 0 ? "↑" : "↓",
                    ArrowColor = diff >= 0 ? "Green" : "Red",
                    Category = category
                });
            }

            // Döviz
            Add("USD", "Dolar", "Doviz");
            Add("EUR", "Euro", "Doviz");
            Add("GBP", "Sterlin", "Doviz");

            // Altın
            Add("gram-altin", "Gram Altın", "Altin");
            Add("ceyrek-altin", "Çeyrek Altın", "Altin");
            Add("yarim-altin", "Yarım Altın", "Altin");
            Add("cumhuriyet-altini", "Cumhuriyet Altını", "Altin");
        }

        // ---------- BORSA / KRİPTO (COINGECKO) ----------
        list.AddRange(await GetCryptoMarkets());

        return list;
    }

    // ================= BORSA (COINGECKO) =================
    private static async Task<List<CurrencyModel>> GetCryptoMarkets()
    {
        var list = new List<CurrencyModel>();
        using var client = new HttpClient();

        var json = await client.GetStringAsync(
            "https://api.coingecko.com/api/v3/simple/price" +
            "?ids=bitcoin,ethereum&vs_currencies=usd&include_24hr_change=true");

        using var doc = JsonDocument.Parse(json);
        var root = doc.RootElement;

        void AddCrypto(string key, string name)
        {
            var price = root.GetProperty(key)
                            .GetProperty("usd")
                            .GetDecimal();

            var change = root.GetProperty(key)
                             .GetProperty("usd_24h_change")
                             .GetDecimal();

            list.Add(new CurrencyModel
            {
                Name = name,
                Buy = price.ToString("N2"),
                Sell = price.ToString("N2"),
                ChangeText = Math.Abs(change).ToString("N2") + "%",
                Arrow = change >= 0 ? "↑" : "↓",
                ArrowColor = change >= 0 ? "Green" : "Red",
                Category = "Borsa"
            });
        }

        AddCrypto("bitcoin", "Bitcoin (BTC)");
        AddCrypto("ethereum", "Ethereum (ETH)");

        return list;
    }

    // ================= HELPER =================
    private static decimal ParseMoney(string s)
    {
        s = s.Replace(".", "").Replace(",", ".");
        decimal.TryParse(
            s,
            NumberStyles.Any,
            CultureInfo.InvariantCulture,
            out var v);
        return v;
    }
}
