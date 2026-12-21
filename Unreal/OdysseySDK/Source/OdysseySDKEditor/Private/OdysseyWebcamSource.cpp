// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyWebcamSource.h"
#include "MediaPlayer.h"
#include "MediaCaptureSupport.h"
#include "IMediaCaptureSupport.h"
#include "IMediaEventSink.h"
#include "ILiveLinkClient.h"
#include "ILiveLinkSource.h"
#include "LiveLinkSourceFactory.h"
#include "Features/IModularFeatures.h"
#include "MetaHumanVideoLiveLinkSubjectSettings.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/SBoxPanel.h"

namespace
{
    ILiveLinkClient* LiveClient()
    {
        return IModularFeatures::Get().IsModularFeatureAvailable(ILiveLinkClient::ModularFeatureName)
            ?&IModularFeatures::Get().GetModularFeature<ILiveLinkClient>(ILiveLinkClient::ModularFeatureName):nullptr;
    }
}
FString FOdysseyWebcamFormat::Label() const{return FString::Printf(TEXT("%d x %d | %.2f fps | %s (track %d)"),Size.X,Size.Y,FPS,*Type,Track);}
bool FOdysseyWebcamFormat::Supported() const
{
    return Track>=0&&Format>=0&&Size.X>500&&Size.Y>500&&FMath::IsFinite(FPS)&&FPS>=24
        &&(Type==TEXT("NV12")||Type==TEXT("YUY2")||Type==TEXT("UYVY")||Type==TEXT("BGRA"));
}
double FOdysseyWebcamFormat::Preference() const
{
    // Prefer 1080p/30; avoid silently choosing a costly 4K/60 mode on a capture workstation.
    return FMath::Abs(double(FPS)-30)*10000+FMath::Abs(Size.X-1920)+FMath::Abs(Size.Y-1080)+(Type==TEXT("NV12")?0:1);
}
FOdysseyWebcamSource::FOdysseyWebcamSource(){}
FOdysseyWebcamSource::~FOdysseyWebcamSource(){Stop();}
void FOdysseyWebcamSource::RefreshDevices()
{
    if(Running()||Probing)return;
    TArray<FMediaCaptureDeviceInfo> Found;MediaCaptureSupport::EnumerateVideoCaptureDevices(Found);
    const FString Prior=Device?Device->URL:FString();Devices.Empty();Device.Reset();
    for(const auto& Item:Found)
    {
        auto Entry=MakeShared<FOdysseyWebcamDevice>();Entry->Name=Item.DisplayName.ToString();Entry->URL=Item.Url;Devices.Add(Entry);
        if(Entry->URL==Prior)Device=Entry;
    }
    if(!Device){Formats.Empty();Format.Reset();}
    Status=Devices.IsEmpty()?TEXT("No desktop webcam found. Connect the BRIO, allow camera access for desktop apps in Windows, then Refresh.")
        :TEXT("Select a webcam to read its video formats. No microphone is used.");
}
void FOdysseyWebcamSource::CancelProbe()
{
    Probing=false;
    if(Probe.IsValid()){Probe->OnMediaEvent().RemoveAll(this);Probe->Close();Probe.Reset();}
}
void FOdysseyWebcamSource::SelectDevice(TSharedPtr<FOdysseyWebcamDevice> Value)
{
    if(Running())return;
    CancelProbe();Formats.Empty();Format.Reset();Device=Value;
    if(!Device||!Devices.Contains(Device)){Device.Reset();Status=TEXT("Select an available desktop webcam.");return;}
    Probe.Reset(NewObject<UMediaPlayer>());Probe->PlayOnOpen=false;
    Probe->OnMediaEvent().AddRaw(this,&FOdysseyWebcamSource::MediaEvent);
    Probing=true;ProbeStarted=FPlatformTime::Seconds();Status=TEXT("Reading webcam video tracks and formats...");
    Probe->OpenUrl(Device->URL); // inspect MediaOpenFailed too: BRIO can expose usable later tracks
}
void FOdysseyWebcamSource::MediaEvent(EMediaEvent Event)
{
    if(!Probing||!Probe.IsValid()||(Event!=EMediaEvent::MediaOpened&&Event!=EMediaEvent::MediaOpenFailed))return;
    // BRIO's first track may report MediaOpenFailed; usable video formats can still exist on later tracks.
    for(int32 Track=0;Track<Probe->GetNumTracks(EMediaPlayerTrack::Video);++Track)
        for(int32 Index=0;Index<Probe->GetNumTrackFormats(EMediaPlayerTrack::Video,Track);++Index)
        {
            auto Candidate=MakeShared<FOdysseyWebcamFormat>();Candidate->Track=Track;Candidate->Format=Index;
            Candidate->Size=Probe->GetVideoTrackDimensions(Track,Index);Candidate->FPS=Probe->GetVideoTrackFrameRate(Track,Index);Candidate->Type=Probe->GetVideoTrackType(Track,Index);
            if(Candidate->Supported())Formats.Add(Candidate);
        }
    Formats.StableSort([](const auto& A,const auto& B){return A->Preference()<B->Preference();});
    if(!Formats.IsEmpty())Format=Formats[0];
    Probing=false;Probe->Close(); // release the device before the MetaHuman solver takes ownership
    Status=Format?TEXT("Format ready. Start webcam enables facial and head tracking.")
        :TEXT("No usable video formats. Close other camera apps, check Windows permissions, and refresh. Try another USB port if needed.");
}
void FOdysseyWebcamSource::Tick()
{
    if(Probing&&FPlatformTime::Seconds()-ProbeStarted>8){CancelProbe();Status=TEXT("Webcam format discovery timed out. Check permissions or another app using the camera, then reselect it.");}
    if(SourceGuid.IsValid()&&!Running()){Stop();Status=TEXT("Webcam source was removed from Live Link. Start webcam to reconnect.");}
}
bool FOdysseyWebcamSource::CanStart() const{return !Running()&&!Probing&&Device&&Format&&Devices.Contains(Device)&&Formats.Contains(Format)&&Format->Supported();}
bool FOdysseyWebcamSource::Start()
{
    if(!CanStart()){Status=TEXT("Select a webcam and supported video format before starting.");return false;}
    if(ObservedSettings.IsValid())ObservedSettings->UpdateDelegate.RemoveAll(this);
    ObservedSettings.Reset();
    CancelProbe();FModuleManager::Get().LoadModule(TEXT("LiveLink"));FModuleManager::Get().LoadModule(TEXT("MetaHumanLocalLiveLinkSource"));
    auto* Client=LiveClient();auto* FactoryClass=LoadClass<ULiveLinkSourceFactory>(nullptr,TEXT("/Script/MetaHumanLocalLiveLinkSource.MetaHumanVideoLiveLinkSourceFactory"));
    auto VideoSource=FactoryClass?FactoryClass->GetDefaultObject<ULiveLinkSourceFactory>()->CreateSource(FString()):nullptr;
    if(!Client||!VideoSource){Status=TEXT("MetaHuman video source is unavailable. Enable MetaHuman Live Link and restart Unreal.");return false;}
    SourceGuid=Client->AddSource(VideoSource);
    if(!SourceGuid.IsValid()){Status=TEXT("Could not create the MetaHuman video source.");return false;}
    Subject=FName(*(TEXT("Odyssey Webcam - ")+Device->Name+TEXT(" - ")+SourceGuid.ToString(EGuidFormats::Digits).Left(8)));
    TStrongObjectPtr<UMetaHumanVideoLiveLinkSubjectSettings> SubjectSettings(NewObject<UMetaHumanVideoLiveLinkSubjectSettings>());
    auto& Params=SubjectSettings->MediaSourceCreateParams;Params.VideoName=Device->Name;Params.VideoURL=Device->URL;
    Params.VideoTrack=Format->Track;Params.VideoTrackFormat=Format->Format;Params.VideoTrackFormatName=Format->Label();
    SubjectSettings->bHeadOrientation=true;SubjectSettings->bHeadTranslation=true;SubjectSettings->bHeadStabilization=true;SubjectSettings->Setup();
    FLiveLinkSubjectPreset Preset;Preset.Key={SourceGuid,Subject};Preset.Role=SubjectSettings->Role;Preset.Settings=SubjectSettings.Get();Preset.bEnabled=true;
    if(!Client->CreateSubject(Preset)){Stop();Status=TEXT("Could not create the webcam tracking subject.");return false;}
    ObservedSettings=Settings();
    if(ObservedSettings.IsValid())ObservedSettings->UpdateDelegate.AddRaw(this,&FOdysseyWebcamSource::ProcessingUpdate);
    RateFrames=0;ProcessingFPS=0;LastDropped=0;ProcessingStatus=TEXT("Starting MetaHuman video processing...");
    Status=Device->Name+TEXT(" | ")+Format->Label();return true;
}
void FOdysseyWebcamSource::Stop()
{
    if(ObservedSettings.IsValid())ObservedSettings->UpdateDelegate.RemoveAll(this);
    ObservedSettings.Reset();ProcessingStatus.Empty();
    CancelProbe();if(SourceGuid.IsValid())if(auto* Client=LiveClient())Client->RemoveSource(SourceGuid);
    SourceGuid.Invalidate();Subject=NAME_None;Status=TEXT("Desktop webcam stopped.");
}
bool FOdysseyWebcamSource::Running() const
{
    auto* Client=LiveClient();return SourceGuid.IsValid()&&Client&&Client->GetSourceSettings(SourceGuid)!=nullptr;
}
UMetaHumanVideoLiveLinkSubjectSettings* FOdysseyWebcamSource::Settings() const
{
    auto* Client=LiveClient();return Running()?Cast<UMetaHumanVideoLiveLinkSubjectSettings>(Client->GetSubjectSettings({SourceGuid,Subject})):nullptr;
}
bool FOdysseyWebcamSource::CalibrateHead()
{
    if(auto* Value=Settings();Value&&Value->bIsLiveProcessing){Value->CaptureNeutralHeadTranslation();return true;}return false;
}
FString FOdysseyWebcamSource::LiveStatus() const
{
    auto* Value=Settings();if(!Value)return Status;
    FString Result=Status+TEXT("\n")+ProcessingStatus;
    if(ProcessingFPS>0)Result+=FString::Printf(TEXT(" | %.2f processing fps"),ProcessingFPS);
    if(LastDropped>0&&FPlatformTime::Seconds()-LastDropped<2)Result+=TEXT("\nFrames are being dropped; try a lower resolution.");
    if(Value->CaptureNeutralHeadTranslationCountdown>=0)Result+=TEXT("\nHold a neutral head pose for calibration.");
    return Result;
}
void FOdysseyWebcamSource::ProcessingUpdate(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data)
{
    // Epic broadcasts these updates on the game thread. Read metadata only; no video monitor is needed.
    check(IsInGameThread());
    using namespace UE::MetaHuman::Pipeline;
    if(!Data)return;
    const auto Exit=Data->GetExitStatus();
    if(Exit!=EPipelineExitStatus::Unknown)
    {
        ProcessingFPS=0;
        ProcessingStatus=(Exit==EPipelineExitStatus::Ok||Exit==EPipelineExitStatus::Aborted)?TEXT("Processing stopped.")
            :TEXT("Processing error: ")+Data->GetErrorNodeMessage();
        return;
    }
    const double Now=FPlatformTime::Seconds();
    if(RateFrames==0)RateStarted=Now;
    ++RateFrames;
    if(Now-RateStarted>=2){ProcessingFPS=(RateFrames-1)/(Now-RateStarted);RateFrames=0;}
    const FString StatePin=TEXT("RealtimeMonoSolver.State Out");
    if(Data->HasData<int32>(StatePin))
    {
        switch(static_cast<EHyprsenseRealtimeNodeState>(Data->GetData<int32>(StatePin)))
        {
            case EHyprsenseRealtimeNodeState::OK:ProcessingStatus=TEXT("Tracking face.");break;
            case EHyprsenseRealtimeNodeState::NoFace:ProcessingStatus=TEXT("No face detected. Face the camera.");break;
            case EHyprsenseRealtimeNodeState::SubjectTooFar:ProcessingStatus=TEXT("Move closer to the camera.");break;
            default:ProcessingStatus=TEXT("Waiting for face tracking.");break;
        }
    }
    const FString DropPin=TEXT("MediaPlayer.Dropped Frame Out");
    if(Data->HasData<bool>(DropPin)&&Data->GetData<bool>(DropPin))LastDropped=Now;
}

void SOdysseyWebcamControls::Construct(const FArguments& Args)
{
    Source=Args._Source;Source->RefreshDevices();
    auto Editable=[this,Allowed=Args._CanConfigure]{return Allowed.Get(true)&&!Source->Running();};
    auto Body=SNew(SVerticalBox);
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Select a webcam such as Logitech BRIO. Selecting it briefly opens the camera to read video formats; Start enables tracking.")))];
    TSharedPtr<SComboBox<TSharedPtr<FOdysseyWebcamDevice>>> Picker;
    Body->AddSlot().AutoHeight().Padding(3)[SAssignNew(Picker,SComboBox<TSharedPtr<FOdysseyWebcamDevice>>).OptionsSource(&Source->Devices).IsEnabled_Lambda(Editable)
        .OnGenerateWidget_Lambda([](auto Item){return SNew(STextBlock).Text(FText::FromString(Item->Name));})
        .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){if(Item)Source->SelectDevice(Item);})
        [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Source->Device?Source->Device->Name:TEXT("Select desktop webcam"));})]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Refresh webcams"))).IsEnabled_Lambda([this,Editable]{return Editable()&&!Source->Probing;})
        .OnClicked_Lambda([this,Weak=TWeakPtr<SComboBox<TSharedPtr<FOdysseyWebcamDevice>>>(Picker)]{Source->RefreshDevices();if(auto P=Weak.Pin())P->RefreshOptions();return FReply::Handled();})];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).Text(FText::FromString(TEXT("Video format (1080p / 30 fps preferred)")))];
    Body->AddSlot().AutoHeight().Padding(3)[SAssignNew(FormatPicker,SComboBox<TSharedPtr<FOdysseyWebcamFormat>>).OptionsSource(&Source->Formats).IsEnabled_Lambda([this,Editable]{return Editable()&&!Source->Probing&&!Source->Formats.IsEmpty();})
        .OnComboBoxOpening_Lambda([this]{FormatPicker->RefreshOptions();})
        .OnGenerateWidget_Lambda([](auto Item){return SNew(STextBlock).Text(FText::FromString(Item->Label()));})
        .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){if(Item)Source->Format=Item;})
        [SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Source->Format?Source->Format->Label():TEXT("Select a webcam first"));})]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().FillWidth(1).Padding(0,0,3,0)[SNew(SButton).Text(FText::FromString(TEXT("Start webcam"))).IsEnabled_Lambda([this,Editable]{return Editable()&&Source->CanStart();})
            .OnClicked_Lambda([this,Callback=Args._OnStarted]{if(Source->Start()&&Callback)Callback(Source->Subject);return FReply::Handled();})]
        +SHorizontalBox::Slot().FillWidth(1)[SNew(SButton).Text(FText::FromString(TEXT("Stop webcam"))).IsEnabled_Lambda([this]{return Source->Running()||Source->Probing;})
            .OnClicked_Lambda([this,Callback=Args._OnStopped]{const FName Name=Source->Subject;Source->Stop();if(Callback)Callback(Name);return FReply::Handled();})]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Capture neutral head position"))).IsEnabled_Lambda([this]{return Source->Running();})
        .OnClicked_Lambda([this]{Source->CalibrateHead();return FReply::Handled();})];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Source->LiveStatus());})];
    ChildSlot[SNew(SExpandableArea).InitiallyCollapsed(false).HeaderContent()[SNew(STextBlock).Text(FText::FromString(TEXT("Desktop webcam")))].BodyContent()[Body]];
}
