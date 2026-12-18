// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyEyelidGuard.h"
#include "Engine/SkeletalMesh.h"
#include "Rendering/SkeletalMeshRenderData.h"
#include "Rendering/SkinWeightVertexBuffer.h"
#include "AnimationRuntime.h"

void FOdysseyEyelidGuard::Initialize(USkeletalMesh* Template,USkeletalMesh* Target)
{
    *this=FOdysseyEyelidGuard();
    if(!Template||!Target)return;
    const auto* SourceRender=Template->GetResourceForRendering();const auto* TargetRender=Target->GetResourceForRendering();
    if(!SourceRender||!TargetRender||SourceRender->LODRenderData.IsEmpty()||TargetRender->LODRenderData.IsEmpty())return;
    const auto& Source=SourceRender->LODRenderData[0];const auto& Data=TargetRender->LODRenderData[0];
    // Shared topology allows an unrigged Creator preset's rim to be located even
    // while its reference joints still describe the archetype. Custom topologies
    // instead use their own fitted joints and skin weights.
    TArray<uint32> SourceIndices,TargetIndices;Source.MultiSizeIndexContainer.GetIndexBuffer(SourceIndices);Data.MultiSizeIndexContainer.GetIndexBuffer(TargetIndices);
    const bool Shared=Source.GetNumVertices()==Data.GetNumVertices()&&SourceIndices==TargetIndices;
    const auto& Search=Shared?Source:Data;const auto& SearchRef=(Shared?Template:Target)->GetRefSkeleton();
    const auto& Ref=Target->GetRefSkeleton();Reference=Ref.GetRefBonePose();
    TArray<FTransform> SearchWorld,TargetWorld;
    FAnimationRuntime::FillUpComponentSpaceTransforms(SearchRef,SearchRef.GetRefBonePose(),SearchWorld);
    FAnimationRuntime::FillUpComponentSpaceTransforms(Ref,Reference,TargetWorld);
    ReferenceWorld=TargetWorld;
    for(int32 I=0;I<Ref.GetNum();++I)Parents.Add(Ref.GetParentIndex(I));
    TSet<int32> Needed;
    auto Probe=[&](int32 Vertex)->FProbe
    {
        FProbe Result;const auto& Weights=Data.SkinWeightVertexBuffer;
        for(const auto& Section:Data.RenderSections)if(Vertex>=int32(Section.BaseVertexIndex)&&Vertex<int32(Section.BaseVertexIndex+Section.NumVertices))
        {
            uint32 Offset,Count;Weights.GetVertexInfluenceOffsetCount(Vertex,Offset,Count);
            for(uint32 J=0;J<Count;++J)
            {
                const uint32 Local=Weights.GetBoneIndex(Vertex,J);const double Weight=Weights.GetBoneWeight(Vertex,J)/65535.;
                if(Weight<=0||!Section.BoneMap.IsValidIndex(Local))continue;
                const int32 Bone=Section.BoneMap[Local];if(!TargetWorld.IsValidIndex(Bone))continue;
                Result.Influences.Add({Bone,TargetWorld[Bone].InverseTransformPosition(FVector(Data.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(Vertex))),Weight});
                for(int32 Parent=Bone;Parent!=INDEX_NONE;Parent=Parents[Parent])Needed.Add(Parent);
            }
            break;
        }
        return Result;
    };
    auto Nearest=[&](FName Bone)->int32
    {
        const int32 Index=SearchRef.FindBoneIndex(Bone);if(Index==INDEX_NONE)return INDEX_NONE;
        double Best=TNumericLimits<double>::Max();int32 Found=INDEX_NONE;const auto& Weights=Search.SkinWeightVertexBuffer;
        for(const auto& Section:Search.RenderSections)
        {
            const auto& Materials=(Shared?Template:Target)->GetMaterials();
            if(!Materials.IsValidIndex(Section.MaterialIndex)||!Materials[Section.MaterialIndex].MaterialSlotName.ToString().Contains(TEXT("head")))continue;
            const int32 Local=Section.BoneMap.IndexOfByKey(Index);if(Local==INDEX_NONE)continue;
            for(uint32 V=Section.BaseVertexIndex;V<Section.BaseVertexIndex+Section.NumVertices;++V)
            {
                uint32 Offset,Count;Weights.GetVertexInfluenceOffsetCount(V,Offset,Count);float Influence=0;
                for(uint32 J=0;J<Count;++J)if(Weights.GetBoneIndex(V,J)==Local)Influence+=Weights.GetBoneWeight(V,J)/65535.f;
                if(Influence<.2f)continue;
                const double Distance=FVector::DistSquared(FVector(Search.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(V)),SearchWorld[Index].GetTranslation());
                if(Distance<Best){Best=Distance;Found=V;}
            }
        }
        return Found;
    };
    for(int32 Side=0;Side<2;++Side)
    {
        const FString Prefix=Side==0?TEXT("FACIAL_L_"):TEXT("FACIAL_R_");
        const int32 Eye=Ref.FindBoneIndex(FName(*(Prefix+TEXT("Eye"))));
        // Fit only known shared MetaHuman topology. Custom rigs with different
        // topology retain their authored pivots; no geometry/name guesses.
        if(Shared&&Eye!=INDEX_NONE)
        {
            FBox Bounds(ForceInit);const FString Slot=Side==0?TEXT("eyeLeft"):TEXT("eyeRight");
            for(const auto& Section:Data.RenderSections)
                if(Target->GetMaterials().IsValidIndex(Section.MaterialIndex)&&Target->GetMaterials()[Section.MaterialIndex].MaterialSlotName.ToString().Contains(Slot))
                    for(uint32 V=Section.BaseVertexIndex;V<Section.BaseVertexIndex+Section.NumVertices;++V)
                        Bounds+=TargetWorld[Eye].InverseTransformPosition(FVector(Data.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(V)));
            if(Bounds.IsValid)
            {
                // The cornea protrudes along local +Z. Use the back of the sphere
                // and its transverse radius so that protrusion cannot bias its pivot.
                const double Radius=(Bounds.GetExtent().X+Bounds.GetExtent().Y)*.5;
                if(Radius>.3&&Radius<3)
                {
                    FVector Center=Bounds.GetCenter();Center.Z=Bounds.Min.Z+Radius;
                    EyeOffsets[Side]=TargetWorld[Eye].TransformVector(Center);
                    TSet<int32> Affected;
                    for(int32 I=0;I<Ref.GetNum();++I)
                        if(Ref.GetBoneName(I).ToString().StartsWith(Prefix+TEXT("Eye"))||Affected.Contains(Parents[I]))
                        {EyeBones[Side].Add(I);Affected.Add(I);}
                }
            }
        }
        for(int32 I=0;I<Ref.GetNum();++I)if(Ref.GetBoneName(I).ToString().StartsWith(Prefix+TEXT("Eyelid")))LidBones[Side].Add(I);
        for(int32 Column=1;Column<=3;++Column)
        {
            const int32 Upper=Nearest(FName(*(Prefix+FString::Printf(TEXT("EyelidUpperA%d"),Column))));
            const int32 Lower=Nearest(FName(*(Prefix+FString::Printf(TEXT("EyelidLowerA%d"),Column))));
            if(Upper==INDEX_NONE||Lower==INDEX_NONE)continue;
            const FVector Delta=FVector(Data.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(Upper)-Data.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(Lower));
            if(Delta.Length()<.02)continue;
            auto U=Probe(Upper),L=Probe(Lower);if(U.Influences.IsEmpty()||L.Influences.IsEmpty())continue;
            Pairs[Side].Add({MoveTemp(U),MoveTemp(L),Delta.GetSafeNormal(),FMath::Min(.01,Delta.Length()*.02)});
        }
    }
    Required=Needed.Array();Required.Sort();
}

void FOdysseyEyelidGuard::FitEyePivots(TMap<int32,FTransform>& Pose) const
{
    if(EyeBones[0].IsEmpty()&&EyeBones[1].IsEmpty())return;
    TArray<FTransform> World;World.SetNum(Reference.Num());
    for(int32 I=0;I<Reference.Num();++I)
    {const auto* Value=Pose.Find(I);World[I]=Value?*Value:Reference[I];if(Parents[I]!=INDEX_NONE)World[I]*=World[Parents[I]];}
    const auto Original=World;
    for(int32 Side=0;Side<2;++Side)for(int32 Bone:EyeBones[Side])
    {
        // Conjugate the skin deformation by the pivot offset, without rebinding
        // or moving neutral vertices. Includes descendants such as pupil joints.
        const FQuat Rotation=Original[Bone].GetRotation()*ReferenceWorld[Bone].GetRotation().Inverse();
        World[Bone].AddToTranslation(EyeOffsets[Side]-Rotation.RotateVector(EyeOffsets[Side]));
    }
    for(auto& Bone:Pose)
        Bone.Value=Parents[Bone.Key]==INDEX_NONE?World[Bone.Key]:World[Bone.Key].GetRelativeTransform(World[Parents[Bone.Key]]);
}
double FOdysseyEyelidGuard::Measure(const TMap<int32,FTransform>& Pose,int32 Side,bool SubtractClearance) const
{
    if(!Available(Side))return TNumericLimits<double>::Max();
    TArray<FTransform> World;World.SetNum(Reference.Num());
    for(int32 Bone:Required){const auto* Value=Pose.Find(Bone);World[Bone]=Value?*Value:Reference[Bone];if(Parents[Bone]!=INDEX_NONE)World[Bone]*=World[Parents[Bone]];}
    auto Position=[&](const FProbe& Probe){FVector Result=FVector::ZeroVector;for(const auto& Influence:Probe.Influences)Result+=World[Influence.Bone].TransformPosition(Influence.Position)*Influence.Weight;return Result;};
    double Minimum=TNumericLimits<double>::Max();
    for(const auto& Pair:Pairs[Side])Minimum=FMath::Min(Minimum,FVector::DotProduct(Position(Pair.Upper)-Position(Pair.Lower),Pair.Axis)-(SubtractClearance?Pair.Clearance:0));
    return Minimum;
}
double FOdysseyEyelidGuard::Gap(const TMap<int32,FTransform>& Pose,int32 Side) const {return Measure(Pose,Side,false);}
bool FOdysseyEyelidGuard::NeedsCorrection(const TMap<int32,FTransform>& Pose,int32 Side) const {return Measure(Pose,Side,true)<0;}
float FOdysseyEyelidGuard::Constrain(TMap<int32,FTransform>& Pose,const TMap<int32,FTransform>& Open,int32 Side) const
{
    if(!NeedsCorrection(Pose,Side))return 1;
    const auto Closed=Pose;
    auto Set=[&](float Weight){for(int32 Bone:LidBones[Side]){const auto* End=Closed.Find(Bone);const auto* Start=Open.Find(Bone);if(End&&Start){FTransform Value;Value.Blend(*Start,*End,Weight);Pose.Add(Bone,Value);}}};
    Set(0);
    // If another expression already closes the lids, do not amplify it with a blink.
    if(NeedsCorrection(Pose,Side))return 0;
    float Low=0,High=1;
    for(int32 I=0;I<10;++I){const float Mid=(Low+High)*.5f;Set(Mid);if(NeedsCorrection(Pose,Side))High=Mid;else Low=Mid;}
    Set(Low);return Low;
}
