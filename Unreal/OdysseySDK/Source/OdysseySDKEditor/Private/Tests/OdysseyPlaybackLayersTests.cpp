// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyFaceRecorder.h"
#include "Engine/SkeletalMesh.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyPlaybackLayersTest,"Odyssey.DNA.RecordedAnimationLayerBlending",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyPlaybackLayersTest::RunTest(const FString&)
{
    const FName Eye(TEXT("CTRL_expressions_eyeLookLeftL")),Jaw(TEXT("CTRL_expressions_jawOpen")),Brow(TEXT("CTRL_expressions_browRaiseInL")),Head(TEXT("head"));
    const TSet<FName> Supported={Eye,Jaw,Brow};
    auto* Mesh=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
    if(!TestNotNull(TEXT("MetaHuman mesh"),Mesh))return false;
    const auto& Ref=Mesh->GetRefSkeleton().GetRefBonePose()[Mesh->GetRefSkeleton().FindBoneIndex(Head)];
    auto MakeTake=[&](float EyeValue,float JawValue,float Yaw)->UAnimSequence*
    {
        FOdysseyHeadMotionDelta Delta;Delta.Rotation=FRotator(0,Yaw,0).Quaternion();Delta.Translation=FVector(Yaw*.001,0,0);
        const TMap<FName,FTransform> Bones={{Head,FOdysseyHeadMotion::Apply(Ref,Ref,Delta,1)}};
        FOdysseyFaceRecorder Recorder;if(!Recorder.Start(Mesh->GetSkeleton(),Mesh->GetPathName()))return nullptr;
        for(int32 I=0;I<=20;++I)Recorder.Append(I*.1,Mesh->GetPathName(),{{Eye,EyeValue},{Jaw,JawValue}},Bones);
        Recorder.Stop();
        auto* Take=NewObject<UAnimSequence>();FString Error;
        if(!Recorder.Populate(Take,Error)){AddError(Error);return nullptr;}return Take;
    };
    auto* Recorded=MakeTake(.2f,.4f,20);auto* Loop=MakeTake(.8f,.9f,-10);
    if(!TestNotNull(TEXT("Recorded animation"),Recorded)||!TestNotNull(TEXT("Loop animation"),Loop))return false;
    FOdysseyFacePoseLibrary Playback(Supported),Layers(Supported);
    Playback.DefaultBlinks=false;Playback.ProtectSpeech=false;Playback.Loop=false;Layers.DefaultBlinks=false;
    FOdysseyFacePoseEntry Entry;Entry.Kind=TEXT("AnimSequence");Entry.Label=TEXT("Recorded");Entry.Path=Recorded->GetPathName();
    if(!TestTrue(TEXT("Recording loads"),Playback.Select(Entry,0)))return false;
    Entry.Label=TEXT("Loop");Entry.Path=Loop->GetPathName();
    if(!TestTrue(TEXT("Loop loads independently"),Layers.Select(Entry,0)))return false;
    Playback.Playing=false;Layers.Playing=false;Playback.Seek(.5,0,100);Layers.Seek(.5,0,100);
    Layers.Intensity=.5f;Layers.PoseIntensity=.5f;Layers.PoseCurves.FindOrAdd(Brow).AddKey(0,.6f);
    auto& Eyes=Layers.Regions[TEXT("Eyes")];Eyes.Duration=2;Eyes.Weight=.25f;Eyes.Curves.FindOrAdd(Eye).AddKey(0,.3f);
    for(float Weight:{0.f,.5f,1.f})
    {
        Layers.HeadWeight=Weight;TMap<FName,float> Values={{Jaw,1.f}};
        const auto HeadMotion=Layers.BlendPreview(Values,&Playback,99,100);
        TestTrue(TEXT("Recording, expression loop and regional loop all contribute"),FMath::IsNearlyEqual(Values.FindRef(Eye),.45f));
        TestTrue(TEXT("Speech protection preserves recorded mouth"),FMath::IsNearlyEqual(Values.FindRef(Jaw),.4f));
        TestTrue(TEXT("Held pose blends with recording and loop"),FMath::IsNearlyEqual(Values.FindRef(Brow),.3f));
        const auto Base=Playback.EvaluateHead(),Overlay=Layers.EvaluateHead();
        if(!TestTrue(TEXT("Both animations retain native head tracks"),Base.Contains(Head)&&Overlay.Contains(Head)&&HeadMotion.Contains(Head)))return false;
        TestTrue(TEXT("Head loop crossfades over recorded head at selected weight"),HeadMotion[Head].Rotation.Equals(FQuat::Slerp(Base[Head].Rotation,Overlay[Head].Rotation,Weight),1.e-5));
        TestTrue(TEXT("Head translation uses the same layer weight"),HeadMotion[Head].Translation.Equals(FMath::Lerp(Base[Head].Translation,Overlay[Head].Translation,Weight),1.e-5));
    }
    TMap<FName,float> Values;Layers.ProtectSpeech=false;Layers.BlendPreview(Values,&Playback,99,100);
    TestTrue(TEXT("Disabling speech protection allows mouth blend"),FMath::IsNearlyEqual(Values.FindRef(Jaw),.65f));
    Playback.Seek(0,0,100);Playback.Playing=true;Layers.Playing=true;Layers.FollowSpeech=true;
    Layers.BlendPreview(Values,&Playback,99,100.75);
    TestEqual(TEXT("Follow mode uses recorded playhead instead of desktop time"),Layers.PoseTime,.75);
    Playback.SetPlaying(false,99,100.75);Layers.BlendPreview(Values,&Playback,99,101.25);
    TestEqual(TEXT("Pause holds synchronized loop"),Layers.PoseTime,.75);
    Playback.Seek(1.5,99,101.25);Layers.BlendPreview(Values,&Playback,99,101.25);
    TestEqual(TEXT("Seeking recording seeks synchronized loop"),Layers.PoseTime,1.5);
    Layers.ClearLoops();Values.Empty();const auto Remaining=Layers.BlendPreview(Values,&Playback,99,101.25);
    TestTrue(TEXT("Clearing loops preserves recorded face"),FMath::IsNearlyEqual(Values.FindRef(Eye),.2f));
    TestTrue(TEXT("Clearing loops preserves recorded head"),Remaining.Contains(Head));
    TestTrue(TEXT("Clearing loops preserves held pose"),FMath::IsNearlyEqual(Values.FindRef(Brow),.3f));
    Values={{Eye,.1f}};const auto Desktop=Layers.BlendPreview(Values,nullptr,0,101.25);
    TestTrue(TEXT("Stopping playback restores desktop base"),FMath::IsNearlyEqual(Values.FindRef(Eye),.1f)&&Desktop.IsEmpty());
    return true;
}
