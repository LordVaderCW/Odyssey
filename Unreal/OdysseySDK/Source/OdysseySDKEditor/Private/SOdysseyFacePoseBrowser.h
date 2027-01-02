// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
#include "Widgets/Views/STreeView.h"
#include "OdysseyFacePoseLibrary.h"
/** Tabbed pose libraries; editing controls can be hosted separately from selection. */
class SOdysseyFacePoseBrowser : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyFacePoseBrowser):_Loops(false){} SLATE_ARGUMENT(bool,Loops) SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseyFacePoseLibrary> Library,TFunction<double()> Playhead,FSimpleDelegate Changed);
    void Refresh();
    TSharedRef<SWidget> SelectionControls();
    /** Builds controls for the animation-editing section using this browser's shared model. */
    TSharedRef<SWidget> EditingControls();
    TSharedRef<SWidget> PlaybackControls(TAttribute<FText> FollowLabel);
    TSharedRef<SWidget> MotionControls(FOnClicked ChooseLoop);
    TSharedRef<SWidget> BlendingControls();
    TSharedRef<SWidget> RegionalBlendingControls();
    TSharedRef<SWidget> CurveControls();
private:
    using FEntry=TSharedPtr<FOdysseyFacePoseEntry>;
    TSharedPtr<FOdysseyFacePoseLibrary> Model;
    TArray<TSharedPtr<STreeView<FEntry>>> Trees;
    FString Filter,CustomName;
    bool Loops=false;
    TArray<FEntry> Standard,Packs,Custom;
    int32 SelectedLibrary=0;
    TArray<TSharedPtr<FString>> BlendModes,InterpolationModes;
    TFunction<double()> Seconds;
    FSimpleDelegate OnChanged;
    TSharedRef<SWidget> Tree(const TCHAR* Label,TArray<FEntry>* Roots,const TCHAR* EmptyHint);
    void Select(FEntry Entry,ESelectInfo::Type);
};
