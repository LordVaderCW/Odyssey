// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyWebcamSource.h"
#include "OdysseyDNAIcons.h"
#include "Engine/Texture2D.h"
#include "TextureResource.h"
#include "Widgets/Images/SImage.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Layout/SScaleBox.h"
#include "Widgets/Layout/SBorder.h"
#include "Styling/CoreStyle.h"
#include "MediaPlayer.h"
#include "MediaCaptureSupport.h"
#include "IMediaCaptureSupport.h"
#include "IMediaEventSink.h"
#include "ILiveLinkClient.h"
#include "ILiveLinkSource.h"
#include "OdysseyCaptureSubject.h"
#include "Editor.h"
#include "Async/TaskGraphInterfaces.h"
#include "MetaHumanLocalLiveLinkSource.h"
#include "MetaHumanVideoLiveLinkSourceSettings.h"
// UE 5.6 exports the camera implementation but keeps the declaration here.
#include "MetaHumanLocalLiveLinkSource/Private/MetaHumanVideoLiveLinkSubject.h"
#include "Features/IModularFeatures.h"
#include "MetaHumanVideoLiveLinkSubjectSettings.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Styling/AppStyle.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/SBoxPanel.h"

namespace
{
    class FOdysseyWebcamLiveSource final : public FMetaHumanLocalLiveLinkSource
    {
        using FCamera=TOdysseyCaptureSubject<FMetaHumanVideoLiveLinkSubject>;
        TWeakPtr<FCamera> Camera;
    public:
        // Interpolate only once, in the live timeline. Use the original solver timestamps.
        void InitializeSettings(ULiveLinkSourceSettings* SourceSettings) override
        {
            FMetaHumanLocalLiveLinkSource::InitializeSettings(SourceSettings);
            SourceSettings->Mode=ELiveLinkSourceMode::Latest;
        }
        void DrainForExit(){if(auto Active=Camera.Pin())Active->DrainForExit();}
        ~FOdysseyWebcamLiveSource() override{RequestSourceShutdown();}
        FText GetSourceType() const override{return FText::FromString(TEXT("Odyssey webcam"));}
        TSubclassOf<ULiveLinkSourceSettings> GetSettingsClass() const override{return UMetaHumanVideoLiveLinkSourceSettings::StaticClass();}
        TSharedPtr<FMetaHumanLocalLiveLinkSubject> CreateSubject(const FName& Name,UMetaHumanLocalLiveLinkSubjectSettings* SettingsIn) override
        {
            auto* Video=CastChecked<UMetaHumanVideoLiveLinkSubjectSettings>(SettingsIn);
            auto NewCamera=MakeShared<FCamera>(LiveLinkClient,SourceGuid,Name,Video);
            Camera=NewCamera;
            return FCamera::Protect<FCamera>(NewCamera,Video);
        }
    };

    ILiveLinkClient* LiveClient()
    {
        return IModularFeatures::Get().IsModularFeatureAvailable(ILiveLinkClient::ModularFeatureName)
            ?&IModularFeatures::Get().GetModularFeature<ILiveLinkClient>(ILiveLinkClient::ModularFeatureName):nullptr;
    }
}
FString FOdysseyWebcamFormat::Label() const{return FString::Printf(TEXT("%d x %d | %.2f fps | %s (track %d)"),Size.X,Size.Y,FPS,*Type,Track);}
bool FOdysseyWebcamFormat::Supported() const
{
    return Track>=0&&Format>=0&&Size.X>500&&Size.Y>500&&Size.X<=1920&&Size.Y<=1080&&FMath::IsFinite(FPS)&&FPS>=24
        &&(Type==TEXT("NV12")||Type==TEXT("YUY2")||Type==TEXT("UYVY")||Type==TEXT("BGRA"));
}
double FOdysseyWebcamFormat::Preference() const
{
    // Keep 1080p when available. Prefer native 60 (including 59.94) within each size.
    return (1920-Size.X+1080-Size.Y)*10000.+FMath::Abs(double(FPS)-60)*10+(Type==TEXT("NV12")?0:1);
}
void FOdysseyWebcamSource::BuildProfiles()
{
    Profiles.Reset();
    auto Add=[this](const TCHAR* Label,FIntPoint Size,float Rate,int32 Setting)
    {
        for(const auto& Mode:Formats)
        {
            if(Mode->Size!=Size||FMath::Abs(Mode->FPS-Rate)>.1f)continue;
            auto Profile=MakeShared<FOdysseyWebcamProfile>();
            Profile->Label=Label;Profile->Format=Mode;Profile->Exposure=Setting;
            Profiles.Add(Profile);
            break;
        }
    };
    Add(TEXT("Motion  /  720p60  /  -6"),{1280,720},60,-6);
    Add(TEXT("Detail  /  1080p60  /  -6"),{1920,1080},60,-6);
    Add(TEXT("Bright  /  720p60  /  -7"),{1280,720},60,-7);
    Add(TEXT("Studio  /  1080p60  /  -7"),{1920,1080},60,-7);
    Add(TEXT("Balanced  /  720p30  /  Camera"),{1280,720},30,0);
    Add(TEXT("Smooth  /  540p24  /  Camera"),{960,540},24,0);
    Add(TEXT("Low load  /  540p30  /  Camera"),{960,540},30,0);
    Add(TEXT("Quality  /  1080p30  /  Camera"),{1920,1080},30,0);
}
void FOdysseyWebcamSource::SelectProfile(const TSharedPtr<FOdysseyWebcamProfile>& Profile)
{
    if(!Profile||Probing||Running()||!Profiles.Contains(Profile)||!Formats.Contains(Profile->Format))return;
    Format=Profile->Format;
    Exposure=Profile->Exposure;
}
FString FOdysseyWebcamSource::ProfileLabel() const
{
    for(const auto& Profile:Profiles)
        if(Profile->Format==Format&&Profile->Exposure==Exposure)return Profile->Label;
    return Format?TEXT("Custom"):TEXT("Select a camera");
}

FOdysseyWebcamSource::FOdysseyWebcamSource()
{
    PreviewBrush.DrawAs=ESlateBrushDrawType::Image;PreviewBrush.ImageSize=FVector2D(640,360);
    // Normal window close, then a fallback for RequestEngineExit without a window close.
    FEditorDelegates::OnShutdownPostPackagesSaved.AddRaw(this,&FOdysseyWebcamSource::ShutdownForExit);
    FEditorDelegates::OnEditorPreExit.AddRaw(this,&FOdysseyWebcamSource::ShutdownForExit);
}
FOdysseyWebcamSource::~FOdysseyWebcamSource()
{
    FEditorDelegates::OnShutdownPostPackagesSaved.RemoveAll(this);
    FEditorDelegates::OnEditorPreExit.RemoveAll(this);
    Stop();
}
void FOdysseyWebcamSource::ShutdownForExit()
{
    if(!VideoSource&&!Probe.IsValid()&&ExposureURL.IsEmpty())return;
    UE_LOG(LogTemp,Display,TEXT("Odyssey capture: closing webcam before editor shutdown"));
    auto Closing=StaticCastSharedPtr<FOdysseyWebcamLiveSource>(VideoSource);
    Stop(); // also closes an in-progress media probe
    if(Closing)
    {
        Closing->DrainForExit();
        // RemoveSource only marks the source for the next Live Link tick.
        if(auto* Client=LiveClient())Client->ForceTick();
        Closing.Reset();
    }
    // Epic's video subject posts WMF Close to the game thread on destruction.
    auto& Tasks=FTaskGraphInterface::Get();
    if(!Tasks.IsThreadProcessingTasks(ENamedThreads::GameThread))
        Tasks.ProcessThreadUntilIdle(ENamedThreads::GameThread);
    UE_LOG(LogTemp,Display,TEXT("Odyssey capture: webcam shutdown complete"));
}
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
    if(!Device){Formats.Empty();Format.Reset();Profiles.Reset();Exposure=0;}
    Status=Devices.IsEmpty()?TEXT("No camera devices found.")
        :TEXT("Select a camera device.");
}
void FOdysseyWebcamSource::CancelProbe()
{
    Probing=false;
    if(Probe.IsValid()){Probe->OnMediaEvent().RemoveAll(this);Probe->Close();Probe.Reset();}
}
void FOdysseyWebcamSource::SelectDevice(TSharedPtr<FOdysseyWebcamDevice> Value)
{
    if(Running())return;
    CancelProbe();Profiles.Reset();Formats.Empty();Format.Reset();Exposure=0;Device=Value;
    if(!Device||!Devices.Contains(Device)){Device.Reset();Status=TEXT("Select an available camera device.");return;}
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
    BuildProfiles();
    if(!Formats.IsEmpty())Format=Formats[0];
    Probing=false;Probe->Close(); // release the device before the MetaHuman solver takes ownership
    Status=Format?TEXT("Camera ready.")
        :TEXT("No usable video formats. Close other camera apps, check Windows permissions, and refresh. Try another USB port if needed.");
}
void FOdysseyWebcamSource::Tick()
{
    if(Probing&&FPlatformTime::Seconds()-ProbeStarted>8){CancelProbe();Status=TEXT("Webcam format discovery timed out. Check permissions or another app using the camera, then reselect it.");}
    if(ProcessingEnded){const FString Reason=ProcessingStatus;Stop();Status=Reason;return;}
    if(SourceGuid.IsValid()&&!Running()){Stop();Status=TEXT("Webcam source was removed from Live Link. Start webcam to reconnect.");}
}
bool FOdysseyWebcamSource::CanStart() const{return !Running()&&!Probing&&Device&&Format&&Devices.Contains(Device)&&Formats.Contains(Format)&&Format->Supported();}
bool FOdysseyWebcamSource::Start()
{
    if(!CanStart()){Status=TEXT("Select a webcam and supported video format before starting.");return false;}
    if(ObservedSettings.IsValid())ObservedSettings->UpdateDelegate.RemoveAll(this);
    ObservedSettings.Reset();
    CancelProbe();FModuleManager::Get().LoadModule(TEXT("LiveLink"));FModuleManager::Get().LoadModule(TEXT("MetaHumanLocalLiveLinkSource"));
    auto* Client=LiveClient();
    if(!Client){Status=TEXT("MetaHuman Live Link is unavailable.");return false;}
    if(!ApplyExposure())
    {
        Status=ExposureURL.IsEmpty()?TEXT("Exposure unavailable. Choose Camera and try again."):TEXT("Could not restore exposure. Reconnect the camera and check its settings.");
        return false;
    }
    StartTime=FPlatformTime::Seconds();LastTracked=0;Processed=Tracked=0;
    VideoSource=MakeShared<FOdysseyWebcamLiveSource>();
    SourceGuid=Client->AddSource(VideoSource);
    if(!SourceGuid.IsValid())
    {
        VideoSource.Reset();
        Status=RestoreExposure()?TEXT("Could not create the MetaHuman video source."):TEXT("Could not restore exposure. Check your camera settings.");
        return false;
    }
    Subject=FName(*(TEXT("Odyssey Webcam - ")+Device->Name+TEXT(" - ")+SourceGuid.ToString(EGuidFormats::Digits).Left(8)));
    TStrongObjectPtr<UMetaHumanVideoLiveLinkSubjectSettings> SubjectSettings(NewObject<UMetaHumanVideoLiveLinkSubjectSettings>());
    auto& Params=SubjectSettings->MediaSourceCreateParams;Params.VideoName=Device->Name;Params.VideoURL=Device->URL;
    Params.VideoTrack=Format->Track;Params.VideoTrackFormat=Format->Format;Params.VideoTrackFormatName=Format->Label();
    SubjectSettings->MonitorImage=EHyprsenseRealtimeNodeDebugImage::Input;
    SubjectSettings->bHeadOrientation=true;SubjectSettings->bHeadTranslation=true;SubjectSettings->bHeadStabilization=true;SubjectSettings->Setup();
    FLiveLinkSubjectPreset Preset;Preset.Key={SourceGuid,Subject};Preset.Role=SubjectSettings->Role;Preset.Settings=SubjectSettings.Get();Preset.bEnabled=true;
    if(!Client->CreateSubject(Preset)){Stop();Status=TEXT("Could not create the webcam tracking subject.");return false;}
    ObservedSettings=Settings();
    if(ObservedSettings.IsValid())ObservedSettings->UpdateDelegate.AddRaw(this,&FOdysseyWebcamSource::ProcessingUpdate);
    RateFrames=0;ProcessingFPS=0;LastDropped=0;ProcessingStatus=TEXT("Starting MetaHuman video processing...");
    Status=Device->Name+TEXT(" | ")+Format->Label();
    if(Exposure)Status+=FString::Printf(TEXT(" | Exposure %d"),Exposure);
    return true;
}
void FOdysseyWebcamSource::Stop()
{
    if(ObservedSettings.IsValid())ObservedSettings->UpdateDelegate.RemoveAll(this);
    ObservedSettings.Reset();ProcessingStatus.Empty();PreviewBrush.SetResourceObject(nullptr);PreviewTexture.Reset();
    CancelProbe();ProcessingEnded=false;LastTracked=0;
    if(VideoSource)
    {
        VideoSource->RequestSourceShutdown();
        UE_LOG(LogTemp,Display,TEXT("Odyssey capture webcam stopped: frames=%d tracked=%d"),Processed,Tracked);
    }
    if(SourceGuid.IsValid())if(auto* Client=LiveClient())Client->RemoveSource(SourceGuid);
    VideoSource.Reset();SourceGuid.Invalidate();Subject=NAME_None;Status=RestoreExposure()?TEXT("Camera stopped."):TEXT("Could not restore exposure. Reconnect the camera and check its settings.");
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
    if(ProcessingFPS>0)Result+=FString::Printf(TEXT(" | %.1f solver fps"),ProcessingFPS);
    if(LastDropped>0&&FPlatformTime::Seconds()-LastDropped<2)Result+=TEXT("\nSolver falling behind. Try Smooth or Low load.");
    if(Value->CaptureNeutralHeadTranslationCountdown>=0)Result+=TEXT("\nHold a neutral head pose for calibration.");
    return Result;
}
void FOdysseyWebcamSource::ProcessingUpdate(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data)
{
    // Reuse the solver image; do not open a second competing camera session.
    check(IsInGameThread());
    using namespace UE::MetaHuman::Pipeline;
    if(!Data)return;
    const auto Exit=Data->GetExitStatus();
    if(Exit!=EPipelineExitStatus::Unknown)
    {
        ProcessingEnded=true;ProcessingFPS=0;
        ProcessingStatus=(Exit==EPipelineExitStatus::Ok||Exit==EPipelineExitStatus::Aborted)?TEXT("Processing stopped.")
            :TEXT("Processing error: ")+Data->GetErrorNodeMessage();
        return;
    }
    const double Now=FPlatformTime::Seconds();
    if(++Processed==1)UE_LOG(LogTemp,Display,TEXT("Odyssey capture webcam first result %.3f s"),Now-StartTime);
    const FString ImagePin=TEXT("RealtimeMonoSolver.Debug UE Image Out");
    if(Data->HasData<FUEImageDataType>(ImagePin))
    {
        const auto& Image=Data->GetData<FUEImageDataType>(ImagePin);
        if(Image.Width>0&&Image.Height>0&&Image.Width<=4096&&Image.Height<=4096&&Image.Data.Num()==int64(Image.Width)*Image.Height*4)
        {
            // Only the small camera monitor needs an upload. Keep the solver at the selected resolution.
            const int32 Stride=FMath::Max(1,FMath::DivideAndRoundUp(Image.Width,640));
            const int32 Width=Image.Width/Stride,Height=Image.Height/Stride;
            if(Height<1)return;
            if(!PreviewTexture.IsValid()||PreviewTexture->GetSizeX()!=Width||PreviewTexture->GetSizeY()!=Height)
            {
                PreviewTexture.Reset(UTexture2D::CreateTransient(Width,Height,PF_B8G8R8A8));
                if(PreviewTexture.IsValid()){PreviewTexture->UpdateResource();PreviewBrush.SetResourceObject(PreviewTexture.Get());PreviewBrush.ImageSize=FVector2D(Image.Width,Image.Height);}
            }
            if(PreviewTexture.IsValid())
            {
                auto* Pixels=new uint8[Width*Height*4];
                if(Stride==1)FMemory::Memcpy(Pixels,Image.Data.GetData(),Image.Data.Num());
                else for(int32 Y=0;Y<Height;++Y)
                {
                    const uint8* Row=Image.Data.GetData()+Y*Stride*Image.Width*4;
                    for(int32 X=0;X<Width;++X)FMemory::Memcpy(Pixels+4*(Y*Width+X),Row+4*X*Stride,4);
                }
                auto* Region=new FUpdateTextureRegion2D(0,0,0,0,Width,Height);
                PreviewTexture->UpdateTextureRegions(0,1,Region,Width*4,4,Pixels,[](uint8* P,const FUpdateTextureRegion2D* R){delete[] P;delete R;});
            }
        }
    }
    if(RateFrames==0)RateStarted=Now;
    ++RateFrames;
    if(Now-RateStarted>=2){ProcessingFPS=(RateFrames-1)/(Now-RateStarted);RateFrames=0;}
    LastTracked=0;
    const FString StatePin=TEXT("RealtimeMonoSolver.State Out");
    if(Data->HasData<int32>(StatePin))
    {
        switch(static_cast<EHyprsenseRealtimeNodeState>(Data->GetData<int32>(StatePin)))
        {
            case EHyprsenseRealtimeNodeState::OK:
                LastTracked=Now;
                if(++Tracked==1)UE_LOG(LogTemp,Display,TEXT("Odyssey capture webcam first face %.3f s"),Now-StartTime);
                ProcessingStatus=TEXT("Tracking face.");break;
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
    TSharedPtr<SComboBox<TSharedPtr<FOdysseyWebcamDevice>>> Picker;
    Body->AddSlot().AutoHeight().Padding(3)[SAssignNew(Picker,SComboBox<TSharedPtr<FOdysseyWebcamDevice>>).OptionsSource(&Source->Devices).IsEnabled_Lambda(Editable)
        .OnGenerateWidget_Lambda([](auto Item){return SNew(STextBlock).Text(FText::FromString(Item->Name));})
        .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){if(Item)Source->SelectDevice(Item);})
        [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Source->Device?Source->Device->Name:TEXT("Select camera device"));})]];
    Body->AddSlot().AutoHeight().HAlign(HAlign_Left).Padding(3)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Refresh Camera Devices"))).IsEnabled_Lambda([this,Editable]{return Editable()&&!Source->Probing;})
        .OnClicked_Lambda([this,Weak=TWeakPtr<SComboBox<TSharedPtr<FOdysseyWebcamDevice>>>(Picker)]{Source->RefreshDevices();if(auto P=Weak.Pin())P->RefreshOptions();return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Refresh"))]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).Text(FText::FromString(TEXT("Camera profile")))];
    Body->AddSlot().AutoHeight().Padding(3)[SAssignNew(ProfilePicker,SComboBox<TSharedPtr<FOdysseyWebcamProfile>>)
        .OptionsSource(&Source->Profiles).IsEnabled_Lambda([this,Editable]{return Editable()&&!Source->Probing&&!Source->Profiles.IsEmpty();})
        .ToolTipText(FText::FromString(TEXT("Choose capture speed and exposure. Stop the webcam to change profiles.")))
        .OnComboBoxOpening_Lambda([this]{ProfilePicker->ClearSelection();ProfilePicker->RefreshOptions();})
        .OnGenerateWidget_Lambda([](auto Item){return SNew(STextBlock).Text(FText::FromString(Item->Label));})
        .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){Source->SelectProfile(Item);})
        [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Source->ProfileLabel());})]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).Text(FText::FromString(TEXT("Video format")))];
    Body->AddSlot().AutoHeight().Padding(3)[SAssignNew(FormatPicker,SComboBox<TSharedPtr<FOdysseyWebcamFormat>>).OptionsSource(&Source->Formats).IsEnabled_Lambda([this,Editable]{return Editable()&&!Source->Probing&&!Source->Formats.IsEmpty();})
        .OnComboBoxOpening_Lambda([this]{FormatPicker->ClearSelection();FormatPicker->RefreshOptions();})
        .OnGenerateWidget_Lambda([](auto Item){return SNew(STextBlock).Text(FText::FromString(Item->Label()));})
        .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){if(Item)Source->Format=Item;})
        [SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Source->Format?Source->Format->Label():TEXT("Select a camera device"));})]];
#if PLATFORM_WINDOWS
    auto Profiles=SNew(SHorizontalBox).IsEnabled_Lambda(Editable);
    Profiles->AddSlot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(TEXT("Exposure")))];
    for(int32 Setting:{0,-6,-7})
    {
        const FString Label=Setting?FString::FromInt(Setting):TEXT("Camera");
        const TCHAR* Tip=Setting==0?TEXT("Keep your current camera settings."):
            Setting==-6?TEXT("Shorter exposure for fast motion. Restored when capture stops."):
            TEXT("Shortest exposure for bright lighting. Restored when capture stops.");
        Profiles->AddSlot().AutoWidth().Padding(1,0)[SNew(SCheckBox).Style(FAppStyle::Get(),"ToggleButtonCheckbox")
            .ToolTipText(FText::FromString(Tip))
            .IsChecked_Lambda([this,Setting]{return Source->Exposure==Setting?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged_Lambda([this,Setting](ECheckBoxState){Source->Exposure=Setting;})
            [SNew(STextBlock).Text(FText::FromString(Label))]];
    }
    Body->AddSlot().AutoHeight().Padding(3)[Profiles];
#endif
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().AutoWidth().Padding(0,0,3,0)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Start Webcam"))).IsEnabled_Lambda([this,Editable]{return Editable()&&Source->CanStart();})
            .OnClicked_Lambda([this,Callback=Args._OnStarted]{if(Source->Start()&&Callback)Callback(Source->Subject);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("CameraStart"))]]
        +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ToolTipText(FText::FromString(TEXT("Stop Webcam"))).IsEnabled_Lambda([this]{return Source->Running()||Source->Probing;})
            .OnClicked_Lambda([this,Callback=Args._OnStopped]{const FName Name=Source->Subject;Source->Stop();if(Callback)Callback(Name);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("CameraStop"))]]];
    Body->AddSlot().AutoHeight().HAlign(HAlign_Left).Padding(3)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Frame Reference Pose"))).IsEnabled_Lambda([this]{return Source->Running();})
        .OnClicked_Lambda([this]{Source->CalibrateHead();return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("CameraReference"))]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SBox).HeightOverride(200)[SNew(SBorder).Padding(0).BorderImage(FCoreStyle::Get().GetBrush("WhiteBrush")).BorderBackgroundColor(FLinearColor(.015f,.015f,.015f,1))[SNew(SScaleBox).Stretch(EStretch::ScaleToFit)[SNew(SImage).Visibility_Lambda([this]{return Source->PreviewBrush.GetResourceObject()?EVisibility::Visible:EVisibility::Hidden;}).Image(&Source->PreviewBrush)
        .DesiredSizeOverride_Lambda([this]()->TOptional<FVector2D>{return FVector2D(Source->PreviewBrush.ImageSize);})]]]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Source->LiveStatus());})];
    ChildSlot[SNew(SExpandableArea).InitiallyCollapsed(false).HeaderContent()[SNew(STextBlock).Text(FText::FromString(TEXT("Webcam Device")))].BodyContent()[Body]];
}
