using System.Globalization;
using SQLite;

namespace MauiTodoApp.Models;

/// <summary>Task priority. Numeric values are persisted directly by SQLite.</summary>
public enum TodoPriority
{
    Low = 0,
    Medium = 1,
    High = 2,
}

[Table("TodoItems")]
public class TodoItem
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public DateTime? DueDate { get; set; }

    public TimeSpan? DueTime { get; set; }

    public bool IsComplete { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;

    public TodoPriority Priority { get; set; } = TodoPriority.Medium;

    public string Category { get; set; } = "General";

    // ---- Derived, UI-only values (never persisted) ----

    [Ignore]
    public bool HasDueDate => DueDate.HasValue;

    [Ignore]
    public bool HasDescription => !string.IsNullOrWhiteSpace(Description);

    [Ignore]
    public bool HasCategory => !string.IsNullOrWhiteSpace(Category);

    [Ignore]
    public string CategoryText => HasCategory ? $"#{Category.Trim()}" : string.Empty;

    [Ignore]
    public bool IsHighPriority => Priority == TodoPriority.High;

    [Ignore]
    public bool IsMediumPriority => Priority == TodoPriority.Medium;

    [Ignore]
    public bool IsLowPriority => Priority == TodoPriority.Low;

    [Ignore]
    public string PriorityText => Priority switch
    {
        TodoPriority.High => "High",
        TodoPriority.Low => "Low",
        _ => "Medium",
    };

    /// <summary>
    /// Moment the task becomes overdue. When only a date is set (no time), the task
    /// stays on time for the whole day and becomes overdue at the end of that day.
    /// </summary>
    [Ignore]
    public DateTime? DueMoment => DueDate is { } date
        ? date.Date + (DueTime ?? TimeSpan.FromDays(1) - TimeSpan.FromTicks(1))
        : null;

    [Ignore]
    public bool IsOverdue => !IsComplete && DueMoment is { } due && due < DateTime.Now;

    [Ignore]
    public string DueStatusText
    {
        get
        {
            if (DueDate is not { } date)
                return string.Empty;
            if (IsComplete)
                return "Completed";
            if (IsOverdue)
                return "Overdue";
            if (date.Date == DateTime.Today)
                return "Due today";
            if (date.Date == DateTime.Today.AddDays(1))
                return "Due tomorrow";
            return "Upcoming";
        }
    }

    [Ignore]
    public string DueScheduleText
    {
        get
        {
            if (DueDate is not { } date)
                return string.Empty;

            var today = DateTime.Today;
            var includeDate = IsComplete || IsOverdue || (date.Date != today && date.Date != today.AddDays(1));

            var parts = new List<string>();
            if (includeDate)
            {
                parts.Add(date.Date == today ? "Today"
                    : date.Date == today.AddDays(1) ? "Tomorrow"
                    : date.Date == today.AddDays(-1) ? "Yesterday"
                    : date.Year == today.Year ? date.ToString("MMM d", CultureInfo.CurrentCulture)
                    : date.ToString("MMM d, yyyy", CultureInfo.CurrentCulture));
            }

            if (DueTime is { } time)
                parts.Add(DateTime.Today.Add(time).ToString("t", CultureInfo.CurrentCulture));

            return string.Join(" · ", parts);
        }
    }

    [Ignore]
    public string DueBadgeText => string.IsNullOrEmpty(DueScheduleText)
        ? DueStatusText
        : $"{DueStatusText} · {DueScheduleText}";
}
