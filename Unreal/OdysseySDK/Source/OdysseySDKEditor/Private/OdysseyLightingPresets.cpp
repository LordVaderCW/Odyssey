// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyLightingPresets.h"
#include "Serialization/JsonSerializer.h"
#include "Misc/FileHelper.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
void FOdysseyLightingPresets::CopyLighting(const FOdysseyFaceSceneSettings& From,FOdysseyFaceSceneSettings& To)
{
    To.Environment=From.Environment;To.EnvironmentBackground=From.EnvironmentBackground;
    To.EnvironmentValues=true;
    To.Exposure=From.Exposure;To.KeyLight=From.KeyLight;To.Ambient=From.Ambient;To.Background=From.Background;
    To.LightYaw=From.LightYaw;To.LightPitch=From.LightPitch;
}
bool FOdysseyLightingPresets::Parse(const FString& Json)
{
    if(Json.Len()>262144)return false;
    TSharedPtr<FJsonObject> Root;if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid()||Root->Values.Num()>100)return false;
    TMap<FString,FOdysseyFaceSceneSettings> Next;
    for(const auto& Pair:Root->Values)
    {
        const TSharedPtr<FJsonObject>* Object=nullptr;
        if(Pair.Key.TrimStartAndEnd().IsEmpty()||Pair.Key.Len()>64||!Pair.Value->TryGetObject(Object)||!Object||!Object->IsValid())return false;
        FString Text;FJsonSerializer::Serialize(Object->ToSharedRef(),TJsonWriterFactory<>::Create(&Text));
        FOdysseyFaceSceneSettings Value;if(!Value.ApplyJson(Text))return false;Next.Add(Pair.Key,Value);
    }
    Items=MoveTemp(Next);return true;
}
FString FOdysseyLightingPresets::ToJson() const
{
    auto Root=MakeShared<FJsonObject>();
    for(const auto& Pair:Items)
    {
        FOdysseyFaceSceneSettings OnlyLighting;CopyLighting(Pair.Value,OnlyLighting);
        TSharedPtr<FJsonObject> Object;FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(OnlyLighting.ToJson()),Object);
        for(const TCHAR* Key:{TEXT("CameraPreset"),TEXT("ShadedLOD"),TEXT("TargetFPS"),TEXT("FieldOfView"),TEXT("ViewAngle")})Object->RemoveField(Key);
        Root->SetObjectField(Pair.Key,Object);
    }
    FString Text;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Text));return Text;
}
bool FOdysseyLightingPresets::Save(const FString& Path,const FString& Name,const FOdysseyFaceSceneSettings& Settings)
{
    const FString Trimmed=Name.TrimStartAndEnd();if(Trimmed.IsEmpty()||Trimmed.Len()>64||(!Items.Contains(Trimmed)&&Items.Num()>=100))return false;
    auto Candidate=*this;Candidate.Items.Add(Trimmed,Settings);FOdysseyLightingPresets Validate;
    const FString Text=Candidate.ToJson();if(!Validate.Parse(Text))return false;
    IFileManager::Get().MakeDirectory(*FPaths::GetPath(Path),true);
    const FString Temp=Path+TEXT(".tmp");
    if(!FFileHelper::SaveStringToFile(Text,*Temp)||!IFileManager::Get().Move(*Path,*Temp,true,true))return false;
    *this=MoveTemp(Candidate);return true;
}
