param([string]$Destination='')
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'ProviderSetupPaths.ps1')
$toolsDirectory=Get-OdysseyProviderToolsDirectory -ScriptDirectory $PSScriptRoot
if(!$Destination){$Destination=Join-Path $toolsDirectory 'LipSyncAlignment'}
$Destination=[IO.Path]::GetFullPath($Destination)
$requirements=Join-Path $PSScriptRoot 'alignment-win64.lock.txt'
if(!(Test-Path -LiteralPath $requirements -PathType Leaf)){throw "Missing alignment dependency lock file: $requirements. Keep the Powershell folder contents together."}
$bootstrap=Join-Path $toolsDirectory 'MfaBootstrap'
New-Item -ItemType Directory -Force $bootstrap | Out-Null
function Get-VerifiedFile([string]$Url,[string]$Path,[string]$Sha256){
    if(!(Test-Path -LiteralPath $Path)){Invoke-WebRequest -Uri $Url -OutFile $Path}
    if((Get-FileHash -LiteralPath $Path -Algorithm SHA256).Hash -ne $Sha256){throw "Checksum mismatch: $Path"}
}
$archive=Join-Path $bootstrap 'micromamba.tar.bz2'
Get-VerifiedFile 'https://micro.mamba.pm/api/micromamba/win-64/2.10.0' $archive '6283F25F8142606D86E81A43C7103B5D4F1D5C2027E3F9D7326EFF23B33930D8'
& tar -xjf $archive -C $bootstrap Library/bin/micromamba.exe
if($LASTEXITCODE -ne 0){throw 'Could not extract the isolated environment installer.'}
$mamba=Join-Path $bootstrap 'Library/bin/micromamba.exe'
& $mamba create -y -r (Join-Path $toolsDirectory 'MambaRoot') -p $Destination --file $requirements
if($LASTEXITCODE -ne 0){throw 'MFA environment installation failed.'}
$models=Join-Path $Destination 'models'
New-Item -ItemType Directory -Force $models | Out-Null
$base='https://github.com/MontrealCorpusTools/mfa-models/releases/download'
Get-VerifiedFile "$base/acoustic-english_us_arpa-v3.0.0/english_us_arpa.zip" (Join-Path $models 'english_us_arpa.zip') 'D35CE271DED357D833D2F4B8D1041DC3748B9538567BA13F2C697F4E4126711B'
Get-VerifiedFile "$base/dictionary-english_us_arpa-v3.0.0/english_us_arpa.dict" (Join-Path $models 'english_us_arpa.dict') 'E8C6C7B036AE2B7C78D2768B8DC6B1F9359175B842956D00B48C53C9C332E6B0'
Get-VerifiedFile "$base/g2p-english_us_arpa-v2.0.0a/english_us_arpa.zip" (Join-Path $models 'english_us_arpa_g2p.zip') '0EF6A3B288DC0A91A267F98BF556A45BBFEAE198E578398E92AC603A61AD46E5'
Write-Output "Installed local MFA 3.3.7 acoustic alignment: $Destination"
Write-Output 'English acoustic and pronunciation models are local. No recordings are uploaded.'
