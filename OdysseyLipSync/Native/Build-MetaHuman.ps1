param([ValidateSet('x86','x64')][string]$Platform='x86',[ValidateSet('Release','Debug')][string]$Configuration='Release')
$ErrorActionPreference='Stop'
$repo=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '../..'))
$dependency=Join-Path $repo 'Build/Tools/OpenRigLogic'
$revision='d3d329bbd6992ac38adc1c1b24203ceb998f75c0'
if(!(Test-Path -LiteralPath (Join-Path $dependency 'CMakeLists.txt'))){
    & git clone --depth 1 --branch 5.8 https://github.com/EpicGames/OpenRigLogic.git $dependency
    if($LASTEXITCODE -ne 0){throw 'OpenRigLogic dependency download failed.'}
    & git -C $dependency fetch --depth 1 origin $revision
    if($LASTEXITCODE -ne 0){throw 'Cannot fetch the pinned OpenRigLogic revision.'}
    & git -C $dependency checkout --detach $revision
    if($LASTEXITCODE -ne 0){throw 'Cannot select the pinned OpenRigLogic revision.'}
}
$actual=& git -C $dependency rev-parse HEAD
if($actual -ne $revision){throw "OpenRigLogic must be at the tested revision $revision. Found $actual."}
$locator=Join-Path ${env:ProgramFiles(x86)} 'Microsoft Visual Studio/Installer/vswhere.exe'
$cmake=& $locator -latest -products '*' -version '[17.0,18.0)' -find 'Common7/IDE/CommonExtensions/Microsoft/CMake/CMake/bin/cmake.exe' | Select-Object -First 1
if(!$cmake){throw 'Install the Visual Studio CMake tools.'}
$output=Join-Path $repo "Build/$Platform"
if($Configuration -eq 'Debug'){$output=Join-Path $output 'Debug'}
$intermediate=Join-Path $repo "Build/obj/MetaHuman/$Platform"
$architecture=if($Platform -eq 'x86'){'Win32'}else{'x64'}
& $cmake -S (Join-Path $PSScriptRoot 'MetaHuman') -B $intermediate -G 'Visual Studio 17 2022' -A $architecture "-DOPENRIGLOGIC_SOURCE=$dependency" "-DODYSSEY_OUTPUT=$output"
if($LASTEXITCODE -ne 0){throw 'MetaHuman configuration failed.'}
& $cmake --build $intermediate --config $Configuration --parallel 6
if($LASTEXITCODE -ne 0){throw 'MetaHuman native build failed. Close applications using the normal output and retry.'}
$resource=Join-Path $output 'Resources/MetaHuman'
New-Item -ItemType Directory -Force -Path $resource | Out-Null
$template=Join-Path $repo 'Game/MetaHuman/Template/face.dna'
if(Test-Path -LiteralPath $template){Copy-Item -LiteralPath $template -Destination (Join-Path $resource 'face.dna') -Force}
Copy-Item -LiteralPath (Join-Path $dependency 'LICENSE') -Destination (Join-Path $resource 'OpenRigLogic-LICENSE.txt') -Force
'OpenRigLogic 5.8, revision d3d329bbd6992ac38adc1c1b24203ceb998f75c0. MIT license. https://github.com/EpicGames/OpenRigLogic' | Set-Content -LiteralPath (Join-Path $resource 'OpenRigLogic-NOTICE.txt')
