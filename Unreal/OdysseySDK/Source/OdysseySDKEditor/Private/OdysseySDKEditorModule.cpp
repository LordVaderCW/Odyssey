#include "Modules/ModuleManager.h"
#include "Framework/Docking/TabManager.h"
#include "SOdysseyPanel.h"
#include "ToolMenus.h"
#include "Widgets/Docking/SDockTab.h"

class FOdysseySDKEditorModule : public IModuleInterface
{
public:
    virtual void StartupModule() override
    {
        if (IsRunningCommandlet()) return;
        FGlobalTabmanager::Get()->RegisterNomadTabSpawner(TEXT("OdysseySDK"), FOnSpawnTab::CreateLambda([](const FSpawnTabArgs&) {
            return SNew(SDockTab).TabRole(ETabRole::NomadTab)[ SNew(SOdysseyPanel) ];
        })).SetDisplayName(FText::FromString(TEXT("Odyssey SDK"))).SetMenuType(ETabSpawnerMenuType::Hidden);
        UToolMenus::RegisterStartupCallback(FSimpleMulticastDelegate::FDelegate::CreateRaw(this, &FOdysseySDKEditorModule::RegisterMenu));
    }
    virtual void ShutdownModule() override
    {
        UToolMenus::UnRegisterStartupCallback(this);
        UToolMenus::UnregisterOwner(this);
        FGlobalTabmanager::Get()->UnregisterNomadTabSpawner(TEXT("OdysseySDK"));
    }
    virtual bool SupportsDynamicReloading() override { return false; }
private:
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
