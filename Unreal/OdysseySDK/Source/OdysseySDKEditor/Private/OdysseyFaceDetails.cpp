// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceDetails.h"
#include "Dom/JsonObject.h"
#include "Misc/PackageName.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "AssetRegistry/AssetData.h"
#include "GroomBindingAsset.h"
#include "GroomAsset.h"
#include "GroomComponent.h"
#include "GroomRBFDeformer.h"
#include "Components/SkeletalMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "Engine/StaticMesh.h"
#include "Rendering/SkeletalMeshModel.h"
#include "Rendering/SkeletalMeshLODModel.h"
#include "Materials/MaterialInstanceDynamic.h"
#include "PreviewScene.h"
#include "AssetCompilingManager.h"
#include "RenderingThread.h"
#include "UObject/UnrealType.h"

const TCHAR* FOdysseyFaceDetails::GroomKey(int32 I)
{static const TCHAR* Keys[]={TEXT("Hair"),TEXT("Eyebrows"),TEXT("Eyelashes"),TEXT("Beards"),TEXT("Mustaches"),TEXT("Peachfuzz")};return Keys[I];}
const TCHAR* FOdysseyFaceDetails::GroomLabel(int32 I)
{static const TCHAR* Labels[]={TEXT("Scalp hair colour"),TEXT("Eyebrow grooms"),TEXT("Eyelashes"),TEXT("Beards"),TEXT("Mustaches"),TEXT("Facial hair / peach fuzz")};return Labels[I];}
const TCHAR* FOdysseyFaceDetails::SkinKey(int32 I){return I==0?TEXT("Scars"):TEXT("Tattoos");}
TArray<FString> FOdysseyFaceDetails::Discover(int32 I)
{
    auto& Registry=FModuleManager::LoadModuleChecked<FAssetRegistryModule>(TEXT("AssetRegistry")).Get();
    const FString Root=FString(TEXT("/MetaHumanCharacter/Optional/Grooms/Bindings/"))+GroomKey(I);
    Registry.ScanPathsSynchronous({Root},false);
    FARFilter Filter;Filter.PackagePaths.Add(*Root);Filter.bRecursivePaths=true;Filter.ClassPaths.Add(UGroomBindingAsset::StaticClass()->GetClassPathName());
    TArray<FAssetData> Assets;Registry.GetAssets(Filter,Assets);TArray<FString> Paths;
    for(const auto& Asset:Assets)Paths.Add(Asset.GetObjectPathString());Paths.Sort();return Paths;
}
namespace
{
    bool SameHead(USkeletalMesh* A,USkeletalMesh* B)
    {
        if(A==B)return true;if(!A||!B)return false;
        auto* X=A->GetImportedModel();auto* Y=B->GetImportedModel();if(!X||!Y||X->LODModels.IsEmpty()||Y->LODModels.IsEmpty())return false;
        const auto& L=X->LODModels[0];const auto& R=Y->LODModels[0];
        if(L.IndexBuffer!=R.IndexBuffer||L.Sections.Num()!=R.Sections.Num())return false;
        for(int32 S=0;S<L.Sections.Num();++S)
        {
            const auto& LV=L.Sections[S].SoftVertices;const auto& RV=R.Sections[S].SoftVertices;if(LV.Num()!=RV.Num())return false;
            for(int32 V=0;V<LV.Num();++V)if(!LV[V].Position.Equals(RV[V].Position,1.e-4f)||!LV[V].UVs[0].Equals(RV[V].UVs[0],1.e-5f))return false;
        }
        return true;
    }
    bool ReadPath(const FJsonObject& Root,const TCHAR* Key,FString& Path)
    {return !Root.HasField(Key)||(Root.TryGetStringField(Key,Path)&&Path.Len()<=1024&&(Path.IsEmpty()||FPackageName::IsValidObjectPath(Path)));}
    bool ReadNumber(const FJsonObject& Root,const TCHAR* Key,float& Value)
    {if(!Root.HasField(Key))return true;double Next=0;if(!Root.TryGetNumberField(Key,Next)||!FMath::IsFinite(Next)||Next<0||Next>1)return false;Value=Next;return true;}
    bool ReadColor(const FJsonObject& Root,FLinearColor& Color)
    {
        if(!Root.HasField(TEXT("Color")))return true;
        const TArray<TSharedPtr<FJsonValue>>* Values=nullptr;if(!Root.TryGetArrayField(TEXT("Color"),Values)||Values->Num()!=3)return false;
        for(int32 I=0;I<3;++I){double V=0;if(!(*Values)[I]->TryGetNumber(V)||!FMath::IsFinite(V)||V<0||V>1)return false;Color.Component(I)=V;}return true;
    }
    void WriteColor(FJsonObject& Root,const FLinearColor& C)
    {Root.SetArrayField(TEXT("Color"),{MakeShared<FJsonValueNumber>(C.R),MakeShared<FJsonValueNumber>(C.G),MakeShared<FJsonValueNumber>(C.B)});}
}
bool FOdysseyFaceDetails::Read(const FJsonObject& Root)
{
    auto Next=*this;
    for(bool IsSkin:{false,true})
    {
        const TCHAR* Key=IsSkin?TEXT("SkinDetails"):TEXT("FacialGrooms");if(!Root.HasField(Key))continue;
        const TSharedPtr<FJsonObject>* Object=nullptr;if(!Root.TryGetObjectField(Key,Object)||!Object||!Object->IsValid())return false;
        for(const auto& Pair:(*Object)->Values)
        {
            int32 I=0;for(;I<(IsSkin?2:6);++I)if(Pair.Key==(IsSkin?SkinKey(I):GroomKey(I)))break;
            const TSharedPtr<FJsonObject>* Entry=nullptr;if(I==(IsSkin?2:6)||!Pair.Value->TryGetObject(Entry)||!Entry||!Entry->IsValid())return false;
            const auto& Value=**Entry;
            if(IsSkin)
            {auto& S=Next.Skin[I];if(!ReadPath(Value,TEXT("Mask"),S.Mask)||!ReadColor(Value,S.Color)||!ReadNumber(Value,TEXT("Strength"),S.Strength)||!ReadNumber(Value,TEXT("Roughness"),S.Roughness))return false;}
            else
            {
                auto& S=Next.Grooms[I];if(!ReadPath(Value,TEXT("Asset"),S.Asset)||!ReadColor(Value,S.Color)||!ReadNumber(Value,TEXT("Melanin"),S.Melanin)||!ReadNumber(Value,TEXT("Redness"),S.Redness)||!ReadNumber(Value,TEXT("Roughness"),S.Roughness))return false;
                if(Value.HasField(TEXT("OverrideColor"))&&(!Value.HasTypedField<EJson::Boolean>(TEXT("OverrideColor"))||!Value.TryGetBoolField(TEXT("OverrideColor"),S.OverrideColor)))return false;
            }
        }
    }
    *this=MoveTemp(Next);return true;
}
void FOdysseyFaceDetails::Write(FJsonObject& Root) const
{
    auto Hair=MakeShared<FJsonObject>();auto Details=MakeShared<FJsonObject>();
    for(int32 I=0;I<6;++I)
    {
        const auto& S=Grooms[I];auto Entry=MakeShared<FJsonObject>();Entry->SetStringField(TEXT("Asset"),S.Asset);Entry->SetBoolField(TEXT("OverrideColor"),S.OverrideColor);WriteColor(*Entry,S.Color);
        Entry->SetNumberField(TEXT("Melanin"),S.Melanin);Entry->SetNumberField(TEXT("Redness"),S.Redness);Entry->SetNumberField(TEXT("Roughness"),S.Roughness);Hair->SetObjectField(GroomKey(I),Entry);
    }
    for(int32 I=0;I<2;++I)
    {const auto& S=Skin[I];auto Entry=MakeShared<FJsonObject>();Entry->SetStringField(TEXT("Mask"),S.Mask);WriteColor(*Entry,S.Color);Entry->SetNumberField(TEXT("Strength"),S.Strength);Entry->SetNumberField(TEXT("Roughness"),S.Roughness);Details->SetObjectField(SkinKey(I),Entry);}
    Root.SetObjectField(TEXT("FacialGrooms"),Hair);Root.SetObjectField(TEXT("SkinDetails"),Details);
}

FOdysseyPreviewGroom::~FOdysseyPreviewGroom(){Detach();}
void FOdysseyPreviewGroom::Detach()
{
    if(!Scene&&!Component&&!Binding.IsValid())return;
    if(Component&&Scene){Scene->RemoveComponent(Component);Component->DestroyComponent();}Component=nullptr;
    if(Binding.IsValid()&&Binding->IsCompiling())FAssetCompilingManager::Get().FinishCompilationForObjects({Binding.Get()});
    FlushRenderingCommands();Binding.Reset();Groom.Reset();Materials.Empty();Scene=nullptr;Face=nullptr;Pending=false;Building=false;Path.Empty();
}
bool FOdysseyPreviewGroom::Set(FPreviewScene& InScene,USkeletalMeshComponent* InFace,const FString& InPath,FString& Status)
{
    if(Updating||!InFace)return false;
    if(InPath.IsEmpty()&&Path.IsEmpty()&&!Component)return true;
    if(Scene==&InScene&&Face==InFace&&Path==InPath)return true;
    TGuardValue<bool> Guard(Updating,true);
    if(InPath.IsEmpty()){Detach();return true;}
    auto* Source=LoadObject<UGroomBindingAsset>(nullptr,*InPath);
    if(!Source||!Source->GetGroom()){Status=TEXT("Select a groom binding asset with a source head, or a binding already made for this face.");return false;}
    if(!Source->GetSourceSkeletalMesh()&&!SameHead(Source->GetTargetSkeletalMesh(),InFace->GetSkeletalMeshAsset()))
    {
        // Preview faces are duplicates. A pre-fitted binding is usable only when
        // its target has exactly the same reference geometry; otherwise it needs a source mesh.
        Status=TEXT("This custom groom needs a binding with its source head for fitting to the preview face.");return false;
    }
    Detach();Binding.Reset(DuplicateObject<UGroomBindingAsset>(Source,GetTransientPackage()));Binding->ClearFlags(RF_Public|RF_Standalone);
    Binding->SetTargetSkeletalMesh(InFace->GetSkeletalMeshAsset());Scene=&InScene;Face=InFace;Path=InPath;Pending=true;
    Status=TEXT("Fitting groom to the preview face.");return true;
}
bool FOdysseyPreviewGroom::Ready() const{return Component&&Binding.IsValid()&&!Binding->IsCompiling()&&Binding->IsValid()&&Component->SceneProxy;}
void FOdysseyPreviewGroom::Tick(FString& Status)
{
    if(Updating||!Pending||!Binding.IsValid())return;
    TGuardValue<bool> Guard(Updating,true);
    if(!Building&&Binding->GetGroom()->IsValid()&&!Binding->GetTargetSkeletalMesh()->IsCompiling()&&(!Binding->GetSourceSkeletalMesh()||!Binding->GetSourceSkeletalMesh()->IsCompiling()))
    {
        Building=true;auto* Source=Binding->GetGroom();
        for(const auto& Group:Source->GetHairGroupsInterpolation())if(Group.DecimationSettings.VertexDecimation!=1.f||Group.DecimationSettings.CurveDecimation!=1.f)
        {Status=TEXT("This groom needs its original, undecimated source for fitting.");Pending=false;return;}
        FlushRenderingCommands();Groom.Reset(DuplicateObject<UGroomAsset>(Source,GetTransientPackage()));Groom->ClearFlags(RF_Public|RF_Standalone);Groom->PostLoad();FlushRenderingCommands();
        for(auto& Cards:Groom->GetHairGroupsCards())if(Cards.ImportedMesh){Cards.ImportedMesh=DuplicateObject<UStaticMesh>(Cards.ImportedMesh,GetTransientPackage());Cards.ImportedMesh->ClearFlags(RF_Public|RF_Standalone);}
        for(auto& Mesh:Groom->GetHairGroupsMeshes())if(Mesh.ImportedMesh){Mesh.ImportedMesh=DuplicateObject<UStaticMesh>(Mesh.ImportedMesh,GetTransientPackage());Mesh.ImportedMesh->ClearFlags(RF_Public|RF_Standalone);}
        if(Binding->GetSourceSkeletalMesh())FGroomRBFDeformer().GetRBFDeformedGroomAsset(Source,Binding.Get(),nullptr,0.f,Groom.Get());
        FPropertyChangedEvent Changed(UGroomAsset::StaticClass()->FindPropertyByName(UGroomAsset::GetHairGroupsCardsMemberName()));Groom->PostEditChangeProperty(Changed);FlushRenderingCommands();
        Binding->SetGroom(Groom.Get());Binding->SetSourceSkeletalMesh(nullptr);Binding->Build();
    }
    if(Building&&!Binding->IsCompiling())
    {
        if(!Component&&Binding->IsValid())
        {
            Component=NewObject<UGroomComponent>();Component->SetupAttachment(Face);Component->SetForcedLOD(0);Component->SimulationSettings.bOverrideSettings=true;Component->SetEnableSimulation(false);
            Component->SetGroomAsset(Groom.Get(),Binding.Get(),false);Scene->AddComponent(Component,FTransform::Identity);
            for(int32 I=0;I<Component->GetNumMaterials();++I)Materials.Emplace(Component->GetMaterial(I));
            ApplyStyle(Style);
        }
        if(Ready()){Status=TEXT("Groom ready. Bound to the animated face.");Pending=false;}
        else if(!Binding->IsValid()){Status=TEXT("Groom binding failed. Select another compatible binding.");Pending=false;}
    }
}
void FOdysseyPreviewGroom::ApplyStyle(const FOdysseyGroomStyle& Next)
{
    Style=Next;if(!Component)return;
    for(int32 I=0;I<Materials.Num();++I)
    {
        if(!Style.OverrideColor){Component->SetMaterial(I,Materials[I].Get());continue;}
        auto* Material=Cast<UMaterialInstanceDynamic>(Component->GetMaterial(I));
        if(!Material||Material==Materials[I].Get()){Material=UMaterialInstanceDynamic::Create(Materials[I].Get(),Component);Component->SetMaterial(I,Material);}
        if(!Material)continue;
        // Native strand materials use HairDye; eyelash cards use DyeColor.
        for(FName Key:{FName(TEXT("HairDye")),FName(TEXT("DyeColor"))})
        {FLinearColor Existing;if(Material->GetVectorParameterValue(FMaterialParameterInfo(Key),Existing))Material->SetVectorParameterValue(Key,Style.Color);}
        Material->SetScalarParameterValue(TEXT("HairMelanin"),Style.Melanin);Material->SetScalarParameterValue(TEXT("HairRedness"),Style.Redness);Material->SetScalarParameterValue(TEXT("HairRoughness"),Style.Roughness);
        float Existing;if(Material->GetScalarParameterValue(FMaterialParameterInfo(TEXT("Roughness")),Existing))Material->SetScalarParameterValue(TEXT("Roughness"),Style.Roughness);
    }
}
