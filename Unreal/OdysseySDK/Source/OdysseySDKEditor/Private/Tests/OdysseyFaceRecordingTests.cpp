#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyFaceRecorder.h"
#include "OdysseyFacePoseLibrary.h"
#include "OdysseyFaceFeedback.h"
#include "Engine/SkeletalMesh.h"
#include "Animation/Skeleton.h"
#include "Animation/AnimSequence.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Animation/AnimData/CurveIdentifier.h"
#include "Misc/PackageName.h"
#include "HAL/FileManager.h"
#include "UObject/Package.h"
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyFaceRecordingTest,"Odyssey.LipSync.FaceRecording",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyFaceRecordingTest::RunTest(const FString&)
{
    auto* Mesh=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));if(!TestNotNull(TEXT("Installed MetaHuman mesh"),Mesh))return false;
    FOdysseyFaceRecorder Recorder;TestTrue(TEXT("Begin recording"),Recorder.Start(Mesh->GetSkeleton(),Mesh->GetPathName()));
    TMap<FName,float> Values;Values.Add(TEXT("CTRL_expressions_jawOpen"),.1f);TMap<FName,FTransform> Head;Head.Add(TEXT("head"),FTransform::Identity);
    Recorder.Append(10,Mesh->GetPathName(),Values,Head);Values[TEXT("CTRL_expressions_jawOpen")]=.6f;Recorder.Append(10.1,Mesh->GetPathName(),Values,Head);Values[TEXT("CTRL_expressions_jawOpen")]=.2f;Recorder.Append(10.2,Mesh->GetPathName(),Values,Head);Recorder.Stop();
    TStrongObjectPtr<UAnimSequence> Sequence(NewObject<UAnimSequence>());FString Error;TestTrue(TEXT("Create real native sequence"),Recorder.Populate(Sequence.Get(),Error));
    TestEqual(TEXT("Skeleton retained"),Sequence->GetSkeleton(),Mesh->GetSkeleton());TestEqual(TEXT("60 FPS resampling"),Sequence->GetDataModel()->GetFrameRate(),FFrameRate(60,1));
    const FAnimationCurveIdentifier Id(TEXT("CTRL_expressions_jawOpen"),ERawCurveTrackTypes::RCT_Float);const auto& Curve=Sequence->GetDataModel()->GetFloatCurve(Id);
    TestTrue(TEXT("Evaluated expression survives capture"),FMath::IsNearlyEqual(Curve.FloatCurve.Eval(.1f),.6f,.001f));
    TestEqual(TEXT("Head motion is an actual bone animation track"),Sequence->GetDataModel()->GetNumBoneTracks(),1);
    const FString Name=TEXT("RecordingTest_")+FGuid::NewGuid().ToString(EGuidFormats::Digits);auto* Asset=Recorder.Save(Name);if(TestNotNull(TEXT("Native animation asset saved"),Asset))
    {
        FOdysseyFacePoseLibrary Loops({FName(TEXT("CTRL_expressions_jawOpen"))});FOdysseyFacePoseEntry Entry;Entry.Kind=TEXT("AnimSequence");Entry.Path=Asset->GetPathName();Entry.Label=Name;
        TestTrue(TEXT("Saved animation can be selected as a loop"),Loops.Select(Entry,0));
        TestTrue(TEXT("Custom loop automatically retains its own recorded head tracks"),Loops.HeadMotion.Sequence.Get()==Asset);
        const FString File=FPackageName::LongPackageNameToFilename(Asset->GetOutermost()->GetName(),FPackageName::GetAssetPackageExtension());TestTrue(TEXT("uasset exists for Sequencer / animation editors"),IFileManager::Get().FileExists(*File));IFileManager::Get().Delete(*File);Asset->ClearFlags(RF_Public|RF_Standalone);}
    const FString Json=FOdysseyFaceFeedback::Write(TEXT("session"),TEXT("stream"),5,10.2,1.5,Mesh->GetPathName(),TEXT("Content pack pose"),Values);TSharedPtr<FJsonObject> Root;TestTrue(TEXT("Feedback JSON"),FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root));
    if(Root.IsValid()){TestEqual(TEXT("Feedback direction is distinct"),Root->GetStringField(TEXT("Format")),FString(TEXT("odyssey.face-feedback")));TestEqual(TEXT("Returned pose value"),Root->GetObjectField(TEXT("Curves"))->GetNumberField(TEXT("CTRL_expressions_jawOpen")),double(.2f));}
    Recorder.Start(Mesh->GetSkeleton(),Mesh->GetPathName());Recorder.Append(20,Mesh->GetPathName(),Values,Head);Recorder.Append(21,Mesh->GetPathName(),Values,Head);TestFalse(TEXT("Long stall stops capture"),Recorder.Recording);TestEqual(TEXT("Partial take retained"),Recorder.Samples(),1);
    Recorder.Start(Mesh->GetSkeleton(),Mesh->GetPathName());Recorder.Append(30,Mesh->GetPathName(),Values,Head);Values.Empty();Recorder.Append(30.1,Mesh->GetPathName(),Values,Head);Recorder.Stop();
    TStrongObjectPtr<UAnimSequence> Neutral(NewObject<UAnimSequence>());if(TestTrue(TEXT("Capture pose release"),Recorder.Populate(Neutral.Get(),Error)))TestTrue(TEXT("Released control returns to neutral"),FMath::IsNearlyZero(Neutral->GetDataModel()->GetFloatCurve(Id).FloatCurve.Eval(.1f)));
    return true;
}
#endif
