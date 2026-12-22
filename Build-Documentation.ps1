# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
<#
.SYNOPSIS
Generates the Odyssey SDK reference and developer guides with Doxygen.
.DESCRIPTION
Parses C#, the native Unreal adapter, and Markdown; optionally audits C# comments.
No SDK build, project dependency restore or game-data execution occurs.
Doxygen is restored as a checksum-verified portable tool under .tools/doxygen/1.18.0.
.PARAMETER DoxygenPath
Optional path to an existing Doxygen executable. Tested with version 1.18.0.
.PARAMETER SkipRestore
Uses the existing portable tool without downloading Doxygen.
.PARAMETER Open
Opens the generated HTML in the default browser after successful generation.
.PARAMETER CheckCoverage
Runs the strict source-comment audit before generation. Existing coverage gaps fail this check.
#>
[CmdletBinding()]
param(
    [string]$DoxygenPath = '',
    [switch]$SkipRestore,
    [switch]$Open,
    [switch]$CheckCoverage
)
$ErrorActionPreference = 'Stop'
$repoRoot = $PSScriptRoot
if (-not $DoxygenPath) {
    $DoxygenPath = & (Join-Path $repoRoot 'Documentation\Tools\Restore-Doxygen.ps1') -SkipDownload:$SkipRestore
}
$DoxygenPath = (Resolve-Path -LiteralPath $DoxygenPath).Path
$version = & $DoxygenPath --version
if ($LASTEXITCODE -ne 0) { throw 'Could not read the Doxygen version.' }
Write-Host ('Generating SDK documentation with Doxygen ' + $version)
Push-Location $PSScriptRoot
try {
    if ($CheckCoverage) {
        & (Join-Path $PSScriptRoot 'Documentation\Tools\Test-Documentation.ps1')
    }
    New-Item -ItemType Directory -Path 'Documentation\_reports' -Force | Out-Null
    & $DoxygenPath 'Documentation/Doxyfile'
    if ($LASTEXITCODE -ne 0) {
        throw 'Doxygen reported errors or warnings. See Documentation/_reports/doxygen-warnings.log.'
    }
    $index = Join-Path $repoRoot 'Documentation\_doxygen\html\index.html'
    if (-not (Test-Path -LiteralPath $index)) { throw 'Doxygen did not generate the site entry point.' }
    & python (Join-Path $repoRoot 'Documentation\Tools\Prepare-PublishedDocumentation.py') (Split-Path $index)
    if ($LASTEXITCODE -ne 0) { throw 'Documentation publication checks failed.' }
    $published = Join-Path $repoRoot 'Documentation\html'
    New-Item -ItemType Directory -Path $published -Force | Out-Null
    Copy-Item -Path (Join-Path (Split-Path $index) '*') -Destination $published -Recurse -Force
    $index = Join-Path $published 'index.html'
    Write-Host ('Documentation: ' + $index)
    if ($Open) { Start-Process -FilePath $index }
}
finally { Pop-Location }
