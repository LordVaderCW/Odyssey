// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
#include "../OdysseyWebcamSource.h"
#include "../OdysseyLiveTimeline.h"
#include "../OdysseyVideoInput.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyWebcamPolicyTest,"Odyssey.DNA.WebcamSelection",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyWebcamPolicyTest::RunTest(const FString&)
{
    FOdysseyWebcamFormat HD;HD.Track=1;HD.Format=8;HD.Size={1920,1080};HD.FPS=30;HD.Type=TEXT("NV12");
    TestTrue(TEXT("BRIO video track 1 is accepted"),HD.Supported());
    auto UHD=HD;UHD.Size={3840,2160};TestFalse(TEXT("4K is filtered"),UHD.Supported());
    UHD.Size={2560,1440};TestFalse(TEXT("1440p is filtered"),UHD.Supported());
    UHD.Size={2048,1080};TestFalse(TEXT("2K is filtered"),UHD.Supported());
    auto Fast=HD;Fast.FPS=60;TestTrue(TEXT("Native 60 preferred at 1080p"),Fast.Supported()&&Fast.Preference()<HD.Preference());
    Fast.FPS=59.94f;TestTrue(TEXT("Fractional 60 preferred too"),Fast.Preference()<HD.Preference());
    auto Small=HD;Small.Size={1280,720};TestTrue(TEXT("720p remains selectable"),Small.Supported());
    TestTrue(TEXT("1080p preferred over 720p at equal frame rate"),HD.Preference()<Small.Preference());
    auto Invalid=HD;Invalid.Type=TEXT("MJPG");TestFalse(TEXT("Unsupported pixel formats are filtered like Epic's video picker"),Invalid.Supported());
    Invalid=HD;Invalid.Track=-1;TestFalse(TEXT("Invalid track rejected"),Invalid.Supported());
    Invalid=HD;Invalid.FPS=15;TestFalse(TEXT("Insufficient frame rate rejected"),Invalid.Supported());
    FOdysseyWebcamSource Webcam;TestFalse(TEXT("No automatic device open"),Webcam.Probing);TestFalse(TEXT("No automatic source start"),Webcam.Running());
    TestFalse(TEXT("Cannot start with incomplete selection"),Webcam.Start());TestFalse(TEXT("Cannot calibrate a stopped webcam"),Webcam.CalibrateHead());
    TestEqual(TEXT("Default preserves camera exposure"),Webcam.Exposure,0);
    Webcam.Formats.Add(MakeShared<FOdysseyWebcamFormat>(Fast));Webcam.BuildProfiles();
    TestEqual(TEXT("Only supported 1080p60 profiles"),Webcam.Profiles.Num(),2);
    if(Webcam.Profiles.Num()==2)
    {
        Webcam.SelectProfile(Webcam.Profiles[0]);
        TestTrue(TEXT("Detail picks 59.94 at -6"),Webcam.Format==Webcam.Formats[0]&&Webcam.Exposure==-6);
        Webcam.SelectProfile(Webcam.Profiles[1]);
        TestEqual(TEXT("Studio selects -7"),Webcam.Exposure,-7);
        Webcam.Exposure=0;
        TestEqual(TEXT("Manual change updates profile"),Webcam.ProfileLabel(),FString(TEXT("Custom")));
    }
    Webcam.Stop();Webcam.Stop();TestFalse(TEXT("Stopping twice is safe"),Webcam.SourceId().IsValid());
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyLiveMotionTest,"Odyssey.DNA.VideoPerformance.LiveMotion",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyLiveMotionTest::RunTest(const FString&)
{
    FOdysseyLiveTimeline Live;
    FOdysseyCameraCapture Pose;
    Pose.Subject=TEXT("Webcam");Pose.Ready=true;
    const FName Jaw(TEXT("jawOpen"));
    for(int32 Tick=0;Tick<=60;++Tick)
    {
        const int32 Frame=Tick/2;
        Pose.SourceWorldSeconds=100.+Frame/30.;
        Pose.Values.Add(Jaw,Frame/30.f);
        Pose.Head.RotationValid=Pose.Head.PositionValid=true;
        Pose.Head.Translation=FVector(Frame,0,0);
        Pose.Head.Rotation=FRotator(0,Frame,0).Quaternion();
        Live.Update(Pose,100.+Tick/60.);
        const double Expected=FMath::Max(0,Tick-4)*.5;
        TestTrue(TEXT("30 Hz face at 60 Hz"),FMath::Abs(Pose.Values.FindRef(Jaw)-Expected/30.)<.0001);
        TestTrue(TEXT("Head position"),FMath::Abs(Pose.Head.Translation.X-Expected)<.0001);
        TestTrue(TEXT("Head rotation"),FMath::Abs(Pose.Head.Rotation.Rotator().Yaw-Expected)<.0001);
    }
    Pose.Subject=TEXT("Desktop");Pose.Values.Add(Jaw,.2f);
    Live.Update(Pose,101.01);
    TestEqual(TEXT("Source changes never blend"),Pose.Values.FindRef(Jaw),.2f);
    Pose.Ready=false;Live.Update(Pose,101.02);
    TestTrue(TEXT("Tracking loss flushes the buffer"),Live.Timeline.Poses.IsEmpty());
    Pose.Ready=true;Pose.SourceWorldSeconds=101.03;Live.Update(Pose,101.04);
    Pose.SourceWorldSeconds=101.3;Pose.Values.Add(Jaw,.9f);Live.Update(Pose,101.31);
    TestEqual(TEXT("No blend across stalls"),Pose.Values.FindRef(Jaw),.9f);
    Live.Update(Pose,101.5);
    TestFalse(TEXT("Stale solve rejected"),Pose.Ready);
    TestEqual(TEXT("Desktop solver cap"),FOdysseyVideoInputConfig::OutputSize({3840,2160},720),FIntPoint(720,405));
    return true;
}

class FWaitForWebcamProbe : public IAutomationLatentCommand
{
    FAutomationTestBase* Test;
    TSharedPtr<FOdysseyWebcamSource> Webcam;
public:
    FWaitForWebcamProbe(FAutomationTestBase* InTest,TSharedPtr<FOdysseyWebcamSource> InWebcam):Test(InTest),Webcam(InWebcam){}
    bool Update() override
    {
        Webcam->Tick();if(Webcam->Probing)return false;
        Test->TestTrue(TEXT("Physical webcam exposes usable video formats"),Webcam->CanStart());
        Test->TestFalse(TEXT("Probing does not start a Live Link source"),Webcam->Running());
        FString Evidence=Webcam->Device->Name+TEXT("\n")+Webcam->Status+TEXT("\n");
        for(const auto& Format:Webcam->Formats)Evidence+=Format->Label()+TEXT("\n");
        if(Webcam->Format)Evidence+=TEXT("Preferred: ")+Webcam->Format->Label()+TEXT("\n");
        const FString Directory=FPaths::ProjectSavedDir()/TEXT("OdysseyWebcamTests");IFileManager::Get().MakeDirectory(*Directory,true);
        FFileHelper::SaveStringToFile(Evidence,*(Directory/TEXT("devices.txt")));Webcam->Stop();return true;
    }
};
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyWebcamProbeTest,"Odyssey.DNA.WebcamDeviceProbe",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyWebcamProbeTest::RunTest(const FString&)
{
    FString DeviceName;
    if(!FParse::Value(FCommandLine::Get(),TEXT("OdysseyWebcamProbe="),DeviceName)){AddInfo(TEXT("Hardware probing skipped; use -OdysseyWebcamProbe=BRIO to opt in."));return true;}
    auto Webcam=MakeShared<FOdysseyWebcamSource>();Webcam->RefreshDevices();
    for(const auto& Device:Webcam->Devices)if(Device->Name.Contains(DeviceName,ESearchCase::IgnoreCase))
    {
        // WMF reports BRIO's unsupported default track even when later video tracks are usable.
        // Permit only that diagnostic; the latent assertion still requires actual supported formats.
        if(Device->Name.Contains(TEXT("BRIO"),ESearchCase::IgnoreCase))
            AddExpectedError(TEXT("An error occurred in the media session: No suitable transform was found to encode or decode the content."),EAutomationExpectedErrorFlags::Contains,0);
        Webcam->SelectDevice(Device);ADD_LATENT_AUTOMATION_COMMAND(FWaitForWebcamProbe(this,Webcam));return true;
    }
    AddError(TEXT("Requested webcam was not found: ")+DeviceName);return false;
}
