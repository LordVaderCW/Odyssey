// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyToolboxWorkspace.h"
#include "Framework/Docking/LayoutService.h"
#include "Misc/ConfigCacheIni.h"
#include "Widgets/SNullWidget.h"
#include "Widgets/Docking/SDockTab.h"
#include "Widgets/Layout/SBox.h"

const TCHAR* SOdysseyToolboxWorkspace::Label(int32 Index)
{
    static const TCHAR* Names[]={TEXT("Character Design"),TEXT("Lighting & Camera Control"),TEXT("Performance"),TEXT("Expression Control"),TEXT("Graph"),TEXT("Takes"),TEXT("Tools"),TEXT("Viewports")};
    return Index>=0&&Index<Count?Names[Index]:TEXT("Toolbox");
}
const TCHAR* SOdysseyToolboxWorkspace::LegacyLabel(int32 Index)
{
    return Index==Animation?TEXT("Animation Suite"):Index==GraphManager?TEXT("Blueprint Graph Manager"):Label(Index);
}
FName SOdysseyToolboxWorkspace::TabId(int32 Index)
{
    static const FName Names[]={TEXT("OdysseyDNA.CharacterDesign"),TEXT("OdysseyDNA.LightingCamera"),TEXT("OdysseyDNA.Animation"),TEXT("OdysseyDNA.Expression"),TEXT("OdysseyDNA.GraphManager"),TEXT("OdysseyDNA.Takes"),TEXT("OdysseyDNA.Tools"),TEXT("OdysseyDNA.Viewports")};
    return Index>=0&&Index<Count?Names[Index]:NAME_None;
}
TSharedRef<FTabManager::FLayout> SOdysseyToolboxWorkspace::DefaultLayout() const
{
    // Separate keys keep custom pre-redesign arrangements (including floating areas) intact.
    const auto TaskState=Classic?ETabState::ClosedTab:ETabState::OpenedTab;
    const float Width=Classic?.24f:.28f;
    return FTabManager::NewLayout(Classic?TEXT("OdysseyDNA_Workspace_v3"):TEXT("OdysseyDNA_Performance_v1"))->AddArea(
        FTabManager::NewPrimaryArea()->SetOrientation(Orient_Horizontal)
        ->Split(FTabManager::NewStack()->SetSizeCoefficient(Width)->SetHideTabWell(false)
            ->AddTab(TabId(Animation),ETabState::OpenedTab)->AddTab(TabId(Takes),TaskState)
            ->AddTab(TabId(GraphManager),TaskState)->AddTab(TabId(Tools),TaskState)
            ->AddTab(TabId(Character),ETabState::ClosedTab)->AddTab(TabId(Lighting),ETabState::ClosedTab)
            ->AddTab(TabId(Expression),ETabState::ClosedTab)->SetForegroundTab(TabId(Animation)))
        ->Split(FTabManager::NewStack()->SetSizeCoefficient(1.f-Width)->SetHideTabWell(false)->AddTab(TabId(Viewports),ETabState::OpenedTab)));
}
void SOdysseyToolboxWorkspace::RegisterTool(int32 Index)
{
    Manager->RegisterTabSpawner(TabId(Index),FOnSpawnTab::CreateSP(this,&SOdysseyToolboxWorkspace::Spawn,Index))
        .SetDisplayName(FText::FromString(Label(Index))).SetTooltipText(FText::FromString(TEXT("Drag to float or dock this panel.")));
}
void SOdysseyToolboxWorkspace::Construct(const FArguments&,TSharedRef<SDockTab> Owner,const TArray<TSharedRef<SWidget>>& Bodies,const FString& LayoutConfig)
{
    OwnerTab=Owner;Config=LayoutConfig;Manager=FGlobalTabmanager::Get()->NewTabManager(Owner);
    for(int32 I=0;I<Count;++I)
    {
        Hosts[I]=SNew(SBox);
        RegisterTool(I);
    }
    SetBodies(Bodies);
    if(!Config.IsEmpty())GConfig->GetBool(TEXT("OdysseyDNA"),TEXT("ClassicLayout"),Classic,Config);
    Restore(false);
}
void SOdysseyToolboxWorkspace::Restore(bool Reset)
{
    const auto Layout=Reset||Config.IsEmpty()?DefaultLayout():FLayoutSaveRestore::LoadFromConfig(Config,DefaultLayout());
    auto Owner=OwnerTab.Pin();
    auto Restored=Manager->RestoreFrom(Layout,Owner?Owner->GetParentWindow():nullptr);
    ChildSlot[Restored.IsValid()?Restored.ToSharedRef():SNullWidget::NullWidget];
    Manager->SetOnPersistLayout(FTabManager::FOnPersistLayout::CreateLambda([Path=Config](const TSharedRef<FTabManager::FLayout>& Saved)
    {if(!Path.IsEmpty())FLayoutSaveRestore::SaveToConfig(Path,Saved);}));
}
SOdysseyToolboxWorkspace::~SOdysseyToolboxWorkspace()
{
    if(Manager)
    {
        Manager->SavePersistentLayout();Manager->SetOnPersistLayout(FTabManager::FOnPersistLayout());
        Manager->CloseAllAreas();
        for(int32 I=0;I<Count;++I){Hosts[I]->SetContent(SNullWidget::NullWidget);Manager->UnregisterTabSpawner(TabId(I));}
    }
}
void SOdysseyToolboxWorkspace::SetBodies(const TArray<TSharedRef<SWidget>>& Bodies)
{
    check(Bodies.Num()==Count);
    for(int32 I=0;I<Count;++I)Hosts[I]->SetContent(Bodies[I]);
}
TSharedRef<SDockTab> SOdysseyToolboxWorkspace::Spawn(const FSpawnTabArgs&,int32 Index)
{
    const FText Title=FText::FromString(Label(Index));
    auto Tab=SNew(SDockTab).TabRole(ETabRole::PanelTab).TabColorScale(FLinearColor(.04f,.62f,.46f))
        .Label(Title).ToolTipText(Title)[Hosts[Index].ToSharedRef()];

    // Keep stable IDs and full menu names even when the native tab well is crowded.
    const TCHAR* Compact=nullptr;
    float RequiredWidth=0;
    switch(Index)
    {
        case Lighting: Compact=TEXT("Scene");RequiredWidth=214;break;
        case Expression: Compact=TEXT("Face");RequiredWidth=172;break;
        case Animation: Compact=TEXT("Motion");RequiredWidth=126;break;
        case Character: Compact=TEXT("Design");RequiredWidth=160;break;
        default: break;
    }
    if(Compact)
    {
        TWeakPtr<SDockTab> WeakTab=Tab;
        Tab->SetLabel(TAttribute<FText>::CreateLambda([WeakTab,Title,Short=FText::FromString(Compact),RequiredWidth]{
            const auto Pinned=WeakTab.Pin();
            const double Width=Pinned?Pinned->GetCachedGeometry().GetLocalSize().X:0;
            return Width>0&&Width<RequiredWidth?Short:Title;
        }));
    }
    return Tab;
}
TSharedPtr<SDockTab> SOdysseyToolboxWorkspace::Open(int32 Index)
{
    return Index>=0&&Index<Count?Manager->TryInvokeTab(FTabId(TabId(Index))):nullptr;
}
void SOdysseyToolboxWorkspace::Close(int32 Index)
{
    if(Index>=0&&Index<Count)if(auto Tab=Manager->FindExistingLiveTab(FTabId(TabId(Index))))Tab->RequestCloseTab();
}
bool SOdysseyToolboxWorkspace::IsOpen(int32 Index) const
{
    return Index>=0&&Index<Count&&Manager->FindExistingLiveTab(FTabId(TabId(Index))).IsValid();
}
bool SOdysseyToolboxWorkspace::IsFloating(int32 Index) const
{
    if(Index>=0&&Index<Count)if(auto Tab=Manager->FindExistingLiveTab(FTabId(TabId(Index))))
        if(auto Owner=OwnerTab.Pin())return Tab->GetParentWindow()!=Owner->GetParentWindow();
    return false;
}
void SOdysseyToolboxWorkspace::SwitchLayout()
{
    Manager->SavePersistentLayout();
    Classic=!Classic;
    if(!Config.IsEmpty())GConfig->SetBool(TEXT("OdysseyDNA"),TEXT("ClassicLayout"),Classic,Config);
    Rebuild(false);
}
void SOdysseyToolboxWorkspace::ResetLayout()
{
    Rebuild(true);
}
void SOdysseyToolboxWorkspace::Rebuild(bool Reset)
{
    Manager->SetOnPersistLayout(FTabManager::FOnPersistLayout());
    for(int32 I=0;I<Count;++I)Close(I);
    ChildSlot[SNullWidget::NullWidget];Manager->CloseAllAreas();
    // Slate retains weak spawner references to closed tabs. A caller may still
    // hold one while resetting, so discard those entries before restoring.
    for(int32 I=0;I<Count;++I)
    {
        Manager->UnregisterTabSpawner(TabId(I));
        RegisterTool(I);
    }
    Restore(Reset);
    Manager->SavePersistentLayout();
}
