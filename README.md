# CmdPal.Extension.Shortcuts

[![CI](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/actions/workflows/ci.yml/badge.svg?branch=develop)](https://github.com/xxthunder/CmdPal.Extension.Shortcuts/actions/workflows/ci.yml)
[![codecov](https://codecov.io/gh/xxthunder/CmdPal.Extension.Shortcuts/branch/develop/graph/badge.svg)](https://codecov.io/gh/xxthunder/CmdPal.Extension.Shortcuts)

A [PowerToys Command Palette](https://learn.microsoft.com/windows/powertoys/command-palette/overview)
extension that catalogues folders of your choice into the main search: the files in them,
filtered by extension, as top-level commands that Command Palette ranks by how often and how
recently you start them. It fills the gap Keypirinha's `filescatalog` leaves when moving to
Command Palette: the built-in *Installed apps* extension searches only the Start menu, the
desktop and `PATH`.

*Shortcuts* here are the small things you start by name: scripts (`.ps1`, `.cmd`, `.bat`), links
(`.lnk`, `.url`) and programs (`.exe`), kept in folders of your own, such as `~\shortcuts`,
where [xxthunder/shortcuts](https://github.com/xxthunder/shortcuts), a keyboard-driven launcher
and automation toolkit for Windows, installs itself and its scripts. By default the extension catalogues
`%USERPROFILE%\shortcuts\**` with those six extensions; both are settings
(see [Choosing your folders](#choosing-your-folders)).
New, deleted and renamed files show up in the search without a restart. Files in a linked
subfolder (a junction or symbolic link below a pattern) still need a restart of Command Palette.

Formerly called CmdPal.Extension.Folders.

## Installing

Install *Shortcuts for Command Palette* from the Microsoft Store:
<https://apps.microsoft.com/detail/9NN0F5R302LZ>, or from Command Palette's Extension Gallery
once it is published there.

Without the Store, install it with [scoop](https://scoop.sh), from the bucket
[xxthunder-scoop-apps](https://github.com/xxthunder/xxthunder-scoop-apps):

```powershell
scoop bucket add xxthunder-scoop-apps https://github.com/xxthunder/xxthunder-scoop-apps
scoop install xxthunder-scoop-apps/cmdpal-shortcuts
```

Scoop downloads the Store-signed bundle from the GitHub release and adds it with
`Add-AppxPackage`; it needs no admin rights, no Developer Mode and no Store. `scoop update`
updates the package in place and keeps your settings; `scoop uninstall cmdpal-shortcuts`
removes it.

## Choosing your folders

After installing, open Command Palette and type *Shortcuts*. This always finds "Shortcuts:
change your settings", which opens Shortcuts' settings; while the catalogue is empty, it also
finds the hint "Shortcuts: no files found, choose your folders", which opens them too. The
settings are also in Command Palette settings, Extensions, Shortcuts.
Enter one folder per line in *Folders*; append `\**` to include everything below it, for
example `%USERPROFILE%\shortcuts\**`.

While the catalogue is empty and the example folder `%USERPROFILE%\shortcuts` is among your
folders, typing *Shortcuts* also finds "Shortcuts: create example folder". It writes
`Hello.cmd`, `Hello.ps1` and a link "Open shortcuts folder" into it. Files that already exist
are kept.

## Starting a script

A script (`.ps1`, `.bat`, `.cmd`) runs on Enter, in its own folder. A `.ps1` runs in
PowerShell 7 (`pwsh`), with your profile loaded; install it with
`winget install Microsoft.PowerShell`. Ctrl+Enter (the item's second command) opens a list of
the arguments the script was started with before, newest first, at most 10. Typing filters the
list, and its first entry runs the script with what was typed; Enter runs the selected entry.
Links and programs (`.url`, `.lnk`, `.exe`) start on Enter.

A script that exits with a code other than 0 keeps its window open with a line
"`<script> exited with code <n>.`" until a key is pressed, so its error can be read; one that
exits 0 closes its window as before. A `.ps1` runs as `pwsh -Command`, so its arguments follow
PowerShell syntax: `"a b"` and `-Name x` work, while `$`, a backtick, `;`, `#` and single quotes
are interpreted. A `.ps1` counts as failed when it ends with `exit <n>`, with a terminating
error, or when PowerShell cannot parse its arguments; one that should fail on any error sets
`$ErrorActionPreference = 'Stop'`. A `.bat` or `.cmd` that
ends with `exit <n>` instead of `exit /b <n>` closes its window anyway.

## Development

The design and the work are in the [backlog](docs/backlog/README.md), the order of the work in
the [roadmap](docs/roadmap.md). Releasing is described in [docs/releasing.md](docs/releasing.md).

### Setting up a Windows machine

Once per machine, in PowerShell 7:

1. **winget**: `winget --version` must answer. If it is not found:
   - `Get-AppxPackage Microsoft.DesktopAppInstaller` lists App Installer → its folder is missing
     from `PATH`: add `%USERPROFILE%\AppData\Local\Microsoft\WindowsApps` to your user `Path`
     (Start → "Edit environment variables for your account") and open a new terminal;
   - otherwise: `scoop install winget`.
2. **.NET 10 SDK**: `winget install Microsoft.DotNet.SDK.10`. `dotnet --list-sdks` must show
   `10.0.x [C:\Program Files\dotnet\sdk]`. Install the SDK there rather than through Scoop: a
   runtime-only `dotnet.exe` in `C:\Program Files\dotnet`, common as an app's dependency, comes
   first on the machine `PATH` and hides an SDK on the user `PATH`.
3. **Windows SDK 10.0.26100**: `winget install Microsoft.WindowsSDK.10.0.26100`. The extension's
   build generates its WinRT projection from it; without it the build fails with "Could not find
   the Windows SDK in the registry".
4. **Developer Mode**: Settings → System → For developers. Needed to register a development
   build and for the library's link tests, which create symbolic links.
5. **GitHub CLI**: `winget install GitHub.cli`, then `gh auth login`, to check out a pull
   request for its UAT.

### Building and testing

From the repository root, with the .NET 10 SDK:

```
dotnet run build.cs -- check
```

It runs every check: the library's build and tests with coverage on every system, and on
Windows also the extension's tests and its Release build. Elsewhere it prints that it skipped
the extension's part. `scripts/gate` runs the same in the .NET SDK container, so no local SDK
is needed.

To build the installable bundle (x64 and ARM64, unsigned), on Windows:

```
dotnet run build.cs -- bundle
```

### Trying a development build

On Windows, in PowerShell 7, check out the branch (or pull request) and deploy it:

```powershell
gh pr checkout <n>
.\uat.ps1
```

`uat.ps1` stops the running extension, Command Palette (`Microsoft.CmdPal.UI`) and PowerToys,
builds the extension through `build.cs`, registers its `AppxManifest.xml` and starts PowerToys
again: the one that was running, or else the one Scoop installed (`scoop install extras/powertoys`).
PowerToys starts Command Palette anew; one that kept running across a registration would list
the extension twice. A registered development build runs in place from its `bin` folder, which
is why the extension must be stopped before each build.

Windows registers no development build over an installed package of the same name, neither the
release nor an earlier development build (`0x80073CFB`). `uat.ps1` removes the installed one
first: the release through `scoop uninstall cmdpal-shortcuts` when Scoop installed it, else with
`Remove-AppxPackage`. Removing a package deletes its settings and argument history, so `uat.ps1`
copies the package's `LocalState` to `%LOCALAPPDATA%\CmdPal.Extension.Shortcuts\uat-settings`
before and into the new development build after.

Back to the release after the UAT, with the development build's settings:

```powershell
.\uat.ps1 -Release
```

It removes the development build, installs the release through Scoop
(`xxthunder-scoop-apps/cmdpal-shortcuts`) and copies the settings over the same way.

### Listing the catalogue

From the repository root, with the .NET 10 SDK:

```
dotnet run tools/catalog.cs -- --ext ".url .lnk .cmd .bat .ps1 .exe" "%USERPROFILE%\shortcuts\**" "%USERPROFILE%\shortcuts_private\**"
```

It prints one line per entry (name, folder, full path, tab-separated), then the number of
entries; without patterns or without `--ext` it prints its usage and exits with 2.

### Logos

The logos come from `src/CmdPal.Extension.Shortcuts/Assets/Source/Logo.png`, the logo of
xxthunder/shortcuts. After changing it, render them again:

```
dotnet run tools/logos.cs -- src/CmdPal.Extension.Shortcuts/Assets/Source/Logo.png src/CmdPal.Extension.Shortcuts/Assets store/gallery/icon.png
```

## License

[MIT](LICENSE). The extension derives from Microsoft's Command Palette extension template;
see [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).
