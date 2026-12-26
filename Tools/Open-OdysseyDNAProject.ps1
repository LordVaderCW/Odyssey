# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
<# .SYNOPSIS
Opens an optional OdysseyDNA character project in its configured Unreal host.
The registered host is trusted configuration; a document cannot select executables.
#>
[CmdletBinding()]
param(
    [Parameter(Mandatory=$true)][string]$ProjectPath,
    [Parameter(Mandatory=$true)][string]$UnrealEditor,
    [Parameter(Mandatory=$true)][string]$UnrealProject
)
$ErrorActionPreference='Stop'
try {
    $ProjectPath=[IO.Path]::GetFullPath($ProjectPath)
    $UnrealProject=[IO.Path]::GetFullPath($UnrealProject)
    $UnrealEditor=[IO.Path]::GetFullPath($UnrealEditor)
    foreach($path in @($ProjectPath,$UnrealProject,$UnrealEditor)){
        if($path.Contains('"') -or !(Test-Path -LiteralPath $path -PathType Leaf)){throw "File not found or invalid: $path"}
    }
    if([IO.Path]::GetExtension($ProjectPath) -ne '.odna' -or [IO.Path]::GetExtension($UnrealProject) -ne '.uproject' -or [IO.Path]::GetFileName($UnrealEditor) -ne 'UnrealEditor.exe'){throw 'Expected an .odna file, .uproject host and UnrealEditor.exe.'}
    $running=@(Get-CimInstance Win32_Process -Filter "name='UnrealEditor.exe'" | Where-Object {
        $_.ExecutablePath -eq $UnrealEditor -and $_.CommandLine -and $_.CommandLine.IndexOf($UnrealProject,[StringComparison]::OrdinalIgnoreCase) -ge 0
    })
    if($running.Count){
        $folder=Join-Path ([IO.Path]::GetDirectoryName($UnrealProject)) 'Saved/OdysseyPreview'
        [IO.Directory]::CreateDirectory($folder) | Out-Null
        $request=Join-Path $folder 'project-open.json'
        $temporary=$request+'.'+[Guid]::NewGuid().ToString('N')+'.tmp'
        [IO.File]::WriteAllText($temporary,(@{ProjectFile=$ProjectPath} | ConvertTo-Json),[Text.UTF8Encoding]::new($false))
        Move-Item -LiteralPath $temporary -Destination $request -Force
        Write-Output "Sent project to running OdysseyDNA: $ProjectPath"
    } else {
        $arguments='"'+$UnrealProject+'" -OdysseyDNAProject="'+$ProjectPath+'"'
        Start-Process -FilePath $UnrealEditor -ArgumentList $arguments | Out-Null
        Write-Output "Opening OdysseyDNA project: $ProjectPath"
    }
} catch {
    Add-Type -AssemblyName System.Windows.Forms
    [Windows.Forms.MessageBox]::Show($_.Exception.Message,'Could not open OdysseyDNA project') | Out-Null
    throw
}
