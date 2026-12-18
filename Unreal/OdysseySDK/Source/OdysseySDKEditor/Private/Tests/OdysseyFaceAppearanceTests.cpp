// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "MetaHumanCharacter.h"
#include "GroomAsset.h"
#include "../OdysseyFaceAppearance.h"
#include "Components/SkeletalMeshComponent.h"
#include "PreviewScene.h"
#include "Engine/SkeletalMesh.h"
#include "../OdysseyFaceDriver.h"
#include "../OdysseyFaceAnimInstance.h"
#include "../OdysseyFaceInspection.h"
#include "Animation/DebugSkelMeshComponent.h"
#include "DNAAsset.h"
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyAppearanceAssetsTest,"Odyssey.LipSync.AppearanceAssets",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyAppearanceAssetsTest::RunTest(const FString&)
{
    for(const TCHAR* Name:{TEXT("Ada"),TEXT("Aoi"),TEXT("Bruce")})
    {
        const FString Path=FString::Printf(TEXT("/MetaHumanCharacter/Optional/Presets/%s.%s"),Name,Name);
        auto* Character=LoadObject<UMetaHumanCharacter>(nullptr,*Path);
        if(!TestNotNull(Name,Character))return false;
        AddInfo(FString::Printf(TEXT("%s: facial DNA %d, blendshapes %d, skin U %.3f V %.3f"),Name,Character->HasFaceDNA(),Character->HasFaceDNABlendshapes(),Character->SkinSettings.Skin.U,Character->SkinSettings.Skin.V));
    }
    FOdysseyFaceAppearance Preview(TEXT("/MetaHumanCharacter/Optional/Presets/Ada.Ada"));
    if(!TestTrue(TEXT("Create native preset preview"),Preview.Load()))return false;
    TestTrue(TEXT("Native preset mesh generated"),Preview.Head.IsValid());
    TestFalse(TEXT("Unrigged preset cannot claim speech support"),Preview.HasRig());
    TestTrue(TEXT("Switch native skin preset"),Preview.SetSkin(TEXT("/MetaHumanCharacter/Optional/Presets/Aoi.Aoi")));
    TestTrue(TEXT("Installed face presets discovered"),FOdysseyFaceAppearance::Discover(false).Num()>0);
    TestTrue(TEXT("Installed hair bindings discovered"),FOdysseyFaceAppearance::Discover(true).Num()>0);
    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Preview.Head.Get());Scene.AddComponent(Face,FTransform::Identity);
    Preview.Dimensions=FVector(1.1,.9,1.05);Preview.ApplyDimensions(Face,FVector(0,0,150));
    TestTrue(TEXT("Width, depth and height apply exactly"),Face->GetComponentScale().Equals(Preview.Dimensions));
    Scene.RemoveComponent(Face);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyAppearancePreferencesTest,"Odyssey.LipSync.AppearancePreferences",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyAppearancePreferencesTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Settings(TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
    TestTrue(TEXT("Accept valid bounded dimensions"),Settings.ApplyJson(TEXT("{\"Width\":1.25,\"Depth\":0.75,\"Height\":1.1}")));
    const FString Before=Settings.ToJson();
    for(const TCHAR* Invalid:{TEXT("{\"Width\":1.26}"),TEXT("{\"Width\":0.74}"),TEXT("{\"Height\":\"NaN\"}"),TEXT("{\"Head\":\"C:/file.uasset\"}"),TEXT("{\"Hair\":\"invalid\"}"),TEXT("{\"Version\":2}"),TEXT("{broken")})
    {
        TestFalse(TEXT("Reject malformed appearance without partial mutation"),Settings.ApplyJson(Invalid));
        TestEqual(TEXT("Keep prior appearance"),Settings.ToJson(),Before);
    }
    FOdysseyFaceAppearance RoundTrip(TEXT("/Test/Test.Test"));
    TestTrue(TEXT("Read saved preferences"),RoundTrip.ApplyJson(Before));
    TestEqual(TEXT("Round trip appearance"),RoundTrip.ToJson(),Before);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyPresetSpeechTest,"Odyssey.LipSync.PresetSpeech",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyPresetSpeechTest::RunTest(const FString&)
{
    // Real DNA-less presets plus a custom duplicated mesh exercise the same path
    // as the UI, independently of the desktop stream and its timing.
    for(const TCHAR* Name:{TEXT("Jorge"),TEXT("Ada"),TEXT("Bruce")})
    {
        FOdysseyFaceAppearance Appearance(FString::Printf(TEXT("/MetaHumanCharacter/Optional/Presets/%s.%s"),Name,Name));
        if(!TestTrue(Name,Appearance.Load()))return false;
        for(bool StripDNA:{false,true})
        {
        TStrongObjectPtr<USkeletalMesh> Custom(DuplicateObject<USkeletalMesh>(Appearance.Head.Get(),GetTransientPackage()));
        if(StripDNA)Custom->RemoveUserDataOfClass(UDNAAsset::StaticClass());
        FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
        auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Custom.Get());Face->SetDisablePostProcessBlueprint(true);
        Scene.AddComponent(Face,FTransform::Identity);Face->SetForcedLOD(1);
        Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
        FOdysseyFaceDriver Driver;
        if(!TestTrue(TEXT("Preset and custom mesh receive a speech driver"),Driver.Initialize(Face,Scene,Appearance.HasRig()&&!StripDNA)))return false;
        TestTrue(TEXT("DNA-less target explicitly uses mapped joints"),Driver.Mapped);
        TestTrue(TEXT("FDS jaw control retained"),Driver.Supported.Contains(TEXT("CTRL_expressions_jawOpen")));
        auto* Instance=CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
        auto Evaluate=[&](const TMap<FName,float>& Controls)
        {Instance->Controls=Controls;Driver.Update(Controls);Face->TickAnimation(1.f/60.f,false);Face->RefreshBoneTransforms();};
        Evaluate({});const auto Neutral=Face->GetBoneSpaceTransforms();
        for(const TCHAR* Control:{TEXT("CTRL_expressions_eyeLookLeftL"),TEXT("CTRL_expressions_eyeLookRightR"),TEXT("CTRL_expressions_eyeLookUpL"),TEXT("CTRL_expressions_eyeLookDownR")})
        {
            if(!TestTrue(TEXT("Gaze control is supported"),Driver.Supported.Contains(Control)))continue;
            Evaluate({{Control,.6f}});
            const auto Gaze=Face->GetBoneSpaceTransforms();bool EyeMoved=false;
            for(const TCHAR* Eye:{TEXT("FACIAL_L_Eye"),TEXT("FACIAL_R_Eye")})
            {
                const int32 Index=Face->GetBoneIndex(Eye);
                if(!TestTrue(TEXT("Eye joint available"),Gaze.IsValidIndex(Index)))continue;
                EyeMoved|=!Gaze[Index].GetRotation().Equals(Neutral[Index].GetRotation(),1.e-4);
                TestTrue(TEXT("Gaze keeps eye center stable"),Gaze[Index].GetTranslation().Equals(Neutral[Index].GetTranslation(),.1));
            }
            TestTrue(TEXT("Gaze rotates an eye"),EyeMoved);
        }
        Evaluate({});
        const int32 Jaw=Face->GetBoneIndex(TEXT("FACIAL_C_Jaw"));
        TestTrue(TEXT("Mapped zero pose preserves selected character's jaw"),Neutral[Jaw].Equals(Custom->GetRefSkeleton().GetRefBonePose()[Jaw],1.e-4));
        FOdysseyFaceInspection Inspector(Face);const auto Vertices=Inspector.Regions.Positions;
        Evaluate({{TEXT("CTRL_expressions_jawOpen"),.8f},{TEXT("CTRL_expressions_mouthFunnelU"),.5f}});
        const auto Open=Face->GetBoneSpaceTransforms();
        TestFalse(TEXT("Speech deforms selected jaw"),Neutral[Jaw].Equals(Open[Jaw],1.e-3));
        Inspector.Synchronize(Face);Inspector.Regions.UpdatePose(Inspector.Face);
        bool Moved=false;for(int32 I=0;I<Vertices.Num();++I)if(!Vertices[I].Equals(Inspector.Regions.Positions[I],.001f)){Moved=true;break;}
        TestTrue(TEXT("Selected mesh vertices follow speech"),Moved);
        Evaluate({});const auto Closed=Face->GetBoneSpaceTransforms();
        for(int32 I=0;I<Closed.Num();++I)if(!TestTrue(TEXT("Silence returns to original neutral without drift"),Closed[I].Equals(Neutral[I],1.e-4)))break;
        AddInfo(FString::Printf(TEXT("%s (%s): %d mapped bones; jaw motion and skinned vertices verified"),Name,StripDNA?TEXT("custom DNA-less mesh"):TEXT("preset with placeholder DNA"),Driver.MappedBones));
        Scene.RemoveComponent(Face);
        }
    }
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyJointRetargetTest,"Odyssey.LipSync.JointRetarget",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyJointRetargetTest::RunTest(const FString&)
{
    const FTransform Source(FRotator(15,40,-20),FVector(2,3,4));
    const FTransform Target(FRotator(-30,10,60),FVector(4,6,8));
    TestTrue(TEXT("Neutral preserves target anatomy"),FOdysseyFaceDriver::RetargetJoint(Source,Source,Target).Equals(Target,1.e-6));
    for(const FVector Axis:{FVector::UpVector,FVector::RightVector,FVector::ForwardVector})
    {
        const FQuat Turn(Axis,.3);FTransform Animated=Source;Animated.SetRotation(Turn*Source.GetRotation());
        const auto Result=FOdysseyFaceDriver::RetargetJoint(Animated,Source,Target);
        TestTrue(TEXT("Different eye orientations retain the same parent-space gaze rotation"),(Result.GetRotation()*Target.GetRotation().Inverse()).Equals(Turn,1.e-6));
    }
    FTransform Translated=Source;Translated.AddToTranslation(FVector(.1,0,0));
    TestTrue(TEXT("Translation stays in parent axes with proportion scaling"),FOdysseyFaceDriver::RetargetJoint(Translated,Source,Target).GetTranslation().Equals(Target.GetTranslation()+FVector(.2,0,0),1.e-6));
    return true;
}
