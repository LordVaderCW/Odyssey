// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "Misc/AutomationTest.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
#include "../OdysseyWebcamSource.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyWebcamPolicyTest,"Odyssey.DNA.WebcamSelection",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyWebcamPolicyTest::RunTest(const FString&)
{
    FOdysseyWebcamFormat HD;HD.Track=1;HD.Format=8;HD.Size={1920,1080};HD.FPS=30;HD.Type=TEXT("NV12");
    TestTrue(TEXT("BRIO video track 1 is accepted"),HD.Supported());
    auto UHD=HD;UHD.Size={3840,2160};TestTrue(TEXT("4K remains selectable"),UHD.Supported());
    TestTrue(TEXT("1080p/30 preferred over 4K"),HD.Preference()<UHD.Preference());
    auto Fast=HD;Fast.FPS=60;TestTrue(TEXT("30 fps preferred over 60 for live processing"),HD.Preference()<Fast.Preference());
    auto Small=HD;Small.Size={1280,720};TestTrue(TEXT("720p remains selectable"),Small.Supported());
    TestTrue(TEXT("1080p preferred over 720p at equal frame rate"),HD.Preference()<Small.Preference());
    auto Invalid=HD;Invalid.Type=TEXT("MJPG");TestFalse(TEXT("Unsupported pixel formats are filtered like Epic's video picker"),Invalid.Supported());
    Invalid=HD;Invalid.Track=-1;TestFalse(TEXT("Invalid track rejected"),Invalid.Supported());
    Invalid=HD;Invalid.FPS=15;TestFalse(TEXT("Insufficient frame rate rejected"),Invalid.Supported());
    FOdysseyWebcamSource Webcam;TestFalse(TEXT("No automatic device open"),Webcam.Probing);TestFalse(TEXT("No automatic source start"),Webcam.Running());
    TestFalse(TEXT("Cannot start with incomplete selection"),Webcam.Start());TestFalse(TEXT("Cannot calibrate a stopped webcam"),Webcam.CalibrateHead());
    Webcam.Stop();Webcam.Stop();TestFalse(TEXT("Stopping twice is safe"),Webcam.SourceId().IsValid());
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
