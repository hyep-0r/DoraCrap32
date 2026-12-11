# DoraCrap32 — Bk Personal Edition

A harmless Windows desktop parody of a terrible operating system. It is an ordinary WinForms application: it does **not** replace Windows, modify system settings, damage files, disable security software, or install itself persistently.

## Current build

- Fake DoraCrap32 desktop and taskbar
- Dora pop-up dialogue and optional Windows SAPI speech
- Fake in-app crash screen
- Dora Browse, Weather, Notes, Maps gag, Paint launcher, Virus Protection, Preferences, File Explorer gag, and Uninstall gag
- Ctrl+Shift+Esc triggers Dora's Task Manager complaint

## Requirements

- Windows 10 or 11
- .NET 8 SDK
- Visual Studio 2022 (optional; the .NET CLI is enough)

## Build and run

1. Install the **.NET 8 SDK** from https://dotnet.microsoft.com/download/dotnet/8.0
2. Download this repository or clone it.
3. Open a terminal in the repository folder.
4. Run:

```powershell
dotnet build DoraCrap32.sln
dotnet run --project src/DoraCrap32/DoraCrap32.csproj
```

To publish a self-contained Windows build:

```powershell
dotnet publish src/DoraCrap32/DoraCrap32.csproj -c Release -r win-x64 --self-contained true
```

The output will be under `src/DoraCrap32/bin/Release/net8.0-windows/win-x64/publish/`.

## Notes

Speech uses the Windows SAPI voice if one is available. If speech is unavailable, the app still works and displays the dialogue as text. The clock is intentionally frozen. The Dora character panel is currently a placeholder; artwork can be added later under `Assets/`.

## License

GPL-3.0. See [LICENSE](LICENSE).
