# Copyright (C) 2026 LordVaderCW
# SPDX-License-Identifier: GPL-3.0-only
# Exercise registration under an isolated key, without changing real file associations.
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot '../Register-OdysseyFileAssociations.ps1') -Action Status | Out-Null
$testPath='Software\Odyssey\FileAssociationTests\'+[Guid]::NewGuid().ToString('N')
$root=[Microsoft.Win32.Registry]::CurrentUser.CreateSubKey($testPath)
$script:checks=0
function Assert($Condition,[string]$Message) {
    if(!$Condition){throw $Message};$script:checks++;Write-Output "PASS $Message"
}
function Read-Value([string]$Path,[string]$Name='') {
    $key=$root.OpenSubKey($Path)
    try {if($key){$key.GetValue($Name)}}finally{if($key){$key.Dispose()}}
}
function Set-Value([string]$Path,[string]$Name,[string]$Value) {
    $key=$root.CreateSubKey($Path)
    try{$key.SetValue($Name,$Value)}finally{$key.Dispose()}
}
$entry=[pscustomobject]@{Extension='.odyl';ProgId='Odyssey.LipSync.Project';Description='LipSync';Executable='C:\Test App\LipSync.exe';Command='"C:\Test App\LipSync.exe" --open-project "%1"'}
try {
    Set-Value '.odyl' '' 'Previous.Application'
    Set-Value '.odyl\OpenWithProgids' 'Other.Application' ''
    Register-OdysseyAssociation $root $entry
    Assert ((Read-Value '.odyl') -eq $entry.ProgId) 'Extension points to its handler'
    Assert ((Read-Value ($entry.ProgId+'\shell\open\command')) -eq $entry.Command) 'Executable and filename remain quoted'
    Register-OdysseyAssociation $root $entry
    Assert ((Read-Value $entry.ProgId 'PreviousProgId') -eq 'Previous.Application') 'Repeated registration preserves original default'
    Unregister-OdysseyAssociation $root $entry
    Assert ((Read-Value '.odyl') -eq 'Previous.Application') 'Unregister restores original default'
    Assert ($null -ne (Read-Value '.odyl\OpenWithProgids' 'Other.Application')) 'Other Open With handlers survive'
    Assert ($null -eq (Read-Value $entry.ProgId 'OdysseyAssociationOwner')) 'Owned handler removed'
    Register-OdysseyAssociation $root $entry
    Set-Value '.odyl' '' 'New.User.Choice'
    Unregister-OdysseyAssociation $root $entry
    Assert ((Read-Value '.odyl') -eq 'New.User.Choice') 'Later user choice survives unregister'
    Set-Value $entry.ProgId '' 'Unrelated registration'
    $rejected=$false
    try{Register-OdysseyAssociation $root $entry}catch{$rejected=$true}
    Assert $rejected 'Unowned handler registration is rejected'
    $rejected=$false
    try{Unregister-OdysseyAssociation $root $entry}catch{$rejected=$true}
    Assert $rejected 'Unowned handler removal is rejected'
    Assert ((Read-Value '.odyl') -eq 'New.User.Choice') 'Rejected operation leaves default unchanged'
    $fresh=[pscustomobject]@{Extension='.odsk';ProgId='Odyssey.Desktop.Project';Description='Desktop';Executable=$entry.Executable;Command=$entry.Command}
    Register-OdysseyAssociation $root $fresh
    Unregister-OdysseyAssociation $root $fresh
    Assert (!($root.GetSubKeyNames() -contains '.odsk')) 'Fresh extension cleans up completely'
    Write-Output "PASS $script:checks association checks"
} finally {
    $root.Dispose()
    [Microsoft.Win32.Registry]::CurrentUser.DeleteSubKeyTree($testPath,$false)
}
