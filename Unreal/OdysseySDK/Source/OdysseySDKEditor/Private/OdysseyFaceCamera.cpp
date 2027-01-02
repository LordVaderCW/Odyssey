// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceCamera.h"
#include "Components/SkeletalMeshComponent.h"
#include "OdysseyEyelidGuard.h"
#include "Engine/SkeletalMesh.h"
#include "AnimationRuntime.h"

bool FOdysseyFaceCamera::Initialize(const USkeletalMeshComponent* Face,const FOdysseyEyelidGuard* FittedEyes)
{
    FaceHeight=0;
    if(!Face)return false;
    for(const FName Bone:{FName(TEXT("FACIAL_L_Eye")),FName(TEXT("FACIAL_R_Eye")),FName(TEXT("FACIAL_C_12IPV_Chin4"))})
        if(Face->GetBoneIndex(Bone)==INDEX_NONE)return false;
    FVector EyePositions[2]={Face->GetBoneLocation(TEXT("FACIAL_L_Eye")),Face->GetBoneLocation(TEXT("FACIAL_R_Eye"))};
    if(FittedEyes&&Face->GetSkeletalMeshAsset())
    {
        const auto& Ref=Face->GetSkeletalMeshAsset()->GetRefSkeleton();TArray<FTransform> Bind;
        FAnimationRuntime::FillUpComponentSpaceTransforms(Ref,Ref.GetRefBonePose(),Bind);
        for(int32 Side=0;Side<2;++Side)if(FittedEyes->HasPivotFit(Side))
        {
            const int32 Eye=Face->GetBoneIndex(Side==0?TEXT("FACIAL_L_Eye"):TEXT("FACIAL_R_Eye"));
            const FVector Center=Bind[Eye].GetTranslation()+FittedEyes->PivotOffset(Side);
            EyePositions[Side]=Face->GetBoneTransform(Eye).TransformPosition(Bind[Eye].InverseTransformPosition(Center));
        }
    }
    const FVector Eyes=(EyePositions[0]+EyePositions[1])*.5;
    const FVector Chin=Face->GetBoneLocation(TEXT("FACIAL_C_12IPV_Chin4"));
    FaceHeight=FMath::Abs(Eyes.Z-Chin.Z);
    const double EyeSeparation=(EyePositions[0]-EyePositions[1]).Size();
    // Structural chin grouping bones in the template sit at the origin; reject such landmarks.
    if(!FMath::IsFinite(FaceHeight)||EyeSeparation<1.e-3||FaceHeight<EyeSeparation*.5||FaceHeight>EyeSeparation*3){FaceHeight=0;return false;}
    EyeCenter=Eyes;
    const double HalfWidth=EyeSeparation*1.15;
    PortraitBounds=FBox(FVector(Eyes.X-HalfWidth,Eyes.Y-FaceHeight*.45,Chin.Z-FaceHeight*.08),FVector(Eyes.X+HalfWidth,Eyes.Y+FaceHeight*.35,Eyes.Z+FaceHeight*.65));
    Target=(Eyes+Chin)*.5-FVector(0,0,FaceHeight*.04);
    // Cache the lip midpoint once, independently of the wider speech framing.
    // Some rigs have only structural lip joints, or place them at the origin.
    MouthCenter=Target-FVector::UpVector*(FaceHeight*.12);
    const FName Top(TEXT("FACIAL_C_LipUpper1")),Bottom(TEXT("FACIAL_C_LipLower1"));
    if(Face->GetBoneIndex(Top)!=INDEX_NONE&&Face->GetBoneIndex(Bottom)!=INDEX_NONE)
    {
        const FVector Center=(Face->GetBoneLocation(Top)+Face->GetBoneLocation(Bottom))*.5;
        if(!Center.ContainsNaN()&&Center.Z>Chin.Z&&Center.Z<Eyes.Z&&FVector::Dist(Center,Target)<FaceHeight*.65)
            MouthCenter=Center;
    }
    return !Target.ContainsNaN();
}

FVector FOdysseyFaceCamera::Location(double HorizontalFOV,double Aspect) const
{
    const double TanHalf=FMath::Tan(FMath::DegreesToRadians(FMath::Clamp(HorizontalFOV,15.0,90.0)*.5));
    const double Distance=FaceHeight*FMath::Max(.9,.76*FMath::Clamp(Aspect,.1,10.0))/TanHalf;
    return Target+FVector(0,Distance,0).RotateAngleAxis(-55,FVector::UpVector);
}
