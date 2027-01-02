# Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
# Run against a dedicated preview launched with -OdysseyCaptureTest -OdysseyFaceFrame="<FrameFile>".
# Only explicitly named sources are opened. No take, images or audio are saved.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$FrameFile,
    [string]$Camera,
    [string]$Display,
    [string]$Video,
    [ValidateRange(1,20)][int]$Cycles=3,
    [ValidateRange(1,120)][int]$Seconds=5
)
$ErrorActionPreference='Stop'
if(!$Camera -and !$Display -and !$Video){throw 'Specify a camera name, display device or local video file.'}
$frame=[IO.Path]::GetFullPath($FrameFile)
$process=Get-CimInstance Win32_Process -Filter "Name='UnrealEditor.exe'" | Where-Object {
    $_.CommandLine.Contains($frame) -and $_.CommandLine.Contains('-OdysseyCaptureTest')
}
if(!$process){throw 'Start a dedicated capture test host with this frame path first.'}
if($Video){$Video=(Resolve-Path -LiteralPath $Video).Path}

function Read-CaptureState {
    for($i=0;$i -lt 10;$i++){
        try {return (Get-Content -LiteralPath "$frame.status.json" -Raw | ConvertFrom-Json -AsHashtable)}catch{Start-Sleep -Milliseconds 100}
    }
    throw 'No preview status.'
}
function Wait-CaptureCondition([scriptblock]$Condition,[string]$Description){
    $limit=[DateTime]::UtcNow.AddSeconds(60)
    do{
        Start-Sleep -Milliseconds 150
        $state=Read-CaptureState
        if(& $Condition $state){return}
        if(!(Get-Process -Id $process.ProcessId -ErrorAction SilentlyContinue)){throw 'Preview process exited.'}
    }while([DateTime]::UtcNow -lt $limit)
    throw "Timed out waiting for $Description. $($state.WebcamStatus) $($state.DesktopCaptureStatus) $($state.VideoStatus)"
}
function Send-CaptureCommand([string]$Action,[string]$Name=''){
    $target="$frame.dna.json"
    if(Test-Path -LiteralPath $target){throw 'Another preview command is pending.'}
    [IO.File]::WriteAllText("$target.new",(@{Action=$Action;Name=$Name;In=0;Out=$Seconds}|ConvertTo-Json -Compress))
    Move-Item -LiteralPath "$target.new" -Destination $target
    Wait-CaptureCondition {!(Test-Path -LiteralPath $target)} $Action
}
function Test-LocalInput([string]$Source,[string]$Running,[int]$Cycle){
    $tracked=$false
    $head=$false
    $position=0
    $framesSeen=$false
    $audioSeen=$false
    try{
        Send-CaptureCommand ($Source+'Start')
        Wait-CaptureCondition {param($s) $s[$Running]} $Running
        $until=[DateTime]::UtcNow.AddSeconds($Seconds)
        do{
            $s=Read-CaptureState
            if($s.VideoTakeArmed){throw 'Unexpected armed recording.'}
            $tracked=$tracked -or $s.CameraTrackingReady
            $head=$head -or $s.CameraHeadRotationReady
            if($Source -eq 'testVideo'){
                $position=$s.VideoPosition
                $audioSeen=$audioSeen -or ($s.VideoAudioPlaying -and $s.VideoAudioSeconds -gt 0)
            }
            $framesSeen=$framesSeen -or $(switch($Source){
                webcam {$s.WebcamStatus -match 'Tracking face|No face detected|Move closer|processing fps'}
                testDesktop {$s.DesktopCaptureStatus -match 'Tracking face|No usable face'}
                testVideo {$position -gt 0 -or $s.VideoTrackingReady}
            })
            if(!$s[$Running] -and $Source -ne 'testVideo'){throw "Unexpected $Source stop."}
            Start-Sleep -Milliseconds 150
        }while([DateTime]::UtcNow -lt $until)
        if(!$framesSeen){throw "No solver progress for $Source in $Seconds seconds."}
        if($Source -eq 'testVideo' -and $s.VideoHasAudio -and $s.VideoAudioEnabled -and !$audioSeen){
            throw 'No audio consumed by Unreal during playback.'
        }
        [pscustomobject]@{Source=$Source;Cycle=$Cycle;Tracked=$tracked;Head=$head;VideoSeconds=$position;AudioPlayed=$audioSeen}
    }finally{
        if(Get-Process -Id $process.ProcessId -ErrorAction SilentlyContinue){Send-CaptureCommand ($Source+'Stop')}
        Wait-CaptureCondition {param($s) !$s[$Running]} "$Source shutdown"
        if($Source -eq 'testVideo' -and (Read-CaptureState).VideoAudioPlaying){throw 'Audio still playing after Stop.'}
        Start-Sleep -Milliseconds 500
    }
}
$initial=Read-CaptureState
if(!$initial.ReadyForPlayback -or $initial.WebcamRunning -or $initial.DesktopCaptureRunning -or $initial.VideoRunning -or $initial.VideoTakeArmed){throw 'Use an idle, ready preview.'}
if($Camera){
    Send-CaptureCommand webcamRefresh
    Wait-CaptureCondition {param($s) $Camera -cin $s.WebcamDevices} 'camera enumeration'
    Send-CaptureCommand webcamSelect $Camera
    Wait-CaptureCondition {param($s) !$s.WebcamProbing -and $s.WebcamFormats.Count -gt 0} 'camera formats'
    foreach($cycle in 1..$Cycles){Test-LocalInput webcam WebcamRunning $cycle}
}
if($Display){
    Add-Type -AssemblyName System.Windows.Forms
    if($Display -cnotin [Windows.Forms.Screen]::AllScreens.DeviceName){throw 'Display not found.'}
    Send-CaptureCommand testDesktopSelect $Display
    Test-LocalInput testDesktop DesktopCaptureRunning 1
}
if($Video){
    Send-CaptureCommand testVideoOpen $Video
    Wait-CaptureCondition {param($s) $s.VideoStatus -eq 'Video ready.'} 'video preview'
    Test-LocalInput testVideo VideoRunning 1
}

