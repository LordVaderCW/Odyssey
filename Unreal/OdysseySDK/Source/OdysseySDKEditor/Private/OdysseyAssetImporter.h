// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
#pragma once
#include "CoreMinimal.h"

DECLARE_DELEGATE_TwoParams(FOdysseyAssetsImported, const TArray<UObject*>&, const FString&);

/** Imports SDK-prepared assets into new project folders. Game source files are read only. */
class FOdysseyAssetImporter
{
public:
    /** Resolves Content Browser virtual paths or mounted package folders; rejects non-content locations. */
    static bool ResolveDestination(const FString& Input, FString& PackagePath);
    /** Exports a resource through the active SDK session, then creates unsaved Unreal assets. Kind is model or texture. */
    static void ImportResource(const FString& Resource, const FString& Kind, const FString& Destination, FOdysseyAssetsImported Callback);
    /** Imports a local glTF/PNG directly, or converts TPC/TGA/JPG through the SDK before importing. */
    static void ImportLocalFile(const FString& File, const FString& Destination, FOdysseyAssetsImported Callback);
    /** Imports glTF/PNG asynchronously into a unique child of Destination. Completes on the editor ticker without saving assets. */
    static void ImportPrepared(const FString& File, const FString& Destination, FOdysseyAssetsImported Callback);
};
