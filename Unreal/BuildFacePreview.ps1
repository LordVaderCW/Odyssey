# Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
param([string]$EngineDirectory='E:\Epic Unreal Engine\UE_5.6', [switch]$SkipBuild)
$ErrorActionPreference='Stop'
$workspace=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$buildRoot=Join-Path $workspace 'Build/Unreal'
$package=[IO.Path]::GetFullPath((Join-Path $buildRoot 'FacePreviewPackage'))
$hostDirectory=Join-Path $buildRoot 'FacePreviewHost'
$version=Get-Content -LiteralPath (Join-Path $EngineDirectory 'Engine/Build/Build.version') -Raw | ConvertFrom-Json
if($version.MajorVersion -ne 5 -or $version.MinorVersion -ne 6){throw 'This preview adapter targets Unreal Engine 5.6; no engine upgrade is performed.'}
# BuildPlugin replaces this package. Resolve it and reject junctions before invoking it.
if([IO.Path]::GetDirectoryName($package) -ne [IO.Path]::GetFullPath($buildRoot)){throw 'Unexpected preview package path.'}
foreach($target in @($buildRoot,$package)){
    if((Test-Path -LiteralPath $target) -and ((Get-Item -LiteralPath $target).Attributes -band [IO.FileAttributes]::ReparsePoint)){throw 'Preview output cannot be a reparse point.'}
}
if(!$SkipBuild){
    $priorLimit=$env:UnrealBuildTool_BuildConfiguration__MaxParallelActions
    $priorUba=$env:UnrealBuildTool_BuildConfiguration__bAllowUBAExecutor
    try{
        $env:UnrealBuildTool_BuildConfiguration__MaxParallelActions='2'
        $env:UnrealBuildTool_BuildConfiguration__bAllowUBAExecutor='false'
        & (Join-Path $EngineDirectory 'Engine/Build/BatchFiles/RunUAT.bat') BuildPlugin "-Plugin=$PSScriptRoot/OdysseySDK/OdysseySDK.uplugin" "-Package=$package" -TargetPlatforms=Win64 -VS2022 -NoDeleteHostProject
        if($LASTEXITCODE -ne 0){throw 'Native preview plugin build failed.'}
    }finally{
        $env:UnrealBuildTool_BuildConfiguration__MaxParallelActions=$priorLimit
        $env:UnrealBuildTool_BuildConfiguration__bAllowUBAExecutor=$priorUba
    }
}
if(!(Test-Path -LiteralPath "$package/Binaries/Win64/UnrealEditor-OdysseySDKEditor.dll")){throw 'The compiled preview plugin is missing.'}
$stagedPlugin=Join-Path $hostDirectory 'Plugins/OdysseySDK'
New-Item -ItemType Directory -Path $stagedPlugin -Force | Out-Null
& robocopy $package $stagedPlugin /E /XD HostProject Intermediate /NFL /NDL /NJH /NJS /NP | Out-Null
if($LASTEXITCODE -ge 8){throw 'Could not stage the preview plugin.'}
@{
    FileVersion=3;EngineAssociation='5.6';
    Plugins=@(@{Name='OdysseySDK';Enabled=$true},@{Name='MetaHumanCharacter';Enabled=$true});
} | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $hostDirectory 'OdysseyFacePreview.uproject') -Encoding utf8
Write-Output "Prepared native preview host: $hostDirectory/OdysseyFacePreview.uproject"
