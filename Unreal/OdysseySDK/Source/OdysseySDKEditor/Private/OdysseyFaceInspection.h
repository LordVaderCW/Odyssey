// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "PreviewScene.h"
#include "OdysseyFaceRegions.h"
#include "UObject/StrongObjectPtr.h"

class USkeletalMeshComponent;
class UDebugSkelMeshComponent;
class UMaterial;
class UMaterialInstanceDynamic;

/** Non-destructive settings for the right-hand mesh inspector. Colours are linear RGB. */
struct FOdysseyFaceInspectionSettings
{
    FString Mode=TEXT("Anatomy wire"), Bone=TEXT("FACIAL_C_Jaw");
    int32 LOD=0;
    FLinearColor WireColor=FLinearColor(.1f,.65f,1.f), MeshColor=FLinearColor(.35f,.4f,.45f);
    bool ApplyJson(const FString& Json);
    FString ToJson() const;
};

/** Direct skin-weight statistics, not inherited influence or RigLogic control sensitivity. */
struct FOdysseyBoneWeightStats
{
    bool Available=false;
    uint32 Vertices=0, Influenced=0;
    float Maximum=0;
};

/** Independent rendering state that follows the shaded head's evaluated bones and morphs. */
class FOdysseyFaceInspection
{
public:
    FPreviewScene Scene{FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false)};
    UDebugSkelMeshComponent* Face=nullptr;
    FOdysseyFaceInspectionSettings Settings;
    FOdysseyBoneWeightStats Weights;
    FOdysseyFaceRegions Regions;
    int32 HoverRegion=INDEX_NONE;
    void SetHover(int32 Region);
    void Pick(const FVector& Origin,const FVector& Direction);
    explicit FOdysseyFaceInspection(USkeletalMeshComponent* Source);
    ~FOdysseyFaceInspection();
    bool Apply(const FOdysseyFaceInspectionSettings& Value);
    void Synchronize(USkeletalMeshComponent* Source);
    int32 LODCount() const;
    FString Description() const;
    /** Triangles rendered by the inspection mode at this mesh LOD. */
    uint32 TriangleCount(int32 LOD) const;
    /** Human-readable detail level and reduction relative to LOD 0. */
    FString DetailLabel(int32 LOD) const;
    static FOdysseyBoneWeightStats ReadWeights(USkeletalMeshComponent* Component,int32 LOD,int32 Bone);
private:
    USkeletalMeshComponent* WireOverlay=nullptr;
    TStrongObjectPtr<UMaterial> RegionFillMaterial,RegionWireMaterial;
    TStrongObjectPtr<UMaterialInstanceDynamic> RegionFill,RegionWire;
    TStrongObjectPtr<UMaterial> SolidMaterial;
    TStrongObjectPtr<UMaterialInstanceDynamic> SolidInstance;
};
