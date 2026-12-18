// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/StrongObjectPtr.h"
class FPreviewScene;
class USkeletalMesh;
class USkeletalMeshComponent;
class UPoseableMeshComponent;
class UStaticMeshComponent;
class USkinnedMeshComponent;
class FJsonObject;

struct FOdysseyWearable
{
    FString Category,Asset;
    FName Bone=TEXT("head");
    FVector Offset=FVector::ZeroVector;
    FRotator Rotation=FRotator::ZeroRotator;
    float Scale=1;
};
struct FOdysseyCharacterParts
{
    bool ShowBody=false;
    FString Body; // Empty selects the current character's native matching body.
    FString BodySkin; // Empty follows head skin (custom meshes keep their own materials).
    FVector BodyDimensions=FVector::OneVector;
    TArray<FOdysseyWearable> Clothing;
    static const TArray<FString>& Categories();
    bool Read(const FJsonObject& Root);
    void Write(FJsonObject& Root) const;
};

/** Transient body and clothing in both preview scenes. No source assets are changed. */
class FOdysseyCharacterAssembly
{
public:
    FOdysseyCharacterAssembly(FPreviewScene& Shaded,FPreviewScene& Inspection,USkeletalMeshComponent* Head);
    ~FOdysseyCharacterAssembly();
    FString Status;
    TFunction<USkeletalMesh*()> ClothingFitBody;
    bool SetBody(USkeletalMesh* Mesh);
    void SetBodyVisible(bool Visible);
    bool IsBodyVisible() const {return BodyVisible&&BodyLeft!=nullptr;}
    bool SetClothing(const TArray<FOdysseyWearable>& Items);
    void Synchronize(int32 LeftLOD,int32 RightLOD);
    FBox Bounds(bool Right=false) const;
    UPoseableMeshComponent* Body() const {return BodyLeft;}
    int32 ClothingCount() const {return Pieces.Num();}
    static bool CompatibleBody(const USkeletalMesh* Mesh,FString& Reason);
    static bool CopyPose(UPoseableMeshComponent* Target,USkinnedMeshComponent* Main,USkinnedMeshComponent* Face=nullptr);
    static TArray<FString> DiscoverClothing();
    static FText ClothingLabel(const FString& Path);
private:
    FPreviewScene* LeftScene;
    FPreviewScene* RightScene;
    USkeletalMeshComponent* Head;
    UPoseableMeshComponent* BodyLeft=nullptr;
    UPoseableMeshComponent* BodyRight=nullptr;
    bool BodyVisible=true;
    struct FPiece
    {
        FOdysseyWearable Settings;
        TStrongObjectPtr<USkeletalMesh> Mesh;
        UPoseableMeshComponent* Left=nullptr;
        UPoseableMeshComponent* Right=nullptr;
        UStaticMeshComponent* StaticLeft=nullptr;
        UStaticMeshComponent* StaticRight=nullptr;
    };
    TArray<TUniquePtr<FPiece>> Pieces;
    // Keep a small set of fitted meshes across remove/re-add; never reuse on a different body.
    TMap<FString,TStrongObjectPtr<USkeletalMesh>> FittedClothing;
    UPoseableMeshComponent* MakeMesh(FPreviewScene& Scene,USkeletalMesh* Mesh);
    void ClearClothing();
};
