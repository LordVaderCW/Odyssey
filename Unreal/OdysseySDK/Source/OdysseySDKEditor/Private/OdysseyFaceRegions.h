// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
class USkeletalMeshComponent;

/** Semantic display groups inferred from named MetaHuman skin influences, not rig edits. */
enum class EOdysseyFaceRegion : uint8
{
    Skin, Neck, LeftEye, RightEye, LeftLid, RightLid, LeftBrow, RightBrow,
    Nose, UpperLip, LowerLip, LeftCheek, RightCheek, LeftEar, RightEar, Teeth, Tongue, Count
};

/** Per-LOD stable region labels and a morph-aware posed mesh for frontmost triangle picking. */
class FOdysseyFaceRegions
{
public:
    int32 LOD=INDEX_NONE;
    TArray<EOdysseyFaceRegion> Labels;
    TArray<FVector3f> Positions;
    TArray<uint32> Indices;
    bool Build(USkeletalMeshComponent* Face,int32 InLOD);
    void UpdatePose(USkeletalMeshComponent* Face);
    int32 Pick(const FVector& LocalOrigin,const FVector& LocalDirection) const;
    TArray<FColor> VertexColors() const;
    static bool IsSurfaceMaterial(const FString& Slot);
    static EOdysseyFaceRegion ClassifyBone(const FString& Name);
    static FLinearColor Color(EOdysseyFaceRegion Region);
    static FString Name(EOdysseyFaceRegion Region);
    static bool Intersect(const FVector3f& Origin,const FVector3f& Direction,const FVector3f& A,const FVector3f& B,const FVector3f& C,float& Distance,FVector3f& Barycentric);
private:
    TArray<int32> VertexSections;
};
