// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
class UAnimSequence;
class USkeleton;
/** Standard CurveTable CSV import; Unreal owns creation and serialization of its native assets. */
namespace OdysseyFacialAnimationImport
{
    /** Validates CSV before changing a sequence; samples use seconds, values are normalized FDS controls. */
    bool Populate(UAnimSequence* Sequence, USkeleton* Skeleton, const FString& Csv, FString& Error);
    /** Creates new AnimationSequence and CurveTable assets; optionally imports a matching WAV. Never overwrites assets. */
    bool Import(const FString& CsvFile, USkeleton* Skeleton, const FString& Destination, const FString& AudioFile, FString& Result, FString* AnimationPath=nullptr);
    /** Opens the standard file picker; uses a face mesh or skeleton selected in the Content Browser. */
    void ShowDialog();
}
