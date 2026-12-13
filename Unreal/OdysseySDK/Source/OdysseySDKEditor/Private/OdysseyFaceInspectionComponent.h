// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Animation/DebugSkelMeshComponent.h"
#include "OdysseyFaceInspectionComponent.generated.h"

/** Requests the bones of every inspection LOD from the full-detail pose leader. */
UCLASS(Transient)
class UOdysseyFaceInspectionComponent : public UDebugSkelMeshComponent
{
    GENERATED_BODY()
public:
    virtual void GetAdditionalRequiredBonesForLeader(int32 LODIndex,TArray<FBoneIndexType>& InOutRequiredBones) const override;
};
