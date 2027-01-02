param([ValidateSet('Debug','Release')][string]$Configuration='Release', [ValidateSet('x64','x86')][string]$Platform='x86', [string]$OutputDirectory='', [string]$EvidenceDirectory='', [ValidateSet('All','Automated','Desktop','Integration','Splitters','CharacterPanel','Workspace','Authoring','Editors','Writer','Settings','Fields','Preview','Playback')][string]$Suite='All',[string]$PlaybackProject='')
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$locator=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$msbuild=& $locator -latest -products '*' -version '[17.0,18.0)' -requires Microsoft.Component.MSBuild -find 'MSBuild/Current/Bin/MSBuild.exe' | Select-Object -First 1
if(!$msbuild){throw 'Visual Studio 2022 MSBuild is required.'}
$cppPlatform=if($Platform -eq 'x86'){'Win32'}else{'x64'}
$output=if($Configuration -eq 'Debug'){Join-Path $repo "Build/$Platform/Debug"}else{Join-Path $repo "Build/$Platform"}
if($OutputDirectory -and [IO.Path]::GetFullPath($OutputDirectory).TrimEnd('\','/') -ne $output.TrimEnd('\','/')){
    throw "Use the canonical build output '$output'. Close applications using that build instead of creating another staging folder."
}
$diagnostics=[IO.Path]::GetFullPath((Join-Path $repo 'Build/Diagnostics'))
$evidence=if($EvidenceDirectory){[IO.Path]::GetFullPath($EvidenceDirectory)}else{Join-Path $diagnostics "LipSync/$Platform/$Configuration"}
if(!$evidence.StartsWith($diagnostics+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){
    throw "Test evidence must be in a subdirectory of '$diagnostics'."
}
# A running host can lock both the EXE and SDK. Fail before building rather than
# accumulating alternate runnable copies of the application.
foreach($name in @('OdysseyLipSync.exe','Odyssey.dll')){
    $binary=Join-Path $output $name
    if(Test-Path -LiteralPath $binary){
        try{$probe=[IO.File]::Open($binary,[IO.FileMode]::Open,[IO.FileAccess]::ReadWrite,[IO.FileShare]::None);$probe.Dispose()}
        catch{throw "Close the application using '$binary', then rerun the tests. The canonical output will be reused."}
    }
}
$buildOptions=@('/t:Build',"/p:Configuration=$Configuration","/p:Platform=$cppPlatform",'/p:OdysseyCopyGameContent=false','/nologo','/v:minimal')
& $msbuild (Join-Path $repo 'OdysseyLipSync/OdysseyLipSync.vcxproj') @buildOptions
if($LASTEXITCODE -ne 0){throw 'Application build failed.'}
New-Item -ItemType Directory -Force -Path $evidence | Out-Null
$compiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
if($Suite -ne 'Integration') {
$test=Join-Path $evidence 'OdysseyLipSync.RegressionTests.exe'
& $compiler /nologo /langversion:4 "/platform:$Platform" "/out:$test" "/reference:${env:ProgramFiles(x86)}/Reference Assemblies/Microsoft/Framework/.NETFramework/v4.0/WindowsBase.dll" "/reference:$output/Odyssey.dll" "/reference:$output/OdysseyLipSync.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'DialogueRegressionTests.cs') (Join-Path $PSScriptRoot 'CustomControlInputTests.cs') (Join-Path $PSScriptRoot 'CustomComboInputTests.cs') (Join-Path $PSScriptRoot 'PreviewInteractionTests.cs') (Join-Path $PSScriptRoot 'ArtworkRendererTests.cs') (Join-Path $PSScriptRoot 'ThemePersistenceTests.cs') (Join-Path $PSScriptRoot 'SettingsAppearanceTests.cs') (Join-Path $PSScriptRoot 'DockingInteractionTests.cs') (Join-Path $PSScriptRoot 'ScrollbarMetricsTests.cs') (Join-Path $PSScriptRoot 'FacialAuthoringTests.cs') (Join-Path $PSScriptRoot 'EditorWorkspaceTests.cs') (Join-Path $PSScriptRoot 'PlaybackTests.cs')
if($LASTEXITCODE -ne 0){throw 'Test compilation failed.'}
# A mixed native/managed EXE must host its own interoperability tests.
$report=Join-Path $evidence $(if($Suite -eq 'Desktop'){'desktop-input-tests.log'}elseif($Suite -eq 'Splitters'){'splitter-drag-tests.log'}elseif($Suite -eq 'CharacterPanel'){'character-panel-tests.log'}elseif($Suite -eq 'Workspace'){'workspace-tests.log'}else{'sdk-tests.log'})
if(Test-Path -LiteralPath $report){Remove-Item -LiteralPath $report}
# Keep desktop verification independently repeatable without making the user
# reserve their pointer for the remaining native, layout and compatibility work.
Write-Output "Running $Suite suite. All remains the default; Automated and Desktop are complementary phases."
$previousSuite=$env:ODYSSEY_REGRESSION_SUITE
$previousAuthoring=$env:ODYSSEY_AUTHORING_SETTINGS_PATH
try {
    $env:ODYSSEY_REGRESSION_SUITE=$Suite
    $env:ODYSSEY_AUTHORING_SETTINGS_PATH=Join-Path $evidence "facial-authoring.json"
    if(Test-Path -LiteralPath $env:ODYSSEY_AUTHORING_SETTINGS_PATH){Remove-Item -LiteralPath $env:ODYSSEY_AUTHORING_SETTINGS_PATH}
    $fixtureArgument=if($Suite -eq 'Playback'){
        $manifest=(Resolve-Path -LiteralPath $PlaybackProject).Path
        if(!$manifest.StartsWith($diagnostics+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase) -or [IO.Path]::GetExtension($manifest) -ne '.odyl'){
            throw 'Playback needs a disposable copy of a production under Build/Diagnostics. It resets and exports that copy.'
        }
        $manifest
    }elseif($Suite -eq 'Preview'){'--preview-interaction'}elseif($Suite -eq 'Writer'){'--writer'}elseif($Suite -eq 'Settings'){'--settings-appearance'}elseif($Suite -eq 'Editors'){'--editors'}elseif($Suite -eq 'Fields'){'--combo-fields'}elseif($Suite -eq 'Authoring'){'--authoring'}elseif($Suite -eq 'Workspace'){'--workspace'}elseif($Suite -eq 'CharacterPanel'){'--character-panel'}elseif($Suite -eq 'Splitters'){'--splitter-drag'}else{Join-Path $PSScriptRoot 'Fixtures'}
    $process=Start-Process -FilePath (Join-Path $output 'OdysseyLipSync.exe') -ArgumentList @('--run-regressions',('"'+$report+'"'),('"'+$fixtureArgument+'"')) -WindowStyle Hidden -PassThru
} finally { $env:ODYSSEY_REGRESSION_SUITE=$previousSuite; $env:ODYSSEY_AUTHORING_SETTINGS_PATH=$previousAuthoring }
# Includes theme save/rollback and docking input matrices in addition to repeated
# 30,000-key loads, cancellation, disposal and UI rendering stress cases.
# UI responsiveness has its own measured heartbeat assertion inside the suite.
if(!$process.WaitForExit(360000)){ $process.Kill(); throw 'Regression tests timed out.' }
if(Test-Path $report){ Get-Content $report }
if($process.ExitCode -ne 0){throw 'SDK / native import regressions failed.'}
if($Suite -eq 'Playback' -or $Suite -eq 'Preview' -or $Suite -eq 'Writer' -or $Suite -eq 'Settings' -or $Suite -eq 'Editors' -or $Suite -eq 'Fields' -or $Suite -eq 'Desktop' -or $Suite -eq 'Splitters' -or $Suite -eq 'CharacterPanel' -or $Suite -eq 'Workspace' -or $Suite -eq 'Authoring'){return}
$nativeTest=Join-Path $evidence 'MetaHumanNativeTests.exe'
& $compiler /nologo "/platform:$Platform" "/out:$nativeTest" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll (Join-Path $PSScriptRoot 'MetaHumanNativeTests.cs')
if($LASTEXITCODE -ne 0){throw 'Native mesh test compilation failed.'}
& $nativeTest (Join-Path $output 'OdysseyMetaHuman.dll') (Join-Path $output 'Resources/MetaHuman/face.dna') $evidence | Tee-Object -FilePath (Join-Path $evidence 'metahuman-native.log')
if($LASTEXITCODE -ne 0){throw 'Standalone MetaHuman regressions failed.'}
$gpuTest=Join-Path $evidence 'MetaHumanGpuTests.exe'
& $compiler /nologo "/platform:$Platform" "/out:$gpuTest" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll (Join-Path $PSScriptRoot 'MetaHumanGpuTests.cs')
if($LASTEXITCODE -ne 0){throw 'Hardware viewport test compilation failed.'}
& $gpuTest (Join-Path $output 'OdysseyMetaHuman.dll') (Join-Path $output 'Resources/MetaHuman/face.dna') $evidence | Tee-Object -FilePath (Join-Path $evidence 'metahuman-gpu.log')
if($LASTEXITCODE -ne 0){throw 'Hardware viewport regressions failed.'}
} else {
    Write-Output 'Integration phase only: interoperability, complete layout/editing and .NET 4.0 compatibility. Application and GPU regressions must be verified separately.'
}
foreach($mode in @('--interop-test','--verify-layout')){
    $report=Join-Path $evidence ($mode.Substring(2)+'.txt')
    if(Test-Path -LiteralPath $report){Remove-Item -LiteralPath $report}
    $process=Start-Process -FilePath (Join-Path $output 'OdysseyLipSync.exe') -ArgumentList @($mode,('"'+$report+'"')) -WindowStyle Hidden -PassThru
    # Layout verification renders seven window sizes through 4K, then exercises
    # generation, exports, curve editing, all settings pages in three themes,
    # editor lifetimes and asynchronous playback. Its outer watchdog covers the
    # complete workload; individual responsiveness deadlines remain unchanged.
    $verificationTimeout=if($mode -eq '--verify-layout'){180000}else{30000}
    if(!$process.WaitForExit($verificationTimeout)){ $process.Kill(); throw "$mode timed out." }
    if($process.ExitCode -ne 0){if(Test-Path $report){Get-Content $report};throw "$mode failed."}
    "PASS: $mode" | Set-Content -LiteralPath $report
}
# Compile only the new, UI-independent subsystem against the actual .NET 4.0 reference assemblies.
$framework=Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies/Microsoft/Framework/.NETFramework/v4.0'
$sources=@('Characters/FacialRigProfile.cs','Characters/MetaHumanFaceMap.cs','Expressions/UpperFaceAuthoring.cs','Expressions/ExpressionLayer.cs','Expressions/LipSyncDirectionAuthoring.cs','Script/DialogueProject.cs','Script/ScreenplayParser.cs','Script/ScreenplayDocumentImporter.cs','Script/FormattedScreenplayImporter.cs','Alignment/DialogueAudioMatcher.cs','Providers/ExternalWordRecognitionProvider.cs','Providers/ExternalForcedAlignmentProvider.cs','Providers/WordTimedPhonemeEstimator.cs','Audio/PcmAudio.cs','Phonetics/PhonemeResource.cs','Providers/PhoneticProviders.cs','Visemes/VisemeProfile.cs','Animation/FacialAnimation.cs','Serialization/DialogueProjectSerializer.cs','Serialization/PerformanceResourceSerializer.cs','Serialization/LegacyLipReader.cs','Export/UnrealCurveTableExporter.cs') | ForEach-Object {Join-Path $repo "Odyssey/Classes/Systems/Dialogue/$_"}
& $compiler /nologo /langversion:4 /noconfig /nostdlib+ /target:library "/out:$evidence/Dialogue.Net40.dll" "/reference:$framework/mscorlib.dll" "/reference:$framework/System.dll" "/reference:$framework/System.Core.dll" "/reference:$framework/System.Xml.dll" "/reference:$framework/WindowsBase.dll" "/reference:$framework/System.Web.Extensions.dll" $sources
if($LASTEXITCODE -ne 0){throw '.NET 4.0 API compatibility check failed.'}
'PASS: C# 4 and .NET 4.0 API compatibility' | Set-Content (Join-Path $evidence 'net40-compatibility.txt')
