// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
/** Deterministic editor viewport framing. Lens labels use a 36 mm horizontal sensor. */
namespace OdysseyCinematicCamera
{
    enum class EFocus { Portrait, Eyes, Mouth };
    struct FPreset
    {
        const TCHAR* Name; // Stable scene and remote command identifier.
        const TCHAR* Button;
        float Lens,Yaw,Pitch,Roll,Height,TargetZ;
        EFocus Focus=EFocus::Portrait;
    };
    inline const TArray<FPreset>& Presets()
    {
        // L and R refer to the performer's visible cheek. Keep mirrored views adjacent.
        static const TArray<FPreset> Values={
            {TEXT("Portrait close-up · 65 mm"),TEXT("Portrait"),65,0,0,0,1.18f,.02f},
            {TEXT("Medium close-up · 50 mm"),TEXT("Medium"),50,0,0,0,1.9f,-.25f},
            {TEXT("Head and shoulders · 40 mm"),TEXT("Bust"),40,0,0,0,2.55f,-.55f},
            {TEXT("Eyes extreme close-up · 85 mm"),TEXT("Eyes"),85,0,0,0,.24f,.23f,EFocus::Eyes},

            {TEXT("Left three-quarter portrait · 65 mm"),TEXT("3/4 L"),65,-35,0,0,1.25f,.02f},
            {TEXT("Three-quarter portrait · 65 mm"),TEXT("3/4 R"),65,35,0,0,1.25f,.02f},
            {TEXT("Left profile portrait · 85 mm"),TEXT("Profile L"),85,-90,0,0,1.25f,.02f},
            {TEXT("Profile portrait · 85 mm"),TEXT("Profile R"),85,90,0,0,1.25f,.02f},

            {TEXT("Left low-angle portrait · 50 mm"),TEXT("Low L"),50,-20,-15,0,1.35f,0},
            {TEXT("Low-angle portrait · 50 mm"),TEXT("Low R"),50,20,-15,0,1.35f,0},
            {TEXT("High-angle portrait · 50 mm"),TEXT("High L"),50,-20,18,0,1.35f,.08f},
            {TEXT("Right high-angle portrait · 50 mm"),TEXT("High R"),50,20,18,0,1.35f,.08f},

            {TEXT("Left Dutch portrait · 50 mm"),TEXT("Dutch L"),50,-20,0,-12,1.4f,0},
            {TEXT("Dutch portrait · 50 mm"),TEXT("Dutch R"),50,20,0,12,1.4f,0},
            {TEXT("Overhead portrait · 50 mm"),TEXT("Above"),50,0,60,0,1.35f,.05f},
            {TEXT("Rear portrait · 65 mm"),TEXT("Rear"),65,180,0,0,1.45f,0},

            {TEXT("Left lip close-up · 100 mm"),TEXT("Lips L"),100,-60,0,0,.32f,-.2f,EFocus::Mouth},
            {TEXT("Front lip close-up · 100 mm"),TEXT("Lips"),100,0,0,0,.32f,-.2f,EFocus::Mouth},
            {TEXT("Right lip close-up · 100 mm"),TEXT("Lips R"),100,60,0,0,.32f,-.2f,EFocus::Mouth},
            {TEXT("Jaw from below · 85 mm"),TEXT("Jaw"),85,0,-28,0,.56f,-.2f,EFocus::Mouth}
        };
        return Values;
    }
    inline const FPreset* Find(const FString& Name){for(const auto& P:Presets())if(Name==P.Name)return &P;return nullptr;}
    struct FShot {FVector Location,Target;FRotator Rotation;float FOV;};
    inline FShot Solve(const FPreset& P,const FBox& Bounds,double Aspect)
    {
        const FVector Extent=Bounds.GetExtent();const double Height=FMath::Max(1.0,Extent.Z*2),Width=FMath::Max(1.0,FMath::Max(Extent.X,Extent.Y)*2);
        Aspect=FMath::Clamp(Aspect,.25,4.0);FShot Shot;Shot.FOV=FMath::RadiansToDegrees(2*FMath::Atan(18.0/P.Lens));
        const double TanH=FMath::Tan(FMath::DegreesToRadians(Shot.FOV/2)),TanV=TanH/Aspect;
        // Portrait-safe framing fits both axes; extreme close-up intentionally crops the head.
        const double HalfHeight=Height*P.Height/2,HalfWidth=Width*(P.Height<1? .85f:1.15f)/2;
        const double Distance=FMath::Max(HalfHeight/TanV,HalfWidth/TanH)+Extent.Y*.3;
        Shot.Target=Bounds.GetCenter()+FVector(0,0,Height*P.TargetZ);
        FVector Direction(0,FMath::Cos(FMath::DegreesToRadians(P.Pitch)),FMath::Sin(FMath::DegreesToRadians(P.Pitch)));Direction=Direction.RotateAngleAxis(P.Yaw,FVector::UpVector);
        Shot.Location=Shot.Target+Direction*Distance;Shot.Rotation=(Shot.Target-Shot.Location).Rotation();Shot.Rotation.Roll=P.Roll;return Shot;
    }
}
