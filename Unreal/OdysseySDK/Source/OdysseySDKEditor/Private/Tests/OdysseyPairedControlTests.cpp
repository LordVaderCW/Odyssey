// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "OdysseyFaceAppearance.h"
#include "OdysseyFaceDriver.h"
#include "OdysseyFaceCamera.h"
#include "OdysseyFaceAnimInstance.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "PreviewScene.h"
#include "AnimationRuntime.h"
#include "OdysseyFaceRegions.h"
#include "Rendering/SkeletalMeshRenderData.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyPairedControlTest,"Odyssey.LipSync.PairedControlResponse",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyPairedControlTest::RunTest(const FString&)
{
    // Keep one character registered while loading the next so Creator can reuse
    // its synthesis model instead of reloading it between every test head.
    TUniquePtr<FOdysseyFaceAppearance> Previous;
    for(const TCHAR* Name:{TEXT("Template"),TEXT("Bruce"),TEXT("Ada"),TEXT("Jorge")})
    {
        const bool Template=FString(Name)==TEXT("Template");
        auto Current=MakeUnique<FOdysseyFaceAppearance>(Template?TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"):FString::Printf(TEXT("/MetaHumanCharacter/Optional/Presets/%s.%s"),Name,Name));
        auto& Appearance=*Current;
        if(!TestTrue(TEXT("Load paired-control test head"),Appearance.Load()))return false;
        FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
        auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Appearance.Head.Get());Face->SetDisablePostProcessBlueprint(true);
        Scene.AddComponent(Face,FTransform::Identity);Face->SetForcedLOD(1);Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
        FOdysseyFaceDriver Driver;if(!TestTrue(TEXT("Initialize paired-control driver"),Driver.Initialize(Face,Scene,Appearance.HasRig())))return false;
        auto* Instance=CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
        auto Evaluate=[&](const TMap<FName,float>& Controls){Instance->Controls=Controls;Driver.Update(Controls);Face->TickAnimation(1.f/60.f,false);Face->RefreshBoneTransforms();};
        Evaluate({});const auto Neutral=Face->GetBoneSpaceTransforms();const auto NeutralWorld=Face->GetComponentSpaceTransforms();
        const int32 Eyes[]={Face->GetBoneIndex(TEXT("FACIAL_L_Eye")),Face->GetBoneIndex(TEXT("FACIAL_R_Eye"))};
        auto* TemplateMesh=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
        const auto& Search=TemplateMesh->GetResourceForRendering()->LODRenderData[0];TArray<FTransform> SearchWorld;
        FAnimationRuntime::FillUpComponentSpaceTransforms(TemplateMesh->GetRefSkeleton(),TemplateMesh->GetRefSkeleton().GetRefBonePose(),SearchWorld);
        TArray<int32> Tips[2];TArray<FTransform> Bind;
        FAnimationRuntime::FillUpComponentSpaceTransforms(Appearance.Head->GetRefSkeleton(),Appearance.Head->GetRefSkeleton().GetRefBonePose(),Bind);
        FOdysseyFaceCamera Framing;TestTrue(TEXT("Fitted eye landmarks support camera framing"),Framing.Initialize(Face,&Driver.Eyelids));
        const FVector EyeCenter=((Driver.Mapped?Bind:NeutralWorld)[Eyes[0]].GetTranslation()+Driver.Eyelids.PivotOffset(0)+(Driver.Mapped?Bind:NeutralWorld)[Eyes[1]].GetTranslation()+Driver.Eyelids.PivotOffset(1))*.5;
        TestTrue(TEXT("Camera eye close-up targets the physical fitted eyes"),Framing.EyeCenter.Equals(EyeCenter,.01));
        for(int32 Side=0;Side<2;++Side)
        {
            const FString Slot=Side==0?TEXT("eyeLeft"):TEXT("eyeRight");const auto& Eye=SearchWorld[TemplateMesh->GetRefSkeleton().FindBoneIndex(Side==0?TEXT("FACIAL_L_Eye"):TEXT("FACIAL_R_Eye"))];
            double Max=-DBL_MAX;
            for(const auto& Section:Search.RenderSections)if(TemplateMesh->GetMaterials()[Section.MaterialIndex].MaterialSlotName.ToString().Contains(Slot))
                for(uint32 V=Section.BaseVertexIndex;V<Section.BaseVertexIndex+Section.NumVertices;++V)Max=FMath::Max(Max,Eye.InverseTransformPosition(FVector(Search.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(V))).Z);
            for(const auto& Section:Search.RenderSections)if(TemplateMesh->GetMaterials()[Section.MaterialIndex].MaterialSlotName.ToString().Contains(Slot))
                for(uint32 V=Section.BaseVertexIndex;V<Section.BaseVertexIndex+Section.NumVertices;++V)if(Eye.InverseTransformPosition(FVector(Search.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(V))).Z>Max-.01)Tips[Side].Add(V);
        }
        FOdysseyFaceRegions Surface;
        for(bool Posed:{false,true})
        {
            Evaluate(Posed?TMap<FName,float>{{TEXT("CTRL_expressions_eyeLookLeftL"),.30f},{TEXT("CTRL_expressions_eyeLookLeftR"),.30f},{TEXT("CTRL_expressions_eyeLookDownL"),.14f},{TEXT("CTRL_expressions_eyeLookDownR"),.14f}}:TMap<FName,float>{});
            Surface.Build(Face,0);
            FVector Forward[2];
            for(int32 Side=0;Side<2;++Side)
            {
                FVector Tip=FVector::ZeroVector;for(int32 V:Tips[Side])Tip+=FVector(Surface.Positions[V]);Tip/=FMath::Max(1,Tips[Side].Num());
                const FVector Center=(Driver.Mapped?Bind:NeutralWorld)[Eyes[Side]].GetTranslation()+Driver.Eyelids.PivotOffset(Side);
                Forward[Side]=(Tip-Center).GetSafeNormal();
                AddInfo(FString::Printf(TEXT("%s surface %s %s: center %s, tip %s, forward %s, probes %d"),Name,Posed?TEXT("35/43"):TEXT("neutral"),Side==0?TEXT("L"):TEXT("R"),*Center.ToString(),*Tip.ToString(),*Forward[Side].ToString(),Tips[Side].Num()));
                if(Driver.Mapped&&!Posed)TestTrue(TEXT("Mapped neutral iris points along its fitted forward axis"),FVector::DotProduct(Forward[Side],Bind[Eyes[Side]].GetRotation().RotateVector(FVector::UpVector))>FMath::Cos(FMath::DegreesToRadians(.2)));
            }
            if(Driver.Mapped)TestTrue(TEXT("Both visible irises aim together at the reported 35/43 slider position"),FVector::DotProduct(Forward[0],Forward[1])>FMath::Cos(FMath::DegreesToRadians(.2)));
        }
        for(const TCHAR* Stem:{TEXT("eyeLookLeft"),TEXT("eyeLookRight"),TEXT("eyeLookUp"),TEXT("eyeLookDown")})for(float Value:{.25f,.5f,1.f})
        {
            Evaluate({{FName(*(FString(TEXT("CTRL_expressions_"))+Stem+TEXT("L"))),Value},{FName(*(FString(TEXT("CTRL_expressions_"))+Stem+TEXT("R"))),Value}});
            const auto& Pose=Face->GetBoneSpaceTransforms();const auto& World=Face->GetComponentSpaceTransforms();
            double Angle[2]={};
            for(int32 Side=0;Side<2;++Side)
            {
                const int32 Eye=Eyes[Side];if(!TestTrue(TEXT("Eye joint exists"),Pose.IsValidIndex(Eye)))continue;
                const FQuat Delta=World[Eye].GetRotation()*NeutralWorld[Eye].GetRotation().Inverse();
                Angle[Side]=FMath::RadiansToDegrees(Pose[Eye].GetRotation().AngularDistance(Neutral[Eye].GetRotation()));
                AddInfo(FString::Printf(TEXT("%s %s %.2f %s: local %.4f deg, component %s; neutral forward %s; posed forward %s"),Name,Stem,Value,Side==0?TEXT("L"):TEXT("R"),FMath::RadiansToDegrees(Pose[Eye].GetRotation().AngularDistance(Neutral[Eye].GetRotation())),*Delta.Rotator().ToString(),*NeutralWorld[Eye].GetRotation().RotateVector(FVector::UpVector).ToString(),*World[Eye].GetRotation().RotateVector(FVector::UpVector).ToString()));
                TestFalse(TEXT("Eye transform remains finite"),Pose[Eye].ContainsNaN());
            }
            if(Driver.Mapped)TestTrue(TEXT("Mapped gaze strengths produce matching physical rotation on both eyes"),FMath::Abs(Angle[0]-Angle[1])<.02);
        }
        for(int32 Side=0;Side<2;++Side)
        {
            Evaluate({{Side==0?TEXT("CTRL_expressions_eyeLookLeftL"):TEXT("CTRL_expressions_eyeLookLeftR"),.5f}});
            TestTrue(TEXT("Independent gaze leaves the other eye at fitted neutral"),Face->GetBoneSpaceTransforms()[Eyes[1-Side]].Equals(Neutral[Eyes[1-Side]],1.e-4));
        }
        for(const TCHAR* Stem:{TEXT("eyeBlink"),TEXT("eyeWiden"),TEXT("eyeSquintInner"),TEXT("eyeRelax"),TEXT("browRaiseIn"),TEXT("browRaiseOuter"),TEXT("browDown"),TEXT("browLateral"),TEXT("mouthCornerPull"),TEXT("mouthCornerDepress"),TEXT("mouthUpperLipRaise"),TEXT("mouthLowerLipDepress"),TEXT("mouthStretch"),TEXT("mouthLipsPress"),TEXT("mouthUpperLipRollIn"),TEXT("mouthLowerLipRollIn"),TEXT("eyeCheekRaise")})
        {
            const FName Left(*(FString(TEXT("CTRL_expressions_"))+Stem+TEXT("L"))),Right(*(FString(TEXT("CTRL_expressions_"))+Stem+TEXT("R")));
            TestTrue(TEXT("Both paired rig controls are supported"),Driver.Supported.Contains(Left)&&Driver.Supported.Contains(Right));
            for(float Value:{.25f,.5f,1.f})
            {
                Evaluate({{Left,Value},{Right,Value}});const auto& Pose=Face->GetBoneSpaceTransforms();
                double Rotation[2]={},Translation[2]={};int32 Changed[2]={};
                for(int32 Bone=0;Bone<Pose.Num();++Bone)
                {
                    if(!TestFalse(TEXT("Paired controls produce finite joint transforms"),Pose[Bone].ContainsNaN()))break;
                    const FString BoneName=Face->GetBoneName(Bone).ToString();const int32 Side=BoneName.StartsWith(TEXT("FACIAL_L_"))?0:BoneName.StartsWith(TEXT("FACIAL_R_"))?1:INDEX_NONE;
                    if(Side==INDEX_NONE)continue;
                    const double Angle=FMath::RadiansToDegrees(Pose[Bone].GetRotation().AngularDistance(Neutral[Bone].GetRotation()));
                    const double Distance=FVector::Distance(Pose[Bone].GetTranslation(),Neutral[Bone].GetTranslation());
                    Rotation[Side]=FMath::Max(Rotation[Side],Angle);Translation[Side]=FMath::Max(Translation[Side],Distance);
                    if(Angle>.001||Distance>.0001)++Changed[Side];
                }
                AddInfo(FString::Printf(TEXT("%s %s %.2f: L %d joints / %.4f deg / %.4f cm; R %d joints / %.4f deg / %.4f cm"),Name,Stem,Value,Changed[0],Rotation[0],Translation[0],Changed[1],Rotation[1],Translation[1]));
                TestTrue(TEXT("Paired facial control moves joints on both sides"),Changed[0]>0&&Changed[1]>0);
            }
        }
        Evaluate({});for(int32 Bone=0;Bone<Neutral.Num();++Bone)if(!TestTrue(TEXT("Paired controls return to neutral without accumulated deformation"),Face->GetBoneSpaceTransforms()[Bone].Equals(Neutral[Bone],1.e-4)))break;
        Scene.RemoveComponent(Face);
        Previous=MoveTemp(Current);
    }
    return true;
}
