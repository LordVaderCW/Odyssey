// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyDNAProject.h"
#include "../OdysseyFaceAppearance.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyFaceSceneSettings.h"
#include "../OdysseyFaceInspection.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "Serialization/JsonSerializer.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDNAProjectTest,"Odyssey.DNA.Project.RoundTrip",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyDNAProjectTest::RunTest(const FString&)
{
    const FName Brow(TEXT("CTRL_expressions_browRaiseInL"));FOdysseyFacePoseLibrary Poses({Brow});FOdysseySpeechBlend Speech;
    Poses.ActiveName=TEXT("Authored expression");Poses.ExpressionDuration=2;Poses.Intensity=.63f;
    auto& Curve=Poses.Curves.Add(Brow);auto Key=Curve.AddKey(0,.2f);Curve.AddKey(2,.9f);
    Curve.GetKey(Key).InterpMode=RCIM_Cubic;Curve.GetKey(Key).LeaveTangent=.17f;Curve.GetKey(Key).TangentMode=RCTM_User;
    Curve.GetKey(Key).TangentWeightMode=RCTWM_WeightedLeave;Curve.GetKey(Key).LeaveTangentWeight=.3f;Poses.UpdateDuration();
    FOdysseyDNAProject Source;Source.Name=TEXT("Character project test");
    FOdysseyFaceAppearance Look(TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));Look.Dimensions.X=1.07;
    Source.Appearance=Look.ToJson();Source.Scene=FOdysseyFaceSceneSettings().ToJson();Source.Inspection=FOdysseyFaceInspectionSettings().ToJson();
    Source.Expression->Capture(Poses,Speech,false);Source.Recording->Capture(Poses,Speech,false);Source.PreviewAnimation=true;Source.RecordingTime=.75;
    Source.Expression->AnimationGraphParameters.Add(TEXT("Strength"),.42f);
    const FString File=FPaths::ProjectSavedDir()/TEXT("Automation/DNAProject/")+FGuid::NewGuid().ToString(EGuidFormats::Digits)+TEXT(".odna");FString Error;
    if(!TestTrue(TEXT("Save optional character project"),Source.Save(File,Error))){AddError(Error);return false;}
    TSharedPtr<FOdysseyDNAProject> Copy;
    if(!TestTrue(TEXT("Load character project from disk"),FOdysseyDNAProject::Load(File,Copy,Error))){AddError(Error);return false;}
    TestEqual(TEXT("Character appearance"),Copy->Appearance,Source.Appearance);
    TestEqual(TEXT("Expression weight"),Copy->Expression->Expression.Weight,.63f);
    TestEqual(TEXT("Authored tangent"),Copy->Recording->Expression.Curves[Brow].GetFirstKey().LeaveTangent,.17f);
    TestEqual(TEXT("Weighted tangent"),Copy->Recording->Expression.Curves[Brow].GetFirstKey().LeaveTangentWeight,.3f);
    TestEqual(TEXT("Graph parameter"),Copy->Expression->AnimationGraphParameters.FindChecked(TEXT("Strength")),.42f);
    TestEqual(TEXT("Playback cursor"),Copy->RecordingTime,.75);
    FOdysseyFacePoseLibrary Restored({Brow});FOdysseySpeechBlend RestoredSpeech;
    TestTrue(TEXT("Loaded curves apply to preview"),Copy->Recording->Apply(Restored,RestoredSpeech,0,Error));
    TestEqual(TEXT("Same interpolated animation"),Restored.Curves[Brow].Eval(.65f),Curve.Eval(.65f));
    FString Text;FFileHelper::LoadFileToString(Text,*File);TSharedPtr<FJsonObject> Root;FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Text),Root);
    Root->SetStringField(TEXT("CustomDeveloperMetadata"),TEXT("Optional extension data"));Text.Empty();FJsonSerializer::Serialize(Root.ToSharedRef(),TJsonWriterFactory<>::Create(&Text));FFileHelper::SaveStringToFile(Text,*File);
    TestTrue(TEXT("Additional metadata is accepted"),FOdysseyDNAProject::Load(File,Copy,Error));
    auto Prior=Copy;Root->SetNumberField(TEXT("Version"),999);Text.Empty();FJsonSerializer::Serialize(Root.ToSharedRef(),TJsonWriterFactory<>::Create(&Text));FFileHelper::SaveStringToFile(Text,*File);
    TestFalse(TEXT("Unsupported future format rejected"),FOdysseyDNAProject::Load(File,Copy,Error));TestTrue(TEXT("Failed load preserves current project"),Copy==Prior);
    Source.RecordingTime=-1;TestFalse(TEXT("Invalid state cannot overwrite file"),Source.Save(File,Error));
    return true;
}
