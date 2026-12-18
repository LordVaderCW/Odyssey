// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFaceAppearance.h"
#include "MetaHumanCharacter.h"
#include "MetaHumanCharacterEditorSubsystem.h"
#include "Rendering/SkeletalMeshModel.h"
#include "Rendering/SkeletalMeshLODModel.h"
#include "ChaosOutfitAsset/BodyUserData.h"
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
#include "Misc/EngineVersion.h"
#include "Misc/SecureHash.h"
#include "UObject/SavePackage.h"
#include "UObject/Package.h"
#include "Editor.h"

namespace
{
    FString PreparedBodyPath(UObject* Head,UObject* Body,const FVector& Dimensions)
    {
        FString Key=TEXT("OdysseyBodyFit_v1|")+FEngineVersion::Current().ToString();
        for(auto* Source:{Head,Body?Body:Head})
        {
            if(!Source||Source->GetOutermost()->IsDirty())return FString();
            const FString File=FPackageName::LongPackageNameToFilename(Source->GetOutermost()->GetName(),FPackageName::GetAssetPackageExtension());
            const int64 Size=IFileManager::Get().FileSize(*File);if(Size<0)return FString();
            Key+=FString::Printf(TEXT("|%s|%lld|%lld"),*Source->GetPathName(),Size,IFileManager::Get().GetTimeStamp(*File).GetTicks());
        }
        Key+=FString::Printf(TEXT("|%.9g|%.9g|%.9g"),Dimensions.X,Dimensions.Y,Dimensions.Z);
        const FString Name=TEXT("Prepared_")+FMD5::HashAnsiString(*Key);
        return TEXT("/Game/OdysseyPreview/BodyCache/")+Name+TEXT(".")+Name;
    }
    bool SavePreparedBody(UMetaHumanCharacter* Character,const FString& Path)
    {
        auto* Subsystem=UMetaHumanCharacterEditorSubsystem::Get();
        Subsystem->CommitBodyState(Character,Subsystem->GetBodyState(Character));
        Subsystem->CommitFaceState(Character,Subsystem->GetFaceState(Character));
        const FString PackageName=FPackageName::ObjectPathToPackageName(Path);
        auto* Package=CreatePackage(*PackageName);
        auto* Cached=DuplicateObject<UMetaHumanCharacter>(Character,Package,*FPackageName::ObjectPathToObjectName(Path));
        Cached->ClearFlags(RF_Transient);Cached->SetFlags(RF_Public|RF_Standalone);
        const FString File=FPackageName::LongPackageNameToFilename(PackageName,FPackageName::GetAssetPackageExtension());
        IFileManager::Get().MakeDirectory(*FPaths::GetPath(File),true);
        FSavePackageArgs Args;Args.TopLevelFlags=RF_Public|RF_Standalone;Args.SaveFlags=SAVE_NoError;
        const bool Saved=UPackage::SavePackage(Package,Cached,*File,Args);
        if(Saved){FAssetRegistryModule::AssetCreated(Cached);Package->SetDirtyFlag(false);}
        else Cached->ClearFlags(RF_Public|RF_Standalone);
        return Saved;
    }
}

FOdysseyFaceAppearance::FOdysseyFaceAppearance(const FString& Path):HeadPath(Path) {}
bool FOdysseyFaceAppearance::NeedsBodyRebuild(const FOdysseyCharacterParts& Next) const
{
    return Next.Body!=Parts.Body||!Next.BodyDimensions.Equals(Parts.BodyDimensions)||(Next.ShowBody&&!Body.IsValid());
}
FOdysseyFaceAppearance::~FOdysseyFaceAppearance()
{
    DetachHair();
    if(BodySkinCharacter.IsValid()&&GEditor)if(auto* Subsystem=GEditor->GetEditorSubsystem<UMetaHumanCharacterEditorSubsystem>())Subsystem->RemoveObjectToEdit(BodySkinCharacter.Get());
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
    UObject* BodySource=Parts.Body.IsEmpty()?nullptr:LoadObject<UObject>(nullptr,*Parts.Body);
    if(Preset&&(Parts.Body.IsEmpty()||Cast<UMetaHumanCharacter>(BodySource)))
    {
        BodyCachePath=PreparedBodyPath(Preset,BodySource,Parts.BodyDimensions);
        if(!BodyCachePath.IsEmpty()&&FPackageName::DoesPackageExist(FPackageName::ObjectPathToPackageName(BodyCachePath)))
            if(auto* Cached=LoadObject<UMetaHumanCharacter>(nullptr,*BodyCachePath);Cached&&Cached->GetBodyStateData().GetSize()>0)
            {Preset=Cached;BodyCacheHit=true;BodyCacheStatus=TEXT("Using saved head/body fit from project assets.");}
    }
    const bool PrepareBody=Parts.ShowBody||BodyCacheHit;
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
    if(PrepareBody && !Parts.Body.IsEmpty()&&!BodyCacheHit)
    {
        if(auto* BodyPreset=Cast<UMetaHumanCharacter>(LoadObject<UObject>(nullptr,*Parts.Body)))
        {
            if(!Registered||TemplateHead){Status=TEXT("Body presets require a MetaHuman Character head so Unreal can fit their neck seam. Select a character preset, or use its matching rigged body mesh.");return false;}
            TStrongObjectPtr<UMetaHumanCharacter> SourceBody(DuplicateObject<UMetaHumanCharacter>(BodyPreset,GetTransientPackage()));
            auto* Subsystem=UMetaHumanCharacterEditorSubsystem::Get();
            if(!Subsystem->TryAddObjectToEdit(SourceBody.Get())){Status=TEXT("Could not prepare the selected body preset.");return false;}
            Subsystem->ApplyBodyState(Character.Get(),Subsystem->CopyBodyState(SourceBody.Get()),UMetaHumanCharacterEditorSubsystem::EBodyMeshUpdateMode::Full);
            Subsystem->RemoveObjectToEdit(SourceBody.Get());
        }
        else
        {
            auto* SourceBody=LoadObject<USkeletalMesh>(nullptr,*Parts.Body);
            if(!FOdysseyCharacterAssembly::CompatibleBody(SourceBody,Status))return false;
            Body.Reset(DuplicateObject<USkeletalMesh>(SourceBody,GetTransientPackage()));
        }
    }
    if(PrepareBody&&!Parts.BodyDimensions.Equals(FVector::OneVector)&&!BodyCacheHit)
    {
        if(!Registered||TemplateHead||Body.IsValid()){Status=TEXT("Body proportions require a native MetaHuman Character body. Custom meshes retain their imported proportions.");return false;}
        auto* Subsystem=UMetaHumanCharacterEditorSubsystem::Get();FMetaHumanCharacterPreviewAssets Assets;
        if(!Subsystem->TryGetCharacterPreviewAssets(Character.Get(),Assets)||!Assets.BodyMesh){Status=TEXT("No native body available for proportion fitting.");return false;}
        FAssetCompilingManager::Get().FinishAllCompilation();FlushRenderingCommands();
        TStrongObjectPtr<USkeletalMesh> Target(DuplicateObject<USkeletalMesh>(Assets.BodyMesh.Get(),GetTransientPackage()));
        FAssetCompilingManager::Get().FinishAllCompilation();
        auto* Imported=Target->GetImportedModel();
        if(!Imported||Imported->LODModels.IsEmpty()){Status=TEXT("This body has no editable fitting geometry.");return false;}
        // The public conforming API reads imported LOD0 vertices. This temporary
        // target never renders or saves; Creator fits its skeleton and neck seam.
        for(auto& Section:Imported->LODModels[0].Sections)for(auto& Vertex:Section.SoftVertices)Vertex.Position*=FVector3f(Parts.BodyDimensions);
        if(Subsystem->ImportFromBodyTemplate(Character.Get(),Target.Get(),EMetaHumanCharacterBodyFitOptions::FitFromMeshOnly)!=EImportErrorCode::Success){Status=TEXT("Unreal could not fit these body proportions. Previous character retained.");return false;}
    }
    if(PrepareBody&&Registered&&!Body.IsValid()&&!BodyCacheHit&&!BodyCachePath.IsEmpty())
        BodyCacheStatus=SavePreparedBody(Character.Get(),BodyCachePath)?TEXT("Head/body fit cached in project assets."):TEXT("Could not save body cache; prepared body remains available in this session.");
    if(Mesh)
    {
        Head.Reset(DuplicateObject<USkeletalMesh>(Mesh,GetTransientPackage()));
        if(HeadPath==TEXT("/MetaHumanCharacter/Face/SKM_Face.SKM_Face") && !Head->GetAssetUserDataOfClass(UDNAAsset::StaticClass()))
            if(auto DNA=GetDNAAssetFromFile(FPaths::EnginePluginsDir()/TEXT("MetaHuman/MetaHumanCharacter/Content/Face/IdentityTemplate/SKM_Face.dna"),Head.Get())) Head->AddAssetUserData(DNA);
        ApplyMaterials();
    }
    else if(!RefreshHead()) return false;
    if(PrepareBody&&!Body.IsValid()&&Registered)
    {
        FMetaHumanCharacterPreviewAssets Assets;
        if(UMetaHumanCharacterEditorSubsystem::Get()->TryGetCharacterPreviewAssets(Character.Get(),Assets)&&Assets.BodyMesh)
        {
            Body.Reset(DuplicateObject<USkeletalMesh>(Assets.BodyMesh.Get(),GetTransientPackage()));BodyFromCharacter=true;
            auto* Measurements=NewObject<UChaosOutfitAssetBodyUserData>(Body.Get());Measurements->Measurements=Assets.BodyMeasurements;Body->AddAssetUserData(Measurements);
        }
    }
    if(PrepareBody&&!FOdysseyCharacterAssembly::CompatibleBody(Body.Get(),Status))return false;
    if(!SkinPath.IsEmpty())SetSkin(SkinPath);
    if(PrepareBody&&!Parts.BodySkin.IsEmpty()&&!SetBodySkin(Parts.BodySkin))return false;
    ApplyMaterialOverrides();
    Status=HasRig()?TEXT("Rigged head: speech and expressions enabled."):TEXT("No character DNA. Compatible MetaHuman joints use mapped speech; generate a rig for character-specific corrections.");
    return Head.IsValid();
}
bool FOdysseyFaceAppearance::RefreshHead()
{
    if(!Registered) { Status=TEXT("MetaHuman Creator could not initialize this preset. Check its installed core data."); return false; }
    FMetaHumanCharacterPreviewAssets Assets;
    if(!UMetaHumanCharacterEditorSubsystem::Get()->TryGetCharacterPreviewAssets(Character.Get(),Assets) || !Assets.FaceMesh) return false;
    Head.Reset(DuplicateObject<USkeletalMesh>(Assets.FaceMesh.Get(),GetTransientPackage())); ApplyMaterials(); ApplyMaterialOverrides(); return true;
}
bool FOdysseyFaceAppearance::HasRig() const
{
    if(!Head.IsValid() || (!TemplateHead && (!Character.IsValid() || !Character->HasFaceDNA()))) return false;
    auto* DNA=Cast<UDNAAsset>(Head->GetAssetUserDataOfClass(UDNAAsset::StaticClass()));
    return DNA && DNA->GetBehaviorReader().IsValid();
}
USkeletalMesh* FOdysseyFaceAppearance::ClothingFitBody()
{
    if(!BodyFromCharacter||!Registered)return Body.Get();
    if(!FittingBody.IsValid())
    {
        const FString Path=TEXT("/Temp/OdysseyFit_")+FGuid::NewGuid().ToString(EGuidFormats::Digits)+TEXT("/Body");
        auto* Mesh=UMetaHumanCharacterEditorSubsystem::Get()->CreateCombinedFaceAndBodyMesh(Character.Get(),Path);
        if(!Mesh){Status=TEXT("Unreal could not prepare the combined head/body mesh for outfit fitting.");return nullptr;}
        FAssetCompilingManager::Get().FinishAllCompilation();FlushRenderingCommands();
        FAssetRegistryModule::AssetDeleted(Mesh);Mesh->GetOutermost()->SetDirtyFlag(false);
        Mesh->Rename(nullptr,GetTransientPackage(),REN_DontCreateRedirectors|REN_NonTransactional);Mesh->ClearFlags(RF_Public|RF_Standalone);Mesh->SetFlags(RF_Transient);
        FittingBody.Reset(Mesh);
    }
    return FittingBody.Get();
}
bool FOdysseyFaceAppearance::Rigging() const
{ return Registered && UMetaHumanCharacterEditorSubsystem::Get()->IsAutoRiggingFace(Character.Get()); }
void FOdysseyFaceAppearance::RequestRig()
{
    if(!CanRequestRig()) return;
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
    ApplyBodyMaterials();
}
void FOdysseyFaceAppearance::ApplyBodyMaterials()
{
    if(!Body.IsValid())return;
    FMetaHumanCharacterPreviewAssets Assets;
    auto* SourceCharacter=BodySkinCharacter.IsValid()?BodySkinCharacter.Get():Character.Get();
    if((BodySkinCharacter.IsValid()||BodyFromCharacter)&&SourceCharacter&&UMetaHumanCharacterEditorSubsystem::Get()->TryGetCharacterPreviewAssets(SourceCharacter,Assets)&&Assets.BodyMesh)
    {
        auto Materials=Body->GetMaterials();
        for(auto& Slot:Materials)for(const auto& Source:Assets.BodyMesh->GetMaterials())if(Slot.MaterialSlotName==Source.MaterialSlotName){Slot.MaterialInterface=Source.MaterialInterface;break;}
        Body->SetMaterials(Materials);
    }
    else if(!BodyFromCharacter&&Parts.BodySkin.IsEmpty())if(auto* Source=LoadObject<USkeletalMesh>(nullptr,*Parts.Body))Body->SetMaterials(Source->GetMaterials());
}
bool FOdysseyFaceAppearance::SetBodySkin(const FString& Preset)
{
    auto* Subsystem=UMetaHumanCharacterEditorSubsystem::Get();
    TStrongObjectPtr<UMetaHumanCharacter> Next;
    if(!Preset.IsEmpty())
    {
        auto* Source=LoadObject<UMetaHumanCharacter>(nullptr,*Preset);
        if(!Source||!Subsystem){Status=TEXT("Select a MetaHuman Character skin preset.");return false;}
        Next.Reset(DuplicateObject<UMetaHumanCharacter>(Source,GetTransientPackage()));Next->ClearFlags(RF_Public|RF_Standalone);
        if(!Subsystem->TryAddObjectToEdit(Next.Get())){Status=TEXT("Could not prepare this body skin preset.");return false;}
        Subsystem->UpdateCharacterPreviewMaterial(Next.Get(),EMetaHumanCharacterSkinPreviewMaterial::Editable);
        FMetaHumanCharacterPreviewAssets Assets;bool Compatible=false;
        if(Body.IsValid()&&Subsystem->TryGetCharacterPreviewAssets(Next.Get(),Assets)&&Assets.BodyMesh)
            for(const auto& Slot:Body->GetMaterials())for(const auto& Other:Assets.BodyMesh->GetMaterials())Compatible|=Slot.MaterialSlotName==Other.MaterialSlotName;
        if(Body.IsValid()&&!Compatible){Subsystem->RemoveObjectToEdit(Next.Get());Status=TEXT("This body needs MetaHuman-compatible skin material slots and UVs to use a preset skin.");return false;}
    }
    FlushRenderingCommands();
    auto Previous=MoveTemp(BodySkinCharacter);BodySkinCharacter=MoveTemp(Next);Parts.BodySkin=Preset;ApplyBodyMaterials();
    ApplyMaterialOverrides();
    if(Previous.IsValid())Subsystem->RemoveObjectToEdit(Previous.Get());
    return true;
}
bool FOdysseyFaceAppearance::SetSkin(const FString& Preset)
{
    if(!Registered) { Status=TEXT("Skin controls require the installed MetaHuman Creator core data."); return false; }
    auto* Source=LoadObject<UMetaHumanCharacter>(nullptr,*Preset); if(!Source) return false;
    UMetaHumanCharacterEditorSubsystem::Get()->ApplySkinSettings(Character.Get(),Source->SkinSettings);
    Character->SkinSettings=Source->SkinSettings; SkinPath=Preset; ApplyMaterials(); ApplyMaterialOverrides(); return true;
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
        // IsValid marks initialization on the game thread; the source's render
        // commands may still be pending. Finish those before duplicating its data.
        FlushRenderingCommands();
        Groom.Reset(DuplicateObject<UGroomAsset>(SourceGroom,GetTransientPackage()));
        Groom->ClearFlags(RF_Public|RF_Standalone);
        Groom->PostLoad();
        // RBF fitting replaces the duplicate's bulk data. Do not let its initial
        // render-resource upload overlap that replacement in an active viewport.
        FlushRenderingCommands();
        for(auto& Cards:Groom->GetHairGroupsCards()) if(Cards.ImportedMesh)
        { Cards.ImportedMesh=DuplicateObject<UStaticMesh>(Cards.ImportedMesh,GetTransientPackage()); Cards.ImportedMesh->ClearFlags(RF_Public|RF_Standalone); }
        for(auto& Mesh:Groom->GetHairGroupsMeshes()) if(Mesh.ImportedMesh)
        { Mesh.ImportedMesh=DuplicateObject<UStaticMesh>(Mesh.ImportedMesh,GetTransientPackage()); Mesh.ImportedMesh->ClearFlags(RF_Public|RF_Standalone); }
        FGroomRBFDeformer().GetRBFDeformedGroomAsset(SourceGroom,Binding.Get(),nullptr,0.f,Groom.Get());
        FPropertyChangedEvent CardsChanged(UGroomAsset::StaticClass()->FindPropertyByName(UGroomAsset::GetHairGroupsCardsMemberName()));
        Groom->PostEditChangeProperty(CardsChanged);
        FlushRenderingCommands();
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
    if(Json.Len()>65536)return false;
    TSharedPtr<FJsonObject> Root;if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Json),Root)||!Root.IsValid())return false;
    double Version=1; if(Root->HasField(TEXT("Version")) && (!Root->TryGetNumberField(TEXT("Version"),Version) || Version!=1)) return false;
    FString NewHead=HeadPath,NewHair=HairPath,NewSkin=SkinPath;FVector Scale=Dimensions;
    FString* Paths[]={&NewHead,&NewHair,&NewSkin};const TCHAR* PathNames[]={TEXT("Head"),TEXT("Hair"),TEXT("Skin")};
    for(int32 I=0;I<3;++I)if(Root->HasField(PathNames[I]))
        if(!Root->TryGetStringField(PathNames[I],*Paths[I]) || Paths[I]->Len()>1024 || (Paths[I]->IsEmpty()?I==0:!FPackageName::IsValidObjectPath(*Paths[I])))return false;
    const TCHAR* Axes[]={TEXT("Width"),TEXT("Depth"),TEXT("Height")};
    for(int32 I=0;I<3;++I)if(Root->HasField(Axes[I]))
        if(!Root->TryGetNumberField(Axes[I],Scale[I]) || !FMath::IsFinite(Scale[I]) || Scale[I]<.75 || Scale[I]>1.25)return false;
    auto NextParts=Parts;if(!NextParts.Read(*Root))return false;
    bool NextBlinks=DefaultBlinks;if(Root->HasField(TEXT("DefaultBlinks"))&&(!Root->HasTypedField<EJson::Boolean>(TEXT("DefaultBlinks"))||!Root->TryGetBoolField(TEXT("DefaultBlinks"),NextBlinks)))return false;
    auto Scalars=MaterialScalars;auto Colors=MaterialColors;
    for(bool Color:{false,true})
    {
        const FString Field=Color?TEXT("MaterialColors"):TEXT("MaterialScalars");
        if(!Root->HasField(Field))continue;
        const TSharedPtr<FJsonObject>* Values=nullptr;if(!Root->TryGetObjectField(Field,Values)||!Values||!Values->IsValid()||(*Values)->Values.Num()>MaterialParameters().Num())return false;
        if(Color)Colors.Empty();else Scalars.Empty();
        for(const auto& Pair:(*Values)->Values)
        {
            const auto* Parameter=MaterialParameters().FindByPredicate([&](const auto& Item){return Pair.Key==Item.Name&&Item.Color==Color;});
            if(!Parameter)return false;
            if(Color)
            {
                const TArray<TSharedPtr<FJsonValue>>* Channels=nullptr;if(!Pair.Value->TryGetArray(Channels)||Channels->Num()!=3)return false;
                FLinearColor Tint=FLinearColor::White;
                for(int32 I=0;I<3;++I){double Value=0;if(!(*Channels)[I]->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value<0||Value>1)return false;Tint.Component(I)=Value;}
                Colors.Add(*Pair.Key,Tint);
            }
            else {double Value=0;if(!Pair.Value->TryGetNumber(Value)||!FMath::IsFinite(Value)||Value<Parameter->Min||Value>Parameter->Max)return false;Scalars.Add(*Pair.Key,Value);}
        }
    }
    HeadPath=NewHead;HairPath=NewHair;SkinPath=NewSkin;Dimensions=Scale;Parts=MoveTemp(NextParts);DefaultBlinks=NextBlinks;MaterialScalars=MoveTemp(Scalars);MaterialColors=MoveTemp(Colors);return true;
}
FString FOdysseyFaceAppearance::ToJson() const
{
    auto Root=MakeShared<FJsonObject>();Root->SetNumberField(TEXT("Version"),1);
    Root->SetBoolField(TEXT("DefaultBlinks"),DefaultBlinks);
    Root->SetStringField(TEXT("Head"),HeadPath);Root->SetStringField(TEXT("Hair"),HairPath);Root->SetStringField(TEXT("Skin"),SkinPath);
    Root->SetNumberField(TEXT("Width"),Dimensions.X);Root->SetNumberField(TEXT("Depth"),Dimensions.Y);Root->SetNumberField(TEXT("Height"),Dimensions.Z);
    Parts.Write(*Root);
    auto Scalars=MakeShared<FJsonObject>();auto Colors=MakeShared<FJsonObject>();
    for(const auto& Parameter:MaterialParameters())
    {
        if(const float* Value=MaterialScalars.Find(Parameter.Name))Scalars->SetNumberField(Parameter.Name,*Value);
        if(const FLinearColor* Value=MaterialColors.Find(Parameter.Name))Colors->SetArrayField(Parameter.Name,{MakeShared<FJsonValueNumber>(Value->R),MakeShared<FJsonValueNumber>(Value->G),MakeShared<FJsonValueNumber>(Value->B)});
    }
    Root->SetObjectField(TEXT("MaterialScalars"),Scalars);Root->SetObjectField(TEXT("MaterialColors"),Colors);
    FString Json;FJsonSerializer::Serialize(Root,TJsonWriterFactory<>::Create(&Json));return Json;
}
