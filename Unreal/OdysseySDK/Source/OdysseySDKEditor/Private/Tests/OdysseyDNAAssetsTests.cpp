// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyDNAAssets.h"
#include "../OdysseyCinematicCamera.h"
#include "../OdysseyFaceSceneSettings.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyFaceAppearance.h"
#include "Serialization/ObjectWriter.h"
#include "Serialization/ObjectReader.h"
#include "Misc/PackageName.h"
#include "UObject/Package.h"
#include "UObject/Linker.h"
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
        // The verification alias owns a separate loader for the same file. Release
        // that test-only read handle before exercising normal asset overwrite.
        if(DiskPackage)ResetLoaders(DiskPackage);
        Source.Intensity=.31f;auto* Another=OdysseyDNAAssets::SaveExpression(Name,Source,Speech,false,Status);TestTrue(TEXT("Same name updates the original asset"),Another==Saved);TestEqual(TEXT("Updated profile values"),Saved->Expression.Weight,.31f);
        auto* UpdatedPackage=LoadPackage(CreatePackage(*(TEXT("/Temp/OdysseyUpdated_")+FGuid::NewGuid().ToString(EGuidFormats::Digits))),*File,LOAD_None);
        auto* Updated=UpdatedPackage?FindObject<UOdysseyDNAExpressionProfile>(UpdatedPackage,*Saved->GetName()):nullptr;
        if(TestNotNull(TEXT("Updated asset reloads from disk"),Updated))TestEqual(TEXT("Overwrite persists the new weight"),Updated->Expression.Weight,.31f);
        if(UpdatedPackage)ResetLoaders(UpdatedPackage);
        const FString Identity=Saved->GetPathName();Saved->ProfileName=TEXT("Legacy display name");Source.Intensity=.42f;
        auto* Selected=OdysseyDNAAssets::SaveExpression(Saved->ProfileName,Source,Speech,false,Status,Identity);
        TestTrue(TEXT("Loaded profile keeps its exact asset identity"),Selected==Saved&&Selected->GetPathName()==Identity);
        TestEqual(TEXT("Loaded legacy display name updates selected asset"),Saved->Expression.Weight,.42f);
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

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDNASettingsProfileTest,"Odyssey.DNA.SettingsProfiles",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDNASettingsProfileTest::RunTest(const FString&)
{
    FOdysseyFacePoseLibrary Source({FName(TEXT("CTRL_expressions_jawOpen"))}),Target({FName(TEXT("CTRL_expressions_jawOpen"))});FOdysseySpeechBlend Speech,Destination;
    Source.Intensity=.47f;Source.Regions[TEXT("Eyebrows")].Weight=.63f;Source.OriginalInterpolation=false;Source.KeyInterpolation.Shape=TEXT("Bezier");Speech.Shape=TEXT("Ease In Out");Speech.Strength=.82f;Speech.WordMs=180;
    const FString Name=TEXT("AutomationSettings_")+FGuid::NewGuid().ToString(EGuidFormats::Digits);FString Status;
    auto* Blend=OdysseyDNAAssets::SaveBlend(Name,Source,Speech,Status);auto* Curves=OdysseyDNAAssets::SaveCurves(Name,Source,Speech,Status);
    if(!TestNotNull(TEXT("Saved blend profile"),Blend)||!TestNotNull(TEXT("Saved curve profile"),Curves))return false;
    const FString Shape=Destination.Shape;TestTrue(TEXT("Apply blends"),Blend->Apply(Target,Destination,Status));TestEqual(TEXT("Blend weight"),Target.Intensity,.47f);TestEqual(TEXT("Regional weight"),Target.Regions[TEXT("Eyebrows")].Weight,.63f);TestEqual(TEXT("Blend profile preserves curve shape"),Destination.Shape,Shape);
    Destination.Strength=.24f;TestTrue(TEXT("Apply curves"),Curves->Apply(Target,Destination,Status));TestEqual(TEXT("Curve shape restored"),Destination.Shape,Speech.Shape);TestEqual(TEXT("Curve profile preserves strength"),Destination.Strength,.24f);
    Blend->Intensity=2;const float Prior=Target.Intensity;TestFalse(TEXT("Invalid blend rejected atomically"),Blend->Apply(Target,Destination,Status));TestEqual(TEXT("Prior weight preserved"),Target.Intensity,Prior);
    for(UObject* Asset:{static_cast<UObject*>(Blend),static_cast<UObject*>(Curves)}){const FString File=FPackageName::LongPackageNameToFilename(Asset->GetOutermost()->GetName(),FPackageName::GetAssetPackageExtension());auto* Disk=LoadPackage(CreatePackage(*(TEXT("/Temp/Settings_")+FGuid::NewGuid().ToString(EGuidFormats::Digits))),*File,LOAD_None);TestNotNull(TEXT("Settings profile reloaded from disk"),Disk?FindObject<UObject>(Disk,*Asset->GetName()):nullptr);}
    return true;
}
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDNACinematicTest,"Odyssey.DNA.CinematicCameras",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDNACinematicTest::RunTest(const FString&)
{
    TSet<FString> Labels;
    const auto& Shots=OdysseyCinematicCamera::Presets();
    for(const auto& Preset:Shots)
    {
        TestTrue(TEXT("Each button is named and unique"),*Preset.Button&&!Labels.Contains(Preset.Button));
        Labels.Add(Preset.Button);
        TestTrue(TEXT("Shot command resolves to the correct button"),OdysseyCinematicCamera::Find(Preset.Name)==&Preset);
    }
    TestTrue(TEXT("Existing scene labels remain valid"),OdysseyCinematicCamera::Find(TEXT("Portrait close-up · 65 mm"))
        &&OdysseyCinematicCamera::Find(TEXT("Profile portrait · 85 mm"))&&OdysseyCinematicCamera::Find(TEXT("Dutch portrait · 50 mm")));
    for(const auto& Preset:Shots)for(double Aspect:{.5,1.0,1.777,2.39,3.0}){
        const FBox Bounds(FVector(-10,-8,-14),FVector(10,8,14));const auto Shot=OdysseyCinematicCamera::Solve(Preset,Bounds,Aspect);
        TestTrue(TEXT("Lens points at the orbit target"),Shot.Rotation.Vector().Equals((Shot.Target-Shot.Location).GetSafeNormal(),1.e-5));
        if(FString(Preset.Button).EndsWith(TEXT(" L")))
        {
            const FString Opposite=FString(Preset.Button).LeftChop(1)+TEXT("R");
            const auto* Other=Shots.FindByPredicate([&](const auto& Item){return Opposite==Item.Button;});
            if(TestNotNull(TEXT("Opposite angle available"),Other))
            {
                const auto Paired=OdysseyCinematicCamera::Solve(*Other,Bounds,Aspect);
                TestTrue(TEXT("Opposite angles preserve framing"),Paired.Location.Equals(FVector(-Shot.Location.X,Shot.Location.Y,Shot.Location.Z),1.e-4)
                    &&Shot.Target.Equals(Paired.Target)&&Shot.FOV==Paired.FOV&&Shot.Rotation.Roll==-Paired.Rotation.Roll);
            }
        }
        TestFalse(TEXT("Finite camera location"),Shot.Location.ContainsNaN());TestFalse(TEXT("Finite camera rotation"),Shot.Rotation.ContainsNaN());TestTrue(TEXT("Camera outside head"),FVector::Distance(Shot.Location,Shot.Target)>Bounds.GetExtent().Size());TestTrue(TEXT("Lens FOV within supported settings"),Shot.FOV>=15&&Shot.FOV<=90);
        FOdysseyFaceSceneSettings Settings;Settings.CameraPreset=Preset.Name;FOdysseyFaceSceneSettings Restored;TestTrue(TEXT("Cinematic preset persists"),Restored.ApplyJson(Settings.ToJson()));TestEqual(TEXT("Restored preset"),Restored.CameraPreset,Settings.CameraPreset);
    }return true;
}
