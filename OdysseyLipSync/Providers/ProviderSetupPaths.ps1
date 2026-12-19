# Keep packaged setup paths aligned with Application/ApplicationPaths.h.
function Get-OdysseyProviderToolsDirectory {
    param([Parameter(Mandatory=$true)][string]$ScriptDirectory)

    $directory = New-Object IO.DirectoryInfo ([IO.Path]::GetFullPath($ScriptDirectory))
    if ($directory.Name -ine 'Powershell') {
        # Original scripts live in <repository>/OdysseyLipSync/Providers.
        return [IO.Path]::GetFullPath((Join-Path $directory.FullName '../../Build/Tools'))
    }

    # Packaged scripts live in <application>/Powershell. The application shares
    # Tools with sibling architecture outputs, including x86/Release builds.
    $application = $directory.Parent
    $parent = $application.Parent
    if ($application.Name -in @('Release','Debug') -and $null -ne $parent -and
        $parent.Name -in @('x86','x64','Win32')) {
        $application = $parent
    }
    return [IO.Path]::GetFullPath((Join-Path $application.FullName '../Tools'))
}
