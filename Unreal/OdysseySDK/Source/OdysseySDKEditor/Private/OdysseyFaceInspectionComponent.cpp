// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceInspectionComponent.h"
#include "Engine/SkeletalMesh.h"
#include "Rendering/SkeletalMeshRenderData.h"

void UOdysseyFaceInspectionComponent::GetAdditionalRequiredBonesForLeader(int32 LODIndex,TArray<FBoneIndexType>& InOutRequiredBones) const
{
    Super::GetAdditionalRequiredBonesForLeader(LODIndex,InOutRequiredBones);
    const auto* Mesh=GetSkeletalMeshAsset();
    const auto* Render=Mesh?Mesh->GetResourceForRendering():nullptr;
    if(!Render)return;
    // Reduced face LODs can use grouping bones absent from LOD 0's active set.
    // Both components share the same skeleton. Include every LOD once so changing
    // inspection detail never reads unevaluated component-space transforms.
    for(const auto& LOD:Render->LODRenderData)
        for(const FBoneIndexType Bone:LOD.RequiredBones)InOutRequiredBones.AddUnique(Bone);
    InOutRequiredBones.Sort();
}
