// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceEnvironment.h"
#include "PreviewScene.h"
#include "Engine/LevelStreamingDynamic.h"
#include "Engine/Level.h"
#include "Engine/World.h"
ULevelStreamingDynamic* FOdysseyFaceEnvironment::Load(FPreviewScene& Scene,const FString& Name)
{
    if(auto* Found=Levels.Find(Name);Found&&Found->IsValid())return Found->Get();
    const FString Path=TEXT("/MetaHumanCharacter/LightingEnvironments/")+Name+TEXT(".")+Name;
    bool Loaded=false;
    auto* Level=ULevelStreamingDynamic::LoadLevelInstanceBySoftObjectPtr(Scene.GetWorld(),TSoftObjectPtr<UWorld>(FSoftObjectPath(Path)),FTransform::Identity,Loaded,FString(),nullptr,true);
    if(!Loaded||!Level)return nullptr;
    Level->SetShouldBeVisibleInEditor(false);Scene.GetWorld()->FlushLevelStreaming(EFlushLevelStreamingType::Full);
    if(!Level->GetLoadedLevel())return nullptr;
    Level->GetLoadedLevel()->SetLightingScenario(true);Levels.Add(Name,Level);return Level;
}
bool FOdysseyFaceEnvironment::Apply(FPreviewScene& Scene,const FString& Name,bool Background)
{
    if(Name!=TEXT("Manual"))
    {
        if(!Load(Scene,Name)||!Load(Scene,TEXT("L_BaseEnvironment"))||!Load(Scene,TEXT("L_PostProcessing")))return false;
    }
    for(auto& Pair:Levels)if(auto* Level=Pair.Value.Get())
        Level->SetShouldBeVisibleInEditor(Name!=TEXT("Manual")&&(Pair.Key==Name||Pair.Key==TEXT("L_PostProcessing")||(Background&&Pair.Key==TEXT("L_BaseEnvironment"))));
    Scene.GetWorld()->FlushLevelStreaming(EFlushLevelStreamingType::Full);Active=Name;return true;
}
