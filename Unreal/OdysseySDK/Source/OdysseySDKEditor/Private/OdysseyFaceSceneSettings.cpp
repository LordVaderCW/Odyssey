// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceSceneSettings.h"
#include "Serialization/JsonSerializer.h"
namespace
{
    struct FField { const TCHAR* Name; float FOdysseyFaceSceneSettings::*Member; float Min,Max; };
    const FField Fields[]={
        {TEXT("Exposure"),&FOdysseyFaceSceneSettings::Exposure,-6,12},
        {TEXT("KeyLight"),&FOdysseyFaceSceneSettings::KeyLight,0,20},
        {TEXT("Ambient"),&FOdysseyFaceSceneSettings::Ambient,0,5},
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
        if(Pair.Key==TEXT("CameraPreset"))
        {
            FString Value;
            if(!Pair.Value->TryGetString(Value)||(Value!=TEXT("Speech")&&Value!=TEXT("Full head")))return false;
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
    Root->SetStringField(TEXT("CameraPreset"),CameraPreset);
    for(const auto& Field:Fields)Root->SetNumberField(Field.Name,this->*Field.Member);
    FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
}
