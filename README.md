# DoraCrap32 — Bk Personal Edition

A harmless Windows desktop parody of a terrible operating system. It is an ordinary WinForms application: it does **not** replace Windows, modify system settings, damage files, disable security software, or install itself persistently.

## Current build

- Fake DoraCrap32 desktop and taskbar
- Draggable Dora character placeholder
- Windows SAPI text-to-speech, with a Preferences toggle and voice test
- Full-screen in-app fake crash screen (press Escape or use the restart button to dismiss)
- Dora Browse with embedded Microsoft Edge WebView2, address bar, search, back, forward, and reload
- Weather, Notes, Maps gag, Paint launcher, Virus Protection, Preferences, File Explorer gag, and Uninstall gag
- Ctrl+Shift+Esc triggers Dora's Task Manager complaint

## Requirements

- Windows 10 or 11
- .NET 8 SDK
- Microsoft Edge WebView2 Runtime (usually already present on Windows 11)
- Visual Studio 2022 (optional; the .NET CLI is enough)

## Build and run

Install the .NET 8 SDK from https://dotnet.microsoft.com/download/dotnet/8.0, then open a terminal in the repository folder and run:

```powershell
dotnet restore DoraCrap32.sln
dotnet build DoraCrap32.sln
dotnet run --project src/DoraCrap32/DoraCrap32.csproj
```

To publish a self-contained Windows build:

```powershell
dotnet publish src/DoraCrap32/DoraCrap32.csproj -c Release -r win-x64 --self-contained true
```

The output will be under `src/DoraCrap32/bin/Release/net8.0-windows/win-x64/publish/`.

## Notes

Speech uses Windows SAPI if available. Web browsing uses WebView2; if its runtime is missing, Dora Browse warns and attempts to open the default browser. The clock is intentionally frozen. Dora is currently a draggable placeholder; artwork can be added under `Assets/`.

## License

GPL-3.0. See [LICENSE](LICENSE).
