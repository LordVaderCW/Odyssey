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
$hostProjectPath=Join-Path $hostDirectory 'OdysseyFacePreview.uproject'
$hostProject=if(Test-Path -LiteralPath $hostProjectPath){Get-Content -LiteralPath $hostProjectPath -Raw | ConvertFrom-Json}else{[pscustomobject]@{FileVersion=3;EngineAssociation='5.6';Plugins=@()}}
if(!$hostProject.PSObject.Properties['Plugins']){$hostProject | Add-Member -NotePropertyName Plugins -NotePropertyValue @()}
foreach($requiredPlugin in @('OdysseySDK','MetaHumanCharacter')){
    $foundPlugin=@($hostProject.Plugins | Where-Object {$_.Name -eq $requiredPlugin})
    if($foundPlugin.Count){$foundPlugin[0].Enabled=$true}else{$hostProject.Plugins=@($hostProject.Plugins)+[pscustomobject]@{Name=$requiredPlugin;Enabled=$true}}
}
$hostProject | ConvertTo-Json -Depth 20 | Set-Content -LiteralPath $hostProjectPath -Encoding utf8
# Apply the Basic map only to the dedicated preview host; retain unrelated settings.
$configDirectory=Join-Path $hostDirectory 'Config'
New-Item -ItemType Directory -Path $configDirectory -Force | Out-Null
$engineConfig=Join-Path $configDirectory 'DefaultEngine.ini'
$configText=if(Test-Path -LiteralPath $engineConfig){[IO.File]::ReadAllText($engineConfig)}else{''}
$mapSection='[/Script/EngineSettings.GameMapsSettings]'
$mapSettings="EditorStartupMap=/Engine/Maps/Templates/Template_Default`r`nGameDefaultMap=/Engine/Maps/Templates/Template_Default"
if($configText.Contains($mapSection)){
    $configText=[regex]::Replace($configText,'(?m)^(EditorStartupMap|GameDefaultMap)=.*\r?\n?','')
    $configText=$configText.Replace($mapSection,"$mapSection`r`n$mapSettings")
}else{$configText+="`r`n$mapSection`r`n$mapSettings`r`n"}
# Nanite assets used by the native environments require SM6. Override the engine's
# inherited DX12 SM5 target in this dedicated host, retaining other platform settings.
$windowsSection='[/Script/WindowsTargetPlatform.WindowsTargetSettings]'
$shaderSettings="DefaultGraphicsRHI=DefaultGraphicsRHI_DX12`r`n!D3D12TargetedShaderFormats=ClearArray`r`n+D3D12TargetedShaderFormats=PCD3D_SM6"
$windowsPattern='(?ms)^\[/Script/WindowsTargetPlatform\.WindowsTargetSettings\][^\r\n]*\r?\n(?<Body>.*?)(?=^\[|\z)'
if([regex]::IsMatch($configText,$windowsPattern)){
    $configText=[regex]::Replace($configText,$windowsPattern,[System.Text.RegularExpressions.MatchEvaluator]{param($match)
        $body=[regex]::Replace($match.Groups['Body'].Value,'(?m)^[ \t]*[+!\-.]?(DefaultGraphicsRHI|D3D12TargetedShaderFormats)[ \t]*=.*\r?\n?','')
        "$windowsSection`r`n$shaderSettings`r`n$body"
    })
}else{$configText+="`r`n$windowsSection`r`n$shaderSettings`r`n"}
# Native MetaHuman lighting environments enable Lumen. Supply its software tracing
# data on GPUs without hardware ray tracing; SM6 alone does not enable this data.
$rendererSection='[/Script/Engine.RendererSettings]'
$lumenSettings="r.GenerateMeshDistanceFields=True`r`nr.Lumen.HardwareRayTracing=False"
$rendererPattern='(?ms)^\[/Script/Engine.RendererSettings\][^\r\n]*\r?\n(?<Body>.*?)(?=^\[|\z)'
if([regex]::IsMatch($configText,$rendererPattern)){
    $configText=[regex]::Replace($configText,$rendererPattern,[System.Text.RegularExpressions.MatchEvaluator]{param($match)
        $body=[regex]::Replace($match.Groups['Body'].Value,'(?m)^[ \t]*(r\.GenerateMeshDistanceFields|r\.Lumen\.HardwareRayTracing)[ \t]*=.*\r?\n?','')
        "$rendererSection`r`n$lumenSettings`r`n$body"
    })
}else{$configText+="`r`n$rendererSection`r`n$lumenSettings`r`n"}
[IO.File]::WriteAllText($engineConfig,$configText)
Write-Output "Prepared native preview host: $hostDirectory/OdysseyFacePreview.uproject"
