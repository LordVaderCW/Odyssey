# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
<#
.SYNOPSIS
Restores the official portable Doxygen distribution into the ignored workspace tool directory.
.DESCRIPTION
Pins Doxygen 1.18.0 and verifies its ZIP against the SHA-256 published at
https://www.doxygen.nl/download.html. Does not install globally or change PATH.
.PARAMETER SkipDownload
Requires the portable executable to exist already; performs no network request.
#>
[CmdletBinding()]
param([switch]$SkipDownload)
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
$toolDirectory = Join-Path $repoRoot '.tools\doxygen\1.18.0'
$executable = Join-Path $toolDirectory 'doxygen.exe'
if (Test-Path -LiteralPath $executable) { return $executable }
if ($SkipDownload) { throw 'Portable Doxygen is absent. Run without -SkipRestore or supply -DoxygenPath.' }
New-Item -ItemType Directory -Path $toolDirectory -Force | Out-Null
$archive = Join-Path $toolDirectory 'doxygen-1.18.0.windows.x64.bin.zip'
$uri = 'https://www.doxygen.nl/files/doxygen-1.18.0.windows.x64.bin.zip'
Write-Host 'Restoring official Doxygen 1.18.0 (portable Windows x64)...'
Invoke-WebRequest -Uri $uri -OutFile $archive -UseBasicParsing
$expected = 'e84f54cfd49ef06b0b16536056dbec0c496323de28abcce53a4269463de35eaf'
if ((Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash -ne $expected) {
    throw 'Doxygen archive checksum mismatch; the archive has not been executed or extracted.'
}
Expand-Archive -LiteralPath $archive -DestinationPath $toolDirectory -Force
if (-not (Test-Path -LiteralPath $executable)) { throw 'The verified archive did not contain doxygen.exe.' }
return $executable
