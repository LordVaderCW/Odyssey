// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "OdysseyDNAAnimation.h"
/** Optional adjacent phoneme poses, sampled at their midpoints by the desktop. */
struct FOdysseySpeechTransition
{
    bool Valid=false,Word=false;
    double Start=0,Boundary=0,End=0;
    TMap<FName,float> From,To;
};
/** Validated snapshot of facial controls; timing is recording-relative double seconds. */
struct FOdysseyFaceFrame
{
    FString Session;
    /** Optional matched dialogue caption at Seconds; empty in gaps and for older senders. */
    FString Subtitle;
    double Sequence=0, Seconds=0;
    bool Active=false;
    /** Direct desktop slider manipulation bypasses the speech transition filter. */
    bool LivePreview=false;
    bool HasSubtitleState=false,ShowSubtitles=true;double SubtitleRevision=0;
    TMap<FName,float> Curves;
    FString Character;
    bool HasLayers=false;
    TMap<FName,float> Speech,Directions;
    FOdysseyDNADirectionCue DirectionCue;
    FOdysseySpeechTransition Transition;
    /** Rejects oversized, malformed or unsupported frames without changing Out. */
    static bool Parse(const FString& Json,FOdysseyFaceFrame& Out);
};
