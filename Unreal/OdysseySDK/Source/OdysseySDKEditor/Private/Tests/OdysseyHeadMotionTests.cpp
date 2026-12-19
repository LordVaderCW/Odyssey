// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyHeadMotion.h"
#include "OdysseyFacePoseLibrary.h"
#include "OdysseyFaceAnimInstance.h"
#include "AnimationRuntime.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "PreviewScene.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyHeadMotionTest,"Odyssey.LipSync.HeadMotion",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyHeadMotionTest::RunTest(const FString&)
{
    const FTransform Ref(FRotator(10,20,30),FVector(0,0,8));
    TMap<FName,float> Controls;Controls.Add(TEXT("ODYSSEY_head_HeadDirection_Lookleft"),1);Controls.Add(TEXT("ODYSSEY_head_HeadPosition_Up"),.5f);
    const auto Authored=FOdysseyHeadMotion::FromControls(Controls,Ref.GetRotation());
    TestTrue(TEXT("Authored head rotation is 45 degrees"),FMath::IsNearlyEqual(FQuat::Identity.AngularDistance(Authored.Rotation),PI/4,1.e-5));
    TestTrue(TEXT("Authored head translation is reference-relative"),FMath::IsNearlyEqual(Authored.Translation.Size(),.1,1.e-5));
    Controls.Add(TEXT("ODYSSEY_head_HeadDirection_Lookright"),1);
    TestTrue(TEXT("Opposite head layers cancel"),FOdysseyHeadMotion::FromControls(Controls,Ref.GetRotation()).Rotation.Equals(FQuat::Identity,1.e-5));

    const FTransform Pose((Ref.GetRotation()*FQuat(FVector::UpVector,PI/3)).GetNormalized(),Ref.GetTranslation()+Ref.GetRotation().RotateVector(FVector(2,0,0)));
    const auto Delta=FOdysseyHeadMotion::Relative(Ref,Pose);
    TestTrue(TEXT("Zero weight preserves base exactly"),FOdysseyHeadMotion::Apply(Ref,Ref,Delta,0).Equals(Ref));
    TestTrue(TEXT("Full weight restores sampled source transform"),FOdysseyHeadMotion::Apply(Ref,Ref,Delta,1).Equals(Pose,1.e-5));
    const auto Half=FOdysseyHeadMotion::Apply(Ref,Ref,Delta,.5f);
    TestTrue(TEXT("Half weight uses angular half distance"),FMath::IsNearlyEqual(Ref.GetRotation().AngularDistance(Half.GetRotation()),PI/6,1.e-5));
    FTransform Taller=Ref;Taller.SetTranslation(Ref.GetTranslation()*2);
    TestTrue(TEXT("Translations adapt to target neck length"),FOdysseyHeadMotion::Apply(Taller,Taller,Delta,1).GetTranslation().Equals(Taller.GetTranslation()+2*(Pose.GetTranslation()-Ref.GetTranslation()),1.e-5));
    for(FName Bone:{FName(TEXT("root")),FName(TEXT("pelvis")),FName(TEXT("spine_05")),FName(TEXT("FACIAL_C_Jaw"))})TestFalse(TEXT("Non-head bone excluded"),FOdysseyHeadMotion::IsHeadBone(Bone));
    const FString Body=TEXT("/MetaHumanCharacter/Optional/Animation/TemplateAnimations/Expression_Loops/SadA/mhc_mh002_fmn_b_facialloop_sad_f_s001.mhc_mh002_fmn_b_facialloop_sad_f_s001");
    FOdysseyHeadMotion Motion;
    if(!TestTrue(TEXT("Installed SadA companion provides head motion"),Motion.Load(Body,TEXT("SadA"))))return false;
    double LargestAngle=0;
    for(int32 I=0;I<=20;++I)for(const auto& Pair:Motion.Evaluate(Motion.Duration*I/20.))
    {
        TestTrue(TEXT("Only head/neck tracks extracted"),FOdysseyHeadMotion::IsHeadBone(Pair.Key));
        TestFalse(TEXT("Finite sampled rotation"),Pair.Value.Rotation.ContainsNaN());
        LargestAngle=FMath::Max(LargestAngle,FQuat::Identity.AngularDistance(Pair.Value.Rotation));
    }
    TestTrue(TEXT("Installed clip contains non-neutral motion"),LargestAngle>.01);
    AddInfo(FString::Printf(TEXT("Installed SadA: %d head/neck tracks, %.3f seconds, maximum reference-relative angle %.3f degrees"),Motion.Reference.Num(),Motion.Duration,FMath::RadiansToDegrees(LargestAngle)));
    FOdysseyFacePoseLibrary Library(TSet<FName>{FName(TEXT("CTRL_expressions_browDownL")),FName(TEXT("CTRL_expressions_jawOpen"))});
    FOdysseyFacePoseEntry Face;Face.Path=Body.Replace(TEXT("_fmn_b_"),TEXT("_fmn_f_"));Face.Label=TEXT("SadA");Face.Kind=TEXT("AnimSequence");
    TestTrue(TEXT("Facial loop loads with matching companion"),Library.Select(Face,0));
    TestTrue(TEXT("Automatic head companion present"),Library.HeadMotion.Sequence.IsValid());
    const int32 FacialCurves=Library.Curves.Num();
    FOdysseyFacePoseEntry Head;Head.Path=Body;Head.Label=TEXT("SadA head");Head.Kind=TEXT("HeadMotion");
    TestTrue(TEXT("Separate head library selection"),Library.Select(Head,0));
    TestEqual(TEXT("Head selection retains facial layer"),Library.Curves.Num(),FacialCurves);
    TestFalse(TEXT("Independent head selection opts out of auto replacement"),Library.AutoHeadMotion);
    Library.Playing=false;Library.Seek(2,0);TestTrue(TEXT("Head scrub uses shared playhead"),!Library.EvaluateHead().IsEmpty());
    Library.HeadEnabled=false;TestTrue(TEXT("Head mute returns no bone overrides"),Library.EvaluateHead().IsEmpty());
    Library.ClearHead();TestEqual(TEXT("Clearing head retains facial curves"),Library.Curves.Num(),FacialCurves);
    Library.Refresh();
    int32 InstalledHeads=0;
    for(const auto& Group:Library.Standard)for(const auto& Entry:Group->Children)if(Entry->Kind==TEXT("HeadMotion"))
    {
        ++InstalledHeads;
        FOdysseyHeadMotion Installed;
        TestTrue(*FString::Printf(TEXT("Installed library source loads: %s"),*Entry->Label),Installed.Load(Entry->Path,Entry->Label));
        TestTrue(TEXT("Installed head loop has evaluable bone tracks"),!Installed.Evaluate(Installed.Duration*.5).IsEmpty());
    }
    TestTrue(TEXT("Installed head loop library populated"),InstalledHeads>0);
    AddInfo(FString::Printf(TEXT("Validated %d installed head-motion library entries"),InstalledHeads));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyHeadControlDirectionsTest,"Odyssey.LipSync.HeadControlDirections",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyHeadControlDirectionsTest::RunTest(const FString&)
{
    auto* Mesh=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
    if(!TestNotNull(TEXT("Installed MetaHuman face"),Mesh))return false;
    const auto& Skeleton=Mesh->GetRefSkeleton();
    const int32 HeadIndex=Skeleton.FindBoneIndex(TEXT("head"));
    if(!TestTrue(TEXT("Head bone exists"),HeadIndex!=INDEX_NONE))return false;
    const FQuat Reference=FOdysseyHeadMotion::HeadReferenceRotation(Skeleton);
    TestTrue(TEXT("Head reference includes all ancestors"),Reference.Equals(FAnimationRuntime::GetComponentSpaceTransformRefPose(Skeleton,HeadIndex).GetRotation(),1.e-5));
    AddInfo(FString::Printf(TEXT("Template head axes: X=%s; Y=%s; Z=%s"),*Reference.GetAxisX().ToString(),*Reference.GetAxisY().ToString(),*Reference.GetAxisZ().ToString()));

    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Mesh);Face->SetDisablePostProcessBlueprint(true);
    Scene.AddComponent(Face,FTransform::Identity);
    Face->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());Face->SetUpdateAnimationInEditor(true);Face->SetForcedLOD(1);
    Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();
    auto* Instance=CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());
    const FTransform Neutral=Face->GetBoneTransform(HeadIndex);
    const double Distance=Skeleton.GetRefBonePose()[HeadIndex].GetTranslation().Length()*.2;
    struct FDirection {const TCHAR* Name;FVector Axis;double Degrees;FVector Offset;};
    // Explicit anatomical directions in the template's component coordinates.
    const FDirection Directions[]={
        {TEXT("HeadDirection_Lookleft"),FVector(0,0,-1),45,FVector::ZeroVector},
        {TEXT("HeadDirection_Lookright"),FVector(0,0,1),45,FVector::ZeroVector},
        {TEXT("HeadDirection_Lookup"),FVector(1,0,0),30,FVector::ZeroVector},
        {TEXT("HeadDirection_Lookdown"),FVector(-1,0,0),30,FVector::ZeroVector},
        {TEXT("HeadAngle_Tiltleft"),FVector(0,1,0),25,FVector::ZeroVector},
        {TEXT("HeadAngle_Tiltright"),FVector(0,-1,0),25,FVector::ZeroVector},
        {TEXT("HeadPosition_Left"),FVector::UpVector,0,FVector(1,0,0)},
        {TEXT("HeadPosition_Right"),FVector::UpVector,0,FVector(-1,0,0)},
        {TEXT("HeadPosition_Up"),FVector::UpVector,0,FVector(0,0,1)},
        {TEXT("HeadPosition_Down"),FVector::UpVector,0,FVector(0,0,-1)},
        {TEXT("HeadPosition_Forward"),FVector::UpVector,0,FVector(0,1,0)},
        {TEXT("HeadPosition_Back"),FVector::UpVector,0,FVector(0,-1,0)}};
    for(const auto& Direction:Directions)for(float Strength:{.25f,1.f})
    {
        TMap<FName,float> Controls;Controls.Add(FName(*(FString(TEXT("ODYSSEY_head_"))+Direction.Name)),Strength);
        const FQuat Expected(Direction.Axis,FMath::DegreesToRadians(Direction.Degrees*Strength));
        // Changing the reference bone orientation must not change the labelled direction.
        for(const FQuat& Basis:{Reference,FRotator(23,-37,51).Quaternion(),FQuat::Identity})
        {
            const auto Delta=FOdysseyHeadMotion::FromControls(Controls,Basis);
            TestTrue(*FString::Printf(TEXT("%s rotation survives bone-axis changes"),Direction.Name),(Basis*Delta.Rotation*Basis.Inverse()).Equals(Expected,1.e-5));
            TestTrue(*FString::Printf(TEXT("%s translation survives bone-axis changes"),Direction.Name),Basis.RotateVector(Delta.Translation).Equals(Direction.Offset*.2*Strength,1.e-5));
        }
        Instance->HeadMotion.Empty();Instance->HeadMotion.Add(TEXT("head"),FOdysseyHeadMotion::FromControls(Controls,Reference));Instance->HeadMotionWeight=1;
        Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();
        const FTransform Pose=Face->GetBoneTransform(HeadIndex);
        const FQuat Actual=Pose.GetRotation()*Neutral.GetRotation().Inverse();
        TestTrue(*FString::Printf(TEXT("%s live facing direction at %.2f"),Direction.Name,Strength),Actual.RotateVector(FVector(0,1,0)).Equals(Expected.RotateVector(FVector(0,1,0)),1.e-4));
        TestTrue(*FString::Printf(TEXT("%s live head tilt at %.2f"),Direction.Name,Strength),Actual.RotateVector(FVector::UpVector).Equals(Expected.RotateVector(FVector::UpVector),1.e-4));
        TestTrue(*FString::Printf(TEXT("%s live position at %.2f"),Direction.Name,Strength),(Pose.GetTranslation()-Neutral.GetTranslation()).Equals(Direction.Offset*Distance*Strength,1.e-4));
    }
    TMap<FName,float> Opposites;
    for(const auto& Direction:Directions)Opposites.Add(FName(*(FString(TEXT("ODYSSEY_head_"))+Direction.Name)),1);
    const auto Cancelled=FOdysseyHeadMotion::FromControls(Opposites,Reference);
    TestTrue(TEXT("All opposing directions cancel rotation"),Cancelled.Rotation.Equals(FQuat::Identity,1.e-5));
    TestTrue(TEXT("All opposing directions cancel translation"),Cancelled.Translation.IsNearlyZero());
    Instance->HeadMotion.Empty();Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();
    TestTrue(TEXT("Releasing controls restores neutral without drift"),Face->GetBoneTransform(HeadIndex).Equals(Neutral,1.e-4));
    Scene.RemoveComponent(Face);
    return true;
}
#endif
