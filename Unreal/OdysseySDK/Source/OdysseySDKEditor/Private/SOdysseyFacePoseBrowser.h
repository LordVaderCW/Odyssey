// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
#include "Widgets/Views/STreeView.h"
#include "OdysseyFacePoseLibrary.h"
/** Three independently scrollable trees with non-destructive pose audition. */
class SOdysseyFacePoseBrowser : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyFacePoseBrowser){}SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseyFacePoseLibrary> Library,TFunction<double()> Playhead,FSimpleDelegate Changed);
    void Refresh();
private:
    using FEntry=TSharedPtr<FOdysseyFacePoseEntry>;
    TSharedPtr<FOdysseyFacePoseLibrary> Model;
    TArray<TSharedPtr<STreeView<FEntry>>> Trees;
    FString Filter,CustomName;
    TFunction<double()> Seconds;
    FSimpleDelegate OnChanged;
    TSharedRef<SWidget> Tree(const TCHAR* Label,TArray<FEntry>* Roots,const TCHAR* EmptyHint);
    void Select(FEntry Entry,ESelectInfo::Type);
};
