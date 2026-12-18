// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyCharacterAssembly.h"
#include "PreviewScene.h"
#include "Components/PoseableMeshComponent.h"
#include "Components/SkeletalMeshComponent.h"
#include "Components/StaticMeshComponent.h"
#include "Engine/SkeletalMesh.h"
#include "Engine/StaticMesh.h"
#include "Materials/MaterialInterface.h"
#include "Materials/Material.h"
#include "Materials/MaterialExpressionConstant3Vector.h"
#include "MetaHumanWardrobeItem.h"
#include "ChaosClothAsset/ClothAssetBase.h"
#include "ChaosOutfitAsset/OutfitAsset.h"
#include "ChaosOutfitAsset/CollectionOutfitFacade.h"
#include "Dataflow/DataflowObject.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "AssetRegistry/AssetData.h"
#include "AssetCompilingManager.h"
#include "RenderingThread.h"
#include "Dom/JsonObject.h"
#include "Misc/PackageName.h"

const TArray<FString>& FOdysseyCharacterParts::Categories()
{
    static const TArray<FString> Names={TEXT("Headwear"),TEXT("Facial accessories"),TEXT("Ear accessories"),TEXT("Piercings"),TEXT("Upper body"),TEXT("Lower body"),TEXT("Belts"),TEXT("Feet"),TEXT("Capes or cloaks"),TEXT("Additional attachments")};
    return Names;
}
bool FOdysseyCharacterParts::Read(const FJsonObject& Root)
{
    auto Next=*this;
    auto Path=[](const FString& Value){return Value.Len()<=1024&&(Value.IsEmpty()||FPackageName::IsValidObjectPath(Value));};
    if(Root.HasField(TEXT("ShowBody"))&&(!Root.HasTypedField<EJson::Boolean>(TEXT("ShowBody"))||!Root.TryGetBoolField(TEXT("ShowBody"),Next.ShowBody)))return false;
    if(Root.HasField(TEXT("Body"))&&(!Root.TryGetStringField(TEXT("Body"),Next.Body)||!Path(Next.Body)))return false;
    if(Root.HasField(TEXT("BodySkin"))&&(!Root.TryGetStringField(TEXT("BodySkin"),Next.BodySkin)||!Path(Next.BodySkin)))return false;
    const TCHAR* Dimensions[]={TEXT("BodyWidth"),TEXT("BodyDepth"),TEXT("BodyHeight")};
    for(int32 I=0;I<3;++I)if(Root.HasField(Dimensions[I])&&(!Root.TryGetNumberField(Dimensions[I],Next.BodyDimensions[I])||!FMath::IsFinite(Next.BodyDimensions[I])||Next.BodyDimensions[I]<.75||Next.BodyDimensions[I]>1.25))return false;
    if(Root.HasField(TEXT("Clothing")))
    {
        const TArray<TSharedPtr<FJsonValue>>* Array=nullptr;
        if(!Root.HasTypedField<EJson::Array>(TEXT("Clothing"))||!Root.TryGetArrayField(TEXT("Clothing"),Array)||Array->Num()>32)return false;
        Next.Clothing.Empty();
        for(const auto& Value:*Array)
        {
            const TSharedPtr<FJsonObject>* Object=nullptr;if(!Value->TryGetObject(Object)||!Object->IsValid())return false;
            const auto& O=**Object;FOdysseyWearable Item;FString Bone;
            if(!O.TryGetStringField(TEXT("Category"),Item.Category)||!Categories().Contains(Item.Category)||!O.TryGetStringField(TEXT("Asset"),Item.Asset)||Item.Asset.IsEmpty()||!Path(Item.Asset))return false;
            if(O.HasField(TEXT("Bone"))){if(!O.TryGetStringField(TEXT("Bone"),Bone)||Bone.Len()>128)return false;Item.Bone=FName(*Bone);}
            double Numbers[]={0,0,0,0,0,0,1};const TCHAR* Keys[]={TEXT("X"),TEXT("Y"),TEXT("Z"),TEXT("Pitch"),TEXT("Yaw"),TEXT("Roll"),TEXT("Scale")};
            for(int32 I=0;I<7;++I)if(O.HasField(Keys[I])&&(!O.TryGetNumberField(Keys[I],Numbers[I])||!FMath::IsFinite(Numbers[I])||FMath::Abs(Numbers[I])>1000))return false;
            if(Numbers[6]<.01||Numbers[6]>10)return false;
            Item.Offset=FVector(Numbers[0],Numbers[1],Numbers[2]);Item.Rotation=FRotator(Numbers[3],Numbers[4],Numbers[5]);Item.Scale=Numbers[6];Next.Clothing.Add(Item);
        }
    }
    *this=MoveTemp(Next);return true;
}
void FOdysseyCharacterParts::Write(FJsonObject& Root) const
{
    Root.SetBoolField(TEXT("ShowBody"),ShowBody);Root.SetStringField(TEXT("Body"),Body);
    Root.SetStringField(TEXT("BodySkin"),BodySkin);
    Root.SetNumberField(TEXT("BodyWidth"),BodyDimensions.X);Root.SetNumberField(TEXT("BodyDepth"),BodyDimensions.Y);Root.SetNumberField(TEXT("BodyHeight"),BodyDimensions.Z);
    TArray<TSharedPtr<FJsonValue>> Array;
    for(const auto& Item:Clothing)
    {
        auto O=MakeShared<FJsonObject>();O->SetStringField(TEXT("Category"),Item.Category);O->SetStringField(TEXT("Asset"),Item.Asset);O->SetStringField(TEXT("Bone"),Item.Bone.ToString());
        const double Numbers[]={Item.Offset.X,Item.Offset.Y,Item.Offset.Z,Item.Rotation.Pitch,Item.Rotation.Yaw,Item.Rotation.Roll,Item.Scale};const TCHAR* Keys[]={TEXT("X"),TEXT("Y"),TEXT("Z"),TEXT("Pitch"),TEXT("Yaw"),TEXT("Roll"),TEXT("Scale")};
        for(int32 I=0;I<7;++I)O->SetNumberField(Keys[I],Numbers[I]);Array.Add(MakeShared<FJsonValueObject>(O));
    }
    Root.SetArrayField(TEXT("Clothing"),Array);
}
FOdysseyCharacterAssembly::FOdysseyCharacterAssembly(FPreviewScene& Shaded,FPreviewScene& Inspection,USkeletalMeshComponent* InHead):LeftScene(&Shaded),RightScene(&Inspection),Head(InHead){}
namespace
{
    void RemovePart(FPreviewScene* Scene,USceneComponent* Component){if(Component){Scene->RemoveComponent(Component);Component->DestroyComponent();}}
    void InspectionMaterial(UMeshComponent* Component)
    {
        static TWeakObjectPtr<UMaterial> Cached;
        if(!Cached.IsValid())
        {
            auto* Wire=NewObject<UMaterial>(GetTransientPackage(),NAME_None,RF_Transient);
            auto* Color=NewObject<UMaterialExpressionConstant3Vector>(Wire);Color->Constant=FLinearColor(.35f,.65f,.85f);
            Wire->GetExpressionCollection().AddExpression(Color);Wire->GetEditorOnlyData()->EmissiveColor.Expression=Color;
            Wire->Wireframe=true;Wire->bUsedWithSkeletalMesh=true;Wire->BlendMode=BLEND_Translucent;Wire->GetEditorOnlyData()->Opacity.Constant=1;
            Wire->SetShadingModel(MSM_Unlit);Wire->PostEditChange();Cached=Wire;
        }
        for(int32 I=0;I<Component->GetNumMaterials();++I)Component->SetMaterial(I,Cached.Get());
    }
}
FOdysseyCharacterAssembly::~FOdysseyCharacterAssembly(){ClearClothing();RemovePart(LeftScene,BodyLeft);RemovePart(RightScene,BodyRight);FlushRenderingCommands();}
void FOdysseyCharacterAssembly::ClearClothing()
{
    for(const auto& P:Pieces){RemovePart(LeftScene,P->Left);RemovePart(RightScene,P->Right);RemovePart(LeftScene,P->StaticLeft);RemovePart(RightScene,P->StaticRight);}
    FlushRenderingCommands();Pieces.Empty();
}
UPoseableMeshComponent* FOdysseyCharacterAssembly::MakeMesh(FPreviewScene& Scene,USkeletalMesh* Mesh)
{
    auto* C=NewObject<UPoseableMeshComponent>();C->SetSkinnedAssetAndUpdate(Mesh);C->SetCollisionEnabled(ECollisionEnabled::NoCollision);C->SetForcedLOD(1);Scene.AddComponent(C,FTransform::Identity);return C;
}
bool FOdysseyCharacterAssembly::CompatibleBody(const USkeletalMesh* Mesh,FString& Reason)
{
    if(!Mesh){Reason=TEXT("No body mesh is available for this character.");return false;}
    if(!Mesh->GetSkeleton()){Reason=TEXT("The body mesh needs an assigned Unreal Skeleton asset.");return false;}
    for(const TCHAR* Name:{TEXT("pelvis"),TEXT("spine_01"),TEXT("neck_01"),TEXT("head")})
        if(Mesh->GetRefSkeleton().FindBoneIndex(Name)==INDEX_NONE){Reason=FString::Printf(TEXT("Body needs a compatible MetaHuman skeleton (missing %s). Retarget the asset in Unreal first."),Name);return false;}
    return true;
}
bool FOdysseyCharacterAssembly::SetBody(USkeletalMesh* Mesh)
{
    if(Mesh&&!CompatibleBody(Mesh,Status))return false;
    FittedClothing.Empty();
    RemovePart(LeftScene,BodyLeft);RemovePart(RightScene,BodyRight);BodyLeft=BodyRight=nullptr;
    if(Mesh){BodyLeft=MakeMesh(*LeftScene,Mesh);BodyRight=MakeMesh(*RightScene,Mesh);InspectionMaterial(BodyRight);Status=TEXT("Body follows the head, neck and shared upper-body joints.");}
    else Status=TEXT("Head-only preview.");
    SetBodyVisible(BodyVisible);
    return true;
}
void FOdysseyCharacterAssembly::SetBodyVisible(bool Visible)
{
    BodyVisible=Visible;
    if(BodyLeft){BodyLeft->SetVisibility(Visible);BodyRight->SetVisibility(Visible);}
    for(const auto& P:Pieces)
    {
        const bool Show=Visible||FOdysseyCharacterParts::Categories().IndexOfByKey(P->Settings.Category)<4;
        if(P->Left){P->Left->SetVisibility(Show);P->Right->SetVisibility(Show);}
        if(P->StaticLeft){P->StaticLeft->SetVisibility(Show);P->StaticRight->SetVisibility(Show);}
    }
}
bool FOdysseyCharacterAssembly::CopyPose(UPoseableMeshComponent* Target,USkinnedMeshComponent* Main,USkinnedMeshComponent* Face)
{
    if(!Target||!Main||!Target->GetSkinnedAsset()||!Main->GetSkinnedAsset())return false;
    const auto& Ref=Target->GetSkinnedAsset()->GetRefSkeleton();const auto& MainRef=Main->GetSkinnedAsset()->GetRefSkeleton();
    const auto& MainPose=Main->GetComponentSpaceTransforms();TArray<FTransform> ComponentPose;ComponentPose.SetNum(Ref.GetNum());
    Target->BoneSpaceTransforms=Ref.GetRefBonePose();int32 Mapped=0;
    for(int32 I=0;I<Ref.GetNum();++I)
    {
        const FName Name=Ref.GetBoneName(I);const int32 Parent=Ref.GetParentIndex(I);const FTransform* Source=nullptr;
        if(Face&&Face->GetSkinnedAsset()){const int32 J=Face->GetSkinnedAsset()->GetRefSkeleton().FindBoneIndex(Name);if(Face->GetComponentSpaceTransforms().IsValidIndex(J))Source=&Face->GetComponentSpaceTransforms()[J];}
        if(!Source){const int32 J=MainRef.FindBoneIndex(Name);if(MainPose.IsValidIndex(J))Source=&MainPose[J];}
        if(Source){ComponentPose[I]=*Source;Target->BoneSpaceTransforms[I]=Parent==INDEX_NONE?*Source:Source->GetRelativeTransform(ComponentPose[Parent]);++Mapped;}
        else ComponentPose[I]=Parent==INDEX_NONE?Target->BoneSpaceTransforms[I]:Target->BoneSpaceTransforms[I]*ComponentPose[Parent];
    }
    Target->SetWorldTransform(Main->GetComponentTransform());Target->RefreshBoneTransforms();Target->UpdateBounds();Target->MarkRenderDynamicDataDirty();return Mapped>1;
}
bool FOdysseyCharacterAssembly::SetClothing(const TArray<FOdysseyWearable>& Items)
{
    if(Items.Num()&&(!Head||!Head->GetSkinnedAsset())){Status=TEXT("Load a compatible character before adding clothing.");return false;}
    if(Items.Num()>32){Status=TEXT("A preview supports up to 32 clothing and accessory items.");return false;}
    bool SameAssets=Items.Num()==Pieces.Num();
    for(int32 I=0;SameAssets&&I<Items.Num();++I)SameAssets=Items[I].Asset==Pieces[I]->Settings.Asset;
    if(SameAssets)
    {
        for(int32 I=0;I<Items.Num();++I)if(Pieces[I]->StaticLeft&&Head->GetBoneIndex(Items[I].Bone)==INDEX_NONE&&(!BodyLeft||BodyLeft->GetBoneIndex(Items[I].Bone)==INDEX_NONE)){Status=TEXT("Select a valid attachment bone for this rigid accessory.");return false;}
        for(int32 I=0;I<Items.Num();++I)Pieces[I]->Settings=Items[I];
        return true;
    }
    // Validate and load everything before removing the current outfit.
    TArray<TUniquePtr<FPiece>> Next;
    for(const auto& Item:Items)
    {
        UObject* Asset=LoadObject<UObject>(nullptr,*Item.Asset);
        if(auto* Wardrobe=Cast<UMetaHumanWardrobeItem>(Asset))Asset=Wardrobe->PrincipalAsset.LoadSynchronous();
        auto Piece=MakeUnique<FPiece>();Piece->Settings=Item;auto* Mesh=Cast<USkeletalMesh>(Asset);auto* Static=Cast<UStaticMesh>(Asset);
        for(const auto& Existing:Pieces)if(Existing->Settings.Asset==Item.Asset&&Existing->Mesh.IsValid()){Piece->Mesh.Reset(Existing->Mesh.Get());Mesh=Piece->Mesh.Get();break;}
        if(!Mesh)if(auto* Cached=FittedClothing.Find(Item.Asset)){Piece->Mesh.Reset(Cached->Get());Mesh=Piece->Mesh.Get();}
        if(auto* Cloth=Cast<UChaosClothAssetBase>(Asset);Cloth&&!Mesh)
        {
            TStrongObjectPtr<UChaosOutfitAsset> Fitted;
            TStrongObjectPtr<UChaosOutfitAsset> UsableSizes;
            if(auto* Outfit=Cast<UChaosOutfitAsset>(Cloth);Outfit&&BodyLeft)
            {
                // Some installed packs contain size variants whose source body is absent.
                // Keep only usable variants in a transient outfit; never rewrite the pack.
                if(const UChaosOutfit* Source=Outfit->GetOutfit())
                {
                    UE::Chaos::OutfitAsset::FCollectionOutfitConstFacade Sizes(Source->GetOutfitCollection());
                    if(Sizes.IsValid())
                    {
                        TStrongObjectPtr<UChaosOutfit> Available(NewObject<UChaosOutfit>());int32 Valid=0;
                        for(int32 I=0;I<Sizes.GetNumBodySizes();++I)
                        {
                            const auto Paths=Sizes.GetBodySizeBodyPartsSkeletalMeshes(I);bool Exists=!Paths.IsEmpty();
                            for(const auto& Path:Paths)Exists&=FindObject<USkeletalMesh>(nullptr,*Path)!=nullptr||FPackageName::DoesPackageExist(FPackageName::ObjectPathToPackageName(Path));
                            if(Exists){Available->Append(*Source,Sizes.GetBodySizeName(I));++Valid;}
                        }
                        UE_LOG(LogTemp,Display,TEXT("Odyssey outfit %s: %d/%d usable body sizes, %d pieces"),*Item.Asset,Valid,Sizes.GetNumBodySizes(),Source->GetPieces().Num());
                        if(Valid>0&&Valid<Sizes.GetNumBodySizes()){UsableSizes.Reset(NewObject<UChaosOutfitAsset>());UsableSizes->Build(Available.Get());Outfit=UsableSizes.Get();}
                    }
                }
                if(auto* Dataflow=LoadObject<UDataflow>(nullptr,TEXT("/ChaosOutfitAsset/ResizeOutfitTemplate.ResizeOutfitTemplate")))
                {
                    auto* FitBody=ClothingFitBody?ClothingFitBody():Cast<USkeletalMesh>(BodyLeft->GetSkinnedAsset());
                    if(!FitBody){Status=TEXT("Could not prepare the body for native outfit fitting.");return false;}
                    FAssetCompilingManager::Get().FinishAllCompilation();FlushRenderingCommands();
                    Fitted.Reset(NewObject<UChaosOutfitAsset>());Fitted->SetDataflow(Dataflow);
                    auto& Variables=Fitted->GetDataflowInstance().GetVariableOverrides();
                    if(!Variables.OverrideVariableObject(TEXT("TargetBody"),FitBody)||!Variables.OverrideVariableObject(TEXT("ResizableOutfit"),Outfit)){Status=TEXT("The installed outfit fitter does not accept the body and clothing inputs.");return false;}
                    Variables.OverrideVariableBool(TEXT("StripSimMesh"),true);
                    if(!Fitted->GetDataflowInstance().UpdateOwnerAsset(true)){Status=TEXT("Unreal could not evaluate the outfit fitter.");return false;}Cloth=Fitted.Get();
                }
                else {Status=TEXT("The native Unreal outfit fitting template is unavailable.");return false;}
            }
            Piece->Mesh.Reset(NewObject<USkeletalMesh>());
            if(!Cloth->ExportToSkeletalMesh(*Piece->Mesh)){Status=TEXT("The native cloth asset could not produce a rigged preview mesh.");return false;}
            Mesh=Piece->Mesh.Get();
            auto* LeaderMesh=Cast<USkeletalMesh>(BodyLeft?BodyLeft->GetSkinnedAsset():Head->GetSkinnedAsset());
            Mesh->SetSkeleton(LeaderMesh->GetSkeleton());
            FAssetCompilingManager::Get().FinishAllCompilation();
            if(FittedClothing.Num()>=8)FittedClothing.Remove(FittedClothing.CreateConstIterator().Key());
            FittedClothing.Add(Item.Asset,TStrongObjectPtr<USkeletalMesh>(Mesh));
        }
        if(Mesh)
        {
            if(!Mesh->GetSkeleton()){Status=TEXT("Assign a compatible Unreal Skeleton asset to the clothing mesh before previewing it.");return false;}
            auto* Leader=BodyLeft?static_cast<USkinnedMeshComponent*>(BodyLeft):Head;
            const auto& Ref=Mesh->GetRefSkeleton();int32 Shared=0;
            for(int32 I=0;I<Ref.GetNum();++I)if(Leader->GetSkinnedAsset()->GetRefSkeleton().FindBoneIndex(Ref.GetBoneName(I))!=INDEX_NONE||Head->GetSkinnedAsset()->GetRefSkeleton().FindBoneIndex(Ref.GetBoneName(I))!=INDEX_NONE)++Shared;
            if(Shared<2){Status=TEXT("Clothing has no compatible rig. Import/retarget it to this MetaHuman skeleton first.");return false;}
            if(!Piece->Mesh.IsValid())Piece->Mesh.Reset(Mesh);
        }
        else if(Static)
        {
            if(Head->GetBoneIndex(Item.Bone)==INDEX_NONE&&(!BodyLeft||BodyLeft->GetBoneIndex(Item.Bone)==INDEX_NONE)){Status=TEXT("Select a valid attachment bone for this rigid accessory.");return false;}
        }
        else {Status=TEXT("Select a rigged Skeletal Mesh, native cloth/wardrobe asset, or a rigid Static Mesh accessory.");return false;}
        Next.Add(MoveTemp(Piece));
    }
    ClearClothing();Pieces=MoveTemp(Next);
    for(auto& P:Pieces)
    {
        if(P->Mesh.IsValid()){P->Left=MakeMesh(*LeftScene,P->Mesh.Get());P->Right=MakeMesh(*RightScene,P->Mesh.Get());InspectionMaterial(P->Right);}
        else
        {
            UObject* Asset=LoadObject<UObject>(nullptr,*P->Settings.Asset);if(auto* W=Cast<UMetaHumanWardrobeItem>(Asset))Asset=W->PrincipalAsset.LoadSynchronous();
            P->StaticLeft=NewObject<UStaticMeshComponent>();P->StaticRight=NewObject<UStaticMeshComponent>();
            for(auto* C:{P->StaticLeft,P->StaticRight}){C->SetStaticMesh(CastChecked<UStaticMesh>(Asset));C->SetCollisionEnabled(ECollisionEnabled::NoCollision);}
            LeftScene->AddComponent(P->StaticLeft,FTransform::Identity);RightScene->AddComponent(P->StaticRight,FTransform::Identity);
            InspectionMaterial(P->StaticRight);
        }
    }
    SetBodyVisible(BodyVisible);
    Status=FString::Printf(TEXT("%d clothing / accessory items. Rigged clothing follows shared joints; cloth is previewed in its skinned pose."),Pieces.Num());return true;
}
void FOdysseyCharacterAssembly::Synchronize(int32 LeftLOD,int32 RightLOD)
{
    if(BodyLeft)
    {
        auto* Mesh=CastChecked<USkeletalMesh>(BodyLeft->GetSkinnedAsset());
        for(int32 I=0;I<Mesh->GetMaterials().Num();++I)BodyLeft->SetMaterial(I,Mesh->GetMaterials()[I].MaterialInterface);
        BodyLeft->SetForcedLOD(LeftLOD+1);BodyRight->SetForcedLOD(RightLOD+1);BodyLeft->UpdateLODStatus();BodyRight->UpdateLODStatus();CopyPose(BodyLeft,Head);CopyPose(BodyRight,Head);
    }
    auto* Leader=BodyLeft?static_cast<USkinnedMeshComponent*>(BodyLeft):Head;
    for(const auto& P:Pieces)
    {
        if(P->Left){P->Left->SetForcedLOD(LeftLOD+1);P->Right->SetForcedLOD(RightLOD+1);P->Left->UpdateLODStatus();P->Right->UpdateLODStatus();CopyPose(P->Left,Leader,Head);CopyPose(P->Right,Leader,Head);}
        else
        {
            auto* Owner=Head->GetBoneIndex(P->Settings.Bone)!=INDEX_NONE?static_cast<USkinnedMeshComponent*>(Head):Leader;
            const FTransform Offset(P->Settings.Rotation,P->Settings.Offset,FVector(P->Settings.Scale));
            const FTransform World=Offset*Owner->GetSocketTransform(P->Settings.Bone);
            P->StaticLeft->SetWorldTransform(World);P->StaticRight->SetWorldTransform(World);
        }
    }
}
FBox FOdysseyCharacterAssembly::Bounds(bool Right) const
{
    FBox Box=Head->Bounds.GetBox();if(IsBodyVisible())Box+=(Right?BodyRight:BodyLeft)->Bounds.GetBox();
    for(const auto& P:Pieces){if(P->Left&&P->Left->IsVisible())Box+=(Right?P->Right:P->Left)->Bounds.GetBox();else if(P->StaticLeft&&P->StaticLeft->IsVisible())Box+=(Right?P->StaticRight:P->StaticLeft)->Bounds.GetBox();}
    return Box;
}
TArray<FString> FOdysseyCharacterAssembly::DiscoverClothing()
{
    auto& Registry=FModuleManager::LoadModuleChecked<FAssetRegistryModule>(TEXT("AssetRegistry")).Get();Registry.ScanPathsSynchronous({TEXT("/MetaHumanCharacter/Optional/Clothing")},false);
    FARFilter Filter;Filter.ClassPaths={USkeletalMesh::StaticClass()->GetClassPathName(),UMetaHumanWardrobeItem::StaticClass()->GetClassPathName(),UChaosClothAssetBase::StaticClass()->GetClassPathName()};Filter.bRecursiveClasses=true;
    TArray<FAssetData> Assets;Registry.GetAssets(Filter,Assets);TArray<FString> Paths;
    for(const auto& Asset:Assets)
    {
        const FString Path=Asset.GetObjectPathString();
        if(Path.StartsWith(TEXT("/Game/"))||Path==TEXT("/MetaHumanCharacter/Optional/Clothing/WI_DefaultGarment.WI_DefaultGarment"))Paths.AddUnique(Path);
    }
    Paths.Sort();return Paths;
}
FText FOdysseyCharacterAssembly::ClothingLabel(const FString& Path)
{
    // The installed default is one combined outfit, not ten category-specific garments.
    if(Path==TEXT("/MetaHumanCharacter/Optional/Clothing/WI_DefaultGarment.WI_DefaultGarment"))
        return FText::FromString(TEXT("Default outfit (T-shirt + shorts)"));
    FString Name=FPackageName::ObjectPathToObjectName(Path);
    auto* Wardrobe=FindObject<UMetaHumanWardrobeItem>(nullptr,*Path);
    if(!Wardrobe)
    {
        auto& Registry=FModuleManager::LoadModuleChecked<FAssetRegistryModule>(TEXT("AssetRegistry")).Get();
        const auto Asset=Registry.GetAssetByObjectPath(FSoftObjectPath(Path));
        if(Asset.AssetClassPath==UMetaHumanWardrobeItem::StaticClass()->GetClassPathName())Wardrobe=Cast<UMetaHumanWardrobeItem>(Asset.GetAsset());
    }
    if(Wardrobe)
    {
        const FString Display=Wardrobe->ThumbnailName.ToString().TrimStartAndEnd();
        if(!Display.IsEmpty()&&!Display.Equals(Name,ESearchCase::IgnoreCase)&&!Display.Equals(TEXT("WI Garment"),ESearchCase::IgnoreCase))return FText::FromString(Display);
        if(!Wardrobe->PrincipalAsset.IsNull())Name=Wardrobe->PrincipalAsset.ToSoftObjectPath().GetAssetName();
    }
    for(const TCHAR* Prefix:{TEXT("WI_"),TEXT("SK_"),TEXT("SM_"),TEXT("OA_"),TEXT("CA_")})if(Name.RemoveFromStart(Prefix))break;
    if(Name.Equals(TEXT("Garment"),ESearchCase::IgnoreCase)||Name.Equals(TEXT("Mesh"),ESearchCase::IgnoreCase))
        Name=FPackageName::GetShortName(FPackageName::GetLongPackagePath(Path))+TEXT(" / ")+Name;
    return FText::FromString(FName::NameToDisplayString(Name.Replace(TEXT("_"),TEXT(" ")),false));
}
