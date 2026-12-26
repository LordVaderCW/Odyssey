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
#include "OdysseyDNAIcons.h"
#include "OdysseyFacePreviewRequest.h"
#include "Misc/Paths.h"
#include "OdysseyFacialAnimationImport.h"
#include "Containers/Ticker.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "Misc/FileHelper.h"
#include "HAL/FileManager.h"
#include "Serialization/JsonSerializer.h"
#include "Widgets/SWindow.h"
#include "Framework/Application/SlateApplication.h"

class FOdysseySDKEditorModule : public IModuleInterface
{
public:
    /** Registers the Odyssey editor tab and tool-menu startup callback. */
    virtual void StartupModule() override
    {
        if (IsRunningCommandlet()) return;
        OdysseyDNAIcons::Initialize();
        FGlobalTabmanager::Get()->RegisterNomadTabSpawner(TEXT("OdysseySDK"), FOnSpawnTab::CreateLambda([](const FSpawnTabArgs&) {
            return SNew(SDockTab).TabRole(ETabRole::NomadTab)[ SNew(SOdysseyPanel) ];
        })).SetDisplayName(FText::FromString(TEXT("Odyssey SDK"))).SetIcon(FSlateIcon(TEXT("OdysseyDNAIcons"),TEXT("BrandIcon"))).SetMenuType(ETabSpawnerMenuType::Hidden);
        UToolMenus::RegisterStartupCallback(FSimpleMulticastDelegate::FDelegate::CreateRaw(this, &FOdysseySDKEditorModule::RegisterMenu));
        FString FrameFile;
        const bool LaunchPreview=FParse::Value(FCommandLine::Get(),TEXT("OdysseyFaceFrame="),FrameFile);
        FString DNAProject;FParse::Value(FCommandLine::Get(),TEXT("OdysseyDNAProject="),DNAProject);
        if(FrameFile.IsEmpty())FrameFile=FPaths::ProjectSavedDir()/TEXT("OdysseyPreview/frame.json");
        FTabManager::RegisterDefaultTabWindowSize(FTabId(TEXT("OdysseyFacePreview")),FVector2D(1600,900));
        FString MeshPath=TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face");
        FParse::Value(FCommandLine::Get(),TEXT("OdysseyFaceMesh="),MeshPath);
        FGlobalTabmanager::Get()->RegisterNomadTabSpawner(TEXT("OdysseyFacePreview"),FOnSpawnTab::CreateLambda([this,FrameFile,MeshPath](const FSpawnTabArgs&)
        {
            auto Tab=CreateOdysseyFacePreviewTab(FrameFile,MeshPath);PreviewTab=Tab;return Tab;
        })).SetDisplayName(FText::FromString(TEXT("OdysseyDNA"))).SetIcon(FSlateIcon(TEXT("OdysseyDNAIcons"),TEXT("BrandIcon"))).SetTooltipText(FText::FromString(TEXT("Dockable shaded head, topology, expression and head-motion preview.")));
        // Keep the command receiver alive after the user closes the tab. A viewport
        // ticker cannot receive a request to recreate that same viewport.
        PreviewStartup=FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda([FrameFile,Pending=LaunchPreview,DNAProject](float) mutable
        {
            auto Open=[]
            {
                auto Tab=FGlobalTabmanager::Get()->TryInvokeTab(FTabId(TEXT("OdysseyFacePreview")));
                if(Tab.IsValid())
                {
                    FGlobalTabmanager::Get()->DrawAttention(Tab.ToSharedRef());
                    if(auto Window=Tab->GetParentWindow()){if(Window->IsWindowMinimized())Window->Restore();Window->BringToFront(true);}
                }
            };
            const bool Requested=OdysseyFacePreviewRequest::Consume(FrameFile,[&]{Open();ResumeOdysseyLipSyncStream();});
            const FString Request=FPaths::ProjectSavedDir()/TEXT("OdysseyPreview/project-open.json");
            if(IFileManager::Get().FileExists(*Request))
            {
                FString Json,Path;TSharedPtr<FJsonObject> Root;
                const bool Valid=IFileManager::Get().FileSize(*Request)<=8192&&FFileHelper::LoadFileToString(Json,*Request)
                    &&FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)&&Root.IsValid()&&Root->TryGetStringField(TEXT("ProjectFile"),Path);
                if(IFileManager::Get().Delete(*Request)&&Valid)DNAProject=Path;
            }
            if(!DNAProject.IsEmpty()){Open();OpenOdysseyDNAProject(DNAProject);DNAProject.Empty();Pending=false;}
            if(Pending&&!Requested)Open();Pending=false;
            return true;
        }),.25f);
    }
    /** Unregisters editor menus and the tab spawner during module shutdown. */
    virtual void ShutdownModule() override
    {
        if(IsRunningCommandlet()) return;
        FTSTicker::GetCoreTicker().RemoveTicker(PreviewStartup);
        if(auto Tab=PreviewTab.Pin())if(FSlateApplication::IsInitialized())Tab->RequestCloseTab();
        PreviewTab.Reset();
        FGlobalTabmanager::Get()->UnregisterNomadTabSpawner(TEXT("OdysseyFacePreview"));
        FTabManager::UnregisterDefaultTabWindowSize(FTabId(TEXT("OdysseyFacePreview")));
        UToolMenus::UnRegisterStartupCallback(this);
        UToolMenus::UnregisterOwner(this);
        FGlobalTabmanager::Get()->UnregisterNomadTabSpawner(TEXT("OdysseySDK"));
        OdysseyDNAIcons::Shutdown();
    }
    /** Disables dynamic module reload; restart the editor after rebuilding the plugin. */
    virtual bool SupportsDynamicReloading() override { return false; }
private:
    FTSTicker::FDelegateHandle PreviewStartup;
    TWeakPtr<SDockTab> PreviewTab;
    /** Adds the Odyssey SDK entry to the editor Tools menu. */
    void RegisterMenu()
    {
        FToolMenuOwnerScoped Owner(this);
        UToolMenu* Menu = UToolMenus::Get()->ExtendMenu(TEXT("LevelEditor.MainMenu.Tools"));
        UToolMenus::Get()->ExtendMenu(TEXT("LevelEditor.MainMenu.Window"))->FindOrAddSection(TEXT("Odyssey")).AddMenuEntry(TEXT("OpenOdysseyFacePreview"),
            FText::FromString(TEXT("OdysseyDNA")),FText::FromString(TEXT("Open the dockable face and head-motion preview.")),FSlateIcon(TEXT("OdysseyDNAIcons"),TEXT("BrandIcon")),
            FUIAction(FExecuteAction::CreateLambda([]{FGlobalTabmanager::Get()->TryInvokeTab(FTabId(TEXT("OdysseyFacePreview")));})));
        Menu->FindOrAddSection(TEXT("Odyssey")).AddMenuEntry(TEXT("ImportOdysseyFacialAnimation"),
            FText::FromString(TEXT("Import facial animation CSV")),FText::FromString(TEXT("Create native animation, curves and audio for the selected face mesh.")),FSlateIcon(),FUIAction(FExecuteAction::CreateStatic(&OdysseyFacialAnimationImport::ShowDialog)));
        Menu->FindOrAddSection(TEXT("Odyssey")).AddMenuEntry(TEXT("OpenOdysseySDK"),
            FText::FromString(TEXT("Odyssey SDK")), FText::FromString(TEXT("Open Odyssey game-data tools.")), FSlateIcon(TEXT("OdysseyDNAIcons"),TEXT("BrandIcon")),
            FUIAction(FExecuteAction::CreateLambda([] { FGlobalTabmanager::Get()->TryInvokeTab(FTabId(TEXT("OdysseySDK"))); })));
    }
};
IMPLEMENT_MODULE(FOdysseySDKEditorModule, OdysseySDKEditor)
