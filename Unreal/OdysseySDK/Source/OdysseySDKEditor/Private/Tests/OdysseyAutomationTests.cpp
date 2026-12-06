// Odyssey Unreal adapter: OdysseyAutomationTests.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseySubsystem.h"
#include "OdysseyAsyncAction.h"
#include "OdysseySettings.h"
#include "OdysseyTextureImporter.h"
#include "OdysseyAssetImporter.h"
#include "ContentBrowserItemPath.h"
#include "Misc/PackageName.h"
#include "Engine/Engine.h"
#include "Engine/Texture2D.h"
#include "HAL/FileManager.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "Misc/Paths.h"

namespace
{
    struct FStep { FString Command; bool Success; FString Contains; };
    struct FRunState
    {
        TArray<FStep> Steps;
        int32 Index = 0;
        bool bWaiting = false;
        bool bReceived = false;
        FOdysseyCommandResult Result;
        double Started = 0;
        FString ImportSource;
        bool bImportStarted = false;
        bool bImported = false;
        TWeakObjectPtr<UTexture2D> Texture;
        FString ImportMessage;
    };

    class FRunSteps : public IAutomationLatentCommand
    {
        FAutomationTestBase* Test;
        TSharedRef<FRunState> State;
    public:
        /** Captures the automation test and persistent state for the queued test steps. */
        FRunSteps(FAutomationTestBase* InTest, TSharedRef<FRunState> InState) : Test(InTest), State(InState) {}
        /** Advances asynchronous test steps and verifies completion or timeout. */
        virtual bool Update() override
        {
            auto* SDK = GEngine->GetEngineSubsystem<UOdysseySubsystem>();
            if (State->bWaiting)
            {
                if (!State->bReceived)
                {
                    if (FPlatformTime::Seconds() - State->Started < 75) return false;
                    Test->AddError(TEXT("Odyssey automation step timed out.")); SDK->Disconnect(); return true;
                }
                const FStep& Step = State->Steps[State->Index];
                Test->TestEqual(*Step.Command, State->Result.bSuccess, Step.Success);
                if (!Step.Contains.IsEmpty()) Test->TestTrue(TEXT("Expected output"), (State->Result.Output + State->Result.Error).Contains(Step.Contains));
                if (Step.Success && !State->Result.bSuccess) Test->AddError(State->Result.Error);
                State->bWaiting = false; State->bReceived = false; State->Index++;
            }
            if (State->Index < State->Steps.Num())
            {
                State->bWaiting = true; State->Started = FPlatformTime::Seconds();
                auto Callback = FOdysseyResultCallback::CreateLambda([State = State](const FOdysseyCommandResult& Result) {
                    State->Result = Result; State->bReceived = true;
                });
                if (State->Steps[State->Index].Command == TEXT("@reset")) SDK->ResetSession(Callback);
                else SDK->ExecuteCommand(State->Steps[State->Index].Command, Callback);
                return false;
            }
            if (!State->ImportSource.IsEmpty())
            {
                if (!State->bImportStarted)
                {
                    State->bImportStarted = true; State->Started = FPlatformTime::Seconds();
                    /** Converts through the SDK, then creates a new unsaved texture asset; reports completion on the game thread. */
                    FOdysseyTextureImporter::Import(State->ImportSource, FOdysseyTextureImported::CreateLambda(
                        [State = State](UTexture2D* Texture, const FString& Message) {
                            State->Texture = Texture; State->ImportMessage = Message; State->bImported = true;
                        }));
                }
                if (!State->bImported && FPlatformTime::Seconds() - State->Started < 75) return false;
                Test->TestTrue(TEXT("SDK-decoded texture imported into Unreal"), State->Texture.IsValid());
                if (State->Texture.IsValid())
                {
                    Test->TestTrue(TEXT("Texture source width"), State->Texture->Source.GetSizeX() == 1);
                    Test->TestTrue(TEXT("Texture source height"), State->Texture->Source.GetSizeY() == 1);
                }
                else Test->AddError(State->ImportMessage);
                IFileManager::Get().Delete(*State->ImportSource);
            }
            SDK->Disconnect();
            return true;
        }
    };
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDestinationTest, "Odyssey.SDK.ContentDestinations", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
/** Checks mounted folders and browser virtual paths without creating or saving assets in them. */
bool FOdysseyDestinationTest::RunTest(const FString& Parameters)
{
    FString Resolved;
    for (const FString& Path : { FString(TEXT("/Game")), FString(TEXT("/Game/Ody")), FString(TEXT("/Engine")), FString(TEXT("/Engine/Ody")) })
    {
        TestTrue(*Path, FOdysseyAssetImporter::ResolveDestination(Path, Resolved));
        TestEqual(TEXT("Internal folder preserved"), Resolved, Path);
        const FString Virtual = FContentBrowserItemPath(Path, EContentBrowserPathType::Internal).GetVirtualPathString();
        TestTrue(*Virtual, FOdysseyAssetImporter::ResolveDestination(Virtual, Resolved));
        TestEqual(TEXT("Browser path resolves to the same folder"), Resolved, Path);
    }
    TestTrue(TEXT("Trailing slash accepted"), FOdysseyAssetImporter::ResolveDestination(TEXT(" /Engine/Ody/ "), Resolved));
    TestEqual(TEXT("Trailing slash normalized"), Resolved, FString(TEXT("/Engine/Ody")));
    FPackageName::RegisterMountPoint(TEXT("/OdysseyTestMount/"), FPaths::ProjectSavedDir() / TEXT("OdysseyMountTest/"));
    TestTrue(TEXT("Plugin-style content mount accepted"), FOdysseyAssetImporter::ResolveDestination(TEXT("/OdysseyTestMount/Ody"), Resolved));
    FPackageName::UnRegisterMountPoint(TEXT("/OdysseyTestMount/"), FPaths::ProjectSavedDir() / TEXT("OdysseyMountTest/"));
    for (const TCHAR* Path : { TEXT(""), TEXT("/All"), TEXT("/NotAMountedRoot/Ody"), TEXT("/Game/../Ody"), TEXT("/Game/Bad.Name"), TEXT("G:/Assets"), TEXT("Ody"), TEXT("/Temp/Ody") })
        TestFalse(Path, FOdysseyAssetImporter::ResolveDestination(Path, Resolved));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyDiscoveryTest, "Odyssey.SDK.GameDiscovery", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
/** Verifies the bundled C# host exposes SDK discovery over the Unreal bridge. */
bool FOdysseyDiscoveryTest::RunTest(const FString& Parameters)
{
    const auto State = MakeShared<FRunState>();
    State->Steps = { { TEXT("unreal games-json"), true, TEXT("\"schema\":1") } };
    ADD_LATENT_AUTOMATION_COMMAND(FRunSteps(this, State));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseySessionTest, "Odyssey.SDK.Session", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
/** Schedules the automation scenario; installed-game reads require explicitly supplied paths. */
bool FOdysseySessionTest::RunTest(const FString& Parameters)
{
    auto* SDK = GEngine->GetEngineSubsystem<UOdysseySubsystem>();
    TestNotNull(TEXT("Engine subsystem"), SDK);
    if (!SDK) return false;
    SDK->Disconnect();
    TestNotNull(TEXT("Blueprint command node"), UOdysseyAsyncAction::StaticClass()->FindFunctionByName(TEXT("ExecuteOdysseyCommand")));
    TestNotNull(TEXT("Blueprint configure node"), UOdysseyAsyncAction::StaticClass()->FindFunctionByName(TEXT("ConfigureOdysseyGame")));
    TestNotNull(TEXT("Blueprint reset node"), UOdysseyAsyncAction::StaticClass()->FindFunctionByName(TEXT("ResetOdysseySession")));
    const auto State = MakeShared<FRunState>();
    State->Steps = {
        { TEXT("version"), true, TEXT("32-bit") },
        { TEXT("demo table"), true, TEXT("Odyssey") },
        { TEXT("2da set 0 label \"Unreal SDK\""), true, TEXT("Updated") },
        { TEXT("2da get 0 label"), true, TEXT("Unreal SDK") },
        { TEXT("unknown-command"), false, TEXT("Unknown command") },
        { TEXT("2da get 0 label"), true, TEXT("Unreal SDK") },
        { TEXT("sdk eval 'Console.WriteLine(\"Caf\\u00e9 \\u03a9 {text}\"); Console.Error.WriteLine(\"diagnostic\");'"), true, TEXT("diagnostic") },
        { TEXT("exit"), false, TEXT("MCP connection") },
        { TEXT("@reset"), true, TEXT("Session reset") },
        { TEXT("2da show"), false, TEXT("Load a") },
        { TEXT("demo gff"), true, TEXT("OdysseyDemo") }
    };
    const FString FixtureDir = FPaths::ConvertRelativePathToFull(FPaths::Combine(FPaths::ProjectSavedDir(), TEXT("OdysseyTests")));
    IFileManager::Get().MakeDirectory(*FixtureDir, true);
    State->ImportSource = FPaths::Combine(FixtureDir, TEXT("OdysseyTest_") + FGuid::NewGuid().ToString(EGuidFormats::Digits) + TEXT(".png"));
    const FString Code = TEXT("var image = new clsImageSystem(); image.SetupPixelData(new byte[] { 0, 0, 255 }, 1, 1, 24, \"fixture\"); image.WritePNGFile(@\"") +
        State->ImportSource.Replace(TEXT("\""), TEXT("\"\"")) + TEXT("\");");
    State->Steps.Add({ TEXT("sdk eval ") + UOdysseySubsystem::QuoteArgument(Code), true, TEXT("") });
    ADD_LATENT_AUTOMATION_COMMAND(FRunSteps(this, State));
    return true;
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyGameReadTest, "Odyssey.SDK.InstalledGames", EAutomationTestFlags::EditorContext | EAutomationTestFlags::EngineFilter)
/** Schedules the automation scenario; installed-game reads require explicitly supplied paths. */
bool FOdysseyGameReadTest::RunTest(const FString& Parameters)
{
    const auto State = MakeShared<FRunState>();
    for (int32 Game = 1; Game <= 2; Game++)
    {
        FString Path;
        if (!FParse::Value(FCommandLine::Get(), *FString::Printf(TEXT("OdysseyTestGame%d="), Game), Path)) continue;
        State->Steps.Add({ UOdysseySubsystem::GameCommand(Game == 1 ? EOdysseyGame::KotOR : EOdysseyGame::KotOR2, Path), true, TEXT("available") });
        State->Steps.Add({ TEXT("resource list appearance 5"), true, TEXT("appearance.2da") });
        State->Steps.Add({ TEXT("tlk open ") + UOdysseySubsystem::QuoteArgument(FPaths::Combine(Path, TEXT("dialog.tlk"))), true, TEXT("Strings:") });
        State->Steps.Add({ TEXT("tlk get 0"), true, TEXT("Bad StrRef") });
        State->Steps.Add({ TEXT("sdk eval 'using (var t = cls2DABinarySerializer.Deserialize(session.App.GetGameResource(session.GameIndex, \"appearance\", \"2da\"))) { if (t.Rows.Count == 0) throw new Exception(\"Empty appearance table\"); Console.WriteLine(\"Appearance rows: \" + t.Rows.Count); }'"),
            true, TEXT("Appearance rows:") });
    }
    if (State->Steps.IsEmpty()) { AddWarning(TEXT("No installation paths supplied. Use -OdysseyTestGame1= and -OdysseyTestGame2=.")); return true; }
    GEngine->GetEngineSubsystem<UOdysseySubsystem>()->Disconnect();
    ADD_LATENT_AUTOMATION_COMMAND(FRunSteps(this, State));
    return true;
}
#endif
