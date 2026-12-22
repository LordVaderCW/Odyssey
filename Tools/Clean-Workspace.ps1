# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
<#
.SYNOPSIS
Lists disposable workspace files; use -Apply to remove them.
.DESCRIPTION
Preserves tracked files, runtime applications, models, game content, Unreal
Content/Saved/Config, source backups, and diagnostic evidence. Refuses linked
directories and files outside this checkout. Close builds and editors first.
Package-cache cleanup requires -IncludePackageCache and refuses any symbolic
links in Build/Tools; installed environments using hard links remain intact.
#>
[CmdletBinding(SupportsShouldProcess)]
param([switch]$Apply, [switch]$IncludePackageCache)
$ErrorActionPreference = 'Stop'
$root = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
if (!(Test-Path -LiteralPath (Join-Path $root 'Odyssey.sln'))) {
    throw 'Run this script from an Odyssey checkout.'
}
$tracked = @(& git -C $root ls-files)
if ($LASTEXITCODE -ne 0) { throw 'Git file inventory failed.' }
$trackedSet = [Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
foreach ($path in $tracked) { [void]$trackedSet.Add($path) }
$candidates = [Collections.Generic.List[object]]::new()

function Add-Candidate([string]$Path) {
    $full = [IO.Path]::GetFullPath($Path)
    if (!$full.StartsWith($root + '\', [StringComparison]::OrdinalIgnoreCase)) {
        throw "Outside workspace: $full"
    }
    if (!(Test-Path -LiteralPath $full)) { return }
    # Check ancestors too: a file inside a junction must never be a target.
    $ancestor = $full
    while ($ancestor -ne $root) {
        if ((Get-Item -LiteralPath $ancestor -Force).Attributes -band [IO.FileAttributes]::ReparsePoint) {
            throw "Linked path cannot be cleaned: $ancestor"
        }
        $ancestor = [IO.Path]::GetDirectoryName($ancestor)
    }
    if ($candidates | Where-Object { $full -eq $_.FullPath -or $full.StartsWith($_.FullPath + '\', [StringComparison]::OrdinalIgnoreCase) }) { return }
    $item = Get-Item -LiteralPath $full -Force
    $nodes = @($item)
    if ($item.PSIsContainer) { $nodes += @(Get-ChildItem -LiteralPath $full -Recurse -Force) }
    if ($nodes | Where-Object { $_.Attributes -band [IO.FileAttributes]::ReparsePoint }) {
        throw "Linked content cannot be cleaned: $full"
    }
    foreach ($node in $nodes) {
        $relative = $node.FullName.Substring($root.Length + 1).Replace('\', '/')
        if ($trackedSet.Contains($relative)) { throw "Tracked content cannot be cleaned: $relative" }
    }
    $bytes = ($nodes | Where-Object { !$_.PSIsContainer } | Measure-Object Length -Sum).Sum
    $candidates.Add([pscustomobject]@{
        FullPath = $full
        Path = $full.Substring($root.Length + 1)
        Bytes = [long]$bytes
        Directory = $item.PSIsContainer
    })
}

foreach ($relative in @('.vs', 'tmp', 'Build/obj', 'Documentation/_doxygen', 'Documentation/_site')) {
    Add-Candidate (Join-Path $root $relative)
}
foreach ($relative in @('Build/Unreal', 'Unreal/Build', 'Unreal/OdysseySDK')) {
    $scope = Join-Path $root $relative
    if (!(Test-Path -LiteralPath $scope)) { continue }
    $directories = Get-ChildItem -LiteralPath $scope -Directory -Recurse -Force |
        Where-Object { $_.Name -in @('Intermediate', 'DerivedDataCache') } |
        Sort-Object { $_.FullName.Length }
    foreach ($directory in $directories) { Add-Candidate $directory.FullName }
    Get-ChildItem -LiteralPath $scope -File -Recurse -Force |
        Where-Object { $_.Extension -in @('.pdb', '.ilk', '.ipdb', '.iobj') } |
        ForEach-Object { Add-Candidate $_.FullName }
}
$backups = Join-Path $root 'Build/Backups'
if (Test-Path -LiteralPath $backups) {
    Get-ChildItem -LiteralPath $backups -File -Recurse -Force |
        Where-Object { $_.Name -match '\.(pdb|dll|exe|ilk|obj|pch|lib|exp)(\.replaced)?$' } |
        ForEach-Object { Add-Candidate $_.FullName }
}
if ($IncludePackageCache) {
    $toolRoot = Join-Path $root 'Build/Tools'
    if (Test-Path -LiteralPath $toolRoot) {
        $toolNodes = @(Get-Item -LiteralPath $toolRoot -Force) + @(Get-ChildItem -LiteralPath $toolRoot -Recurse -Force)
        if ($toolNodes | Where-Object { $_.Attributes -band [IO.FileAttributes]::ReparsePoint }) {
            throw 'Package-cache cleanup refused: an installed tool uses symbolic links.'
        }
    }
    Add-Candidate (Join-Path $root 'Build/Tools/MambaRoot/pkgs')
}

$candidates | Select-Object Path, @{Name='GiB'; Expression={[math]::Round($_.Bytes / 1GB, 3)}} | Format-Table -AutoSize
$total = ($candidates | Measure-Object Bytes -Sum).Sum
Write-Host ('Candidate file sizes: {0:N2} GiB (hard links may reduce actual disk space reclaimed).' -f ($total / 1GB))
if (!$Apply) { Write-Host 'Preview only. Run with -Apply to remove these files.'; return }
foreach ($candidate in $candidates) {
    if ($PSCmdlet.ShouldProcess($candidate.FullPath, 'Remove disposable workspace output')) {
        if ($candidate.Directory) { Remove-Item -LiteralPath $candidate.FullPath -Recurse -Force }
        else { Remove-Item -LiteralPath $candidate.FullPath -Force }
    }
}
Write-Host 'Cleanup complete. Compiler and IDE caches regenerate on demand.'
