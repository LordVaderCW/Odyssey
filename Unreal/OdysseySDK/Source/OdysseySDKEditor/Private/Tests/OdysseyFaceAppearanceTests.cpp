// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "MetaHumanCharacter.h"
#include "GroomAsset.h"
#include "../OdysseyFaceAppearance.h"
#include "Components/SkeletalMeshComponent.h"
#include "PreviewScene.h"
#include "Engine/SkeletalMesh.h"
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
