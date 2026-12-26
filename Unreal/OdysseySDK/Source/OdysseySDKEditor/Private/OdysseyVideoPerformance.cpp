// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyVideoPerformance.h"
#include "MetaHumanLocalLiveLinkSource.h"
#include "MetaHumanVideoBaseLiveLinkSubject.h"
#include "MetaHumanVideoBaseLiveLinkSubjectSettings.h"
#include "Features/IModularFeatures.h"
#include "Engine/Texture2D.h"
#include "TextureResource.h"
#include "Misc/ScopeLock.h"
#include "DesktopPlatformModule.h"
#include "IDesktopPlatform.h"
#include "Widgets/Input/SButton.h"
#include "Widgets/Input/SCheckBox.h"
#include "Widgets/Input/SComboBox.h"
#include "Widgets/Input/SEditableTextBox.h"
#include "Widgets/Input/SSpinBox.h"
#include "Widgets/Images/SImage.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Layout/SScaleBox.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/SBoxPanel.h"

struct FOdysseyVideoPerformanceState
{
    TAtomic<bool> Cancelled{false};
    TAtomic<bool> Pending{false};
    TAtomic<double> Position{0},FinishedAt{0};
    FCriticalSection Mutex;
    FString Result;
    void Finish(const FString& Message,bool Override=false)
    {
        FScopeLock Lock(&Mutex);
        if(Override||FinishedAt.Load()==0){Result=Message;FinishedAt.Store(FPlatformTime::Seconds());}
    }
    FString Message(){FScopeLock Lock(&Mutex);return Result;}
};
namespace OdysseyVideoPerformancePrivate
{
    ILiveLinkClient* Client()
    {
        return IModularFeatures::Get().IsModularFeatureAvailable(ILiveLinkClient::ModularFeatureName)
            ?&IModularFeatures::Get().GetModularFeature<ILiveLinkClient>(ILiveLinkClient::ModularFeatureName):nullptr;
    }
    class FSubject : public FMetaHumanVideoBaseLiveLinkSubject
    {
    public:
        FSubject(ILiveLinkClient* Client,FGuid Guid,FName Name,UMetaHumanVideoBaseLiveLinkSubjectSettings* Settings,
            const FOdysseyVideoInputConfig& InConfig,TSharedPtr<FOdysseyVideoPerformanceState> InState)
            :FMetaHumanVideoBaseLiveLinkSubject(Client,Guid,Name,Settings),Config(InConfig),State(InState){}
        ~FSubject() override{Stop();}
        void Stop() override{State->Cancelled.Store(true);FMetaHumanMediaSamplerLiveLinkSubject::Stop();}
    protected:
        void MediaSamplerMain() override
        {
            FString Error;
            const bool Success=FOdysseyVideoInput::Run(Config,[this]{return State->Cancelled.Load();},[this](FOdysseyVideoInputFrame&& Frame)
            {
                State->Position.Store(Frame.SourceSeconds);
                // Keep at most one image in the solver. A slow GPU must never grow a video queue.
                if(State->Pending.Exchange(true))return;
                FVideoSample Sample;Sample.Width=Frame.Size.X;Sample.Height=Frame.Size.Y;Sample.Data=MoveTemp(Frame.BGRA);
                Sample.Time=FQualifiedFrameTime(FFrameTime::FromDecimal(Frame.SourceSeconds*30),FFrameRate(30,1));
                Sample.TimeSource=ETimeSource::Media;AddVideoSample(MoveTemp(Sample));
            },Error);
            State->Finish(Success?TEXT("Video scene finished."):Error);
        }
        void ExtractPipelineData(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data) override
        {
            FMetaHumanVideoBaseLiveLinkSubject::ExtractPipelineData(Data);State->Pending.Store(false);
        }
    private:
        FOdysseyVideoInputConfig Config;
        TSharedPtr<FOdysseyVideoPerformanceState> State;
    };
    class FSource : public FMetaHumanLocalLiveLinkSource
    {
    public:
        FSource(const FOdysseyVideoInputConfig& InConfig,TSharedPtr<FOdysseyVideoPerformanceState> InState):Config(InConfig),State(InState){}
        FText GetSourceType() const override{return FText::FromString(TEXT("Odyssey video performance"));}
        void InitializeSettings(ULiveLinkSourceSettings* SourceSettings) override
        {
            FMetaHumanLocalLiveLinkSource::InitializeSettings(SourceSettings);
            SourceSettings->Mode=ELiveLinkSourceMode::Latest;
        }
    protected:
        TSharedPtr<FMetaHumanLocalLiveLinkSubject> CreateSubject(const FName& Name,UMetaHumanLocalLiveLinkSubjectSettings* SubjectSettings) override
        {
            return MakeShared<FSubject>(LiveLinkClient,SourceGuid,Name,CastChecked<UMetaHumanVideoBaseLiveLinkSubjectSettings>(SubjectSettings),Config,State);
        }
    private:
        FOdysseyVideoInputConfig Config;
        TSharedPtr<FOdysseyVideoPerformanceState> State;
    };
}

FOdysseyVideoPerformance::FOdysseyVideoPerformance(){PreviewBrush.DrawAs=ESlateBrushDrawType::Image;PreviewBrush.ImageSize=FVector2D(640,360);}
FOdysseyVideoPerformance::~FOdysseyVideoPerformance(){Stop();}
bool FOdysseyVideoPerformance::Start()
{
    if(Running())return false;
    if(!Config.Validate(Status))return false;
    Stop();FModuleManager::Get().LoadModule(TEXT("LiveLink"));
    auto* Client=OdysseyVideoPerformancePrivate::Client();
    if(!Client){Status=TEXT("Live Link is unavailable.");return false;}
    State=MakeShared<FOdysseyVideoPerformanceState>();
    Source=MakeShared<OdysseyVideoPerformancePrivate::FSource>(Config,State);
    SourceGuid=Client->AddSource(Source);
    if(!SourceGuid.IsValid()){Stop();Status=TEXT("Could not create the video source.");return false;}
    Subject=FName(*(TEXT("Odyssey Video - ")+SourceGuid.ToString(EGuidFormats::Digits).Left(8)));
    TStrongObjectPtr<UMetaHumanVideoBaseLiveLinkSubjectSettings> NewSettings(NewObject<UMetaHumanVideoBaseLiveLinkSubjectSettings>());
    NewSettings->bHeadOrientation=true;NewSettings->bHeadTranslation=true;NewSettings->bHeadStabilization=true;
    NewSettings->MonitorImage=Overlay?EHyprsenseRealtimeNodeDebugImage::Trackers:EHyprsenseRealtimeNodeDebugImage::Input;
    NewSettings->Setup();
    FLiveLinkSubjectPreset Preset;Preset.Key={SourceGuid,Subject};Preset.Role=NewSettings->Role;Preset.Settings=NewSettings.Get();Preset.bEnabled=true;
    if(!Client->CreateSubject(Preset)){Stop();Status=TEXT("Could not create the video tracking subject.");return false;}
    Settings=Cast<UMetaHumanVideoBaseLiveLinkSubjectSettings>(Client->GetSubjectSettings(Preset.Key));
    if(Settings.IsValid())Settings->UpdateDelegate.AddRaw(this,&FOdysseyVideoPerformance::Update);
    Status=Config.Kind==EOdysseyVideoInput::Display?TEXT("Display tracking: ")+Config.DisplayDevice:TEXT("Local video: ")+Config.File;
    TrackingStatus=TEXT("Starting face solver...");return true;
}
void FOdysseyVideoPerformance::Stop()
{
    if(Settings.IsValid())Settings->UpdateDelegate.RemoveAll(this);Settings.Reset();
    if(State)State->Cancelled.Store(true);
    // Stop the sampler before releasing its source; RemoveSource may be deferred by Live Link.
    if(Source)Source->RequestSourceShutdown();
    if(SourceGuid.IsValid())if(auto* Client=OdysseyVideoPerformancePrivate::Client())Client->RemoveSource(SourceGuid);
    Source.Reset();SourceGuid.Invalidate();Subject=NAME_None;
    FaceTracked=false;LastTracked=0;PreviewBrush.SetResourceObject(nullptr);Texture.Reset();
    Status=TEXT("Video tracking stopped.");TrackingStatus.Empty();
}
bool FOdysseyVideoPerformance::Running() const
{
    auto* Client=OdysseyVideoPerformancePrivate::Client();
    return SourceGuid.IsValid()&&Client&&Client->GetSourceSettings(SourceGuid)!=nullptr;
}
bool FOdysseyVideoPerformance::Tracking() const{return Running()&&FaceTracked&&FPlatformTime::Seconds()-LastTracked<=.5;}
double FOdysseyVideoPerformance::Position() const{return State?State->Position.Load():0;}
FString FOdysseyVideoPerformance::LiveStatus() const
{
    return Status+(Running()?FString::Printf(TEXT("\n%s | %.2f s"),*TrackingStatus,Position()):TEXT(""));
}
void FOdysseyVideoPerformance::Tick()
{
    if(!SourceGuid.IsValid())return;
    if(!Running()){Stop();Status=TEXT("Video source was removed. Start tracking to reconnect.");return;}
    // Allow the final queued frame to reach the solver before releasing the source.
    if(State&&State->FinishedAt.Load()>0&&FPlatformTime::Seconds()-State->FinishedAt.Load()>.5
        &&(!State->Pending.Load()||FPlatformTime::Seconds()-State->FinishedAt.Load()>5))
    {
        const FString Message=State->Message();Stop();Status=Message;
    }
}
bool FOdysseyVideoPerformance::CalibrateHead()
{
    if(Settings.IsValid()&&Tracking()){Settings->CaptureNeutralHeadTranslation();return true;}return false;
}
void FOdysseyVideoPerformance::SetOverlay(bool Enabled)
{
    Overlay=Enabled;
    if(Settings.IsValid()&&Settings->Subject)
    {
        Settings->MonitorImage=Enabled?EHyprsenseRealtimeNodeDebugImage::Trackers:EHyprsenseRealtimeNodeDebugImage::Input;
        static_cast<FMetaHumanVideoBaseLiveLinkSubject*>(Settings->Subject)->SetMonitorImage(Settings->MonitorImage);
    }
}
void FOdysseyVideoPerformance::Update(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data)
{
    check(IsInGameThread());using namespace UE::MetaHuman::Pipeline;
    if(!Data)return;
    if(Data->GetExitStatus()!=EPipelineExitStatus::Unknown)
    {
        FaceTracked=false;TrackingStatus=TEXT("Solver stopped: ")+Data->GetErrorNodeMessage();
        if(State){State->Cancelled.Store(true);State->Finish(TrackingStatus,true);}return;
    }
    FaceTracked=Data->HasData<int32>(TEXT("RealtimeMonoSolver.State Out"))
        &&Data->GetData<int32>(TEXT("RealtimeMonoSolver.State Out"))==int32(EHyprsenseRealtimeNodeState::OK);
    if(FaceTracked)LastTracked=FPlatformTime::Seconds();
    TrackingStatus=FaceTracked?TEXT("Tracking face"):TEXT("No usable face. Reframe or crop closer to one performer.");
    if(Data->HasData<float>(TEXT("RealtimeMonoSolver.Confidence Out")))
        TrackingStatus+=FString::Printf(TEXT(" | confidence %.2f"),Data->GetData<float>(TEXT("RealtimeMonoSolver.Confidence Out")));
    const FString ImagePin=TEXT("RealtimeMonoSolver.Debug UE Image Out");
    if(!Data->HasData<FUEImageDataType>(ImagePin))return;
    const auto& Image=Data->GetData<FUEImageDataType>(ImagePin);
    if(Image.Width<=0||Image.Height<=0||Image.Width>2048||Image.Height>2048||Image.Data.Num()!=int64(Image.Width)*Image.Height*4)return;
    if(!Texture.IsValid()||Texture->GetSizeX()!=Image.Width||Texture->GetSizeY()!=Image.Height)
    {
        Texture.Reset(UTexture2D::CreateTransient(Image.Width,Image.Height,PF_B8G8R8A8));
        if(!Texture.IsValid())return;
        PreviewBrush.SetResourceObject(Texture.Get());PreviewBrush.ImageSize=FVector2D(Image.Width,Image.Height);
        Texture->UpdateResource();
    }
    // The render thread owns this copy until upload completes; no pipeline buffer escapes its lifetime.
    auto* Pixels=new uint8[Image.Data.Num()];FMemory::Memcpy(Pixels,Image.Data.GetData(),Image.Data.Num());
    auto* Region=new FUpdateTextureRegion2D(0,0,0,0,Image.Width,Image.Height);
    Texture->UpdateTextureRegions(0,1,Region,Image.Width*4,4,Pixels,[](uint8* Data,const FUpdateTextureRegion2D* Regions){delete[] Data;delete Regions;});
}

void SOdysseyVideoPerformanceControls::Construct(const FArguments& Args)
{
    Source=Args._Source;Displays=FOdysseyVideoInput::Displays();
    auto Editable=[this,Allowed=Args._CanConfigure]{return Allowed.Get(true)&&!Source->Running();};
    auto Body=SNew(SVerticalBox);
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Capture an emotion take from a display or local video. Crop to one face, start tracking, then Record expression loop below. Webcam and OBS Virtual Camera use Desktop webcam.")))];
    auto Mode=[this,Body,Editable](EOdysseyVideoInput Kind,const TCHAR* Label)
    {
        Body->AddSlot().AutoHeight().Padding(3)[SNew(SCheckBox).IsEnabled_Lambda(Editable).IsChecked_Lambda([this,Kind]{return Source->Config.Kind==Kind?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged_Lambda([this,Kind](ECheckBoxState State){if(State==ECheckBoxState::Checked)Source->Config.Kind=Kind;})[SNew(STextBlock).Text(FText::FromString(Label))]];
    };
    Mode(EOdysseyVideoInput::Display,TEXT("Selected display"));
    TSharedPtr<SComboBox<TSharedPtr<FOdysseyVideoDisplay>>> Picker;
    Body->AddSlot().AutoHeight().Padding(3)[SAssignNew(Picker,SComboBox<TSharedPtr<FOdysseyVideoDisplay>>).OptionsSource(&Displays).IsEnabled_Lambda(Editable)
        .OnGenerateWidget_Lambda([](auto Item){return SNew(STextBlock).Text(FText::FromString(Item->Label));})
        .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){if(Item){Source->Config.DisplayDevice=Item->Device;Source->Config.Kind=EOdysseyVideoInput::Display;}})
        [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Source->Config.DisplayDevice.IsEmpty()?TEXT("Select display device"):Source->Config.DisplayDevice);})]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Refresh displays"))).IsEnabled_Lambda(Editable)
        .OnClicked_Lambda([this,Weak=TWeakPtr<SComboBox<TSharedPtr<FOdysseyVideoDisplay>>>(Picker)]{Displays=FOdysseyVideoInput::Displays();if(auto P=Weak.Pin())P->RefreshOptions();return FReply::Handled();})];
    Mode(EOdysseyVideoInput::File,TEXT("Local video scene"));
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SEditableTextBox).IsEnabled_Lambda(Editable).HintText(FText::FromString(TEXT("Full path to local video"))).Text_Lambda([this]{return FText::FromString(Source->Config.File);})
        .OnTextCommitted_Lambda([this](const FText& Text,ETextCommit::Type){Source->Config.File=Text.ToString();})];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Choose video..."))).IsEnabled_Lambda(Editable).OnClicked_Lambda([this]
    {
        TArray<FString> Files;if(auto* Desktop=FDesktopPlatformModule::Get())if(Desktop->OpenFileDialog(nullptr,TEXT("Choose performance video"),TEXT(""),TEXT(""),TEXT("Video|*.mp4;*.mov;*.wmv;*.avi;*.m4v|All files|*.*"),0,Files)&&!Files.IsEmpty())
        {Source->Config.File=Files[0];Source->Config.Kind=EOdysseyVideoInput::File;}return FReply::Handled();
    })];
    for(bool Out:{false,true})Body->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(Out?TEXT("Scene out (seconds; 0 = end)"):TEXT("Scene in (seconds)")))]
        +SHorizontalBox::Slot().AutoWidth()[SNew(SBox).WidthOverride(100)[SNew(SSpinBox<double>).IsEnabled_Lambda(Editable).MinValue(0).MaxValue(86400).Delta(.1)
            .Value_Lambda([this,Out]{return Out?Source->Config.OutSeconds:Source->Config.InSeconds;}).OnValueChanged_Lambda([this,Out](double Value){if(Out)Source->Config.OutSeconds=Value;else Source->Config.InSeconds=Value;})]]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text(FText::FromString(TEXT("Crop bounds (0–1). Keep the preview on another display to avoid capturing it.")))];
    const TCHAR* Labels[]={TEXT("Left"),TEXT("Top"),TEXT("Right"),TEXT("Bottom")};
    for(int32 I=0;I<4;++I)Body->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(Labels[I]))]
        +SHorizontalBox::Slot().AutoWidth()[SNew(SBox).WidthOverride(100)[SNew(SSpinBox<double>).IsEnabled_Lambda(Editable).MinValue(0).MaxValue(1).Delta(.01)
            .Value_Lambda([this,I]{return I<2?Source->Config.Crop.Min[I]:Source->Config.Crop.Max[I-2];})
            .OnValueChanged_Lambda([this,I](double V){if(I<2)Source->Config.Crop.Min[I]=V;else Source->Config.Crop.Max[I-2]=V;})]]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().FillWidth(1)[SNew(SButton).Text(FText::FromString(TEXT("Start tracking"))).IsEnabled_Lambda(Editable)
            .OnClicked_Lambda([this,Callback=Args._OnStarted]{if(Source->Start()&&Callback)Callback(Source->Subject);return FReply::Handled();})]
        +SHorizontalBox::Slot().FillWidth(1)[SNew(SButton).Text(FText::FromString(TEXT("Stop tracking"))).IsEnabled_Lambda([this]{return Source->Running();})
            .OnClicked_Lambda([this,Callback=Args._OnStopped]{const FName Name=Source->Subject;Source->Stop();if(Callback)Callback(Name);return FReply::Handled();})]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SCheckBox).IsChecked_Lambda([this]{return Source->Overlay?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
        .OnCheckStateChanged_Lambda([this](ECheckBoxState State){Source->SetOverlay(State==ECheckBoxState::Checked);})[SNew(STextBlock).Text(FText::FromString(TEXT("Show facial curve tracker overlay")))]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SBox).HeightOverride(220)[SNew(SScaleBox).Stretch(EStretch::ScaleToFit)[SNew(SImage).Image(&Source->PreviewBrush)
        .DesiredSizeOverride_Lambda([this]()->TOptional<FVector2D>{return FVector2D(Source->PreviewBrush.ImageSize);})]]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SButton).Text(FText::FromString(TEXT("Capture neutral head position"))).IsEnabled_Lambda([this]{return Source->Tracking();})
        .OnClicked_Lambda([this]{Source->CalibrateHead();return FReply::Handled();})];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Source->LiveStatus());})];
    ChildSlot[SNew(SExpandableArea).InitiallyCollapsed(false).HeaderContent()[SNew(STextBlock).Text(FText::FromString(TEXT("Video performance / emotion takes")))].BodyContent()[Body]];
}
