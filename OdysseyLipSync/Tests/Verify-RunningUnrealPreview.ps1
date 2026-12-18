param(
    [Parameter(Mandatory=$true)][int]$EditorProcessId,
    [Parameter(Mandatory=$true)][string]$FramePath,
    [Parameter(Mandatory=$true)][string]$OutputDirectory
)
$ErrorActionPreference='Stop'
$editor=Get-CimInstance Win32_Process -Filter "ProcessId=$EditorProcessId"
if(!$editor -or $editor.Name -ne 'UnrealEditor.exe'){throw 'The supplied process is not a running Unreal editor.'}
$normalCommand=$editor.CommandLine.Replace('/','\')
$normalFrame=[IO.Path]::GetFullPath($FramePath).Replace('/','\')
if($normalCommand.IndexOf('-OdysseyFaceFrame="'+$normalFrame+'"',[StringComparison]::OrdinalIgnoreCase) -lt 0){throw 'The supplied stream does not belong to this editor.'}
$OutputDirectory=[IO.Path]::GetFullPath($OutputDirectory)
New-Item -ItemType Directory -Path $OutputDirectory -Force | Out-Null
function Read-PreviewJson([string]$Path){
    $lastError=$null
    for($attempt=0;$attempt -lt 20;$attempt++){
        try {return (Get-Content -LiteralPath $Path -Raw -ErrorAction Stop | ConvertFrom-Json)}
        catch {$lastError=$_;Start-Sleep -Milliseconds 50}
    }
    throw $lastError
}
$before=Read-PreviewJson ($FramePath+'.status.json')
$source=Read-PreviewJson $FramePath
if(!$before.ReadyForPlayback){throw 'Unreal must be ready before testing reconnection.'}
$results=@()
for($iteration=1;$iteration -le 3;$iteration++){
    $request=$FramePath+'.open.json';$temporary=$request+'.'+[Guid]::NewGuid().ToString('N')+'.tmp'
    [IO.File]::WriteAllText($temporary,'{"Version":1,"Action":"Open"}')
    if(Test-Path -LiteralPath $request){[IO.File]::Replace($temporary,$request,$null)}else{[IO.File]::Move($temporary,$request)}
    $deadline=[DateTime]::UtcNow.AddSeconds(15)
    do {
        Start-Sleep -Milliseconds 150
        $after=Read-PreviewJson ($FramePath+'.status.json')
        $acknowledged=!(Test-Path -LiteralPath $request) -and $after.ReadyForPlayback -and $after.Sequence -gt $before.Sequence
    } while(!$acknowledged -and [DateTime]::UtcNow -lt $deadline)
    if(!$acknowledged){throw "Reopen request $iteration was not acknowledged."}
    if($after.CharacterInstance -ne $before.CharacterInstance){throw 'Reopening rebuilt the character.'}
    if($after.Mesh -ne $before.Mesh){throw 'Reopening changed the selected character.'}
    $current=Read-PreviewJson $FramePath
    if($current.Session -ne $source.Session){throw 'Reopening replaced the active desktop stream.'}
    $stillRunning=Get-CimInstance Win32_Process -Filter "ProcessId=$EditorProcessId"
    if(!$stillRunning -or $stillRunning.CreationDate -ne $editor.CreationDate){throw 'The original Unreal editor was replaced.'}
    $results+=[pscustomobject]@{iteration=$iteration;editorProcessId=$EditorProcessId;characterInstance=$after.CharacterInstance;sequence=$after.Sequence;seconds=$after.Seconds;ready=$after.ReadyForPlayback;status=$after.Status;desktopSession=$current.Session}
    $before=$after
}
$results | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $OutputDirectory 'reconnection.json')
'PASS: three reopen requests acknowledged by the same running Unreal editor and character; active desktop stream retained. No application was closed or restarted.' | Tee-Object -FilePath (Join-Path $OutputDirectory 'reconnection.txt')
