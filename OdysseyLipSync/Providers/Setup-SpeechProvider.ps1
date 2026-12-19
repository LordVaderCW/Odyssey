param([string]$Python='python', [string]$Destination='')
$ErrorActionPreference='Stop'
. (Join-Path $PSScriptRoot 'ProviderSetupPaths.ps1')
$toolsDirectory=Get-OdysseyProviderToolsDirectory -ScriptDirectory $PSScriptRoot
if(!$Destination){$Destination=Join-Path $toolsDirectory 'LipSyncSpeech'}
$Destination=[IO.Path]::GetFullPath($Destination)
$requirements=Join-Path $PSScriptRoot 'requirements.lock.txt'
if(!(Test-Path -LiteralPath $requirements -PathType Leaf)){throw "Missing speech dependency lock file: $requirements. Keep the Powershell folder contents together."}
& $Python -m venv $Destination
if($LASTEXITCODE -ne 0){throw 'Python 3.9+ with venv is required (validated with Python 3.13 x64).'}
$runtime=Join-Path $Destination 'Scripts/python.exe'
& $runtime -m pip install -r $requirements
if($LASTEXITCODE -ne 0){throw 'Speech worker dependency installation failed.'}
$model=Join-Path $Destination 'models/small.en'
# Download model weights only. The application later loads these local files with networking disabled.
& $runtime -c 'import sys; from huggingface_hub import snapshot_download; snapshot_download(repo_id="Systran/faster-whisper-small.en",revision="d1d751a5f8271d482d14ca55d9e2deeebbae577f",local_dir=sys.argv[1],allow_patterns=["config.json","model.bin","tokenizer.json","vocabulary.txt"])' $model
if($LASTEXITCODE -ne 0){throw 'Acoustic model download failed.'}
& $runtime -m pip freeze | Set-Content -LiteralPath (Join-Path $Destination 'installed-packages.txt')
Write-Output "Installed local English speech provider: $Destination"
Write-Output 'The model is approximately 484 MB; audio stays local. CPU int8 inference requires no CUDA installation.'
