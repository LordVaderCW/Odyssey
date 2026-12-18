// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
#include "OdysseyCharacterAssembly.h"
class FOdysseyFaceAppearance;
class SVerticalBox;
class SExpandableArea;
class FDeferredCleanupSlateBrush;
class SOdysseyCharacterWardrobe : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyCharacterWardrobe){} SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseyFaceAppearance> InModel,TFunction<bool(const FOdysseyCharacterParts&)> Apply,FSimpleDelegate Fit,FSimpleDelegate Save);
    TSharedRef<SWidget> BodyControls();
    TMap<FString,bool> ExpandedCategories;
    void RestoreCategories(const TMap<FString,bool>& State);
private:
    TSharedPtr<FOdysseyFaceAppearance> Model;
    TFunction<bool(const FOdysseyCharacterParts&)> OnApply;
    FSimpleDelegate OnFit,OnSave;
    TArray<TSharedPtr<FString>> BodyPresets,ClothingAssets;
    TMap<FString,TSharedPtr<FDeferredCleanupSlateBrush>> Thumbnails;
    TSharedRef<SWidget> BodyPresetRow(const FString& Path,bool Skin);
    TMap<FString,TSharedPtr<SVerticalBox>> Rows;
    TMap<FString,TSharedPtr<SExpandableArea>> Areas;
    TMap<FString,FString> SelectedClothing;
    TMap<FString,FText> ClothingLabels;
    uint64 RowsRevision=0;
    bool EditingClothing=false;
    FString Message;
    FText ClothingLabel(const FString& Path);
    void Rebuild();
    void Add(const FString& Category,const FString& Path);
    static FString SelectedAsset();
};
