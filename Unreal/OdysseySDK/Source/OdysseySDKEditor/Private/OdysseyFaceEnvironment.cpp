// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceEnvironment.h"
#include "PreviewScene.h"
#include "Engine/LevelStreamingDynamic.h"
#include "Engine/Level.h"
#include "Engine/World.h"
#include "Components/LightComponent.h"
#include "Components/DirectionalLightComponent.h"
#include "Components/SkyLightComponent.h"
#include "Engine/PostProcessVolume.h"
#include "Engine/TextureCube.h"
bool FOdysseyFaceEnvironment::PrepareAmbient(FPreviewScene& Scene)
{
    if(!Scene.SkyLight)return false;
    if(!Scene.SkyLight->Cubemap)
        Scene.SetSkyCubemap(LoadObject<UTextureCube>(nullptr,TEXT("/Engine/EngineResources/GrayTextureCube.GrayTextureCube")));
    return Scene.SkyLight->Cubemap!=nullptr;
}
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
    Scene.GetWorld()->FlushLevelStreaming(EFlushLevelStreamingType::Full);Active=Name;
    if(Name!=TEXT("Manual")&&!Lighting.Contains(Name))Inspect(Name);
    return true;
}
void FOdysseyFaceEnvironment::Inspect(const FString& Name)
{
    FLighting Entry;Entry.Defaults.Environment=Name;Entry.Defaults.KeyLight=0;Entry.Defaults.Ambient=0;
    int32 BestScore=-1;
    for(const FString& Part:{Name,FString(TEXT("L_BaseEnvironment")),FString(TEXT("L_PostProcessing"))})
    {
        auto* Stream=Levels.Find(Part);auto* Level=Stream&&Stream->IsValid()?Stream->Get()->GetLoadedLevel():nullptr;if(!Level)continue;
        for(AActor* Actor:Level->Actors)if(Actor)
        {
            TArray<ULightComponent*> Lights;Actor->GetComponents(Lights,true);
            for(auto* Light:Lights)if(Light&&Light->IsVisible())
            {
                if(!OriginalLights.Contains(Light))OriginalLights.Add(Light,TPair<float,FRotator>(Light->Intensity,Light->GetComponentRotation()));
                const auto& Original=OriginalLights[Light];
                const FString Label=Actor->GetActorLabel()+Light->GetName();
                const int32 Score=(Part==Name?10:0)+(Label.Contains(TEXT("Key"))?4:0)+(Light->IsA<UDirectionalLightComponent>()?2:0);
                if(Score>BestScore||(Score==BestScore&&Light->Intensity>Entry.Defaults.KeyLight))
                {BestScore=Score;Entry.Key=Light;Entry.Defaults.KeyLight=Original.Key;auto Rotation=Original.Value;Entry.Defaults.LightYaw=Rotation.Yaw;Entry.Defaults.LightPitch=Rotation.Pitch;}
            }
            TArray<USkyLightComponent*> Skies;Actor->GetComponents(Skies,true);
            for(auto* Sky:Skies)if(Sky&&Sky->IsVisible()&&(!Entry.Sky.IsValid()||Part==Name)){if(!OriginalSkies.Contains(Sky))OriginalSkies.Add(Sky,Sky->Intensity);Entry.Sky=Sky;Entry.Defaults.Ambient=OriginalSkies[Sky];}
            if(auto* Post=Cast<APostProcessVolume>(Actor))
            {
                const auto& P=Post->Settings;
                if(P.bOverride_AutoExposureBias)Entry.Defaults.Exposure=FMath::Clamp(-P.AutoExposureBias,-6.f,12.f);
                if(P.bOverride_AutoExposureMinBrightness&&P.bOverride_AutoExposureMaxBrightness&&P.AutoExposureMinBrightness==P.AutoExposureMaxBrightness)
                    Entry.Defaults.Exposure=FMath::Clamp(P.AutoExposureMinBrightness,-6.f,12.f);
            }
        }
    }
    Lighting.Add(Name,Entry);
}
bool FOdysseyFaceEnvironment::Select(FPreviewScene& Scene,FOdysseyFaceSceneSettings& Settings)
{
    if(!Apply(Scene,Settings.Environment,Settings.EnvironmentBackground))return false;
    const auto* Entry=Lighting.Find(Settings.Environment);
    const FOdysseyFaceSceneSettings Defaults=Entry?Entry->Defaults:FOdysseyFaceSceneSettings();
    Settings.KeyLight=Defaults.KeyLight;Settings.Ambient=Defaults.Ambient;Settings.Exposure=Defaults.Exposure;
    Settings.LightYaw=Defaults.LightYaw;Settings.LightPitch=Defaults.LightPitch;Settings.Background=Defaults.Background;
    Settings.EnvironmentValues=true;
    return true;
}
void FOdysseyFaceEnvironment::Update(const FOdysseyFaceSceneSettings& Settings)
{
    if(auto* Entry=Lighting.Find(Active))
    {
        if(auto* Key=Entry->Key.Get()){Key->SetIntensity(Settings.KeyLight);auto R=Key->GetComponentRotation();R.Yaw=Settings.LightYaw;R.Pitch=Settings.LightPitch;Key->SetWorldRotation(R);}
        if(auto* Sky=Entry->Sky.Get())Sky->SetIntensity(Settings.Ambient);
    }
}
FString FOdysseyFaceEnvironment::KeyDescription() const
{
    const auto* Entry=Lighting.Find(Active);const auto* Key=Entry?Entry->Key.Get():nullptr;
    return Key?FString::Printf(TEXT("Key: %s / %s. Intensity uses this light's native units."),*Key->GetOwner()->GetActorLabel(),*Key->GetName()):TEXT("Manual directional light. Background sets the clear colour when the environment background is off.");
}
bool FOdysseyFaceEnvironment::HasSky() const
{const auto* Entry=Lighting.Find(Active);return Entry&&Entry->Sky.IsValid();}
float FOdysseyFaceEnvironment::KeyIntensity() const
{const auto* Entry=Lighting.Find(Active);return Entry&&Entry->Key.IsValid()?Entry->Key->Intensity:0.f;}
