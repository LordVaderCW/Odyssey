# Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
param(
    [string]$EngineDirectory='E:/Epic Unreal Engine/UE_5.6',
    [string]$PluginDirectory=(Join-Path $PSScriptRoot '../Build/Unreal/FacePreviewPackage/HostProject/Plugins/OdysseySDK')
)
$ErrorActionPreference='Stop'
$plugin=[IO.Path]::GetFullPath($PluginDirectory)
if(!(Test-Path -LiteralPath (Join-Path $plugin 'Binaries/Win64/UnrealEditor-OdysseySDKEditor.dll'))){throw 'Build the editor plugin first, or supply -PluginDirectory.'}
$directory=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../Build/Diagnostics/VideoPerformance'))
$report=Join-Path $directory ([Guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory -Force -Path $report | Out-Null
New-Item -ItemType Directory -Force -Path (Join-Path $directory 'Content') | Out-Null
$project=Join-Path $directory 'VideoPerformanceTests.uproject'
@{FileVersion=3;EngineAssociation='5.6';Plugins=@(@{Name='OdysseySDK';Enabled=$true});AdditionalPluginDirectories=@($plugin)} |
    ConvertTo-Json -Depth 5 | Set-Content -LiteralPath $project -Encoding UTF8
function Quote-Path([string]$Value){if($Value.Contains('"')){throw 'A path cannot contain a quotation mark.'};return '"'+$Value.TrimEnd('\')+'"'}
$tests='Odyssey.DNA.VideoPerformance+Odyssey.DNA.CameraCapture+Odyssey.DNA.CameraLiveLinkRecording+Odyssey.DNA.CameraHeadMotion+Odyssey.DNA.CameraHeadRecording+Odyssey.DNA.WebcamSelection'
$arguments=@((Quote-Path $project),'/Engine/Maps/Entry','-unattended','-nop4','-nosplash','-NullRHI','-nosound','-NoLiveCoding',
    ('-EditorLayoutINI='+(Quote-Path (Join-Path $report 'TestLayout.ini'))),
    ('-ExecCmds="Automation RunTests '+$tests+'"'),'-TestExit="Automation Test Queue Empty"',
    ('-ReportExportPath='+(Quote-Path $report)),('-abslog='+(Quote-Path (Join-Path $report 'Unreal.log'))))
$process=Start-Process -FilePath (Join-Path $EngineDirectory 'Engine/Binaries/Win64/UnrealEditor-Cmd.exe') -ArgumentList $arguments -WindowStyle Hidden -PassThru
$deadline=[DateTime]::UtcNow.AddMinutes(10)
while(!$process.HasExited){if([DateTime]::UtcNow -gt $deadline){Stop-Process -Id $process.Id;throw "Automation timed out. See $report"};Start-Sleep -Seconds 2;$process.Refresh()}
if($process.ExitCode -ne 0){throw "Unreal automation exited with $($process.ExitCode). See $report"}
$index=Join-Path $report 'index.json'
if(!(Test-Path -LiteralPath $index)){throw "No test report. See $report"}
$result=Get-Content -LiteralPath $index -Raw | ConvertFrom-Json
if($result.failed -ne 0 -or ($result.succeeded+$result.succeededWithWarnings) -lt 7){throw "Video performance tests did not all pass. See $index"}
Write-Output "Video performance tests passed: $index"
