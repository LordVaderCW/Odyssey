// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/StrongObjectPtr.h"
class FJsonObject;
class FPreviewScene;
class USkeletalMeshComponent;
class USkeletalMesh;
class UGroomComponent;
class UGroomAsset;
class UGroomBindingAsset;
class UMaterialInstanceDynamic;
class UMaterialInterface;
class UMaterial;
class UTexture2D;

struct FOdysseyGroomStyle
{
    FString Asset;
    bool OverrideColor=false;
    FLinearColor Color=FLinearColor::White;
    float Melanin=.16f,Redness=0,Roughness=.25f;
};
struct FOdysseySkinDetail
{
    FString Mask;
    FLinearColor Color=FLinearColor(.15f,.05f,.03f);
    float Strength=1,Roughness=.5f;
};
/** Serializable settings only; independent of native render resources. */
struct FOdysseyFaceDetails
{
    FOdysseyGroomStyle Grooms[6]; // Hair, eyebrows, eyelashes, beard, mustache, peach fuzz.
    FOdysseySkinDetail Skin[2]; // Scars and tattoos: white-on-black face UV masks.
    static const TCHAR* GroomKey(int32 Index);
    static const TCHAR* GroomLabel(int32 Index);
    static const TCHAR* SkinKey(int32 Index);
    static TArray<FString> Discover(int32 Index);
    bool Read(const FJsonObject& Root);
    void Write(FJsonObject& Root) const;
};

/** One independently fitted native groom. Owns all its transient resources. */
class FOdysseyPreviewGroom
{
public:
    ~FOdysseyPreviewGroom();
    bool Set(FPreviewScene& Scene,USkeletalMeshComponent* Face,const FString& Path,FString& Status);
    void Tick(FString& Status);
    void Detach();
    void ApplyStyle(const FOdysseyGroomStyle& Style);
    bool Ready() const;
    FString Path;
    UGroomComponent* Component=nullptr;
private:
    FPreviewScene* Scene=nullptr;
    USkeletalMeshComponent* Face=nullptr;
    bool Building=false,Pending=false,Updating=false;
    TStrongObjectPtr<UGroomBindingAsset> Binding;
    TStrongObjectPtr<UGroomAsset> Groom;
    TArray<TStrongObjectPtr<UMaterialInterface>> Materials;
    FOdysseyGroomStyle Style;
};

/** Preview-only material variants. Preserve source shaders, textures and skin deformation. */
class FOdysseySkinDetails
{
public:
    void Restore(USkeletalMesh* Mesh);
    bool Apply(USkeletalMesh* Mesh,const FOdysseyFaceDetails& Settings,FString& Status);
private:
    struct FLayer
    {
        TStrongObjectPtr<UMaterialInterface> Source;
        TStrongObjectPtr<UMaterialInstanceDynamic> Material;
        TStrongObjectPtr<UTexture2D> PackedMask;
        UTexture2D* PackedSources[3]={};
    };
    TMap<UMaterial*,TStrongObjectPtr<UMaterial>> Masters;
    TArray<FLayer> Layers;
};
