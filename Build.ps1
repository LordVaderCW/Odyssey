# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
# Builds the selected Odyssey solution configuration using VS2022 MSBuild.
param(
    [ValidateSet('Debug', 'Release')][string]$Configuration = 'Release',
    [ValidateSet('x64', 'x86', 'Any CPU')][string]$Platform = 'x86'
)
$ErrorActionPreference = 'Stop'
$locator = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (!(Test-Path -LiteralPath $locator)) { throw 'Install Visual Studio 2022 with the .NET desktop development workload.' }
$msbuild = & $locator -latest -products '*' -version '[17.0,18.0)' -requires Microsoft.Component.MSBuild -find 'MSBuild\Current\Bin\MSBuild.exe' | Select-Object -First 1
if (!$msbuild) { throw 'Visual Studio 2022 MSBuild was not found.' }
& $msbuild (Join-Path $PSScriptRoot 'Odyssey.sln') /restore /t:Build "/p:Configuration=$Configuration" "/p:Platform=$Platform" /nologo /verbosity:minimal
if ($LASTEXITCODE -ne 0) { throw 'Odyssey solution build failed.' }
