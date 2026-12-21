// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "AnimGraphNode_Base.h"
#include "OdysseyDNAAnimation.h"
#include "AnimGraphNode_OdysseyDNA.generated.h"

UCLASS(Abstract)
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNA : public UAnimGraphNode_Base
{
    GENERATED_BODY()
public:
    UPROPERTY(EditAnywhere,Category=Settings) FAnimNode_OdysseyDNA Node;
    virtual FText GetNodeTitle(ENodeTitleType::Type TitleType) const override;
    virtual FText GetTooltipText() const override;
    virtual FText GetMenuCategory() const override;
    virtual FLinearColor GetNodeTitleColor() const override;
    virtual void AllocateDefaultPins() override;
    virtual void CustomizeDetails(IDetailLayoutBuilder& DetailBuilder) override;
    virtual void ValidateAnimNodeDuringCompilation(USkeleton* Skeleton,FCompilerResultsLog& Log) override;
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNASource : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNASource(){Node.Operation=EOdysseyDNAOperation::Source;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAMask : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAMask(){Node.Operation=EOdysseyDNAOperation::Mask;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAStrength : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAStrength(){Node.Operation=EOdysseyDNAOperation::Strength;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAResponseCurve : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAResponseCurve(){Node.Operation=EOdysseyDNAOperation::ResponseCurve;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAClamp : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAClamp(){Node.Operation=EOdysseyDNAOperation::Clamp;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNABlend : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNABlend(){Node.Operation=EOdysseyDNAOperation::Blend;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAEnvelope : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAEnvelope(){Node.Operation=EOdysseyDNAOperation::Envelope;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAGaze : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAGaze(){Node.Operation=EOdysseyDNAOperation::Gaze;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNACharacterFilter : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNACharacterFilter(){Node.Operation=EOdysseyDNAOperation::CharacterFilter;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAOutput : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAOutput(){Node.Operation=EOdysseyDNAOperation::Output;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAHeadDirection : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAHeadDirection(){Node.Operation=EOdysseyDNAOperation::HeadDirection;}
};
UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNALookAt : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNALookAt(){Node.Operation=EOdysseyDNAOperation::LookAt;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAScreenplayDirection : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAScreenplayDirection(){Node.Operation=EOdysseyDNAOperation::ScreenplayDirection;}
};

UCLASS()
class ODYSSEYDNANODES_API UAnimGraphNode_OdysseyDNAProfile : public UAnimGraphNode_OdysseyDNA
{
    GENERATED_BODY()
public:
    UAnimGraphNode_OdysseyDNAProfile(){Node.Operation=EOdysseyDNAOperation::Profile;Node.Source=EOdysseyDNASource::LipSync;}
};
