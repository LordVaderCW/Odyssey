// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyDNAAssets.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyFaceAppearance.h"
#include "Serialization/ObjectWriter.h"
#include "Serialization/ObjectReader.h"
#include "Misc/PackageName.h"
#include "UObject/Package.h"
#include "MetaHumanCharacter.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDNAExpressionTest,"Odyssey.DNA.ExpressionProfiles",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDNAExpressionTest::RunTest(const FString&)
{
    const FName Brow(TEXT("CTRL_expressions_browRaiseInL")),Jaw(TEXT("CTRL_expressions_jawOpen")),Other(TEXT("CTRL_expressions_eyeLookLeftL"));
    FOdysseyFacePoseLibrary Source({Brow,Jaw,Other});FOdysseySpeechBlend Speech;
    Source.ActiveName=TEXT("Profile fixture");Source.ExpressionDuration=2;auto& Curve=Source.Curves.Add(Brow);const auto First=Curve.AddKey(0,.2f);Curve.AddKey(2,.8f);Curve.GetKey(First).InterpMode=RCIM_Cubic;Curve.GetKey(First).LeaveTangent=.17f;
    Source.Curves.Add(Other).AddKey(0,.4f);Source.Intensity=.73f;Source.HeadWeight=.34f;Source.SpeechProtection=.61f;Source.FollowSpeech=true;
    Source.Regions[TEXT("Eyebrows")].Weight=.43f;Source.Regions[TEXT("Eyebrows")].Curves=Source.Curves;Source.Regions[TEXT("Eyebrows")].Duration=2;
    Source.OriginalInterpolation=false;Source.KeyInterpolation.Shape=TEXT("Bezier");Source.KeyInterpolation.BezierX1=.12f;Speech.WordMs=240;Speech.PhonemeMs=125;Speech.Strength=.8f;Speech.Shape=TEXT("Ease In Out");Source.UpdateDuration();
    auto* Profile=NewObject<UOdysseyDNAExpressionProfile>();Profile->ProfileName=TEXT("Expression test");Profile->Capture(Source,Speech,false);
    TArray<uint8> Bytes;FObjectWriter Writer(Profile,Bytes);auto* Copy=NewObject<UOdysseyDNAExpressionProfile>();FObjectReader Reader(Copy,Bytes);
    FOdysseyFacePoseLibrary Target({Brow,Jaw});FOdysseySpeechBlend TargetSpeech;FString Status;
    TestTrue(TEXT("Apply serialized profile to another character"),Copy->Apply(Target,TargetSpeech,.6,Status));
    TestEqual(TEXT("Expression weight"),Target.Intensity,.73f);TestEqual(TEXT("Regional weight"),Target.Regions[TEXT("Eyebrows")].Weight,.43f);TestEqual(TEXT("Head weight"),Target.HeadWeight,.34f);
    TestEqual(TEXT("Speech curves retained"),TargetSpeech.ToJson(),Speech.ToJson());TestEqual(TEXT("Keyframe interpolation retained"),Target.KeyInterpolation.ToJson(),Source.KeyInterpolation.ToJson());
    TestEqual(TEXT("Authored tangent retained"),Target.Curves[Brow].GetFirstKey().LeaveTangent,.17f);TestFalse(TEXT("Default blinking selection retained"),Target.DefaultBlinks);
    TMap<FName,float> Controls;Controls.Add(Jaw,.5f);Target.Blend(Controls,.6);TestFalse(TEXT("Unsupported controls omitted on target"),Controls.Contains(Other));TestEqual(TEXT("Incoming speech remains"),Controls[Jaw],.5f);
    Copy->SpeechProtection=2;const float Prior=Target.Intensity;Copy->Expression.Weight=.1f;TestFalse(TEXT("Invalid profile rejected"),Copy->Apply(Target,TargetSpeech,0,Status));TestEqual(TEXT("Invalid apply is atomic"),Target.Intensity,Prior);
    TestFalse(TEXT("Blank character/profile name rejected"),OdysseyDNAAssets::ValidName(TEXT("  "),Status));TestFalse(TEXT("Paths rejected in names"),OdysseyDNAAssets::ValidName(TEXT("../Bad"),Status));
    const FString Name=TEXT("AutomationExpression_")+FGuid::NewGuid().ToString(EGuidFormats::Digits);
    auto* Saved=OdysseyDNAAssets::SaveExpression(Name,Source,Speech,false,Status);
    if(TestNotNull(TEXT("Expression saved as engine asset"),Saved))
    {
        const FString File=FPackageName::LongPackageNameToFilename(Saved->GetOutermost()->GetName(),FPackageName::GetAssetPackageExtension());
        auto* DiskPackage=LoadPackage(CreatePackage(*(TEXT("/Temp/OdysseyDNA_")+FGuid::NewGuid().ToString(EGuidFormats::Digits))),*File,LOAD_None);auto* Disk=DiskPackage?FindObject<UOdysseyDNAExpressionProfile>(DiskPackage,*Saved->GetName()):nullptr;
        TestTrue(TEXT("Disk profile is a fresh object"),Disk&&Disk!=Saved);
        if(TestNotNull(TEXT("Expression reloads from disk"),Disk))TestTrue(TEXT("Disk profile applies"),Disk->Apply(Target,TargetSpeech,1,Status));
        auto* Another=OdysseyDNAAssets::SaveExpression(Name,Source,Speech,false,Status);TestTrue(TEXT("Duplicate names never overwrite"),Another&&Another->GetPathName()!=Saved->GetPathName());
    }
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDNACharacterTest,"Odyssey.DNA.CharacterAssets",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDNACharacterTest::RunTest(const FString&)
{
    FOdysseyFaceAppearance Source(TEXT("/MetaHumanCharacter/Optional/Presets/Bruce.Bruce"));
    if(!TestTrue(TEXT("Native character prepared"),Source.Load()))return false;
    Source.Details.Grooms[1].Asset=TEXT("/MetaHumanCharacter/Optional/Grooms/Bindings/Eyebrows/Eyebrows_M_Full_Binding.Eyebrows_M_Full_Binding");Source.Details.Grooms[1].OverrideColor=true;Source.Details.Grooms[1].Color=FLinearColor::Blue;Source.Dimensions.X=1.05;
    FString Status;auto* Saved=OdysseyDNAAssets::SaveCharacter(TEXT("AutomationCharacter_")+FGuid::NewGuid().ToString(EGuidFormats::Digits),Source,Status);
    if(!TestNotNull(TEXT("Named character saved"),Saved)){AddError(Status);return false;}
    TestTrue(TEXT("Native MetaHuman retained"),!Saved->MetaHuman.IsNull());TestTrue(TEXT("Groom dependencies registered"),Saved->Dependencies.Contains(TSoftObjectPtr<UObject>(FSoftObjectPath(Source.Details.Grooms[1].Asset))));
    const FString File=FPackageName::LongPackageNameToFilename(Saved->GetOutermost()->GetName(),FPackageName::GetAssetPackageExtension());
    auto* DiskPackage=LoadPackage(CreatePackage(*(TEXT("/Temp/OdysseyDNA_")+FGuid::NewGuid().ToString(EGuidFormats::Digits))),*File,LOAD_None);auto* Disk=DiskPackage?FindObject<UOdysseyDNACharacter>(DiskPackage,*Saved->GetName()):nullptr;
    TestTrue(TEXT("Disk character is a fresh object"),Disk&&Disk!=Saved);
    if(TestNotNull(TEXT("Character reloads from disk"),Disk))
    {
        FOdysseyFaceAppearance Target(TEXT(""));TestTrue(TEXT("Appearance reloads"),Target.ApplyJson(Disk->Appearance));TestTrue(TEXT("Native head path points to saved character"),Target.HeadPath==Saved->MetaHuman.ToSoftObjectPath().ToString());
        TestEqual(TEXT("Custom groom colour preserved"),Target.Details.Grooms[1].Color,FLinearColor::Blue);TestEqual(TEXT("Proportions preserved"),Target.Dimensions.X,1.05);
        TestTrue(TEXT("Saved character can be loaded for preview"),Target.Load());
    }
    return true;
}
