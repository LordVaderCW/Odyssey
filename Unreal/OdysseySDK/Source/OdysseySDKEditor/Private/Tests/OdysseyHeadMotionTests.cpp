// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyHeadMotion.h"
#include "OdysseyFacePoseLibrary.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyHeadMotionTest,"Odyssey.LipSync.HeadMotion",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyHeadMotionTest::RunTest(const FString&)
{
    const FTransform Ref(FRotator(10,20,30),FVector(0,0,8));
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
#endif
