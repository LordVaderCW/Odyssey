// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyCharacterAssembly.h"
#include "../OdysseyFaceAppearance.h"
#include "../OdysseyFaceDriver.h"
#include "../OdysseyFaceAnimInstance.h"
#include "Components/PoseableMeshComponent.h"
#include "Components/SkeletalMeshComponent.h"
#include "PreviewScene.h"
#include "Engine/SkeletalMesh.h"
#include "Engine/StaticMesh.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCharacterPartsSettingsTest,"Odyssey.LipSync.CharacterPartsSettings",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCharacterPartsSettingsTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Settings(TEXT("/MetaHumanCharacter/Optional/Presets/Bruce.Bruce"));
    TestTrue(TEXT("Legacy head-only preference remains valid"),Settings.ApplyJson(TEXT("{\"Width\":1.1}")));
    TestFalse(TEXT("Legacy settings do not enable a body"),Settings.Parts.ShowBody);
    Settings.Parts.ShowBody=true;Settings.Parts.Body=TEXT("/MetaHumanCharacter/Optional/Presets/Jorge.Jorge");
    Settings.Parts.BodySkin=TEXT("/MetaHumanCharacter/Optional/Presets/Ada.Ada");Settings.Parts.BodyDimensions=FVector(1.05,.95,1.1);
    for(const auto& Category:FOdysseyCharacterParts::Categories())
    {FOdysseyWearable Item;Item.Category=Category;Item.Asset=TEXT("/Engine/BasicShapes/Cube.Cube");Item.Offset=FVector(1,2,3);Item.Scale=.1f;Settings.Parts.Clothing.Add(Item);}
    FOdysseyFaceAppearance Copy(TEXT("/Test/Test.Test"));const auto Saved=Settings.ToJson();
    TestTrue(TEXT("Read body and ten clothing categories"),Copy.ApplyJson(Saved));TestEqual(TEXT("All settings round trip"),Copy.ToJson(),Saved);
    for(const TCHAR* Invalid:{TEXT("{\"BodyWidth\":0}"),TEXT("{\"BodyHeight\":1.26}"),TEXT("{\"BodyDepth\":\"wide\"}"),TEXT("{\"BodySkin\":\"invalid\"}"),TEXT("{\"ShowBody\":\"yes\"}"),TEXT("{\"Body\":\"C:/mesh.fbx\"}"),TEXT("{\"Clothing\":[{\"Category\":\"Unknown\",\"Asset\":\"/Test/Test.Test\"}]}"),TEXT("{\"Clothing\":[{\"Category\":\"Headwear\",\"Asset\":\"/Test/Test.Test\",\"Scale\":0}]}"),TEXT("{\"Clothing\":null}")})
    {TestFalse(FString(TEXT("Invalid parts rejected atomically: "))+Invalid,Copy.ApplyJson(Invalid));TestEqual(TEXT("Prior settings retained"),Copy.ToJson(),Saved);}
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCharacterAssemblyTest,"Odyssey.LipSync.CharacterAssembly",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCharacterAssemblyTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Appearance(TEXT("/MetaHumanCharacter/Optional/Presets/Bruce.Bruce"));
    Appearance.Parts.ShowBody=true;Appearance.Parts.Body=TEXT("/MetaHumanCharacter/Optional/Presets/Jorge.Jorge");
    double OriginalHeight=0;
    {
        FOdysseyFaceAppearance Original(Appearance.HeadPath);Original.Parts=Appearance.Parts;
        if(!TestTrue(TEXT("Prepare original proportions"),Original.Load()))return false;
        OriginalHeight=Original.Body->GetBounds().BoxExtent.Z*2;
    }
    Appearance.Parts.BodyDimensions=FVector(1.05,.95,1.1);
    if(!TestTrue(TEXT("Fit Bruce head to Jorge native body state"),Appearance.Load())){AddError(Appearance.Status);return false;}
    if(!TestNotNull(TEXT("Native body generated"),Appearance.Body.Get()))return false;
    TestTrue(TEXT("Native fitting changes body height"),Appearance.Body->GetBounds().BoxExtent.Z*2>OriginalHeight*1.05);
    const auto HeadMaterials=Appearance.Head->GetMaterials();const auto OriginalBodyMaterials=Appearance.Body->GetMaterials();
    TestTrue(TEXT("Independent body skin accepted"),Appearance.SetBodySkin(TEXT("/MetaHumanCharacter/Optional/Presets/Ada.Ada")));
    TestTrue(TEXT("Body material changed"),Appearance.Body->GetMaterials()!=OriginalBodyMaterials);
    TestTrue(TEXT("Body skin preserves head materials"),Appearance.Head->GetMaterials()==HeadMaterials);
    const auto SeparateBodyMaterials=Appearance.Body->GetMaterials();
    TestTrue(TEXT("Change head skin independently"),Appearance.SetSkin(TEXT("/MetaHumanCharacter/Optional/Presets/Lorenzo.Lorenzo")));
    TestTrue(TEXT("Head skin preserves independently selected body skin"),Appearance.Body->GetMaterials()==SeparateBodyMaterials);
    TestTrue(TEXT("Follow head skin restored"),Appearance.SetBodySkin(TEXT("")));
    TestTrue(TEXT("Follow head updates body materials"),Appearance.Body->GetMaterials()!=SeparateBodyMaterials);
    FPreviewScene Left(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false)),Right(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Appearance.Head.Get());Face->SetDisablePostProcessBlueprint(true);Left.AddComponent(Face,FTransform::Identity);
    Face->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
    FOdysseyFaceDriver Driver;if(!TestTrue(TEXT("Speech driver attached"),Driver.Initialize(Face,Left,Appearance.HasRig())))return false;
    FOdysseyCharacterAssembly Assembly(Left,Right,Face);
    Assembly.ClothingFitBody=[&Appearance]{return Appearance.ClothingFitBody();};
    if(!TestTrue(TEXT("Body accepted"),Assembly.SetBody(Appearance.Body.Get())))return false;
    auto* Instance=CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
    auto Evaluate=[&](float Turn,float Jaw)
    {
        FOdysseyHeadMotionDelta Motion;Motion.Rotation=FQuat(FVector::UpVector,Turn);Instance->HeadMotion={{TEXT("neck_01"),Motion}};Instance->HeadMotionWeight=1;
        Instance->Controls={{TEXT("CTRL_expressions_jawOpen"),Jaw}};Driver.Update(Instance->Controls);Face->TickAnimation(1.f/60.f,false);Face->RefreshBoneTransforms();Assembly.Synchronize(0,2);
    };
    Evaluate(0,0);const FTransform Neutral=Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(TEXT("head")));
    const auto JawNeutral=Face->GetBoneTransform(Face->GetBoneIndex(TEXT("FACIAL_C_Jaw")));
    Evaluate(.2f,.8f);
    TestFalse(TEXT("Neck animation reaches body head joint"),Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(TEXT("head"))).Equals(Neutral,.001f));
    TestFalse(TEXT("Dialogue still drives the mouth with body visible"),Face->GetBoneTransform(Face->GetBoneIndex(TEXT("FACIAL_C_Jaw"))).Equals(JawNeutral,.001f));
    for(const TCHAR* Bone:{TEXT("spine_01"),TEXT("neck_01"),TEXT("neck_02"),TEXT("head")})
        TestTrue(FString::Printf(TEXT("Head and body joint stays joined: %s"),Bone),Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(Bone)).Equals(Face->GetBoneTransform(Face->GetBoneIndex(Bone)),.001f));
    FOdysseyWearable Garment;Garment.Category=TEXT("Upper body");Garment.Asset=TEXT("/MetaHumanCharacter/Optional/Clothing/WI_DefaultGarment.WI_DefaultGarment");
    if(!TestTrue(TEXT("Native MetaHuman wardrobe garment fits and loads"),Assembly.SetClothing({Garment}))){AddError(Assembly.Status);return false;}
    FOdysseyWearable Accessory;Accessory.Category=TEXT("Headwear");Accessory.Asset=TEXT("/Engine/BasicShapes/Cube.Cube");Accessory.Scale=.02f;
    TestTrue(TEXT("Rigid accessory alongside native garment"),Assembly.SetClothing({Garment,Accessory}));Assembly.Synchronize(0,2);
    TestEqual(TEXT("Two equipped items"),Assembly.ClothingCount(),2);
    Accessory.Bone=TEXT("not_a_bone");TestFalse(TEXT("Invalid attachment rejected"),Assembly.SetClothing({Garment,Accessory}));TestEqual(TEXT("Outfit retained after invalid change"),Assembly.ClothingCount(),2);
    TestTrue(TEXT("Clear outfit"),Assembly.SetClothing({}));Evaluate(0,0);
    TestTrue(TEXT("Body returns to neutral without drift"),Assembly.Body()->GetBoneTransform(Assembly.Body()->GetBoneIndex(TEXT("head"))).Equals(Neutral,.001f));
    TestTrue(TEXT("Full body has frameable bounds"),Assembly.Bounds().GetSize().Z>100);
    return true;
}
