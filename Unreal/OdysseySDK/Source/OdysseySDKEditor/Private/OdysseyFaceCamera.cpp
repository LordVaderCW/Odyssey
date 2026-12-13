// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceCamera.h"
#include "Components/SkeletalMeshComponent.h"

bool FOdysseyFaceCamera::Initialize(const USkeletalMeshComponent* Face)
{
    FaceHeight=0;
    if(!Face)return false;
    for(const FName Bone:{FName(TEXT("FACIAL_L_Eye")),FName(TEXT("FACIAL_R_Eye")),FName(TEXT("FACIAL_C_12IPV_Chin4"))})
        if(Face->GetBoneIndex(Bone)==INDEX_NONE)return false;
    const FVector Eyes=(Face->GetBoneLocation(TEXT("FACIAL_L_Eye"))+Face->GetBoneLocation(TEXT("FACIAL_R_Eye")))*.5;
    const FVector Chin=Face->GetBoneLocation(TEXT("FACIAL_C_12IPV_Chin4"));
    FaceHeight=FMath::Abs(Eyes.Z-Chin.Z);
    const double EyeSeparation=(Face->GetBoneLocation(TEXT("FACIAL_L_Eye"))-Face->GetBoneLocation(TEXT("FACIAL_R_Eye"))).Size();
    // Structural chin grouping bones in the template sit at the origin; reject such landmarks.
    if(!FMath::IsFinite(FaceHeight)||EyeSeparation<1.e-3||FaceHeight<EyeSeparation*.5||FaceHeight>EyeSeparation*3){FaceHeight=0;return false;}
    Target=(Eyes+Chin)*.5-FVector(0,0,FaceHeight*.04);
    return !Target.ContainsNaN();
}

FVector FOdysseyFaceCamera::Location(double HorizontalFOV,double Aspect) const
{
    const double TanHalf=FMath::Tan(FMath::DegreesToRadians(FMath::Clamp(HorizontalFOV,15.0,90.0)*.5));
    const double Distance=FaceHeight*FMath::Max(.9,.76*FMath::Clamp(Aspect,.1,10.0))/TanHalf;
    return Target+FVector(0,Distance,0).RotateAngleAxis(-55,FVector::UpVector);
}
