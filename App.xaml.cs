namespace MauiTodoApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = new Window(new AppShell())
        {
            Title = "My Tasks",
        };

#if WINDOWS
        // Sensible default size for the unpackaged Windows desktop window.
        window.Width = 1000;
        window.Height = 760;
        window.MinimumWidth = 420;
        window.MinimumHeight = 560;
#endif

        return window;
    }
}
