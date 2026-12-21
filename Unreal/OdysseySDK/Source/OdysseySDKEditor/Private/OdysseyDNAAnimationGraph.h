// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "OdysseyDNAAnimation.h"
#include "UObject/StrongObjectPtr.h"
class UAnimBlueprint;
class USkeletalMesh;
class USkeletalMeshComponent;
class FPreviewScene;
class SWidget;
class SWindow;
class FOdysseyFacePoseLibrary;
struct FOdysseyFaceFrame;
struct FOdysseyDNAProfileCache;

/** Hosts a real AnimBlueprint on an isolated component, then feeds its evaluated result into RigLogic. */
class FOdysseyDNAAnimationGraph : public TSharedFromThis<FOdysseyDNAAnimationGraph>
{
public:
    FOdysseyDNAAnimationGraph();
    ~FOdysseyDNAAnimationGraph();
    bool Enabled=false;
    FString Path,Name=TEXT("DNA_Performance"),Status,WatchControl=TEXT("CTRL_expressions_jawOpen");
    FOdysseyDNAPerformance LastOutput;
    TMap<FName,float> Parameters;
    FString ParameterName=TEXT("ExpressionStrength");
    float ParameterValue=1;
    double LastSeconds=0;
    FString LastBakedPath;
    bool Select(const FString& AssetPath);
    void OpenEditor();
    TSharedPtr<SWindow> EditorWindow() const;
    bool Evaluate(USkeletalMesh* Mesh,const FOdysseyDNAInputs& Inputs,FOdysseyDNAPerformance& Output,const FOdysseyFaceFrame* Speech=nullptr);
    bool BakeRecording(USkeletalMesh* Mesh,const FString& Character,const FOdysseyFacePoseLibrary& Recording,const FOdysseyFacePoseLibrary& Layers,const FString& AssetName);
    static UAnimBlueprint* Create(USkeletalMesh* Mesh,const FString& Name,FString& Error,bool Save=true);
    TSharedRef<SWidget> Controls(TFunction<USkeletalMesh*()> Mesh,FSimpleDelegate Changed);
private:
    TStrongObjectPtr<UAnimBlueprint> Blueprint;
    TUniquePtr<FPreviewScene> Scene;
    USkeletalMeshComponent* Component=nullptr;
    TMap<FString,TSharedPtr<FOdysseyDNAProfileCache>> Profiles;
    FDelegateHandle ModifiedHandle,PropertyHandle;
    bool PrepareProfiles(USkeletalMesh* Mesh,FOdysseyDNAInputs& Inputs,const FOdysseyFaceFrame* Speech);
};
