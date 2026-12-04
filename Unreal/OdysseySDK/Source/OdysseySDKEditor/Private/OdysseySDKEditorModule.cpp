// Odyssey Unreal adapter: OdysseySDKEditorModule.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "Modules/ModuleManager.h"
#include "Framework/Docking/TabManager.h"
#include "SOdysseyPanel.h"
#include "ToolMenus.h"
#include "Widgets/Docking/SDockTab.h"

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
    }
    /** Unregisters editor menus and the tab spawner during module shutdown. */
    virtual void ShutdownModule() override
    {
        UToolMenus::UnRegisterStartupCallback(this);
        UToolMenus::UnregisterOwner(this);
        FGlobalTabmanager::Get()->UnregisterNomadTabSpawner(TEXT("OdysseySDK"));
    }
    /** Disables dynamic module reload; restart the editor after rebuilding the plugin. */
    virtual bool SupportsDynamicReloading() override { return false; }
private:
    /** Adds the Odyssey SDK entry to the editor Tools menu. */
    void RegisterMenu()
    {
        FToolMenuOwnerScoped Owner(this);
        UToolMenu* Menu = UToolMenus::Get()->ExtendMenu(TEXT("LevelEditor.MainMenu.Tools"));
        Menu->FindOrAddSection(TEXT("Odyssey")).AddMenuEntry(TEXT("OpenOdysseySDK"),
            FText::FromString(TEXT("Odyssey SDK")), FText::FromString(TEXT("Open Odyssey game-data tools.")), FSlateIcon(),
            FUIAction(FExecuteAction::CreateLambda([] { FGlobalTabmanager::Get()->TryInvokeTab(FTabId(TEXT("OdysseySDK"))); })));
    }
};
IMPLEMENT_MODULE(FOdysseySDKEditorModule, OdysseySDKEditor)
