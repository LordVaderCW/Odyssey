// Odyssey Unreal adapter: OdysseyTextureImporter.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "OdysseyTextureImporter.h"
#include "OdysseySubsystem.h"
#include "AssetToolsModule.h"
#include "AutomatedAssetImportData.h"
#include "Engine/Engine.h"
#include "Engine/Texture2D.h"
#include "Factories/TextureFactory.h"
#include "HAL/FileManager.h"
#include "IAssetTools.h"
#include "Misc/Paths.h"
#include "ObjectTools.h"
#include "UObject/StrongObjectPtr.h"

/** Converts through the SDK, then creates a new unsaved texture asset; reports completion on the game thread. */
void FOdysseyTextureImporter::Import(const FString& SourceFile, FOdysseyTextureImported Callback)
{
    const FString Source = FPaths::ConvertRelativePathToFull(SourceFile);
    auto* Subsystem = GEngine ? GEngine->GetEngineSubsystem<UOdysseySubsystem>() : nullptr;
    if (!Subsystem || !IFileManager::Get().FileExists(*Source))
    { Callback.ExecuteIfBound(nullptr, TEXT("Select an existing TPC, TGA, PNG or JPG file.")); return; }
    FString PackageName, AssetName;
    auto& Assets = FModuleManager::LoadModuleChecked<FAssetToolsModule>(TEXT("AssetTools")).Get();
    Assets.CreateUniqueAssetName(TEXT("/Game/Odyssey/") + ObjectTools::SanitizeObjectName(FPaths::GetBaseFilename(Source)),
        TEXT(""), PackageName, AssetName);
    // Keep the generated PNG for Unreal's normal texture reimport workflow.
    const FString Cache = FPaths::ConvertRelativePathToFull(FPaths::Combine(FPaths::ProjectSavedDir(),
        TEXT("OdysseyImports"), FGuid::NewGuid().ToString(EGuidFormats::Digits)));
    if (!IFileManager::Get().MakeDirectory(*Cache, true))
    { Callback.ExecuteIfBound(nullptr, TEXT("Could not create the project's Odyssey import cache.")); return; }
    const FString Png = FPaths::Combine(Cache, AssetName + TEXT(".png"));
    const auto Literal = [](const FString& Value) { return TEXT("@\"") + Value.Replace(TEXT("\""), TEXT("\"\"")) + TEXT("\""); };
    const FString Code = TEXT("var image = new clsImageSystem(); image.LoadImageFile(") + Literal(Source) +
        TEXT("); using (var bitmap = image.CreateBitmap()) using (var stream = new MemoryStream()) {") +
        TEXT(" bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Png); session.SaveBytes(") + Literal(Png) + TEXT(", stream.ToArray()); }");
    Subsystem->ExecuteCommand(TEXT("sdk eval ") + UOdysseySubsystem::QuoteArgument(Code),
        FOdysseyResultCallback::CreateLambda([Callback, Png, PackageName](const FOdysseyCommandResult& Result) {
            if (!Result.bSuccess) { Callback.ExecuteIfBound(nullptr, Result.Error); return; }
            TStrongObjectPtr<UAutomatedAssetImportData> Data(NewObject<UAutomatedAssetImportData>());
            Data->Filenames.Add(Png);
            Data->DestinationPath = FPaths::GetPath(PackageName);
            Data->bReplaceExisting = false;
            Data->bSkipReadOnly = true;
            Data->Factory = NewObject<UTextureFactory>(Data.Get());
            const auto Imported = FModuleManager::LoadModuleChecked<FAssetToolsModule>(TEXT("AssetTools")).Get().ImportAssetsAutomated(Data.Get());
            UTexture2D* Texture = Imported.Num() == 1 ? Cast<UTexture2D>(Imported[0]) : nullptr;
            Callback.ExecuteIfBound(Texture, Texture ? TEXT("Created ") + Texture->GetPathName() +
                TEXT(". Review and save the asset in the Content Browser.") : TEXT("Unreal could not import the decoded image."));
        }));
}
