// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/StrongObjectPtr.h"
#include "OdysseyEyelidGuard.h"
class USkeletalMesh;
class USkeletalMeshComponent;
class FPreviewScene;

/** Native DNA when present; reference-relative template joint motion otherwise.
 * The fallback preserves the selected mesh and its neutral proportions. It does
 * not manufacture character DNA or claim character-specific corrective shapes. */
class FOdysseyFaceDriver
{
public:
    ~FOdysseyFaceDriver();
    bool Initialize(USkeletalMeshComponent* Target,FPreviewScene& Scene,bool AllowNativeDNA=true);
    void Update(const TMap<FName,float>& Controls);
    static FTransform RetargetJoint(const FTransform& Current,const FTransform& Neutral,const FTransform& Reference);
    TSet<FName> Supported;
    bool Mapped=false;
    int32 MappedBones=0;
    FString Status;
    FOdysseyEyelidGuard Eyelids;
    FVector2f EyelidBlend=FVector2f(1,1);
private:
    struct FBone {int32 Source,Target;FTransform Neutral,Reference;};
    TArray<FBone> Bones;
    TMap<FName,float> GazeScales;
    TStrongObjectPtr<USkeletalMesh> Template;
    USkeletalMeshComponent* Source=nullptr;
    USkeletalMeshComponent* Target=nullptr;
    FPreviewScene* Scene=nullptr;
};
