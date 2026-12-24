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

## Installation

### Windows

A ready-to-run, self-contained Windows installer is included in this repository:

> **[Download / run `Installer/MauiTodoApp-Setup.exe`](Installer/MauiTodoApp-Setup.exe)** (~78 MB)

The installer bundles the .NET runtime and Windows App SDK, so **no separate runtime or SDK installation is required**.

#### Requirements

- Windows 10 version 1809 (build 17763) or later, or Windows 11 — 64-bit
- No administrator rights needed (installs per-user)

#### Steps

1. Run **`Installer/MauiTodoApp-Setup.exe`**.
   > The installer is unsigned, so Windows SmartScreen may show a warning. Choose **More info → Run anyway** to continue.
2. Choose an install folder, or keep the default:
   `%LOCALAPPDATA%\Programs\My Tasks`
3. Click **Install**. When it finishes, leave **Launch My Tasks** checked and click **Finish**.
4. Launch the app anytime from the **Desktop** or **Start Menu** shortcut (**My Tasks**).

#### Uninstall

- Open **Settings → Apps → Installed apps → My Tasks → Uninstall**, or
- Use **Uninstall My Tasks** in the Start Menu folder.

Your task database is kept on uninstall so you don't lose data. To reset the app completely, also delete:

```text
%LOCALAPPDATA%\User Name\com.companyname.mauitodoapp\Data\todo.db3
```

### Android

Build an APK first (see [Android build](#android-build)), then install it on a device or emulator:

```powershell
adb install -r .\bin\Debug\net11.0-android\com.companyname.mauitodoapp-Signed.apk
```

- **Physical device:** enable **Developer options → USB debugging**, connect via USB, and authorize the computer. You can also copy the APK to the device and open it (allow **Install unknown apps** for your file manager or browser).
- **Emulator:** start an AVD from Android Studio or with `emulator -avd <name>`, wait for it to finish booting, then run the `adb install` command above.
- **Deploy directly from source:** with a device or emulator running:
  ```powershell
  dotnet build -t:Run -f net11.0-android
  ```
- **Release packages:** `dotnet publish -f net11.0-android -c Release` produces signed `.apk` and `.aab` files under `bin\Release\net11.0-android\`. Sideload the `.apk`; upload the `.aab` to Google Play (an `.aab` cannot be installed directly with `adb`).

### iOS

> **Important:** Compiling, signing, and installing an `.ipa` requires **macOS with Xcode** (or a macOS CI runner such as GitHub Actions). Windows cannot build or install iOS apps locally.

- **Simulator (on a Mac):**
  ```bash
  dotnet build -t:Run -f net11.0-ios
  ```
- **Device / signed `.ipa` (on a Mac):** configure an Apple Developer signing identity and provisioning profile, then publish:
  ```bash
  dotnet publish -f net11.0-ios -c Release -p:RuntimeIdentifier=ios-arm64
  ```
  Install the signed `.ipa` using Xcode (**Window → Devices and Simulators**), Apple Configurator, or distribute it through TestFlight / App Store Connect. Plain `.ipa` files cannot be installed from Windows.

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
- .NET MAUI workload (includes Android and iOS support):
  ```powershell
  dotnet workload install maui
  ```
  You can also install it through the Visual Studio Installer.
- **Windows:** Windows 10 version 1809 (build 17763) or later, or Windows 11.
- **Android:** Android SDK and **JDK 17 or later**. Android Studio is recommended because it installs the SDK, platform tools (`adb`), build-tools, emulator, and a compatible JDK. Set `ANDROID_HOME` (or `ANDROID_SDK_ROOT`) and `JAVA_HOME` if they are not detected automatically.
- **iOS:** macOS with full **Xcode** and Xcode Command Line Tools (or a macOS CI runner); an Apple Developer signing identity and provisioning profile for device / `.ipa` builds.

### Windows build

```powershell
dotnet build -f net11.0-windows10.0.19041.0
```

The compiled executable is:

```text
bin\Debug\net11.0-windows10.0.19041.0\win-x64\MauiTodoApp.exe
```

Run that executable directly, or install the app using **`Installer/MauiTodoApp-Setup.exe`** (see [Windows installation](#windows)).

### Android build

With the Android SDK and JDK configured and a device or emulator available:

```powershell
dotnet build -f net11.0-android
```

The debug APK is written to:

```text
bin\Debug\net11.0-android\com.companyname.mauitodoapp-Signed.apk
```

Install it with `adb install -r <apk>`, or deploy/run directly:

```powershell
dotnet build -t:Run -f net11.0-android
```

Publish Release packages (a `.apk` and `.aab` are produced by default):

```powershell
dotnet publish -f net11.0-android -c Release
```

Outputs are under `bin\Release\net11.0-android\` (`*-Signed.apk` for sideloading, `*-Signed.aab` for Google Play). For release distribution, configure your own Android keystore.

### iOS build

> **Requires macOS with Xcode** (or a macOS CI runner such as GitHub Actions). The iOS workload cannot compile, sign, or produce an `.ipa` on Windows alone.

On a Mac with Xcode installed:

```bash
dotnet build -f net11.0-ios
```

Run in the iOS Simulator:

```bash
dotnet build -t:Run -f net11.0-ios
```

Produce a device `.ipa` (requires an Apple Developer account, signing certificate, and provisioning profile):

```bash
dotnet publish -f net11.0-ios -c Release -p:RuntimeIdentifier=ios-arm64
```

Signed `.ipa` packages can be installed through Xcode's **Devices and Simulators**, Apple Configurator, or TestFlight / App Store Connect. See [iOS installation](#ios) for installation details.

> MacCatalyst is intentionally not targeted. Supported platforms are **Windows, Android, and iOS** only.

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
