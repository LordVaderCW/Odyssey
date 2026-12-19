// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
/** Deterministic editor viewport framing. Lens labels use a 36 mm horizontal sensor. */
namespace OdysseyCinematicCamera
{
    struct FPreset {const TCHAR* Name;float Lens,Yaw,Pitch,Roll,Height,TargetZ;};
    inline const TArray<FPreset>& Presets(){static const TArray<FPreset> Values={
        {TEXT("Portrait close-up · 65 mm"),65,0,0,0,1.18f,.02f},
        {TEXT("Medium close-up · 50 mm"),50,0,0,0,1.9f,-.25f},
        {TEXT("Eyes extreme close-up · 85 mm"),85,0,0,0,.48f,.23f},
        {TEXT("Three-quarter portrait · 65 mm"),65,35,0,0,1.25f,.02f},
        {TEXT("Profile portrait · 85 mm"),85,90,0,0,1.25f,.02f},
        {TEXT("Low-angle portrait · 50 mm"),50,20,-15,0,1.35f,0},
        {TEXT("High-angle portrait · 50 mm"),50,-20,18,0,1.35f,.08f},
        {TEXT("Dutch portrait · 50 mm"),50,20,0,12,1.4f,0}};return Values;}
    inline const FPreset* Find(const FString& Name){for(const auto& P:Presets())if(Name==P.Name)return &P;return nullptr;}
    struct FShot {FVector Location,Target;FRotator Rotation;float FOV;};
    inline FShot Solve(const FPreset& P,const FBox& Bounds,double Aspect)
    {
        const FVector Extent=Bounds.GetExtent();const double Height=FMath::Max(1.0,Extent.Z*2),Width=FMath::Max(1.0,FMath::Max(Extent.X,Extent.Y)*2);
        Aspect=FMath::Clamp(Aspect,.25,4.0);FShot Shot;Shot.FOV=FMath::RadiansToDegrees(2*FMath::Atan(18.0/P.Lens));
        const double TanH=FMath::Tan(FMath::DegreesToRadians(Shot.FOV/2)),TanV=TanH/Aspect;
        // Portrait-safe framing fits both axes; extreme close-up intentionally crops the head.
        const double HalfHeight=Height*P.Height/2,HalfWidth=Width*FMath::Min(1.15f,P.Height)/2;
        const double Distance=FMath::Max(HalfHeight/TanV,HalfWidth/TanH)+Extent.Y*.3;
        Shot.Target=Bounds.GetCenter()+FVector(0,0,Height*P.TargetZ);
        FVector Direction(0,FMath::Cos(FMath::DegreesToRadians(P.Pitch)),FMath::Sin(FMath::DegreesToRadians(P.Pitch)));Direction=Direction.RotateAngleAxis(P.Yaw,FVector::UpVector);
        Shot.Location=Shot.Target+Direction*Distance;Shot.Rotation=(Shot.Target-Shot.Location).Rotation();Shot.Rotation.Roll=P.Roll;return Shot;
    }
}
