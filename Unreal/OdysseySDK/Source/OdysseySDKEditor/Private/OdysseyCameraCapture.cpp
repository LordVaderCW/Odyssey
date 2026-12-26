// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyCameraCapture.h"
#include "ILiveLinkClient.h"
#include "Features/IModularFeatures.h"
#include "Roles/LiveLinkBasicRole.h"
#include "Engine/SkeletalMesh.h"
#include "ReferenceSkeleton.h"

namespace { ILiveLinkClient* Client(){return IModularFeatures::Get().IsModularFeatureAvailable(ILiveLinkClient::ModularFeatureName)?&IModularFeatures::Get().GetModularFeature<ILiveLinkClient>(ILiveLinkClient::ModularFeatureName):nullptr;} }
FString FOdysseyCameraCapture::Region(FName Control)
{
    const FString Name=Control.ToString();
    if(Name.StartsWith(TEXT("CTRL_expressions_eyeLook")))return TEXT("Eyes");
    if(Name.StartsWith(TEXT("CTRL_expressions_eyeCheek"))||Name.StartsWith(TEXT("CTRL_expressions_cheek")))return TEXT("Cheeks");
    if(Name.StartsWith(TEXT("CTRL_expressions_eye")))return TEXT("Eyelids");
    if(Name.StartsWith(TEXT("CTRL_expressions_brow")))return TEXT("Brows");
    if(Name.StartsWith(TEXT("CTRL_expressions_nose")))return TEXT("Nose");
    if(Name.StartsWith(TEXT("CTRL_expressions_mouth")))return TEXT("Mouth");
    if(Name.StartsWith(TEXT("CTRL_expressions_jaw")))return TEXT("Jaw");
    if(Name.StartsWith(TEXT("CTRL_expressions_ear")))return TEXT("Ears");
    if(Name.StartsWith(TEXT("CTRL_expressions_tongue")))return TEXT("Tongue");
    return TEXT("Other face");
}
TArray<FName> FOdysseyCameraCapture::Subjects()
{
    TArray<FName> Names;if(auto* C=Client())for(const auto& Key:C->GetSubjectsSupportingRole(ULiveLinkBasicRole::StaticClass(),false,true))Names.AddUnique(Key.SubjectName.Name);
    Names.Sort(FNameLexicalLess());return Names;
}
bool FOdysseyCameraCapture::Extract(const FLiveLinkBaseStaticData& Static,const FLiveLinkBaseFrameData& Frame,const TSet<FName>& Supported,TMap<FName,float>& Out)
{
    Out.Empty();if(Static.PropertyNames.Num()!=Frame.PropertyValues.Num())return false;
    const int32 Version=Static.PropertyNames.IndexOfByKey(FName(TEXT("MHFDSVersion")));
    if(Version==INDEX_NONE||Frame.PropertyValues[Version]!=1)return false;
    for(int32 I=0;I<Static.PropertyNames.Num();++I)
    {
        const FName Name=Static.PropertyNames[I];if(!Name.ToString().StartsWith(TEXT("CTRL_expressions_"))||!Supported.Contains(Name))continue;
        const float V=Frame.PropertyValues[I];if(!FMath::IsFinite(V)){Out.Empty();return false;}
        Out.Add(Name,FMath::Clamp(V,0.f,1.f));
    }
    return !Out.IsEmpty();
}
void FOdysseyCameraCapture::Poll(const TSet<FName>& Supported)
{
    Ready=false;Values.Empty();Head=FOdysseyCameraHeadPose();
    if(!Enabled){Status=TEXT("Camera contribution off. Use Stop webcam or manage external sources in Live Link to release the device.");return;}
    auto* C=Client();if(!C||Subject.IsNone()){Status=TEXT("Select a Live Link Face or MetaHuman Video subject.");return;}
    FLiveLinkSubjectFrameData Frame;
    if(!C->IsSubjectValid(FLiveLinkSubjectName(Subject))||!C->EvaluateFrame_AnyThread(FLiveLinkSubjectName(Subject),ULiveLinkBasicRole::StaticClass(),Frame)){Status=TEXT("Waiting for camera tracking. Check the source in Live Link.");return;}
    const auto* Static=Frame.StaticData.Cast<FLiveLinkBaseStaticData>();const auto* Data=Frame.FrameData.Cast<FLiveLinkBaseFrameData>();
    const double Age=Data?FPlatformTime::Seconds()-Data->WorldTime.GetOffsettedTime():1;
    if(!Static||!Data||!FMath::IsFinite(Age)||Age>.5||Age<-.5||!Extract(*Static,*Data,Supported,Values)){Status=TEXT("No fresh MetaHuman facial data. Use Live Link Face in MetaHuman Animator mode, or MetaHuman Video.");return;}
    Head=ExtractHead(*Static,*Data);
    SampleSeconds=Data->MetaData.SceneTime.AsSeconds();
    Ready=true;Status=FString::Printf(TEXT("Live: %s (%d facial controls). Head rotation: %s; position: %s."),*Subject.ToString(),Values.Num(),Head.RotationValid?TEXT("available"):TEXT("unavailable"),Head.PositionValid?TEXT("available"):TEXT("unavailable"));
}
TMap<FName,float> FOdysseyCameraCapture::SelectedValues() const
{
    TMap<FName,float> Result;if(Enabled&&Ready)for(const auto& Pair:Values)if(Regions.Contains(Region(Pair.Key)))Result.Add(Pair.Key,Pair.Value);return Result;
}
void FOdysseyCameraCapture::Apply(TMap<FName,float>& Controls) const
{
    for(const auto& Pair:SelectedValues())Controls.FindOrAdd(Pair.Key)=FMath::Lerp(Controls.FindRef(Pair.Key),Pair.Value,FMath::Clamp(Blend,0.f,1.f));
}

FOdysseyCameraHeadPose FOdysseyCameraCapture::ExtractHead(const FLiveLinkBaseStaticData& Static,const FLiveLinkBaseFrameData& Frame)
{
    FOdysseyCameraHeadPose Out;
    if(Static.PropertyNames.Num()!=Frame.PropertyValues.Num())return Out;
    auto Value=[&](const TCHAR* Name,float& V){const int32 I=Static.PropertyNames.IndexOfByKey(FName(Name));if(I==INDEX_NONE)return false;V=Frame.PropertyValues[I];return FMath::IsFinite(V);};
    float Version,Switch;
    if(!Value(TEXT("MHFDSVersion"),Version)||Version!=1||!Value(TEXT("HeadControlSwitch"),Switch)||Switch<=0)return Out;
    float Roll,Pitch,Yaw,X,Y,Z;
    const FQuat MeshToComponent=FRotator(0,-90,0).Quaternion();
    if(Value(TEXT("HeadRoll"),Roll)&&Value(TEXT("HeadPitch"),Pitch)&&Value(TEXT("HeadYaw"),Yaw))
    {
        // Epic streams bone-relative Euler angles in degrees. Undo its canonical
        // head-bone basis before retargeting onto the selected character's basis.
        static const TOptional<FQuat> SourceBasis=[]()->TOptional<FQuat>{
            auto* Template=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
            if(!Template||Template->GetRefSkeleton().FindBoneIndex(TEXT("head"))==INDEX_NONE)return {};
            return FOdysseyHeadMotion::HeadReferenceRotation(Template->GetRefSkeleton());
        }();
        if(SourceBasis.IsSet())
        {
            Out.Rotation=(SourceBasis.GetValue()*FRotator(Pitch,Yaw,Roll).Quaternion()*SourceBasis.GetValue().Inverse()).GetNormalized();
            Out.RotationValid=!Out.Rotation.ContainsNaN();
        }
    }
    if(Value(TEXT("HeadTranslationX"),X)&&Value(TEXT("HeadTranslationY"),Y)&&Value(TEXT("HeadTranslationZ"),Z))
    {
        // The Live Link subject has already removed the captured neutral position.
        // Translation remains in solver mesh space (centimetres), not bone space.
        Out.Translation=MeshToComponent.RotateVector(FVector(X,Y,Z));Out.PositionValid=!Out.Translation.ContainsNaN();
    }
    return Out;
}

void FOdysseyCameraCapture::ApplyHead(TMap<FName,FOdysseyHeadMotionDelta>& Motion,const FReferenceSkeleton& Skeleton,float Weight) const
{
    if(!HasHeadRotation()&&!HasHeadPosition())return;
    Weight=Weight<0?Blend:Weight;if(!FMath::IsFinite(Weight)||Weight<=0)return;Weight=FMath::Clamp(Weight,0.f,1.f);
    const int32 HeadIndex=Skeleton.FindBoneIndex(TEXT("head"));if(HeadIndex==INDEX_NONE)return;
    const FTransform& Ref=Skeleton.GetRefBonePose()[HeadIndex];
    TArray<int32> Chain;for(int32 I=Skeleton.GetParentIndex(HeadIndex);I!=INDEX_NONE;I=Skeleton.GetParentIndex(I))Chain.Add(I);
    FTransform ReferenceParent=FTransform::Identity,CurrentParent=FTransform::Identity;
    for(int32 I=Chain.Num()-1;I>=0;--I)
    {
        const int32 Index=Chain[I];const auto& Local=Skeleton.GetRefBonePose()[Index];
        const auto* Delta=Motion.Find(Skeleton.GetBoneName(Index));
        ReferenceParent=Local*ReferenceParent;
        CurrentParent=(Delta&&FOdysseyHeadMotion::IsHeadBone(Skeleton.GetBoneName(Index))?FOdysseyHeadMotion::Apply(Local,Local,*Delta,1):Local)*CurrentParent;
    }
    const FTransform ReferenceHead=Ref*ReferenceParent;
    auto& Result=Motion.FindOrAdd(TEXT("head"));
    if(HasHeadRotation())
    {
        const FQuat TargetComponent=(Head.Rotation*ReferenceHead.GetRotation()).GetNormalized();
        const FQuat TargetDelta=(Ref.GetRotation().Inverse()*CurrentParent.GetRotation().Inverse()*TargetComponent).GetNormalized();
        Result.Rotation=FQuat::Slerp(Result.Rotation,TargetDelta,Weight).GetNormalized();
    }
    const double Length=Ref.GetTranslation().Length();
    if(HasHeadPosition()&&Length>UE_SMALL_NUMBER)
    {
        const FVector TargetLocal=CurrentParent.InverseTransformPosition(ReferenceHead.GetTranslation()+Head.Translation);
        const FVector TargetDelta=Ref.GetRotation().UnrotateVector(TargetLocal-Ref.GetTranslation())/Length;
        Result.Translation=FMath::Lerp(Result.Translation,TargetDelta,Weight);
    }
}

TMap<FName,FTransform> FOdysseyCameraCapture::SelectedHead(const FReferenceSkeleton& Skeleton) const
{
    TMap<FName,FOdysseyHeadMotionDelta> Motion;ApplyHead(Motion,Skeleton,1);
    TMap<FName,FTransform> Result;
    for(const auto& Pair:Motion){const int32 I=Skeleton.FindBoneIndex(Pair.Key);if(I!=INDEX_NONE){const auto& Ref=Skeleton.GetRefBonePose()[I];Result.Add(Pair.Key,FOdysseyHeadMotion::Apply(Ref,Ref,Pair.Value,1));}}
    return Result;
}
