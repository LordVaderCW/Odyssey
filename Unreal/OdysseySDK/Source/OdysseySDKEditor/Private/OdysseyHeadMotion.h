// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/StrongObjectPtr.h"
#include "Animation/AnimSequence.h"

/** Reference-relative rotation and bone-local translation in source bone-length units. */
struct FOdysseyHeadMotionDelta
{
    FQuat Rotation=FQuat::Identity;
    FVector Translation=FVector::ZeroVector;
};

/** Extracts only the MetaHuman neck/head chain; never imports root, torso or facial tracks. */
class FOdysseyHeadMotion
{
public:
    TStrongObjectPtr<UAnimSequence> Sequence;
    TMap<FName,FTransform> Reference;
    FString Name,Path,Status;
    double Duration=0;
    bool Load(const FString& AssetPath,const FString& Label);
    void Clear();
    TMap<FName,FOdysseyHeadMotionDelta> Evaluate(double Seconds) const;
    static bool IsHeadBone(FName Bone);
    static FOdysseyHeadMotionDelta Relative(const FTransform& Reference,const FTransform& Pose);
    /** Applies a shortest-arc rotational additive over the already evaluated facial pose. */
    static FTransform Apply(const FTransform& Base,const FTransform& TargetReference,const FOdysseyHeadMotionDelta& Delta,float Weight);
};
