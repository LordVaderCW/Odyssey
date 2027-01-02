// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyVideoPerformance.h"
#include "OdysseyVideoCodec.h"
#include "OdysseyVideoTimeline.h"
#include "Misc/CommandLine.h"
#include "Misc/Parse.h"
#include "OdysseyDNAIcons.h"
#include "OdysseyCaptureSubject.h"
#include "Engine/AssetManager.h"
#include "Engine/StreamableManager.h"
#include "Async/Async.h"
#include "MetaHumanLocalLiveLinkSource.h"
#include "MetaHumanMediaSamplerLiveLinkSubject.h"
#include "Nodes/HyprsenseRealtimeNode.h"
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
    TAtomic<bool> Neutral{false},InputDone{false};
    FOdysseyVideoInputFrame Next;
    TSharedPtr<UE::MetaHuman::Pipeline::FHyprsenseRealtimeNode> Solver;
    // The game thread owns all presentation state. Position is the solver cursor.
    struct FMonitorFrame
    {
        double Time;
        bool Found;
        FIntPoint Size;
        TArray<uint8> Pixels;
    };
    TArray<FMonitorFrame> Monitor;
    FOdysseyVideoTimeline Timeline;
    FOdysseyVideoClock Clock;
    double First=0,Duration=0,Presented=0,FirstResult=0;
    bool PlaybackStarted=false,PresentedFace=false;

    struct FMeasurement
    {
        double Start=0,PreviousTime=0,Seconds=0,LastSource=-1,Error=0,PeakError=0;
        int32 Samples=0,Changes=0;
        uint64 FirstDraw=0,Draws=0;
        TArray<double> Intervals;
        TMap<FName,float> Previous;
        void Add(double Now,uint64 Draw,const FOdysseyCameraCapture& Pose,double Target)
        {
            if(!Start){Start=Now;FirstDraw=Draw;PreviousTime=Now;}
            else Intervals.Add(1000*(Now-PreviousTime));
            PreviousTime=Now;Seconds=Now-Start;Draws=Draw-FirstDraw;
            if(!Pose.Ready)return;
            const double Offset=FMath::Abs(Pose.SampleSeconds-Target)*1000;
            Error+=Offset;PeakError=FMath::Max(PeakError,Offset);++Samples;
            if(LastSource>=0&&Pose.SampleSeconds>LastSource&&!Previous.OrderIndependentCompareEqual(Pose.Values))++Changes;
            LastSource=Pose.SampleSeconds;Previous=Pose.Values;
        }
        void Report()
        {
            if(Seconds<=0||Intervals.IsEmpty()||!Samples)return;
            Intervals.Sort();
            UE_LOG(LogTemp,Display,TEXT("Odyssey video playback %.3f s: %.2f viewport draws/s, %.2f changed facial poses/s, %.2f ms p95 tick, %.2f ms mean absolute pose/mixer offset, %.2f ms peak, %d/%d tracked"),
                Seconds,Draws/Seconds,Changes/Seconds,Intervals[FMath::FloorToInt(.95f*(Intervals.Num()-1))],Error/Samples,PeakError,Samples,Intervals.Num()+1);
        }
    } Metrics;
    bool Measure=false;
    double Started=0;
    int32 Processed=0,Tracked=0;
    const TCHAR* Kind=nullptr;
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
    // UE can ask for another image before delivering the preceding result,
    // especially in its single-thread fallback. Free the slot when the node
    // takes ownership of the pixels, independently of the solver callback.
    class FInputNode final : public UE::MetaHuman::Pipeline::FNode
    {
        TSharedPtr<FOdysseyVideoPerformanceState> State;
    public:
        explicit FInputNode(TSharedPtr<FOdysseyVideoPerformanceState> InState)
            :FNode(TEXT("OdysseyInput"),TEXT("OdysseyInput")),State(InState)
        {
            using namespace UE::MetaHuman::Pipeline;
            Pins.Add(FPin(TEXT("Image"),EPinDirection::Output,EPinType::UE_Image));
            Pins.Add(FPin(TEXT("Neutral"),EPinDirection::Output,EPinType::Bool));
            Pins.Add(FPin(TEXT("Time"),EPinDirection::Output,EPinType::QualifiedFrameTime));
        }
        bool Process(const TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData>& Data) override
        {
            using namespace UE::MetaHuman::Pipeline;
            FOdysseyVideoInputFrame Frame;
            while(!State->Cancelled.Load()&&!*bAbort)
            {
                {
                    FScopeLock Lock(&State->Mutex);
                    if(!State->Next.BGRA.IsEmpty()){Frame=MoveTemp(State->Next);break;}
                    if(State->InputDone.Load())return false; // normal EOF drains the graph
                }
                FPlatformProcess::Sleep(.001f);
            }
            if(Frame.BGRA.IsEmpty())return false;
            FUEImageDataType Image;
            Image.Width=Frame.Size.X;Image.Height=Frame.Size.Y;Image.Data=MoveTemp(Frame.BGRA);
            Data->SetData<FUEImageDataType>(Pins[0],MoveTemp(Image));
            Data->SetData<bool>(Pins[1],State->Neutral.Exchange(false));
            const FQualifiedFrameTime Time(FFrameTime::FromDecimal(Frame.SourceSeconds*Frame.Rate.AsDecimal()),Frame.Rate);
            Data->SetData<FQualifiedFrameTime>(Pins[2],Time);
            return true;
        }
    };

    using FGuardedVideo=TOdysseyCaptureSubject<FMetaHumanMediaSamplerLiveLinkSubject>;
    class FSubject final : public FGuardedVideo
    {
    public:
        FSubject(ILiveLinkClient* Client,FGuid Guid,FName Name,UMetaHumanLocalLiveLinkSubjectSettings* Settings,
            const FOdysseyVideoInputConfig& InConfig,TSharedPtr<FOdysseyVideoPerformanceState> InState)
            :FGuardedVideo(Client,Guid,Name,Settings),Config(InConfig),State(InState)
        {
            const auto Input=MakeShared<FInputNode>(State);
            Pipeline.AddNode(Input);
            Pipeline.AddNode(State->Solver);
            Pipeline.MakeConnection(Input,State->Solver);
        }
        ~FSubject() override{Stop();}
        void Stop() override{State->Cancelled.Store(true);FGuardedVideo::Stop();}
    protected:
        void MediaSamplerMain() override
        {
            FString Error;
            bool First=true;
            const bool Success=FOdysseyVideoInput::Run(Config,[this]{return State->Cancelled.Load();},[this,&First](FOdysseyVideoInputFrame&& Frame)
            {
                if(First)
                {
                    UE_LOG(LogTemp,Display,TEXT("Odyssey capture %s first input %.3f s"),State->Kind,FPlatformTime::Seconds()-State->Started);
                    First=false;
                }
                // Latest image wins for a live display. Files wait for the slot
                // instead of skipping source frames when the GPU falls behind.
                while(!State->Cancelled.Load())
                {
                    {
                        FScopeLock Lock(&State->Mutex);
                        if(Config.Kind==EOdysseyVideoInput::Display||State->Next.BGRA.IsEmpty())
                        {
                            State->Next=MoveTemp(Frame);
                            return;
                        }
                    }
                    FPlatformProcess::Sleep(.001f);
                }
            },Error);
            if(!Success)State->Finish(Error);
            State->InputDone.Store(true);
        }
        void ExtractPipelineData(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data) override
        {
            Animation=Data->MoveData<FFrameAnimationData>(TEXT("RealtimeMonoSolver.Animation Out"));
            SceneTime=Data->GetData<FQualifiedFrameTime>(TEXT("OdysseyInput.Time"));
            State->Position.Store(SceneTime.AsSeconds());
            HeadPoseMode=1;
            HeadControlSwitch=1.f;
            bIsNeutralFrame=Data->GetData<bool>(TEXT("OdysseyInput.Neutral"));
            if(bIsNeutralFrame&&Data->GetData<float>(TEXT("RealtimeMonoSolver.Confidence Out"))<=.5f)
                State->Neutral.Store(true);
        }
    private:
        FOdysseyVideoInputConfig Config;
        TSharedPtr<FOdysseyVideoPerformanceState> State;
    };
    class FSource : public FMetaHumanLocalLiveLinkSource
    {
    public:
        FSource(const FOdysseyVideoInputConfig& InConfig,TSharedPtr<FOdysseyVideoPerformanceState> InState):Config(InConfig),State(InState){}
        ~FSource() override{RequestSourceShutdown();}
        FText GetSourceType() const override{return FText::FromString(TEXT("Odyssey video performance"));}
        void InitializeSettings(ULiveLinkSourceSettings* SourceSettings) override
        {
            FMetaHumanLocalLiveLinkSource::InitializeSettings(SourceSettings);
            SourceSettings->Mode=ELiveLinkSourceMode::Latest;
        }
    protected:
        TSharedPtr<FMetaHumanLocalLiveLinkSubject> CreateSubject(const FName& Name,UMetaHumanLocalLiveLinkSubjectSettings* SubjectSettings) override
        {
            return FSubject::Protect<FSubject>(MakeShared<FSubject>(LiveLinkClient,SourceGuid,Name,SubjectSettings,Config,State),SubjectSettings);
        }
    private:
        FOdysseyVideoInputConfig Config;
        TSharedPtr<FOdysseyVideoPerformanceState> State;
    };
}

FOdysseyVideoPerformance::FOdysseyVideoPerformance(){PreviewBrush.DrawAs=ESlateBrushDrawType::Image;PreviewBrush.ImageSize=FVector2D(640,360);}
FOdysseyVideoPerformance::~FOdysseyVideoPerformance(){Stop();}
void FOdysseyVideoPerformance::PrepareSolver()
{
    // Warm the UE 5.6 mono solver's assets without creating a subject or opening an input.
    if(ModelAssets.IsValid()||!UAssetManager::IsInitialized())return;
    TArray<FSoftObjectPath> Paths={
        FSoftObjectPath(TEXT("/MetaHumanCoreTech/GenericTracker/FaceDetector.FaceDetector")),
        FSoftObjectPath(TEXT("/MetaHumanCoreTech/RealtimeMono/landmark_tracker_v0_6.landmark_tracker_v0_6")),
        FSoftObjectPath(TEXT("/MetaHumanCoreTech/RealtimeMono/generic_rig_solver_v0_5_pt_onnx_fp16.generic_rig_solver_v0_5_pt_onnx_fp16"))};
    ModelAssets=UAssetManager::GetStreamableManager().RequestAsyncLoad(Paths);
}
bool FOdysseyVideoPerformance::Start()
{
    if(Running())return false;
    if(!InputEnabled){Status=TEXT("Capture source is disabled.");return false;}
    const double Started=FPlatformTime::Seconds();
    if(!Config.Validate(Status))return false;
    Stop();FModuleManager::Get().LoadModule(TEXT("LiveLink"));
    auto* Client=OdysseyVideoPerformancePrivate::Client();
    if(!Client){Status=TEXT("Live Link is unavailable.");return false;}
    State=MakeShared<FOdysseyVideoPerformanceState>();
    State->Started=Started;State->Kind=Config.Kind==EOdysseyVideoInput::File?TEXT("file"):TEXT("desktop");
    LastPreview=0;
    State->Solver=MakeShared<UE::MetaHuman::Pipeline::FHyprsenseRealtimeNode>(TEXT("RealtimeMonoSolver"));
    if(!State->Solver->LoadModels()){Stop();Status=TEXT("Could not load MetaHuman tracking models.");return false;}
    State->Solver->SetHeadStabilization(true);
    SetOverlay(Overlay);
    if(Config.Kind==EOdysseyVideoInput::File&&Info.HasAudio&&PlayAudio)
    {
        State->First=FMath::CeilToDouble(Config.InSeconds*Info.Rate.AsDecimal()-1.e-7)/Info.Rate.AsDecimal();
        State->Presented=State->First;
        State->Duration=(Config.OutSeconds>0?FMath::Min(Config.OutSeconds,Info.Duration):Info.Duration)-State->First;
        State->Measure=FParse::Param(FCommandLine::Get(),TEXT("OdysseyCaptureTest"));
        Config.AudioClock=MakeShared<TAtomic<double>>(-1.);
        Audio=MakeShared<OdysseyVideoCodec::FAudioPlayback>();
        if(!Audio->Start(Config,Info))
        {
            Audio.Reset();Config.AudioClock.Reset();
            UE_LOG(LogTemp,Warning,TEXT("Odyssey: no audio device or decoder. Solving video without sound."));
        }
    }
    Source=MakeShared<OdysseyVideoPerformancePrivate::FSource>(Config,State);
    SourceGuid=Client->AddSource(Source);
    if(!SourceGuid.IsValid()){Stop();Status=TEXT("Could not create the video source.");return false;}
    Subject=FName(*(TEXT("Odyssey Video - ")+SourceGuid.ToString(EGuidFormats::Digits).Left(8)));
    TStrongObjectPtr<UMetaHumanLocalLiveLinkSubjectSettings> NewSettings(NewObject<UMetaHumanLocalLiveLinkSubjectSettings>());
    NewSettings->Setup();
    FLiveLinkSubjectPreset Preset;Preset.Key={SourceGuid,Subject};Preset.Role=NewSettings->Role;Preset.Settings=NewSettings.Get();Preset.bEnabled=true;
    if(!Client->CreateSubject(Preset)){Stop();Status=TEXT("Could not create the video tracking subject.");return false;}
    Settings=Cast<UMetaHumanLocalLiveLinkSubjectSettings>(Client->GetSubjectSettings(Preset.Key));
    if(Settings.IsValid())Settings->UpdateDelegate.AddRaw(this,&FOdysseyVideoPerformance::Update);
    Status=Config.Kind==EOdysseyVideoInput::Display?TEXT("Display tracking: ")+Config.DisplayDevice:TEXT("Local video: ")+Config.File;
    UE_LOG(LogTemp,Display,TEXT("Odyssey capture %s source created %.3f s"),State->Kind,FPlatformTime::Seconds()-Started);
    TrackingStatus=TEXT("Starting face solver...");return true;
}
void FOdysseyVideoPerformance::Stop()
{
    if(PreviewState)PreviewState->Cancelled.Store(true);PreviewState.Reset();
    if(State){PreviewSeconds=Position();State->Metrics.Report();}
    Audio.Reset();Config.AudioClock.Reset();
    if(Settings.IsValid())Settings->UpdateDelegate.RemoveAll(this);Settings.Reset();
    if(State)State->Cancelled.Store(true);
    // Stop the sampler before releasing its source; RemoveSource may be deferred by Live Link.
    if(Source)Source->RequestSourceShutdown();
    if(SourceGuid.IsValid())if(auto* Client=OdysseyVideoPerformancePrivate::Client())Client->RemoveSource(SourceGuid);
    Source.Reset();SourceGuid.Invalidate();Subject=NAME_None;
    if(State)UE_LOG(LogTemp,Display,TEXT("Odyssey capture %s stopped: frames=%d tracked=%d position=%.4f"),State->Kind,State->Processed,State->Tracked,PreviewSeconds);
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
double FOdysseyVideoPerformance::Position() const{return State?(Audio?State->Presented:State->Position.Load()):PreviewSeconds;}
void FOdysseyVideoPerformance::OpenFile(const FString& File)
{
    if(Running())return;
    PrepareSolver();Config.File=File;Config.InSeconds=Config.OutSeconds=0;Info=FOdysseyVideoInfo();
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
bool FOdysseyVideoPerformance::AudioPlaying() const{return Audio&&Audio->Playing();}
double FOdysseyVideoPerformance::AudioSeconds() const{return Config.AudioClock?Config.AudioClock->Load():-1.;}
void FOdysseyVideoPerformance::SetAudioEnabled(bool Enabled)
{
    PlayAudio=Enabled;
    if(Audio)Audio->Mute(!Enabled);
}
FString FOdysseyVideoPerformance::LiveStatus() const
{
    FString Result=Status;
    if(Running())
    {
        Result+=FString::Printf(TEXT("\n%s | %.2f s"),*TrackingStatus,Position());
        if(Audio&&!Audio->Status.IsEmpty())Result+=TEXT("\n")+Audio->Status;
        else if(Config.Kind==EOdysseyVideoInput::File&&PlayAudio&&Info.HasAudio&&!Audio)Result+=TEXT("\nVideo audio unavailable.");
    }
    return Result;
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
    if(Audio&&State)
    {
        const double Now=FPlatformTime::Seconds();
        const double Ahead=State->Position.Load()-State->First;
        if(!State->PlaybackStarted&&State->Processed>0&&
            (Ahead>=FOdysseyVideoInputConfig::LookAhead-.04||State->FinishedAt.Load()>0||Now-State->FirstResult>.32))
            State->PlaybackStarted=true;
        Audio->Tick(State->PlaybackStarted);
        if(State->PlaybackStarted)
        {
            const double Time=State->Clock.Update(Now,AudioSeconds());
            const double Target=State->First+FMath::Min(Time,State->Duration);
            State->Presented=Target;
            auto& Pending=State->Monitor;
            int32 Count=0;
            while(Count<Pending.Num()&&Pending[Count].Time<=Target+.0001)++Count;
            if(Count)
            {
                const auto& Frame=Pending[Count-1];
                State->PresentedFace=Frame.Found;
                if(!Frame.Pixels.IsEmpty())UpdatePreview(Frame.Size,Frame.Pixels);
                Pending.RemoveAt(0,Count,EAllowShrinking::No);
            }
        }
    }
    // Keep the last result available to Live Link until it has been polled.
    if(State&&State->FinishedAt.Load()>0&&FPlatformTime::Seconds()-State->FinishedAt.Load()>.5)
    {
        const FString Message=State->Message();Stop();Status=Message;
    }
}
void FOdysseyVideoPerformance::Synchronize(FOdysseyCameraCapture& Capture,uint64 ViewportDraws)
{
    if(!Audio||!State||!Capture.Enabled||Capture.Subject!=Subject)return;
    State->Timeline.Push(Capture);
    const double Target=State->Presented;
    Capture.Ready=State->PresentedFace&&State->Timeline.Sample(Target,Capture);
    if(!Capture.Ready)
    {
        Capture.Values.Reset();Capture.Head=FOdysseyCameraHeadPose();
        Capture.Status=State->PlaybackStarted?TEXT("Waiting for face tracking."):TEXT("Preparing video playback...");
    }
    else State->Presented=Capture.SampleSeconds;
    const double Mixed=AudioSeconds();
    if(State->Measure&&Mixed>.5&&Mixed<State->Duration-.3&&State->Metrics.Intervals.Num()<36000)
        State->Metrics.Add(FPlatformTime::Seconds(),ViewportDraws,Capture,State->First+Mixed);
}
bool FOdysseyVideoPerformance::CalibrateHead()
{
    if(State&&Settings.IsValid()&&Tracking()){State->Neutral.Store(true);Settings->CaptureNeutralHeadTranslation();return true;}return false;
}
void FOdysseyVideoPerformance::SetOverlay(bool Enabled)
{
    Overlay=Enabled;
    if(State&&State->Solver)State->Solver->SetDebugImage(Enabled?EHyprsenseRealtimeNodeDebugImage::Trackers:EHyprsenseRealtimeNodeDebugImage::Input);
}
void FOdysseyVideoPerformance::Update(TSharedPtr<UE::MetaHuman::Pipeline::FPipelineData> Data)
{
    check(IsInGameThread());using namespace UE::MetaHuman::Pipeline;
    if(!Data)return;
    if(Data->GetExitStatus()!=EPipelineExitStatus::Unknown)
    {
        if(Data->GetExitStatus()==EPipelineExitStatus::Ok)
        {
            if(State)State->Finish(TEXT("Video scene finished."));
            return;
        }
        FaceTracked=false;TrackingStatus=TEXT("Solver stopped: ")+Data->GetErrorNodeMessage();
        if(State){State->Cancelled.Store(true);State->Finish(TrackingStatus,true);}return;
    }
    FaceTracked=Data->HasData<int32>(TEXT("RealtimeMonoSolver.State Out"))
        &&Data->GetData<int32>(TEXT("RealtimeMonoSolver.State Out"))==int32(EHyprsenseRealtimeNodeState::OK);
    const double Now=FPlatformTime::Seconds();
    if(!State)return;
    if(++State->Processed==1)UE_LOG(LogTemp,Display,TEXT("Odyssey capture %s first result %.3f s"),State->Kind,Now-State->Started);
    if(FaceTracked)
    {
        LastTracked=Now;
        if(++State->Tracked==1)UE_LOG(LogTemp,Display,TEXT("Odyssey capture %s first face %.3f s"),State->Kind,Now-State->Started);
    }
    TrackingStatus=FaceTracked?TEXT("Tracking face"):TEXT("No usable face. Reframe or crop closer to one performer.");
    if(Data->HasData<float>(TEXT("RealtimeMonoSolver.Confidence Out")))
        TrackingStatus+=FString::Printf(TEXT(" | confidence %.2f"),Data->GetData<float>(TEXT("RealtimeMonoSolver.Confidence Out")));
    if(Audio)
    {
        if(State->FirstResult==0)State->FirstResult=Now;
        auto& Frames=State->Monitor;
        if(Frames.Num()==16)Frames.RemoveAt(0,1,EAllowShrinking::No);
        auto& Frame=Frames.AddDefaulted_GetRef();
        Frame.Time=Data->GetData<FQualifiedFrameTime>(TEXT("OdysseyInput.Time")).AsSeconds();
        Frame.Found=FaceTracked;
        const FString Pin=TEXT("RealtimeMonoSolver.Debug UE Image Out");
        if(Data->HasData<FUEImageDataType>(Pin))
        {
            const auto& Image=Data->GetData<FUEImageDataType>(Pin);
            Frame.Size=FIntPoint(Image.Width,Image.Height);Frame.Pixels=Image.Data;
        }
        return;
    }
    if(Config.Kind!=EOdysseyVideoInput::Display&&Now-LastPreview<1./24.)return;
    LastPreview=Now;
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
            .OnSelectionChanged_Lambda([this](auto Item,ESelectInfo::Type){if(Item){Source->Config.DisplayDevice=Item->Device;Source->PrepareSolver();}})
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
        Body->AddSlot().AutoHeight().Padding(3)[SNew(SCheckBox)
            .ToolTipText(FText::FromString(TEXT("Play at normal speed with sound. Turn off before starting to solve every frame silently.")))
            .IsEnabled_Lambda([this]{return Source->Info.HasAudio&&(!Source->Running()||Source->Config.AudioClock.IsValid());})
            .IsChecked_Lambda([this]{return Source->PlayAudio&&Source->Info.HasAudio?ECheckBoxState::Checked:ECheckBoxState::Unchecked;})
            .OnCheckStateChanged_Lambda([this](ECheckBoxState Value){Source->SetAudioEnabled(Value==ECheckBoxState::Checked);})
            [SNew(STextBlock).Text_Lambda([this]{return FText::FromString(Source->Info.Duration>0&&!Source->Info.HasAudio?TEXT("No audio track"):TEXT("Play video audio"));})]];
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
