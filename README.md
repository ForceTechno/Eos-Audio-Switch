<p align="center">
  <img src="eas_logo.png" alt="EAS – Eos Audio Switch" width="180" />
</p>

<h1 align="center">EAS – Eos Audio Switch</h1>

<p align="center">
  Lightweight Windows 11 audio output &amp; input switcher with multi-language GUI, global hotkeys, and system tray support.
</p>

---

## Download

Grab the latest standalone `EAS.exe` from the [Releases](https://github.com/ForceTechno/Eos-Audio-Switch/releases) page — no installation required.

## Features

- **Cycle audio outputs & inputs** — displays the currently active device and total count (e.g. `(1 / 2)`) with one-click **Switch** buttons. Works with 2 or more active devices, cycling through all of them in deterministic order.
- **Global hotkeys** — configure separate system-wide hotkeys for switching audio outputs and audio inputs directly in the GUI (`Delete` / `Backspace` clears, `Esc` cancels). Hotkeys are temporarily paused while recording a new shortcut, and conflicts are reported immediately.
- **Simultaneous output & input switching** — toggle the sync checkbox (with built-in `?` help button):
  - *Unchecked*: output and input are switched independently with their own hotkeys.
  - *Checked*: the output hotkey switches **both** audio output and audio input at the same time.
- **Multi-language GUI** — automatically detects the Windows system UI language on first launch (falls back to English) and lets you switch languages live from the dropdown:
  - English (`en`)
  - Deutsch (`de`)
  - Français (`fr`)
  - Español (`es`)
  - Italiano (`it`)
  - Português (`pt`)
  - Polski (`pl`)
  - Nederlands (`nl`)
- **Start with Windows** — optional checkbox that adds/removes EAS in `HKCU\Software\Microsoft\Windows\CurrentVersion\Run` (launches minimized to tray with `--tray`).
- **Close to system tray** — optional checkbox controlling whether clicking `×` hides EAS to the tray (with quick-switch context menu) or exits completely.
- **Self-contained build** — `eas.ico` and `eas_logo.png` are embedded directly into `EAS.exe`. Settings persist in `%APPDATA%\EAS\settings.cfg`.
- **Brand color palette** — Bordeaux Red (`#741024`) and Dark Green (`#143523`), matching the EAS logo.

## Command-Line Usage

EAS can also run as a one-shot command-line tool (exits immediately after switching):

| Flag | Description |
| --- | --- |
| `--tray` (`-t`, `--minimized`) | Start the GUI minimized to the system tray. |
| `--switch-output` (`-o`) | Cycle to the next active audio output and exit. |
| `--switch-input` (`-i`) | Cycle to the next active audio input and exit. |
| `--switch-both` (`-b`) | Cycle both active audio output and input and exit. |
| `--list` (`-l`, `/list`) | Show all active audio outputs and inputs in a dialog window. |
| `--no-comm` | Do not change the default communications device when switching. |

## Project Structure

```text
Eos-Audio-Switch/
├── Localization.cs    # Multi-language strings (EN, DE, FR, ES, IT, PT, PL, NL) & auto-detection
├── AudioCore.cs       # Windows Core Audio COM interop (IMMDeviceEnumerator, IPolicyConfig)
├── HotkeyManager.cs   # Global hotkey registration (RegisterHotKey) & HotkeyBox control
├── MainForm.cs        # WinForms GUI, language selector, and system tray integration
├── Program.cs         # Entry point (single-instance GUI + CLI modes)
├── Settings.cs        # Persistent config (%APPDATA%\EAS\settings.cfg) & Windows startup
├── EAS.csproj         # .NET 8 project file (net8.0-windows, WinExe)
├── build.ps1          # Zero-SDK build script using built-in Windows PowerShell
├── build.bat          # Convenience wrapper for build.ps1
├── eas.ico            # Multi-size application icon (16–256 px)
├── eas_logo.png       # EAS brand logo
├── LICENSE            # MIT License
├── .gitignore         # .NET build artifact ignores
└── README.md          # Documentation
```

## Building from Source

### Option 1: Without .NET SDK (`build.bat`)
Requires only Windows with built-in PowerShell / .NET Framework:

```bat
build.bat
```

This compiles `EAS.exe` directly in the project folder with `eas.ico` and `eas_logo.png` embedded.

### Option 2: With .NET 8 SDK
```powershell
dotnet build -c Release
```

To publish a single-file executable:
```powershell
dotnet publish -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true
```

## How It Works

1. Queries all currently active audio endpoints via `IMMDeviceEnumerator.EnumAudioEndpoints(flow, DEVICE_STATE_ACTIVE)` (disconnected/disabled devices are ignored).
2. Sorts devices deterministically by device ID.
3. Finds the current default endpoint (`eConsole`) and sets the next endpoint `(index + 1) % count` using `IPolicyConfig.SetDefaultEndpoint` for `eConsole`, `eMultimedia`, and optionally `eCommunications`.
4. If fewer than 2 active devices exist, nothing changes and the command exits cleanly.

## License

This project is licensed under the [MIT License](LICENSE).
