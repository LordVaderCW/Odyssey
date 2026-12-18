// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
class FOdysseyFaceAppearance;
class FDeferredCleanupSlateBrush;
/** Appearance controls for native preset assets and non-destructive preview proportions. */
class SOdysseyFaceAppearance : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyFaceAppearance) {} SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseyFaceAppearance> Model,TFunction<void(const FString&)> ChangeHead,FSimpleDelegate Changed);
    static TSharedPtr<FDeferredCleanupSlateBrush> LoadThumbnail(const FString& Path,bool Body=false);
    static TSharedRef<SWidget> MaterialControls(TSharedRef<FOdysseyFaceAppearance> Model,bool Skin,FSimpleDelegate Changed,FSimpleDelegate Save);
private:
    TSharedPtr<FOdysseyFaceAppearance> Appearance;
    TArray<TSharedPtr<FString>> Faces,Hairs,Skins;
    TMap<FString,TSharedPtr<FDeferredCleanupSlateBrush>> Thumbnails;
    TSharedRef<SWidget> PreviewRow(const FString& Path);
    TSharedRef<SWidget> Choice(const FString& Label,TArray<TSharedPtr<FString>>& Options,TFunction<FString()> Current,TFunction<void(const FString&)> Select);
};
