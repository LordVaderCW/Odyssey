// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "AnimGraphNode_OdysseyDNA.h"
#include "Animation/AnimBlueprint.h"
#include "Kismet2/CompilerResultsLog.h"
#include "DetailLayoutBuilder.h"
#include "PropertyHandle.h"
namespace
{
    bool Relevant(EOdysseyDNAOperation Op,FName Name)
    {
        if(Name==TEXT("Enabled"))return true;
        if(Name==TEXT("Base"))return Op!=EOdysseyDNAOperation::Source&&Op!=EOdysseyDNAOperation::ScreenplayDirection&&Op!=EOdysseyDNAOperation::Profile;
        if(Name==TEXT("Layer"))return Op==EOdysseyDNAOperation::Blend;
        if(Name==TEXT("Source"))return Op==EOdysseyDNAOperation::Source||Op==EOdysseyDNAOperation::Profile;
        if(Name==TEXT("ExpressionProfile"))return Op==EOdysseyDNAOperation::Profile;
        if(Name==TEXT("Region")||Name==TEXT("Control")||Name==TEXT("FacialControl"))return Op==EOdysseyDNAOperation::Mask||Op==EOdysseyDNAOperation::Strength||Op==EOdysseyDNAOperation::ResponseCurve||Op==EOdysseyDNAOperation::Clamp||Op==EOdysseyDNAOperation::Blend;
        if(Name==TEXT("Strength")||Name==TEXT("StrengthParameter"))return Op==EOdysseyDNAOperation::Strength;
        if(Name==TEXT("ResponseCurve"))return Op==EOdysseyDNAOperation::ResponseCurve;
        if(Name==TEXT("Minimum")||Name==TEXT("Maximum"))return Op==EOdysseyDNAOperation::Clamp;
        if(Name==TEXT("WeightParameter")||Name==TEXT("Weight")||Name==TEXT("BlendMode")||Name==TEXT("ProtectSpeech"))return Op==EOdysseyDNAOperation::Blend;
        if(Name==TEXT("Character"))return Op==EOdysseyDNAOperation::CharacterFilter;
        if(Name==TEXT("Horizontal")||Name==TEXT("Vertical")||Name==TEXT("LeftEye")||Name==TEXT("RightEye"))return Op==EOdysseyDNAOperation::Gaze||Op==EOdysseyDNAOperation::HeadDirection||Op==EOdysseyDNAOperation::LookAt;
        if(Name==TEXT("EyeStrength")||Name==TEXT("EyeYawLimit")||Name==TEXT("EyePitchLimit"))return Op==EOdysseyDNAOperation::Gaze||Op==EOdysseyDNAOperation::LookAt;
        if(Name==TEXT("Tilt")||Name==TEXT("HeadStrength")||Name==TEXT("NeckShare")||Name==TEXT("HeadYawLimit")||Name==TEXT("HeadPitchLimit")||Name==TEXT("HeadTiltLimit"))return Op==EOdysseyDNAOperation::HeadDirection||Op==EOdysseyDNAOperation::LookAt;
        if(Name==TEXT("TargetDirection"))return Op==EOdysseyDNAOperation::LookAt;
        return Op==EOdysseyDNAOperation::Envelope||Op==EOdysseyDNAOperation::ScreenplayDirection;
    }
}
FText UAnimGraphNode_OdysseyDNA::GetNodeTitle(ENodeTitleType::Type) const
{
    static const TCHAR* Names[]={TEXT("OdysseyDNA Source"),TEXT("OdysseyDNA Region Mask"),TEXT("OdysseyDNA Strength"),TEXT("OdysseyDNA Response Curve"),TEXT("OdysseyDNA Clamp"),TEXT("OdysseyDNA Performance Mixer"),TEXT("OdysseyDNA Transition / Hold / Release"),TEXT("OdysseyDNA Eyes: Look Direction"),TEXT("OdysseyDNA Character Filter"),TEXT("OdysseyDNA Output"),TEXT("OdysseyDNA Head Direction"),TEXT("OdysseyDNA Look at Target"),TEXT("OdysseyDNA Screenplay Direction")};
    if(Node.Operation==EOdysseyDNAOperation::Profile)return FText::FromString(TEXT("OdysseyDNA Apply Expression Profile"));
    return FText::FromString(Names[int32(Node.Operation)]);
}
FText UAnimGraphNode_OdysseyDNA::GetTooltipText() const{return FText::FromString(TEXT("OdysseyDNA facial curves and head/neck animation. Uses the recording clock for deterministic playback and scrubbing. Disabled processing nodes pass their Base through; a disabled source outputs neutral."));}
FText UAnimGraphNode_OdysseyDNA::GetMenuCategory() const{return FText::FromString(TEXT("OdysseyDNA"));}
FLinearColor UAnimGraphNode_OdysseyDNA::GetNodeTitleColor() const{return FLinearColor(.04f,.32f,.55f);}
void UAnimGraphNode_OdysseyDNA::AllocateDefaultPins()
{
    Super::AllocateDefaultPins();for(auto* Pin:Pins)if(Pin->Direction==EGPD_Input&&!Relevant(Node.Operation,Pin->PinName))Pin->bHidden=true;
}
void UAnimGraphNode_OdysseyDNA::CustomizeDetails(IDetailLayoutBuilder& Builder)
{
    Super::CustomizeDetails(Builder);auto Property=Builder.GetProperty(GET_MEMBER_NAME_CHECKED(UAnimGraphNode_OdysseyDNA,Node));uint32 Count=0;Property->GetNumChildren(Count);
    for(uint32 I=0;I<Count;++I)if(auto Child=Property->GetChildHandle(I);Child.IsValid()&&Child->GetProperty()&&!Relevant(Node.Operation,Child->GetProperty()->GetFName()))Builder.HideProperty(Child);
}
void UAnimGraphNode_OdysseyDNA::ValidateAnimNodeDuringCompilation(USkeleton* Skeleton,FCompilerResultsLog& Log)
{
    Super::ValidateAnimNodeDuringCompilation(Skeleton,Log);auto* BP=Cast<UAnimBlueprint>(GetBlueprint());
    if(!BP||!BP->ParentClass||!BP->ParentClass->IsChildOf(UOdysseyDNAAnimationInstance::StaticClass()))Log.Error(TEXT("@@ requires OdysseyDNAAnimationInstance as the Animation Blueprint parent class."),this);
    if(Node.Operation==EOdysseyDNAOperation::Envelope&&(Node.Transition<0||Node.Hold<0||Node.Release<0||Node.Transition+Node.Hold+Node.Release<=0))Log.Error(TEXT("@@ requires nonnegative A/B/C seconds with a positive total duration."),this);
}
