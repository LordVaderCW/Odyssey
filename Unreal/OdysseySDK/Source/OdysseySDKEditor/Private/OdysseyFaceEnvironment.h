// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/WeakObjectPtr.h"
#include "OdysseyFaceSceneSettings.h"
class FPreviewScene;
class ULevelStreamingDynamic;
class ULightComponent;
class USkyLightComponent;
/** Streams Epic's actual lighting/background maps into this transient preview world. */
class FOdysseyFaceEnvironment
{
    TMap<FString,TWeakObjectPtr<ULevelStreamingDynamic>> Levels;
    ULevelStreamingDynamic* Load(FPreviewScene& Scene,const FString& Name);
    struct FLighting
    {
        TWeakObjectPtr<ULightComponent> Key;
        TWeakObjectPtr<USkyLightComponent> Sky;
        FOdysseyFaceSceneSettings Defaults;
    };
    TMap<FString,FLighting> Lighting;
    TMap<TWeakObjectPtr<ULightComponent>,TPair<float,FRotator>> OriginalLights;
    TMap<TWeakObjectPtr<USkyLightComponent>,float> OriginalSkies;
    void Inspect(const FString& Name);
public:
    /** Give the manual/fallback skylight an actual neutral light source. */
    static bool PrepareAmbient(FPreviewScene& Scene);
    FString Active=TEXT("Manual");
    bool Apply(FPreviewScene& Scene,const FString& Name,bool Background);
    bool Select(FPreviewScene& Scene,FOdysseyFaceSceneSettings& Settings);
    void Update(const FOdysseyFaceSceneSettings& Settings);
    FString KeyDescription() const;
    bool HasSky() const;
    float KeyIntensity() const;
};
