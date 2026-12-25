using MauiTodoApp.Models;
using SQLite;

namespace MauiTodoApp.Services;

/// <summary>
/// Local SQLite storage for tasks. The database file lives in
/// <see cref="FileSystem.AppDataDirectory"/> so it is valid on every platform.
/// sqlite-net-pcl 1.11.x bundles the SQLitePCLRaw 3.x provider + native
/// SourceGear.sqlite3 binaries; no explicit SQLitePCL initialization is needed.
/// </summary>
public class DatabaseService
{
    private const string DatabaseFileName = "todo.db3";
    private const SQLiteOpenFlags Flags =
        SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;

    private readonly SQLiteAsyncConnection _connection;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private bool _initialized;

    public DatabaseService()
    {
        var databasePath = Path.Combine(FileSystem.AppDataDirectory, DatabaseFileName);
        _connection = new SQLiteAsyncConnection(databasePath, Flags);
    }

    private async Task InitializeAsync()
    {
        if (_initialized)
            return;

        await _initLock.WaitAsync();
        try
        {
            if (_initialized)
                return;

            await _connection.CreateTableAsync<TodoItem>();

            // Existing rows get NULL for newly added columns; normalize them to the
            // safe defaults so they bind cleanly and appear as Medium / General.
            await _connection.ExecuteAsync(
                "UPDATE TodoItems SET Priority = ? WHERE Priority IS NULL",
                (int)TodoPriority.Medium);
            await _connection.ExecuteAsync(
                "UPDATE TodoItems SET Category = ? WHERE Category IS NULL OR TRIM(Category) = ''",
                "General");

            _initialized = true;
        }
        finally
        {
            _initLock.Release();
        }
    }

    public async Task<List<TodoItem>> GetTodosAsync()
    {
        await InitializeAsync();
        return await _connection.Table<TodoItem>().ToListAsync();
    }

    public async Task<TodoItem?> GetTodoByIdAsync(int id)
    {
        await InitializeAsync();
        return await _connection.Table<TodoItem>().FirstOrDefaultAsync(t => t.Id == id);
    }

    /// <summary>Inserts a new task (Id == 0) or updates an existing one.</summary>
    public async Task<TodoItem> SaveTodoAsync(TodoItem todo)
    {
        ArgumentNullException.ThrowIfNull(todo);
        await InitializeAsync();

        if (todo.Id == 0)
            await _connection.InsertAsync(todo);
        else
            await _connection.UpdateAsync(todo);

        return todo;
    }

    public async Task<int> DeleteTodoAsync(TodoItem todo)
    {
        ArgumentNullException.ThrowIfNull(todo);
        await InitializeAsync();
        return await _connection.DeleteAsync(todo);
    }

    public async Task<TodoItem> ToggleCompleteAsync(TodoItem todo)
    {
        ArgumentNullException.ThrowIfNull(todo);
        await InitializeAsync();

        todo.IsComplete = !todo.IsComplete;
        await _connection.UpdateAsync(todo);
        return todo;
    }
}
