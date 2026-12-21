// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceSceneSettings.h"
#include "OdysseyCinematicCamera.h"
#include "Serialization/JsonSerializer.h"
namespace
{
    struct FField { const TCHAR* Name; float FOdysseyFaceSceneSettings::*Member; float Min,Max; };
    const FField Fields[]={
        {TEXT("Exposure"),&FOdysseyFaceSceneSettings::Exposure,-6,12},
        {TEXT("KeyLight"),&FOdysseyFaceSceneSettings::KeyLight,0,1000000},
        {TEXT("Ambient"),&FOdysseyFaceSceneSettings::Ambient,0,10000},
        {TEXT("LightYaw"),&FOdysseyFaceSceneSettings::LightYaw,-180,180},
        {TEXT("LightPitch"),&FOdysseyFaceSceneSettings::LightPitch,-90,90},
        {TEXT("Background"),&FOdysseyFaceSceneSettings::Background,0,1},
        {TEXT("FieldOfView"),&FOdysseyFaceSceneSettings::FieldOfView,15,90},
        {TEXT("ViewAngle"),&FOdysseyFaceSceneSettings::ViewAngle,-180,180}};
}
bool FOdysseyFaceSceneSettings::ApplyJson(const FString& Json)
{
    if(Json.Len()>4096)return false;
    TSharedPtr<FJsonObject> Root;
    if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid())return false;
    auto Next=*this;
    for(const auto& Pair:Root->Values)
    {
        if(Pair.Key==TEXT("ShadedLOD")||Pair.Key==TEXT("TargetFPS"))
        {
            double Value;if(!Pair.Value->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value!=FMath::FloorToDouble(Value))return false;
            if(Pair.Key==TEXT("ShadedLOD")){if(Value<0||Value>7)return false;Next.ShadedLOD=static_cast<int32>(Value);}
            else {if(Value!=30&&Value!=60)return false;Next.TargetFPS=static_cast<int32>(Value);}continue;
        }
        if(Pair.Key==TEXT("CinematicBars")){if(Pair.Value->Type!=EJson::Boolean||!Pair.Value->TryGetBool(Next.CinematicBars))return false;continue;}
        if(Pair.Key==TEXT("SafeGrids")){if(Pair.Value->Type!=EJson::Boolean||!Pair.Value->TryGetBool(Next.SafeGrids))return false;continue;}
        if(Pair.Key==TEXT("EnvironmentBackground")){if(!Pair.Value->TryGetBool(Next.EnvironmentBackground))return false;continue;}
        if(Pair.Key==TEXT("EnvironmentValues")){if(!Pair.Value->TryGetBool(Next.EnvironmentValues))return false;continue;}
        if(Pair.Key==TEXT("Environment"))
        {
            FString Value;if(!Pair.Value->TryGetString(Value))return false;
            const TArray<FString> Names={TEXT("Manual"),TEXT("Studio"),TEXT("Split"),TEXT("Fireside"),TEXT("Moonlight"),TEXT("Tungsten"),TEXT("Portrait"),TEXT("RedLantern"),TEXT("TextureBooth")};
            if(!Names.Contains(Value))return false;Next.Environment=Value;continue;
        }
        if(Pair.Key==TEXT("CameraPreset"))
        {
            FString Value;
            if(!Pair.Value->TryGetString(Value)||(Value!=TEXT("Speech")&&Value!=TEXT("Full head")&&!OdysseyCinematicCamera::Find(Value)))return false;
            Next.CameraPreset=Value;continue;
        }
        bool Found=false;
        for(const auto& Field:Fields)if(Pair.Key==Field.Name)
        {
            double Value;
            if(Pair.Value->Type!=EJson::Number||!Pair.Value->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value<Field.Min||Value>Field.Max)return false;
            Next.*Field.Member=static_cast<float>(Value);Found=true;break;
        }
        if(!Found)return false;
    }
    *this=Next;return true;
}
FString FOdysseyFaceSceneSettings::ToJson() const
{
    auto Root=MakeShared<FJsonObject>();
    Root->SetBoolField(TEXT("CinematicBars"),CinematicBars);Root->SetBoolField(TEXT("SafeGrids"),SafeGrids);
    Root->SetStringField(TEXT("CameraPreset"),CameraPreset);
    Root->SetStringField(TEXT("Environment"),Environment);Root->SetBoolField(TEXT("EnvironmentBackground"),EnvironmentBackground);
    Root->SetBoolField(TEXT("EnvironmentValues"),EnvironmentValues);
    Root->SetNumberField(TEXT("ShadedLOD"),ShadedLOD);Root->SetNumberField(TEXT("TargetFPS"),TargetFPS);
    for(const auto& Field:Fields)Root->SetNumberField(Field.Name,this->*Field.Member);
    FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
}
