<p align="center">
  <img src="TODO.png" alt="My Tasks logo" width="140" />
</p>

<h1 align="center">My Tasks — MAUI To-Do App</h1>

<p align="center">
  A polished, cross-platform to-do app built with .NET 11 MAUI, MVVM, and local SQLite persistence for Windows, Android, and iOS.
</p>

---

## Features

- **Full task management** — add, edit, complete, and delete tasks with confirmation before deletion.
- **Rich task details** — required title, optional multi-line description, optional due date and due time.
- **Smart due status** — cards show color-coded badges (`Overdue`, `Due today`, `Due tomorrow`, `Upcoming`, `Completed`). Overdue tasks are highlighted in red; completed tasks are muted with strikethrough.
- **Filtering** — All, Active, Completed, and Overdue chips with live counts in the header summary.
- **Sorting** — by due date/time (soonest first, tasks without a due date last) or by newest created.
- **Local SQLite storage** — tasks persist across launches in a local database; no account or network required.
- **Light and dark theme** — follows the system theme automatically via `AppThemeBinding`.
- **Responsive layout** — tuned for desktop and mobile spacing via `OnIdiom`.

## Installation (Windows)

A ready-to-run, self-contained Windows installer is included in this repository:

> **[Download / run `Installer/MauiTodoApp-Setup.exe`](Installer/MauiTodoApp-Setup.exe)** (~78 MB)

The installer bundles the .NET runtime and Windows App SDK, so **no separate runtime or SDK installation is required**.

### Requirements

- Windows 10 version 1809 (build 17763) or later, or Windows 11 — 64-bit
- No administrator rights needed (installs per-user)

### Steps

1. Run **`Installer/MauiTodoApp-Setup.exe`**.
   > The installer is unsigned, so Windows SmartScreen may show a warning. Choose **More info → Run anyway** to continue.
2. Choose an install folder, or keep the default:
   `%LOCALAPPDATA%\Programs\My Tasks`
3. Click **Install**. When it finishes, leave **Launch My Tasks** checked and click **Finish**.
4. Launch the app anytime from the **Desktop** or **Start Menu** shortcut (**My Tasks**).

### Uninstall

- Open **Settings → Apps → Installed apps → My Tasks → Uninstall**, or
- Use **Uninstall My Tasks** in the Start Menu folder.

Your task database is kept on uninstall so you don't lose data. To reset the app completely, also delete:

```text
%LOCALAPPDATA%\User Name\com.companyname.mauitodoapp\Data\todo.db3
```

## Usage

- **Add a task** — click **+ Add Task**, enter a title, optionally add a description, and optionally enable **Set due date & time** to pick a date and time.
- **Complete a task** — tick the checkbox on the task card. Completed tasks move to the **Completed** filter and are no longer considered overdue.
- **Edit a task** — click **Edit** on a task card to change its details, due date, or time.
- **Delete a task** — click **Delete** on a card or **Delete Task** in the edit page and confirm.
- **Filter** — tap **All**, **Active**, **Completed**, or **Overdue**.
- **Sort** — use the **Sort by** picker to switch between due date and newest created.
- **Date-only tasks** — if a due date is set without a due time, the task is due at the end of that day, not at midnight.

## Build from Source

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/)
- .NET MAUI workloads
  - Install via the Visual Studio Installer, or run:
    ```powershell
    dotnet workload install maui
    ```
- For Android builds: Android SDK / emulator or device.
- For iOS builds: a Mac build host with Xcode (required by Apple tooling).

### Windows (primary target)

```powershell
dotnet build -f net11.0-windows10.0.19041.0 -v:m
```

Run the debug build:

```powershell
.\bin\Debug\net11.0-windows10.0.19041.0\win-x64\MauiTodoApp.exe
```

### Other targets

```powershell
dotnet build -f net11.0-android
dotnet build -f net11.0-ios
```

> MacCatalyst is intentionally not targeted. Supported platforms are **Windows, Android, and iOS** only.
> Android and iOS targets are configured in the project; the Windows target is the one verified in this repository.

### Rebuild the Windows installer

Requires [NSIS](https://nsis.sourceforge.io/) (`makensis` on `PATH`, or installed in `D:\w64devkit\bin`, `C:\Program Files (x86)\NSIS`, or `C:\Program Files\NSIS`).

```powershell
.\Installer\build-installer.ps1
```

This publishes a self-contained Release build to `artifacts\publish\win-x64` and writes:

```text
Installer\MauiTodoApp-Setup.exe
```

## Project Structure

```text
MauiTodoApp/
├─ Models/
│  └─ TodoItem.cs                 # SQLite table + derived due/overdue display properties
├─ Services/
│  ├─ DatabaseService.cs          # Async SQLite CRUD (FileSystem.AppDataDirectory/todo.db3)
│  └─ DialogService.cs            # IDialogService wrapper for confirm/alert dialogs
├─ ViewModels/
│  ├─ TodoViewModel.cs            # List state, filtering, sorting, summary, commands
│  ├─ TodoDetailViewModel.cs      # Add/edit form validation and save/delete logic
│  └─ TodoListOptions.cs          # TodoFilter enum and FilterChip model
├─ Views/
│  ├─ TodoPage.xaml(.cs)          # Main list page, header, chips, task cards, empty state
│  └─ TodoDetailPage.xaml(.cs)    # Add/edit task form
├─ Resources/
│  ├─ Styles/Colors.xaml          # App color palette (light + dark AppThemeBinding)
│  ├─ Styles/Styles.xaml          # Card, chip, button, field and label styles
│  ├─ Fonts/                      # OpenSans font files
│  └─ Images/                     # Additional image assets
├─ Platforms/
│  ├─ Android/
│  ├─ iOS/
│  └─ Windows/                    # Unpackaged WinUI 3 app (WindowsPackageType=None)
├─ Installer/
│  ├─ MauiTodoApp.nsi             # NSIS installer script
│  ├─ build-installer.ps1         # Publishes app and builds installer
│  └─ MauiTodoApp-Setup.exe       # Prebuilt Windows installer
├─ TODO.png                       # App logo / icon / splash source (2000×2000)
├─ App.xaml(.cs)                  # Application resources + Windows window sizing/title
├─ AppShell.xaml(.cs)             # Shell navigation and TodoDetailPage route
├─ MauiProgram.cs                 # DI registrations and app startup
├─ MauiTodoApp.csproj             # Project, packages, icons, splash, target frameworks
├─ AGENTS.md                      # Repo guide for AI coding agents
└─ README.md
```

## Architecture Notes

- **Pattern:** MVVM using `CommunityToolkit.Mvvm` 8.4.2 with partial `[ObservableProperty]` properties and `[RelayCommand]` commands.
- **Navigation:** .NET MAUI Shell. `TodoDetailPage` is registered as a route; edit mode passes `?id=N` and `TodoDetailViewModel` implements `IQueryAttributable`.
- **Dependency injection:** `DatabaseService` and `IDialogService` are singletons; `TodoViewModel` and `TodoPage` are singletons; detail VM/page are transient. Shell resolves route pages through DI.
- **Data model:** `TodoItem` maps to SQLite table `TodoItems` with `Id` (auto-increment), `Title`, `Description`, `DueDate`, `DueTime`, `IsComplete`, and `CreatedAt`. Display properties (`IsOverdue`, `DueBadgeText`, `DueStatusText`, `DueScheduleText`, etc.) are `[Ignore]` and computed against the current time on access.
- **Database:** SQLite via `sqlite-net-pcl` in `FileSystem.AppDataDirectory/todo.db3` with lazy, thread-safe table creation and async CRUD.
- **Theme:** All app colors use `AppThemeBinding` with light and dark values; no hard-coded single-theme colors in the pages.

## Tech Stack & Packages

| Package | Version | Purpose |
| --- | --- | --- |
| `Microsoft.Maui.Controls` | 11.0.0 (workload) | Cross-platform UI framework |
| `CommunityToolkit.Mvvm` | 8.4.2 | Observable properties and commands |
| `sqlite-net-pcl` | 1.11.285 | SQLite ORM (pulls SQLitePCLRaw 3.0.3 + SourceGear.sqlite3 3.53.3) |
| `Microsoft.Extensions.Logging.Debug` | 11.0.0 | Debug logging |

> **Package note:** Do not re-add `SQLitePCLRaw.bundle_green` or `SQLitePCLRaw.lib.e_sqlite3` 2.1.x — they conflict with SQLitePCLRaw 3.x used by `sqlite-net-pcl` 1.11.285 and trigger the `NU1903` security advisory.

## Repository

- GitHub: <https://github.com/Markshed-Potato/TodoApp-MAUI>
- App identifier: `com.companyname.mauitodoapp`
- Windows database: `%LOCALAPPDATA%\User Name\com.companyname.mauitodoapp\Data\todo.db3`
