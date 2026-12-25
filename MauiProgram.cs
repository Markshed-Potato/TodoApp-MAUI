using MauiTodoApp.Services;
using MauiTodoApp.ViewModels;
using MauiTodoApp.Views;
using Microsoft.Extensions.Logging;
using Microsoft.Maui.Handlers;

namespace MauiTodoApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        ConfigureBorderlessFields();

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

    /// <summary>
    /// The app draws its own rounded field borders around Entry/Editor/Picker/date/time
    /// controls, so strip the native inner border/underline to avoid a double-outline look.
    /// </summary>
    private static void ConfigureBorderlessFields()
    {
#if WINDOWS
        static void RemoveNativeBorder(Microsoft.UI.Xaml.Controls.Control? control)
        {
            if (control is not null)
                control.BorderThickness = new Microsoft.UI.Xaml.Thickness(0);
        }

        EntryHandler.Mapper.AppendToMapping("BorderlessField", (handler, _) => RemoveNativeBorder(handler.PlatformView as Microsoft.UI.Xaml.Controls.Control));
        EditorHandler.Mapper.AppendToMapping("BorderlessField", (handler, _) => RemoveNativeBorder(handler.PlatformView as Microsoft.UI.Xaml.Controls.Control));
        PickerHandler.Mapper.AppendToMapping("BorderlessField", (handler, _) => RemoveNativeBorder(handler.PlatformView as Microsoft.UI.Xaml.Controls.Control));
        DatePickerHandler.Mapper.AppendToMapping("BorderlessField", (handler, _) => RemoveNativeBorder(handler.PlatformView as Microsoft.UI.Xaml.Controls.Control));
        TimePickerHandler.Mapper.AppendToMapping("BorderlessField", (handler, _) => RemoveNativeBorder(handler.PlatformView as Microsoft.UI.Xaml.Controls.Control));
#elif ANDROID
        EntryHandler.Mapper.AppendToMapping("BorderlessField", (handler, _) => handler.PlatformView.Background = null!);
        EditorHandler.Mapper.AppendToMapping("BorderlessField", (handler, _) => handler.PlatformView.Background = null!);
#endif
    }
}
