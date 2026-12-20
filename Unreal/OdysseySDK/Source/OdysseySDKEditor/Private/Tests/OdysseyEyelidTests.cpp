// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "OdysseyFaceAppearance.h"
#include "OdysseyFaceDriver.h"
#include "OdysseyFaceAnimInstance.h"
#include "OdysseyFacePoseLibrary.h"
#include "OdysseyFaceRegions.h"
#include "AnimationRuntime.h"
#include "Rendering/SkeletalMeshRenderData.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "PreviewScene.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyEyelidTest,"Odyssey.LipSync.EyelidComposition",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyEyelidTest::RunTest(const FString&)
{
    const FString Idle=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Technical_Loops/Idle/mhc_mh001_fmn_f_idle.mhc_mh001_fmn_f_idle");
    const FString Anger=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Expression_Loops/AngerB/mhc_mh002_fmn_f_facialloop_angry_m_s001.mhc_mh002_fmn_f_facialloop_angry_m_s001");
    const FString Fear=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Expression_Loops/FearB/mhc_mh002_fmn_f_facialloop_fear_m_s001.mhc_mh002_fmn_f_facialloop_fear_m_s001");
    int32 Corrected=0;
    for(const TCHAR* Name:{TEXT("Bruce"),TEXT("Bo"),TEXT("Jorge"),TEXT("Template")})
    {
        const bool Template=FCString::Strcmp(Name,TEXT("Template"))==0;
        FOdysseyFaceAppearance Appearance(Template?TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"):FString::Printf(TEXT("/MetaHumanCharacter/Optional/Presets/%s.%s"),Name,Name));
        if(!TestTrue(TEXT("Load test head"),Appearance.Load()))return false;
        FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
        auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Appearance.Head.Get());Face->SetDisablePostProcessBlueprint(true);
        Scene.AddComponent(Face,FTransform::Identity);Face->SetForcedLOD(1);
        Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
        FOdysseyFaceDriver Driver;if(!TestTrue(TEXT("Initialize head driver"),Driver.Initialize(Face,Scene,Appearance.HasRig())))return false;
        auto* Instance=CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
        Driver.Update({});const auto FittedNeutral=Instance->MappedPose;
        const auto Guard=Driver.Eyelids;
        if(!Template)TestTrue(TEXT("Fallback head has usable skin rim probes"),Guard.Available(0)&&Guard.Available(1));
        else TestFalse(TEXT("Native DNA bypasses fallback contact correction"),Guard.Available(0));
        TestEqual(TEXT("Pivot fitting is restricted to fallback heads"),Guard.HasPivotFit(0)&&Guard.HasPivotFit(1),!Template);
        if(!Template)
        {
            const auto& Ref=Appearance.Head->GetRefSkeleton();TArray<FTransform> Bind;
            FAnimationRuntime::FillUpComponentSpaceTransforms(Ref,Ref.GetRefBonePose(),Bind);
            const auto& Eye=Bind[Ref.FindBoneIndex(TEXT("FACIAL_L_Eye"))];
            const FVector Center=Eye.GetTranslation()+Guard.PivotOffset(0);
            const auto& Data=Appearance.Head->GetResourceForRendering()->LODRenderData[0];TArray<uint32> Indices;Data.MultiSizeIndexContainer.GetIndexBuffer(Indices);
            const TMap<FName,float> Blink{{TEXT("CTRL_expressions_eyeBlinkL"),1},{TEXT("CTRL_expressions_eyeBlinkR"),1}};
            auto Stretch=[&]()
            {
                Driver.Update(Blink);Instance->Controls=Blink;Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();
                FOdysseyFaceRegions Surface;Surface.Build(Face,0);TArray<double> Ratios;
                for(const auto& S:Data.RenderSections)if(Appearance.Head->GetMaterials()[S.MaterialIndex].MaterialSlotName.ToString().Contains(TEXT("head")))
                    for(uint32 I=S.BaseIndex;I<S.BaseIndex+S.NumTriangles*3;I+=3)for(int32 Edge=0;Edge<3;++Edge)
                    {
                        const uint32 A=Indices[I+Edge],B=Indices[I+(Edge+1)%3];
                        const FVector P(Data.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(A)),Q(Data.StaticVertexBuffers.PositionVertexBuffer.VertexPosition(B));
                        const FVector Local=Eye.InverseTransformVector((P+Q)*.5-Center);const double Length=FVector::Distance(P,Q);
                        if(FMath::Abs(Local.X)<1.8&&FMath::Abs(Local.Y)<1.8&&Local.Z>0&&Length>.01)
                            Ratios.Add(FVector3f::Distance(Surface.Positions[A],Surface.Positions[B])/Length);
                    }
                Ratios.Sort();return Ratios.IsEmpty()?0.:Ratios[FMath::FloorToInt((Ratios.Num()-1)*.95)];
            };
            Driver.Eyelids=FOdysseyEyelidGuard();const double Raw=Stretch();Driver.Eyelids=Guard;const double Fitted=Stretch();
            TestTrue(TEXT("Eyelid surface samples are present"),Raw>0&&Fitted>0);
            if(FString(Name)==TEXT("Bruce")||FString(Name)==TEXT("Bo"))TestTrue(TEXT("Actual eyelid surface stretch is reduced, beyond the three contact probes"),Fitted<Raw*.9);
            AddInfo(FString::Printf(TEXT("%s: eyelid edge stretch p95 %.3f -> %.3f"),Name,Raw,Fitted));
        }
        FOdysseyFacePoseLibrary Library(Driver.Supported);Library.AutoHeadMotion=false;Library.LoadDefaultBlinks();
        FOdysseyFacePoseEntry Entry;Entry.Kind=TEXT("AnimSequence");Entry.Label=TEXT("FearB");Entry.Path=Fear;
        TestTrue(TEXT("Load main expression"),Library.Select(Entry,0));Library.Intensity=.5;
        for(const auto& Region:TMap<FString,FString>{{TEXT("Eyes"),Anger},{TEXT("Eyebrows"),Fear},{TEXT("Eyelids"),Idle}})
        {Entry.Region=Region.Key;Entry.Path=Region.Value;TestTrue(TEXT("Load independent native regional loop"),Library.Select(Entry,0));}
        Library.Playing=false;
        double UpdateSeconds=0;int32 Frames=0;
        for(float Weight:{0.f,.5f,1.f})for(double Time:{0.,2.,6.65,6.7,6.75,6.83333349,6.9,7.})for(bool Manual:{false,true})
        {
            for(auto& Region:Library.Regions)Region.Value.Weight=Weight;
            Library.Seek(Time,0);TMap<FName,float> Controls{{TEXT("CTRL_expressions_jawOpen"),.37f}};
            if(Manual)Controls.Add(TEXT("CTRL_expressions_eyeBlinkL"),1);
            Library.Blend(Controls,0);
            Driver.Eyelids=FOdysseyEyelidGuard();Driver.Update(Controls);const auto Unfitted=Instance->MappedPose;auto Raw=Unfitted;Guard.FitEyeGeometry(Raw);
            if(Driver.Mapped)for(const auto& Bone:Unfitted)
            {
                const auto Region=FOdysseyFaceRegions::ClassifyBone(Appearance.Head->GetRefSkeleton().GetBoneName(Bone.Key).ToString());
                if(Region!=EOdysseyFaceRegion::LeftEye&&Region!=EOdysseyFaceRegion::RightEye&&Region!=EOdysseyFaceRegion::LeftLid&&Region!=EOdysseyFaceRegion::RightLid)
                    TestTrue(TEXT("Pivot fitting preserves eyebrows, jaw and non-eye facial joints in the same evaluated pose"),Raw.FindChecked(Bone.Key).Equals(Bone.Value,1.e-4));
            }
            Driver.Eyelids=Guard;const double Start=FPlatformTime::Seconds();Driver.Update(Controls);UpdateSeconds+=FPlatformTime::Seconds()-Start;++Frames;
            if(Driver.Mapped)
            {
                for(int32 Side=0;Side<2;++Side)
                {
                    if(Driver.EyelidBlend[Side]<1)++Corrected;
                    TestTrue(FString::Printf(TEXT("%s weight %.1f time %.3f manual %d side %d: skin rims remain ordered"),Name,Weight,Time,Manual,Side),Guard.Gap(Instance->MappedPose,Side)>=0);
                }
            }
        }
        Driver.Update({});
        if(Driver.Mapped)
        {
            // Compare the contact operation against the very same evaluated pose;
            // separate RigLogic runs have floating-point/ML variation unrelated to it.
            const auto Open=Instance->MappedPose;auto Overlap=Open;
            const auto& Ref=Appearance.Head->GetRefSkeleton();
            const int32 Upper=Ref.FindBoneIndex(TEXT("FACIAL_L_EyelidUpperA"));
            Overlap.FindChecked(Upper).AddToTranslation(FVector(0,4,0));const auto Before=Overlap;
            TestTrue(TEXT("Contact regression supplies a crossed upper lid"),Guard.NeedsCorrection(Overlap,0));
            TestTrue(TEXT("Contact correction reduces the crossed lid"),Guard.Constrain(Overlap,Open,0)<1);
            TestTrue(TEXT("Contact correction restores separation"),Guard.Gap(Overlap,0)>=0);
            for(const auto& Bone:Before)if(!Ref.GetBoneName(Bone.Key).ToString().StartsWith(TEXT("FACIAL_L_Eyelid")))
                TestTrue(TEXT("Contact correction preserves gaze, eyebrows, speech and the other eye exactly"),Overlap.FindChecked(Bone.Key).Equals(Bone.Value,1.e-8));
        }
        if(Driver.Mapped)for(const auto& Bone:Instance->MappedPose)
            if(!TestTrue(TEXT("Returning to fitted neutral has no accumulated correction"),Bone.Value.Equals(FittedNeutral.FindChecked(Bone.Key),1.e-4)))break;
        AddInfo(FString::Printf(TEXT("%s: %d mixed-loop frames; mean driver update %.3f ms"),Name,Frames,UpdateSeconds*1000/Frames));
        Scene.RemoveComponent(Face);
    }
    AddInfo(FString::Printf(TEXT("Contact limit used for %d eye frames after pivot fitting"),Corrected));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyRegionalFidelityTest,"Odyssey.LipSync.RegionalClipFidelity",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyRegionalFidelityTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Appearance(TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));if(!Appearance.Load())return false;
    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Appearance.Head.Get());Scene.AddComponent(Face,FTransform::Identity);
    FOdysseyFaceDriver Driver;if(!Driver.Initialize(Face,Scene,true))return false;
    const FString Path=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Technical_Loops/Idle/mhc_mh001_fmn_f_idle.mhc_mh001_fmn_f_idle");
    FOdysseyFacePoseLibrary Whole(Driver.Supported),Split(Driver.Supported);
    for(auto* Library:{&Whole,&Split}){Library->AutoHeadMotion=false;Library->DefaultBlinks=false;Library->ProtectSpeech=false;}
    FOdysseyFacePoseEntry Entry;Entry.Kind=TEXT("AnimSequence");Entry.Path=Path;Entry.Label=TEXT("Idle");TestTrue(TEXT("Load intact idle"),Whole.Select(Entry,0));
    for(const TCHAR* Region:{TEXT("Eyes"),TEXT("Eyebrows"),TEXT("Eyelids")}){Entry.Region=Region;TestTrue(TEXT("Load split idle"),Split.Select(Entry,0));}
    Whole.Playing=Split.Playing=false;
    for(double Time:{0.,2.,6.7,6.75,6.83333349,6.9,7.,19.85})
    {
        Whole.Seek(Time,0);Split.Seek(Time,0);TMap<FName,float> A,B;Whole.Blend(A,0);Split.Blend(B,0);
        for(const auto& Control:Driver.Supported)for(const TCHAR* Region:{TEXT("Eyes"),TEXT("Eyebrows"),TEXT("Eyelids")})
            if(FOdysseyFacePoseLibrary::MatchesRegion(Region,Control))TestEqual(TEXT("Splitting one native clip preserves its eye/brow/lid controls"),B.FindRef(Control),A.FindRef(Control));
    }
    Scene.RemoveComponent(Face);return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyRegionalWeightsTest,"Odyssey.LipSync.RegionalBlendWeights",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyRegionalWeightsTest::RunTest(const FString&)
{
    const FName Eye(TEXT("CTRL_expressions_eyeLookLeftL")),Brow(TEXT("CTRL_expressions_browDownL")),Lid(TEXT("CTRL_expressions_eyeBlinkL")),Jaw(TEXT("CTRL_expressions_jawOpen"));
    FOdysseyFacePoseLibrary Library(TSet<FName>{Eye,Brow,Lid,Jaw});Library.DefaultBlinks=false;
    const TMap<FString,FName> Names{{TEXT("Eyes"),Eye},{TEXT("Eyebrows"),Brow},{TEXT("Eyelids"),Lid}};
    for(const auto& Name:Names){auto& Layer=Library.Regions[Name.Key];Layer.Curves.FindOrAdd(Name.Value).AddKey(0,.8f);Layer.Duration=2;Layer.Weight=0;}
    Library.UpdateDuration();Library.Playing=false;
    for(const auto& Selected:Names)for(float Weight:{0.f,.5f,1.f})
    {
        Library.Regions[Selected.Key].Weight=Weight;
        TMap<FName,float> Controls{{Eye,.2f},{Brow,.2f},{Lid,.2f},{Jaw,.37f}};Library.Blend(Controls,0);
        for(const auto& Name:Names)TestTrue(TEXT("Independent region weight uses the selected amount"),FMath::IsNearlyEqual(Controls[Name.Value],Name.Key==Selected.Key?.2f+.6f*Weight:.2f));
        TestEqual(TEXT("Regional blending preserves dialogue"),Controls[Jaw],.37f);
        Library.Regions[Selected.Key].Weight=0;
    }
    return true;
}
