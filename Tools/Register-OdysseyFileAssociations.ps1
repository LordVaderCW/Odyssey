# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
<#
.SYNOPSIS
Registers Odyssey project file associations for the current Windows user.
.DESCRIPTION
Run from the checkout's Powershell solution folder or a build's Powershell folder.
Release binaries default to Build\x86 in a checkout, or the parent build folder.
No administrator rights are required. Existing extension defaults are remembered
and restored by Unregister if they still point to Odyssey. Windows UserChoice
preferences are left intact; use Windows Default Apps if another app remains default.
An .odna is a character project for the OdysseyDNA plugin hosted in Unreal.
Supply -UnrealEditor and -UnrealProject to route it to the plugin. Alternatively,
-DnaExecutable accepts a custom launcher taking the project as its first argument.
.EXAMPLE
.\Register-OdysseyFileAssociations.ps1 -WhatIf
.EXAMPLE
.\Register-OdysseyFileAssociations.ps1
.EXAMPLE
.\Register-OdysseyFileAssociations.ps1 -Action Status
.EXAMPLE
.\Register-OdysseyFileAssociations.ps1 -Action Unregister
.EXAMPLE
.\Register-OdysseyFileAssociations.ps1 -BuildDirectory 'D:\Odyssey' -Extensions .odyl
.EXAMPLE
.\Register-OdysseyFileAssociations.ps1 -Extensions .odna -UnrealEditor 'E:\UE_5.6\Engine\Binaries\Win64\UnrealEditor.exe' -UnrealProject 'D:\Odyssey\Host.uproject'
#>
[CmdletBinding(SupportsShouldProcess)]
param(
    [ValidateSet('Register','Unregister','Status')][string]$Action='Register',
    [string]$BuildDirectory='',
    [ValidateSet('.odyl','.odna','.odsk')][string[]]$Extensions=@('.odyl','.odna','.odsk'),
    [string]$DnaExecutable='',
    [string]$UnrealEditor='',
    [string]$UnrealProject=''
)
$ErrorActionPreference='Stop'
$owner='Odyssey.FileAssociations.v1'

function Register-OdysseyAssociation {
    param([Microsoft.Win32.RegistryKey]$Classes, $Entry)
    $existing=$Classes.OpenSubKey($Entry.ProgId)
    try {
        if($existing -and $existing.GetValue('OdysseyAssociationOwner') -ne 'Odyssey.FileAssociations.v1') {
            throw "An unrelated registration already uses $($Entry.ProgId). No changes made."
        }
    } finally {if($existing){$existing.Dispose()}}
    $extension=$Classes.CreateSubKey($Entry.Extension)
    $program=$Classes.CreateSubKey($Entry.ProgId)
    try {
        if($program.GetValue('OdysseyAssociationOwner') -ne 'Odyssey.FileAssociations.v1') {
            $previous=$extension.GetValue('', $null, [Microsoft.Win32.RegistryValueOptions]::DoNotExpandEnvironmentNames)
            $program.SetValue('HadPreviousProgId',[int]($null -ne $previous),[Microsoft.Win32.RegistryValueKind]::DWord)
            if($null -ne $previous){$program.SetValue('PreviousProgId',[string]$previous)}
        }
        $program.SetValue('OdysseyAssociationOwner','Odyssey.FileAssociations.v1')
        $program.SetValue('',$Entry.Description)
        $icon=$program.CreateSubKey('DefaultIcon')
        $iconFile=if($Entry.PSObject.Properties['Icon'] -and $Entry.Icon){$Entry.Icon}else{$Entry.Executable}
        try {$icon.SetValue('',('"'+$iconFile+'",0'))}finally{$icon.Dispose()}
        $command=$program.CreateSubKey('shell\open\command')
        try {$command.SetValue('',$Entry.Command)}finally{$command.Dispose()}
        $openWith=$extension.CreateSubKey('OpenWithProgids')
        try {$openWith.SetValue($Entry.ProgId,'')}finally{$openWith.Dispose()}
        $extension.SetValue('',$Entry.ProgId)
    } finally {$program.Dispose();$extension.Dispose()}
}

function Unregister-OdysseyAssociation {
    param([Microsoft.Win32.RegistryKey]$Classes, $Entry)
    $program=$Classes.OpenSubKey($Entry.ProgId)
    if(!$program){return}
    try {
        if($program.GetValue('OdysseyAssociationOwner') -ne 'Odyssey.FileAssociations.v1') {
            throw "Refusing to remove an unowned registration: $($Entry.ProgId)"
        }
        $hadPrevious=$program.GetValue('HadPreviousProgId',0)
        $previous=$program.GetValue('PreviousProgId','')
    } finally {$program.Dispose()}
    $extension=$Classes.OpenSubKey($Entry.Extension,$true)
    if($extension){
        try {
            if($extension.GetValue('') -eq $Entry.ProgId){
                if($hadPrevious){$extension.SetValue('',$previous)}else{$extension.DeleteValue('',$false)}
            }
            $openWith=$extension.OpenSubKey('OpenWithProgids',$true)
            if($openWith){
                try {$openWith.DeleteValue($Entry.ProgId,$false);$empty=($openWith.ValueCount -eq 0 -and $openWith.SubKeyCount -eq 0)}finally{$openWith.Dispose()}
                if($empty){$extension.DeleteSubKey('OpenWithProgids',$false)}
            }
            $empty=($extension.ValueCount -eq 0 -and $extension.SubKeyCount -eq 0)
        } finally {$extension.Dispose()}
        if($empty){$Classes.DeleteSubKey($Entry.Extension,$false)}
    }
    $Classes.DeleteSubKeyTree($Entry.ProgId,$false)
}

if($env:OS -ne 'Windows_NT'){throw 'File associations require Windows.'}
if(!$BuildDirectory){
    $parent=[IO.Path]::GetFullPath((Join-Path $PSScriptRoot '..'))
    $BuildDirectory=if(Test-Path -LiteralPath (Join-Path $parent 'Odyssey.sln')){Join-Path $parent 'Build/x86'}else{$parent}
}
$BuildDirectory=[IO.Path]::GetFullPath($BuildDirectory)
$dnaArguments='"%1"'
$dnaIcon=''
if($Action -eq 'Register' -and $Extensions -contains '.odna' -and ($UnrealEditor -or $UnrealProject)){
    if($DnaExecutable){throw 'Specify either a custom DNA handler or the Unreal editor/project pair.'}
    foreach($path in @($UnrealEditor,$UnrealProject)){
        if(!$path -or $path.Contains('"') -or !(Test-Path -LiteralPath $path -PathType Leaf)){throw 'Supply existing -UnrealEditor and -UnrealProject paths.'}
    }
    $UnrealEditor=[IO.Path]::GetFullPath($UnrealEditor);$UnrealProject=[IO.Path]::GetFullPath($UnrealProject)
    if([IO.Path]::GetFileName($UnrealEditor) -ne 'UnrealEditor.exe' -or [IO.Path]::GetExtension($UnrealProject) -ne '.uproject'){throw 'Expected UnrealEditor.exe and an .uproject host.'}
    $launcher=Join-Path $PSScriptRoot 'Open-OdysseyDNAProject.ps1'
    if(!(Test-Path -LiteralPath $launcher)){throw "DNA launcher missing: $launcher"}
    $DnaExecutable=Join-Path $env:WINDIR 'System32/WindowsPowerShell/v1.0/powershell.exe'
    $dnaIcon=Join-Path ([IO.Path]::GetDirectoryName($UnrealProject)) 'Plugins/OdysseySDK/Resources/Branding/Odyssey.ico'
    if(!(Test-Path -LiteralPath $dnaIcon)){$dnaIcon=$UnrealEditor}
    $dnaArguments='-NoProfile -WindowStyle Hidden -ExecutionPolicy Bypass -File "'+$launcher+'" -UnrealEditor "'+$UnrealEditor+'" -UnrealProject "'+$UnrealProject+'" -ProjectPath "%1"'
}
$entries=@(
    [pscustomobject]@{Extension='.odyl';ProgId='Odyssey.LipSync.Project';Description='Odyssey LipSync Project';Executable=(Join-Path $BuildDirectory 'OdysseyLipSync.exe');Arguments='--open-project "%1"'},
    [pscustomobject]@{Extension='.odsk';ProgId='Odyssey.Desktop.Project';Description='Odyssey Desktop Project';Executable=(Join-Path $BuildDirectory 'OdysseyDesktop.exe');Arguments='--open-project "%1"'},
    [pscustomobject]@{Extension='.odna';ProgId='Odyssey.DNA.Project';Description='OdysseyDNA Character Project';Executable=$DnaExecutable;Arguments=$dnaArguments;Icon=$dnaIcon}
) | Where-Object {$Extensions -contains $_.Extension}

# Complete validation before changing any selected association.
$ready=@()
foreach($entry in $entries){
    if($Action -eq 'Register'){
        if(!$entry.Executable){Write-Warning '.odna skipped: supply -DnaExecutable with an application that opens OdysseyDNA projects.';continue}
        $entry.Executable=[IO.Path]::GetFullPath($entry.Executable)
        if($entry.Executable.Contains('"') -or [IO.Path]::GetExtension($entry.Executable) -ne '.exe' -or !(Test-Path -LiteralPath $entry.Executable -PathType Leaf)){
            throw "Executable not found or invalid: $($entry.Executable). Build the application or specify -BuildDirectory."
        }
        $entry | Add-Member -NotePropertyName Command -NotePropertyValue ('"'+$entry.Executable+'" '+$entry.Arguments)
    }
    $ready+=$entry
}
$classes=[Microsoft.Win32.Registry]::CurrentUser.OpenSubKey('Software\Classes',$false)
try {
    foreach($entry in $ready){
        $program=if($classes){$classes.OpenSubKey($entry.ProgId)}else{$null}
        try {
            if($Action -ne 'Status' -and $program -and $program.GetValue('OdysseyAssociationOwner') -ne $owner){throw "Unowned registration: $($entry.ProgId). No changes made."}
        } finally {if($program){$program.Dispose()}}
    }
} finally {if($classes){$classes.Dispose()}}
$changed=$false
foreach($entry in $ready){
    if($Action -eq 'Status'){
        $key=[Microsoft.Win32.Registry]::CurrentUser.OpenSubKey('Software\Classes\'+$entry.ProgId+'\shell\open\command')
        $choice=[Microsoft.Win32.Registry]::CurrentUser.OpenSubKey('Software\Microsoft\Windows\CurrentVersion\Explorer\FileExts\'+$entry.Extension+'\UserChoice')
        try {[pscustomobject]@{Extension=$entry.Extension;ProgId=$entry.ProgId;Command=if($key){$key.GetValue('')}else{$null};WindowsUserChoice=if($choice){$choice.GetValue('ProgId')}else{$null}}}
        finally {if($key){$key.Dispose()};if($choice){$choice.Dispose()}}
        continue
    }
    if($PSCmdlet.ShouldProcess("HKCU\Software\Classes\$($entry.Extension)","$Action $($entry.Description)")){
        $classes=[Microsoft.Win32.Registry]::CurrentUser.CreateSubKey('Software\Classes')
        try {
            if($Action -eq 'Register'){Register-OdysseyAssociation $classes $entry}else{Unregister-OdysseyAssociation $classes $entry}
            $changed=$true
            Write-Output "$Action completed: $($entry.Extension)"
        } finally {$classes.Dispose()}
    }
}
if($changed){
    if(!('Odyssey.AssociationShell' -as [type])){
        Add-Type -TypeDefinition 'namespace Odyssey { public static class AssociationShell { [System.Runtime.InteropServices.DllImport("shell32.dll")] public static extern void SHChangeNotify(uint eventId, uint flags, System.IntPtr item1, System.IntPtr item2); } }'
    }
    [Odyssey.AssociationShell]::SHChangeNotify(0x08000000,0,[IntPtr]::Zero,[IntPtr]::Zero)
    if($Action -eq 'Register'){Write-Output 'Registered for the current user. If Windows keeps another default, choose Odyssey in Settings > Apps > Default apps.'}
}
