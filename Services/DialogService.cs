namespace MauiTodoApp.Services;

public interface IDialogService
{
    Task<bool> ConfirmAsync(string title, string message, string accept, string cancel);

    Task AlertAsync(string title, string message, string cancel = "OK");
}

public sealed class DialogService : IDialogService
{
    private static Page? CurrentPage =>
        Shell.Current ?? Application.Current?.Windows.FirstOrDefault()?.Page;

    public Task<bool> ConfirmAsync(string title, string message, string accept, string cancel)
    {
        var page = CurrentPage;
        return page is null
            ? Task.FromResult(false)
            : page.DisplayAlertAsync(title, message, accept, cancel);
    }

    public Task AlertAsync(string title, string message, string cancel = "OK")
    {
        var page = CurrentPage;
        return page is null
            ? Task.CompletedTask
            : page.DisplayAlertAsync(title, message, cancel);
    }
}
