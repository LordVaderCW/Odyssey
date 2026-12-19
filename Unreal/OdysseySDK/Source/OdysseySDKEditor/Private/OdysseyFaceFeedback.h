#pragma once
#include "CoreMinimal.h"
#include "Dom/JsonObject.h"
#include "Serialization/JsonSerializer.h"
#include "Interfaces/IPluginManager.h"
/** Final expression controls after speech, content packs and regional-loop composition, before RigLogic. */
struct FOdysseyFaceFeedback
{
    static FString Write(const FString& Session,const FString& Stream,int64 Sequence,double EngineSeconds,double PlaybackSeconds,
        const FString& Character,const FString& Pose,const TMap<FName,float>& Controls,bool ShowSubtitles=true,double SubtitleRevision=0)
    {
        if(Session.IsEmpty()||Controls.IsEmpty()||Controls.Num()>512)return FString();
        auto Root=MakeShared<FJsonObject>();Root->SetStringField(TEXT("Format"),TEXT("odyssey.face-feedback"));Root->SetNumberField(TEXT("Version"),1);
        Root->SetStringField(TEXT("Session"),Session);Root->SetStringField(TEXT("Stream"),Stream);Root->SetNumberField(TEXT("Sequence"),Sequence);
        Root->SetNumberField(TEXT("EngineSeconds"),EngineSeconds);Root->SetNumberField(TEXT("PlaybackSeconds"),PlaybackSeconds);
        Root->SetStringField(TEXT("Character"),Character);Root->SetStringField(TEXT("Pose"),Pose);auto Values=MakeShared<FJsonObject>();
        Root->SetBoolField(TEXT("ShowSubtitles"),ShowSubtitles);Root->SetNumberField(TEXT("SubtitleRevision"),SubtitleRevision);
        const auto Plugin=IPluginManager::Get().FindPlugin(TEXT("OdysseySDK"));if(Plugin.IsValid())Root->SetStringField(TEXT("PluginVersion"),Plugin->GetDescriptor().VersionName);
        for(const auto& Pair:Controls)if(Pair.Key.ToString().StartsWith(TEXT("CTRL_expressions_"))&&FMath::IsFinite(Pair.Value))Values->SetNumberField(Pair.Key.ToString(),Pair.Value);
        Root->SetObjectField(TEXT("Curves"),Values);FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json.Len()<=65536?Json:FString();
    }
};
