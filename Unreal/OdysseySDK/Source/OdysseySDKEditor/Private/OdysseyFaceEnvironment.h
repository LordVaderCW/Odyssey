// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
class FPreviewScene;
class ULevelStreamingDynamic;
/** Streams Epic's actual lighting/background maps into this transient preview world. */
class FOdysseyFaceEnvironment
{
    TMap<FString,TWeakObjectPtr<ULevelStreamingDynamic>> Levels;
    ULevelStreamingDynamic* Load(FPreviewScene& Scene,const FString& Name);
public:
    FString Active=TEXT("Manual");
    bool Apply(FPreviewScene& Scene,const FString& Name,bool Background);
};
