// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyDNAAssets.h"
#include "../OdysseyFaceSceneSettings.h"
#include "Serialization/ObjectWriter.h"
#include "Serialization/ObjectReader.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyIncomingTuningTest,"Odyssey.DNA.IncomingTuning",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyIncomingTuningTest::RunTest(const FString&)
{
    const FName Left(TEXT("CTRL_expressions_eyeLookLeftL")),Right(TEXT("CTRL_expressions_eyeLookLeftR")),Opposite(TEXT("CTRL_expressions_eyeLookRightL"));
    FOdysseyIncomingTuning T;
    TMap<FName,float> Values={{Left,.3f},{Right,.3f},{Opposite,0},{TEXT("ODYSSEY_head_HeadPosition_Right"),.4f},{TEXT("ODYSSEY_axis_opaque"),.27f}};
    const auto Original=Values;T.Apply(Values);
    for(const auto& Pair:Original)TestEqual(TEXT("Defaults preserve incoming controls"),Values[Pair.Key],Pair.Value);
    T.Regions[TEXT("Gaze")].Strength=1.5f;T.Regions[TEXT("Gaze")].Response=2;T.Blend=.5f;T.Regions[TEXT("Neck position")].Strength=.5f;T.Apply(Values);
    TestTrue(TEXT("Stateless response and blend"),FMath::IsNearlyEqual(Values[Left],.2175f));
    TestEqual(TEXT("Linked sides keep the same response"),Values[Left],Values[Right]);TestEqual(TEXT("Inactive bipolar direction stays neutral"),Values[Opposite],0.f);
    TestTrue(TEXT("Neck response applies to legacy head-position IDs"),FMath::IsNearlyEqual(Values[TEXT("ODYSSEY_head_HeadPosition_Right")],.3f));
    TestEqual(TEXT("Authoring metadata is never retuned"),Values[TEXT("ODYSSEY_axis_opaque")],.27f);
    const FString Before=T.ToJson();TestFalse(TEXT("Invalid patch rejected"),T.ApplyJson(TEXT("{\"Blend\":0.2,\"Gaze\":{\"Strength\":3,\"Response\":1}}")));TestEqual(TEXT("Invalid patch is atomic"),T.ToJson(),Before);
    TestFalse(TEXT("Numeric enable is rejected"),T.ApplyJson(TEXT("{\"Enabled\":1}")));
    FOdysseyIncomingTuning Copy;TestTrue(TEXT("Tuning round trip"),Copy.ApplyJson(Before));TestEqual(TEXT("Response retained"),Copy.Regions[TEXT("Gaze")].Response,2.f);
    Copy.Enabled=false;TestEqual(TEXT("Bypass is exact"),Copy.Value(.3f,TEXT("Gaze")),.3f);TestTrue(TEXT("Legacy profile without tuning loads"),Copy.ApplyJson(TEXT("")));TestEqual(TEXT("Legacy profiles use unity response"),Copy.Value(.3f,TEXT("Gaze")),.3f);

    FOdysseyFacePoseLibrary Source({Left,Right}),Target({Left,Right});FOdysseySpeechBlend Speech,Destination;FString Status;
    Source.Incoming=T;Source.PoseCurves.FindOrAdd(Left).AddKey(0,.6f);Source.PoseName=TEXT("Custom pose");Source.PoseIntensity=.4f;
    auto* Main=NewObject<UOdysseyDNAExpressionProfile>();Main->Capture(Source,Speech,false);
    TArray<uint8> Bytes;FObjectWriter Writer(Main,Bytes);auto* Disk=NewObject<UOdysseyDNAExpressionProfile>();FObjectReader Reader(Disk,Bytes);
    TestTrue(TEXT("Main profile includes incoming tuning and pose"),Disk->Apply(Target,Destination,0,Status));TestEqual(TEXT("Main tuning restored"),Target.Incoming.ToJson(),Before);TestEqual(TEXT("Pose name restored"),Target.PoseName,Source.PoseName);TestEqual(TEXT("Pose strength restored"),Target.PoseIntensity,.4f);
    auto* Override=NewObject<UOdysseyDNAIncomingProfile>();Source.Incoming.Regions[TEXT("Gaze")].Strength=.2f;Override->Capture(Source);
    TestTrue(TEXT("Scene tuning override applies independently"),Override->Apply(Target,Status));TestEqual(TEXT("Override preserves pose source"),Target.PoseName,Source.PoseName);TestEqual(TEXT("Main profile stays unchanged"),Disk->IncomingTuning,Before);
    TestTrue(TEXT("Reapplying main restores snapshot"),Disk->Apply(Target,Destination,0,Status));TestEqual(TEXT("Main restores original tuning"),Target.Incoming.ToJson(),Before);
    auto* Blend=NewObject<UOdysseyDNABlendProfile>();Blend->Capture(Source,Speech);TestTrue(TEXT("Blend override applies"),Blend->Apply(Target,Destination,Status));TestEqual(TEXT("Blend override leaves incoming response alone"),Target.Incoming.ToJson(),Before);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyIndependentLayersTest,"Odyssey.DNA.IndependentPosesAndLoops",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyIndependentLayersTest::RunTest(const FString&)
{
    const FName Eye(TEXT("CTRL_expressions_eyeLookLeftL")),Brow(TEXT("CTRL_expressions_browRaiseInL"));
    FOdysseyFacePoseLibrary P({Eye,Brow});P.DefaultBlinks=false;
    P.PoseName=TEXT("Held pose");P.PoseCurves.FindOrAdd(Eye).AddKey(0,.6f);P.PoseIntensity=.5f;
    P.Curves.FindOrAdd(Brow).AddKey(0,.4f);P.Curves[Brow].AddKey(2,.8f);P.ExpressionDuration=2;P.UpdateDuration();P.Playing=false;P.Seek(1,0);
    TMap<FName,float> Values;P.Blend(Values,0);TestTrue(TEXT("Static pose composed alongside loop"),FMath::IsNearlyEqual(Values[Eye],.3f));TestTrue(TEXT("Loop still evaluated"),FMath::IsNearlyEqual(Values[Brow],.6f));
    P.ClearPose();TestTrue(TEXT("Empty pose preserves loop and duration"),P.PoseCurves.IsEmpty()&&!P.Curves.IsEmpty()&&P.Duration==2);
    P.PoseCurves.FindOrAdd(Eye).AddKey(0,.6f);P.UpdateDuration();P.Regions[TEXT("Eyes")].Duration=3;P.ClearLoops();
    TestTrue(TEXT("Empty loop preserves pose"),P.Active&&!P.PoseCurves.IsEmpty()&&P.Curves.IsEmpty());TestEqual(TEXT("Regional loops cleared"),P.Regions[TEXT("Eyes")].Duration,0.);TestFalse(TEXT("Empty loops stop transport"),P.Playing);
    Values.Empty();P.Blend(Values,0);TestTrue(TEXT("Pose still evaluates after loop reset"),FMath::IsNearlyEqual(Values[Eye],.3f));
    P.Clear();TestFalse(TEXT("Clear all removes both layers"),P.Active);TestTrue(TEXT("Clear all removes static pose"),P.PoseCurves.IsEmpty());
    FOdysseyFaceSceneSettings Settings,Copy;Settings.CinematicBars=true;Settings.SafeGrids=true;
    TestTrue(TEXT("Camera guides persist"),Copy.ApplyJson(Settings.ToJson()));TestTrue(TEXT("Both guide toggles restored"),Copy.CinematicBars&&Copy.SafeGrids);
    TestFalse(TEXT("Invalid guide setting rejected"),Copy.ApplyJson(TEXT("{\"CinematicBars\":false,\"SafeGrids\":3}")));TestTrue(TEXT("Guide patch atomic"),Copy.CinematicBars);
    return true;
}
