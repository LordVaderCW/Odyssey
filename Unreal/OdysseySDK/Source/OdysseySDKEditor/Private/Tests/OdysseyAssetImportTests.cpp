// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.
#if WITH_DEV_AUTOMATION_TESTS
#include "Misc/AutomationTest.h"
#include "OdysseyAssetImporter.h"
#include "OdysseySubsystem.h"
#include "Engine/Engine.h"
#include "Engine/World.h"
#include "Engine/StaticMesh.h"
#include "Engine/StaticMeshActor.h"
#include "Engine/DirectionalLight.h"
#include "Engine/SkyLight.h"
#include "Components/StaticMeshComponent.h"
#include "Components/DirectionalLightComponent.h"
#include "Components/SkyLightComponent.h"
#include "Editor.h"
#include "FileHelpers.h"
#include "Misc/CommandLine.h"
#include "Misc/FileHelper.h"
#include "Misc/PackageName.h"
#include "Misc/Paths.h"
#include "UObject/Package.h"
#include "UObject/SavePackage.h"
#include "UObject/StrongObjectPtr.h"
#include "Widgets/SWindow.h"
#include "SOdysseyPanel.h"

namespace
{
    /** Owns a sequential sample import and its verification evidence. Runs only with an explicit game path. */
    class FImportOdysseySamples : public IAutomationLatentCommand
    {
        FAutomationTestBase* Test;
        FString GamePath, Destination, Report;
        TArray<FString> Names { TEXT("plc_crate"), TEXT("plc_footlker"), TEXT("c_drdastro"), TEXT("c_gizka") };
        TArray<TStrongObjectPtr<UStaticMesh>> Meshes;
        int32 Index = -1;
        bool bWaiting = false, bReady = false, bFailed = false;
        double Started = 0;
    public:
        /** Captures the requested installation and a unique project content destination. */
        FImportOdysseySamples(FAutomationTestBase* InTest, FString InGamePath)
            : Test(InTest), GamePath(MoveTemp(InGamePath)), Destination(TEXT("/Game/Odyssey/Samples_") + FGuid::NewGuid().ToString(EGuidFormats::Digits)) {}
        /** Exports and imports one resource at a time, saves created packages and verifies real geometry. */
        virtual bool Update() override
        {
            auto* SDK = GEngine->GetEngineSubsystem<UOdysseySubsystem>();
            if (bWaiting)
            {
                if (!bReady) { if (FPlatformTime::Seconds()-Started < 180) return false; Test->AddError(TEXT("Sample import timed out.")); SDK->Disconnect(); return true; }
                bWaiting=false;bReady=false;if(bFailed){SDK->Disconnect();return true;}Index++;
            }
            if(Index<0)
            {
                bWaiting=true;Started=FPlatformTime::Seconds();
                SDK->ExecuteCommand(UOdysseySubsystem::GameCommand(EOdysseyGame::KotOR,GamePath),FOdysseyResultCallback::CreateLambda([this](const FOdysseyCommandResult& Result){bFailed=!Result.bSuccess;bReady=true;if(bFailed)Test->AddError(Result.Error+Result.Output);}));
                return false;
            }
            if(Index<Names.Num())
            {
                bWaiting=true;Started=FPlatformTime::Seconds();
                FOdysseyAssetImporter::ImportResource(Names[Index],TEXT("model"),Destination,FOdysseyAssetsImported::CreateLambda([this](const TArray<UObject*>& Objects,const FString& Message){
                    Report+=Names[Index]+TEXT("\n")+Message+TEXT("\n");int32 MeshCount=0;
                    for(UObject* Object:Objects)
                    {
                        if(auto* Mesh=Cast<UStaticMesh>(Object))
                        {
                            MeshCount++;Meshes.Emplace(Mesh);
                            Test->TestTrue(TEXT("Imported mesh has triangles"),Mesh->GetNumTriangles(0)>0);
                            Test->TestTrue(TEXT("Imported mesh has materials"),Mesh->GetStaticMaterials().Num()>0);
                            Report+=FString::Printf(TEXT("Verified %s: %d triangles; size %s cm\n"),*Mesh->GetPathName(),Mesh->GetNumTriangles(0),*Mesh->GetBoundingBox().GetSize().ToString());
                        }
                        UPackage* Package=Object->GetOutermost();FSavePackageArgs Args;Args.TopLevelFlags=RF_Public|RF_Standalone;Args.SaveFlags=SAVE_NoError;
                        const FString Filename=FPackageName::LongPackageNameToFilename(Package->GetName(),FPackageName::GetAssetPackageExtension());
                        if(!UPackage::SavePackage(Package,nullptr,*Filename,Args)){bFailed=true;Test->AddError(TEXT("Could not save imported package: ")+Filename);}
                    }
                    if(MeshCount!=1){bFailed=true;Test->AddError(TEXT("Expected one combined static mesh for ")+Names[Index]+TEXT(". ")+Message);}
                    bReady=true;
                }));
                return false;
            }
            // The test runs in its own editor process. Create a new showcase map, never touch a user's current level.
            UWorld* World=GEditor->NewMap();
            for(int32 i=0;i<Meshes.Num();i++)
            {
                auto* Mesh=Meshes[i].Get();const FBox Bounds=Mesh->GetBoundingBox();
                auto* Actor=World->SpawnActor<AStaticMeshActor>(FVector(i*200.0,0,-Bounds.Min.Z),FRotator::ZeroRotator);
                Actor->GetStaticMeshComponent()->SetStaticMesh(Mesh);Actor->SetActorLabel(Names[i]);
            }
            auto* Floor=World->SpawnActor<AStaticMeshActor>(FVector(300,0,-10),FRotator::ZeroRotator);
            Floor->GetStaticMeshComponent()->SetStaticMesh(LoadObject<UStaticMesh>(nullptr,TEXT("/Engine/BasicShapes/Cube.Cube")));
            Floor->SetActorScale3D(FVector(12,8,0.2));Floor->SetActorLabel(TEXT("Display floor"));
            auto* Light=World->SpawnActor<ADirectionalLight>(FVector(0,0,400),FRotator(-50,-30,0));Light->GetLightComponent()->SetIntensity(6);
            auto* Sky=World->SpawnActor<ASkyLight>();Sky->GetLightComponent()->SetIntensity(1);
            const FString Map=Destination/TEXT("OdysseySampleGallery");
            const FString MapFile=FPackageName::LongPackageNameToFilename(Map,FPackageName::GetMapPackageExtension());
            Test->TestTrue(TEXT("Saved sample gallery map"),FEditorFileUtils::SaveLevel(World->PersistentLevel,MapFile));
            Report+=TEXT("\nGallery: ")+Map+TEXT("\nStatic rest-pose assets; no skeletons or animation.\n");
            FFileHelper::SaveStringToFile(Report,*(FPaths::ProjectSavedDir()/TEXT("OdysseySampleImports.txt")));
            Test->AddInfo(Report);SDK->Disconnect();return true;
        }
    };
}

IMPLEMENT_SIMPLE_AUTOMATION_TEST(FOdysseyAssetImportTest,"Odyssey.SDK.AssetImport",EAutomationTestFlags::EditorContext|EAutomationTestFlags::EngineFilter)
/** Explicitly imports and saves four installed-game samples, including a gallery map, in the selected test project. */
bool FOdysseyAssetImportTest::RunTest(const FString& Parameters)
{
    FString GamePath;
    if(!FParse::Value(FCommandLine::Get(),TEXT("OdysseySampleGame="),GamePath))
    {AddWarning(TEXT("Sample import skipped. Supply -OdysseySampleGame with a KotOR I installation to create sample assets."));return true;}
    // Constructing the widget also exercises the browser's initial Slate layout and bindings.
    TSharedRef<SOdysseyPanel> Panel=SNew(SOdysseyPanel);
    ADD_LATENT_AUTOMATION_COMMAND(FImportOdysseySamples(this,GamePath));return true;
}
#endif
