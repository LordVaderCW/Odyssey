// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyVideoPerformance.h"
#include "OdysseyDNAIcons.h"
#include "Async/Async.h"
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
#include "Widgets/Input/SSlider.h"
#include "Widgets/Images/SImage.h"
#include "Widgets/Layout/SBox.h"
#include "Widgets/Layout/SScaleBox.h"
#include "Widgets/Layout/SBorder.h"
#include "Styling/CoreStyle.h"
#include "Widgets/Layout/SExpandableArea.h"
#include "Widgets/Text/STextBlock.h"
#include "Widgets/SBoxPanel.h"

struct FOdysseyVideoPreviewState
{
    TAtomic<bool> Cancelled{false},Ready{false};
    FOdysseyVideoInfo Info;
    FOdysseyVideoInputFrame Frame;
    FString Error;
};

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
                Sample.Time=FQualifiedFrameTime(FFrameTime::FromDecimal(Frame.SourceSeconds*Frame.Rate.AsDecimal()),Frame.Rate);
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
    if(!InputEnabled){Status=TEXT("Capture source is disabled.");return false;}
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
    if(PreviewState)PreviewState->Cancelled.Store(true);PreviewState.Reset();
    if(Settings.IsValid())Settings->UpdateDelegate.RemoveAll(this);Settings.Reset();
    if(State){PreviewSeconds=State->Position.Load();State->Cancelled.Store(true);}
    // Stop the sampler before releasing its source; RemoveSource may be deferred by Live Link.
    if(Source)Source->RequestSourceShutdown();
    if(SourceGuid.IsValid())if(auto* Client=OdysseyVideoPerformancePrivate::Client())Client->RemoveSource(SourceGuid);
    Source.Reset();SourceGuid.Invalidate();Subject=NAME_None;
    State.Reset();
    FaceTracked=false;LastTracked=0;PreviewBrush.SetResourceObject(nullptr);Texture.Reset();
    Status=TEXT("Video tracking stopped.");TrackingStatus.Empty();
}
bool FOdysseyVideoPerformance::Running() const
{
    auto* Client=OdysseyVideoPerformancePrivate::Client();
    return SourceGuid.IsValid()&&Client&&Client->GetSourceSettings(SourceGuid)!=nullptr;
}
bool FOdysseyVideoPerformance::Tracking() const{return Running()&&FaceTracked&&FPlatformTime::Seconds()-LastTracked<=.5;}
double FOdysseyVideoPerformance::Position() const{return State?State->Position.Load():PreviewSeconds;}
void FOdysseyVideoPerformance::OpenFile(const FString& File)
{
    if(Running())return;
    Config.File=File;Config.InSeconds=Config.OutSeconds=0;Info=FOdysseyVideoInfo();
    PreviewBrush.SetResourceObject(nullptr);Texture.Reset();SeekPreview(0);
}
bool FOdysseyVideoPerformance::PreviewLoading() const{return PreviewState.IsValid();}
void FOdysseyVideoPerformance::SeekPreview(double Seconds)
{
    if(Running()||Config.Kind!=EOdysseyVideoInput::File||!FMath::IsFinite(Seconds))return;
    if(PreviewState)PreviewState->Cancelled.Store(true);
    PreviewSeconds=FMath::Max(0.,Seconds);PreviewState=MakeShared<FOdysseyVideoPreviewState>();
    Status=TEXT("Loading video preview...");
    auto Job=PreviewState;auto Input=Config;Input.InSeconds=PreviewSeconds;Input.OutSeconds=0;
    Async(EAsyncExecution::ThreadPool,[Job,Input]() mutable
    {
        const auto Cancelled=[Job]{return Job->Cancelled.Load();};
        if(FOdysseyVideoInput::Probe(Input.File,Job->Info,Job->Error,Cancelled)&&!Cancelled())
        {
            Input.InSeconds=FMath::Clamp(Input.InSeconds,0.,FMath::Max(0.,Job->Info.Duration-1./Job->Info.Rate.AsDecimal()));
            bool Captured=false;
            FOdysseyVideoInput::Run(Input,[&]{return Cancelled()||Captured;},[&](FOdysseyVideoInputFrame&& Frame){Job->Frame=MoveTemp(Frame);Captured=true;},Job->Error);
        }
        Job->Ready.Store(true);
    });
}
FString FOdysseyVideoPerformance::LiveStatus() const
{
    return Status+(Running()?FString::Printf(TEXT("\n%s | %.2f s"),*TrackingStatus,Position()):TEXT(""));
}
void FOdysseyVideoPerformance::Tick()
{
    if(PreviewState&&PreviewState->Ready.Load())
    {
        auto Job=PreviewState;PreviewState.Reset();
        if(!Job->Cancelled.Load())
        {
            if(Job->Frame.BGRA.IsEmpty())Status=Job->Error.IsEmpty()?TEXT("No preview frame available."):Job->Error;
            else{Info=Job->Info;PreviewSeconds=Job->Frame.SourceSeconds;UpdatePreview(Job->Frame.Size,Job->Frame.BGRA);Status=TEXT("Video ready.");}
        }
    }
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
    UpdatePreview(FIntPoint(Image.Width,Image.Height),Image.Data);
}
void FOdysseyVideoPerformance::UpdatePreview(FIntPoint Size,const TArray<uint8>& Data)
{
    if(Size.X<=0||Size.Y<=0||Size.X>2048||Size.Y>2048||Data.Num()!=int64(Size.X)*Size.Y*4)return;
    if(!Texture.IsValid()||Texture->GetSizeX()!=Size.X||Texture->GetSizeY()!=Size.Y)
    {
        Texture.Reset(UTexture2D::CreateTransient(Size.X,Size.Y,PF_B8G8R8A8));
        if(!Texture.IsValid())return;
        PreviewBrush.SetResourceObject(Texture.Get());PreviewBrush.ImageSize=FVector2D(Size.X,Size.Y);
        Texture->UpdateResource();
    }
    // The render thread owns this copy until upload completes; no pipeline buffer escapes its lifetime.
    auto* Pixels=new uint8[Data.Num()];FMemory::Memcpy(Pixels,Data.GetData(),Data.Num());
    auto* Region=new FUpdateTextureRegion2D(0,0,0,0,Size.X,Size.Y);
    Texture->UpdateTextureRegions(0,1,Region,Size.X*4,4,Pixels,[](uint8* Bytes,const FUpdateTextureRegion2D* Regions){delete[] Bytes;delete Regions;});
}

void SOdysseyVideoPerformanceControls::Construct(const FArguments& Args)
{
    Source=Args._Source;Source->Config.Kind=Args._InputKind;
    const bool IsFile=Args._InputKind==EOdysseyVideoInput::File;
    auto Editable=[this,Allowed=Args._CanConfigure]{return Allowed.Get(true)&&!Source->Running();};
    auto Body=SNew(SVerticalBox);
    if(!IsFile)
    {
        Displays=FOdysseyVideoInput::Displays();
        Body->AddSlot().AutoHeight().Padding(3)[SNew(SCheckBox).IsEnabled(Args._CanConfigure)
            .IsChecked_Lambda([this]{return Source->InputEnabled?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged_Lambda([this,Callback=Args._OnStopped](ECheckBoxState State)
            {
                Source->InputEnabled=State==ECheckBoxState::Checked;
                if(!Source->InputEnabled){const FName Name=Source->Subject;Source->Stop();if(Callback&&!Name.IsNone())Callback(Name);}
            })[SNew(STextBlock).Text(FText::FromString(TEXT("Selected Display")))]];
        TSharedPtr<SComboBox<TSharedPtr<FOdysseyVideoDisplay>>> Picker;
        auto Row=SNew(SHorizontalBox);
        Row->AddSlot().FillWidth(1)[SAssignNew(Picker,SComboBox<TSharedPtr<FOdysseyVideoDisplay>>).OptionsSource(&Displays)
            .IsEnabled_Lambda([this,Editable]{return Editable()&&Source->InputEnabled;})
            .OnGenerateWidget_Lambda([](auto Item){return SNew(STextBlock).Text(FText::FromString(Item->Label));})
            .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){if(Item)Source->Config.DisplayDevice=Item->Device;})
            [SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]
            {
                for(const auto& Item:Displays)if(Item->Device==Source->Config.DisplayDevice)return FText::FromString(Item->Label);
                return FText::FromString(Source->Config.DisplayDevice.IsEmpty()?TEXT("Select display device"):Source->Config.DisplayDevice+TEXT(" (disconnected)"));
            })]];
        Row->AddSlot().AutoWidth().Padding(3,0)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Refresh Displays"))).IsEnabled_Lambda(Editable)
            .OnClicked_Lambda([this,Weak=TWeakPtr<SComboBox<TSharedPtr<FOdysseyVideoDisplay>>>(Picker)]
            {Displays=FOdysseyVideoInput::Displays();if(auto P=Weak.Pin())P->RefreshOptions();return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("Refresh"))]];
        Body->AddSlot().AutoHeight().Padding(3)[Row];
    }
    else
    {
        Body->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
            +SHorizontalBox::Slot().FillWidth(1)[SNew(SEditableTextBox).IsEnabled_Lambda(Editable)
                .HintText(FText::FromString(TEXT("Local video file"))).Text_Lambda([this]{return FText::FromString(Source->Config.File);})
                .OnTextCommitted_Lambda([this](const FText& Text,ETextCommit::Type){if(Text.ToString()!=Source->Config.File)Source->OpenFile(Text.ToString());})]
            +SHorizontalBox::Slot().AutoWidth().Padding(3,0)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Open Video"))).IsEnabled_Lambda(Editable).OnClicked_Lambda([this]
            {
                TArray<FString> Files;if(auto* Desktop=FDesktopPlatformModule::Get())
                    if(Desktop->OpenFileDialog(nullptr,TEXT("Open motion capture video"),TEXT(""),TEXT(""),TEXT("Video|*.mp4;*.avi;*.mkv;*.flv;*.mov;*.wmv;*.m4v|All files|*.*"),0,Files)&&!Files.IsEmpty())Source->OpenFile(Files[0]);
                return FReply::Handled();
            })[OdysseyDNAIcons::Content(TEXT("OpenVideo"))]]];
    }
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SBox).HeightOverride(200)[SNew(SBorder).Padding(0).BorderImage(FCoreStyle::Get().GetBrush("WhiteBrush")).BorderBackgroundColor(FLinearColor(.015f,.015f,.015f,1))[SNew(SScaleBox).Stretch(EStretch::ScaleToFit)
        [SNew(SImage).Visibility_Lambda([this]{return Source->PreviewBrush.GetResourceObject()?EVisibility::Visible:EVisibility::Hidden;}).Image(&Source->PreviewBrush).DesiredSizeOverride_Lambda([this]()->TOptional<FVector2D>{return FVector2D(Source->PreviewBrush.ImageSize);})]]]];
    if(IsFile)
    {
        Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).Text_Lambda([this]
        {
            return FText::FromString(FString::Printf(TEXT("%s / %s   |   %.3f fps"),*OdysseyVideoTimecode::Format(Source->Position(),Source->Info.Rate),
                *OdysseyVideoTimecode::Format(Source->Info.Duration,Source->Info.Rate),Source->Info.Rate.AsDecimal()));
        })];
        Body->AddSlot().AutoHeight().Padding(3)[SNew(SSlider).ToolTipText(FText::FromString(TEXT("Preview Position")))
            .IsEnabled_Lambda([this,Editable]{return Editable()&&Source->Info.Duration>0&&!Source->PreviewLoading();})
            .Value_Lambda([this]{return float(Source->Info.Duration>0?(PreviewScrubbing?SeekSeconds:Source->Position())/Source->Info.Duration:0);})
            .OnMouseCaptureBegin_Lambda([this]{SeekSeconds=Source->Position();PreviewScrubbing=true;})
            .OnControllerCaptureBegin_Lambda([this]{SeekSeconds=Source->Position();PreviewScrubbing=true;})
            .OnValueChanged_Lambda([this](float Value){SeekSeconds=Value*Source->Info.Duration;if(!PreviewScrubbing)Source->SeekPreview(SeekSeconds);})
            .OnMouseCaptureEnd_Lambda([this]{PreviewScrubbing=false;Source->SeekPreview(SeekSeconds);})
            .OnControllerCaptureEnd_Lambda([this]{PreviewScrubbing=false;Source->SeekPreview(SeekSeconds);})];
        for(int32 Field=0;Field<3;++Field)
        {
            const TCHAR* Label=Field==0?TEXT("Position (SMPTE)"):Field==1?TEXT("Scene In (SMPTE)"):TEXT("Scene Out (SMPTE)");
            auto Row=SNew(SHorizontalBox);
            Row->AddSlot().FillWidth(1).VAlign(VAlign_Center)[SNew(STextBlock).Text(FText::FromString(Label))];
            Row->AddSlot().AutoWidth()[SNew(SBox).WidthOverride(112)[SNew(SEditableTextBox)
                .IsEnabled_Lambda([this,Editable]{return Editable()&&Source->Info.Duration>0;})
                .Text_Lambda([this,Field]
                {
                    const double Value=Field==0?Source->Position():Field==1?Source->Config.InSeconds:Source->Config.OutSeconds>0?Source->Config.OutSeconds:Source->Info.Duration;
                    return FText::FromString(OdysseyVideoTimecode::Format(Value,Source->Info.Rate));
                })
                .OnTextCommitted_Lambda([this,Field](const FText& Text,ETextCommit::Type)
                {
                    double Seconds=0;
                    if(!OdysseyVideoTimecode::Parse(Text.ToString(),Source->Info.Rate,Seconds)||Seconds>Source->Info.Duration+1.e-6)
                    {Source->Status=TEXT("Enter a valid SMPTE timecode within the video.");return;}
                    const double End=Source->Config.OutSeconds>0?Source->Config.OutSeconds:Source->Info.Duration;
                    if(Field==0)Source->SeekPreview(Seconds);
                    else if((Field==1&&Seconds<End)||(Field==2&&Seconds>Source->Config.InSeconds))
                    {if(Field==1)Source->Config.InSeconds=Seconds;else Source->Config.OutSeconds=Seconds;Source->Status=TEXT("Scene range updated.");}
                    else Source->Status=TEXT("Scene Out must follow Scene In.");
                })]];
            Body->AddSlot().AutoHeight().Padding(3)[Row];
        }
    }
    auto Crop=SNew(SVerticalBox);
    const TCHAR* Labels[]={TEXT("Left"),TEXT("Top"),TEXT("Right"),TEXT("Bottom")};
    for(int32 I=0;I<4;++I)Crop->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().FillWidth(1)[SNew(STextBlock).Text(FText::FromString(Labels[I]))]
        +SHorizontalBox::Slot().AutoWidth()[SNew(SBox).WidthOverride(90)[SNew(SSpinBox<double>).IsEnabled_Lambda(Editable).MinValue(0).MaxValue(1).Delta(.01)
            .Value_Lambda([this,I]{return I<2?Source->Config.Crop.Min[I]:Source->Config.Crop.Max[I-2];})
            .OnValueChanged_Lambda([this,I](double V){if(I<2)Source->Config.Crop.Min[I]=V;else Source->Config.Crop.Max[I-2]=V;})
            .OnValueCommitted_Lambda([this,IsFile](double,ETextCommit::Type){if(IsFile&&!Source->Config.File.IsEmpty())Source->SeekPreview(Source->Position());})]]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SExpandableArea).InitiallyCollapsed(true)
        .HeaderContent()[SNew(STextBlock).Text(FText::FromString(TEXT("Performer Crop")))].BodyContent()[Crop]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SHorizontalBox)
        +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ToolTipText(FText::FromString(TEXT("Start Motion Capture")))
            .IsEnabled_Lambda([this,Editable,IsFile]{return Editable()&&Source->InputEnabled&&!Source->PreviewLoading()&&(!IsFile||Source->Info.Duration>0);})
            .OnClicked_Lambda([this,Callback=Args._OnStarted]{if(Source->Start()&&Callback)Callback(Source->Subject);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("CameraStart"))]]
        +SHorizontalBox::Slot().AutoWidth().Padding(3,0)[SNew(SButton).ToolTipText(FText::FromString(TEXT("Stop Motion Capture"))).IsEnabled_Lambda([this]{return Source->Running();})
            .OnClicked_Lambda([this,Callback=Args._OnStopped]{const FName Name=Source->Subject;Source->Stop();if(Callback)Callback(Name);return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("CameraStop"))]]
        +SHorizontalBox::Slot().AutoWidth()[SNew(SButton).ToolTipText(FText::FromString(TEXT("Frame Reference Pose"))).IsEnabled_Lambda([this]{return Source->Tracking();})
            .OnClicked_Lambda([this]{Source->CalibrateHead();return FReply::Handled();})[OdysseyDNAIcons::Content(TEXT("CameraReference"))]]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(SCheckBox).IsChecked_Lambda([this]{return Source->Overlay?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
        .OnCheckStateChanged_Lambda([this](ECheckBoxState State){Source->SetOverlay(State==ECheckBoxState::Checked);})[SNew(STextBlock).Text(FText::FromString(TEXT("Facial Tracker Overlay")))]];
    Body->AddSlot().AutoHeight().Padding(3)[SNew(STextBlock).AutoWrapText(true).Text_Lambda([this]{return FText::FromString(Source->LiveStatus());})];
    ChildSlot[SNew(SExpandableArea).InitiallyCollapsed(true).HeaderContent()[SNew(STextBlock)
        .Text(FText::FromString(IsFile?TEXT("Video Based Motion Capture"):TEXT("Local Desktop Motion Capture")))].BodyContent()[Body]];
}
