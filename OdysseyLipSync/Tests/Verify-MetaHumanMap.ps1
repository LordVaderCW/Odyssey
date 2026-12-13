param([Parameter(Mandatory=$true)][string]$EngineDirectory, [Parameter(Mandatory=$true)][string]$ProfilePath, [Parameter(Mandatory=$true)][string]$ReportPath)
$ErrorActionPreference='Stop'
$version=Get-Content -LiteralPath (Join-Path $EngineDirectory 'Engine/Build/Build.version') -Raw|ConvertFrom-Json
if($version.MajorVersion -ne 5 -or $version.MinorVersion -ne 6 -or $version.PatchVersion -ne 1){throw 'This profile is targeted and tested against UE 5.6.1. Audit another version before claiming support.'}
$profile=Get-Content -LiteralPath $ProfilePath -Raw|ConvertFrom-Json
$dna=Join-Path $EngineDirectory 'Engine/Plugins/MetaHuman/MetaHumanCharacter/Content/Face/IdentityTemplate/SKM_Face.dna'
$names=[Text.Encoding]::ASCII.GetString([IO.File]::ReadAllBytes($dna))
$sourcePath=Join-Path $EngineDirectory 'Engine/Plugins/MetaHuman/MetaHumanSDK/Source/MetaHumanSDKEditor/Private/Verification/VerifyMetaHumanCharacter.cpp'
$source=Get-Content -LiteralPath $sourcePath -Raw
if(!$profile.Bones.Count -or !$profile.Bindings.Count){throw 'Expected a bone/control map.'}
foreach($bone in $profile.Bones){if(!$names.Contains($bone.Name)){throw ('Missing template joint name: '+$bone.Name)}}
foreach($binding in $profile.Bindings){if(!$source.Contains('"'+$binding.Target+'"')){throw ('Missing FDS control: '+$binding.Target)}}
[PSCustomObject]@{Engine='5.6.1';BonesVerified=$profile.Bones.Count;ControlsVerified=$profile.Bindings.Count;DnaSource=$dna;DnaSHA256=(Get-FileHash -LiteralPath $dna -Algorithm SHA256).Hash;ControlSource=$sourcePath;Validation='Joint-name presence and FDS name verification only; no character-specific transforms or RigLogic behavior validated.'}|ConvertTo-Json|Set-Content -LiteralPath $ReportPath
