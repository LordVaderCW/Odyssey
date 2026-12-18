// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceDetails.h"
#include "Engine/SkeletalMesh.h"
#include "Engine/Texture2D.h"
#include "ImageCore.h"
#include "UObject/Package.h"
#include "MaterialDomain.h"
#include "Materials/Material.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "Materials/MaterialInstanceConstant.h"
#include "Materials/MaterialExpressionCustom.h"
#include "Materials/MaterialExpressionGetMaterialAttributes.h"
#include "Materials/MaterialExpressionSetMaterialAttributes.h"
#include "Materials/MaterialExpressionTextureSampleParameter2D.h"
#include "Materials/MaterialExpressionScalarParameter.h"
#include "Materials/MaterialExpressionVectorParameter.h"
#include "Materials/MaterialExpressionConstant.h"
#include "Materials/MaterialExpressionConstant3Vector.h"

namespace
{
    const FName PackedParameter(TEXT("Makeup FoundationConcealer Mask"));
    UTexture2D* Foundation(UMaterialInterface* Source)
    {UTexture* Texture=nullptr;Source->GetTextureParameterValue(FMaterialParameterInfo(PackedParameter),Texture);return Cast<UTexture2D>(Texture);}
    UTexture2D* PackMasks(UTexture2D* Original,UTexture2D* Scar,UTexture2D* Tattoo)
    {
        FImage Images[3];UTexture2D* Textures[]={Original,Scar,Tattoo};int32 Width=1,Height=1;
        for(int32 I=0;I<3;++I)if(Textures[I])
        {
            if(!Textures[I]->Source.GetMipImage(Images[I],0))return nullptr;
            Width=FMath::Max(Width,Images[I].SizeX);Height=FMath::Max(Height,Images[I].SizeY);
        }
        Width=FMath::Min(Width,4096);Height=FMath::Min(Height,4096);
        FImage Resized[3];for(int32 I=0;I<3;++I)if(Textures[I])Images[I].ResizeTo(Resized[I],Width,Height,ERawImageFormat::RGBA32F,EGammaSpace::Linear);
        TArray64<FColor> Pixels;Pixels.SetNumUninitialized(int64(Width)*Height);
        for(int64 P=0;P<Pixels.Num();++P)
        {
            const FLinearColor Base=Resized[0].AsRGBA32F()[P];
            Pixels[P]=FLinearColor(Base.R,Base.G,Scar?Resized[1].AsRGBA32F()[P].R:0,Tattoo?Resized[2].AsRGBA32F()[P].R:0).ToFColor(false);
        }
        auto* Result=UTexture2D::CreateTransient(Width,Height,PF_B8G8R8A8,NAME_None,TConstArrayView64<uint8>(reinterpret_cast<uint8*>(Pixels.GetData()),Pixels.Num()*sizeof(FColor)));
        Result->SRGB=false;Result->CompressionSettings=TC_Masks;Result->UpdateResource();return Result;
    }
    template<class T>T* Node(UMaterial* Material)
    {auto* Result=NewObject<T>(Material);Material->GetExpressionCollection().AddExpression(Result);return Result;}
    FString Parameter(int32 I,const TCHAR* Suffix){return FString(TEXT("Odyssey"))+FOdysseyFaceDetails::SkinKey(I)+Suffix;}
    FExpressionInput Connect(UMaterialExpression* Expression,int32 Output=0){FExpressionInput Input;Input.Connect(Output,Expression);return Input;}
    UMaterialExpressionCustom* Mix(UMaterial* Master,const FExpressionInput& Original,const FExpressionInput& Mask,UMaterialExpression* Strength,UMaterialExpression* Value,bool Color)
    {
        auto* Result=Node<UMaterialExpressionCustom>(Master);Result->Code=TEXT("return lerp(Original, Value, saturate(Mask * Strength));");Result->OutputType=Color?CMOT_Float3:CMOT_Float1;
        Result->Inputs.Empty();for(const auto& Pair:TArray<TPair<FName,FExpressionInput>>{{TEXT("Original"),Original},{TEXT("Mask"),Mask},{TEXT("Strength"),Connect(Strength)},{TEXT("Value"),Connect(Value)}})
        {FCustomInput Input;Input.InputName=Pair.Key;Input.Input=Pair.Value;Result->Inputs.Add(Input);}return Result;
    }
    UMaterial* BuildMaster(UMaterial* Source)
    {
        auto* Master=DuplicateObject<UMaterial>(Source,GetTransientPackage());Master->ClearFlags(RF_Public|RF_Standalone);Master->SetFlags(RF_Transient);
        auto* Data=Master->GetEditorOnlyData();FExpressionInput Color,Roughness;
        UMaterialExpressionSetMaterialAttributes* Attributes=nullptr;
        if(Master->bUseMaterialAttributes)
        {
            auto* Read=Node<UMaterialExpressionGetMaterialAttributes>(Master);Read->MaterialAttributes=Data->MaterialAttributes;
            Color=Connect(Read,Read->CreateOrGetOutputAttribute(MP_BaseColor));Roughness=Connect(Read,Read->CreateOrGetOutputAttribute(MP_Roughness));
            Attributes=Node<UMaterialExpressionSetMaterialAttributes>(Master);Attributes->Inputs[0]=Data->MaterialAttributes;
        }
        else
        {
            Color=Data->BaseColor;Roughness=Data->Roughness;
            if(Data->BaseColor.UseConstant||!Color.Expression){auto* Constant=Node<UMaterialExpressionConstant3Vector>(Master);Constant->Constant=FLinearColor(Data->BaseColor.Constant);Color=Connect(Constant);}
            if(Data->Roughness.UseConstant||!Roughness.Expression){auto* Constant=Node<UMaterialExpressionConstant>(Master);Constant->R=Data->Roughness.UseConstant?Data->Roughness.Constant:.5f;Roughness=Connect(Constant);}
        }
        // The editable MetaHuman shader already uses the SM6 texture-resource
        // budget. Foundation/concealer use R/G; share its unused B/A channels
        // rather than adding resources or removing native skin detail.
        UTexture2D* PackedDefault=Foundation(Source);
        UMaterialExpressionTextureSampleParameter2D* Shared=nullptr;
        if(PackedDefault){Shared=Node<UMaterialExpressionTextureSampleParameter2D>(Master);Shared->ParameterName=PackedParameter;Shared->Texture=PackedDefault;Shared->AutoSetSampleType();}
        for(int32 I=0;I<2;++I)
        {
            auto* Mask=Shared;
            if(!Mask){Mask=Node<UMaterialExpressionTextureSampleParameter2D>(Master);Mask->ParameterName=*Parameter(I,TEXT("Mask"));Mask->Texture=LoadObject<UTexture2D>(nullptr,TEXT("/Engine/EngineResources/Black.Black"));Mask->AutoSetSampleType();}
            const FExpressionInput Channel=Connect(Mask,Shared?3+I:1);
            auto* Strength=Node<UMaterialExpressionScalarParameter>(Master);Strength->ParameterName=*Parameter(I,TEXT("Strength"));Strength->DefaultValue=0;
            auto* Tint=Node<UMaterialExpressionVectorParameter>(Master);Tint->ParameterName=*Parameter(I,TEXT("Color"));Tint->DefaultValue=FLinearColor::White;
            auto* Surface=Node<UMaterialExpressionScalarParameter>(Master);Surface->ParameterName=*Parameter(I,TEXT("Roughness"));Surface->DefaultValue=.5f;
            Color=Connect(Mix(Master,Color,Channel,Strength,Tint,true));Roughness=Connect(Mix(Master,Roughness,Channel,Strength,Surface,false));
        }
        if(Attributes){Attributes->ConnectInputAttribute(MP_BaseColor,Color.Expression,Color.OutputIndex);Attributes->ConnectInputAttribute(MP_Roughness,Roughness.Expression,Roughness.OutputIndex);Data->MaterialAttributes.Connect(0,Attributes);}
        else{Data->BaseColor.Connect(Color.OutputIndex,Color.Expression);Data->BaseColor.UseConstant=false;Data->Roughness.Connect(Roughness.OutputIndex,Roughness.Expression);Data->Roughness.UseConstant=false;}
        Master->PostEditChange();return Master;
    }
    UMaterialInterface* CopyParents(UMaterialInterface* Source,UMaterial* Master,UObject* Outer)
    {
        if(auto* Dynamic=Cast<UMaterialInstanceDynamic>(Source))return CopyParents(Dynamic->Parent,Master,Outer);
        if(auto* Instance=Cast<UMaterialInstanceConstant>(Source))
        {
            auto* Copy=DuplicateObject<UMaterialInstanceConstant>(Instance,Outer);Copy->ClearFlags(RF_Public|RF_Standalone);Copy->SetFlags(RF_Transient);
            // Duplicated MICs carry their old static shader resources. Reparent
            // with recaching enabled so the new graph actually reaches the GPU.
            Copy->SetParentEditorOnly(CopyParents(Instance->Parent,Master,Outer),true);Copy->PostEditChange();return Copy;
        }
        return Master;
    }
}
void FOdysseySkinDetails::Restore(USkeletalMesh* Mesh)
{
    if(!Mesh)return;
    for(auto& Slot:Mesh->GetMaterials())for(const auto& Layer:Layers)if(Slot.MaterialInterface==Layer.Material.Get()){Slot.MaterialInterface=Layer.Source.Get();break;}
}
bool FOdysseySkinDetails::Apply(USkeletalMesh* Mesh,const FOdysseyFaceDetails& Settings,FString& Status)
{
    if(!Mesh)return false;
    Restore(Mesh);
    UTexture2D* Masks[2]={};bool Active=false;
    for(int32 I=0;I<2;++I)if(!Settings.Skin[I].Mask.IsEmpty())
    {
        Masks[I]=LoadObject<UTexture2D>(nullptr,*Settings.Skin[I].Mask);
        if(!Masks[I]){Status=FString::Printf(TEXT("%s mask could not be loaded. Select a Texture2D using the face UV layout."),FOdysseyFaceDetails::SkinKey(I));return false;}
        Active|=Settings.Skin[I].Strength>0;
    }
    if(!Active)return true;
    bool Applied=false;
    for(auto& Slot:Mesh->GetMaterials())
    {
        // Restrict overlays to facial skin. Never colour teeth, eyes, tear lines,
        // eyelash cards, clothing, or the separately selected body skin.
        const FString Name=Slot.MaterialSlotName.ToString();if(!Name.Contains(TEXT("head"),ESearchCase::IgnoreCase)&&!Name.Contains(TEXT("skin"),ESearchCase::IgnoreCase))continue;
        auto* Source=Slot.MaterialInterface.Get();if(!Source||!Source->GetMaterial()||Source->GetMaterial()->MaterialDomain!=MD_Surface)continue;
        auto* Layer=Layers.FindByPredicate([Source](const auto& Item){return Item.Source.Get()==Source;});
        if(!Layer)
        {
            auto* Original=Source->GetMaterial();auto* Found=Masters.Find(Original);
            if(!Found)Found=&Masters.Add(Original,TStrongObjectPtr<UMaterial>(BuildMaster(Original)));
            // Keep the complete instance hierarchy: static switches, component
            // masks, subsurface profiles and base-property overrides all matter.
            auto* Parent=CopyParents(Source,Found->Get(),Mesh);
            FLayer New;New.Source.Reset(Source);New.Material.Reset(UMaterialInstanceDynamic::Create(Parent,Mesh));Layers.Add(MoveTemp(New));Layer=&Layers.Last();
        }
        auto* Material=Layer->Material.Get();Material->CopyMaterialUniformParameters(Source);
        if(Foundation(Source->GetMaterial()))
        {
            UTexture2D* Original=Foundation(Source);
            if(!Layer->PackedMask.IsValid()||Layer->PackedSources[0]!=Original||Layer->PackedSources[1]!=Masks[0]||Layer->PackedSources[2]!=Masks[1])
            {
                Layer->PackedMask.Reset(Original?PackMasks(Original,Masks[0],Masks[1]):nullptr);
                if(!Layer->PackedMask.IsValid()){Status=TEXT("Face masks require readable imported texture source data.");return false;}
                Layer->PackedSources[0]=Original;Layer->PackedSources[1]=Masks[0];Layer->PackedSources[2]=Masks[1];
            }
            Material->SetTextureParameterValue(PackedParameter,Layer->PackedMask.Get());
        }
        for(int32 I=0;I<2;++I)
        {
            if(Masks[I])Material->SetTextureParameterValue(*Parameter(I,TEXT("Mask")),Masks[I]);
            Material->SetScalarParameterValue(*Parameter(I,TEXT("Strength")),Masks[I]?Settings.Skin[I].Strength:0);
            Material->SetVectorParameterValue(*Parameter(I,TEXT("Color")),Settings.Skin[I].Color);
            Material->SetScalarParameterValue(*Parameter(I,TEXT("Roughness")),Settings.Skin[I].Roughness);
        }
        Slot.MaterialInterface=Material;Applied=true;
    }
    if(!Applied)Status=TEXT("Face detail masks require a facial skin material slot named head or skin.");
    return Applied;
}
