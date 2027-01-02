// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "UObject/StrongObjectPtr.h"
#include "Widgets/SCompoundWidget.h"
#include "Styling/SlateBrush.h"
template<typename OptionType> class SComboBox;
class UMediaPlayer;
class ILiveLinkSource;
class UTexture2D;
enum class EMediaEvent;
class UMetaHumanVideoLiveLinkSubjectSettings;
namespace UE::MetaHuman::Pipeline { class FPipelineData; }

struct FOdysseyWebcamDevice { FString Name,URL; };
struct FOdysseyWebcamFormat
{
    int32 Track=INDEX_NONE,Format=INDEX_NONE;
    FIntPoint Size=FIntPoint::ZeroValue;
    float FPS=0;
    FString Type;
    FString Label() const;
    bool Supported() const;
    double Preference() const;
};

/** Owns only the local video source created here. Enumeration never opens a device; format probing opens video only. */
class FOdysseyWebcamSource
{
public:
    FOdysseyWebcamSource();
    ~FOdysseyWebcamSource();
    TArray<TSharedPtr<FOdysseyWebcamDevice>> Devices;
    TArray<TSharedPtr<FOdysseyWebcamFormat>> Formats;
    TSharedPtr<FOdysseyWebcamDevice> Device;
    TSharedPtr<FOdysseyWebcamFormat> Format;
    FString Status=TEXT("Select a camera device.");
    FSlateBrush PreviewBrush;
    bool Probing=false;
    FName Subject;
    void RefreshDevices();
    void SelectDevice(TSharedPtr<FOdysseyWebcamDevice> Value);
    void CancelProbe();
    void Tick();
    bool CanStart() const;
    bool Start();
    void Stop();
    bool Running() const;
    bool CalibrateHead();
    FString LiveStatus() const;
    FGuid SourceId() const{return SourceGuid;}
private:
    TStrongObjectPtr<UMediaPlayer> Probe;
    TStrongObjectPtr<UTexture2D> PreviewTexture;
    TSharedPtr<ILiveLinkSource> VideoSource;
    bool ProcessingEnded=false;
    double StartTime=0,LastPreview=0;
    int32 Processed=0,Tracked=0;
    FGuid SourceGuid;
    double ProbeStarted=0;
    TWeakObjectPtr<UMetaHumanVideoLiveLinkSubjectSettings> ObservedSettings;
    FString ProcessingStatus;
    double RateStarted=0,LastDropped=0;
    int32 RateFrames=0;
    double ProcessingFPS=0;
    void ShutdownForExit();
    void MediaEvent(EMediaEvent Event);
    void ProcessingUpdate(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data);
    UMetaHumanVideoLiveLinkSubjectSettings* Settings() const;
};

/** Compact device/format controls within Animation Suite. */
class SOdysseyWebcamControls : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyWebcamControls){}
        SLATE_ARGUMENT(TSharedPtr<FOdysseyWebcamSource>,Source)
        SLATE_ARGUMENT(TFunction<void(FName)>,OnStarted)
        SLATE_ARGUMENT(TFunction<void(FName)>,OnStopped)
        SLATE_ATTRIBUTE(bool,CanConfigure)
    SLATE_END_ARGS()
    void Construct(const FArguments& Args);
private:
    TSharedPtr<FOdysseyWebcamSource> Source;
    TSharedPtr<SComboBox<TSharedPtr<FOdysseyWebcamFormat>>> FormatPicker;
};
