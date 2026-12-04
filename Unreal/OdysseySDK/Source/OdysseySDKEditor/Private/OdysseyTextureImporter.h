// Odyssey Unreal adapter: OdysseyTextureImporter.h
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#pragma once
#include "CoreMinimal.h"
#include "OdysseyTypes.h"
class UTexture2D;
DECLARE_DELEGATE_TwoParams(FOdysseyTextureImported, UTexture2D*, const FString&);

class FOdysseyTextureImporter
{
public:
    /** Converts through the SDK, then creates a new unsaved texture asset; reports completion on the game thread. */
    static void Import(const FString& SourceFile, FOdysseyTextureImported Callback);
};
