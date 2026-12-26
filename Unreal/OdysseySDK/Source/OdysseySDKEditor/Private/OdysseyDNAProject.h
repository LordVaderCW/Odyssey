// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/StrongObjectPtr.h"
#include "OdysseyDNAAssets.h"
class FJsonObject;

/** Optional authoring document. Curves are embedded; native Unreal assets remain references.
 * Unknown JSON fields are accepted for forward-compatible integrations, but versions and
 * known settings are validated before replacing a live workspace. */
struct FOdysseyDNAProject
{
    FOdysseyDNAProject();
    FString Name,Appearance,Scene,Inspection,CharacterAsset,AnimationPath,LightingPreset;
    FString UnrealProject,SourceAudio,SourceCurves;
    TStrongObjectPtr<UOdysseyDNAExpressionProfile> Expression,Recording;
    double Position=0,ExpressionTime=0,RecordingTime=0;
    bool PreviewAnimation=false,ShowSubtitles=true;
    TSharedPtr<FJsonObject> Workspace;
    static bool Load(const FString& File,TSharedPtr<FOdysseyDNAProject>& Out,FString& Error);
    bool Save(const FString& File,FString& Error) const;
    bool Validate(FString& Error) const;
};
