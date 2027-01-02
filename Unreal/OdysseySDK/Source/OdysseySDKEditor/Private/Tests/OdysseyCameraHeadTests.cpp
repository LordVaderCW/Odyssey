// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyCameraCapture.h"
#include "../OdysseyFaceRecorder.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyFaceAnimInstance.h"
#include "AnimationRuntime.h"
#include "Animation/AnimSequence.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "PreviewScene.h"
#include "ILiveLinkClient.h"
#include "ILiveLinkSource.h"
#include "Features/IModularFeatures.h"
#include "Roles/LiveLinkBasicRole.h"
#include "Misc/ScopeExit.h"
#include <limits>

namespace {
void HeadFrame(const FQuat& ComponentRotation,const FVector& ComponentOffset,FLiveLinkBaseStaticData& Static,FLiveLinkBaseFrameData& Frame)
{
    const FQuat ToMesh=FRotator(0,90,0).Quaternion();
    // Independent fixture: UE 5.6 MetaHumanHeadTransform.cpp's canonical head basis,
    // also used by the on-device solve. Do not derive this fixture from our decoder.
    const FQuat Basis=FQuat(.000000211,.707103276,.000000083,-.707110286).GetNormalized();
    const FRotator Bone=(Basis.Inverse()*ComponentRotation*Basis).Rotator();
    const FVector Translation=ToMesh.RotateVector(ComponentOffset);
    Static.PropertyNames={TEXT("MHFDSVersion"),TEXT("CTRL_expressions_jawOpen"),TEXT("HeadControlSwitch"),TEXT("HeadRoll"),TEXT("HeadPitch"),TEXT("HeadYaw"),TEXT("HeadTranslationX"),TEXT("HeadTranslationY"),TEXT("HeadTranslationZ")};
    Frame.PropertyValues={1,.3f,1,float(Bone.Roll),float(Bone.Pitch),float(Bone.Yaw),float(Translation.X),float(Translation.Y),float(Translation.Z)};
}
class FHeadSource : public ILiveLinkSource {
public:
    void ReceiveClient(ILiveLinkClient*,FGuid) override{}
    void InitializeSettings(ULiveLinkSourceSettings* Settings) override{Settings->Mode=ELiveLinkSourceMode::Latest;}
    bool IsSourceStillValid() const override{return true;}
    bool RequestSourceShutdown() override{return true;}
    FText GetSourceType() const override{return FText::FromString(TEXT("Odyssey head capture regression"));}
    FText GetSourceMachineName() const override{return FText::FromString(TEXT("Local"));}
    FText GetSourceStatus() const override{return FText::FromString(TEXT("Active"));}
};
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCameraHeadTest,"Odyssey.DNA.CameraHeadMotion",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCameraHeadTest::RunTest(const FString&)
{
    auto* Mesh=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));if(!TestNotNull(TEXT("MetaHuman face"),Mesh))return false;
    const auto& Ref=Mesh->GetRefSkeleton();const int32 Index=Ref.FindBoneIndex(TEXT("head"));if(!TestTrue(TEXT("Head bone"),Index!=INDEX_NONE))return false;
    FPreviewScene Scene(FPreviewScene::ConstructionValues().SetCreatePhysicsScene(false));
    auto* Face=NewObject<USkeletalMeshComponent>();Face->SetSkeletalMesh(Mesh);Face->SetDisablePostProcessBlueprint(true);Scene.AddComponent(Face,FTransform::Identity);
    ON_SCOPE_EXIT{Scene.RemoveComponent(Face);};
    Face->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());Face->SetUpdateAnimationInEditor(true);Face->SetForcedLOD(1);
    Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();
    auto* Instance=CastChecked<UOdysseyFaceAnimInstance>(Face->GetAnimInstance());Instance->HeadMotionWeight=1;
    const FTransform Neutral=Face->GetBoneTransform(Index);
    const FVector Offset(2,-3,1.25);
    for(const FRotator& Rotation:{FRotator(0,0,0),FRotator(0,32,0),FRotator(-24,0,0),FRotator(0,0,18),FRotator(17,-28,11)})
    {
        FLiveLinkBaseStaticData Static;FLiveLinkBaseFrameData Frame;const FQuat Expected=Rotation.Quaternion();HeadFrame(Expected,Offset,Static,Frame);
        FOdysseyCameraCapture Capture;Capture.Enabled=true;Capture.Ready=true;Capture.Head=FOdysseyCameraCapture::ExtractHead(Static,Frame);
        TestTrue(TEXT("Head angles and position are available"),Capture.Head.RotationValid&&Capture.Head.PositionValid);
        TestTrue(TEXT("Bone-relative stream converts to component rotation"),Capture.Head.Rotation.Equals(Expected,1.e-5));
        TestTrue(TEXT("Translation stays in centimetres with correct axes"),Capture.Head.Translation.Equals(Offset,1.e-5));
        TMap<FName,FOdysseyHeadMotionDelta> Existing;
        Existing.FindOrAdd(TEXT("neck_01")).Rotation=FRotator(4,7,-3).Quaternion();
        Existing.FindOrAdd(TEXT("head")).Rotation=FRotator(-5,12,2).Quaternion();
        Existing[TEXT("head")].Translation=FVector(.02,-.04,.03);
        Instance->HeadMotion=Existing;Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();const FTransform Before=Face->GetBoneTransform(Index);
        for(float Blend:{0.f,.5f,1.f})
        {
            auto Motion=Existing;Capture.Blend=Blend;Capture.ApplyHead(Motion,Ref);
            TestTrue(TEXT("Neck layer is retained"),Motion[TEXT("neck_01")].Rotation.Equals(Existing[TEXT("neck_01")].Rotation));
            Instance->HeadMotion=Motion;Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();const auto Pose=Face->GetBoneTransform(Index);
            const FQuat Wanted=FQuat::Slerp(Before.GetRotation(),Expected*Neutral.GetRotation(),Blend).GetNormalized();
            const FVector Position=FMath::Lerp(Before.GetTranslation(),Neutral.GetTranslation()+Offset,double(Blend));
            TestTrue(TEXT("Live head rotation blends without adding neck rotation twice"),Pose.GetRotation().Equals(Wanted,2.e-4));
            TestTrue(TEXT("Live head position blends over the current chain"),Pose.GetTranslation().Equals(Position,2.e-3));
        }
        Capture.Blend=1;Capture.Regions.Remove(TEXT("Head rotation"));auto PositionOnly=Existing;Capture.ApplyHead(PositionOnly,Ref);
        TestTrue(TEXT("Head rotation mask preserves existing rotation"),PositionOnly[TEXT("head")].Rotation.Equals(Existing[TEXT("head")].Rotation));
        Capture.Regions.Add(TEXT("Head rotation"));Capture.Regions.Remove(TEXT("Head position"));auto RotationOnly=Existing;Capture.ApplyHead(RotationOnly,Ref);
        TestTrue(TEXT("Position mask preserves existing translation"),RotationOnly[TEXT("head")].Translation.Equals(Existing[TEXT("head")].Translation));
        Capture.Ready=false;auto Stale=Existing;Capture.ApplyHead(Stale,Ref);TestTrue(TEXT("Stale head data never overrides animation"),Stale[TEXT("head")].Rotation.Equals(Existing[TEXT("head")].Rotation));
        Frame.PropertyValues[2]=0;auto Disabled=FOdysseyCameraCapture::ExtractHead(Static,Frame);TestFalse(TEXT("Source HeadControlSwitch disables rotation"),Disabled.RotationValid);TestFalse(TEXT("Source HeadControlSwitch disables position"),Disabled.PositionValid);
        Frame.PropertyValues[2]=1;Frame.PropertyValues[3]=std::numeric_limits<float>::quiet_NaN();auto Bad=FOdysseyCameraCapture::ExtractHead(Static,Frame);TestFalse(TEXT("Nonfinite rotation rejected"),Bad.RotationValid);TestTrue(TEXT("Independent valid position retained"),Bad.PositionValid);
        Frame.PropertyValues.Pop();Bad=FOdysseyCameraCapture::ExtractHead(Static,Frame);TestFalse(TEXT("Incomplete packet rejected"),Bad.PositionValid);
    }
    // Reverse direction without a settling frame. Both links must react on the
    // same evaluation, even when a conflicting neck animation was active.
    FOdysseyCameraCapture Live;
    Live.Enabled=Live.Ready=Live.DriveNeck=Live.Head.RotationValid=Live.Head.PositionValid=true;
    for(double Turn:{32.,-32.,0.})
    {
        Live.Head.Rotation=FRotator(0,Turn,0).Quaternion();
        Live.Head.Translation=FVector(Turn*.18,0,0);
        auto Take=Live.SelectedHead(Ref);
        if(!TestEqual(TEXT("Capture supplies the whole neck chain"),Take.Num(),3))return false;
        TMap<FName,FOdysseyHeadMotionDelta> Motion;
        Motion.FindOrAdd(TEXT("neck_01")).Rotation=FRotator(3,13,0).Quaternion();
        Motion.FindOrAdd(TEXT("head")).Translation=FVector(.1,.05,.03);
        Live.ApplyHead(Motion,Ref);
        Instance->HeadMotion=Motion;
        Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();
        const auto Pose=Face->GetBoneTransform(Index);
        TestTrue(TEXT("Same-frame skull rotation"),Pose.GetRotation().Equals(Live.Head.Rotation*Neutral.GetRotation(),2.e-4));
        for(const FName Bone:{FName(TEXT("neck_01")),FName(TEXT("neck_02")),FName(TEXT("head"))})
        {
            const auto& Local=Ref.GetRefBonePose()[Ref.FindBoneIndex(Bone)];
            TestTrue(TEXT("Link keeps reference length"),Take[Bone].GetTranslation().Equals(Local.GetTranslation(),1.e-5));
            TestTrue(TEXT("Preview and recorder agree"),FOdysseyHeadMotion::Apply(Local,Local,Motion[Bone],1).Equals(Take[Bone],1.e-5));
            TestTrue(TEXT("Neck turns and releases without delay"),Motion[Bone].Rotation.Equals(FQuat::Identity,1.e-4)==(Turn==0));
        }
        if(Turn==0)TestTrue(TEXT("Neck resets in the same tick"),Pose.Equals(Neutral,2.e-3));
        else TestTrue(TEXT("Head leans in the captured direction"),(Pose.GetLocation().X-Neutral.GetLocation().X)*Turn>0);
    }
    Instance->HeadMotion.Empty();Face->TickAnimation(1.f/60,false);Face->RefreshBoneTransforms();TestTrue(TEXT("Capture release restores neutral without drift"),Face->GetBoneTransform(Index).Equals(Neutral,2.e-3));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCameraHeadRecordingTest,"Odyssey.DNA.CameraHeadRecording",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCameraHeadRecordingTest::RunTest(const FString&)
{
    FModuleManager::Get().LoadModule(TEXT("LiveLink"));
    if(!TestTrue(TEXT("Live Link available"),IModularFeatures::Get().IsModularFeatureAvailable(ILiveLinkClient::ModularFeatureName)))return false;
    auto& Client=IModularFeatures::Get().GetModularFeature<ILiveLinkClient>(ILiveLinkClient::ModularFeatureName);
    const FGuid Guid=Client.AddSource(MakeShared<FHeadSource>());ON_SCOPE_EXIT{Client.RemoveSource(Guid);Client.ForceTick();};
    const FName Subject(*(TEXT("HeadRecording_")+Guid.ToString(EGuidFormats::Digits))),Jaw(TEXT("CTRL_expressions_jawOpen"));
    auto* Mesh=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));if(!TestNotNull(TEXT("Face skeleton"),Mesh))return false;
    const auto& Ref=Mesh->GetRefSkeleton();
    FLiveLinkBaseStaticData Static;FLiveLinkBaseFrameData Frame;HeadFrame(FQuat::Identity,FVector::ZeroVector,Static,Frame);
    FLiveLinkStaticDataStruct StaticPacket(FLiveLinkBaseStaticData::StaticStruct());StaticPacket.GetBaseData()->PropertyNames=Static.PropertyNames;
    Client.PushSubjectStaticData_AnyThread({Guid,Subject},ULiveLinkBasicRole::StaticClass(),MoveTemp(StaticPacket));Client.ForceTick();
    auto Send=[&](float Yaw,double Age){HeadFrame(FRotator(0,Yaw,0).Quaternion(),FVector(Yaw*.1,0,0),Static,Frame);FLiveLinkFrameDataStruct Packet(FLiveLinkBaseFrameData::StaticStruct());Packet.GetBaseData()->PropertyValues=Frame.PropertyValues;Packet.GetBaseData()->WorldTime=FLiveLinkWorldTime(FPlatformTime::Seconds()-Age,0);Client.PushSubjectFrameData_AnyThread({Guid,Subject},MoveTemp(Packet));Client.ForceTick();};
    FOdysseyCameraCapture Capture;Capture.Subject=Subject;Capture.Enabled=true;Capture.Blend=.25;
    for(bool HeadOnly:{false,true})
    {
        if(HeadOnly)Capture.Regions={TEXT("Head rotation"),TEXT("Head position")};
        FOdysseyFaceRecorder Recorder;TestTrue(TEXT("Recorder starts"),Recorder.Start(Mesh->GetSkeleton(),Mesh->GetPathName()));
        Send(0,0);Capture.Poll({Jaw});if(!TestTrue(TEXT("Live Link polls head rotation and position"),Capture.HasHeadRotation()&&Capture.HasHeadPosition()))return false;
        Recorder.Append(10,Mesh->GetPathName(),Capture.SelectedValues(),Capture.SelectedHead(Ref));
        Send(30,0);Capture.Poll({Jaw});const auto End=Capture.SelectedHead(Ref);Recorder.Append(10.1,Mesh->GetPathName(),Capture.SelectedValues(),End);Recorder.Stop();
        auto* Animation=NewObject<UAnimSequence>();FString Error;
        if(!TestTrue(TEXT("Native animation supports face+head and head-only takes"),Recorder.Populate(Animation,Error))){AddError(Error);return false;}
        TestTrue(TEXT("Native take retains the character-specific source pose"),Animation->GetRetargetSourceAsset().Get()==Mesh);
        const auto* Model=Animation->GetDataModel();TArray<FName> Bones;Model->GetBoneTrackNames(Bones);
        TestEqual(TEXT("Camera take contains only the selected head track"),Bones.Num(),1);TestTrue(TEXT("Head track saved"),Bones.Contains(TEXT("head")));
        TestEqual(TEXT("Facial mask controls native float curves"),Model->GetFloatCurves().Num(),HeadOnly?0:1);
        const auto Saved=Model->EvaluateBoneTrackTransform(TEXT("head"),Model->GetFrameRate().AsFrameTime(.1),EAnimInterpolationType::Linear);
        TestTrue(TEXT("Saved head pose retains full captured motion independently of preview blend"),Saved.Equals(End[TEXT("head")],1.e-4));
        FOdysseyFacePoseLibrary Library({Jaw});Library.DefaultBlinks=false;Library.ProtectSpeech=false;Library.Loop=false;
        FOdysseyFacePoseEntry Entry;Entry.Kind=TEXT("AnimSequence");Entry.Path=Animation->GetPathName();Entry.Label=TEXT("Captured head");
        TestTrue(TEXT("Camera take loads in loop/playback library"),Library.Select(Entry,0));Library.Seek(.1,0);
        const auto Motion=Library.EvaluateHead();TestTrue(TEXT("Playback retains recorded head movement"),Motion.Contains(TEXT("head")));
        if(Motion.Contains(TEXT("head"))){const auto& Base=Ref.GetRefBonePose()[Ref.FindBoneIndex(TEXT("head"))];const auto Replayed=FOdysseyHeadMotion::Apply(Base,Base,Motion[TEXT("head")],1);TestTrue(FString::Printf(TEXT("Playback reconstructs recorded transform: actual %s; expected %s; mesh reference %s; source reference %s"),*Replayed.ToHumanReadableString(),*End[TEXT("head")].ToHumanReadableString(),*Base.ToHumanReadableString(),*Library.HeadMotion.Reference[TEXT("head")].ToHumanReadableString()),Replayed.Equals(End[TEXT("head")],1.e-4));}
    }
    Client.ClearSubjectsFrames_AnyThread(FLiveLinkSubjectKey(Guid,Subject));Client.ForceTick();
    Send(30,1);Capture.Poll({Jaw});TestFalse(TEXT("Stale stream releases head"),Capture.HasHeadRotation());TestTrue(TEXT("Stale stream cannot append a held head pose"),Capture.SelectedHead(Ref).IsEmpty());
    return true;
}
