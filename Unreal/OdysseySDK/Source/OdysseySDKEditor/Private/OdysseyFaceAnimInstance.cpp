// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceAnimInstance.h"
#include "Animation/AnimInstanceProxy.h"
#include "AnimNode_RigLogic.h"

namespace
{
    struct FFaceCurveSource : FAnimNode_Base
    {
        TMap<FName, float> Controls;
        virtual void Evaluate_AnyThread(FPoseContext& Output) override
        {
            Output.ResetToRefPose();
            for (const auto& Pair : Controls) Output.Curve.Set(Pair.Key, Pair.Value);
        }
    };
    struct FFaceProxy : FAnimInstanceProxy
    {
        FFaceCurveSource Source;
        FAnimNode_RigLogic Rig;
        explicit FFaceProxy(UAnimInstance* Instance) : FAnimInstanceProxy(Instance)
        { Rig.AnimSequence.SetLinkNode(&Source); }
        virtual FAnimNode_Base* GetCustomRootNode() override { return &Rig; }
        virtual void GetCustomNodes(TArray<FAnimNode_Base*>& Nodes) override { Nodes.Add(&Source); Nodes.Add(&Rig); }
        virtual void PreUpdate(UAnimInstance* Instance, float Delta) override
        {
            FAnimInstanceProxy::PreUpdate(Instance, Delta);
            Source.Controls = CastChecked<UOdysseyFaceAnimInstance>(Instance)->Controls;
        }
    };
}
FAnimInstanceProxy* UOdysseyFaceAnimInstance::CreateAnimInstanceProxy() { return new FFaceProxy(this); }
void UOdysseyFaceAnimInstance::DestroyAnimInstanceProxy(FAnimInstanceProxy* Proxy) { delete Proxy; }
