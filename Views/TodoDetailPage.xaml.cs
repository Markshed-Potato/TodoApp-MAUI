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

    protected override void OnSizeAllocated(double width, double height)
    {
        base.OnSizeAllocated(width, height);
        if (width <= 0)
            return;

        // Keep the form card centered and comfortably capped on wide desktop windows
        // while letting it fill the available width on phones.
        var horizontalPadding = RootGrid.Padding.Left + RootGrid.Padding.Right;
        DetailFormCard.WidthRequest = Math.Min(680, Math.Max(0, width - horizontalPadding));
    }
}
