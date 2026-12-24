using MauiTodoApp.Views;

namespace MauiTodoApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        // Detail page is pushed modal-style on top of the list (not a tab).
        Routing.RegisterRoute(nameof(TodoDetailPage), typeof(TodoDetailPage));
    }
}
