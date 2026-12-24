using CommunityToolkit.Mvvm.ComponentModel;

namespace MauiTodoApp.ViewModels;

public enum TodoFilter
{
    All,
    Active,
    Completed,
    Overdue,
}

/// <summary>Selectable filter chip shown on the task list page.</summary>
public sealed partial class FilterChip : ObservableObject
{
    public FilterChip(TodoFilter filter, string title)
    {
        Filter = filter;
        Title = title;
    }

    public TodoFilter Filter { get; }

    public string Title { get; }

    // Partial properties (not [ObservableProperty] fields) avoid MVVMTK0045 on WinRT.
    [ObservableProperty]
    public partial bool IsSelected { get; set; }
}
