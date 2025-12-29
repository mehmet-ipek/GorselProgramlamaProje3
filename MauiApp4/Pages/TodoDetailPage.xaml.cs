using MauiApp4.Models;
using MauiApp4.Services;

namespace MauiApp4.Pages;

public partial class TodoDetailPage : ContentPage
{
    private TodoModel _todo;

    public TodoDetailPage(TodoModel todo)
    {
        InitializeComponent();
        _todo = todo;

        TitleEntry.Text = todo.Title;
        DetailEntry.Text = todo.Detail;
        DatePicker.Date = DateTime.Parse(todo.Date);
        TimePicker.Time = TimeSpan.Parse(todo.Time);
        DoneCheck.IsChecked = todo.IsDone;
    }

    private async void Save_Clicked(object sender, EventArgs e)
    {
        _todo.Title = TitleEntry.Text;
        _todo.Detail = DetailEntry.Text;
        _todo.Date = DatePicker.Date.ToString("dd.MM.yyyy");
        _todo.Time = TimePicker.Time.ToString(@"hh\:mm");
        _todo.IsDone = DoneCheck.IsChecked;

        await FirebaseServices.UpdateTodo(_todo);

        await DisplayAlert("Baþarýlý", "Görev güncellendi", "OK");
        await Navigation.PopAsync();
    }
}
