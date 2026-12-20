// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
class USkeletalMesh;

/** Fits template eye motion to the selected eye geometry, then limits lid contact.
 * Unrigged Creator presets retain archetype joints even after their eye geometry
 * moves. Native character DNA bypasses this preview fallback. */
class FOdysseyEyelidGuard
{
public:
    void Initialize(USkeletalMesh* Template,USkeletalMesh* Target);
    void FitEyeGeometry(TMap<int32,FTransform>& Pose) const;
    bool HasPivotFit(int32 Side) const {return EyeBones[Side].Num()>0;}
    FVector PivotOffset(int32 Side) const {return EyeOffsets[Side];}
    bool NeedsCorrection(const TMap<int32,FTransform>& Pose,int32 Side) const;
    float Constrain(TMap<int32,FTransform>& Pose,const TMap<int32,FTransform>& Open,int32 Side) const;
    double Gap(const TMap<int32,FTransform>& Pose,int32 Side) const;
    bool Available(int32 Side) const {return Pairs[Side].Num()==3;}
private:
    struct FInfluence {int32 Bone;FVector Position;double Weight;};
    struct FProbe {TArray<FInfluence> Influences;};
    struct FPair {FProbe Upper,Lower;FVector Axis;double Clearance;};
    TArray<FPair> Pairs[2];
    TArray<int32> LidBones[2],Required,Parents;
    TArray<int32> EyeBones[2];
    TArray<int32> EyeballBones[2];
    int32 EyeJoints[2]={INDEX_NONE,INDEX_NONE};
    int32 FaceRoot=INDEX_NONE;
    FQuat EyeAlignment[2]={FQuat::Identity,FQuat::Identity};
    FVector EyeOffsets[2]={FVector::ZeroVector,FVector::ZeroVector};
    TArray<FTransform> Reference,ReferenceWorld;
    double Measure(const TMap<int32,FTransform>& Pose,int32 Side,bool SubtractClearance) const;
};
