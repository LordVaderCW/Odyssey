# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
# Runs Unreal automation in an owned test project; game paths are optional explicit inputs.
param(
    [string]$EngineDirectory = 'E:\Epic Unreal Engine\UE_5.6',
    [string]$PluginDirectory = (Join-Path $PSScriptRoot '..\Build\Unreal\OdysseySDK'),
    [string]$KotORDirectory = '',
    [string]$KotOR2Directory = ''
)
$ErrorActionPreference = 'Stop'
$plugin = [IO.Path]::GetFullPath($PluginDirectory)
$editor = Join-Path $EngineDirectory 'Engine\Binaries\Win64\UnrealEditor-Cmd.exe'
if (!(Test-Path -LiteralPath $editor)) { throw "Unreal editor not found: $editor" }
if (!(Test-Path -LiteralPath (Join-Path $plugin 'Binaries\Win64\UnrealEditor-OdysseySDK.dll'))) {
    throw 'Build the plugin first, or supply a built PluginDirectory.'
}
$testDirectory = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..\Build\Unreal\TestHost'))
New-Item -ItemType Directory -Path $testDirectory -Force | Out-Null
$project = Join-Path $testDirectory 'OdysseyPluginTest.uproject'
@{
    FileVersion = 3
    EngineAssociation = '5.6'
    DisableEnginePluginsByDefault = $true
    Plugins = @(@{ Name = 'OdysseySDK'; Enabled = $true })
    AdditionalPluginDirectories = @($plugin)
} | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath $project -Encoding UTF8
$report = Join-Path $testDirectory ('Reports\' + [Guid]::NewGuid().ToString('N'))
# Quotes an Unreal command-line path and rejects embedded quotation marks.
function Quote-UnrealPath([string]$Value) {
    if ($Value.Contains('"')) { throw 'A path cannot contain a quotation mark.' }
    return '"' + $Value.TrimEnd('\') + '"'
}
$editorArguments = @((Quote-UnrealPath $project), '-unattended', '-nop4', '-nosplash', '-NullRHI', '-nosound', '-NoLiveCoding',
    '-ExecCmds="Automation RunTests Odyssey.SDK"', '-TestExit="Automation Test Queue Empty"',
    ('-ReportExportPath=' + (Quote-UnrealPath $report)), ('-abslog=' + (Quote-UnrealPath "$testDirectory\OdysseyTests.log")))
if ($KotORDirectory) { $editorArguments += '-OdysseyTestGame1=' + (Quote-UnrealPath $KotORDirectory) }
if ($KotOR2Directory) { $editorArguments += '-OdysseyTestGame2=' + (Quote-UnrealPath $KotOR2Directory) }
$process = Start-Process -FilePath $editor -ArgumentList ($editorArguments -join ' ') -WindowStyle Hidden -PassThru -Wait
if ($process.ExitCode -ne 0) { throw "Unreal automation failed. See $testDirectory\OdysseyTests.log" }
$resultFile = Join-Path $report 'index.json'
if (!(Test-Path -LiteralPath $resultFile)) { throw 'Unreal did not produce an automation report.' }
$result = Get-Content -LiteralPath $resultFile -Raw | ConvertFrom-Json
if ($result.failed -ne 0 -or ($result.succeeded + $result.succeededWithWarnings) -lt 2) {
    throw "Odyssey automation did not pass both tests. See $resultFile"
}
Write-Output "Odyssey Unreal tests passed. Report: $resultFile"
