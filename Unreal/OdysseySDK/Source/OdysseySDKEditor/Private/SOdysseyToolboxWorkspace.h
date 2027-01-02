// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
#include "Framework/Docking/TabManager.h"
class SBox;
class SDockTab;

/** Independent native tool tabs. Content hosts survive character/preview reconstruction. */
class SOdysseyToolboxWorkspace : public SCompoundWidget
{
public:
    enum { Character=0, Lighting=1, Animation=2, Expression=3, GraphManager=4, Takes=5, Tools=6, Viewports=7, Count=8 };
    SLATE_BEGIN_ARGS(SOdysseyToolboxWorkspace){} SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<SDockTab> Owner,const TArray<TSharedRef<SWidget>>& Bodies,const FString& LayoutConfig=GEditorLayoutIni);
    virtual ~SOdysseyToolboxWorkspace();
    void SetBodies(const TArray<TSharedRef<SWidget>>& Bodies);
    TSharedPtr<SDockTab> Open(int32 Index);
    void Close(int32 Index);
    bool IsOpen(int32 Index) const;
    bool IsFloating(int32 Index) const;
    void ResetLayout();
    void SwitchLayout();
    bool IsClassic() const {return Classic;}
    static const TCHAR* LegacyLabel(int32 Index);
    static const TCHAR* Label(int32 Index);
    static FName TabId(int32 Index);
private:
    TSharedPtr<FTabManager> Manager;
    TSharedPtr<SBox> Hosts[Count];
    TWeakPtr<SDockTab> OwnerTab;
    FString Config;
    bool Classic=false;
    TSharedRef<FTabManager::FLayout> DefaultLayout() const;
    void Restore(bool Reset);
    void Rebuild(bool Reset);
    void RegisterTool(int32 Index);
    TSharedRef<SDockTab> Spawn(const FSpawnTabArgs&,int32 Index);
};
