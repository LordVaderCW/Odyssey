// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceDriver.h"
#include "OdysseyFaceAnimInstance.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "PreviewScene.h"
#include "DNAAsset.h"
#include "DNAReader.h"
#include "DNAUtils.h"
#include "Misc/Paths.h"

FOdysseyFaceDriver::~FOdysseyFaceDriver()
{
    if(Source&&Scene)Scene->RemoveComponent(Source);
}
bool FOdysseyFaceDriver::Initialize(USkeletalMeshComponent* InTarget,FPreviewScene& InScene,bool AllowNativeDNA)
{
    Target=InTarget;Scene=&InScene;
    auto* Mesh=Target->GetSkeletalMeshAsset();
    auto* DNA=Cast<UDNAAsset>(Mesh->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
    // Creator retains archetype DNA on unrigged editable presets. It is not a
    // character rig and must not overwrite the target's neutral joint positions.
    if(!AllowNativeDNA||!DNA||!DNA->GetBehaviorReader().IsValid())
    {
        auto* Installed=LoadObject<USkeletalMesh>(nullptr,TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face"));
        if(!Installed){Status=TEXT("Installed MetaHuman speech driver is unavailable.");return false;}
        Template.Reset(DuplicateObject<USkeletalMesh>(Installed,GetTransientPackage()));
        DNA=Cast<UDNAAsset>(Template->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
        if(!DNA)
        {
            DNA=GetDNAAssetFromFile(FPaths::EnginePluginsDir()/TEXT("MetaHuman/MetaHumanCharacter/Content/Face/IdentityTemplate/SKM_Face.dna"),Template.Get());
            if(DNA)Template->AddAssetUserData(DNA);
        }
        if(!DNA||!DNA->GetBehaviorReader().IsValid()){Status=TEXT("Installed MetaHuman speech DNA is unavailable.");return false;}
        Source=NewObject<USkeletalMeshComponent>();Source->SetSkeletalMesh(Template.Get());
        Source->SetDisablePostProcessBlueprint(true);Source->SetForcedLOD(1);
        Source->VisibilityBasedAnimTickOption=EVisibilityBasedAnimTickOption::AlwaysTickPoseAndRefreshBones;
        Scene->AddComponent(Source,FTransform::Identity);
        Source->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());
        Source->SetVisibility(false,false);Source->SetCastShadow(false);Source->RecalcRequiredBones(0);
        Source->TickAnimation(1.f/60.f,false);Source->RefreshBoneTransforms();
        const auto Neutral=Source->GetBoneSpaceTransforms();
        const auto& Ref=Mesh->GetRefSkeleton();const auto& SourceRef=Template->GetRefSkeleton();
        for(int32 I=0;I<Ref.GetNum();++I)
        {
            const FName Name=Ref.GetBoneName(I);
            if(!Name.ToString().StartsWith(TEXT("FACIAL_")))continue;
            const int32 J=SourceRef.FindBoneIndex(Name);
            if(!Neutral.IsValidIndex(J))continue;
            const int32 Parent=Ref.GetParentIndex(I),SourceParent=SourceRef.GetParentIndex(J);
            if(Parent!=INDEX_NONE&&SourceParent!=INDEX_NONE&&Ref.GetBoneName(Parent)!=SourceRef.GetBoneName(SourceParent))continue;
            Bones.Add({J,I,Neutral[J],Ref.GetRefBonePose()[I]});
        }
        MappedBones=Bones.Num();
        if(MappedBones<50||!Bones.ContainsByPredicate([&Ref](const FBone& Bone){return Ref.GetBoneName(Bone.Target)==TEXT("FACIAL_C_Jaw");}))
        {Status=TEXT("This mesh needs a MetaHuman facial rig or compatible FACIAL bone mapping. The current animated head is retained.");return false;}
        Eyelids.Initialize(Template.Get(),Mesh);
        Mapped=true;
    }
    const auto Reader=DNA->GetBehaviorReader();
    for(uint16 I=0;I<Reader->GetRawControlCount();++I)Supported.Add(FName(*Reader->GetRawControlName(I).Replace(TEXT("."),TEXT("_"))));
    Target->SetAnimInstanceClass(UOdysseyFaceAnimInstance::StaticClass());
    CastChecked<UOdysseyFaceAnimInstance>(Target->GetAnimInstance())->UseMappedPose=Mapped;
    Status=Mapped?TEXT("Speech active: mapped MetaHuman joints. Generate this character's DNA for its corrective shapes."):TEXT("Speech active: character RigLogic.");
    return true;
}
void FOdysseyFaceDriver::Update(const TMap<FName,float>& Controls)
{
    if(!Mapped||!Source||!Target)return;
    auto* Driver=Cast<UOdysseyFaceAnimInstance>(Source->GetAnimInstance());
    auto* Output=Cast<UOdysseyFaceAnimInstance>(Target->GetAnimInstance());
    if(!Driver||!Output)return;
    Driver->Controls=Controls;Source->TickAnimation(1.f/60.f,false);Source->RefreshBoneTransforms();
    const auto Pose=Source->GetBoneSpaceTransformsView();Output->MappedPose.Reset();
    for(const auto& Bone:Bones)
    {
        if(!Pose.IsValidIndex(Bone.Source))continue;
        const FTransform Result=RetargetJoint(Pose[Bone.Source],Bone.Neutral,Bone.Reference);
        if(!Result.ContainsNaN())Output->MappedPose.Add(Bone.Target,Result);
    }
    Eyelids.FitEyePivots(Output->MappedPose);
    EyelidBlend=FVector2f(1,1);
    const bool CorrectL=Controls.FindRef(TEXT("CTRL_expressions_eyeBlinkL"))>0&&Eyelids.NeedsCorrection(Output->MappedPose,0);
    const bool CorrectR=Controls.FindRef(TEXT("CTRL_expressions_eyeBlinkR"))>0&&Eyelids.NeedsCorrection(Output->MappedPose,1);
    if(CorrectL||CorrectR)
    {
        // Only evaluate the open counterpart when the real skin rims would cross.
        // Preserve gaze, brows and mouth; constrain just each affected eyelid chain.
        auto OpenControls=Controls;
        if(CorrectL)OpenControls.Add(TEXT("CTRL_expressions_eyeBlinkL"),0);
        if(CorrectR)OpenControls.Add(TEXT("CTRL_expressions_eyeBlinkR"),0);
        Driver->Controls=OpenControls;Source->TickAnimation(1.f/60.f,false);Source->RefreshBoneTransforms();
        const auto OpenPose=Source->GetBoneSpaceTransformsView();TMap<int32,FTransform> Open;
        for(const auto& Bone:Bones)if(OpenPose.IsValidIndex(Bone.Source))Open.Add(Bone.Target,RetargetJoint(OpenPose[Bone.Source],Bone.Neutral,Bone.Reference));
        Eyelids.FitEyePivots(Open);
        if(CorrectL)EyelidBlend.X=Eyelids.Constrain(Output->MappedPose,Open,0);
        if(CorrectR)EyelidBlend.Y=Eyelids.Constrain(Output->MappedPose,Open,1);
    }
}
FTransform FOdysseyFaceDriver::RetargetJoint(const FTransform& Current,const FTransform& Neutral,const FTransform& Reference)
{
    // Local joint changes are expressed in the parent frame, as in Unreal's
    // AnimationRelative retargeting. Applying the delta in the child's frame
    // rotates gaze around the wrong axes when preset eye orientations differ.
    FTransform Result=Reference;
    const FQuat Delta=(Current.GetRotation()*Neutral.GetRotation().Inverse()).GetNormalized();
    Result.SetRotation((Delta*Reference.GetRotation()).GetNormalized());
    const double SourceLength=Neutral.GetTranslation().Length();
    const double Scale=SourceLength>UE_SMALL_NUMBER?FMath::Clamp(Reference.GetTranslation().Length()/SourceLength,.25,4.):1.;
    Result.AddToTranslation((Current.GetTranslation()-Neutral.GetTranslation())*Scale);
    return Result;
}
