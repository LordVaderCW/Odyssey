# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
<#
.SYNOPSIS
Checks C# XML comment coverage and structure without compiling the SDK.
.DESCRIPTION
Uses the Roslyn parser shipped with VS2022. Writes a coverage report under
Documentation/_reports and fails on missing summaries, parameter tags, malformed
XML or source-file licence notices. Explicitly documented contract gaps are counted.
#>
[CmdletBinding()]
param()
$ErrorActionPreference = 'Stop'
$repoRoot = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\..'))
$vswherePath = Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio\Installer\vswhere.exe'
if (-not (Test-Path -LiteralPath $vswherePath)) { throw 'VS2022 vswhere.exe was not found.' }
$vsRoot = & $vswherePath -latest -products '*' -version '[17.0,18.0)' -requires Microsoft.Component.MSBuild -property installationPath
if (-not $vsRoot) { throw 'Install VS2022 with MSBuild and the .NET desktop workload.' }
$roslyn = Join-Path $vsRoot 'MSBuild\Current\Bin\Roslyn'
$csi = Join-Path $roslyn 'csi.exe'
if (-not (Test-Path -LiteralPath $csi)) { throw ('Roslyn script runner not found: ' + $csi) }
& $csi ('/r:' + (Join-Path $roslyn 'Microsoft.CodeAnalysis.dll')) `
    ('/r:' + (Join-Path $roslyn 'Microsoft.CodeAnalysis.CSharp.dll')) `
    (Join-Path $PSScriptRoot 'AuditDocumentation.csx') $repoRoot
if ($LASTEXITCODE -ne 0) { throw 'Source documentation checks failed. See Documentation/_reports/coverage.txt.' }
