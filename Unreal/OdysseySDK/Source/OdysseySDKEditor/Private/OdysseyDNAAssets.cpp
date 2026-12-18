// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyDNAAssets.h"
#include "OdysseyFacePoseLibrary.h"
#include "OdysseyFaceAppearance.h"
#include "OdysseySpeechBlend.h"
#include "MetaHumanCharacter.h"
#include "MetaHumanCharacterEditorSubsystem.h"
#include "AssetToolsModule.h"
#include "IAssetTools.h"
#include "ObjectTools.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "Misc/PackageName.h"
#include "Misc/Paths.h"
#include "HAL/FileManager.h"
#include "UObject/Package.h"
#include "UObject/SavePackage.h"
#include "Serialization/JsonSerializer.h"

namespace
{
    bool Unit(float Value){return FMath::IsFinite(Value)&&Value>=0&&Value<=1;}
    bool ValidLayer(const FOdysseyDNAExpressionLayer& Layer)
    {
        if(!Unit(Layer.Weight)||!FMath::IsFinite(Layer.Duration)||Layer.Duration<0||Layer.Duration>86400||Layer.Curves.Num()>1024)return false;
        int64 Count=0;
        for(const auto& Pair:Layer.Curves)
        {
            if(!Pair.Key.ToString().StartsWith(TEXT("CTRL_expressions_")))return false;
            float Previous=-1;
            for(const auto& Key:Pair.Value.GetConstRefOfKeys())
            {
                if(++Count>2000000||!FMath::IsFinite(Key.Time)||Key.Time<0||Key.Time<Previous||Key.Time>86400||!FMath::IsFinite(Key.Value)||!FMath::IsFinite(Key.ArriveTangent)||!FMath::IsFinite(Key.LeaveTangent)||!FMath::IsFinite(Key.ArriveTangentWeight)||!FMath::IsFinite(Key.LeaveTangentWeight))return false;
                Previous=Key.Time;
            }
        }
        return true;
    }
    bool SaveAsset(UObject* Asset,FString& Status)
    {
        auto* Package=Asset->GetOutermost();const FString File=FPackageName::LongPackageNameToFilename(Package->GetName(),FPackageName::GetAssetPackageExtension());
        IFileManager::Get().MakeDirectory(*FPaths::GetPath(File),true);
        FSavePackageArgs Args;Args.TopLevelFlags=RF_Public|RF_Standalone;Args.SaveFlags=SAVE_NoError;
        if(!UPackage::SavePackage(Package,Asset,*File,Args)){Status=TEXT("Could not save asset: ")+File;Asset->ClearFlags(RF_Public|RF_Standalone);return false;}
        FAssetRegistryModule::AssetCreated(Asset);Package->SetDirtyFlag(false);Status=TEXT("Saved ")+Asset->GetPathName();return true;
    }
    template<class T> T* NewAsset(const FString& Folder,const FString& Name)
    {
        FString Package,AssetName;
        FModuleManager::LoadModuleChecked<FAssetToolsModule>(TEXT("AssetTools")).Get().CreateUniqueAssetName(Folder/ObjectTools::SanitizeObjectName(Name),TEXT(""),Package,AssetName);
        return NewObject<T>(CreatePackage(*Package),*AssetName,RF_Public|RF_Standalone);
    }
    void CollectReferences(const TSharedPtr<FJsonValue>& Value,TArray<TSoftObjectPtr<UObject>>& References)
    {
        if(Value->Type==EJson::String){const FString Path=Value->AsString();if(Path.StartsWith(TEXT("/"))&&FPackageName::IsValidObjectPath(Path))References.AddUnique(TSoftObjectPtr<UObject>(FSoftObjectPath(Path)));}
        else if(Value->Type==EJson::Array)for(const auto& Item:Value->AsArray())CollectReferences(Item,References);
        else if(Value->Type==EJson::Object)for(const auto& Pair:Value->AsObject()->Values)CollectReferences(Pair.Value,References);
    }
}
void UOdysseyDNAExpressionProfile::Capture(const FOdysseyFacePoseLibrary& P,const FOdysseySpeechBlend& Speech,bool Blinks)
{
    Expression.Name=P.ActiveName;Expression.Curves=P.Curves;Expression.Duration=P.ExpressionDuration;Expression.Weight=P.Intensity;
    Regions.Empty();for(const auto& Pair:P.Regions){auto& Layer=Regions.Add(Pair.Key);Layer.Name=Pair.Value.Name;Layer.SourcePath=Pair.Value.Path;Layer.Curves=Pair.Value.Curves;Layer.Duration=Pair.Value.Duration;Layer.Weight=Pair.Value.Weight;}
    AnimatedBlinks=P.AnimatedBlinks;HeadMotion=TSoftObjectPtr<UAnimSequence>(FSoftObjectPath(P.HeadMotion.Path));HeadName=P.HeadMotion.Name;
    HeadWeight=P.HeadWeight;HeadEnabled=P.HeadEnabled;AutoHeadMotion=P.AutoHeadMotion;BlendMode=int32(P.BlendMode);
    ProtectSpeech=P.ProtectSpeech;SpeechProtection=P.SpeechProtection;FollowSpeech=P.FollowSpeech;Loop=P.Loop;OriginalInterpolation=P.OriginalInterpolation;DefaultBlinks=Blinks;
    KeyInterpolation=P.KeyInterpolation.ToJson();SpeechTransitions=Speech.ToJson();
}
bool UOdysseyDNAExpressionProfile::Apply(FOdysseyFacePoseLibrary& P,FOdysseySpeechBlend& Speech,double Seconds,FString& Error) const
{
    FOdysseySpeechBlend Keys,Transitions;
    if(Version!=1||!ValidLayer(Expression)||Regions.Num()!=4||!Unit(HeadWeight)||!Unit(SpeechProtection)||BlendMode<0||BlendMode>2||!Keys.ApplyJson(KeyInterpolation)||!Transitions.ApplyJson(SpeechTransitions))
    {Error=TEXT("Invalid expression profile; current expression is unchanged.");return false;}
    for(const auto& Pair:Regions)if(!P.Regions.Contains(Pair.Key)||!ValidLayer(Pair.Value)){Error=TEXT("Invalid regional expression layer.");return false;}
    FOdysseyHeadMotion NextHead;
    if(!HeadMotion.IsNull()&&!NextHead.Load(HeadMotion.ToSoftObjectPath().ToString(),HeadName)){Error=TEXT("The profile's head animation is missing or incompatible. Current expression is unchanged.");return false;}
    // Validate everything before changing the active preview. Embedded curves retain
    // authored tangents and work without loading the source character or pose asset.
    P.Curves=Expression.Curves;P.ExpressionDuration=Expression.Duration;P.ActiveName=Expression.Name;P.Intensity=Expression.Weight;
    for(const auto& Pair:Regions){auto& Layer=P.Regions.FindChecked(Pair.Key);Layer.Name=Pair.Value.Name;Layer.Path=Pair.Value.SourcePath;Layer.Curves=Pair.Value.Curves;Layer.Duration=Pair.Value.Duration;Layer.Weight=Pair.Value.Weight;}
    P.AnimatedBlinks=AnimatedBlinks;P.HeadMotion=MoveTemp(NextHead);P.HeadWeight=HeadWeight;P.HeadEnabled=HeadEnabled;P.AutoHeadMotion=AutoHeadMotion;
    P.BlendMode=EOdysseyFaceBlendMode(BlendMode);P.ProtectSpeech=ProtectSpeech;P.SpeechProtection=SpeechProtection;P.FollowSpeech=FollowSpeech;P.Loop=Loop;
    P.OriginalInterpolation=OriginalInterpolation;P.KeyInterpolation=Keys;P.DefaultBlinks=DefaultBlinks;Speech=Transitions;
    P.UpdateDuration();P.Seek(FollowSpeech?Seconds:0,Seconds);P.SetPlaying(P.Active,Seconds);P.Status=TEXT("Expression profile: ")+ProfileName;
    Error=P.Status;return true;
}
bool OdysseyDNAAssets::ValidName(const FString& Name,FString& Error)
{
    const FString Trimmed=Name.TrimStartAndEnd();
    if(Trimmed.IsEmpty()||Trimmed.Len()>80||Trimmed.Contains(TEXT("/"))||Trimmed.Contains(TEXT("\\"))||Trimmed.Contains(TEXT(".."))||Trimmed.Contains(TEXT(":")))
    {Error=TEXT("Enter a name (1-80 characters, without paths).");return false;}
    for(TCHAR C:Trimmed)if(C<32){Error=TEXT("Names cannot contain control characters.");return false;}return true;
}
UOdysseyDNAExpressionProfile* OdysseyDNAAssets::SaveExpression(const FString& Name,const FOdysseyFacePoseLibrary& P,const FOdysseySpeechBlend& Speech,bool Blinks,FString& Status)
{
    if(!ValidName(Name,Status))return nullptr;
    auto* Asset=NewAsset<UOdysseyDNAExpressionProfile>(TEXT("/Game/OdysseyDNA/Expressions"),Name.TrimStartAndEnd());Asset->ProfileName=Name.TrimStartAndEnd();Asset->Capture(P,Speech,Blinks);
    return SaveAsset(Asset,Status)?Asset:nullptr;
}
UOdysseyDNACharacter* OdysseyDNAAssets::SaveCharacter(const FString& Name,FOdysseyFaceAppearance& Appearance,FString& Status)
{
    if(!ValidName(Name,Status))return nullptr;
    if(Appearance.Rigging()){Status=TEXT("Wait for character rigging to finish before saving.");return nullptr;}
    auto* Asset=NewAsset<UOdysseyDNACharacter>(TEXT("/Game/OdysseyDNA/Characters"),Name.TrimStartAndEnd());Asset->CharacterName=Name.TrimStartAndEnd();
    // Native character data and the Odyssey appearance live in the same package,
    // so saving cannot leave a half-written character/profile pair.
    if(Appearance.IsNativeCharacter())
    {
        auto* Subsystem=UMetaHumanCharacterEditorSubsystem::Get();
        Subsystem->CommitFaceState(Appearance.Character.Get(),Subsystem->GetFaceState(Appearance.Character.Get()));
        Subsystem->CommitBodyState(Appearance.Character.Get(),Subsystem->GetBodyState(Appearance.Character.Get()));
        auto* Native=DuplicateObject<UMetaHumanCharacter>(Appearance.Character.Get(),Asset->GetOutermost(),*(Asset->GetName()+TEXT("_MetaHuman")));
        Native->ClearFlags(RF_Transient);Native->SetFlags(RF_Public|RF_Standalone);Asset->MetaHuman=Native;
    }
    Asset->Appearance=Appearance.ToJson();TSharedPtr<FJsonObject> Root;
    if(FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Asset->Appearance),Root))
    {
        if(!Asset->MetaHuman.IsNull())Root->SetStringField(TEXT("Head"),Asset->MetaHuman.ToSoftObjectPath().ToString());
        Asset->Appearance.Empty();FJsonSerializer::Serialize(Root.ToSharedRef(),TJsonWriterFactory<>::Create(&Asset->Appearance));
        for(const auto& Pair:Root->Values)CollectReferences(Pair.Value,Asset->Dependencies);
    }
    if(!SaveAsset(Asset,Status))return nullptr;
    if(auto* Native=Asset->MetaHuman.Get())FAssetRegistryModule::AssetCreated(Native);
    return Asset;
}
