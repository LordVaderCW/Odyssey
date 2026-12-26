# Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
param(
    [string]$EngineDirectory='E:/Epic Unreal Engine/UE_5.6',
    [string]$PluginDirectory=(Join-Path $PSScriptRoot '../Build/Unreal/FacePreviewPackage/HostProject/Plugins/OdysseySDK'),
    [string]$TestFilter='Odyssey.DNA.Project'
)
$ErrorActionPreference='Stop'
$plugin=[IO.Path]::GetFullPath($PluginDirectory)
$folder=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../Build/Diagnostics/DNAProject/Automation'))
[IO.Directory]::CreateDirectory($folder) | Out-Null
[IO.Directory]::CreateDirectory((Join-Path $folder 'Content')) | Out-Null
$project=Join-Path $folder 'DNAProjectTests.uproject'
@{FileVersion=3;EngineAssociation='5.6';Plugins=@(@{Name='OdysseySDK';Enabled=$true});AdditionalPluginDirectories=@($plugin)} |
    ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $project -Encoding UTF8
$report=Join-Path $folder ([Guid]::NewGuid().ToString('N'))
[IO.Directory]::CreateDirectory($report) | Out-Null
function Quote-Path([string]$Path){if($Path.Contains('"')){throw 'Invalid path'};return '"'+$Path+'"'}
$arguments=@((Quote-Path $project),'/Engine/Maps/Entry','-unattended','-nop4','-nosplash','-NullRHI','-nosound','-NoLiveCoding',
    ('-EditorLayoutINI='+(Quote-Path (Join-Path $report 'TestLayout.ini'))),
    ('-ExecCmds="Automation RunTests '+$TestFilter+'"'),'-TestExit="Automation Test Queue Empty"',
    ('-ReportExportPath='+(Quote-Path $report)),('-abslog='+(Quote-Path (Join-Path $report 'Unreal.log'))))
$process=Start-Process -FilePath (Join-Path $EngineDirectory 'Engine/Binaries/Win64/UnrealEditor-Cmd.exe') -ArgumentList $arguments -WindowStyle Hidden -PassThru
$deadline=[DateTime]::UtcNow.AddMinutes(10)
while(!$process.HasExited){if([DateTime]::UtcNow -gt $deadline){Stop-Process -Id $process.Id;throw "Test timed out: $report"};Start-Sleep -Seconds 2;$process.Refresh()}
if($process.ExitCode -ne 0){throw "Unreal test process failed: $report"}
$index=Join-Path $report 'index.json'
$result=Get-Content -LiteralPath $index -Raw | ConvertFrom-Json
if($result.failed -ne 0 -or ($result.succeeded+$result.succeededWithWarnings) -lt 1){throw "DNA project tests failed: $index"}
Write-Output "DNA project tests passed: $index"
