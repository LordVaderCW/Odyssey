// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "Animation/AnimInstance.h"
#include "OdysseyHeadMotion.h"
#include "OdysseyFaceAnimInstance.generated.h"

/** Transient preview instance: named FDS curves feed Epic's native RigLogic node. */
UCLASS(Transient)
class UOdysseyFaceAnimInstance : public UAnimInstance
{
    GENERATED_BODY()
public:
    /** Game-thread inputs; copied into the animation proxy before evaluation. */
    TMap<FName, float> Controls;
    /** Local transforms on a DNA-less MetaHuman-compatible target, keyed by mesh bone. */
    TMap<int32,FTransform> MappedPose;
    bool UseMappedPose=false;
    /** Independently weighted skeletal layer, applied after RigLogic. */
    TMap<FName,FOdysseyHeadMotionDelta> HeadMotion;
    float HeadMotionWeight=0;
protected:
    virtual FAnimInstanceProxy* CreateAnimInstanceProxy() override;
    virtual void DestroyAnimInstanceProxy(FAnimInstanceProxy* Proxy) override;
};
