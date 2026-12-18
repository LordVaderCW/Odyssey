// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
class FOdysseyFaceAppearance;
class FDeferredCleanupSlateBrush;
class SOdysseyFaceDetails:public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyFaceDetails){} SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseyFaceAppearance> Model,bool Skin,FSimpleDelegate Changed,FSimpleDelegate Save);
private:
    TArray<TSharedPtr<FString>> Options[6];
    TMap<FString,TSharedPtr<FDeferredCleanupSlateBrush>> Thumbnails;
    TSharedRef<SWidget> GroomRow(const FString& Path);
};
