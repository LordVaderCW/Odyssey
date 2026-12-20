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
#include "AnimationRuntime.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Materials/MaterialInstanceConstant.h"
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
    for(const auto& Parameter:FOdysseyFaceAppearance::MaterialParameters())
    {
        TestTrue(FString(TEXT("Native material supports "))+Parameter.Label,Preview.SupportsMaterialParameter(Parameter));
        if(Parameter.Color)
        {
            const FLinearColor Before=Preview.MaterialColor(Parameter);const FLinearColor Tint(.2f,.6f,.8f);
            Preview.MaterialColors.Add(Parameter.Name,Tint);Preview.ApplyMaterialOverrides();
            bool Applied=false;
            for(const auto& Slot:Preview.Head->GetMaterials())if(auto* Material=Slot.MaterialInterface.Get())
            {
                bool Baked=false;FGuid Guid;
                const TCHAR* Active=Parameter.Skin&&Parameter.Alternate&&Material->GetStaticSwitchParameterValue(FMaterialParameterInfo(TEXT("Use Baked Material")),Baked,Guid)&&!Baked?Parameter.Alternate:Parameter.Name;
                FLinearColor Actual;
                if(Material->GetVectorParameterValue(FMaterialParameterInfo(Active),Actual))
                {TestTrue(TEXT("Tint reaches active shader parameter"),Actual.Equals(Tint));Applied=true;}
            }
            TestTrue(TEXT("At least one material receives tint"),Applied);
            Preview.ResetMaterialOverrides(Parameter.Skin);TestTrue(TEXT("Tint resets to preset"),Preview.MaterialColor(Parameter).Equals(Before));
        }
        else
        {
            const float Before=Preview.MaterialScalar(Parameter),Value=FMath::Lerp(Parameter.Min,Parameter.Max,.37f);
            Preview.MaterialScalars.Add(Parameter.Name,Value);Preview.ApplyMaterialOverrides();
            bool Applied=false;
            for(const auto& Slot:Preview.Head->GetMaterials())if(auto* Material=Slot.MaterialInterface.Get())
            {
                float Actual=0;
                bool Baked=false;FGuid Guid;
                const TCHAR* Active=Parameter.Skin&&Parameter.Alternate&&Material->GetStaticSwitchParameterValue(FMaterialParameterInfo(TEXT("Use Baked Material")),Baked,Guid)&&!Baked?Parameter.Alternate:Parameter.Name;
                if(Material->GetScalarParameterValue(FMaterialParameterInfo(Active),Actual))
                {TestTrue(TEXT("Real material receives slider value"),FMath::IsNearlyEqual(Actual,Value));Applied=true;}
            }
            TestTrue(TEXT("At least one material updated"),Applied);
            Preview.ResetMaterialOverrides(Parameter.Skin);TestTrue(TEXT("Slider resets to preset"),FMath::IsNearlyEqual(Preview.MaterialScalar(Parameter),Before));
        }
    }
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
    TestTrue(TEXT("Preset blinks enabled by default"),Settings.DefaultBlinks);
    TestTrue(TEXT("Blink setting can be saved"),Settings.ApplyJson(TEXT("{\"DefaultBlinks\":false}")));
    TestFalse(TEXT("Reject invalid blink toggle"),Settings.ApplyJson(TEXT("{\"DefaultBlinks\":\"yes\"}")));
    TestTrue(TEXT("Accept valid bounded dimensions"),Settings.ApplyJson(TEXT("{\"Width\":1.25,\"Depth\":0.75,\"Height\":1.1}")));
    TestTrue(TEXT("Read eye and skin overrides"),Settings.ApplyJson(TEXT("{\"MaterialScalars\":{\"Sclera Irritation Veins Opacity\":0.6,\"Basecolor Global Hue Post-Bake\":0.2},\"MaterialColors\":{\"Iris Color Multiply\":[0.1,0.3,0.8]}}")));
    const FString Before=Settings.ToJson();
    for(const TCHAR* Invalid:{TEXT("{\"Width\":1.26}"),TEXT("{\"Width\":0.74}"),TEXT("{\"Height\":\"NaN\"}"),TEXT("{\"Head\":\"C:/file.uasset\"}"),TEXT("{\"Hair\":\"invalid\"}"),TEXT("{\"Version\":2}"),TEXT("{broken")})
    {
        TestFalse(TEXT("Reject malformed appearance without partial mutation"),Settings.ApplyJson(Invalid));
        TestEqual(TEXT("Keep prior appearance"),Settings.ToJson(),Before);
    }
    FOdysseyFaceAppearance RoundTrip(TEXT("/Test/Test.Test"));
    TestFalse(TEXT("Reject unsupported material key"),Settings.ApplyJson(TEXT("{\"MaterialScalars\":{\"Unknown\":1}}")));
    TestFalse(TEXT("Reject unbounded material value"),Settings.ApplyJson(TEXT("{\"MaterialScalars\":{\"Iris Primary Color Hue\":2}}")));
    TestFalse(TEXT("Reject malformed colour"),Settings.ApplyJson(TEXT("{\"MaterialColors\":{\"Iris Color Multiply\":[1,0]}}")));
    TestEqual(TEXT("Invalid material patch is atomic"),Settings.ToJson(),Before);
    TestTrue(TEXT("Read saved preferences"),RoundTrip.ApplyJson(Before));
    TestEqual(TEXT("Round trip appearance"),RoundTrip.ToJson(),Before);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseySkinMaterialBranchTest,"Odyssey.LipSync.SkinMaterialBranch",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseySkinMaterialBranchTest::RunTest(const FString&)
{
    // Both parameter sets are visible to GetParameterValue; only one renders.
    // Exercise head and body slots, with live and assembled/baked skin materials.
    auto* Native=LoadObject<UMaterialInterface>(nullptr,TEXT("/MetaHumanCharacter/Materials/MI_Skin_Head_UI_LOD0.MI_Skin_Head_UI_LOD0"));
    if(!TestNotNull(TEXT("Native skin material"),Native))return false;
    for(bool ExpectedBaked:{false,true})
    {
        TStrongObjectPtr<UMaterialInstanceConstant> Source(NewObject<UMaterialInstanceConstant>());
        Source->SetParentEditorOnly(Native);
        Source->SetStaticSwitchParameterValueEditorOnly(FMaterialParameterInfo(TEXT("Use Baked Material")),ExpectedBaked);
        bool Baked=false;FGuid Guid;
        TestTrue(TEXT("Native skin declares its rendering branch"),Source->GetStaticSwitchParameterValue(FMaterialParameterInfo(TEXT("Use Baked Material")),Baked,Guid));
        TestEqual(TEXT("Exercise live and baked permutations"),Baked,ExpectedBaked);
        FOdysseyFaceAppearance Preview(TEXT("/Test/Test.Test"));
        Preview.Head.Reset(NewObject<USkeletalMesh>());Preview.Body.Reset(NewObject<USkeletalMesh>());
        for(auto* Mesh:{Preview.Head.Get(),Preview.Body.Get()})Mesh->GetMaterials().Add(FSkeletalMaterial(Source.Get()));
        for(const auto& Parameter:FOdysseyFaceAppearance::MaterialParameters())if(Parameter.Skin&&Parameter.Alternate)
        {
            const FName Active=Baked?Parameter.Name:Parameter.Alternate;
            const FName Inactive=Baked?Parameter.Alternate:Parameter.Name;
            float Scalar=0,InactiveScalar=0;FLinearColor Color=FLinearColor::Black,InactiveColor=FLinearColor::Black;bool HasInactive=false;
            if(Parameter.Color){TestTrue(TEXT("Active vector exists"),Source->GetVectorParameterValue(FMaterialParameterInfo(Active),Color));HasInactive=Source->GetVectorParameterValue(FMaterialParameterInfo(Inactive),InactiveColor);Preview.MaterialColors.Add(Parameter.Name,FLinearColor(.8f,.05f,.1f));}
            else {TestTrue(TEXT("Active scalar exists"),Source->GetScalarParameterValue(FMaterialParameterInfo(Active),Scalar));HasInactive=Source->GetScalarParameterValue(FMaterialParameterInfo(Inactive),InactiveScalar);Preview.MaterialScalars.Add(Parameter.Name,.42f);}
            Preview.ApplyMaterialOverrides();
            for(auto* Mesh:{Preview.Head.Get(),Preview.Body.Get()})
            {
                auto* Material=Mesh->GetMaterials()[0].MaterialInterface.Get();
                if(Parameter.Color)
                {FLinearColor Actual;Material->GetVectorParameterValue(FMaterialParameterInfo(Active),Actual);TestTrue(TEXT("Active head/body colour is changed"),Actual.Equals(FLinearColor(.8f,.05f,.1f)));if(HasInactive){Material->GetVectorParameterValue(FMaterialParameterInfo(Inactive),Actual);TestTrue(TEXT("Inactive colour stays at preset"),Actual.Equals(InactiveColor));}}
                else
                {float Actual=0;Material->GetScalarParameterValue(FMaterialParameterInfo(Active),Actual);TestTrue(TEXT("Active head/body scalar is changed"),FMath::IsNearlyEqual(Actual,.42f));if(HasInactive){Material->GetScalarParameterValue(FMaterialParameterInfo(Inactive),Actual);TestTrue(TEXT("Inactive scalar stays at preset"),FMath::IsNearlyEqual(Actual,InactiveScalar));}}
            }
            Preview.ResetMaterialOverrides(true);
            TestTrue(TEXT("Reset returns active preset value"),Parameter.Color?Preview.MaterialColor(Parameter).Equals(Color):FMath::IsNearlyEqual(Preview.MaterialScalar(Parameter),Scalar));
        }
    }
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
        Evaluate({});const auto Neutral=Face->GetBoneSpaceTransforms();const auto NeutralWorld=Face->GetComponentSpaceTransforms();
        TArray<FTransform> Bind;FAnimationRuntime::FillUpComponentSpaceTransforms(Custom->GetRefSkeleton(),Custom->GetRefSkeleton().GetRefBonePose(),Bind);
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
                // Pivot fitting moves the unfitted joint origin while keeping
                // the actual eyeball center fixed. Measure that physical pivot.
                const FVector Center=Bind[Index].GetTranslation()+Driver.Eyelids.PivotOffset(FString(Eye)==TEXT("FACIAL_L_Eye")?0:1);
                const FVector LocalCenter=Bind[Index].InverseTransformPosition(Center);
                TestTrue(TEXT("Gaze keeps the fitted eyeball center stable"),Face->GetComponentSpaceTransforms()[Index].TransformPosition(LocalCenter).Equals(NeutralWorld[Index].TransformPosition(LocalCenter),.001));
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
