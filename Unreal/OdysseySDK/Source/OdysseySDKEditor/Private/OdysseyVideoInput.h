// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"

enum class EOdysseyVideoInput { Display, File };

struct FOdysseyVideoDisplay
{
    FString Device, Label;
    FIntRect Bounds;
};

/** Immutable for the duration of a capture. Crop coordinates are normalized to the source. */
struct FOdysseyVideoInputConfig
{
    EOdysseyVideoInput Kind=EOdysseyVideoInput::Display;
    FString DisplayDevice, File;
    FBox2D Crop=FBox2D(FVector2D(0,0),FVector2D(1,1));
    double InSeconds=0,OutSeconds=0; // zero out point means end of file
    bool Validate(FString& Error) const;
    bool CropPixels(FIntPoint Size,FIntRect& Rect) const;
    static FIntPoint OutputSize(FIntPoint Size);
};

struct FOdysseyVideoInputFrame
{
    FIntPoint Size=FIntPoint::ZeroValue;
    TArray<uint8> BGRA;
    double SourceSeconds=0;
};

/** Video-only local input. Run on a worker; cancellation is checked while pacing frames. */
class FOdysseyVideoInput
{
public:
    static TArray<TSharedPtr<FOdysseyVideoDisplay>> Displays();
    static bool Run(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,
        TFunctionRef<void(FOdysseyVideoInputFrame&&)> Frame,FString& Error);
};
