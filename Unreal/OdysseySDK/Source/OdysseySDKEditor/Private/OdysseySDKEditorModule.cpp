// Odyssey Unreal adapter: OdysseySDKEditorModule.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "Modules/ModuleManager.h"
#include "Framework/Docking/TabManager.h"
#include "SOdysseyPanel.h"
#include "ToolMenus.h"
#include "Widgets/Docking/SDockTab.h"
#include "OdysseyFacePreview.h"
#include "OdysseyFacialAnimationImport.h"
#include "Containers/Ticker.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "Widgets/SWindow.h"
#include "Framework/Application/SlateApplication.h"

class FOdysseySDKEditorModule : public IModuleInterface
{
public:
    /** Registers the Odyssey editor tab and tool-menu startup callback. */
    virtual void StartupModule() override
    {
        if (IsRunningCommandlet()) return;
        FGlobalTabmanager::Get()->RegisterNomadTabSpawner(TEXT("OdysseySDK"), FOnSpawnTab::CreateLambda([](const FSpawnTabArgs&) {
            return SNew(SDockTab).TabRole(ETabRole::NomadTab)[ SNew(SOdysseyPanel) ];
        })).SetDisplayName(FText::FromString(TEXT("Odyssey SDK"))).SetMenuType(ETabSpawnerMenuType::Hidden);
        UToolMenus::RegisterStartupCallback(FSimpleMulticastDelegate::FDelegate::CreateRaw(this, &FOdysseySDKEditorModule::RegisterMenu));
        FString FrameFile;
        if(FParse::Value(FCommandLine::Get(),TEXT("OdysseyFaceFrame="),FrameFile))
        {
            FString MeshPath=TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face");
            FParse::Value(FCommandLine::Get(),TEXT("OdysseyFaceMesh="),MeshPath);
            PreviewStartup=FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda([this,FrameFile,MeshPath](float){
                PreviewWindow=OpenOdysseyFacePreview(FrameFile,MeshPath);
                // Release viewport clients while Slate is still alive, not during late module unload.
                PreviewWindow->SetOnWindowClosed(FOnWindowClosed::CreateLambda([this](const TSharedRef<SWindow>&){ PreviewWindow.Reset(); }));
                return false;
            }),1.f);
        }
    }
    /** Unregisters editor menus and the tab spawner during module shutdown. */
    virtual void ShutdownModule() override
    {
        if(IsRunningCommandlet()) return;
        FTSTicker::GetCoreTicker().RemoveTicker(PreviewStartup);
        if(PreviewWindow.IsValid() && FSlateApplication::IsInitialized()) PreviewWindow->RequestDestroyWindow();
        PreviewWindow.Reset();
        UToolMenus::UnRegisterStartupCallback(this);
        UToolMenus::UnregisterOwner(this);
        FGlobalTabmanager::Get()->UnregisterNomadTabSpawner(TEXT("OdysseySDK"));
    }
    /** Disables dynamic module reload; restart the editor after rebuilding the plugin. */
    virtual bool SupportsDynamicReloading() override { return false; }
private:
    FTSTicker::FDelegateHandle PreviewStartup;
    TSharedPtr<SWindow> PreviewWindow;
    /** Adds the Odyssey SDK entry to the editor Tools menu. */
    void RegisterMenu()
    {
        FToolMenuOwnerScoped Owner(this);
        UToolMenu* Menu = UToolMenus::Get()->ExtendMenu(TEXT("LevelEditor.MainMenu.Tools"));
        Menu->FindOrAddSection(TEXT("Odyssey")).AddMenuEntry(TEXT("ImportOdysseyFacialAnimation"),
            FText::FromString(TEXT("Import facial animation CSV")),FText::FromString(TEXT("Create native animation, curves and audio for the selected face mesh.")),FSlateIcon(),FUIAction(FExecuteAction::CreateStatic(&OdysseyFacialAnimationImport::ShowDialog)));
        Menu->FindOrAddSection(TEXT("Odyssey")).AddMenuEntry(TEXT("OpenOdysseySDK"),
            FText::FromString(TEXT("Odyssey SDK")), FText::FromString(TEXT("Open Odyssey game-data tools.")), FSlateIcon(),
            FUIAction(FExecuteAction::CreateLambda([] { FGlobalTabmanager::Get()->TryInvokeTab(FTabId(TEXT("OdysseySDK"))); })));
    }
};
IMPLEMENT_MODULE(FOdysseySDKEditorModule, OdysseySDKEditor)
