// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
class USkeletalMeshComponent;
class FOdysseyEyelidGuard;

/** Stable speech framing sampled from the neutral rig, never from moving dialogue poses. */
struct FOdysseyFaceCamera
{
    FVector Target=FVector::ZeroVector;
    double FaceHeight=0;
    FVector EyeCenter=FVector::ZeroVector;
    FVector MouthCenter=FVector::ZeroVector;
    FBox PortraitBounds;
    /** Returns false when the rig lacks usable eye/chin landmarks; callers fit the full mesh. */
    bool Initialize(const USkeletalMeshComponent* Face,const FOdysseyEyelidGuard* FittedEyes=nullptr);
    /** Three-quarter speech camera, adjusted for horizontal FOV and viewport aspect ratio. */
    FVector Location(double HorizontalFOV,double Aspect) const;
};
