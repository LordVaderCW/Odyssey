// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"

/** Per-viewer lighting/camera settings, independent of animation and character resources. */
struct FOdysseyFaceSceneSettings
{
    float Exposure=-2.f, KeyLight=3.14f, Ambient=.8f, LightYaw=-67.5f;
    float LightPitch=-40.f, Background=.02f, FieldOfView=45.f, ViewAngle=0.f;
    FString CameraPreset=TEXT("Speech"), Environment=TEXT("Manual");
    int32 ShadedLOD=0, TargetFPS=60;
    bool CinematicBars=false,SafeGrids=false;
    bool EnvironmentBackground=true;
    bool EnvironmentValues=false;
    /** Applies a bounded JSON patch atomically. Unknown fields and invalid values are rejected. */
    bool ApplyJson(const FString& Json);
    /** Serializes only scene settings, never facial controls. */
    FString ToJson() const;
};
