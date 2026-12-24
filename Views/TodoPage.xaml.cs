using MauiTodoApp.Models;
using MauiTodoApp.ViewModels;

namespace MauiTodoApp.Views;

public partial class TodoPage : ContentPage
{
    private readonly TodoViewModel _viewModel;

    public TodoPage(TodoViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        // Reloads from SQLite every time the page appears, so edits made on
        // TodoDetailPage (and changes in "overdue" status) are picked up.
        await _viewModel.LoadAsync();
    }

    private async void OnTodoCheckedChanged(object? sender, CheckedChangedEventArgs e)
    {
        // IsChecked is bound OneWay and the CheckBox is recycled by the CollectionView,
        // so the binding itself raises CheckedChanged. Only a value that differs from the
        // model is a real user tap; comparing first prevents accidental double-toggles.
        if (sender is CheckBox { BindingContext: TodoItem item } && item.IsComplete != e.Value)
        {
            await _viewModel.ToggleCompleteAsync(item);
        }
    }
}
