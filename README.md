<p align="center">
  <img src="TODO.png" alt="My Tasks logo" width="140" />
</p>

<h1 align="center">My Tasks — MAUI To-Do App</h1>

<p align="center">
  A polished, cross-platform to-do app built with .NET 11 MAUI, MVVM, and local SQLite persistence for Windows, Android, and iOS.
</p>

---

## Download & Install

Get the latest ready-to-run builds from **[GitHub Releases](https://github.com/Markshed-Potato/TodoApp-MAUI/releases/latest)** — no developer tools, SDKs, or terminal commands required.

### Windows

**[Download Windows (64-bit ZIP)](https://github.com/Markshed-Potato/TodoApp-MAUI/releases/latest/download/MauiTodoApp-Windows-x64.zip)**

1. Download and extract the ZIP.
2. Run `MauiTodoApp.exe`.

Works on 64-bit Windows 10 (1809+) and Windows 11. The build is unsigned, so SmartScreen may ask for confirmation (**More info → Run anyway**).

### Android

**[Download Android APK](https://github.com/Markshed-Potato/TodoApp-MAUI/releases/latest/download/MauiTodoApp-Android.apk)**

1. Download the `.apk` on your Android phone.
2. Tap it to install; if prompted, allow **Install unknown apps** for your browser or file manager.

### iOS

**[Download iOS Simulator build](https://github.com/Markshed-Potato/TodoApp-MAUI/releases/latest/download/MauiTodoApp-iOS-Simulator.zip)**

> **Apple signing required for iPhone:** the automated iOS build is an **unsigned iOS Simulator build** and cannot be installed directly on a physical iPhone. Installing on a real device requires an Apple Developer signing certificate and provisioning profile (distributed via TestFlight/App Store or Xcode), configured with macOS/Xcode or GitHub Secrets. See [iOS build](#ios-build).
>
> The iOS Simulator asset is built on standard `macos-26-intel` runners (the arm64 macOS pool can queue for long periods) using the highest preinstalled Xcode, with Xcode version validation disabled so the .NET 11 iOS workload can try the available SDK. It is uploaded to the release by a separate optional job as soon as it finishes; Windows and Android releases are published independently and never wait for iOS.

## Features

- **Full task management** — add, edit, complete, and delete tasks with confirmation before deletion.
- **Rich task details** — required title, optional multi-line description, optional due date and due time.
- **Smart due status** — cards show color-coded badges (`Overdue`, `Due today`, `Due tomorrow`, `Upcoming`, `Completed`). Overdue tasks are highlighted in red; completed tasks are muted with strikethrough.
- **Filtering** — All, Active, Completed, and Overdue chips with live counts in the header summary.
- **Sorting** — by due date/time (soonest first, tasks without a due date last) or by newest created.
- **Local SQLite storage** — tasks persist across launches in a local database; no account or network required.
- **Light and dark theme** — follows the system theme automatically via `AppThemeBinding`.
- **Responsive layout** — tuned for desktop and mobile spacing via `OnIdiom`.

## Usage

- **Add a task** — click **+ Add Task**, enter a title, optionally add a description, and optionally enable **Set due date & time** to pick a date and time.
- **Complete a task** — tick the checkbox on the task card. Completed tasks move to the **Completed** filter and are no longer considered overdue.
- **Edit a task** — click **Edit** on a task card to change its details, due date, or time.
- **Delete a task** — click **Delete** on a card or **Delete Task** in the edit page and confirm.
- **Filter** — tap **All**, **Active**, **Completed**, or **Overdue**.
- **Sort** — use the **Sort by** picker to switch between due date and newest created.
- **Date-only tasks** — if a due date is set without a due time, the task is due at the end of that day, not at midnight.

## Project Structure

```text
MauiTodoApp/
├─ .github/workflows/
│  └─ release.yml                 # CI: builds Windows/Android/iOS and publishes a GitHub Release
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

## Build from Source (Developers)

> These instructions are for developers who want to build, run, or publish the app locally. Normal users should use the [Download & Install](#download--install) links above.

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/)
- .NET MAUI workload (includes Android and iOS support):
  ```powershell
  dotnet workload install maui
  ```
  You can also install it through the Visual Studio Installer.
- **Windows:** Windows 10 version 1809 (build 17763) or later, or Windows 11.
- **Android:** Android SDK and **JDK 21 or later**. Android Studio is recommended because it installs the SDK, platform tools (`adb`), build-tools, emulator, and a compatible JDK. Set `ANDROID_HOME` (or `ANDROID_SDK_ROOT`) and `JAVA_HOME` if they are not detected automatically.
- **iOS:** macOS with full **Xcode** (the .NET 11 iOS workload recommends Xcode 27.3; CI selects the highest preinstalled Xcode on `macos-26-intel`) and Xcode Command Line Tools (or a macOS CI runner); an Apple Developer signing identity and provisioning profile for device / `.ipa` builds.

### Windows build

```powershell
dotnet build -f net11.0-windows10.0.19041.0
```

The compiled executable is:

```text
bin\Debug\net11.0-windows10.0.19041.0\win-x64\MauiTodoApp.exe
```

Run that executable directly, or install the app using **`Installer/MauiTodoApp-Setup.exe`** (see [Windows installer](#windows-installer-optional)).

### Android build

With the Android SDK and JDK configured and a device or emulator available:

```powershell
dotnet build -f net11.0-android
```

The debug APK is written to:

```text
bin\Debug\net11.0-android\com.companyname.mauitodoapp-Signed.apk
```

Install it on a connected device or emulator with `adb install -r <apk>`:

```powershell
adb install -r .\bin\Debug\net11.0-android\com.companyname.mauitodoapp-Signed.apk
```

- **Physical device:** enable **Developer options → USB debugging**, connect via USB, and authorize the computer. You can also copy the APK to the device and open it (allow **Install unknown apps** for your file manager or browser).
- **Emulator:** start an AVD from Android Studio or with `emulator -avd <name>`, wait for it to finish booting, then run the `adb install` command above.
- **Deploy directly from source:**
  ```powershell
  dotnet build -t:Run -f net11.0-android
  ```
- **Publish Release packages** (a `.apk` and `.aab` are produced by default):
  ```powershell
  dotnet publish -f net11.0-android -c Release
  ```
  Outputs are under `bin\Release\net11.0-android\` (`*-Signed.apk` for sideloading, `*-Signed.aab` for Google Play). For release distribution, configure your own Android keystore. An `.aab` cannot be installed directly with `adb`.

### iOS build

> **Requires macOS with Xcode** (or a macOS CI runner such as GitHub Actions). The iOS workload cannot compile, sign, or produce an `.ipa` on Windows alone.

On a Mac with Xcode installed (select a matching Xcode with `sudo xcode-select -s /Applications/Xcode_27.3.app` if you have multiple versions):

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

Signed `.ipa` packages can be installed through Xcode's **Devices and Simulators**, Apple Configurator, or TestFlight / App Store Connect. Plain `.ipa` files cannot be installed from Windows.

> MacCatalyst is intentionally not targeted. Supported platforms are **Windows, Android, and iOS** only.

### Windows installer (optional)

The prebuilt per-user installer is [`Installer/MauiTodoApp-Setup.exe`](Installer/MauiTodoApp-Setup.exe). It installs to `%LOCALAPPDATA%\Programs\My Tasks`, creates Desktop/Start Menu shortcuts, and needs no administrator rights. Uninstall via **Settings → Apps → Installed apps → My Tasks → Uninstall** or **Uninstall My Tasks** in the Start Menu folder.

The task database is kept on uninstall; delete `%LOCALAPPDATA%\User Name\com.companyname.mauitodoapp\Data\todo.db3` to reset it.

To rebuild the installer (requires [NSIS](https://nsis.sourceforge.io/) — `makensis` on `PATH`, or installed in `D:\w64devkit\bin`, `C:\Program Files (x86)\NSIS`, or `C:\Program Files\NSIS`):

```powershell
.\Installer\build-installer.ps1
```

This publishes a self-contained Release build to `artifacts\publish\win-x64` and writes `Installer\MauiTodoApp-Setup.exe`.

### Automated GitHub Releases

The [`.github/workflows/release.yml`](.github/workflows/release.yml) workflow builds all three platforms in parallel and publishes them to a GitHub Release:

- Trigger by pushing a `v*` tag (for example `v1.0.5`) or running the **Release** workflow manually from the **Actions** tab.
- Required assets: `MauiTodoApp-Windows-x64.zip` and `MauiTodoApp-Android.apk`. The release is published as soon as those two builds succeed, even if the iOS job is still queued or fails.
- Optional asset: `MauiTodoApp-iOS-Simulator.zip` is built on `macos-26-intel` with the highest preinstalled Xcode (using `-p:ValidateXcodeVersion=false` if the workload expects a newer Xcode than the runner has) and then attached directly to the release by the separate `attach-ios-asset` job as soon as it finishes. The iOS job never blocks Windows/Android publishing.
- The iOS asset is an unsigned Simulator build. A signed real-device `.ipa` requires an Apple Developer certificate and provisioning profile configured via GitHub Secrets plus a signing/publish step on macOS with Xcode.

## Repository

- GitHub: <https://github.com/Markshed-Potato/TodoApp-MAUI>
- Releases: <https://github.com/Markshed-Potato/TodoApp-MAUI/releases/latest>
- App identifier: `com.companyname.mauitodoapp`
- Windows database: `%LOCALAPPDATA%\User Name\com.companyname.mauitodoapp\Data\todo.db3`
