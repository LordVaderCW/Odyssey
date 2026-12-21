// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "LiveLinkTypes.h"

/** Reads Epic's solved MetaHuman Live Link values; no device is opened automatically. */
class FOdysseyCameraCapture
{
public:
    bool Enabled=false,Ready=false;
    float Blend=1;
    FName Subject;
    FString Status=TEXT("Configure a MetaHuman Video source in Live Link, then select its subject.");
    TSet<FString> Regions;
    TMap<FName,float> Values;
    FOdysseyCameraCapture(){for(const auto& Name:RegionNames())Regions.Add(Name);}
    static TArray<FString> RegionNames(){return {TEXT("Eyes"),TEXT("Eyelids"),TEXT("Brows"),TEXT("Nose"),TEXT("Mouth"),TEXT("Jaw"),TEXT("Cheeks"),TEXT("Ears"),TEXT("Tongue"),TEXT("Other face")};}
    static FString Region(FName Name);
    static TArray<FName> Subjects();
    /** Returns only finite, supported FDS channels from a solved MetaHuman frame. */
    static bool Extract(const FLiveLinkBaseStaticData& Static,const FLiveLinkBaseFrameData& Frame,const TSet<FName>& Supported,TMap<FName,float>& Out);
    void Poll(const TSet<FName>& Supported);
    TMap<FName,float> SelectedValues() const;
    void Apply(TMap<FName,float>& Controls) const;
};
