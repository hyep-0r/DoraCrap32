# DoraCrap32 — Bk Personal Edition

A harmless Windows desktop parody of a terrible operating system. It is an ordinary WinForms application and does not replace Windows, connect to unauthorized networks, modify system settings, damage files, disable security software, or install persistently.

## Current features
- Fake DoraCrap32 desktop and taskbar
- Draggable cartoon Dora avatar
- Windows SAPI text-to-speech with a Preferences toggle
- Full-screen in-app fake crash screen
- Dora Browse: fictional offline internet on the imaginary DoraWifi network
- Dora Paint: drawing canvas, colors, clear, and PNG export
- Dora Games: Minecraft 2 is a Dora Roll prank; Boots Clicker, Find the Backpack, and Swiper Says are playable mini-games
- Weather, Notes, Maps gag, Virus Protection, Preferences, File Explorer gag, and Uninstall gag
- Ctrl+Shift+Esc triggers Dora's Task Manager complaint

## Requirements
- Windows 10 or 11
- .NET 8 SDK
- Visual Studio 2022 optional

## Build and run
```powershell
dotnet restore DoraCrap32.sln
dotnet build DoraCrap32.sln
dotnet run --project src/DoraCrap32/DoraCrap32.csproj
```

## Notes
DoraWifi and Dora Browse are fictional offline simulations. No Wi-Fi password or real network access is used. Speech uses Windows SAPI if available. The desktop clock is intentionally frozen.

## License
GPL-3.0. See [LICENSE](LICENSE).
