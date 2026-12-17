// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "OdysseyFaceSceneSettings.h"
/** Named lighting overrides over installed Epic environments; cameras and LODs are never recalled. */
class FOdysseyLightingPresets
{
public:
    TMap<FString,FOdysseyFaceSceneSettings> Items;
    bool Parse(const FString& Json);
    FString ToJson() const;
    bool Save(const FString& Path,const FString& Name,const FOdysseyFaceSceneSettings& Settings);
    static void CopyLighting(const FOdysseyFaceSceneSettings& From,FOdysseyFaceSceneSettings& To);
};
