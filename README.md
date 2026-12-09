# TuslakhUSB

**Download.Copy.Launch.Recovery**

A portable Windows launcher that runs the installers/apps stored on a USB drive.
Windows 7 SP1 – Windows 11 · C# Windows Forms · .NET Framework 4.8 · open source.

© Andarstudio 2026®

## USB layout

```
TuslakhUSB/
├── TuslakhUSB.exe
├── Pack.zip
└── Apps/
    ├── LibreOffice.msi
    ├── vlc.exe
    ├── MTPDriver.exe
    ├── Bluetoothfilesharing.exe
    ├── rufus.exe
    ├── chromium1011.exe
    └── chromiumvista78.1.exe
```

Extract `Pack.zip` yourself and put the files in `Apps/` (the launcher never extracts it).
Do not rename the files. The launcher finds `Apps/` through `Application.StartupPath`, so any drive letter works.

## Build (Windows)

**Visual Studio 2019/2022** – install the ".NET desktop development" workload, open `TuslakhUSB.sln`, choose **Release**, press *Build → Build Solution*.

**Command line** (.NET SDK 6+ with the .NET Framework 4.8 targeting pack):

```
dotnet build TuslakhUSB\TuslakhUSB.csproj -c Release
```

Output: `TuslakhUSB\bin\Release\net48\TuslakhUSB.exe`

## Publish to a USB drive

1. Copy `TuslakhUSB.exe` (and `TuslakhUSB.exe.config` if present) to the USB root.
2. Copy `Pack.zip` next to it, create `Apps\` and put the extracted files inside.
3. Run `TuslakhUSB.exe` from the USB – no installation needed.

Windows 7 SP1 needs .NET Framework 4.8 installed (Windows 10 1903+ and Windows 11 already include it).

## Behaviour

- Nothing runs at startup; every launch needs a click plus a confirmation showing the software name.
- `.exe` → started with `Process.Start` (ShellExecute), so UAC appears only when the program itself needs it.
- `.msi` → `msiexec.exe /i "<full quoted path>"`, interactive (no silent install).
- Rufus shows an extra warning that it can erase a USB drive.
- Missing files show a friendly message; cards are marked Available / Missing. Press **F5** to rescan.
- Never deletes or modifies installers, never extracts `Pack.zip`, never downloads anything.

## Project files

`Program.cs` entry · `MainForm.cs` UI · `SoftwareCard.cs` card control · `SoftwareCatalog.cs` software list · `SoftwareLauncher.cs` launch logic · `Theme.cs` colours · `BrandInfo.cs` name/motto/studio · `Resources/app.ico` icon placeholder (replace with your own).

## License

MIT – Andarstudio 2026®
