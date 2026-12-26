// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "OdysseyVideoInput.h"
#include "UObject/StrongObjectPtr.h"
#include "Widgets/SCompoundWidget.h"
#include "Styling/SlateBrush.h"

class UMetaHumanVideoBaseLiveLinkSubjectSettings;
class UTexture2D;
class FMetaHumanLocalLiveLinkSource;
struct FOdysseyVideoPerformanceState;
struct FOdysseyVideoPreviewState;
namespace UE::MetaHuman::Pipeline { class FPipelineData; }

/** Owns one explicitly started video solver; existing Live Link sources remain independent. */
class FOdysseyVideoPerformance
{
public:
    FOdysseyVideoPerformance();
    ~FOdysseyVideoPerformance();
    FOdysseyVideoInputConfig Config;
    FName Subject;
    FString Status=TEXT("Select a capture source.");
    bool InputEnabled=true;
    FOdysseyVideoInfo Info;
    void OpenFile(const FString& File);
    void SeekPreview(double Seconds);
    bool PreviewLoading() const;
    bool Overlay=true;
    FSlateBrush PreviewBrush;
    bool Start();
    void Stop();
    void Tick();
    bool Running() const;
    bool Tracking() const;
    bool CalibrateHead();
    void SetOverlay(bool Enabled);
    double Position() const;
    FString LiveStatus() const;
    FGuid SourceId() const{return SourceGuid;}
private:
    FGuid SourceGuid;
    TSharedPtr<FMetaHumanLocalLiveLinkSource> Source;
    TSharedPtr<FOdysseyVideoPerformanceState> State;
    TSharedPtr<FOdysseyVideoPreviewState> PreviewState;
    double PreviewSeconds=0;
    TWeakObjectPtr<UMetaHumanVideoBaseLiveLinkSubjectSettings> Settings;
    TStrongObjectPtr<UTexture2D> Texture;
    double LastTracked=0;
    bool FaceTracked=false;
    FString TrackingStatus;
    void Update(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data);
    void UpdatePreview(FIntPoint Size,const TArray<uint8>& Pixels);
};

class SOdysseyVideoPerformanceControls : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyVideoPerformanceControls):_InputKind(EOdysseyVideoInput::Display){}
        SLATE_ARGUMENT(EOdysseyVideoInput,InputKind)
        SLATE_ARGUMENT(TSharedPtr<FOdysseyVideoPerformance>,Source)
        SLATE_ARGUMENT(TFunction<void(FName)>,OnStarted)
        SLATE_ARGUMENT(TFunction<void(FName)>,OnStopped)
        SLATE_ATTRIBUTE(bool,CanConfigure)
    SLATE_END_ARGS()
    void Construct(const FArguments& Args);
private:
    TSharedPtr<FOdysseyVideoPerformance> Source;
    TArray<TSharedPtr<FOdysseyVideoDisplay>> Displays;
    bool PreviewScrubbing=false;
    double SeekSeconds=0;
};
