// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
#include "OdysseyAssetImporter.h"
#include "OdysseySubsystem.h"
#include "ContentBrowserItemPath.h"
#include "Containers/Ticker.h"
#include "AssetToolsModule.h"
#include "AssetImportTask.h"
#include "Engine/Engine.h"
#include "Factories/TextureFactory.h"
#include "HAL/FileManager.h"
#include "IAssetTools.h"
#include "InterchangeManager.h"
#include "InterchangeSourceData.h"
#include "InterchangeGenericAssetsPipeline.h"
#include "InterchangeGenericMeshPipeline.h"
#include "Misc/PackageName.h"
#include "Misc/Paths.h"
#include "ObjectTools.h"
#include "UObject/StrongObjectPtr.h"

/** Uses Unreal's virtual-path mapping, including Engine and plugin mounts, without assuming display folder names. */
bool FOdysseyAssetImporter::ResolveDestination(const FString& Input, FString& PackagePath)
{
    FString Path = Input.TrimStartAndEnd();
    while (Path.EndsWith(TEXT("/"))) Path.LeftChopInline(1);
    const FContentBrowserItemPath BrowserPath(Path, EContentBrowserPathType::Virtual);
    PackagePath = BrowserPath.HasInternalPath() ? BrowserPath.GetInternalPathString() : Path;
    FString Filename;
    // Validate a child package so that mount roots such as /Game and /Engine are valid folders too.
    const FString Probe = PackagePath / TEXT("OdysseyDestinationCheck");
    if (!FPackageName::IsValidLongPackageName(Probe) || !FPackageName::TryConvertLongPackageNameToFilename(Probe, Filename))
    { PackagePath.Empty(); return false; }
    return true;
}

/** Starts an asynchronous model import and completes from the editor ticker, outside the task-graph callback. */
void FOdysseyAssetImporter::ImportPrepared(const FString& File, const FString& Destination, FOdysseyAssetsImported Callback)
{
    FString PackagePath;
    if (!ResolveDestination(Destination, PackagePath))
    { Callback.ExecuteIfBound({}, TEXT("Select a content folder in the Content Browser, or enter a mounted path such as /Game/Ody or /Engine/Ody.")); return; }
    if (!IFileManager::Get().FileExists(*File)) { Callback.ExecuteIfBound({}, TEXT("Import source does not exist: ") + File); return; }
    const FString Name = ObjectTools::SanitizeObjectName(FPaths::GetBaseFilename(File));
    const FString Folder = PackagePath / (Name + TEXT("_") + FGuid::NewGuid().ToString(EGuidFormats::Digits));
    const auto Complete = [Folder, Callback](const TArray<UObject*>& Objects) {
        Callback.ExecuteIfBound(Objects, Objects.IsEmpty() ? TEXT("Unreal could not create assets. Check the Output Log for importer diagnostics.") :
            FString::Printf(TEXT("Created %d assets in %s. Review them in the Content Browser, then save."), Objects.Num(), *Folder));
    };
    if (FPaths::GetExtension(File).Equals(TEXT("gltf"), ESearchCase::IgnoreCase))
    {
        auto Pipeline = MakeShared<TStrongObjectPtr<UInterchangeGenericAssetsPipeline>>(NewObject<UInterchangeGenericAssetsPipeline>());
        (*Pipeline)->MeshPipeline->bCombineStaticMeshes = true;
        (*Pipeline)->MeshPipeline->bImportSkeletalMeshes = false;
        auto Source = MakeShared<TStrongObjectPtr<UInterchangeSourceData>>(UInterchangeManager::CreateSourceData(File));
        FImportAssetParameters Parameters; Parameters.bIsAutomated = true; Parameters.bReplaceExisting = false;
        Parameters.OverridePipelines.Add(FSoftObjectPath(Pipeline->Get()));
        auto Result = UInterchangeManager::GetInterchangeManager().ImportAssetAsync(Folder, Source->Get(), Parameters);
        FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda([Result, Pipeline, Source, Complete](float) {
            if (Result->GetStatus() == UE::Interchange::FImportResult::EStatus::InProgress) return true;
            Complete(Result->GetImportedObjects()); return false;
        }));
    }
    else if (FPaths::GetExtension(File).Equals(TEXT("png"), ESearchCase::IgnoreCase))
    {
        FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda([File, Folder, Complete](float) {
            TStrongObjectPtr<UAssetImportTask> Task(NewObject<UAssetImportTask>());
            Task->Filename=File;Task->DestinationPath=Folder;Task->bAutomated=true;Task->bSave=false;Task->bReplaceExisting=false;Task->bAsync=false;
            Task->Factory=NewObject<UTextureFactory>(Task.Get());
            FModuleManager::LoadModuleChecked<FAssetToolsModule>(TEXT("AssetTools")).Get().ImportAssetTasks({Task.Get()});
            Complete(Task->GetObjects());return false;
        }));
    }
    else Callback.ExecuteIfBound({}, TEXT("Choose an SDK-prepared .gltf or .png file."));
}
/** Preserves the original panel's local texture workflow while also supporting prepared models. */
void FOdysseyAssetImporter::ImportLocalFile(const FString& File, const FString& Destination, FOdysseyAssetsImported Callback)
{
    const FString Extension = FPaths::GetExtension(File).ToLower();
    if (Extension == TEXT("gltf") || Extension == TEXT("png"))
    { ImportPrepared(File, Destination, Callback); return; }
    auto* SDK = GEngine ? GEngine->GetEngineSubsystem<UOdysseySubsystem>() : nullptr;
    if (!SDK || (Extension != TEXT("tpc") && Extension != TEXT("tga") && Extension != TEXT("jpg") && Extension != TEXT("jpeg")))
    { Callback.ExecuteIfBound({}, TEXT("Choose a glTF, PNG, TPC, TGA or JPG file.")); return; }
    const FString Cache = FPaths::ConvertRelativePathToFull(FPaths::ProjectSavedDir() / TEXT("OdysseyImports") / FGuid::NewGuid().ToString(EGuidFormats::Digits));
    if (!IFileManager::Get().MakeDirectory(*Cache, true))
    { Callback.ExecuteIfBound({}, TEXT("Could not create the import cache.")); return; }
    const FString Png = Cache / (ObjectTools::SanitizeObjectName(FPaths::GetBaseFilename(File)) + TEXT(".png"));
    SDK->ExecuteCommand(TEXT("unreal texture ") + UOdysseySubsystem::QuoteArgument(File) + TEXT(" ") + UOdysseySubsystem::QuoteArgument(Png),
        FOdysseyResultCallback::CreateLambda([Png, Destination, Callback](const FOdysseyCommandResult& Result) {
            if (!Result.bSuccess) { Callback.ExecuteIfBound({}, Result.Error + Result.Output); return; }
            ImportPrepared(Png, Destination, FOdysseyAssetsImported::CreateLambda([Callback, Result](const TArray<UObject*>& Assets, const FString& Message) {
                Callback.ExecuteIfBound(Assets, Message + TEXT("\n") + Result.Output);
            }));
        }));
}

/** Performs the game-resource conversion on the SDK worker and Unreal asset creation on the game thread. */
void FOdysseyAssetImporter::ImportResource(const FString& Resource, const FString& Kind, const FString& Destination, FOdysseyAssetsImported Callback)
{
    auto* SDK = GEngine ? GEngine->GetEngineSubsystem<UOdysseySubsystem>() : nullptr;
    if (!SDK || (Kind != TEXT("model") && Kind != TEXT("texture")) || Resource.Contains(TEXT("/")) || Resource.Contains(TEXT("\\")))
    { Callback.ExecuteIfBound({}, TEXT("Select a game resource from the browser.")); return; }
    FString PackagePath;
    if (!ResolveDestination(Destination, PackagePath))
    { Callback.ExecuteIfBound({}, TEXT("Select a content folder in the Content Browser, or enter a mounted path such as /Game/Ody or /Engine/Ody.")); return; }
    const FString Cache = FPaths::ConvertRelativePathToFull(FPaths::ProjectSavedDir() / TEXT("OdysseyImports") / FGuid::NewGuid().ToString(EGuidFormats::Digits));
    if (!IFileManager::Get().MakeDirectory(*Cache, true))
    { Callback.ExecuteIfBound({}, TEXT("Could not create the project's import cache.")); return; }
    const FString File = Cache / (ObjectTools::SanitizeObjectName(FPaths::GetBaseFilename(Resource)) + (Kind == TEXT("model") ? TEXT(".gltf") : TEXT(".png")));
    const FString Command = TEXT("unreal asset ") + UOdysseySubsystem::QuoteArgument(Resource) + TEXT(" ") + Kind + TEXT(" ") + UOdysseySubsystem::QuoteArgument(File);
    SDK->ExecuteCommand(Command, FOdysseyResultCallback::CreateLambda([File, PackagePath, Callback](const FOdysseyCommandResult& Result) {
        if (!Result.bSuccess)
        { Callback.ExecuteIfBound({}, Result.Error.IsEmpty() ? Result.Output : Result.Error); return; }
        ImportPrepared(File, PackagePath, FOdysseyAssetsImported::CreateLambda([Callback, Result](const TArray<UObject*>& Assets, const FString& Message) { Callback.ExecuteIfBound(Assets, Message + TEXT("\n\n") + Result.Output + Result.Error); }));
    }));
}
