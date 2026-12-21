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
    UPROPERTY(EditAnywhere, Category="Animation Graph") FString AnimationGraphPath;
    UPROPERTY(EditAnywhere, Category="Animation Graph") bool AnimationGraphEnabled=false;
    UPROPERTY(EditAnywhere, Category="Animation Graph") TMap<FName,float> AnimationGraphParameters;
    UPROPERTY() int32 Version=1;
    UPROPERTY() FOdysseyDNAExpressionLayer Expression;
    UPROPERTY() FOdysseyDNAExpressionLayer Pose;
    UPROPERTY() FString IncomingTuning;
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
    UPROPERTY() bool ExpressionActive=false;
    UPROPERTY() bool FollowSpeech=false;
    UPROPERTY() bool Loop=true;
    UPROPERTY() bool OriginalInterpolation=true;
    UPROPERTY() bool DefaultBlinks=true;
    UPROPERTY() FString KeyInterpolation;
    UPROPERTY() FString SpeechTransitions;
    void Capture(const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech,bool Blinks);
    bool Apply(FOdysseyFacePoseLibrary& Poses,FOdysseySpeechBlend& Speech,double Seconds,FString& Error) const;
};

/** Reusable layer, regional and speech weights, independent of animation sources. */
UCLASS(BlueprintType, meta=(DisplayName="OdysseyDNA Blending Profile"))
class UOdysseyDNABlendProfile : public UDataAsset
{
    GENERATED_BODY()
public:
    UPROPERTY(VisibleAnywhere, Category="Blending Profile") FString ProfileName;
    UPROPERTY() int32 Version=1;
    UPROPERTY() float Intensity=1;
    UPROPERTY() float PoseWeight=1;
    UPROPERTY() TMap<FString,float> Regions;
    UPROPERTY() float HeadWeight=1;
    UPROPERTY() bool HeadEnabled=true;
    UPROPERTY() bool AutoHeadMotion=true;
    UPROPERTY() int32 BlendMode=0;
    UPROPERTY() bool ProtectSpeech=true;
    UPROPERTY() float SpeechProtection=1;
    UPROPERTY() FString SpeechTransitions;
    void Capture(const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech);
    bool Apply(FOdysseyFacePoseLibrary& Poses,FOdysseySpeechBlend& Speech,FString& Status) const;
};
/** Interpolation shapes and custom handles, independent of blend strengths. */
UCLASS(BlueprintType, meta=(DisplayName="OdysseyDNA Curve Profile"))
class UOdysseyDNACurveProfile : public UDataAsset
{
    GENERATED_BODY()
public:
    UPROPERTY(VisibleAnywhere, Category="Curve Profile") FString ProfileName;
    UPROPERTY() int32 Version=1;
    UPROPERTY() bool OriginalInterpolation=true;
    UPROPERTY() FString KeyInterpolation;
    UPROPERTY() FString SpeechTransitions;
    void Capture(const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech);
    bool Apply(FOdysseyFacePoseLibrary& Poses,FOdysseySpeechBlend& Speech,FString& Status) const;
};

/** Reusable incoming response, independent of pose sources, blend and interpolation profiles. */
UCLASS(BlueprintType, meta=(DisplayName="OdysseyDNA Incoming Tuning Profile"))
class UOdysseyDNAIncomingProfile : public UDataAsset
{
    GENERATED_BODY()
public:
    UPROPERTY(VisibleAnywhere, Category="Incoming Tuning") FString ProfileName;
    UPROPERTY() FString Settings;
    void Capture(const FOdysseyFacePoseLibrary& Poses);
    bool Apply(FOdysseyFacePoseLibrary& Poses,FString& Status) const;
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
    UOdysseyDNABlendProfile* SaveBlend(const FString& Name,const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech,FString& Status,const FString& ExistingPath=FString());
    UOdysseyDNACurveProfile* SaveCurves(const FString& Name,const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech,FString& Status,const FString& ExistingPath=FString());
    UOdysseyDNAIncomingProfile* SaveIncoming(const FString& Name,const FOdysseyFacePoseLibrary& Poses,FString& Status,const FString& ExistingPath=FString());
    bool ValidName(const FString& Name,FString& Error);
    UOdysseyDNAExpressionProfile* SaveExpression(const FString& Name,const FOdysseyFacePoseLibrary& Poses,const FOdysseySpeechBlend& Speech,bool Blinks,FString& Status,const FString& ExistingPath=FString(),const FString& GraphPath=FString(),bool GraphEnabled=false,const TMap<FName,float>& GraphParameters={});
    UOdysseyDNACharacter* SaveCharacter(const FString& Name,FOdysseyFaceAppearance& Appearance,FString& Status);
}
