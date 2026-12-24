using MauiTodoApp.ViewModels;

namespace MauiTodoApp.Views;

public partial class TodoDetailPage : ContentPage
{
    public TodoDetailPage(TodoDetailViewModel viewModel)
    {
        InitializeComponent();
        // Shell pushes "?id=N" into the view model via IQueryAttributable before the page appears.
        BindingContext = viewModel;
    }
}
