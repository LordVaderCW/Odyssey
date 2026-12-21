// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "SOdysseyToolboxWorkspace.h"
#include "Framework/Docking/LayoutService.h"
#include "Widgets/SNullWidget.h"
#include "Widgets/Docking/SDockTab.h"
#include "Widgets/Layout/SBox.h"

const TCHAR* SOdysseyToolboxWorkspace::Label(int32 Index)
{
    static const TCHAR* Names[]={TEXT("Character Design"),TEXT("Lighting & Camera Control"),TEXT("Animation Suite"),TEXT("Expression Control"),TEXT("Shaded Viewport"),TEXT("Inspection Viewport")};
    return Index>=0&&Index<Count?Names[Index]:TEXT("Toolbox");
}
FName SOdysseyToolboxWorkspace::TabId(int32 Index)
{
    static const FName Names[]={TEXT("OdysseyDNA.CharacterDesign"),TEXT("OdysseyDNA.LightingCamera"),TEXT("OdysseyDNA.Animation"),TEXT("OdysseyDNA.Expression"),TEXT("OdysseyDNA.ShadedViewport"),TEXT("OdysseyDNA.InspectionViewport")};
    return Index>=0&&Index<Count?Names[Index]:NAME_None;
}
TSharedRef<FTabManager::FLayout> SOdysseyToolboxWorkspace::DefaultLayout()
{
    return FTabManager::NewLayout(TEXT("OdysseyDNA_Workspace_v2"))->AddArea(
        FTabManager::NewPrimaryArea()->SetOrientation(Orient_Horizontal)
        ->Split(FTabManager::NewStack()->SetSizeCoefficient(.24f)->SetHideTabWell(false)
            ->AddTab(TabId(Character),ETabState::ClosedTab)->AddTab(TabId(Lighting),ETabState::ClosedTab)
            ->AddTab(TabId(Animation),ETabState::OpenedTab)->AddTab(TabId(Expression),ETabState::ClosedTab)
            ->SetForegroundTab(TabId(Animation)))
        ->Split(FTabManager::NewStack()->SetSizeCoefficient(.38f)->SetHideTabWell(false)->AddTab(TabId(Shaded),ETabState::OpenedTab))
        ->Split(FTabManager::NewStack()->SetSizeCoefficient(.38f)->SetHideTabWell(false)->AddTab(TabId(Inspection),ETabState::OpenedTab)));
}
void SOdysseyToolboxWorkspace::Construct(const FArguments&,TSharedRef<SDockTab> Owner,const TArray<TSharedRef<SWidget>>& Bodies,const FString& LayoutConfig)
{
    OwnerTab=Owner;Config=LayoutConfig;Manager=FGlobalTabmanager::Get()->NewTabManager(Owner);
    for(int32 I=0;I<Count;++I)
    {
        Hosts[I]=SNew(SBox);
        Manager->RegisterTabSpawner(TabId(I),FOnSpawnTab::CreateSP(this,&SOdysseyToolboxWorkspace::Spawn,I))
            .SetDisplayName(FText::FromString(Label(I))).SetTooltipText(FText::FromString(TEXT("Drag this tab to float or dock its toolbox.")));
    }
    SetBodies(Bodies);
    Manager->SetOnPersistLayout(FTabManager::FOnPersistLayout::CreateLambda([Path=Config](const TSharedRef<FTabManager::FLayout>& Layout)
    {if(!Path.IsEmpty())FLayoutSaveRestore::SaveToConfig(Path,Layout);}));
    const auto Layout=Config.IsEmpty()?DefaultLayout():FLayoutSaveRestore::LoadFromConfig(Config,DefaultLayout());
    auto Restored=Manager->RestoreFrom(Layout,Owner->GetParentWindow());
    ChildSlot[Restored.IsValid()?Restored.ToSharedRef():SNullWidget::NullWidget];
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
    return SNew(SDockTab).TabRole(ETabRole::PanelTab).Label(FText::FromString(Label(Index)))[Hosts[Index].ToSharedRef()];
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
void SOdysseyToolboxWorkspace::ResetLayout()
{
    Manager->SetOnPersistLayout(FTabManager::FOnPersistLayout());
    for(int32 I=0;I<Count;++I)Close(I);
    ChildSlot[SNullWidget::NullWidget];Manager->CloseAllAreas();
    // Slate retains weak spawner references to closed tabs. A caller may still
    // hold one while resetting, so discard those entries before restoring.
    for(int32 I=0;I<Count;++I)
    {
        Manager->UnregisterTabSpawner(TabId(I));
        Manager->RegisterTabSpawner(TabId(I),FOnSpawnTab::CreateSP(this,&SOdysseyToolboxWorkspace::Spawn,I))
            .SetDisplayName(FText::FromString(Label(I))).SetTooltipText(FText::FromString(TEXT("Drag this tab to float or dock its toolbox.")));
    }
    auto Owner=OwnerTab.Pin();auto Restored=Manager->RestoreFrom(DefaultLayout(),Owner?Owner->GetParentWindow():nullptr);
    ChildSlot[Restored.IsValid()?Restored.ToSharedRef():SNullWidget::NullWidget];
    Manager->SetOnPersistLayout(FTabManager::FOnPersistLayout::CreateLambda([Path=Config](const TSharedRef<FTabManager::FLayout>& Layout)
    {if(!Path.IsEmpty())FLayoutSaveRestore::SaveToConfig(Path,Layout);}));
    Manager->SavePersistentLayout();
}
