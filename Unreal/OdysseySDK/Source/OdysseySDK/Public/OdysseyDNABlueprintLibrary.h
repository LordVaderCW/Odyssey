// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Kismet/BlueprintFunctionLibrary.h"
#include "OdysseyDNAAnimation.h"
#include "OdysseyDNABlueprintLibrary.generated.h"
class USkeletalMeshComponent;

UCLASS()
class ODYSSEYSDK_API UOdysseyDNABlueprintLibrary : public UBlueprintFunctionLibrary
{
    GENERATED_BODY()
public:
    /** Publishes a complete snapshot to OdysseyDNA main and linked animation instances. Call on the game thread. */
    UFUNCTION(BlueprintCallable,Category="OdysseyDNA") static int32 SetOdysseyDNAInputs(USkeletalMeshComponent* Mesh,const FOdysseyDNAInputs& Inputs);
    /** Convert a world target to the character-space direction expected by Look at Target. MetaHuman mesh forward is +Y. */
    UFUNCTION(BlueprintPure,Category="OdysseyDNA",meta=(DisplayName="OdysseyDNA Direction to Target")) static FVector DirectionToTarget(FVector Origin,FVector Target,const FTransform& MeshTransform);
    /** Key used when a runtime adapter publishes an evaluated expression profile. */
    UFUNCTION(BlueprintPure,Category="OdysseyDNA") static FName ProfileInputKey(const FSoftObjectPath& Profile,EOdysseyDNASource Source);
    UFUNCTION(BlueprintPure,Category="OdysseyDNA") static TArray<FString> ControlOptions();
    UFUNCTION(BlueprintPure,Category="OdysseyDNA",meta=(DisplayName="OdysseyDNA Transition / Hold / Release Value")) static double DirectionEnvelope(double Seconds,double Start,double Transition,double Hold,double Release,bool Loop=false);
    UFUNCTION(BlueprintPure,Category="OdysseyDNA",meta=(DisplayName="OdysseyDNA Mix Performance")) static FOdysseyDNAPerformance MixPerformance(const FOdysseyDNAPerformance& Base,const FOdysseyDNAPerformance& Layer,float Weight,EOdysseyDNAMix Mode,bool ProtectSpeech=true);
};
