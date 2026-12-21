// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "Animation/AnimInstance.h"
#include "Animation/AnimNodeBase.h"
#include "Curves/CurveFloat.h"
#include "OdysseyDNAAnimation.generated.h"

UENUM(BlueprintType)
enum class EOdysseyDNASource : uint8 { CurrentPerformance, LipSync, Speech, Directions, RecordedAnimation, PosesAndLoops, Camera };
UENUM(BlueprintType)
enum class EOdysseyDNARegion : uint8 { All, Eyes, Eyelids, Brows, Nose, Mouth, Jaw, Cheeks, Ears, Tongue, Head, Neck, SelectedControl };
UENUM(BlueprintType)
enum class EOdysseyDNAOperation : uint8 { Source, Mask, Strength, ResponseCurve, Clamp, Blend, Envelope, Gaze, CharacterFilter, Output, HeadDirection, LookAt, ScreenplayDirection, Profile };
UENUM(BlueprintType)
enum class EOdysseyDNAMix : uint8 { Blend, Add, Override, Multiply };

/** Immutable input snapshot. Bone deltas are reference-relative local rotation/translation (cm). */
USTRUCT(BlueprintType)
struct ODYSSEYSDK_API FOdysseyDNAPerformance
{
    GENERATED_BODY()
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") TMap<FName,float> Curves;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") TMap<FName,FTransform> BoneDeltas;
};

/** Original screenplay envelope and poses. Older recordings may only provide sampled direction curves. */
USTRUCT(BlueprintType)
struct ODYSSEYSDK_API FOdysseyDNADirectionCue
{
    GENERATED_BODY()
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") bool Valid=false;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") FString Character;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") FString DialogueId;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") TMap<FName,FString> Controls;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") double Start=0;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") double Transition=0;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") double Hold=0;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") double Release=0;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") FOdysseyDNAPerformance From;
    UPROPERTY(BlueprintReadWrite,Category="OdysseyDNA") FOdysseyDNAPerformance Pose;
};
/** Set on the game thread before animation evaluation. Seconds is the authoritative timeline clock. */
USTRUCT(BlueprintType)
struct ODYSSEYSDK_API FOdysseyDNAInputs
{
    GENERATED_BODY()
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") double Seconds=0;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") FString Character;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") TMap<EOdysseyDNASource,FOdysseyDNAPerformance> Sources;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") bool HasSeparatedDirections=false;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") TMap<FName,float> Parameters;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") FOdysseyDNADirectionCue DirectionCue;
    /** Prepared profile performances. Editor adapters resolve existing assets; runtime callers publish snapshots. */
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA") TMap<FName,FOdysseyDNAPerformance> ProfileSources;
};

/** Parent class for OdysseyDNA Animation Blueprints. Native nodes read a proxy snapshot, never Slate. */
UCLASS(Blueprintable, BlueprintType, Transient)
class ODYSSEYSDK_API UOdysseyDNAAnimationInstance : public UAnimInstance
{
    GENERATED_BODY()
public:
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category="OdysseyDNA", meta=(ShowOnlyInnerProperties)) FOdysseyDNAInputs Inputs;
    UFUNCTION(BlueprintCallable, Category="OdysseyDNA") void SetPerformanceInputs(const FOdysseyDNAInputs& Value);
protected:
    virtual FAnimInstanceProxy* CreateAnimInstanceProxy() override;
    virtual void DestroyAnimInstanceProxy(FAnimInstanceProxy* Proxy) override;
};

/** Shared deterministic operations used by native animation nodes and regression tests. */
struct ODYSSEYSDK_API FOdysseyDNAEvaluation
{
    static bool Matches(FName Name,EOdysseyDNARegion Region,FName Control=NAME_None);
    static bool IsHeadBone(FName Name);
    static bool SpeechSafe(FName Name);
    static TArray<FString> ControlOptions();
    static FName ProfileKey(const FSoftObjectPath& Profile,EOdysseyDNASource Source);
    static double Envelope(double Seconds,double Start,double A,double B,double C,bool Loop=false);
    static FOdysseyDNAPerformance Mask(const FOdysseyDNAPerformance& Input,EOdysseyDNARegion Region,FName Control);
    static FOdysseyDNAPerformance Mix(const FOdysseyDNAPerformance& Base,const FOdysseyDNAPerformance& Layer,float Weight,EOdysseyDNAMix Mode,bool ProtectSpeech);
    static void Sanitize(FOdysseyDNAPerformance& Frame);
};

/** Native AnimGraph processing node. All timing is absolute, including backwards seeking. */
USTRUCT(BlueprintInternalUseOnly)
struct ODYSSEYSDK_API FAnimNode_OdysseyDNA : public FAnimNode_Base
{
    GENERATED_BODY()
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Links) FPoseLink Base;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Links) FPoseLink Layer;
    UPROPERTY() EOdysseyDNAOperation Operation=EOdysseyDNAOperation::Source;
    UPROPERTY(EditAnywhere, Category=Source) EOdysseyDNASource Source=EOdysseyDNASource::CurrentPerformance;
    UPROPERTY(EditAnywhere, Category=Source, meta=(Untracked,AllowedClasses="/Script/OdysseySDKEditor.OdysseyDNAExpressionProfile")) FSoftObjectPath ExpressionProfile;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Settings, meta=(PinShownByDefault)) bool Enabled=true;
    UPROPERTY(EditAnywhere, Category=Mask) EOdysseyDNARegion Region=EOdysseyDNARegion::All;
    UPROPERTY(EditAnywhere, Category=Mask, meta=(GetOptions="OdysseySDK.OdysseyDNABlueprintLibrary.ControlOptions")) FName FacialControl;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, AdvancedDisplay, Category=Mask, meta=(PinHiddenByDefault,DisplayName="Native control override")) FName Control;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Settings, meta=(PinShownByDefault,ClampMin="0",ClampMax="4")) float Strength=1;
    UPROPERTY(EditAnywhere, Category=Settings) FName StrengthParameter;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Blend, meta=(PinShownByDefault,ClampMin="0",ClampMax="1")) float Weight=1;
    UPROPERTY(EditAnywhere, Category=Blend) FName WeightParameter;
    UPROPERTY(EditAnywhere, Category=Blend) EOdysseyDNAMix BlendMode=EOdysseyDNAMix::Blend;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Blend, meta=(PinHiddenByDefault)) bool ProtectSpeech=false;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Settings, meta=(PinHiddenByDefault)) TObjectPtr<UCurveFloat> ResponseCurve;
    UPROPERTY(EditAnywhere, Category=Settings, meta=(ClampMin="0",ClampMax="1")) float Minimum=0;
    UPROPERTY(EditAnywhere, Category=Settings, meta=(ClampMin="0",ClampMax="1")) float Maximum=1;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Timing, meta=(PinHiddenByDefault,Units="s")) double Start=0;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Timing, meta=(PinHiddenByDefault,ClampMin="0",Units="s")) double Transition=0.6;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Timing, meta=(PinHiddenByDefault,ClampMin="0",Units="s")) double Hold=1.2;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Timing, meta=(PinHiddenByDefault,ClampMin="0",Units="s")) double Release=0.8;
    UPROPERTY(EditAnywhere, Category=Timing) bool Loop=false;
    UPROPERTY(EditAnywhere, Category=Timing) bool UseScreenplayTiming=true;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Gaze, meta=(PinShownByDefault,ClampMin="-1",ClampMax="1",DisplayName="Look left / right")) float Horizontal=0;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Gaze, meta=(PinShownByDefault,ClampMin="-1",ClampMax="1",DisplayName="Look down / up")) float Vertical=0;
    UPROPERTY(EditAnywhere, Category=Gaze) bool LeftEye=true;
    UPROPERTY(EditAnywhere, Category=Gaze) bool RightEye=true;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Gaze, meta=(PinShownByDefault,ClampMin="0",ClampMax="1")) float EyeStrength=1;
    UPROPERTY(EditAnywhere, Category=Gaze, meta=(ClampMin="1",ClampMax="90",Units="deg")) float EyeYawLimit=35;
    UPROPERTY(EditAnywhere, Category=Gaze, meta=(ClampMin="1",ClampMax="90",Units="deg")) float EyePitchLimit=25;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Gaze, meta=(PinShownByDefault,ClampMin="-1",ClampMax="1",DisplayName="Head Angle: tilt left / right")) float Tilt=0;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Gaze, meta=(PinShownByDefault,ClampMin="0",ClampMax="1")) float HeadStrength=1;
    UPROPERTY(EditAnywhere, Category=Gaze, meta=(ClampMin="1",ClampMax="90",Units="deg")) float HeadYawLimit=45;
    UPROPERTY(EditAnywhere, Category=Gaze, meta=(ClampMin="1",ClampMax="90",Units="deg")) float HeadPitchLimit=30;
    UPROPERTY(EditAnywhere, Category=Gaze, meta=(ClampMin="1",ClampMax="90",Units="deg")) float HeadTiltLimit=25;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Gaze, meta=(PinHiddenByDefault,ClampMin="0",ClampMax="1")) float NeckShare=.3f;
    /** Direction in character space: +X forward, +Y right, +Z up. */
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Gaze, meta=(PinShownByDefault)) FVector TargetDirection=FVector::ForwardVector;
    UPROPERTY(EditAnywhere, BlueprintReadWrite, Category=Filter, meta=(PinShownByDefault)) FString Character;
    virtual void Initialize_AnyThread(const FAnimationInitializeContext& Context) override;
    virtual void CacheBones_AnyThread(const FAnimationCacheBonesContext& Context) override;
    virtual void Update_AnyThread(const FAnimationUpdateContext& Context) override;
    virtual void Evaluate_AnyThread(FPoseContext& Output) override;
    virtual void GatherDebugData(FNodeDebugData& DebugData) override;
};
