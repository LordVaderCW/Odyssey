// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyFacePreviewRequest.h"
#include "OdysseyFaceFrame.h"
#include "Misc/Paths.h"
#include "Misc/FileHelper.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "Misc/App.h"
#include "HAL/FileManager.h"
#include "Framework/Docking/TabManager.h"
#include "Widgets/Docking/SDockTab.h"

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyLipSyncStreamTest,"Odyssey.LipSync.Streaming",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyLipSyncStreamTest::RunTest(const FString&)
{
    FOdysseyFaceFrame Frame;Frame.Session=TEXT("desktop");Frame.Active=true;Frame.Seconds=3;
    TestFalse(TEXT("No received frame is inactive"),OdysseyLipSyncStream::IsActive(Frame,0,10,false));
    TestTrue(TEXT("Fresh paused desktop connection is active"),OdysseyLipSyncStream::IsActive(Frame,10,10.5,false));
    TestFalse(TEXT("Saved animation overrides the stream"),OdysseyLipSyncStream::IsActive(Frame,10,10.5,true));
    TestFalse(TEXT("Stopped sender expires after two seconds"),OdysseyLipSyncStream::IsActive(Frame,10,12.01,false));
    TestFalse(TEXT("Invalid clock interval is inactive"),OdysseyLipSyncStream::IsActive(Frame,10,9,false));
    TestFalse(TEXT("Paused heartbeat preserves selected saved animation"),OdysseyLipSyncStream::ShouldResume(Frame,TEXT("desktop"),3));
    TestTrue(TEXT("Playback advance restores desktop"),OdysseyLipSyncStream::ShouldResume(Frame,TEXT("desktop"),2.9));
    TestTrue(TEXT("Scrubbing backwards restores desktop"),OdysseyLipSyncStream::ShouldResume(Frame,TEXT("desktop"),4));
    TestTrue(TEXT("New LipSync session restores desktop at the same time"),OdysseyLipSyncStream::ShouldResume(Frame,TEXT("previous"),3));
    Frame.LivePreview=true;
    TestTrue(TEXT("Live slider edit restores desktop"),OdysseyLipSyncStream::ShouldResume(Frame,TEXT("desktop"),3));
    Frame.Active=false;
    TestFalse(TEXT("Explicit disconnect is inactive immediately"),OdysseyLipSyncStream::IsActive(Frame,10,10.1,false));
    TestFalse(TEXT("Disconnected frame cannot override saved animation"),OdysseyLipSyncStream::ShouldResume(Frame,TEXT("previous"),2));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyPreviewRequestTest,"Odyssey.LipSync.PreviewOpenRequest",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyPreviewRequestTest::RunTest(const FString&)
{
    const FString Valid=TEXT("{\"Version\":1,\"Action\":\"Open\"}");
    TestTrue(TEXT("Desktop open request recognized"),OdysseyFacePreviewRequest::IsOpenRequest(Valid));
    for(const FString& Invalid:{FString(TEXT("{}")),FString(TEXT("{broken")),FString(TEXT("{\"Version\":2,\"Action\":\"Open\"}")),FString(TEXT("{\"Version\":\"1\",\"Action\":\"Open\"}")),FString(TEXT("{\"Version\":1,\"Action\":\"Close\"}")),FString::ChrN(1025,TEXT(' '))+Valid})
        TestFalse(TEXT("Malformed/unsupported request rejected"),OdysseyFacePreviewRequest::IsOpenRequest(Invalid));
    const FString Frame=FPaths::ProjectSavedDir()/TEXT("Automation")/FGuid::NewGuid().ToString();
    IFileManager::Get().MakeDirectory(*FPaths::GetPath(Frame),true);
    int32 Opens=0;auto Open=[&]{++Opens;};
    TestFalse(TEXT("No request is a no-op"),OdysseyFacePreviewRequest::Consume(Frame,Open));
    FFileHelper::SaveStringToFile(Valid,*(Frame+TEXT(".open.json")));
    TestTrue(TEXT("Open consumed by module receiver"),OdysseyFacePreviewRequest::Consume(Frame,Open));
    TestFalse(TEXT("Consumed request not repeated"),OdysseyFacePreviewRequest::Consume(Frame,Open));
    TestEqual(TEXT("Exactly one activation"),Opens,1);
    FFileHelper::SaveStringToFile(Valid,*(Frame+TEXT(".open.json")));
    TestTrue(TEXT("Later reopen accepted independently of prior tab lifetime"),OdysseyFacePreviewRequest::Consume(Frame,Open));
    TestEqual(TEXT("Second activation"),Opens,2);
    FFileHelper::SaveStringToFile(TEXT("{}"),*(Frame+TEXT(".open.json")));
    TestFalse(TEXT("Invalid file consumed without activation"),OdysseyFacePreviewRequest::Consume(Frame,Open));
    TestFalse(TEXT("Invalid request removed"),IFileManager::Get().FileExists(*(Frame+TEXT(".open.json"))));
    return true;
}

/** Rendering integration test: close the real tab and let the module ticker reopen it. */
class FOdysseyPreviewTabReopenCommand : public IAutomationLatentCommand
{
    FAutomationTestBase* Test;
    FString Frame;
    int32 Step=0;
    double Started=0;
public:
    explicit FOdysseyPreviewTabReopenCommand(FAutomationTestBase* InTest):Test(InTest)
    {
        if(!FParse::Value(FCommandLine::Get(),TEXT("OdysseyFaceFrame="),Frame))Frame=FPaths::ProjectSavedDir()/TEXT("OdysseyPreview/frame.json");
    }
    virtual bool Update() override
    {
        const FTabId Id(TEXT("OdysseyFacePreview"));
        if(Step==0)
        {
            auto Tab=FGlobalTabmanager::Get()->TryInvokeTab(Id);
            if(!Test->TestTrue(TEXT("Real MetaHuman tab opens"),Tab.IsValid()))return true;
            Tab->RequestCloseTab();Step=1;Started=FPlatformTime::Seconds();return false;
        }
        if(Step==1)
        {
            if(FPlatformTime::Seconds()-Started<.5)return false;
            Test->TestFalse(TEXT("Tab closed while editor remains running"),FGlobalTabmanager::Get()->FindExistingLiveTab(Id).IsValid());
            IFileManager::Get().MakeDirectory(*FPaths::GetPath(Frame),true);
            FFileHelper::SaveStringToFile(TEXT("{\"Version\":1,\"Action\":\"Open\"}"),*(Frame+TEXT(".open.json")));
            Step=2;Started=FPlatformTime::Seconds();return false;
        }
        if(FGlobalTabmanager::Get()->FindExistingLiveTab(Id).IsValid())
        {Test->AddInfo(TEXT("Real preview tab reopened from desktop request without restarting Unreal."));return true;}
        if(FPlatformTime::Seconds()-Started>120){Test->AddError(TEXT("Preview reopen request did not recreate the native tab."));return true;}
        return false;
    }
};
IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyPreviewTabReopenTest,"Odyssey.LipSync.PreviewTabReopen",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
bool FOdysseyPreviewTabReopenTest::RunTest(const FString&)
{
    if(!FApp::CanEverRender()){AddInfo(TEXT("Tab lifecycle requires a rendering editor; run without NullRHI."));return true;}
    ADD_LATENT_AUTOMATION_COMMAND(FOdysseyPreviewTabReopenCommand(this));
    return true;
}
#endif
