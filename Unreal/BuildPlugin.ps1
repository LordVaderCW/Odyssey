param(
    [string]$EngineDirectory = 'E:\Epic Unreal Engine\UE_5.6'
)
$ErrorActionPreference = 'Stop'
$solutionDirectory = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
$pluginDirectory = Join-Path $PSScriptRoot 'OdysseySDK'
$buildDirectory = [IO.Path]::GetFullPath((Join-Path $PSScriptRoot 'Build'))
$packageDirectory = [IO.Path]::GetFullPath((Join-Path $buildDirectory 'OdysseySDK'))
# BuildPlugin replaces its package directory. Constrain it to this owned build tree.
if ([IO.Path]::GetDirectoryName($packageDirectory) -ne $buildDirectory -or
    [IO.Path]::GetDirectoryName($buildDirectory) -ne [IO.Path]::GetFullPath($PSScriptRoot)) {
    throw 'Unexpected plugin package directory.'
}
foreach ($path in @($buildDirectory, $packageDirectory)) {
    if ((Test-Path -LiteralPath $path) -and
        ((Get-Item -LiteralPath $path).Attributes -band [IO.FileAttributes]::ReparsePoint)) {
        throw 'The plugin build directory must not be a junction or symbolic link.'
    }
}
$automation = Join-Path $EngineDirectory 'Engine\Build\BatchFiles\RunUAT.bat'
if (!(Test-Path -LiteralPath $automation)) { throw "Unreal build tools not found: $automation" }
$msbuild = Join-Path $env:WINDIR 'Microsoft.NET\Framework\v4.0.30319\MSBuild.exe'
& $msbuild (Join-Path $solutionDirectory 'Odyssey.sln') /t:Build /p:Configuration=Release /p:Platform=x86 /nologo /verbosity:minimal
if ($LASTEXITCODE -ne 0) { throw 'Odyssey SDK host build failed.' }
$sourceDirectory = Join-Path $solutionDirectory 'OdysseyDeveloperTerminal\bin\Release'
$hostDirectory = Join-Path $pluginDirectory 'Binaries\ThirdParty\Odyssey'
New-Item -ItemType Directory -Path $hostDirectory -Force | Out-Null
foreach ($name in @('OdysseyDeveloperTerminal.exe', 'Odyssey.dll', 'fmodcl.dll', 'fmodex.dll')) {
    Copy-Item -LiteralPath (Join-Path $sourceDirectory $name) -Destination $hostDirectory -Force
}
$demoDirectory = Join-Path $hostDirectory 'Demos'
New-Item -ItemType Directory -Path $demoDirectory -Force | Out-Null
Get-ChildItem -LiteralPath (Join-Path $sourceDirectory 'Demos') -File | ForEach-Object {
    Copy-Item -LiteralPath $_.FullName -Destination $demoDirectory -Force
}
$buildEnvironment = @{
    'UnrealBuildTool_BuildConfiguration__bAllowUBAExecutor' = 'false'
    'UnrealBuildTool_BuildConfiguration__MaxParallelActions' = '1'
}
$previousEnvironment = @{}
try {
    foreach ($name in $buildEnvironment.Keys) {
        $previousEnvironment[$name] = [Environment]::GetEnvironmentVariable($name, 'Process')
        [Environment]::SetEnvironmentVariable($name, $buildEnvironment[$name], 'Process')
    }
    & $automation BuildPlugin "-Plugin=$pluginDirectory\OdysseySDK.uplugin" "-Package=$packageDirectory" -TargetPlatforms=Win64 -VS2022 -StrictIncludes
    if ($LASTEXITCODE -ne 0) { throw 'Unreal plugin build failed.' }
}
finally {
    foreach ($name in $previousEnvironment.Keys) {
        [Environment]::SetEnvironmentVariable($name, $previousEnvironment[$name], 'Process')
    }
}
Write-Output "Built plugin: $packageDirectory"
