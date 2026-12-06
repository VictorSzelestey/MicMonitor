# Mic Monitor

A small Windows utility for monitoring a selected microphone. It uses Windows' **Listen to this device** setting where supported and direct audio monitoring for microphones without that setting. It lives in the notification area and toggles with **PgUp**.

## Features

- Pick an active microphone in Settings.
- Choose the included soft glass cue, no cue, or a WAV/MP3 file of your choice.
- Choose English, Hungarian, Russian, Ukrainian, Polish, or Czech. English is the default for new installs.
- Keep the app in the notification area; close hides it, and the tray menu can exit it.
- Glass-themed interface.

## Download and run

Download [`MicMonitor.exe`](MicMonitor.exe) from this repository (open the file and click **Download raw file**, or clone the repo) and run it on Windows 10 or 11 with the [.NET 8 Desktop Runtime](https://dotnet.microsoft.com/download/dotnet/8.0) installed. Administrator rights are not required. Direct monitoring plays through the current default Windows output device.

> The executable is not code-signed, so Windows SmartScreen or an antivirus may warn about it. The full source is in this repository, so you can review it and build it yourself.

## Hotkey

PgUp is a global toggle while Mic Monitor is running, and the key is intercepted so other apps do not receive it. To do this the app installs a low-level keyboard hook. The hook only reacts to PgUp; every other key is passed straight through, and no keystrokes are logged or stored. Exit the app from its notification-area menu to release the hotkey.

## Build from source

Requires the .NET 8 SDK on Windows.

```powershell
dotnet publish MicMonitor.csproj -c Release -r win-x64 --self-contained false -p:PublishSingleFile=true -p:IncludeAllContentForSelfExtract=true -o publish
```

The result is `publish/MicMonitor.exe`.

## Project structure

```
Program.cs                    entry point, single-instance handling
Settings/AppSettings.cs       settings stored in %APPDATA%
Localization/LanguageText.cs  UI strings for all languages
Audio/                        microphone monitoring, Windows "Listen to this device", cue sound
UI/                           main window, settings, about, glass-style controls
```

## Settings

The selected microphone and sound preferences are stored in `%APPDATA%\Mic Monitor\settings.json`.

## Author

[Szelestey](https://github.com/VictorSzelestey)

[Support the creator on DonationAlerts](https://www.donationalerts.com/r/victorszelestey)

## License

[MIT](LICENSE). The bundled `soft-glass.wav` is an original synthesized UI cue. NAudio is included via NuGet (MIT license).
