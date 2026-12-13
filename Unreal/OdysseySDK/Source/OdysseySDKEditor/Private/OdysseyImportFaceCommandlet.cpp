// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyImportFaceCommandlet.h"
#include "OdysseyFacialAnimationImport.h"
#include "Engine/SkeletalMesh.h"
#include "Animation/Skeleton.h"
#include "Misc/Parse.h"
#include "Misc/FileHelper.h"
#include "Engine/CurveTable.h"
#include "Animation/AnimSequence.h"
#include "Animation/AnimData/IAnimationDataModel.h"
#include "Animation/AnimData/CurveIdentifier.h"
#include "Sound/SoundWave.h"
#include "Misc/ConfigCacheIni.h"
#include "Modules/ModuleManager.h"
UOdysseyImportFaceCommandlet::UOdysseyImportFaceCommandlet() { IsClient=false; IsServer=false; IsEditor=true; LogToConsole=true; }
int32 UOdysseyImportFaceCommandlet::Main(const FString& Params)
{
    // Commandlets may run without an audio device. SoundFactory still needs the
    // engine's decoder factories when constructing compressed SoundWave data.
    TArray<FString> AudioModules;
    if(!GConfig->GetArray(TEXT("Audio"),TEXT("AudioInfoModules"),AudioModules,GEngineIni))
        AudioModules={TEXT("OpusAudioDecoder"),TEXT("VorbisAudioDecoder"),TEXT("AdpcmAudioDecoder"),TEXT("BinkAudioDecoder"),TEXT("RadAudioDecoder")};
    for(const FString& Module:AudioModules)
        if(!FModuleManager::Get().LoadModule(*Module)) { UE_LOG(LogTemp,Error,TEXT("Audio decoder module unavailable: %s"),*Module); return 1; }
    FString Curves,Mesh,Output,Audio;
    FString AssetPath;
    if(FParse::Value(*Params,TEXT("Validate="),AssetPath))
    {
        FString Csv; FParse::Value(*Params,TEXT("Curves="),Curves);
        auto* Sequence=LoadObject<UAnimSequence>(nullptr,*AssetPath);
        if(!Sequence || !FFileHelper::LoadFileToString(Csv,*Curves)) return 1;
        auto* Table=NewObject<UCurveTable>(); if(Table->CreateTableFromCSVString(Csv,RCIM_Linear).Num()) return 1;
        int64 Samples=0; float MaximumError=0;
        const auto* Model=Sequence->GetDataModel();
        if(Model->GetFloatCurves().Num()!=Table->GetSimpleCurveRowMap().Num()) return 1;
        for(const auto& Row:Table->GetSimpleCurveRowMap())
        {
            const auto* Curve=Model->FindFloatCurve(FAnimationCurveIdentifier(Row.Key,ERawCurveTrackTypes::RCT_Float)); if(!Curve) return 1;
            for(const auto& Key:Row.Value->GetConstRefOfKeys()) { MaximumError=FMath::Max(MaximumError,FMath::Abs(Curve->FloatCurve.Eval(Key.Time)-Key.Value)); ++Samples; }
        }
        FParse::Value(*Params,TEXT("AudioAsset="),Audio);
        if(!Audio.IsEmpty()) { auto* Sound=LoadObject<USoundWave>(nullptr,*Audio); if(!Sound || FMath::Abs(Sound->Duration-Sequence->GetPlayLength())>.5f) return 1; }
        UE_LOG(LogTemp,Display,TEXT("Reloaded native asset: %lld curve samples; maximum error %.9f"),Samples,MaximumError);
        return MaximumError<.00001f?0:1;
    }

    if(!FParse::Value(*Params,TEXT("Curves="),Curves) || !FParse::Value(*Params,TEXT("Mesh="),Mesh) || !FParse::Value(*Params,TEXT("Output="),Output)) { UE_LOG(LogTemp,Error,TEXT("Required: -Curves=CSV -Mesh=/asset/path -Output=/Game/folder [-Audio=WAV]")); return 1; }
    FParse::Value(*Params,TEXT("Audio="),Audio);
    auto* Head=LoadObject<USkeletalMesh>(nullptr,*Mesh); if(!Head || !Head->GetSkeleton()) { UE_LOG(LogTemp,Error,TEXT("Face mesh/skeleton could not be loaded.")); return 1; }
    FString Result; bool Success=OdysseyFacialAnimationImport::Import(Curves,Head->GetSkeleton(),Output,Audio,Result);
    if(Success) { UE_LOG(LogTemp,Display,TEXT("%s"),*Result); } else { UE_LOG(LogTemp,Error,TEXT("%s"),*Result); }
    return Success?0:1;
}
