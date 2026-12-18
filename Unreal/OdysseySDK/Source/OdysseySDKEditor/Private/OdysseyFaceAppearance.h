// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/WeakObjectPtr.h"
#include "UObject/StrongObjectPtr.h"
#include "OdysseyCharacterAssembly.h"
#include "OdysseyFaceDetails.h"
class UMetaHumanCharacter;
class USkeletalMesh;
class USkeletalMeshComponent;
class UGroomComponent;
class UGroomAsset;
class UGroomBindingAsset;
class FPreviewScene;
class UMaterialInstanceDynamic;
struct FOdysseyAppearanceParameter
{
    const TCHAR* Name;
    const TCHAR* Label;
    float Min,Max;
    bool Skin,Color;
    const TCHAR* Alternate=nullptr;
};
struct FOdysseyAppearanceDefaults
{
    TMap<FName,float> Scalars;
    TMap<FName,FLinearColor> Colors;
};

/** Temporary native MetaHuman appearance. Never edits the installed preset or source mesh. */
class FOdysseyFaceAppearance
{
public:
    FString HeadPath, HairPath, SkinPath, Status;
    bool DefaultBlinks=true;
    FOdysseyFaceDetails Details;
    FOdysseySkinDetails SkinDetails;
    void SyncGrooms(FPreviewScene& Scene,USkeletalMeshComponent* Face);
    bool GroomsReady() const;
    int32 GroomCount() const;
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
    bool IsNativeCharacter() const {return Registered&&!TemplateHead&&Character.IsValid();}
    bool Rigging() const;
    bool CanRequestRig() const { return Registered&&!TemplateHead&&!HasRig()&&!Rigging(); }
    TMap<FName,float> MaterialScalars;
    TMap<FName,FLinearColor> MaterialColors;
    static const TArray<FOdysseyAppearanceParameter>& MaterialParameters();
    bool SupportsMaterialParameter(const FOdysseyAppearanceParameter& Parameter) const;
    float MaterialScalar(const FOdysseyAppearanceParameter& Parameter) const;
    FLinearColor MaterialColor(const FOdysseyAppearanceParameter& Parameter) const;
    void ApplyMaterialOverrides();
    void ResetMaterialOverrides(bool Skin);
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
    bool Registered=false,TemplateHead=false,Updating=false,BodyFromCharacter=false;
    FPreviewScene* HairScene=nullptr;
    USkeletalMeshComponent* GroomFace=nullptr;
    void UpdateGroomSections();
    FOdysseyPreviewGroom Grooms[6];
    TStrongObjectPtr<USkeletalMesh> FittingBody;
    TStrongObjectPtr<UMetaHumanCharacter> BodySkinCharacter;
    TMap<TWeakObjectPtr<UMaterialInstanceDynamic>,FOdysseyAppearanceDefaults> MaterialDefaults;
    void ApplyBodyMaterials();
    void ApplyMaterials();
};
