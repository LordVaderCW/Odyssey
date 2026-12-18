// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceAppearance.h"
#include "Engine/SkeletalMesh.h"
#include "Materials/MaterialInstanceDynamic.h"

const TArray<FOdysseyAppearanceParameter>& FOdysseyFaceAppearance::MaterialParameters()
{
    // Parameter names come from UE 5.6 MetaHumanCharacterSkinMaterials and native skin shaders.
    static const TArray<FOdysseyAppearanceParameter> Values={
        {TEXT("Iris Color Multiply"),TEXT("Iris tint"),0,1,false,true},
        {TEXT("Iris Primary Color Hue"),TEXT("Iris primary hue"),0,1,false,false},
        {TEXT("Iris Primary Color Value"),TEXT("Iris primary brightness"),0,1,false,false},
        {TEXT("Iris Secondary Color Hue"),TEXT("Iris secondary hue"),0,1,false,false},
        {TEXT("Iris Secondary Color Value"),TEXT("Iris secondary brightness"),0,1,false,false},
        {TEXT("Iris Global Saturation"),TEXT("Iris saturation"),0,4,false,false},
        {TEXT("Iris Rotation"),TEXT("Iris rotation"),0,1,false,false},
        {TEXT("Iris Shadow Details Amount"),TEXT("Iris detail"),0,1,false,false},
        {TEXT("Limbal Ring Size"),TEXT("Iris outer ring size"),0,1,false,false},
        {TEXT("Limbal Ring Color (Mult)"),TEXT("Iris outer ring colour"),0,1,false,true},
        {TEXT("Pupil Dilation"),TEXT("Pupil dilation"),.5f,1.5f,false,false},
        {TEXT("Sclera Color Multiply"),TEXT("Eye white tint"),0,1,false,true},
        {TEXT("Sclera Irritation Veins Opacity"),TEXT("Vein intensity"),0,2,false,false},
        {TEXT("Sclera Irritation Area Size"),TEXT("Vein coverage"),0,1,false,false},
        {TEXT("ShadowMultiply"),TEXT("Eye socket shadow strength"),0,1,false,false},
        {TEXT("TopShadow_Radius"),TEXT("Upper eye shadow coverage"),0,1,false,false},
        {TEXT("TopShadow_Hardness"),TEXT("Upper eye shadow hardness"),0,1,false,false},
        {TEXT("Basecolor Global Multiply Post-Bake"),TEXT("Skin tint"),0,1,true,true,TEXT("Basecolor Global Multiply")},
        {TEXT("Basecolor Global Hue Post-Bake"),TEXT("Skin hue"),0,1,true,false,TEXT("Basecolor Global Hue")},
        {TEXT("Basecolor Global Saturation Post-Bake"),TEXT("Skin saturation"),0,2,true,false,TEXT("Basecolor Global Saturation")},
        {TEXT("Roughness UI Multiply"),TEXT("Skin roughness"),0,2,true,false}
    };return Values;
}
namespace
{
    bool ReadParameter(UMaterialInterface* Material,const FOdysseyAppearanceParameter& Parameter,FName& Name,float& Scalar,FLinearColor& Color)
    {
        if(!Material)return false;
        // Editable MetaHuman shaders expose both sets, even though the post-bake
        // function is bypassed when Use Baked Material is false. Existence alone
        // therefore cannot identify the parameter that actually renders.
        bool Baked=false;FGuid SwitchGuid;
        const bool LiveSkin=Parameter.Skin&&Parameter.Alternate&&
            Material->GetStaticSwitchParameterValue(FMaterialParameterInfo(TEXT("Use Baked Material")),Baked,SwitchGuid)&&!Baked;
        const TCHAR* First=LiveSkin?Parameter.Alternate:Parameter.Name;
        const TCHAR* Second=LiveSkin?Parameter.Name:Parameter.Alternate;
        for(const TCHAR* Candidate:{First,Second})if(Candidate)
        {
            Name=Candidate;
            if(Parameter.Color?Material->GetVectorParameterValue(FMaterialParameterInfo(Name),Color):Material->GetScalarParameterValue(FMaterialParameterInfo(Name),Scalar))return true;
        }
        return false;
    }
}
bool FOdysseyFaceAppearance::SupportsMaterialParameter(const FOdysseyAppearanceParameter& Parameter) const
{
    for(auto* Mesh:{Head.Get(),Body.Get()})if(Mesh)for(const auto& Slot:Mesh->GetMaterials())
    {FName Name;float Value=0;FLinearColor Color;if(ReadParameter(Slot.MaterialInterface,Parameter,Name,Value,Color))return true;}
    return false;
}
float FOdysseyFaceAppearance::MaterialScalar(const FOdysseyAppearanceParameter& Parameter) const
{
    if(const float* Override=MaterialScalars.Find(Parameter.Name))return *Override;
    for(auto* Mesh:{Head.Get(),Body.Get()})if(Mesh)for(const auto& Slot:Mesh->GetMaterials())
    {FName Name;float Value=0;FLinearColor Color;if(ReadParameter(Slot.MaterialInterface,Parameter,Name,Value,Color))return Value;}
    return 0;
}
FLinearColor FOdysseyFaceAppearance::MaterialColor(const FOdysseyAppearanceParameter& Parameter) const
{
    if(const FLinearColor* Override=MaterialColors.Find(Parameter.Name))return *Override;
    for(auto* Mesh:{Head.Get(),Body.Get()})if(Mesh)for(const auto& Slot:Mesh->GetMaterials())
    {FName Name;float Value=0;FLinearColor Color;if(ReadParameter(Slot.MaterialInterface,Parameter,Name,Value,Color))return Color;}
    return FLinearColor::White;
}
void FOdysseyFaceAppearance::ApplyMaterialOverrides()
{
    SkinDetails.Restore(Head.Get());
    for(auto It=MaterialDefaults.CreateIterator();It;++It)if(!It.Key().IsValid())It.RemoveCurrent();
    for(auto* Mesh:{Head.Get(),Body.Get()})if(Mesh)for(auto& Slot:Mesh->GetMaterials())
    {
        UMaterialInterface* Source=Slot.MaterialInterface;if(!Source)continue;
        auto* Material=Cast<UMaterialInstanceDynamic>(Source);
        if(!Material||!MaterialDefaults.Contains(Material))
        {
            FOdysseyAppearanceDefaults Defaults;
            for(const auto& Parameter:MaterialParameters())
            {
                FName Name;float Value=0;FLinearColor Color;
                if(ReadParameter(Source,Parameter,Name,Value,Color))
                {if(Parameter.Color)Defaults.Colors.Add(Name,Color);else Defaults.Scalars.Add(Name,Value);}
            }
            if(Defaults.Scalars.IsEmpty()&&Defaults.Colors.IsEmpty())continue;
            // Duplicate native MIDs so neither the installed preset nor another preview is modified.
            Material=Material?DuplicateObject<UMaterialInstanceDynamic>(Material,Mesh):UMaterialInstanceDynamic::Create(Source,Mesh);
            Slot.MaterialInterface=Material;MaterialDefaults.Add(Material,MoveTemp(Defaults));
        }
        const auto& Defaults=MaterialDefaults.FindChecked(Material);
        for(const auto& Pair:Defaults.Scalars)Material->SetScalarParameterValue(Pair.Key,Pair.Value);
        for(const auto& Pair:Defaults.Colors)Material->SetVectorParameterValue(Pair.Key,Pair.Value);
        for(const auto& Parameter:MaterialParameters())
        {
            FName Name;float Value=0;FLinearColor Color;
            if(!ReadParameter(Material,Parameter,Name,Value,Color))continue;
            if(Parameter.Color){if(const auto* Override=MaterialColors.Find(Parameter.Name))Material->SetVectorParameterValue(Name,*Override);}
            else if(const auto* Override=MaterialScalars.Find(Parameter.Name))Material->SetScalarParameterValue(Name,*Override);
        }
    }
    SkinDetails.Apply(Head.Get(),Details,Status);
}
void FOdysseyFaceAppearance::ResetMaterialOverrides(bool Skin)
{
    for(const auto& Parameter:MaterialParameters())if(Parameter.Skin==Skin)
    {MaterialScalars.Remove(Parameter.Name);MaterialColors.Remove(Parameter.Name);}
    ApplyMaterialOverrides();
}
