// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "../OdysseyCameraCapture.h"
#include "../OdysseyIncomingTuning.h"
#include "../OdysseyDNAAssets.h"
#include "../OdysseyFacePoseLibrary.h"
#include "../OdysseyFaceRecorder.h"
#include "Features/IModularFeatures.h"
#include "ILiveLinkClient.h"
#include "ILiveLinkSource.h"
#include "Roles/LiveLinkBasicRole.h"
#include "Engine/SkeletalMesh.h"
#include "Animation/AnimSequence.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Animation/AnimData/CurveIdentifier.h"
#include "Misc/ScopeExit.h"

namespace {
class FCameraTestSource : public ILiveLinkSource {
public:
    void ReceiveClient(ILiveLinkClient*,FGuid) override{}
    void InitializeSettings(ULiveLinkSourceSettings* Settings) override{Settings->Mode=ELiveLinkSourceMode::Latest;}
    bool IsSourceStillValid() const override{return true;}
    bool RequestSourceShutdown() override{return true;}
    FText GetSourceType() const override{return FText::FromString(TEXT("Odyssey automated capture test"));}
    FText GetSourceMachineName() const override{return FText::FromString(TEXT("Local test"));}
    FText GetSourceStatus() const override{return FText::FromString(TEXT("Active"));}
};
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCameraLiveLinkTest,"Odyssey.DNA.CameraLiveLinkRecording",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCameraLiveLinkTest::RunTest(const FString&)
{
    FModuleManager::Get().LoadModule(TEXT("LiveLink"));
    if(!TestTrue(TEXT("Live Link client available"),IModularFeatures::Get().IsModularFeatureAvailable(ILiveLinkClient::ModularFeatureName)))return false;
    auto& Client=IModularFeatures::Get().GetModularFeature<ILiveLinkClient>(ILiveLinkClient::ModularFeatureName);
    const auto Guid=Client.AddSource(MakeShared<FCameraTestSource>());bool Removed=false;ON_SCOPE_EXIT{if(!Removed){Client.RemoveSource(Guid);Client.ForceTick();}};
    const FName Name(*(TEXT("OdysseyCaptureTest_")+Guid.ToString(EGuidFormats::Digits))),Eye(TEXT("CTRL_expressions_eyeLookLeftL")),Mouth(TEXT("CTRL_expressions_mouthCornerPullL"));
    FLiveLinkStaticDataStruct Static(FLiveLinkBaseStaticData::StaticStruct());Static.GetBaseData()->PropertyNames={TEXT("MHFDSVersion"),Eye,Mouth};
    Client.PushSubjectStaticData_AnyThread({Guid,Name},ULiveLinkBasicRole::StaticClass(),MoveTemp(Static));Client.ForceTick();
    auto Send=[&](float Value,double Age){FLiveLinkFrameDataStruct Frame(FLiveLinkBaseFrameData::StaticStruct());Frame.GetBaseData()->PropertyValues={1,Value,.8f};Frame.GetBaseData()->WorldTime=FLiveLinkWorldTime(FPlatformTime::Seconds()-Age,0);Frame.GetBaseData()->MetaData.SceneTime=FQualifiedFrameTime(FFrameTime::FromDecimal(123.25*30),FFrameRate(30,1));Client.PushSubjectFrameData_AnyThread({Guid,Name},MoveTemp(Frame));Client.ForceTick();};
    Send(.2f,0);FOdysseyCameraCapture Capture;Capture.Enabled=true;Capture.Subject=Name;Capture.Regions.Remove(TEXT("Mouth"));Capture.Poll({Eye,Mouth});
    if(!TestTrue(TEXT("Actual Live Link subject polls fresh solved data"),Capture.Ready))return false;
    TestTrue(TEXT("Source timestamp survives Live Link polling"),FMath::IsNearlyEqual(Capture.SampleSeconds,123.25));
    TestTrue(TEXT("Camera subject is discoverable"),FOdysseyCameraCapture::Subjects().Contains(Name));
    auto* Mesh=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));if(!TestNotNull(TEXT("Face skeleton for camera take"),Mesh))return false;
    FOdysseyFaceRecorder Recorder;TestTrue(TEXT("Camera take starts"),Recorder.Start(Mesh->GetSkeleton(),Mesh->GetPathName()));Recorder.Append(10,Mesh->GetPathName(),Capture.SelectedValues(),{});
    Send(.6f,0);Capture.Poll({Eye,Mouth});Recorder.Append(10.1,Mesh->GetPathName(),Capture.SelectedValues(),{});Recorder.Stop();
    auto* Animation=NewObject<UAnimSequence>();FString Error;if(TestTrue(TEXT("Selected camera channels create a native animation"),Recorder.Populate(Animation,Error))&&Animation->GetDataModel()){TestEqual(TEXT("Excluded mouth is absent from recorded curves"),Animation->GetDataModel()->GetFloatCurves().Num(),1);const FAnimationCurveIdentifier Id(Eye,ERawCurveTrackTypes::RCT_Float);TestTrue(TEXT("Camera expression survives native recording"),FMath::IsNearlyEqual(Animation->GetDataModel()->GetFloatCurve(Id).FloatCurve.Eval(.1f),.6f));}
    Client.RemoveSource(Guid);Removed=true;Client.ForceTick();Capture.Poll({Eye,Mouth});TestFalse(TEXT("Disconnect clears the live contribution"),Capture.Ready);TestTrue(TEXT("Disconnect leaves no recordable held pose"),Capture.SelectedValues().IsEmpty());
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyCameraCaptureTest,"Odyssey.DNA.CameraCapture",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyCameraCaptureTest::RunTest(const FString&)
{
    const FName Eye(TEXT("CTRL_expressions_eyeLookLeftL")),OtherEye(TEXT("CTRL_expressions_eyeLookLeftR")),Mouth(TEXT("CTRL_expressions_mouthCornerPullL")),Nose(TEXT("CTRL_expressions_noseWrinkleL"));
    FLiveLinkBaseStaticData Static;Static.PropertyNames={TEXT("MHFDSVersion"),Eye,OtherEye,Mouth,Nose,TEXT("HeadYaw")};
    FLiveLinkBaseFrameData Frame;Frame.PropertyValues={1,.3f,.3f,.6f,.4f,15};
    TSet<FName> Supported={Eye,OtherEye,Mouth,Nose};TMap<FName,float> Out;
    TestTrue(TEXT("MetaHuman solved FDS frame accepted"),FOdysseyCameraCapture::Extract(Static,Frame,Supported,Out));TestEqual(TEXT("Only supported facial channels extracted"),Out.Num(),4);
    FOdysseyCameraCapture Capture;TestFalse(TEXT("Camera starts disabled"),Capture.Enabled);Capture.Enabled=true;Capture.Ready=true;Capture.Values=Out;Capture.Blend=.5f;Capture.Regions.Remove(TEXT("Mouth"));
    TMap<FName,float> Mix={{Eye,.1f},{OtherEye,.1f},{Mouth,.8f}};Capture.Apply(Mix);
    TestTrue(TEXT("Selected eye blends over incoming animation"),FMath::IsNearlyEqual(Mix[Eye],.2f,1.e-6f));TestEqual(TEXT("Linked eyes retain matching input"),Mix[Eye],Mix[OtherEye]);TestEqual(TEXT("Disabled mouth leaves speech intact"),Mix[Mouth],.8f);
    TestFalse(TEXT("Disabled region omitted from camera loop recording"),Capture.SelectedValues().Contains(Mouth));TestEqual(TEXT("Loop retains raw selected strength"),Capture.SelectedValues()[Eye],.3f);
    TestEqual(TEXT("Nose capture independently classified"),FOdysseyCameraCapture::Region(Nose),FString(TEXT("Nose")));TestEqual(TEXT("Cheek separate from eyelids"),FOdysseyCameraCapture::Region(TEXT("CTRL_expressions_eyeCheekRaiseL")),FString(TEXT("Cheeks")));
    Capture.Ready=false;TestTrue(TEXT("Stale capture cannot record held values"),Capture.SelectedValues().IsEmpty());const auto Before=Mix;Capture.Apply(Mix);TestEqual(TEXT("Lost capture releases incoming channels"),Mix[Eye],Before[Eye]);
    Frame.PropertyValues[0]=0;TestFalse(TEXT("ARKit-only or unsupported FDS version rejected"),FOdysseyCameraCapture::Extract(Static,Frame,Supported,Out));TestTrue(TEXT("Invalid frame clears prior output"),Out.IsEmpty());
    Frame.PropertyValues[0]=1;Frame.PropertyValues.Pop();TestFalse(TEXT("Mismatched static/frame data rejected"),FOdysseyCameraCapture::Extract(Static,Frame,Supported,Out));
    Capture.Enabled=false;Capture.Poll(Supported);TestFalse(TEXT("Disabled poll never starts a source"),Capture.Ready);
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyTuningCurveTest,"Odyssey.DNA.TuningCurves",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyTuningCurveTest::RunTest(const FString&)
{
    FOdysseyIncomingTuning T;auto& Region=T.Regions[TEXT("Gaze")];FOdysseySpeechBlend Speech;
    for(const TCHAR* Shape:{TEXT("Linear"),TEXT("SmoothStep"),TEXT("SmootherStep"),TEXT("Ease"),TEXT("Ease In"),TEXT("Ease Out"),TEXT("Ease In Out"),TEXT("Bezier"),TEXT("Step")}){
        Speech.Shape=Shape;Region.Curve=Speech;
        for(int32 I=0;I<=100;++I)TestEqual(TEXT("Tuning and speech share the curve evaluator"),T.Value(I/100.f,TEXT("Gaze")),Speech.Ease(I/100.f));
    }
    Region.Curve.Shape=TEXT("Bezier");Region.Curve.BezierX1=.65f;Region.Curve.BezierY1=.2f;Region.Curve.BezierX2=.7f;Region.Curve.BezierY2=.9f;
    FOdysseyIncomingTuning Copy;TestTrue(TEXT("Custom curve settings round trip"),Copy.ApplyJson(T.ToJson()));TestEqual(TEXT("Custom curve output survives load"),Copy.Value(.4f,TEXT("Gaze")),T.Value(.4f,TEXT("Gaze")));
    TestTrue(TEXT("Legacy exponent profile loads"),Copy.ApplyJson(TEXT("{\"Gaze\":{\"Strength\":1.5,\"Response\":2}}")));TestTrue(TEXT("Legacy response is unchanged, previous curve cleared"),FMath::IsNearlyEqual(Copy.Value(.3f,TEXT("Gaze")),.135f));
    const FString Before=Copy.ToJson();TestFalse(TEXT("Unknown curve shape rejected"),Copy.ApplyJson(TEXT("{\"Gaze\":{\"Strength\":1,\"Response\":1,\"Curve\":\"{\\\"Shape\\\":\\\"Invalid\\\"}\"}}")));TestEqual(TEXT("Bad curve patch is atomic"),Copy.ToJson(),Before);
    FOdysseyFacePoseLibrary Source(TSet<FName>{}),Target(TSet<FName>{});Source.Incoming=T;FOdysseySpeechBlend Other;FString Status;auto* Profile=NewObject<UOdysseyDNAExpressionProfile>();Profile->Capture(Source,Speech,false);
    TestTrue(TEXT("Main expression profile restores tuning curves"),Profile->Apply(Target,Other,0,Status));TestEqual(TEXT("Full profile retains custom handles"),Target.Incoming.ToJson(),T.ToJson());
    return true;
}
