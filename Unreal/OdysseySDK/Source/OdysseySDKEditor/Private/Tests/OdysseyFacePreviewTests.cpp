// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyFaceAnimInstance.h"
#include "OdysseyFaceFrame.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "PreviewScene.h"
#include "DNAAsset.h"
#include "DNAReader.h"
#include "DNAUtils.h"
#include "Misc/Paths.h"
#include "UObject/StrongObjectPtr.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceFrameTest, "Odyssey.LipSync.FrameProtocol", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceFrameTest::RunTest(const FString&)
{
    const FString Json=TEXT("{\"Format\":\"odyssey.face-frame\",\"Version\":1,\"Session\":\"123456781234123412341234567890ab\",\"Sequence\":1,\"Seconds\":2.25,\"Active\":true,\"Curves\":{\"CTRL_expressions_jawOpen\":0.7}}");
    FOdysseyFaceFrame Frame;
    TestTrue(TEXT("Typed frame"),FOdysseyFaceFrame::Parse(Json,Frame));
    TestEqual(TEXT("Double seconds"),Frame.Seconds,2.25);
    TestEqual(TEXT("Named jaw value"),Frame.Curves.FindRef(TEXT("CTRL_expressions_jawOpen")),.7f);
    TestFalse(TEXT("Missing envelope"),FOdysseyFaceFrame::Parse(TEXT("{}"),Frame));
    TestFalse(TEXT("Unsupported version"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("\"Version\":1"),TEXT("\"Version\":2")),Frame));
    TestFalse(TEXT("Out-of-range control"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT(":0.7"),TEXT(":1.7")),Frame));
    TestFalse(TEXT("Negative time"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT(":2.25"),TEXT(":-2.25")),Frame));
    TestFalse(TEXT("Invalid session"),FOdysseyFaceFrame::Parse(Json.Replace(TEXT("123456781234123412341234567890ab"),TEXT("bad")),Frame));
    TestFalse(TEXT("Unbounded input"),FOdysseyFaceFrame::Parse(FString::ChrN(65537,TCHAR('x')),Frame));
    TestEqual(TEXT("Invalid frames preserve previous snapshot"),Frame.Seconds,2.25);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceRigTest, "Odyssey.LipSync.MetaHumanDeformation", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceRigTest::RunTest(const FString&)
{
    auto* Source = LoadObject<USkeletalMesh>(nullptr, TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
    if (!TestNotNull(TEXT("Installed MetaHuman head"), Source)) return false;
    TStrongObjectPtr<USkeletalMesh> Mesh(DuplicateObject<USkeletalMesh>(Source, GetTransientPackage()));
    auto* DNA = Cast<UDNAAsset>(Mesh->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
    if (!DNA)
    {
        DNA = GetDNAAssetFromFile(FPaths::EnginePluginsDir()/TEXT("MetaHuman/MetaHumanCharacter/Content/Face/IdentityTemplate/SKM_Face.dna"), Mesh.Get());
        if (DNA) Mesh->AddAssetUserData(DNA);
    }
    if (!TestNotNull(TEXT("Character DNA"), DNA)) return false;
    auto Reader = DNA->GetBehaviorReader();
    if (!TestTrue(TEXT("DNA behavior reader"), Reader.IsValid())) return false;
    AddInfo(FString::Printf(TEXT("DNA: %u joints, %u raw controls, %u joint groups"), Reader->GetJointCount(), Reader->GetRawControlCount(), Reader->GetJointGroupCount()));
    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face = NewObject<USkeletalMeshComponent>();
    Face->SetSkeletalMesh(Mesh.Get()); Face->SetDisablePostProcessBlueprint(true);
    Scene.AddComponent(Face, FTransform::Identity);
    Face->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());
    Face->SetUpdateAnimationInEditor(true); Face->SetForcedLOD(1);
    Face->TickAnimation(1.f/30.f, false); Face->RefreshBoneTransforms();
    const int32 Jaw = Face->GetBoneIndex(TEXT("FACIAL_C_Jaw"));
    if (!TestTrue(TEXT("Jaw bone exists"), Jaw != INDEX_NONE)) return false;
    const FTransform Neutral = Face->GetBoneTransform(Jaw);
    auto* Instance = CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
    Instance->Controls.Add(TEXT("CTRL_expressions_jawOpen"), 0.8f);
    Face->TickAnimation(1.f/30.f, false); Face->RefreshBoneTransforms();
    const FTransform Open = Face->GetBoneTransform(Jaw);
    AddInfo(FString::Printf(TEXT("Jaw neutral: %s; open: %s"), *Neutral.ToString(), *Open.ToString()));
    TestFalse(TEXT("RigLogic deforms jaw from raw voice control"), Neutral.Equals(Open, 1.e-4));
    Instance->Controls.Empty();Face->TickAnimation(1.f/30.f,false);Face->RefreshBoneTransforms();
    TestTrue(TEXT("Clearing controls restores neutral"),Neutral.Equals(Face->GetBoneTransform(Jaw),1.e-4));
    Scene.RemoveComponent(Face);
    return true;
}
#endif
