param([ValidateSet('Debug','Release')][string]$Configuration='Release', [ValidateSet('x64','x86')][string]$Platform='x86', [string]$OutputDirectory='', [string]$EvidenceDirectory='')
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$locator=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$msbuild=& $locator -latest -products '*' -version '[17.0,18.0)' -requires Microsoft.Component.MSBuild -find 'MSBuild/Current/Bin/MSBuild.exe' | Select-Object -First 1
if(!$msbuild){throw 'Visual Studio 2022 MSBuild is required.'}
$cppPlatform=if($Platform -eq 'x86'){'Win32'}else{'x64'}
$output=if($OutputDirectory){[IO.Path]::GetFullPath($OutputDirectory)}elseif($Configuration -eq 'Debug'){Join-Path $repo "Build/$Platform/Debug"}else{Join-Path $repo "Build/$Platform"}
$buildOptions=@('/t:Build',"/p:Configuration=$Configuration","/p:Platform=$cppPlatform",'/p:OdysseyCopyGameContent=false','/nologo','/v:minimal')
if($OutputDirectory){$buildOptions+=@("/p:OutDir=$output/","/p:OutputPath=$output/")}
& $msbuild (Join-Path $repo 'OdysseyLipSync/OdysseyLipSync.vcxproj') @buildOptions
if($LASTEXITCODE -ne 0){throw 'Application build failed.'}
$evidence=if($EvidenceDirectory){[IO.Path]::GetFullPath($EvidenceDirectory)}else{Join-Path $repo "Build/Diagnostics/LipSync/$Platform/$Configuration"}
New-Item -ItemType Directory -Force -Path $evidence | Out-Null
$compiler=Join-Path $env:WINDIR 'Microsoft.NET/Framework64/v4.0.30319/csc.exe'
$test=Join-Path $evidence 'OdysseyLipSync.RegressionTests.exe'
& $compiler /nologo /langversion:4 "/platform:$Platform" "/out:$test" "/reference:${env:ProgramFiles(x86)}/Reference Assemblies/Microsoft/Framework/.NETFramework/v4.0/WindowsBase.dll" "/reference:$output/Odyssey.dll" "/reference:$output/OdysseyLipSync.exe" /reference:System.Windows.Forms.dll /reference:System.Drawing.dll /reference:System.Web.Extensions.dll (Join-Path $PSScriptRoot 'DialogueRegressionTests.cs')
if($LASTEXITCODE -ne 0){throw 'Test compilation failed.'}
# A mixed native/managed EXE must host its own interoperability tests.
$report=Join-Path $evidence 'sdk-tests.log'
if(Test-Path -LiteralPath $report){Remove-Item -LiteralPath $report}
$process=Start-Process -FilePath (Join-Path $output 'OdysseyLipSync.exe') -ArgumentList @('--run-regressions',('"'+$report+'"'),('"'+(Join-Path $PSScriptRoot 'Fixtures')+'"')) -WindowStyle Hidden -PassThru
# Includes repeated 30,000-key loads, cancellation and disposal stress cases.
# UI responsiveness has its own measured heartbeat assertion inside the suite.
if(!$process.WaitForExit(60000)){ $process.Kill(); throw 'Regression tests timed out.' }
if(Test-Path $report){ Get-Content $report }
if($process.ExitCode -ne 0){throw 'SDK / native import regressions failed.'}
foreach($mode in @('--interop-test','--verify-layout')){
    $report=Join-Path $evidence ($mode.Substring(2)+'.txt')
    if(Test-Path -LiteralPath $report){Remove-Item -LiteralPath $report}
    $process=Start-Process -FilePath (Join-Path $output 'OdysseyLipSync.exe') -ArgumentList @($mode,('"'+$report+'"')) -WindowStyle Hidden -PassThru
    if(!$process.WaitForExit(30000)){ $process.Kill(); throw "$mode timed out." }
    if($process.ExitCode -ne 0){if(Test-Path $report){Get-Content $report};throw "$mode failed."}
    "PASS: $mode" | Set-Content -LiteralPath $report
}
# Compile only the new, UI-independent subsystem against the actual .NET 4.0 reference assemblies.
$framework=Join-Path ${env:ProgramFiles(x86)} 'Reference Assemblies/Microsoft/Framework/.NETFramework/v4.0'
$sources=@('Characters/FacialRigProfile.cs','Characters/MetaHumanFaceMap.cs','Expressions/UpperFaceAuthoring.cs','Expressions/ExpressionLayer.cs','Expressions/LipSyncDirectionAuthoring.cs','Script/DialogueProject.cs','Script/ScreenplayParser.cs','Script/ScreenplayDocumentImporter.cs','Script/FormattedScreenplayImporter.cs','Alignment/DialogueAudioMatcher.cs','Providers/ExternalWordRecognitionProvider.cs','Providers/ExternalForcedAlignmentProvider.cs','Providers/WordTimedPhonemeEstimator.cs','Audio/PcmAudio.cs','Phonetics/PhonemeResource.cs','Providers/PhoneticProviders.cs','Visemes/VisemeProfile.cs','Animation/FacialAnimation.cs','Serialization/DialogueProjectSerializer.cs','Serialization/PerformanceResourceSerializer.cs','Serialization/LegacyLipReader.cs','Export/UnrealCurveTableExporter.cs') | ForEach-Object {Join-Path $repo "Odyssey/Classes/Systems/Dialogue/$_"}
& $compiler /nologo /langversion:4 /noconfig /nostdlib+ /target:library "/out:$evidence/Dialogue.Net40.dll" "/reference:$framework/mscorlib.dll" "/reference:$framework/System.dll" "/reference:$framework/System.Core.dll" "/reference:$framework/System.Xml.dll" "/reference:$framework/WindowsBase.dll" "/reference:$framework/System.Web.Extensions.dll" $sources
if($LASTEXITCODE -ne 0){throw '.NET 4.0 API compatibility check failed.'}
'PASS: C# 4 and .NET 4.0 API compatibility' | Set-Content (Join-Path $evidence 'net40-compatibility.txt')
