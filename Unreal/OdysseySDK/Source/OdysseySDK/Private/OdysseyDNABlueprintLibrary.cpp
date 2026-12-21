// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyDNABlueprintLibrary.h"
#include "Components/SkeletalMeshComponent.h"
int32 UOdysseyDNABlueprintLibrary::SetOdysseyDNAInputs(USkeletalMeshComponent* Mesh,const FOdysseyDNAInputs& Inputs)
{
    check(IsInGameThread());if(!Mesh)return 0;int32 Count=0;
    if(auto* Main=Cast<UOdysseyDNAAnimationInstance>(Mesh->GetAnimInstance())){Main->SetPerformanceInputs(Inputs);++Count;}
    const USkeletalMeshComponent* View=Mesh;
    for(UAnimInstance* Linked:View->GetLinkedAnimInstances())if(auto* Instance=Cast<UOdysseyDNAAnimationInstance>(Linked)){Instance->SetPerformanceInputs(Inputs);++Count;}
    return Count;
}
FVector UOdysseyDNABlueprintLibrary::DirectionToTarget(FVector Origin,FVector Target,const FTransform& MeshTransform)
{
    if(Origin.ContainsNaN()||Target.ContainsNaN()||MeshTransform.ContainsNaN())return FVector::ForwardVector;
    const auto Local=MeshTransform.InverseTransformVectorNoScale(Target-Origin);return FRotator(0,-90,0).RotateVector(Local).GetSafeNormal();
}
FName UOdysseyDNABlueprintLibrary::ProfileInputKey(const FSoftObjectPath& Profile,EOdysseyDNASource Source){return FOdysseyDNAEvaluation::ProfileKey(Profile,Source);}
TArray<FString> UOdysseyDNABlueprintLibrary::ControlOptions(){return FOdysseyDNAEvaluation::ControlOptions();}
double UOdysseyDNABlueprintLibrary::DirectionEnvelope(double Seconds,double Start,double Transition,double Hold,double Release,bool Loop)
{return FOdysseyDNAEvaluation::Envelope(Seconds,Start,Transition,Hold,Release,Loop);}
FOdysseyDNAPerformance UOdysseyDNABlueprintLibrary::MixPerformance(const FOdysseyDNAPerformance& Base,const FOdysseyDNAPerformance& Layer,float Weight,EOdysseyDNAMix Mode,bool ProtectSpeech)
{return FOdysseyDNAEvaluation::Mix(Base,Layer,Weight,Mode,ProtectSpeech);}
