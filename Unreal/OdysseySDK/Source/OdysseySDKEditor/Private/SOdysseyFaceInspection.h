// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "OdysseyFaceInspection.h"
#include "Widgets/SCompoundWidget.h"
#include "Widgets/Input/SComboBox.h"

/** Right-hand display controls; never edits the character asset or authored animation. */
class SOdysseyFaceInspection : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyFaceInspection) {} SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseyFaceInspection> Model,FSimpleDelegate Changed);
    TSharedRef<SWidget> LODControls();
private:
    TSharedPtr<FOdysseyFaceInspection> Inspector;
    FSimpleDelegate OnChanged;
    TArray<TSharedPtr<FString>> Modes,Bones;
    TArray<TSharedPtr<int32>> DetailLevels;
    TSharedPtr<SComboBox<TSharedPtr<FString>>> BoneList;
    void FilterBones(const FText& Text);
    void Apply(const FOdysseyFaceInspectionSettings& Settings);
    void SetColor(FLinearColor Color,bool Wire);
    FReply PickColor(bool Wire);
    TSharedRef<SWidget> ColorButton(const TCHAR* Text,bool Wire);
};
