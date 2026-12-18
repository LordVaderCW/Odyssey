// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/StrongObjectPtr.h"
#include "OdysseyCharacterAssembly.h"
class UMetaHumanCharacter;
class USkeletalMesh;
class USkeletalMeshComponent;
class UGroomComponent;
class UGroomAsset;
class UGroomBindingAsset;
class FPreviewScene;

/** Temporary native MetaHuman appearance. Never edits the installed preset or source mesh. */
class FOdysseyFaceAppearance
{
public:
    FString HeadPath, HairPath, SkinPath, Status;
    FVector Dimensions=FVector::OneVector;
    TStrongObjectPtr<UMetaHumanCharacter> Character;
    TStrongObjectPtr<USkeletalMesh> Head;
    TStrongObjectPtr<USkeletalMesh> Body;
    FOdysseyCharacterParts Parts;
    explicit FOdysseyFaceAppearance(const FString& Path);
    ~FOdysseyFaceAppearance();
    bool Load();
    bool NeedsBodyRebuild(const FOdysseyCharacterParts& Next) const;
    FString BodyCachePath,BodyCacheStatus;
    bool BodyCacheHit=false;
    USkeletalMesh* ClothingFitBody();
    bool HasRig() const;
    bool Rigging() const;
    /** Advance native groom render data in the isolated preview scene. */
    void Tick(float DeltaSeconds);
    bool HairReady() const;
    void RequestRig();
    bool RefreshHead();
    bool SetSkin(const FString& Preset);
    bool SetBodySkin(const FString& Preset);
    bool CanFitBody() const {return Registered&&!TemplateHead&&(Parts.Body.IsEmpty()||BodyFromCharacter);}
    bool SetHair(FPreviewScene& Scene,USkeletalMeshComponent* Face,const FString& BindingPath);
    void DetachHair(FPreviewScene* Scene=nullptr);
    void ApplyDimensions(USkeletalMeshComponent* Face,const FVector& Pivot) const;
    /** Mounted native character presets, rigged meshes or compatible hair binding assets. */
    static TArray<FString> Discover(bool Hair);
    /** Bounded local preview preferences, using standard JSON and native asset paths. */
    bool ApplyJson(const FString& Json);
    FString ToJson() const;
private:
    bool Registered=false,TemplateHead=false,HairPending=false,HairBuildRequested=false,Updating=false,BodyFromCharacter=false;
    double HairStarted=0;
    FPreviewScene* HairScene=nullptr;
    USkeletalMeshComponent* HairFace=nullptr;
    UGroomComponent* Hair=nullptr;
    TStrongObjectPtr<UGroomBindingAsset> Binding;
    TStrongObjectPtr<UGroomAsset> Groom;
    TStrongObjectPtr<USkeletalMesh> FittingBody;
    TStrongObjectPtr<UMetaHumanCharacter> BodySkinCharacter;
    void ApplyBodyMaterials();
    void ApplyMaterials();
};
