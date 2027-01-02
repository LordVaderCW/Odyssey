// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "Misc/FrameRate.h"

enum class EOdysseyVideoInput { Display, File };

struct FOdysseyVideoDisplay
{
    FString Device, Name, Label;
    FIntRect Bounds;
};

struct FOdysseyVideoInfo
{
    FIntPoint Size=FIntPoint::ZeroValue;
    FFrameRate Rate=FFrameRate(30,1);
    double Duration=0;
    bool HasAudio=false;
};

namespace OdysseyVideoTimecode
{
    FString Format(double Seconds,FFrameRate Rate);
    bool Parse(const FString& Text,FFrameRate Rate,double& Seconds);
}

/** Immutable for the duration of a capture. Crop coordinates are normalized to the source. */
struct FOdysseyVideoInputConfig
{
    EOdysseyVideoInput Kind=EOdysseyVideoInput::Display;
    FString DisplayDevice, File;
    FBox2D Crop=FBox2D(FVector2D(0,0),FVector2D(1,1));
    double InSeconds=0,OutSeconds=0; // zero out point means end of file
    // Seconds consumed by Unreal's audio mixer relative to the scene in point.
    // Only present for real-time playback. A negative value uses wall time.
    TSharedPtr<TAtomic<double>> AudioClock;
    // Keep a small lead for the solver and Live Link's game-thread handoff.
    static constexpr double LookAhead=.2;
    bool Validate(FString& Error) const;
    bool CropPixels(FIntPoint Size,FIntRect& Rect) const;
    static FIntPoint OutputSize(FIntPoint Size,int32 LongEdge=1280);
};

struct FOdysseyVideoInputFrame
{
    FIntPoint Size=FIntPoint::ZeroValue;
    TArray<uint8> BGRA;
    double SourceSeconds=0;
    FFrameRate Rate=FFrameRate(30,1);
};

/** Video-only local input. Run on a worker; cancellation is checked while pacing frames. */
class FOdysseyVideoInput
{
public:
    static TArray<TSharedPtr<FOdysseyVideoDisplay>> Displays();
    static bool Probe(const FString& File,FOdysseyVideoInfo& Info,FString& Error,TFunctionRef<bool()> Cancelled);
    static bool Run(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,
        TFunctionRef<void(FOdysseyVideoInputFrame&&)> Frame,FString& Error);
};
