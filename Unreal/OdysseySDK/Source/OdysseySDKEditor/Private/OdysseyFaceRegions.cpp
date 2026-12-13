// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceRegions.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "Animation/MorphTarget.h"
#include "Rendering/SkeletalMeshRenderData.h"
#include "Rendering/SkinWeightVertexBuffer.h"

bool FOdysseyFaceRegions::IsSurfaceMaterial(const FString& Slot)
{
    // Transparency cards/shells would obscure the actual eyeball when drawn opaque.
    return !Slot.Contains(TEXT("eyelashes"))&&!Slot.Contains(TEXT("eyeshell"))&&!Slot.Contains(TEXT("eyeEdge"));
}
EOdysseyFaceRegion FOdysseyFaceRegions::ClassifyBone(const FString& Name)
{
    const bool Left=Name.StartsWith(TEXT("FACIAL_L_"));
    if(Name.Contains(TEXT("Eyelid"))||Name.Contains(TEXT("EyeCorner"))||Name.Contains(TEXT("Eyesack"))||Name.Contains(TEXT("Eyelashes")))return Left?EOdysseyFaceRegion::LeftLid:EOdysseyFaceRegion::RightLid;
    if(Name.Contains(TEXT("Forehead"))||Name.Contains(TEXT("Brow")))return Left?EOdysseyFaceRegion::LeftBrow:EOdysseyFaceRegion::RightBrow;
    if(Name.Contains(TEXT("Eye"))||Name.Contains(TEXT("Pupil")))return Left?EOdysseyFaceRegion::LeftEye:EOdysseyFaceRegion::RightEye;
    if(Name.Contains(TEXT("Tongue")))return EOdysseyFaceRegion::Tongue;
    if(Name.Contains(TEXT("Teeth")))return EOdysseyFaceRegion::Teeth;
    if(Name.Contains(TEXT("LipUpper"))||Name.Contains(TEXT("UpperLip")))return EOdysseyFaceRegion::UpperLip;
    if(Name.Contains(TEXT("LipLower"))||Name.Contains(TEXT("LowerLip"))||Name.Contains(TEXT("LipCorner")))return EOdysseyFaceRegion::LowerLip;
    if(Name.Contains(TEXT("Nose"))||Name.Contains(TEXT("Nostril")))return EOdysseyFaceRegion::Nose;
    if(Name.Contains(TEXT("Cheek"))||Name.Contains(TEXT("Nasolabial")))return Left?EOdysseyFaceRegion::LeftCheek:EOdysseyFaceRegion::RightCheek;
    if(Name.Contains(TEXT("Ear")))return Left?EOdysseyFaceRegion::LeftEar:EOdysseyFaceRegion::RightEar;
    if(Name.Contains(TEXT("neck"))||Name.Contains(TEXT("spine"))||Name.Contains(TEXT("clavicle")))return EOdysseyFaceRegion::Neck;
    return EOdysseyFaceRegion::Skin;
}
FLinearColor FOdysseyFaceRegions::Color(EOdysseyFaceRegion Region)
{
    switch(Region)
    {
    case EOdysseyFaceRegion::LeftEye:case EOdysseyFaceRegion::RightEye:return FLinearColor::White;
    case EOdysseyFaceRegion::LeftLid:case EOdysseyFaceRegion::RightLid:return FLinearColor(1,.015f,.025f);
    case EOdysseyFaceRegion::LeftBrow:case EOdysseyFaceRegion::RightBrow:return FLinearColor(.04f,.55f,1);
    case EOdysseyFaceRegion::Nose:return FLinearColor(.5f,.08f,1);
    case EOdysseyFaceRegion::UpperLip:return FLinearColor(1,.035f,.4f);
    case EOdysseyFaceRegion::LowerLip:return FLinearColor(.6f,.03f,.6f);
    case EOdysseyFaceRegion::LeftCheek:case EOdysseyFaceRegion::RightCheek:return FLinearColor(.035f,.5f,.6f);
    case EOdysseyFaceRegion::LeftEar:case EOdysseyFaceRegion::RightEar:return FLinearColor(.6f,.15f,.65f);
    case EOdysseyFaceRegion::Teeth:return FLinearColor(.6f,.7f,1);
    case EOdysseyFaceRegion::Tongue:return FLinearColor(.5f,.04f,.3f);
    case EOdysseyFaceRegion::Neck:return FLinearColor(.15f,.25f,.4f);
    default:return FLinearColor(.3f,.4f,.5f);
    }
}
FString FOdysseyFaceRegions::Name(EOdysseyFaceRegion Region)
{
    static const TCHAR* Names[]={TEXT("Skin / jaw"),TEXT("Neck"),TEXT("Left eye"),TEXT("Right eye"),TEXT("Left eyelids"),TEXT("Right eyelids"),TEXT("Left brow / forehead"),TEXT("Right brow / forehead"),TEXT("Nose"),TEXT("Upper lip"),TEXT("Lower lip / corners"),TEXT("Left cheek"),TEXT("Right cheek"),TEXT("Left ear"),TEXT("Right ear"),TEXT("Teeth"),TEXT("Tongue")};
    const int32 Index=static_cast<int32>(Region);return Index>=0&&Index<UE_ARRAY_COUNT(Names)?Names[Index]:TEXT("None");
}
bool FOdysseyFaceRegions::Build(USkeletalMeshComponent* Face,int32 InLOD)
{
    LOD=INDEX_NONE;Labels.Empty();Positions.Empty();Indices.Empty();VertexSections.Empty();
    if(!Face||!Face->GetSkeletalMeshAsset())return false;
    const auto* Render=Face->GetSkeletalMeshAsset()->GetResourceForRendering();
    if(!Render||!Render->LODRenderData.IsValidIndex(InLOD))return false;
    const auto& Data=Render->LODRenderData[InLOD];const auto* Weights=Face->GetSkinWeightBuffer(InLOD);
    if(!Weights||Weights->GetNumVertices()!=Data.GetNumVertices())return false;
    Labels.Init(EOdysseyFaceRegion::Skin,Data.GetNumVertices());VertexSections.Init(INDEX_NONE,Data.GetNumVertices());
    TArray<EOdysseyFaceRegion> Bones;
    for(int32 Bone=0;Bone<Face->GetNumBones();++Bone)Bones.Add(ClassifyBone(Face->GetBoneName(Bone).ToString()));
    for(int32 SectionIndex=0;SectionIndex<Data.RenderSections.Num();++SectionIndex)
    {
        const auto& Section=Data.RenderSections[SectionIndex];
        for(uint32 Vertex=Section.BaseVertexIndex;Vertex<Section.BaseVertexIndex+Section.NumVertices;++Vertex)
        {
            if(!Labels.IsValidIndex(Vertex))return false;
            VertexSections[Vertex]=SectionIndex;
            float Sums[static_cast<int32>(EOdysseyFaceRegion::Count)]={};uint32 Offset,Count;
            Weights->GetVertexInfluenceOffsetCount(Vertex,Offset,Count);
            for(uint32 I=0;I<Count;++I)
            {
                const uint32 Local=Weights->GetBoneIndex(Vertex,I);
                if(Section.BoneMap.IsValidIndex(Local)&&Bones.IsValidIndex(Section.BoneMap[Local]))
                    Sums[static_cast<int32>(Bones[Section.BoneMap[Local]])]+=Weights->GetBoneWeight(Vertex,I)/65535.f;
            }
            int32 Best=0;for(int32 I=1;I<UE_ARRAY_COUNT(Sums);++I)if(Sums[I]>Sums[Best])Best=I;
            Labels[Vertex]=static_cast<EOdysseyFaceRegion>(Best);
        }
    }
    TArray<uint32> AllIndices;Data.MultiSizeIndexContainer.GetIndexBuffer(AllIndices);
    const auto& Materials=Face->GetSkeletalMeshAsset()->GetMaterials();
    for(const auto& Section:Data.RenderSections)
    {
        if(Materials.IsValidIndex(Section.MaterialIndex)&&!IsSurfaceMaterial(Materials[Section.MaterialIndex].MaterialSlotName.ToString()))continue;
        for(uint32 I=Section.BaseIndex;I<Section.BaseIndex+Section.NumTriangles*3;++I)if(AllIndices.IsValidIndex(I))Indices.Add(AllIndices[I]);
    }
    LOD=InLOD;UpdatePose(Face);return true;
}
TArray<FColor> FOdysseyFaceRegions::VertexColors() const
{
    TArray<FColor> Values;Values.Reserve(Labels.Num());
    for(auto Region:Labels){auto Value=Color(Region).ToFColor(false);Value.A=static_cast<uint8>(Region)+1;Values.Add(Value);}
    return Values;
}
void FOdysseyFaceRegions::UpdatePose(USkeletalMeshComponent* Face)
{
    if(LOD==INDEX_NONE||!Face)return;
    const auto& Data=Face->GetSkeletalMeshAsset()->GetResourceForRendering()->LODRenderData[LOD];
    const auto* Weights=Face->GetSkinWeightBuffer(LOD);if(!Weights)return;
    TArray<FMatrix44f> Matrices;Face->GetCurrentRefToLocalMatrices(Matrices,LOD);
    USkinnedMeshComponent::ComputeSkinnedPositions(Face,Positions,Matrices,Data,*Weights);
    // Engine position helper applies skinning only. Add active corrective deltas in skin space.
    for(const auto& Morph:Face->ActiveMorphTargets)
    {
        if(!Morph.Key||!Face->MorphTargetWeights.IsValidIndex(Morph.Value))continue;
        const float Amount=Face->MorphTargetWeights[Morph.Value];if(FMath::Abs(Amount)<1.e-6f)continue;
        int32 Count=0;const auto* Deltas=Morph.Key->GetMorphTargetDelta(LOD,Count);
        for(int32 I=0;I<Count;++I)
        {
            const uint32 Vertex=Deltas[I].SourceIdx;if(!Positions.IsValidIndex(Vertex)||!VertexSections.IsValidIndex(Vertex))continue;
            const int32 SectionIndex=VertexSections[Vertex];if(!Data.RenderSections.IsValidIndex(SectionIndex))continue;
            const auto& Section=Data.RenderSections[SectionIndex];uint32 Offset,Influences;
            Weights->GetVertexInfluenceOffsetCount(Vertex,Offset,Influences);
            for(uint32 J=0;J<Influences;++J)
            {
                const uint32 Local=Weights->GetBoneIndex(Vertex,J);
                if(Section.BoneMap.IsValidIndex(Local)&&Matrices.IsValidIndex(Section.BoneMap[Local]))
                    Positions[Vertex]+=FVector3f(Matrices[Section.BoneMap[Local]].TransformVector(Deltas[I].PositionDelta))*(Amount*Weights->GetBoneWeight(Vertex,J)/65535.f);
            }
        }
    }
}
bool FOdysseyFaceRegions::Intersect(const FVector3f& Origin,const FVector3f& Direction,const FVector3f& A,const FVector3f& B,const FVector3f& C,float& Distance,FVector3f& Barycentric)
{
    const FVector3f E1=B-A,E2=C-A,P=FVector3f::CrossProduct(Direction,E2);
    const float Det=FVector3f::DotProduct(E1,P);if(FMath::Abs(Det)<1.e-7f)return false;
    const float Inv=1.f/Det;const FVector3f T=Origin-A;
    const float U=FVector3f::DotProduct(T,P)*Inv;if(U<0||U>1)return false;
    const FVector3f Q=FVector3f::CrossProduct(T,E1);const float V=FVector3f::DotProduct(Direction,Q)*Inv;
    if(V<0||U+V>1)return false;
    const float Hit=FVector3f::DotProduct(E2,Q)*Inv;if(Hit<=0)return false;
    Distance=Hit;Barycentric=FVector3f(1-U-V,U,V);return true;
}
int32 FOdysseyFaceRegions::Pick(const FVector& LocalOrigin,const FVector& LocalDirection) const
{
    float Nearest=MAX_flt;int32 Region=INDEX_NONE;
    const FVector3f Origin(LocalOrigin),Direction(LocalDirection);
    for(int32 I=0;I+2<Indices.Num();I+=3)
    {
        const uint32 A=Indices[I],B=Indices[I+1],C=Indices[I+2];
        if(!Positions.IsValidIndex(A)||!Positions.IsValidIndex(B)||!Positions.IsValidIndex(C)||!Labels.IsValidIndex(A)||!Labels.IsValidIndex(B)||!Labels.IsValidIndex(C))continue;
        float Distance;FVector3f Bary;
        if(Intersect(Origin,Direction,Positions[A],Positions[B],Positions[C],Distance,Bary)&&Distance<Nearest)
        {
            Nearest=Distance;float Scores[static_cast<int32>(EOdysseyFaceRegion::Count)]={};
            Scores[static_cast<int32>(Labels[A])]+=Bary.X;Scores[static_cast<int32>(Labels[B])]+=Bary.Y;Scores[static_cast<int32>(Labels[C])]+=Bary.Z;
            Region=0;for(int32 R=1;R<UE_ARRAY_COUNT(Scores);++R)if(Scores[R]>Scores[Region])Region=R;
        }
    }
    return Region;
}
