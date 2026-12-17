// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceAppearance.h"
#include "MetaHumanCharacter.h"
#include "MetaHumanCharacterEditorSubsystem.h"
#include "Cloud/MetaHumanARServiceRequest.h"
#include "Engine/SkeletalMesh.h"
#include "Engine/World.h"
#include "Components/SkeletalMeshComponent.h"
#include "GroomComponent.h"
#include "GroomAsset.h"
#include "GroomBindingAsset.h"
#include "GroomRBFDeformer.h"
#include "Engine/StaticMesh.h"
#include "AssetCompilingManager.h"
#include "RenderingThread.h"
#include "UObject/UnrealType.h"
#include "PreviewScene.h"
#include "AssetRegistry/AssetRegistryModule.h"
#include "DNAAsset.h"
#include "DNAUtils.h"
#include "Misc/Paths.h"
#include "Serialization/JsonSerializer.h"
#include "Misc/PackageName.h"
#include "Misc/ScopedSlowTask.h"
#include "Editor.h"

FOdysseyFaceAppearance::FOdysseyFaceAppearance(const FString& Path):HeadPath(Path) {}
FOdysseyFaceAppearance::~FOdysseyFaceAppearance()
{
    DetachHair();
    if(Registered && Character.IsValid() && GEditor) if(auto* Subsystem=GEditor->GetEditorSubsystem<UMetaHumanCharacterEditorSubsystem>()) Subsystem->RemoveObjectToEdit(Character.Get());
}
bool FOdysseyFaceAppearance::Load()
{
    FScopedSlowTask Progress(1,FText::FromString(TEXT("Preparing native MetaHuman appearance")));Progress.MakeDialog();
    UObject* Source=LoadObject<UObject>(nullptr,*HeadPath);
    auto* Preset=Cast<UMetaHumanCharacter>(Source);
    auto* Mesh=Cast<USkeletalMesh>(Source);
    TemplateHead=Mesh!=nullptr;
    if(!Preset && !Mesh) { Status=TEXT("The selected native face asset could not be loaded."); return false; }
    // The template shares MetaHuman UVs, so official skin materials can be previewed
    // without replacing its rigged geometry with an unrigged character preset.
    if(!Preset && HeadPath==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face")) Preset=LoadObject<UMetaHumanCharacter>(nullptr,TEXT("/MetaHumanCharacter/Optional/Presets/Ada.Ada"));
    if(Preset)
    {
        Character.Reset(DuplicateObject<UMetaHumanCharacter>(Preset,GetTransientPackage()));
        Character->ClearFlags(RF_Public|RF_Standalone);
        auto* Subsystem=UMetaHumanCharacterEditorSubsystem::Get();
        Registered=Subsystem && Subsystem->TryAddObjectToEdit(Character.Get());
        if(Registered) Subsystem->UpdateCharacterPreviewMaterial(Character.Get(),EMetaHumanCharacterSkinPreviewMaterial::Editable);
    }
    if(Mesh)
    {
        Head.Reset(DuplicateObject<USkeletalMesh>(Mesh,GetTransientPackage()));
        if(HeadPath==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face") && !Head->GetAssetUserDataOfClass(UDNAAsset::StaticClass()))
            if(auto DNA=GetDNAAssetFromFile(FPaths::EnginePluginsDir()/TEXT("MetaHuman/MetaHumanCharacter/Content/Face/IdentityTemplate/SKM_Face.dna"),Head.Get())) Head->AddAssetUserData(DNA);
        ApplyMaterials();
    }
    else if(!RefreshHead()) return false;
    if(!SkinPath.IsEmpty())SetSkin(SkinPath);
    Status=HasRig()?TEXT("Rigged head: speech and expressions enabled."):TEXT("No character DNA. Compatible MetaHuman joints use mapped speech; generate a rig for character-specific corrections.");
    return Head.IsValid();
}
bool FOdysseyFaceAppearance::RefreshHead()
{
    if(!Registered) { Status=TEXT("MetaHuman Creator could not initialize this preset. Check its installed core data."); return false; }
    FMetaHumanCharacterPreviewAssets Assets;
    if(!UMetaHumanCharacterEditorSubsystem::Get()->TryGetCharacterPreviewAssets(Character.Get(),Assets) || !Assets.FaceMesh) return false;
    Head.Reset(DuplicateObject<USkeletalMesh>(Assets.FaceMesh.Get(),GetTransientPackage())); ApplyMaterials(); return true;
}
bool FOdysseyFaceAppearance::HasRig() const
{
    if(!Head.IsValid() || (!TemplateHead && (!Character.IsValid() || !Character->HasFaceDNA()))) return false;
    auto* DNA=Cast<UDNAAsset>(Head->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
    return DNA && DNA->GetBehaviorReader().IsValid();
}
bool FOdysseyFaceAppearance::Rigging() const
{ return Registered && UMetaHumanCharacterEditorSubsystem::Get()->IsAutoRiggingFace(Character.Get()); }
void FOdysseyFaceAppearance::RequestRig()
{
    if(!Registered || TemplateHead || Rigging()) return;
    Status=TEXT("MetaHuman rig generation requested. Epic sign-in and the MetaHuman service may be required.");
    UMetaHumanCharacterEditorSubsystem::Get()->AutoRigFace(Character.Get(),UE::MetaHuman::ERigType::JointsAndBlendshapes);
}
void FOdysseyFaceAppearance::ApplyMaterials()
{
    if(!Head.IsValid() || !Registered) return;
    FMetaHumanCharacterPreviewAssets Assets;
    if(!UMetaHumanCharacterEditorSubsystem::Get()->TryGetCharacterPreviewAssets(Character.Get(),Assets) || !Assets.FaceMesh)return;
    auto Materials=Head->GetMaterials();
    for(auto& Slot:Materials) for(const auto& Source:Assets.FaceMesh->GetMaterials())
        if(Slot.MaterialSlotName==Source.MaterialSlotName) {Slot.MaterialInterface=Source.MaterialInterface;break;}
    Head->SetMaterials(Materials);
}
bool FOdysseyFaceAppearance::SetSkin(const FString& Preset)
{
    if(!Registered) { Status=TEXT("Skin controls require the installed MetaHuman Creator core data."); return false; }
    auto* Source=LoadObject<UMetaHumanCharacter>(nullptr,*Preset); if(!Source) return false;
    UMetaHumanCharacterEditorSubsystem::Get()->ApplySkinSettings(Character.Get(),Source->SkinSettings);
    Character->SkinSettings=Source->SkinSettings; SkinPath=Preset; ApplyMaterials(); return true;
}
void FOdysseyFaceAppearance::DetachHair(FPreviewScene* Scene)
{
    if(Scene && Scene!=HairScene) return;
    if(Hair && HairScene) { HairScene->RemoveComponent(Hair); Hair->DestroyComponent(); }
    // A preset can be replaced while its binding builds or its old scene proxy is
    // still queued. Retain the owned assets until both users have finished.
    if(Binding.IsValid() && Binding->IsCompiling()) FAssetCompilingManager::Get().FinishCompilationForObjects({Binding.Get()});
    FlushRenderingCommands();
    Hair=nullptr; HairFace=nullptr; HairScene=nullptr; Binding.Reset(); Groom.Reset(); HairPending=false; HairBuildRequested=false;
}
bool FOdysseyFaceAppearance::SetHair(FPreviewScene& Scene,USkeletalMeshComponent* Face,const FString& BindingPath)
{
    if(!Face || Updating) return false;
    TGuardValue<bool> UpdateGuard(Updating,true);
    if(BindingPath.IsEmpty()) { DetachHair(); HairPath.Empty(); return true; }
    auto* Source=LoadObject<UGroomBindingAsset>(nullptr,*BindingPath);
    if(!Source || !Source->GetGroom()) { Status=TEXT("The selected hair binding is unavailable."); return false; }
    DetachHair(); Binding.Reset(DuplicateObject<UGroomBindingAsset>(Source,GetTransientPackage()));
    Binding->ClearFlags(RF_Public|RF_Standalone);
    Binding->SetTargetSkeletalMesh(Face->GetSkeletalMeshAsset());
    HairScene=&Scene; HairFace=Face;
    HairPending=true; HairStarted=FPlatformTime::Seconds(); HairPath=BindingPath;
    Status=TEXT("Fitting native hair to the preview head locally."); return true;
}
bool FOdysseyFaceAppearance::HairReady() const
{ return Hair && Binding.IsValid() && !Binding->IsCompiling() && Binding->IsValid() && Hair->SceneProxy; }
void FOdysseyFaceAppearance::Tick(float DeltaSeconds)
{
    // Native asset builders pump Slate to paint their progress dialogs. That can
    // re-enter this widget's tick while PostLoad/Build still owns incomplete
    // resources. Never create a groom component from those partial results.
    if(Updating) return;
    TGuardValue<bool> UpdateGuard(Updating,true);
    if(Registered && !TemplateHead && Character->HasFaceDNA() && !Rigging() && !HasRig()) RefreshHead();
    if(HairScene) HairScene->GetWorld()->Tick(LEVELTICK_ViewportsOnly,FMath::Clamp(DeltaSeconds,0.f,.1f));
    if(HairPending && Binding.IsValid() && !HairBuildRequested && Binding->GetGroom()->IsValid()
        && !Binding->GetTargetSkeletalMesh()->IsCompiling()
        && (!Binding->GetSourceSkeletalMesh() || !Binding->GetSourceSkeletalMesh()->IsCompiling()))
    {
        HairBuildRequested=true;
        // Match UE 5.6 MetaHumanGroomEditorPipeline's production assembly path:
        // transfer the rest groom from its legacy source head into this head,
        // then bind the fitted groom without applying that transfer a second time.
        // Never deform cards/meshes owned by the installed source groom.
        UGroomAsset* SourceGroom=Binding->GetGroom();
        for(const auto& Group:SourceGroom->GetHairGroupsInterpolation())
            if(Group.DecimationSettings.VertexDecimation!=1.f || Group.DecimationSettings.CurveDecimation!=1.f)
            { Status=TEXT("This groom needs its original, undecimated source to fit the head."); HairPending=false; return; }
        Groom.Reset(DuplicateObject<UGroomAsset>(SourceGroom,GetTransientPackage()));
        Groom->ClearFlags(RF_Public|RF_Standalone);
        Groom->PostLoad();
        for(auto& Cards:Groom->GetHairGroupsCards()) if(Cards.ImportedMesh)
        { Cards.ImportedMesh=DuplicateObject<UStaticMesh>(Cards.ImportedMesh,GetTransientPackage()); Cards.ImportedMesh->ClearFlags(RF_Public|RF_Standalone); }
        for(auto& Mesh:Groom->GetHairGroupsMeshes()) if(Mesh.ImportedMesh)
        { Mesh.ImportedMesh=DuplicateObject<UStaticMesh>(Mesh.ImportedMesh,GetTransientPackage()); Mesh.ImportedMesh->ClearFlags(RF_Public|RF_Standalone); }
        FGroomRBFDeformer().GetRBFDeformedGroomAsset(SourceGroom,Binding.Get(),nullptr,0.f,Groom.Get());
        FPropertyChangedEvent CardsChanged(UGroomAsset::StaticClass()->FindPropertyByName(UGroomAsset::GetHairGroupsCardsMemberName()));
        Groom->PostEditChangeProperty(CardsChanged);
        Binding->SetGroom(Groom.Get());
        Binding->SetSourceSkeletalMesh(nullptr);
        Binding->Build();
        UE_LOG(LogTemp,Display,TEXT("Odyssey fitted groom %s to %s using native MetaHuman RBF assembly."),*HairPath,*GetPathNameSafe(Binding->GetTargetSkeletalMesh()));
    }
    if(HairPending && FPlatformTime::Seconds()-HairStarted>10 && !HairBuildRequested)
        Status=FString::Printf(TEXT("Waiting for native groom resources (%d groups)."),Binding->GetGroom()->GetNumHairGroups());
    if(HairPending && HairBuildRequested && Binding.IsValid() && !Binding->IsCompiling())
    {
        if(!Hair && Binding->IsValid())
        {
            Hair=NewObject<UGroomComponent>(); Hair->SetupAttachment(HairFace);
            Hair->SetForcedLOD(0); Hair->SimulationSettings.bOverrideSettings=true; Hair->SetEnableSimulation(false);
            Hair->SetGroomAsset(Groom.Get(),Binding.Get(),false);
            HairScene->AddComponent(Hair,FTransform::Identity);
        }
        if(HairReady()) { Status=TEXT("Hair ready. Native groom follows the preview head."); HairPending=false; }
        else if(!Binding->IsValid()) { Status=TEXT("Hair binding failed. Select another compatible groom."); HairPending=false; }
    }
}
void FOdysseyFaceAppearance::ApplyDimensions(USkeletalMeshComponent* Face,const FVector& Pivot) const
{
    if(!Face || Dimensions.ContainsNaN()) return;
    const FVector Scale(FMath::Clamp(Dimensions.X,.75,1.25),FMath::Clamp(Dimensions.Y,.75,1.25),FMath::Clamp(Dimensions.Z,.75,1.25));
    Face->SetWorldTransform(FTransform(FQuat::Identity,Pivot-Pivot*Scale,Scale)); Face->UpdateBounds();
}
TArray<FString> FOdysseyFaceAppearance::Discover(bool HairAssets)
{
    auto& Registry=FModuleManager::LoadModuleChecked<FAssetRegistryModule>(TEXT("AssetRegistry")).Get();
    const FString Root=HairAssets?TEXT("/MetaHumanCharacter/Optional/Grooms/Bindings/Hair"):TEXT("/MetaHumanCharacter/Optional/Presets");
    Registry.ScanPathsSynchronous({Root},false);
    FARFilter Filter; Filter.PackagePaths.Add(*Root); Filter.bRecursivePaths=true;
    Filter.ClassPaths.Add(HairAssets?UGroomBindingAsset::StaticClass()->GetClassPathName():UMetaHumanCharacter::StaticClass()->GetClassPathName());
    TArray<FAssetData> Assets; Registry.GetAssets(Filter,Assets); TArray<FString> Result;
    for(const auto& Asset:Assets) Result.Add(Asset.GetObjectPathString());
    Result.Sort(); return Result;
}
bool FOdysseyFaceAppearance::ApplyJson(const FString& Json)
{
    if(Json.Len()>16384)return false;
    TSharedPtr<FJsonObject> Root;if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid())return false;
    double Version=1; if(Root->HasField(TEXT("Version")) && (!Root->TryGetNumberField(TEXT("Version"),Version) || Version!=1)) return false;
    FString NewHead=HeadPath,NewHair=HairPath,NewSkin=SkinPath;FVector Scale=Dimensions;
    FString* Paths[]={&NewHead,&NewHair,&NewSkin};const TCHAR* PathNames[]={TEXT("Head"),TEXT("Hair"),TEXT("Skin")};
    for(int32 I=0;I<3;++I)if(Root->HasField(PathNames[I]))
        if(!Root->TryGetStringField(PathNames[I],*Paths[I]) || Paths[I]->Len()>1024 || (Paths[I]->IsEmpty()?I==0:!FPackageName::IsValidObjectPath(*Paths[I])))return false;
    const TCHAR* Axes[]={TEXT("Width"),TEXT("Depth"),TEXT("Height")};
    for(int32 I=0;I<3;++I)if(Root->HasField(Axes[I]))
        if(!Root->TryGetNumberField(Axes[I],Scale[I]) || !FMath::IsFinite(Scale[I]) || Scale[I]<.75 || Scale[I]>1.25)return false;
    HeadPath=NewHead;HairPath=NewHair;SkinPath=NewSkin;Dimensions=Scale;return true;
}
FString FOdysseyFaceAppearance::ToJson() const
{
    auto Root=MakeShared<FJsonObject>();Root->SetNumberField(TEXT("Version"),1);
    Root->SetStringField(TEXT("Head"),HeadPath);Root->SetStringField(TEXT("Hair"),HairPath);Root->SetStringField(TEXT("Skin"),SkinPath);
    Root->SetNumberField(TEXT("Width"),Dimensions.X);Root->SetNumberField(TEXT("Depth"),Dimensions.Y);Root->SetNumberField(TEXT("Height"),Dimensions.Z);
    FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
}
