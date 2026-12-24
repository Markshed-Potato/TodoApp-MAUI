using MauiTodoApp.Services;
using MauiTodoApp.ViewModels;
using MauiTodoApp.Views;
using Microsoft.Extensions.Logging;

namespace MauiTodoApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Services
        builder.Services.AddSingleton<DatabaseService>();
        builder.Services.AddSingleton<IDialogService, DialogService>();

        // Main list: singleton so filter/sort selection survives navigation.
        builder.Services.AddSingleton<TodoViewModel>();
        builder.Services.AddSingleton<TodoPage>();

        // Detail page: transient, new instance per navigation (add or edit).
        builder.Services.AddTransient<TodoDetailViewModel>();
        builder.Services.AddTransient<TodoDetailPage>();

        return builder.Build();
    }
}
