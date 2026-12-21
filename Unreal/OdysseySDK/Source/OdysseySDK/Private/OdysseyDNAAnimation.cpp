// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyDNAAnimation.h"
#include "Animation/AnimInstanceProxy.h"

namespace
{
    #include "OdysseyDNAControlCatalog.inl"
    struct FDNAProxy : FAnimInstanceProxy
    {
        FOdysseyDNAInputs Snapshot;
        FDNAProxy(UAnimInstance* Instance):FAnimInstanceProxy(Instance){}
        virtual void PreUpdate(UAnimInstance* Instance,float Delta) override
        {
            FAnimInstanceProxy::PreUpdate(Instance,Delta);
            Snapshot=CastChecked<UOdysseyDNAAnimationInstance>(Instance)->Inputs;
            if(!FMath::IsFinite(Snapshot.Seconds))Snapshot.Seconds=0;
            for(auto& Pair:Snapshot.Sources)FOdysseyDNAEvaluation::Sanitize(Pair.Value);
            for(auto& Pair:Snapshot.ProfileSources)FOdysseyDNAEvaluation::Sanitize(Pair.Value);
            FOdysseyDNAEvaluation::Sanitize(Snapshot.DirectionCue.From);FOdysseyDNAEvaluation::Sanitize(Snapshot.DirectionCue.Pose);
        }
    };
    FName BoneMarker(FName Name){return FName(*(TEXT("__OdysseyDNA_")+Name.ToString()));}
    const FName FrameMarker(TEXT("__OdysseyDNA_Frame"));
    float Unit(float V){return FMath::IsFinite(V)?FMath::Clamp(V,0.f,1.f):0.f;}
    FOdysseyDNAPerformance ReadPose(const FPoseContext& Pose)
    {
        FOdysseyDNAPerformance Frame;
        Pose.Curve.ForEachElement([&](const UE::Anim::FCurveElement& E){if(E.Name.ToString().StartsWith(TEXT("CTRL_expressions_")))Frame.Curves.Add(E.Name,E.Value);});
        const auto& Bones=Pose.Pose.GetBoneContainer();
        for(FCompactPoseBoneIndex I:Pose.Pose.ForEachBoneIndex())
        {
            const FName Name=Bones.GetReferenceSkeleton().GetBoneName(Bones.MakeMeshPoseIndex(I).GetInt());
            if(!FOdysseyDNAEvaluation::IsHeadBone(Name)||(Pose.Curve.Get(FrameMarker)>0&&Pose.Curve.Get(BoneMarker(Name))<=0))continue;
            const FTransform& Ref=Bones.GetRefPoseTransform(I);const FTransform& Value=Pose.Pose[I];
            Frame.BoneDeltas.Add(Name,FTransform((Ref.GetRotation().Inverse()*Value.GetRotation()).GetNormalized(),Value.GetTranslation()-Ref.GetTranslation()));
        }
        return Frame;
    }
    void WritePose(const FOdysseyDNAPerformance& Frame,FPoseContext& Pose,bool Final)
    {
        Pose.Curve.Empty();for(const auto& Pair:Frame.Curves)Pose.Curve.Set(Pair.Key,Pair.Value);
        if(!Final)Pose.Curve.Set(FrameMarker,1.f);
        const auto& Bones=Pose.Pose.GetBoneContainer();
        for(FCompactPoseBoneIndex I:Pose.Pose.ForEachBoneIndex())
        {
            const FName Name=Bones.GetReferenceSkeleton().GetBoneName(Bones.MakeMeshPoseIndex(I).GetInt());
            if(!FOdysseyDNAEvaluation::IsHeadBone(Name))continue;
            Pose.Pose[I]=Bones.GetRefPoseTransform(I);
            if(const auto* Delta=Frame.BoneDeltas.Find(Name))
            {
                Pose.Pose[I].SetRotation((Pose.Pose[I].GetRotation()*Delta->GetRotation()).GetNormalized());
                Pose.Pose[I].AddToTranslation(Delta->GetTranslation());
                if(!Final)Pose.Curve.Set(BoneMarker(Name),1.f);
            }
        }
    }
}
void UOdysseyDNAAnimationInstance::SetPerformanceInputs(const FOdysseyDNAInputs& Value){check(IsInGameThread());Inputs=Value;}
FAnimInstanceProxy* UOdysseyDNAAnimationInstance::CreateAnimInstanceProxy(){return new FDNAProxy(this);}
void UOdysseyDNAAnimationInstance::DestroyAnimInstanceProxy(FAnimInstanceProxy* Proxy){delete Proxy;}
bool FOdysseyDNAEvaluation::IsHeadBone(FName Name){return Name==TEXT("head")||Name==TEXT("neck_01")||Name==TEXT("neck_02");}
FName FOdysseyDNAEvaluation::ProfileKey(const FSoftObjectPath& Profile,EOdysseyDNASource Source){return FName(*(Profile.ToString()+TEXT("#")+FString::FromInt(int32(Source))));}
TArray<FString> FOdysseyDNAEvaluation::ControlOptions(){TArray<FString> Names;for(const auto& Pair:OdysseyControlCatalog)Names.Add(Pair.Key.ToString());Names.Sort();Names.Insert(TEXT("None"),0);return Names;}
bool FOdysseyDNAEvaluation::SpeechSafe(FName Name)
{
    const FString S=Name.ToString();return S.StartsWith(TEXT("CTRL_expressions_eye"))||S.StartsWith(TEXT("CTRL_expressions_brow"))||S.StartsWith(TEXT("CTRL_expressions_ear"));
}
bool FOdysseyDNAEvaluation::Matches(FName Name,EOdysseyDNARegion Region,FName Control)
{
    if(Region==EOdysseyDNARegion::All)return true;
    if(Region==EOdysseyDNARegion::SelectedControl)
    {
        if(const auto* Targets=OdysseyControlCatalog.Find(Control))return Targets->Contains(Name)||(Targets->Contains(FName(TEXT("*")))&&Name.ToString().StartsWith(TEXT("CTRL_expressions_")));
        return Name==Control;
    }
    if(Region==EOdysseyDNARegion::Head)return Name==TEXT("head");
    if(Region==EOdysseyDNARegion::Neck)return Name==TEXT("neck_01")||Name==TEXT("neck_02");
    const FString S=Name.ToString().Replace(TEXT("CTRL_expressions_"),TEXT(""));
    switch(Region)
    {
    case EOdysseyDNARegion::Eyes:return S.StartsWith(TEXT("eyeLook"));
    case EOdysseyDNARegion::Eyelids:return S.StartsWith(TEXT("eye"))&&!S.StartsWith(TEXT("eyeLook"));
    case EOdysseyDNARegion::Brows:return S.StartsWith(TEXT("brow"));
    case EOdysseyDNARegion::Nose:return S.StartsWith(TEXT("nose"));
    case EOdysseyDNARegion::Mouth:return S.StartsWith(TEXT("mouth"));
    case EOdysseyDNARegion::Jaw:return S.StartsWith(TEXT("jaw"));
    case EOdysseyDNARegion::Cheeks:return S.StartsWith(TEXT("cheek"));
    case EOdysseyDNARegion::Ears:return S.StartsWith(TEXT("ear"));
    case EOdysseyDNARegion::Tongue:return S.StartsWith(TEXT("tongue"));
    default:return false;
    }
}
double FOdysseyDNAEvaluation::Envelope(double Seconds,double Start,double A,double B,double C,bool Loop)
{
    if(!FMath::IsFinite(Seconds)||!FMath::IsFinite(Start)||!FMath::IsFinite(A)||!FMath::IsFinite(B)||!FMath::IsFinite(C)||A<0||B<0||C<0||A+B+C<=0)return 0;
    double T=Seconds-Start;if(T<0)return 0;if(Loop)T=FMath::Fmod(T,A+B+C);
    auto Ease=[](double V){V=FMath::Clamp(V,0.,1.);return V*V*(3.-2.*V);};
    if(T<A)return Ease(T/A);if(T<A+B)return 1;if(T<A+B+C)return 1-Ease((T-A-B)/C);return 0;
}
FOdysseyDNAPerformance FOdysseyDNAEvaluation::Mask(const FOdysseyDNAPerformance& Input,EOdysseyDNARegion Region,FName Control)
{
    FOdysseyDNAPerformance Out;
    for(const auto& Pair:Input.Curves)if(Matches(Pair.Key,Region,Control))Out.Curves.Add(Pair);
    for(const auto& Pair:Input.BoneDeltas)if(Matches(Pair.Key,Region,Control))Out.BoneDeltas.Add(Pair);
    return Out;
}
FOdysseyDNAPerformance FOdysseyDNAEvaluation::Mix(const FOdysseyDNAPerformance& Base,const FOdysseyDNAPerformance& Layer,float Weight,EOdysseyDNAMix Mode,bool ProtectSpeech)
{
    auto Out=Base;Weight=Unit(Weight);if(Weight<=0)return Out;
    for(const auto& Pair:Layer.Curves)
    {
        if(ProtectSpeech&&!SpeechSafe(Pair.Key))continue;
        float B=Out.Curves.FindRef(Pair.Key),V=Pair.Value;
        if(Mode==EOdysseyDNAMix::Add)V=B+V*Weight;
        else if(Mode==EOdysseyDNAMix::Multiply)V=B*FMath::Lerp(1.f,V,Weight);
        else V=FMath::Lerp(B,V,Weight);
        Out.Curves.Add(Pair.Key,Unit(V));
    }
    for(const auto& Pair:Layer.BoneDeltas)
    {
        auto* Found=Out.BoneDeltas.Find(Pair.Key);FTransform B=Found?*Found:FTransform::Identity;const auto& V=Pair.Value;
        const auto R=FQuat::Slerp(FQuat::Identity,V.GetRotation(),Weight).GetNormalized();
        if(Mode==EOdysseyDNAMix::Add)Out.BoneDeltas.Add(Pair.Key,FTransform((B.GetRotation()*R).GetNormalized(),B.GetTranslation()+V.GetTranslation()*Weight));
        else if(Mode!=EOdysseyDNAMix::Multiply)Out.BoneDeltas.Add(Pair.Key,FTransform(FQuat::Slerp(B.GetRotation(),V.GetRotation(),Weight).GetNormalized(),FMath::Lerp(B.GetTranslation(),V.GetTranslation(),Weight)));
    }
    Sanitize(Out);return Out;
}
void FOdysseyDNAEvaluation::Sanitize(FOdysseyDNAPerformance& Frame)
{
    for(auto It=Frame.Curves.CreateIterator();It;++It){if(!It.Key().ToString().StartsWith(TEXT("CTRL_expressions_")))It.RemoveCurrent();else It.Value()=Unit(It.Value());}
    for(auto It=Frame.BoneDeltas.CreateIterator();It;++It)
    {
        if(!IsHeadBone(It.Key())||It.Value().ContainsNaN()||It.Value().GetRotation().SizeSquared()<SMALL_NUMBER){It.RemoveCurrent();continue;}
        It.Value().NormalizeRotation();It.Value().SetScale3D(FVector::OneVector);
    }
}
void FAnimNode_OdysseyDNA::Initialize_AnyThread(const FAnimationInitializeContext& C){Base.Initialize(C);Layer.Initialize(C);}
void FAnimNode_OdysseyDNA::CacheBones_AnyThread(const FAnimationCacheBonesContext& C){Base.CacheBones(C);Layer.CacheBones(C);}
void FAnimNode_OdysseyDNA::Update_AnyThread(const FAnimationUpdateContext& C){GetEvaluateGraphExposedInputs().Execute(C);Base.Update(C);Layer.Update(C);}
void FAnimNode_OdysseyDNA::Evaluate_AnyThread(FPoseContext& Output)
{
    const bool HasInputs=Output.AnimInstanceProxy->GetAnimInstanceObject()->IsA<UOdysseyDNAAnimationInstance>();
    const FOdysseyDNAInputs Empty;const auto& Inputs=HasInputs?static_cast<FDNAProxy*>(Output.AnimInstanceProxy)->Snapshot:Empty;
    const float* NamedStrength=Inputs.Parameters.Find(StrengthParameter);const float* NamedWeight=Inputs.Parameters.Find(WeightParameter);
    const float Gain=NamedStrength?*NamedStrength:Strength;
    const float MixWeight=NamedWeight?*NamedWeight:Weight;
    const FName Selected=Control.IsNone()?FacialControl:Control;
    FOdysseyDNAPerformance Frame;
    if(Operation==EOdysseyDNAOperation::ScreenplayDirection)
    {
        Output.ResetToRefPose();const auto& Cue=Inputs.DirectionCue;
        if(Enabled&&Cue.Valid&&(Inputs.Character.IsEmpty()||Cue.Character.IsEmpty()||Inputs.Character.Equals(Cue.Character,ESearchCase::IgnoreCase)))
        {
            const double A=UseScreenplayTiming?Cue.Transition:Transition,B=UseScreenplayTiming?Cue.Hold:Hold,C=UseScreenplayTiming?Cue.Release:Release;
            double T=Inputs.Seconds-Cue.Start-Start;if(Loop&&T>=0&&A+B+C>0)T=FMath::Fmod(T,A+B+C);
            if(T>=0&&A>=0&&B>=0&&C>=0&&FMath::IsFinite(T)&&FMath::IsFinite(A+B+C))
            {
                if(T<A){const double U=FMath::Clamp(T/A,0.,1.);Frame=FOdysseyDNAEvaluation::Mix(Cue.From,Cue.Pose,float(U*U*(3-2*U)),EOdysseyDNAMix::Blend,false);}
                else if(T<A+B)Frame=Cue.Pose;
                else if(T<A+B+C){const double U=(T-A-B)/C;Frame=FOdysseyDNAEvaluation::Mix({},Cue.Pose,float(1-U*U*(3-2*U)),EOdysseyDNAMix::Blend,false);}
            }
        }
    }
    else if(Operation==EOdysseyDNAOperation::Profile)
    {
        Output.ResetToRefPose();if(Enabled)if(const auto* Found=Inputs.ProfileSources.Find(FOdysseyDNAEvaluation::ProfileKey(ExpressionProfile,Source)))Frame=*Found;
    }
    else if(Operation==EOdysseyDNAOperation::Source)
    {
        Output.ResetToRefPose();if(Enabled)if(const auto* Found=Inputs.Sources.Find(Source))Frame=*Found;
    }
    else
    {
        Base.Evaluate(Output);Frame=ReadPose(Output);
        if(!Enabled)return;
        if(Operation==EOdysseyDNAOperation::Mask)Frame=FOdysseyDNAEvaluation::Mask(Frame,Region,Selected);
        else if(Operation==EOdysseyDNAOperation::CharacterFilter&&!Character.IsEmpty()&&!Character.Equals(Inputs.Character,ESearchCase::IgnoreCase))Frame={};
        else if(Operation==EOdysseyDNAOperation::Blend)
        {
            FPoseContext Other(Output);Layer.Evaluate(Other);
            Frame=FOdysseyDNAEvaluation::Mix(Frame,FOdysseyDNAEvaluation::Mask(ReadPose(Other),Region,Selected),MixWeight,BlendMode,ProtectSpeech);
        }
        else if(Operation==EOdysseyDNAOperation::Envelope)
            Frame=FOdysseyDNAEvaluation::Mix({},Frame,float(FOdysseyDNAEvaluation::Envelope(Inputs.Seconds,Start,Transition,Hold,Release,Loop)),EOdysseyDNAMix::Blend,false);
        else if(Operation==EOdysseyDNAOperation::Gaze||Operation==EOdysseyDNAOperation::HeadDirection||Operation==EOdysseyDNAOperation::LookAt)
        {
            float H=FMath::IsFinite(Horizontal)?FMath::Clamp(Horizontal,-1.f,1.f):0.f,V=FMath::IsFinite(Vertical)?FMath::Clamp(Vertical,-1.f,1.f):0.f;
            float EyeH=H,EyeV=V;
            const float YawLimit=FMath::Clamp(HeadYawLimit,1.f,90.f),PitchLimit=FMath::Clamp(HeadPitchLimit,1.f,90.f);
            if(Operation==EOdysseyDNAOperation::LookAt)
            {
                const auto R=TargetDirection.ContainsNaN()||TargetDirection.IsNearlyZero()?FRotator::ZeroRotator:TargetDirection.Rotation();H=FMath::Clamp(float(R.Yaw/YawLimit),-1.f,1.f);V=FMath::Clamp(float(R.Pitch/PitchLimit),-1.f,1.f);
                EyeH=FMath::Clamp(float((R.Yaw-H*YawLimit*Unit(HeadStrength))/FMath::Clamp(EyeYawLimit,1.f,90.f)),-1.f,1.f);
                EyeV=FMath::Clamp(float((R.Pitch-V*PitchLimit*Unit(HeadStrength))/FMath::Clamp(EyePitchLimit,1.f,90.f)),-1.f,1.f);
            }
            if(Operation!=EOdysseyDNAOperation::HeadDirection)for(const TCHAR* Side:{TEXT("L"),TEXT("R")})if(Side[0]==TCHAR('L')?LeftEye:RightEye)
            {
                for(const auto& Pair:TMap<FString,float>{{TEXT("Left"),FMath::Max(-EyeH,0.f)},{TEXT("Right"),FMath::Max(EyeH,0.f)},{TEXT("Down"),FMath::Max(-EyeV,0.f)},{TEXT("Up"),FMath::Max(EyeV,0.f)}})
                {const FName Name(*(TEXT("CTRL_expressions_eyeLook")+Pair.Key+Side));Frame.Curves.Add(Name,FMath::Lerp(Frame.Curves.FindRef(Name),Pair.Value,Unit(EyeStrength)));}
            }
            if(Operation!=EOdysseyDNAOperation::Gaze)
            {
                const auto& Ref=Output.Pose.GetBoneContainer().GetReferenceSkeleton();int32 NeckCount=0;
                for(const TCHAR* N:{TEXT("neck_01"),TEXT("neck_02")})if(Ref.FindBoneIndex(N)!=INDEX_NONE)++NeckCount;
                const float Neck=NeckCount>0?Unit(NeckShare):0;
                const FQuat Turn=FRotator(V*PitchLimit,H*YawLimit,FMath::IsFinite(Tilt)?FMath::Clamp(Tilt,-1.f,1.f)*FMath::Clamp(HeadTiltLimit,1.f,90.f):0).Quaternion();
                for(const TCHAR* N:{TEXT("head"),TEXT("neck_01"),TEXT("neck_02")})
                {
                    int32 I=Ref.FindBoneIndex(N);if(I==INDEX_NONE)continue;FQuat Component=FQuat::Identity;
                    for(int32 J=I;J!=INDEX_NONE;J=Ref.GetParentIndex(J))Component=Ref.GetRefBonePose()[J].GetRotation()*Component;
                    const FQuat Basis=Component.Inverse()*FRotator(0,90,0).Quaternion();
                    const float Amount=I==Ref.FindBoneIndex(TEXT("head"))?1-Neck:Neck/FMath::Max(1,NeckCount);
                    const FQuat Delta=Basis*FQuat::Slerp(FQuat::Identity,Turn,Amount)*Basis.Inverse();
                    const auto* Existing=Frame.BoneDeltas.Find(FName(N));const FTransform Prior=Existing?*Existing:FTransform::Identity;
                    Frame.BoneDeltas.Add(FName(N),FTransform(FQuat::Slerp(Prior.GetRotation(),Delta.GetNormalized(),Unit(HeadStrength)).GetNormalized(),Prior.GetTranslation()));
                }
            }
        }
        else if(Operation==EOdysseyDNAOperation::Strength||Operation==EOdysseyDNAOperation::ResponseCurve||Operation==EOdysseyDNAOperation::Clamp)
        {
            for(auto& Pair:Frame.Curves)if(FOdysseyDNAEvaluation::Matches(Pair.Key,Region,Selected))
            {
                if(Operation==EOdysseyDNAOperation::Strength)Pair.Value*=FMath::IsFinite(Gain)?FMath::Clamp(Gain,0.f,4.f):1.f;
                else if(Operation==EOdysseyDNAOperation::ResponseCurve&&ResponseCurve)Pair.Value=ResponseCurve->GetFloatValue(Pair.Value);
                else if(Operation==EOdysseyDNAOperation::Clamp)Pair.Value=FMath::Clamp(Pair.Value,Unit(Minimum),FMath::Max(Unit(Minimum),Unit(Maximum)));
            }
            if(Operation==EOdysseyDNAOperation::Strength)for(auto& Pair:Frame.BoneDeltas)if(FOdysseyDNAEvaluation::Matches(Pair.Key,Region,Selected))
            {
                const float S=FMath::IsFinite(Gain)?FMath::Clamp(Gain,0.f,4.f):1.f;
                Pair.Value.SetRotation(FQuat::Slerp(FQuat::Identity,Pair.Value.GetRotation(),S).GetNormalized());Pair.Value.SetTranslation(Pair.Value.GetTranslation()*S);
            }
        }
    }
    FOdysseyDNAEvaluation::Sanitize(Frame);WritePose(Frame,Output,Operation==EOdysseyDNAOperation::Output);
}
void FAnimNode_OdysseyDNA::GatherDebugData(FNodeDebugData& Data){Data.AddDebugItem(Data.GetNodeName(this));Base.GatherDebugData(Data);if(Operation==EOdysseyDNAOperation::Blend)Layer.GatherDebugData(Data);}
