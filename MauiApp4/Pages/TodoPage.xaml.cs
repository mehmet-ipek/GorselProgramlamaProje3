using MauiApp4.Models;
using MauiApp4.Services;

namespace MauiApp4.Pages;

public partial class TodoPage : ContentPage
{
    public TodoPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        TodoList.ItemsSource = await FirebaseServices.GetTodos();
    }

    private async void AddTodo_Clicked(object sender, EventArgs e)
    {
        var todo = new TodoModel
        {
            Title = TitleEntry.Text,
            Detail = DetailEntry.Text,
            Date = DatePicker.Date.ToString("dd.MM.yyyy"),
            Time = TimePicker.Time.ToString(@"hh\:mm"),
            IsDone = false
        };

        await FirebaseServices.AddTodo(todo);

        TitleEntry.Text = "";
        DetailEntry.Text = "";

        TodoList.ItemsSource = await FirebaseServices.GetTodos();
    }

    private async void Todo_CheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is CheckBox cb && cb.BindingContext is TodoModel todo)
            await FirebaseServices.UpdateTodoDone(todo.Id, e.Value);
    }

    private async void DeleteTodo_Clicked(object sender, EventArgs e)
    {
        var todo = (sender as Button)?.CommandParameter as TodoModel;
        if (todo == null) return;

        bool confirm = await DisplayAlert("Sil", "Silinsin mi?", "Evet", "Hayýr");

        if (confirm)
        {
            await FirebaseServices.DeleteTodo(todo.Id);
            TodoList.ItemsSource = await FirebaseServices.GetTodos();
        }
    }

    private async void Detail_Clicked(object sender, EventArgs e)
    {
        var todo = (sender as Button)?.CommandParameter as TodoModel;
        await Navigation.PushAsync(new TodoDetailPage(todo));
    }
}
