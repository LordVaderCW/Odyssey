// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyFacialAnimationImport.h"
#include "Animation/AnimSequence.h"
#include "Animation/Skeleton.h"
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
    return true;
}
#endif
