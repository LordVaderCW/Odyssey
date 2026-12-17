// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
struct FOdysseyFaceFrame;
/** Recording-time transition shaping. No history, playback delay, or changes to source keys. */
struct FOdysseySpeechBlend
{
    bool Enabled=true;
    float PhonemeMs=80, WordMs=120, Strength=.5f;
    FString Shape=TEXT("SmoothStep");
    /** Applies only valid, adjacent speech context; contact and authored controls are preserved. */
    void Apply(const FOdysseyFaceFrame& Frame,TMap<FName,float>& Controls) const;
    /** Atomic validated settings patch; unknown fields and non-finite values are rejected. */
    bool ApplyJson(const FString& Json);
    FString ToJson() const;
    float Ease(float T) const;
};
