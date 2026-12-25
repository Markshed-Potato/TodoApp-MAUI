using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiTodoApp.Models;
using MauiTodoApp.Services;

namespace MauiTodoApp.ViewModels;

/// <summary>
/// Backing view model for <see cref="Views.TodoPage"/>: owns the filtered/sorted
/// task list, summary counters, and list-level commands.
/// Reloads from SQLite in <see cref="LoadAsync"/> whenever the page appears.
/// </summary>
public partial class TodoViewModel : ObservableObject
{
    private readonly DatabaseService _database;
    private readonly IDialogService _dialogs;
    private readonly List<TodoItem> _allTodos = [];

    public TodoViewModel(DatabaseService database, IDialogService dialogs)
    {
        _database = database;
        _dialogs = dialogs;

        Filters =
        [
            new FilterChip(TodoFilter.All, "All"),
            new FilterChip(TodoFilter.Active, "Active"),
            new FilterChip(TodoFilter.Completed, "Completed"),
            new FilterChip(TodoFilter.Overdue, "Overdue"),
        ];
        Filters[0].IsSelected = true;

        SearchText = string.Empty;
        SelectedCategory = "All";
        SelectedSortIndex = 0;
        SummaryText = "Loading…";
        EmptyTitle = "No tasks yet";
        EmptyMessage = "Tap '+ Add Task' to create your first task.";
    }

    public ObservableCollection<TodoItem> Todos { get; } = [];

    // Concrete array types keep collection expressions WinRT/AOT friendly (no CsWinRT1032).
    public FilterChip[] Filters { get; }

    public string[] SortLabels { get; } = ["Due date (soonest)", "Newest created", "Priority (High first)"];

    public string[] CategoryOptions { get; private set; } = ["All", "General", "School", "Work", "Personal"];

    [ObservableProperty]
    public partial string SummaryText { get; set; }

    [ObservableProperty]
    public partial string SearchText { get; set; }

    public bool HasSearchText => !string.IsNullOrEmpty(SearchText);

    [ObservableProperty]
    public partial string SelectedCategory { get; set; }

    [ObservableProperty]
    public partial TodoFilter SelectedFilter { get; set; }

    /// <summary>0 = due date/time ascending, 1 = createdAt descending, 2 = priority high first.</summary>
    [ObservableProperty]
    public partial int SelectedSortIndex { get; set; }

    [ObservableProperty]
    public partial bool IsEmpty { get; set; }

    [ObservableProperty]
    public partial string EmptyTitle { get; set; }

    [ObservableProperty]
    public partial string EmptyMessage { get; set; }

    /// <summary>UI-only completion ratio (0..1) for the header progress bar.</summary>
    [ObservableProperty]
    public partial double CompletionProgress { get; set; }

    public async Task LoadAsync()
    {
        try
        {
            var items = await _database.GetTodosAsync();
            _allTodos.Clear();
            _allTodos.AddRange(items);
            ApplyView();
        }
        catch (Exception ex)
        {
            _allTodos.Clear();
            Todos.Clear();
            SummaryText = "Unable to load tasks";
            CompletionProgress = 0;
            EmptyTitle = "Couldn't load tasks";
            EmptyMessage = $"Something went wrong while reading your tasks: {ex.Message}";
            IsEmpty = true;
        }
    }

    partial void OnSelectedSortIndexChanged(int value)
    {
        // The Picker can transiently push -1 while its ItemsSource is being bound.
        if (value < 0 || _isApplyingView)
            return;

        ApplyView();
    }

    partial void OnSearchTextChanged(string value)
    {
        OnPropertyChanged(nameof(HasSearchText));
        if (!_isApplyingView)
            ApplyView();
    }

    partial void OnSelectedCategoryChanged(string value)
    {
        if (_isApplyingView)
            return;

        if (string.IsNullOrWhiteSpace(value))
        {
            SelectedCategory = "All";
            return;
        }

        ApplyView();
    }

    [RelayCommand]
    private void ClearSearch() => SearchText = string.Empty;

    [RelayCommand]
    private void SelectFilter(TodoFilter filter)
    {
        if (SelectedFilter == filter)
            return;

        SelectedFilter = filter;
        ApplyView();
    }

    [RelayCommand]
    private async Task AddAsync() =>
        await Shell.Current.GoToAsync(nameof(Views.TodoDetailPage));

    [RelayCommand]
    private async Task EditAsync(TodoItem? item)
    {
        if (item is null)
            return;

        await Shell.Current.GoToAsync($"{nameof(Views.TodoDetailPage)}?id={item.Id}");
    }

    /// <summary>
    /// Called from the page's CheckBox CheckedChanged handler (not via a bound command)
    /// so binding-driven updates can be filtered out by the caller.
    /// </summary>
    public async Task ToggleCompleteAsync(TodoItem? item)
    {
        if (item is null)
            return;

        try
        {
            await _database.ToggleCompleteAsync(item);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            // Put the UI back in sync with what is actually stored.
            await LoadAsync();
            await _dialogs.AlertAsync("Update failed", ex.Message);
        }
    }

    [RelayCommand]
    private async Task DeleteAsync(TodoItem? item)
    {
        if (item is null)
            return;

        var confirmed = await _dialogs.ConfirmAsync(
            "Delete task",
            $"Delete \"{item.Title}\"? This can't be undone.",
            "Delete",
            "Cancel");
        if (!confirmed)
            return;

        try
        {
            await _database.DeleteTodoAsync(item);
            await LoadAsync();
        }
        catch (Exception ex)
        {
            await _dialogs.AlertAsync("Delete failed", ex.Message);
        }
    }

    private void ApplyView()
    {
        _isApplyingView = true;
        try
        {
            UpdateCategoryOptions();

            var total = _allTodos.Count;
            var completed = _allTodos.Count(t => t.IsComplete);
            var active = total - completed;

            CompletionProgress = total == 0 ? 0 : (double)completed / total;

            SummaryText = total == 0
                ? "No tasks yet"
                : active == 0
                    ? (total == 1 ? "1 task · all done" : $"{total} tasks · all done")
                    : $"{active} task{(active == 1 ? string.Empty : "s")} remaining · {completed} completed";

            IEnumerable<TodoItem> query = _allTodos;

            var search = SearchText?.Trim();
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(t =>
                    ContainsIgnoreCase(t.Title, search) ||
                    ContainsIgnoreCase(t.Description, search) ||
                    ContainsIgnoreCase(t.Category, search));
            }

            var selectedCategory = string.IsNullOrWhiteSpace(SelectedCategory) ? "All" : SelectedCategory;
            if (!string.Equals(selectedCategory, "All", StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(t =>
                    string.Equals(t.Category?.Trim(), selectedCategory, StringComparison.OrdinalIgnoreCase));
            }

            query = SelectedFilter switch
            {
                TodoFilter.Active => query.Where(t => !t.IsComplete),
                TodoFilter.Completed => query.Where(t => t.IsComplete),
                TodoFilter.Overdue => query.Where(t => t.IsOverdue),
                _ => query,
            };

            query = SelectedSortIndex switch
            {
                1 => query.OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id),
                2 => query.OrderByDescending(t => (int)t.Priority)
                    .ThenBy(t => t.DueMoment.HasValue ? 0 : 1)
                    .ThenBy(t => t.DueMoment ?? DateTime.MaxValue)
                    .ThenBy(t => t.CreatedAt),
                _ => query.OrderBy(t => t.DueMoment.HasValue ? 0 : 1)
                    .ThenBy(t => t.DueMoment ?? DateTime.MaxValue)
                    .ThenBy(t => t.CreatedAt),
            };

            Todos.Clear();
            foreach (var todo in query)
                Todos.Add(todo);

            foreach (var chip in Filters)
                chip.IsSelected = chip.Filter == SelectedFilter;

            if (Todos.Count == 0)
            {
                if (!string.IsNullOrEmpty(search))
                {
                    (EmptyTitle, EmptyMessage) = ("No matching tasks", $"Nothing matches \"{search}\" in this view.");
                }
                else if (!string.Equals(selectedCategory, "All", StringComparison.OrdinalIgnoreCase))
                {
                    (EmptyTitle, EmptyMessage) = ("No tasks in this category", $"No tasks found in {selectedCategory} for this view.");
                }
                else
                {
                    (EmptyTitle, EmptyMessage) = SelectedFilter switch
                    {
                        TodoFilter.Active => ("No active tasks", "Everything is done. Enjoy your day!"),
                        TodoFilter.Completed => ("No completed tasks", "Finish a task and it will show up here."),
                        TodoFilter.Overdue => ("No overdue tasks", "You're all caught up."),
                        _ => ("No tasks yet", "Tap '+ Add Task' to create your first task."),
                    };
                }
            }

            IsEmpty = Todos.Count == 0;
        }
        finally
        {
            _isApplyingView = false;
        }
    }

    private bool _isApplyingView;

    private void UpdateCategoryOptions()
    {
        var options = new List<string> { "All", "General", "School", "Work", "Personal" };
        foreach (var todo in _allTodos)
        {
            var category = todo.Category?.Trim();
            if (!string.IsNullOrEmpty(category) &&
                !options.Contains(category, StringComparer.OrdinalIgnoreCase))
            {
                options.Add(category);
            }
        }

        var updated = options.ToArray();
        if (!CategoryOptions.SequenceEqual(updated, StringComparer.Ordinal))
        {
            CategoryOptions = updated;
            OnPropertyChanged(nameof(CategoryOptions));
        }

        if (!CategoryOptions.Contains(SelectedCategory ?? "All", StringComparer.OrdinalIgnoreCase))
            SelectedCategory = "All";
    }

    private static bool ContainsIgnoreCase(string? source, string value) =>
        !string.IsNullOrEmpty(source) && source.Contains(value, StringComparison.OrdinalIgnoreCase);
}
