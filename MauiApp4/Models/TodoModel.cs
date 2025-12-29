namespace MauiApp4.Models;

public class TodoModel
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Detail { get; set; } = "";
    public string Date { get; set; } = "";
    public string Time { get; set; } = "";
    public bool IsDone { get; set; }
}
