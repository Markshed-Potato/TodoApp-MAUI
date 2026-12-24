using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTodoApp.Models;
using MauiTodoApp.Services;

namespace MauiTodoApp.ViewModels;

/// <summary>
/// Backing view model for <see cref="Views.TodoDetailPage"/>. A transient instance is
/// created per navigation; when Shell passes "?id=N" it edits that task, otherwise it
/// creates a new one. Navigation parameters arrive via <see cref="IQueryAttributable"/>.
/// </summary>
public partial class TodoDetailViewModel : ObservableObject, IQueryAttributable
{
    private readonly DatabaseService _database;
    private readonly IDialogService _dialogs;
    private TodoItem? _existingTodo;
    private bool _isLoading;

    public TodoDetailViewModel(DatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;
        Title = string.Empty;
        Description = string.Empty;
        ErrorMessage = string.Empty;
    }

    [ObservableProperty]
    public partial string Title { get; set; }

    [ObservableProperty]
    public partial string Description { get; set; }

    // DatePicker.Date and TimePicker.Time are nullable in .NET 10+ MAUI, so bind them directly.
    [ObservableProperty]
    public partial DateTime? DueDate { get; set; }

    [ObservableProperty]
    public partial TimeSpan? DueTime { get; set; }

    [ObservableProperty]
    public partial bool HasDueDate { get; set; }

    [ObservableProperty]
    public partial bool IsEditMode { get; set; }

    [ObservableProperty]
    public partial string ErrorMessage { get; set; }

    public bool HasError => !string.IsNullOrEmpty(ErrorMessage);

    public string PageTitle => IsEditMode ? "Edit Task" : "New Task";

    public string SaveButtonText => IsEditMode ? "Save Changes" : "Add Task";

    partial void OnIsEditModeChanged(bool value)
    {
        OnPropertyChanged(nameof(PageTitle));
        OnPropertyChanged(nameof(SaveButtonText));
    }

    partial void OnErrorMessageChanged(string value) => OnPropertyChanged(nameof(HasError));

    partial void OnTitleChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value) && HasError)
            ErrorMessage = string.Empty;
    }

    partial void OnHasDueDateChanged(bool value)
    {
        if (!value)
            return;

        DueDate ??= DateTime.Today;
        DueTime ??= new TimeSpan(9, 0, 0);
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue("id", out var raw)
            && raw is not null
            && int.TryParse(raw.ToString(), out var id)
            && id > 0)
        {
            _ = LoadAsync(id);
        }
    }

    private async Task LoadAsync(int id)
    {
        _isLoading = true;
        try
        {
            var todo = await _database.GetTodoByIdAsync(id);
            if (todo is null)
            {
                ErrorMessage = "This task no longer exists.";
                return;
            }

            _existingTodo = todo;
            Title = todo.Title;
            Description = todo.Description;
            // Set the toggle first so its change handler supplies defaults, then overwrite
            // with the stored values (DueTime intentionally stays null for date-only tasks).
            HasDueDate = todo.DueDate.HasValue;
            if (todo.DueDate.HasValue)
            {
                DueDate = todo.DueDate;
                DueTime = todo.DueTime;
            }

            IsEditMode = true;
            ErrorMessage = string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Could not load the task: {ex.Message}";
        }
        finally
        {
            _isLoading = false;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (_isLoading)
            return;

        var title = (Title ?? string.Empty).Trim();
        if (string.IsNullOrWhiteSpace(title))
        {
            ErrorMessage = "Please enter a title for the task.";
            return;
        }

        ErrorMessage = string.Empty;

        try
        {
            var todo = _existingTodo ?? new TodoItem { CreatedAt = DateTime.Now };
            todo.Title = title;
            todo.Description = (Description ?? string.Empty).Trim();
            todo.DueDate = HasDueDate ? (DueDate ?? DateTime.Today).Date : null;
            todo.DueTime = HasDueDate ? DueTime : null;

            await _database.SaveTodoAsync(todo);
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Could not save the task: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (_existingTodo is null)
            return;

        var confirmed = await _dialogs.ConfirmAsync(
            "Delete task",
            $"Delete \"{_existingTodo.Title}\"? This can't be undone.",
            "Delete",
            "Cancel");
        if (!confirmed)
            return;

        try
        {
            await _database.DeleteTodoAsync(_existingTodo);
            _existingTodo = null;
            await Shell.Current.GoToAsync("..");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Could not delete the task: {ex.Message}";
        }
    }

    [RelayCommand]
    private async Task CancelAsync() => await Shell.Current.GoToAsync("..");
}
