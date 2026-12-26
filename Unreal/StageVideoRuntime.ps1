# Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
param(
    [string]$PluginDirectory=(Join-Path $PSScriptRoot 'OdysseySDK'),
    [string]$FFmpegDirectory
)
$ErrorActionPreference='Stop'
if (!$FFmpegDirectory) {
    $command=Get-Command ffmpeg.exe -ErrorAction SilentlyContinue
    if (!$command) { throw 'Supply -FFmpegDirectory containing a standalone Windows FFmpeg build and ffprobe.' }
    $FFmpegDirectory=Split-Path -Parent $command.Source
}
$destination=Join-Path ([IO.Path]::GetFullPath($PluginDirectory)) 'Binaries/ThirdParty/FFmpeg'
New-Item -ItemType Directory -Path $destination -Force | Out-Null
foreach($name in @('ffmpeg.exe','ffprobe.exe')) {
    $source=Join-Path $FFmpegDirectory $name
    if (!(Test-Path -LiteralPath $source)) { throw "Missing video runtime: $source" }
    & $source -version *> $null
    if ($LASTEXITCODE -ne 0) { throw "Cannot run video runtime: $source" }
    Copy-Item -LiteralPath $source -Destination (Join-Path $destination $name) -Force
}
# Keep the exact build identification and its reported licence with the executables.
& (Join-Path $destination 'ffmpeg.exe') -version 2>&1 | Set-Content -LiteralPath (Join-Path $destination 'BUILD.txt') -Encoding UTF8
& (Join-Path $destination 'ffmpeg.exe') -L 2>&1 | Set-Content -LiteralPath (Join-Path $destination 'LICENSE-FFmpeg.txt') -Encoding UTF8
@'
FFmpeg and ffprobe provide local video demuxing and decoding. They run as separate,
hidden processes and receive no audio streams. See BUILD.txt and LICENSE-FFmpeg.txt
for the exact bundled build and its licence. FFmpeg project: https://ffmpeg.org/
Redistributors must provide corresponding source and dependency notices required
by the selected build's licence. Stage a standalone build; DLL-dependent builds
require their matching DLLs and notices to be supplied alongside these tools.
'@ | Set-Content -LiteralPath (Join-Path $destination 'README.txt') -Encoding UTF8
Write-Output "Staged video runtime: $destination"
