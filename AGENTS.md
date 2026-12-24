# AGENTS.md

Guidance for AI coding agents working in this repository.

## Project

.NET 11 MAUI single-project to-do app (`MauiTodoApp.csproj`, solution `MauiTodoApp.slnx`).
Targets **Android, iOS, and Windows only** (`net11.0-android`, `net11.0-ios`, `net11.0-windows10.0.19041.0`). MacCatalyst was removed — don't re-add its TFM or `Platforms/MacCatalyst`.
Windows is unpackaged (`WindowsPackageType=None`). There is no test project, CI, linter, or formatter config.

## Build & verify

- Primary check: `dotnet build -f net11.0-windows10.0.19041.0` — must finish with **0 warnings**.
- Run on Windows: `bin\Debug\net11.0-windows10.0.19041.0\win-x64\MauiTodoApp.exe` (window title "My Tasks"; creates the DB on first page load).
- Windows installer: `Installer/build-installer.ps1` runs `dotnet publish` (Release, self-contained, `WindowsAppSDKSelfContained=true`, output in gitignored `artifacts/publish/win-x64`) then `makensis` on `Installer/MauiTodoApp.nsi`, producing `Installer/MauiTodoApp-Setup.exe` (per-user NSIS install, no admin). `README.md` is the user-facing doc.
- No unit tests exist. Verify behavior by building and exercising the Windows app. UI Automation reaches buttons/edits/dialogs; MAUI `Switch` and `CheckBox` do not show up in the WinUI UIA tree.

## Code map

- `Models/TodoItem.cs` — SQLite table (`[Table("TodoItems")]`, auto-increment `Id`), `Title`, `Description`, `DueDate` (`DateTime?`), `DueTime` (`TimeSpan?`), `IsComplete`, `CreatedAt`. UI-derived `[Ignore]` properties (`IsOverdue`, `DueStatusText`, `DueScheduleText`, `DueBadgeText`) compute against `DateTime.Now` on access, so rebuild/reload the list to refresh them.
- `Services/DatabaseService.cs` — singleton; file `FileSystem.AppDataDirectory/todo.db3`; lazy `CreateTableAsync` guarded by `SemaphoreSlim`; async CRUD (`GetTodosAsync`, `GetTodoByIdAsync`, `SaveTodoAsync`, `DeleteTodoAsync`, `ToggleCompleteAsync`).
- `Services/DialogService.cs` — `IDialogService` wrapping `DisplayAlertAsync` (the old `DisplayAlert` is obsolete in .NET 11).
- `ViewModels/TodoViewModel.cs` — singleton list VM: keeps `_allTodos`, rebuilds `Todos` for filter (`All/Active/Completed/Overdue`) and sort (`SelectedSortIndex`: 0 = due date/time ascending, 1 = createdAt descending), summary text, empty-state text, add/edit/toggle/delete commands. `FilterChip` and `TodoFilter` live in `ViewModels/TodoListOptions.cs`.
- `ViewModels/TodoDetailViewModel.cs` — transient add/edit VM; implements `IQueryAttributable` (`?id=N` edits, no id creates). Validates non-empty title, trims fields, clears due date/time when `HasDueDate` is false, navigates back with `GoToAsync("..")`.
- `Views/TodoPage.xaml(.cs)` — list, summary, filter chips, sort `Picker`, empty-state overlay; reloads in `OnAppearing`.
- `Views/TodoDetailPage.xaml(.cs)` — add/edit form; due-date `Switch` reveals `DatePicker`/`TimePicker`.
- `AppShell.xaml(.cs)` — `TodoPage` is the `ShellContent`; `TodoDetailPage` is a registered route. `NavBarIsVisible=False` on both pages (custom headers).
- `MauiProgram.cs` — DI: `DatabaseService` and `IDialogService` singletons; `TodoViewModel`/`TodoPage` singletons; `TodoDetailViewModel`/`TodoDetailPage` transients. Shell resolves registered route pages through DI, so keep those registrations.
- Styling: `Resources/Styles/Colors.xaml` (app colors appended at the bottom) and `Styles.xaml` (keyed `CardBorder`, `FieldBorder`, `FilterChip`, `PrimaryButton`, `TextButton`, `CardActionButton`, `DangerActionButton`, `DangerOutlineButton`, `MutedLabel`, `FieldLabel`). All colors use `AppThemeBinding` for light + dark; `OnIdiom` padding is the only responsive breakpoint.
- Branding: `TODO.png` at the repo root (2000x2000 PNG, `#AC99EA` background) is the single logo source, used for both `MauiIcon` and `MauiSplashScreen` in `MauiTodoApp.csproj`. Old template SVGs (`Resources/AppIcon`, `Resources/Splash`) were removed.

## Constraints & gotchas

- **SQLite packages**: keep only `sqlite-net-pcl` 1.11.285. It pulls SQLitePCLRaw 3.0.3 + `SourceGear.sqlite3` 3.53.3 (native Windows/Android/iOS binaries) and needs no explicit SQLitePCL init (`Batteries_V2` is internal in 3.x). Re-adding `SQLitePCLRaw.bundle_green` or `lib.e_sqlite3` 2.1.x reintroduces NU1903 (GHSA-2m69-gcr7-jv3q) and conflicts with 3.x.
- **Observable properties**: use `[ObservableProperty] public partial T Prop { get; set; }` and set defaults in the constructor. Field-style `[ObservableProperty]` triggers MVVMTK0045 on WinRT. Collection-expression properties should be concrete arrays (`FilterChip[]`, `string[]`) to avoid CsWinRT1032.
- **Pickers are nullable**: `DatePicker.Date` is `DateTime?` and `TimePicker.Time` is `TimeSpan?` in .NET 11; bind them directly to the nullable VM properties.
- **Date-only tasks**: `DueTime == null` means due at the end of the due day (`TodoItem.DueMoment`), not midnight. When loading an existing date-only task don't supply 09:00; `OnHasDueDateChanged` only defaults to today + 09:00 when the user turns the switch on.
- **CheckBox guard**: card `CheckBox.IsChecked` is bound `OneWay`, and `TodoPage.OnTodoCheckedChanged` ignores events where `item.IsComplete == e.Value`. `CollectionView` recycling and binding also raise `CheckedChanged` — don't make it TwoWay or remove the guard.
- **Item commands** in the card template use `RelativeSource AncestorType={x:Type vm:TodoViewModel}`; keep `x:DataType` on the page and templates so XAML bindings stay compiled.
- **Logo / resource filenames**: MAUI Resizetizer requires lowercase, letter-only resource filenames, but the logo file must stay named `TODO.png`. That's why `MauiTodoApp.csproj` sets `Link="Resources\AppIcon\todo.png"` / `Link="Resources\Splash\todo.png"` on the `MauiIcon`/`MauiSplashScreen` items — the `Link` metadata is the logical resource name (outputs become `todo.ico`, `todoLogo*`, etc.). Don't remove the `Link` metadata or rename `TODO.png` unless you also make the resource name lowercase.
- **Local DB during manual runs**: `%LOCALAPPDATA%\User Name\com.companyname.mauitodoapp\Data\todo.db3` (the "User Name" folder comes from MAUI's unpackaged `FileSystem.AppDataDirectory`). Delete it to reset local data.
- Keep this file updated when structure, packages, or commands change. No other instruction files exist.
