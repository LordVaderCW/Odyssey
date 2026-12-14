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
    struct FHeadMotionLayer : FAnimNode_Base
    {
        FPoseLink Input;
        TMap<FName,FOdysseyHeadMotionDelta> Motion;
        float Weight=0;
        virtual void Initialize_AnyThread(const FAnimationInitializeContext& Context) override {Input.Initialize(Context);}
        virtual void CacheBones_AnyThread(const FAnimationCacheBonesContext& Context) override {Input.CacheBones(Context);}
        virtual void Update_AnyThread(const FAnimationUpdateContext& Context) override {Input.Update(Context);}
        virtual void Evaluate_AnyThread(FPoseContext& Output) override
        {
            Input.Evaluate(Output);
            const auto& Bones=Output.Pose.GetBoneContainer();
            for(const auto& Pair:Motion)
            {
                if(!FOdysseyHeadMotion::IsHeadBone(Pair.Key))continue;
                const int32 MeshIndex=Bones.GetReferenceSkeleton().FindBoneIndex(Pair.Key);
                if(MeshIndex==INDEX_NONE)continue;
                const auto Index=Bones.MakeCompactPoseIndex(FMeshPoseBoneIndex(MeshIndex));
                if(Index.GetInt()==INDEX_NONE)continue;
                Output.Pose[Index]=FOdysseyHeadMotion::Apply(Output.Pose[Index],Bones.GetRefPoseTransform(Index),Pair.Value,Weight);
            }
        }
    };
    struct FFaceProxy : FAnimInstanceProxy
    {
        FFaceCurveSource Source;
        FAnimNode_RigLogic Rig;
        FHeadMotionLayer Head;
        explicit FFaceProxy(UAnimInstance* Instance) : FAnimInstanceProxy(Instance)
        { Rig.AnimSequence.SetLinkNode(&Source); Head.Input.SetLinkNode(&Rig); }
        virtual FAnimNode_Base* GetCustomRootNode() override { return &Head; }
        virtual void GetCustomNodes(TArray<FAnimNode_Base*>& Nodes) override { Nodes.Add(&Source); Nodes.Add(&Rig); Nodes.Add(&Head); }
        virtual void PreUpdate(UAnimInstance* Instance, float Delta) override
        {
            FAnimInstanceProxy::PreUpdate(Instance, Delta);
            Source.Controls = CastChecked<UOdysseyFaceAnimInstance>(Instance)->Controls;
            Head.Motion=CastChecked<UOdysseyFaceAnimInstance>(Instance)->HeadMotion;
            Head.Weight=CastChecked<UOdysseyFaceAnimInstance>(Instance)->HeadMotionWeight;
        }
    };
}
FAnimInstanceProxy* UOdysseyFaceAnimInstance::CreateAnimInstanceProxy() { return new FFaceProxy(this); }
void UOdysseyFaceAnimInstance::DestroyAnimInstanceProxy(FAnimInstanceProxy* Proxy) { delete Proxy; }
