# Stages the Windows build output for packaging.
#
#   <OutDir>/app/                      published app (no .pdb) + config.json
#   <OutDir>/wpe/rgbwallpaper/         project.json (Wallpaper Engine)
#   <OutDir>/lively-info/              LivelyInfo.json (Lively Wallpaper)
#
# A single wallpaper serves every display: each instance picks its UDP port from the display it
# runs on (primary = BasePort, the others BasePort + 1, + 2, ... left to right).
#
# Usage: ./stage.ps1 -PublishDir <dotnet publish -r win-x64 output> -OutDir <staging dir> [-Version 1.2.3]
param(
    [Parameter(Mandatory)] [string] $PublishDir,
    [Parameter(Mandatory)] [string] $OutDir,
    [string] $Version = '0.0.0',
    [int] $BasePort = 8133
)

$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')

$app = Join-Path $OutDir 'app'
$wpe = Join-Path $OutDir 'wpe/rgbwallpaper'
$livelyInfo = Join-Path $OutDir 'lively-info'
Remove-Item $OutDir -Recurse -Force -ErrorAction SilentlyContinue
New-Item -ItemType Directory -Force $app, $wpe, $livelyInfo | Out-Null

# Shared app files. Debug symbols (the native .pdb files alone are ~200 MB) are not needed at runtime.
Copy-Item (Join-Path $PublishDir '*') $app -Recurse
Get-ChildItem $app -Recurse -Filter *.pdb | Remove-Item -Force

# A portable (non-AOT) publish also carries native libs for Linux/macOS/Android; drop everything but win-*.
# The NativeAOT publish (-r win-x64) has no runtimes folder: the native libs sit next to the exe.
$runtimes = Join-Path $app 'runtimes'
if (Test-Path $runtimes) {
    Get-ChildItem $runtimes -Directory | Where-Object { $_.Name -notlike 'win-*' } | Remove-Item -Recurse -Force
}

$utf8 = [System.Text.UTF8Encoding]::new($false)

# "BasePort" (not "Port") enables the per-display port; a "Port" entry would pin every display to one port.
[IO.File]::WriteAllText((Join-Path $app 'config.json'), "{`n  `"BasePort`": $BasePort`n}`n", $utf8)

# Open-ended: there is no display limit, display N uses BasePort + N - 1.
$ports = ((0..2 | ForEach-Object { $BasePort + $_ }) -join ', ') + ', ...'

# --- Wallpaper Engine ---
$project = (Get-Content (Join-Path $root 'wpe/project.template.json') -Raw).Replace('__PORTS__', $ports)
[IO.File]::WriteAllText((Join-Path $wpe 'project.json'), $project, $utf8)

# --- Lively Wallpaper: LivelyInfo.json (the installer adds the shared app files + thumb.gif) ---
$info = [ordered]@{
    AppVersion     = '2.2.0.0'
    Title          = 'RGB Wallpaper'
    Thumbnail      = 'thumb.gif'
    Preview        = $null
    Desc           = "Primary display uses port $BasePort, other displays $($BasePort + 1), $($BasePort + 2), ... (left to right)"
    Author         = "I'm Not MentaL"
    License        = 'MIT'
    Contact        = 'https://gitlab.com/OpenRGBDevelopers/OpenRGBWallpaperEnginePlugin'
    Type           = 0
    FileName       = 'Wallpaper-UI.exe'
    Arguments      = $null
    IsAbsolutePath = $false
    Id             = $null
    Tags           = $null
    Version        = 3
}
[IO.File]::WriteAllText((Join-Path $livelyInfo 'LivelyInfo.json'), ($info | ConvertTo-Json), $utf8)

Write-Host "Staged single multi-display wallpaper into $OutDir (ports $ports)"
