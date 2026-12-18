// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceInspection.h"
#include "UObject/Package.h"
#include "OdysseyFaceInspectionComponent.h"
#include "OdysseyFaceRegionMaterial.h"
#include "Animation/DebugSkelMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "Materials/Material.h"
#include "Materials/MaterialExpressionVectorParameter.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Rendering/SkeletalMeshRenderData.h"
#include "Rendering/SkeletalMeshLODRenderData.h"
#include "Rendering/SkinWeightVertexBuffer.h"
#include "Serialization/JsonSerializer.h"

bool FOdysseyFaceInspectionSettings::ApplyJson(const FString& Json)
{
    if(Json.Len()>4096)return false;
    TSharedPtr<FJsonObject> Root;
    if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid())return false;
    auto Next=*this;
    for(const auto& Pair:Root->Values)
    {
        if(Pair.Key==TEXT("Mode"))
        {
            if(!Pair.Value->TryGetString(Next.Mode)||(Next.Mode!=TEXT("Anatomy wire")&&Next.Mode!=TEXT("Wireframe")&&Next.Mode!=TEXT("Solid")&&Next.Mode!=TEXT("Solid + wire")&&Next.Mode!=TEXT("Bone weights")))return false;
        }
        else if(Pair.Key==TEXT("Bone"))
        {if(!Pair.Value->TryGetString(Next.Bone)||Next.Bone.IsEmpty()||Next.Bone.Len()>256)return false;}
        else if(Pair.Key==TEXT("LOD"))
        {
            double Value;
            if(Pair.Value->Type!=EJson::Number||!Pair.Value->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value<0||Value>7||FMath::FloorToDouble(Value)!=Value)return false;
            Next.LOD=static_cast<int32>(Value);
        }
        else if(Pair.Key==TEXT("WireColor")||Pair.Key==TEXT("MeshColor"))
        {
            const TArray<TSharedPtr<FJsonValue>>* Values;
            if(!Pair.Value->TryGetArray(Values)||Values->Num()!=3)return false;
            FLinearColor Color(0,0,0,1);
            for(int32 I=0;I<3;++I)
            {double V;if((*Values)[I]->Type!=EJson::Number||!(*Values)[I]->TryGetNumber(V)||!FMath::IsFinite(V)||V<0||V>1)return false;Color.Component(I)=static_cast<float>(V);}
            if(Pair.Key==TEXT("WireColor"))Next.WireColor=Color;else Next.MeshColor=Color;
        }
        else return false;
    }
    *this=Next;return true;
}
FString FOdysseyFaceInspectionSettings::ToJson() const
{
    auto Root=MakeShared<FJsonObject>();Root->SetStringField(TEXT("Mode"),Mode);Root->SetStringField(TEXT("Bone"),Bone);Root->SetNumberField(TEXT("LOD"),LOD);
    for(const auto& Pair:TMap<FString,FLinearColor>{{TEXT("WireColor"),WireColor},{TEXT("MeshColor"),MeshColor}})
    {TArray<TSharedPtr<FJsonValue>> Values;for(int32 I=0;I<3;++I)Values.Add(MakeShared<FJsonValueNumber>(Pair.Value.Component(I)));Root->SetArrayField(Pair.Key,Values);}
    FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
}
FOdysseyFaceInspection::FOdysseyFaceInspection(USkeletalMeshComponent* Source)
{
    if(!Source||!Source->GetSkeletalMeshAsset())return;
    SolidMaterial.Reset(NewObject<UMaterial>(GetTransientPackage(),NAME_None,RF_Transient));
    auto* Color=NewObject<UMaterialExpressionVectorParameter>(SolidMaterial.Get());
    Color->ParameterName=TEXT("InspectionColor");Color->DefaultValue=Settings.MeshColor;
    SolidMaterial->GetExpressionCollection().AddExpression(Color);
    SolidMaterial->GetEditorOnlyData()->BaseColor.Expression=Color;
    SolidMaterial->GetEditorOnlyData()->Roughness.Constant=.8f;
    SolidMaterial->bUsedWithSkeletalMesh=true;SolidMaterial->PostEditChange();
    SolidInstance.Reset(UMaterialInstanceDynamic::Create(SolidMaterial.Get(),GetTransientPackage()));
    Face=NewObject<UOdysseyFaceInspectionComponent>();Face->SetSkeletalMesh(Source->GetSkeletalMeshAsset());
    Face->SetDisablePostProcessBlueprint(true);Face->SetForcedLOD(1);
    Face->bIgnoreLeaderPoseComponentLOD=true; // The leader remains at LOD 0 and supplies all bones.
    Face->SetLeaderPoseComponent(Source,false,false);
    Scene.AddComponent(Face,FTransform::Identity);
    Source->RecalcRequiredBones(Source->GetPredictedLODLevel());
    Source->TickAnimation(0,false);Source->RefreshBoneTransforms();
    RegionFillMaterial.Reset(CreateOdysseyFaceRegionMaterial(false));RegionWireMaterial.Reset(CreateOdysseyFaceRegionMaterial(true));
    RegionFill.Reset(UMaterialInstanceDynamic::Create(RegionFillMaterial.Get(),GetTransientPackage()));
    RegionWire.Reset(UMaterialInstanceDynamic::Create(RegionWireMaterial.Get(),GetTransientPackage()));
    WireOverlay=NewObject<USkeletalMeshComponent>();WireOverlay->SetSkeletalMesh(Source->GetSkeletalMeshAsset());
    WireOverlay->SetDisablePostProcessBlueprint(true);WireOverlay->bIgnoreLeaderPoseComponentLOD=true;
    WireOverlay->SetLeaderPoseComponent(Source,false,false);WireOverlay->SetCastShadow(false);
    Scene.AddComponent(WireOverlay,FTransform::Identity);
    Apply(Settings);Synchronize(Source);
}
FOdysseyFaceInspection::~FOdysseyFaceInspection()
{
    if(WireOverlay){WireOverlay->SetLeaderPoseComponent(nullptr);Scene.RemoveComponent(WireOverlay);}
    if(Face){Face->SetLeaderPoseComponent(nullptr);Scene.RemoveComponent(Face);}
}
int32 FOdysseyFaceInspection::LODCount() const
{return Face&&Face->GetSkeletalMeshAsset()?Face->GetSkeletalMeshAsset()->GetLODNum():0;}
bool FOdysseyFaceInspection::Apply(const FOdysseyFaceInspectionSettings& Value)
{
    if(!Face||Value.LOD<0||Value.LOD>=LODCount()||Face->GetBoneIndex(FName(*Value.Bone))==INDEX_NONE)return false;
    const bool Recount=Value.Bone!=Settings.Bone||Value.LOD!=Settings.LOD||!Weights.Available;
    Face->SetShowBoneWeight(false); // Restore materials before installing the next display material.
    Settings=Value;Face->SetForcedLOD(Settings.LOD+1);Face->UpdateLODStatus();
    SolidInstance->SetVectorParameterValue(TEXT("InspectionColor"),Settings.MeshColor);
    for(int32 I=0;I<Face->GetNumMaterials();++I)Face->SetMaterial(I,SolidInstance.Get());
    Face->SetWireframeMeshOverlayColor(Settings.WireColor);
    Face->BonesOfInterest={Face->GetBoneIndex(FName(*Settings.Bone))};
    Face->SetShowBoneWeight(Settings.Mode==TEXT("Bone weights"));
    const bool Anatomy=Settings.Mode==TEXT("Anatomy wire");
    WireOverlay->SetVisibility(Anatomy);WireOverlay->SetForcedLOD(Settings.LOD+1);WireOverlay->UpdateLODStatus();
    SetHover(INDEX_NONE);
    const auto& Data=Face->GetSkeletalMeshAsset()->GetResourceForRendering()->LODRenderData[Settings.LOD];
    const auto& Materials=Face->GetSkeletalMeshAsset()->GetMaterials();
    for(int32 S=0;S<Data.RenderSections.Num();++S)
    {
        const int32 M=Data.RenderSections[S].MaterialIndex;
        const bool Visible=!Anatomy||!Materials.IsValidIndex(M)||FOdysseyFaceRegions::IsSurfaceMaterial(Materials[M].MaterialSlotName.ToString());
        Face->ShowMaterialSection(M,S,Visible,Settings.LOD);WireOverlay->ShowMaterialSection(M,S,Visible,Settings.LOD);
    }
    if(Anatomy)
    {
        if(Regions.LOD!=Settings.LOD && Regions.Build(Face,Settings.LOD))
        {
            const auto Colors=Regions.VertexColors();
            Face->SetVertexColorOverride(Settings.LOD,Colors);WireOverlay->SetVertexColorOverride(Settings.LOD,Colors);
        }
        for(int32 I=0;I<Face->GetNumMaterials();++I)
        {Face->SetMaterial(I,RegionFill.Get());WireOverlay->SetMaterial(I,RegionWire.Get());}
    }
    Face->MarkRenderStateDirty();
    if(Recount)Weights=ReadWeights(Face,Settings.LOD,Face->BonesOfInterest[0]);
    return true;
}
void FOdysseyFaceInspection::Synchronize(USkeletalMeshComponent* Source)
{
    if(!Face||!Source)return;
    // The leader supplies bone transforms; copy corrective morph values without a second RigLogic solve.
    for(USkeletalMeshComponent* Component:{static_cast<USkeletalMeshComponent*>(Face),WireOverlay})
    {
        Component->SetWorldTransform(Source->GetComponentTransform());
        Component->ActiveMorphTargets=Source->ActiveMorphTargets;Component->MorphTargetWeights=Source->MorphTargetWeights;
        Component->UpdateBounds();Component->UpdateFollowerComponent();
    }
}
FOdysseyBoneWeightStats FOdysseyFaceInspection::ReadWeights(USkeletalMeshComponent* Component,int32 LOD,int32 Bone)
{
    FOdysseyBoneWeightStats Result;
    if(!Component||!Component->GetSkeletalMeshAsset()||Bone<0||Bone>=Component->GetNumBones())return Result;
    const auto* Render=Component->GetSkeletalMeshAsset()->GetResourceForRendering();
    if(!Render||!Render->LODRenderData.IsValidIndex(LOD))return Result;
    const auto* Buffer=Component->GetSkinWeightBuffer(LOD);
    if(!Buffer||!Buffer->GetNumVertices())return Result;
    Result.Available=true;Result.Vertices=Buffer->GetNumVertices();
    for(const auto& Section:Render->LODRenderData[LOD].RenderSections)
        for(uint32 Vertex=Section.BaseVertexIndex;Vertex<Section.BaseVertexIndex+Section.NumVertices;++Vertex)
        {
            if(Vertex>=Result.Vertices){Result.Available=false;return Result;}
            uint32 Offset=0,Count=0;Buffer->GetVertexInfluenceOffsetCount(Vertex,Offset,Count);
            float Weight=0;
            for(uint32 I=0;I<Count;++I)
            {
                const uint32 LocalBone=Buffer->GetBoneIndex(Vertex,I);
                if(Section.BoneMap.IsValidIndex(LocalBone)&&Section.BoneMap[LocalBone]==Bone)Weight+=Buffer->GetBoneWeight(Vertex,I)/65535.f;
            }
            if(Weight>0){++Result.Influenced;Result.Maximum=FMath::Max(Result.Maximum,Weight);}
        }
    return Result;
}
FString FOdysseyFaceInspection::Description() const
{
    if(!Face)return TEXT("No inspection mesh");
    if(Settings.Mode==TEXT("Anatomy wire"))return FString::Printf(TEXT("LOD %d | skin-influence regions | hover: %s"),Settings.LOD,*FOdysseyFaceRegions::Name(static_cast<EOdysseyFaceRegion>(HoverRegion)));
    if(!Weights.Available)return TEXT("Skin weights unavailable for this LOD");
    return FString::Printf(TEXT("LOD %d | %u / %u vertices influenced | maximum %.3f%s"),Settings.LOD,Weights.Influenced,Weights.Vertices,Weights.Maximum,Weights.Influenced==0?TEXT(" | no direct skin influence"):TEXT(""));
}

void FOdysseyFaceInspection::SetHover(int32 Region)
{
    HoverRegion=Region>=0&&Region<static_cast<int32>(EOdysseyFaceRegion::Count)?Region:INDEX_NONE;
    const float ID=HoverRegion==INDEX_NONE?0.f:(HoverRegion+1)/255.f;
    if(RegionFill.IsValid())RegionFill->SetScalarParameterValue(TEXT("HoverRegion"),ID);
    if(RegionWire.IsValid())RegionWire->SetScalarParameterValue(TEXT("HoverRegion"),ID);
}
void FOdysseyFaceInspection::Pick(const FVector& Origin,const FVector& Direction)
{
    if(!Face||Settings.Mode!=TEXT("Anatomy wire")){SetHover(INDEX_NONE);return;}
    Regions.UpdatePose(Face);
    const auto Transform=Face->GetComponentTransform();
    SetHover(Regions.Pick(Transform.InverseTransformPosition(Origin),Transform.InverseTransformVector(Direction).GetSafeNormal()));
}

uint32 FOdysseyFaceInspection::TriangleCount(int32 LOD) const
{
    if(!Face||!Face->GetSkeletalMeshAsset())return 0;
    const auto* Render=Face->GetSkeletalMeshAsset()->GetResourceForRendering();
    if(!Render||!Render->LODRenderData.IsValidIndex(LOD))return 0;
    const auto& Materials=Face->GetSkeletalMeshAsset()->GetMaterials();uint32 Count=0;
    for(const auto& Section:Render->LODRenderData[LOD].RenderSections)
    {
        if(Settings.Mode==TEXT("Anatomy wire")&&Materials.IsValidIndex(Section.MaterialIndex)&&!FOdysseyFaceRegions::IsSurfaceMaterial(Materials[Section.MaterialIndex].MaterialSlotName.ToString()))continue;
        Count+=Section.NumTriangles;
    }
    return Count;
}
FString FOdysseyFaceInspection::DetailLabel(int32 LOD) const
{
    const uint32 Count=TriangleCount(LOD),Full=TriangleCount(0);
    return FString::Printf(TEXT("LOD %d - %s triangles (%d%% of full)"),LOD,*FText::AsNumber(static_cast<int64>(Count)).ToString(),Full?FMath::RoundToInt(100.*Count/Full):0);
}
