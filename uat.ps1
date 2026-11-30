# Deploys the checked-out branch for a UAT (Windows, PowerShell 7): stops the running extension,
# Command Palette and PowerToys, builds the extension through build.cs, registers its package, restarts PowerToys.
# The installed package, the release (through Scoop when Scoop installed it) or an earlier build, is removed
# first, with its settings carried over.
# Run from anywhere: .\uat.ps1
# Back to the release afterwards, with the build's settings: .\uat.ps1 -Release
param([switch]$Release)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'

$packageName = 'karnomag.ShortcutsforCommandPalette'
$scoopApp = 'cmdpal-shortcuts'
$scoopRoot = if ($env:SCOOP) { $env:SCOOP } else { "$env:USERPROFILE\scoop" }
# Outside the package: Windows deletes a package's LocalState together with the package.
$settingsBackup = Join-Path $env:LOCALAPPDATA 'CmdPal.Extension.Shortcuts\uat-settings'

function Stop-Running([string]$Name) {
    $processes = @(Get-Process -Name $Name -ErrorAction SilentlyContinue)
    if ($processes.Count -eq 0) {
        Write-Host "$Name was not running"
        return $null
    }
    $processes | Stop-Process
    Write-Host "Stopped $Name (pid $($processes.Id -join ', '))"
    return $processes[0].Path
}

function Get-Installed {
    return Get-AppxPackage -Name $packageName
}

function Get-LocalState($Package) {
    return Join-Path $env:LOCALAPPDATA "Packages\$($Package.PackageFamilyName)\LocalState"
}

# Copies the package's LocalState (settings.json, history.json) to the backup; an empty one leaves the backup as it was.
function Save-Settings($Package) {
    $localState = Get-LocalState $Package
    if (-not (Test-Path $localState) -or @(Get-ChildItem $localState -Force).Count -eq 0) {
        Write-Host "No settings to keep in $localState"
        return
    }
    if (Test-Path $settingsBackup) { Remove-Item $settingsBackup -Recurse -Force }
    New-Item -ItemType Directory -Path $settingsBackup -Force | Out-Null
    Copy-Item -Path (Join-Path $localState '*') -Destination $settingsBackup -Recurse -Force
    Write-Host "Saved settings from $localState to $settingsBackup"
}

function Restore-Settings {
    if (-not (Test-Path $settingsBackup)) {
        Write-Host "No saved settings in $settingsBackup"
        return
    }
    $localState = Get-LocalState (Get-Installed)
    New-Item -ItemType Directory -Path $localState -Force | Out-Null
    Copy-Item -Path (Join-Path $settingsBackup '*') -Destination $localState -Recurse -Force
    Write-Host "Restored settings from $settingsBackup to $localState"
}

function Remove-Release {
    if (Test-Path (Join-Path $scoopRoot "apps\$scoopApp")) {
        scoop uninstall $scoopApp
    } else {
        Get-Installed | Remove-AppxPackage
    }
    if (Get-Installed) { throw "$packageName is still installed after removing the release." }
    Write-Host "Removed the release"
}

function Start-PowerToys([string]$RunningPath) {
    $candidates = @($RunningPath, "$scoopRoot\apps\powertoys\current\PowerToys.exe")
    $exe = $candidates | Where-Object { $_ -and (Test-Path $_) } | Select-Object -First 1
    if ($exe) {
        Start-Process $exe
        Write-Host "Started $exe"
    } else {
        Write-Host "PowerToys.exe not found; looked in: $($candidates -join ', ')"
    }
}

Stop-Running CmdPal.Extension.Shortcuts | Out-Null
# Command Palette runs on its own; PowerToys ends it only when the module is disabled, and a
# Command Palette that outlives a registration lists the extension once more.
Stop-Running Microsoft.CmdPal.UI | Out-Null
$powerToysPath = Stop-Running PowerToys

$installed = Get-Installed

if ($Release) {
    if ($installed -and -not $installed.IsDevelopmentMode) {
        Write-Host "The release is already installed"
    } else {
        if ($installed) {
            Save-Settings $installed
            $installed | Remove-AppxPackage
            Write-Host "Removed the development build"
        }
        # Scoop that still lists the app whose package is gone would only say "already installed".
        if (Test-Path (Join-Path $scoopRoot "apps\$scoopApp")) { scoop uninstall $scoopApp }
        scoop install "xxthunder-scoop-apps/$scoopApp"
        $releasePackage = Get-Installed
        if (-not $releasePackage -or $releasePackage.IsDevelopmentMode) { throw "scoop install did not install the release of $packageName." }
        Restore-Settings
    }
    Start-PowerToys $powerToysPath
    exit 0
}

dotnet run "$PSScriptRoot/build.cs" -- extension
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }

$manifests = @(Get-ChildItem "$PSScriptRoot/src/CmdPal.Extension.Shortcuts/bin/x64/Debug" -Recurse -Filter AppxManifest.xml)
if ($manifests.Count -ne 1) {
    throw "Expected one AppxManifest.xml under src/CmdPal.Extension.Shortcuts/bin/x64/Debug, found $($manifests.Count)."
}

# Windows registers no development build over an installed package of the same name, the release or an
# earlier build (0x80073CFB), so the installed one goes first; removing it deletes its settings, saved before.
if ($installed) {
    Save-Settings $installed
    if ($installed.IsDevelopmentMode) {
        $installed | Remove-AppxPackage
        Write-Host "Removed the development build"
    } else {
        Remove-Release
    }
}

Add-AppxPackage -Register $manifests[0].FullName
Write-Host "Registered $($manifests[0].FullName)"

# Also after a run that failed between removing and restoring: the backup is still there.
if (-not (Test-Path (Join-Path (Get-LocalState (Get-Installed)) 'settings.json'))) { Restore-Settings }

Start-PowerToys $powerToysPath
