// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyHeadMotion.h"
#include "Animation/AnimSequence.h"
#include "Animation/Skeleton.h"
#include "Animation/AnimData/IAnimationDataModel.h"

bool FOdysseyHeadMotion::IsHeadBone(FName Bone)
{ return Bone==TEXT("neck_01")||Bone==TEXT("neck_02")||Bone==TEXT("head"); }

bool FOdysseyHeadMotion::Load(const FString& AssetPath,const FString& Label)
{
    auto* Asset=Cast<UAnimSequence>(FSoftObjectPath(AssetPath).TryLoad());
    if(!Asset||!Asset->GetSkeleton()||!Asset->GetDataModel()||Asset->IsValidAdditive())
    { Status=TEXT("Head motion requires an absolute skeletal animation sequence.");return false; }
    const auto& Skeleton=Asset->GetSkeleton()->GetReferenceSkeleton();
    const auto& AuthoredReference=Asset->GetRetargetTransforms();
    TArray<FName> Names;Asset->GetDataModel()->GetBoneTrackNames(Names);
    TMap<FName,FTransform> Next;
    for(FName Bone:Names)if(IsHeadBone(Bone))
    {
        const int32 Index=Skeleton.FindBoneIndex(Bone);
        if(Index!=INDEX_NONE)Next.Add(Bone,AuthoredReference.IsValidIndex(Index)?AuthoredReference[Index]:Skeleton.GetRefBonePose()[Index]);
    }
    const double Length=Asset->GetPlayLength();
    if(Next.IsEmpty()||!FMath::IsFinite(Length)||Length<=0)
    { Status=TEXT("No animated MetaHuman head/neck tracks in this sequence.");return false; }
    Sequence.Reset(Asset);Reference=MoveTemp(Next);Name=Label;Path=AssetPath;Duration=Length;
    Status=FString::Printf(TEXT("%s | %d head/neck tracks | %.3f s"),*Name,Reference.Num(),Duration);
    return true;
}
bool FOdysseyHeadMotion::IsControl(const FString& Name)
{
    static const TSet<FString> Names={TEXT("HeadPosition_Left"),TEXT("HeadPosition_Right"),TEXT("HeadPosition_Up"),TEXT("HeadPosition_Down"),TEXT("HeadPosition_Forward"),TEXT("HeadPosition_Back"),TEXT("HeadDirection_Lookleft"),TEXT("HeadDirection_Lookright"),TEXT("HeadDirection_Lookup"),TEXT("HeadDirection_Lookdown"),TEXT("HeadAngle_Tiltleft"),TEXT("HeadAngle_Tiltright")};
    return Name.StartsWith(TEXT("ODYSSEY_head_"))&&Names.Contains(Name.Mid(13));
}
FQuat FOdysseyHeadMotion::HeadReferenceRotation(const FReferenceSkeleton& Skeleton)
{
    FQuat Rotation=FQuat::Identity;
    for(int32 Index=Skeleton.FindBoneIndex(TEXT("head"));Index!=INDEX_NONE;Index=Skeleton.GetParentIndex(Index))
        Rotation=Skeleton.GetRefBonePose()[Index].GetRotation()*Rotation;
    return Rotation.GetNormalized();
}
FOdysseyHeadMotionDelta FOdysseyHeadMotion::FromControls(const TMap<FName,float>& Controls,const FQuat& HeadComponentReferenceRotation)
{
    const auto Value=[&](const TCHAR* Name){return FMath::Clamp(Controls.FindRef(FName(*(FString(TEXT("ODYSSEY_head_"))+Name))),0.f,1.f);};
    // MetaHuman faces +Y in mesh space. Its head bone axes are not the character's
    // forward/right/up axes: convert the authored pose before layering it locally.
    // Include the complete reference chain, not just the head's parent-local pose.
    const FQuat CharacterToComponent=FRotator(0,90,0).Quaternion();
    const FQuat CharacterToBone=HeadComponentReferenceRotation.Inverse()*CharacterToComponent;
    const FQuat Rotation=FRotator((Value(TEXT("HeadDirection_Lookup"))-Value(TEXT("HeadDirection_Lookdown")))*30,(Value(TEXT("HeadDirection_Lookright"))-Value(TEXT("HeadDirection_Lookleft")))*45,(Value(TEXT("HeadAngle_Tiltright"))-Value(TEXT("HeadAngle_Tiltleft")))*25).Quaternion();
    const FVector Translation=FVector(Value(TEXT("HeadPosition_Forward"))-Value(TEXT("HeadPosition_Back")),Value(TEXT("HeadPosition_Right"))-Value(TEXT("HeadPosition_Left")),Value(TEXT("HeadPosition_Up"))-Value(TEXT("HeadPosition_Down")))*.2;
    FOdysseyHeadMotionDelta Result;
    Result.Rotation=(CharacterToBone*Rotation*CharacterToBone.Inverse()).GetNormalized();
    Result.Translation=CharacterToBone.RotateVector(Translation);
    return Result;
}
void FOdysseyHeadMotion::Clear()
{ Sequence.Reset();Reference.Empty();Name.Empty();Path.Empty();Duration=0;Status=TEXT("No head motion selected."); }

FOdysseyHeadMotionDelta FOdysseyHeadMotion::Relative(const FTransform& Ref,const FTransform& Pose)
{
    FOdysseyHeadMotionDelta Result;
    if(Ref.ContainsNaN()||Pose.ContainsNaN())return Result;
    Result.Rotation=(Ref.GetRotation().Inverse()*Pose.GetRotation()).GetNormalized();
    const double Length=Ref.GetTranslation().Length();
    if(Length>UE_SMALL_NUMBER)Result.Translation=Ref.GetRotation().UnrotateVector(Pose.GetTranslation()-Ref.GetTranslation())/Length;
    return Result;
}
FTransform FOdysseyHeadMotion::Apply(const FTransform& Base,const FTransform& TargetRef,const FOdysseyHeadMotionDelta& Delta,float Weight)
{
    if(!FMath::IsFinite(Weight)||Weight<=0||Delta.Rotation.ContainsNaN()||Delta.Translation.ContainsNaN())return Base;
    Weight=FMath::Clamp(Weight,0.f,1.f);
    FTransform Result=Base;
    Result.SetRotation((Base.GetRotation()*FQuat::Slerp(FQuat::Identity,Delta.Rotation,Weight)).GetNormalized());
    Result.AddToTranslation(Base.GetRotation().RotateVector(Delta.Translation)*TargetRef.GetTranslation().Length()*Weight);
    return Result;
}
TMap<FName,FOdysseyHeadMotionDelta> FOdysseyHeadMotion::Evaluate(double Seconds) const
{
    TMap<FName,FOdysseyHeadMotionDelta> Result;
    if(!Sequence.IsValid()||!FMath::IsFinite(Seconds))return Result;
    const auto* Model=Sequence->GetDataModel();
    const FFrameTime Time=Model->GetFrameRate().AsFrameTime(FMath::Clamp(Seconds,0.,Duration));
    for(const auto& Pair:Reference)
        Result.Add(Pair.Key,Relative(Pair.Value,Model->EvaluateBoneTrackTransform(Pair.Key,Time,EAnimInterpolationType::Linear)));
    return Result;
}
