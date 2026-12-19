// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyFacialAnimationImport.h"
#include "Animation/AnimSequence.h"
#include "Animation/Skeleton.h"
#include "AnimationRuntime.h"
#include "Engine/SkeletalMesh.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Animation/AnimData/CurveIdentifier.h"
#include "UObject/StrongObjectPtr.h"
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFacialImportTest,"Odyssey.LipSync.StandardCurveImport",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyFacialImportTest::RunTest(const FString&)
{
    TStrongObjectPtr<UAnimSequence> Sequence(NewObject<UAnimSequence>());
    TStrongObjectPtr<USkeletalMesh> Mesh(LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face")));
    if(!TestNotNull(TEXT("Installed template face"),Mesh.Get())) return false;
    USkeleton* Skeleton=Mesh->GetSkeleton();
    FString Error; const FString Csv=TEXT("Name,0,0.03333333333333333,0.06666666666666667\nCTRL_expressions_jawOpen,0,0.8,0\nCTRL_expressions_eyeBlinkL,0,0.2,0\n");
    if(!TestTrue(TEXT("Import standard CurveTable CSV"),OdysseyFacialAnimationImport::Populate(Sequence.Get(),Skeleton,Csv,Error))) { AddError(Error); return false; }
    const auto* Model=Sequence->GetDataModel(); TestEqual(TEXT("Native float curve count"),Model->GetFloatCurves().Num(),2);
    const FAnimationCurveIdentifier Jaw(TEXT("CTRL_expressions_jawOpen"),ERawCurveTrackTypes::RCT_Float);
    const auto* Curve=Model->FindFloatCurve(Jaw);
    TestNotNull(TEXT("FDS jaw control retained"),Curve);
    if(Curve) TestTrue(TEXT("Curve sample parity"),FMath::IsNearlyEqual(Curve->FloatCurve.Eval(1.f/30),.8f,.00001f));
    for(const FString& Bad:{Csv.Replace(TEXT("0.8"),TEXT("nan")),Csv.Replace(TEXT("0.8"),TEXT("2")),Csv.Replace(TEXT("eyeBlinkL"),TEXT("jawOpen")),Csv.Replace(TEXT("0.03333333333333333"),TEXT("0"))})
        TestFalse(TEXT("Reject malformed CSV"),OdysseyFacialAnimationImport::Populate(Sequence.Get(),Skeleton,Bad,Error));
    TestFalse(TEXT("Empty skeleton rejected before compression"),OdysseyFacialAnimationImport::Populate(Sequence.Get(),NewObject<USkeleton>(),Csv,Error));
    TestEqual(TEXT("Rejected input leaves prior animation intact"),Sequence->GetDataModel()->GetFloatCurves().Num(),2);
    TStrongObjectPtr<UAnimSequence> HeadSequence(NewObject<UAnimSequence>());
    const FString HeadCsv=Csv+TEXT("ODYSSEY_head_HeadDirection_Lookleft,0,1,0\nODYSSEY_head_HeadPosition_Up,0,1,0\n");
    TestTrue(TEXT("Import authored head layer"),OdysseyFacialAnimationImport::Populate(HeadSequence.Get(),Skeleton,HeadCsv,Error));
    TestTrue(TEXT("Authored head produces a native bone track"),HeadSequence->GetDataModel()->IsValidBoneTrackName(TEXT("head")));
    TArray<FTransform> Head;HeadSequence->GetDataModel()->GetBoneTrackTransforms(TEXT("head"),Head);
    TestEqual(TEXT("Head bone sample count"),Head.Num(),3);
    if(Head.Num()==3)
    {
        const auto& Ref=Skeleton->GetReferenceSkeleton();const int32 Index=Ref.FindBoneIndex(TEXT("head"));
        const FTransform Parent=FAnimationRuntime::GetComponentSpaceTransformRefPose(Ref,Ref.GetParentIndex(Index));
        const FTransform Neutral=Head[0]*Parent,Key=Head[1]*Parent;
        const FVector Facing=(Key.GetRotation()*Neutral.GetRotation().Inverse()).RotateVector(FVector(0,1,0));
        TestTrue(TEXT("Imported look-left turns toward character left"),Facing.Equals(FVector(FMath::Sqrt(.5),FMath::Sqrt(.5),0),1.e-4));
        TestTrue(TEXT("Imported head-up translates vertically"),(Key.GetTranslation()-Neutral.GetTranslation()).Equals(FVector(0,0,Ref.GetRefBonePose()[Index].GetTranslation().Length()*.2),1.e-4));
        TestTrue(TEXT("Imported neutral key restores the reference pose"),Head[2].Equals(Head[0],1.e-4));
    }
    return true;
}
#endif
