// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "Engine/DataAsset.h"
#include "Curves/RichCurve.h"
#include "OdysseyDNAAssets.generated.h"

class UAnimSequence;
class UMetaHumanCharacter;
class FOdysseyFacePoseLibrary;
class FOdysseyFaceAppearance;
struct FOdysseySpeechBlend;

USTRUCT()
struct FOdysseyDNAExpressionLayer
{
    GENERATED_BODY()
    UPROPERTY(VisibleAnywhere, Category="Expression") FString Name;
    UPROPERTY() FString SourcePath;
    UPROPERTY() TMap<FName,FRichCurve> Curves;
    UPROPERTY() double Duration=0;
    UPROPERTY(VisibleAnywhere, Category="Expression") float Weight=1;
};

/** Character-independent facial controls; never contains incoming dialogue. */
UCLASS(BlueprintType, meta=(DisplayName="OdysseyDNA Expression Profile"))
class UOdysseyDNAExpressionProfile : public UDataAsset
{
    GENERATED_BODY()
public:
    UPROPERTY(VisibleAnywhere, Category="Expression Profile") FString ProfileName;
    UPROPERTY() int32 Version=1;
    UPROPERTY() FOdysseyDNAExpressionLayer Expression;
    UPROPERTY() TMap<FString,FOdysseyDNAExpressionLayer> Regions;
    UPROPERTY() TSet<FName> AnimatedBlinks;
    UPROPERTY(VisibleAnywhere, Category="Expression Profile") TSoftObjectPtr<UAnimSequence> HeadMotion;
    UPROPERTY() FString HeadName;
    UPROPERTY() float HeadWeight=1;
    UPROPERTY() bool HeadEnabled=true;
    UPROPERTY() bool AutoHeadMotion=true;
    UPROPERTY() int32 BlendMode=0;
    UPROPERTY() bool ProtectSpeech=true;
    UPROPERTY() float SpeechProtection=1;
    UPROPERTY() bool FollowSpeech=false;
    UPROPERTY() bool Loop=true;
    UPROPERTY() bool OriginalInterpolation=true;
    UPROPERTY() bool DefaultBlinks=true;
    UPROPERTY() FString KeyInterpolation;
    UPROPERTY() FString SpeechTransitions;
    void Capture(const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech,bool Blinks);
    bool Apply(FOdysseyFacePoseLibrary& Poses,FOdysseySpeechBlend& Speech,double Seconds,FString& Error) const;
};

/** Named appearance plus an optional native MetaHuman Character snapshot. */
UCLASS(BlueprintType, meta=(DisplayName="OdysseyDNA Character"))
class UOdysseyDNACharacter : public UDataAsset
{
    GENERATED_BODY()
public:
    UPROPERTY(VisibleAnywhere, Category="Character") FString CharacterName;
    UPROPERTY() int32 Version=1;
    UPROPERTY(VisibleAnywhere, Category="Character") TSoftObjectPtr<UMetaHumanCharacter> MetaHuman;
    UPROPERTY() FString Appearance;
    // Explicit references keep asset migration aware of grooms, masks, meshes and clothing.
    UPROPERTY() TArray<TSoftObjectPtr<UObject>> Dependencies;
};

namespace OdysseyDNAAssets
{
    bool ValidName(const FString& Name,FString& Error);
    UOdysseyDNAExpressionProfile* SaveExpression(const FString& Name,const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech,bool Blinks,FString& Status);
    UOdysseyDNACharacter* SaveCharacter(const FString& Name,FOdysseyFaceAppearance& Appearance,FString& Status);
}
