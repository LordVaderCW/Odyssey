// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyVideoCodec.h"
#include "HAL/PlatformProcess.h"
#include "HAL/FileManager.h"
#include "Interfaces/IPluginManager.h"
#include "Misc/Paths.h"
#include "Serialization/JsonSerializer.h"
#include "Misc/Timecode.h"
#include "AudioDevice.h"
#include "Components/AudioComponent.h"
#include "Sound/SoundWaveProcedural.h"
#if PLATFORM_WINDOWS
#include "Windows/WindowsHWrapper.h"
#endif

namespace OdysseyVideoCodec
{
    FString Tool(const TCHAR* Name)
    {
        TArray<FString> Paths;
        if(auto Plugin=IPluginManager::Get().FindPlugin(TEXT("OdysseySDK")))Paths.Add(Plugin->GetBaseDir()/TEXT("Binaries/ThirdParty/FFmpeg"));
        Paths.Add(FPlatformProcess::BaseDir());
        TArray<FString> Environment;FPlatformMisc::GetEnvironmentVariable(TEXT("PATH")).ParseIntoArray(Environment,TEXT(";"),true);Paths.Append(Environment);
        for(auto Path:Paths){Path.TrimQuotesInline();const FString File=Path/(FString(Name)+TEXT(".exe"));if(IFileManager::Get().FileExists(*File))return FPaths::ConvertRelativePathToFull(File);}
        return FString();
    }
    bool Available(){return !Tool(TEXT("ffmpeg")).IsEmpty()&&!Tool(TEXT("ffprobe")).IsEmpty();}
    struct FProcess
    {
        void* Read=nullptr;void* Write=nullptr;void* ErrorRead=nullptr;void* ErrorWrite=nullptr;FProcHandle Handle;
        bool OpenOutput(uint32 PipeSize)
        {
#if PLATFORM_WINDOWS
            if(PipeSize)
            {
                // Raw BGRA is several MB per frame. Avoid thousands of tiny pipe reads.
                SECURITY_ATTRIBUTES Security={sizeof(SECURITY_ATTRIBUTES),nullptr,true};
                return ::CreatePipe(&Read,&Write,&Security,PipeSize)
                    &&::SetHandleInformation(Read,HANDLE_FLAG_INHERIT,0);
            }
#endif
            return FPlatformProcess::CreatePipe(Read,Write);
        }
        bool Start(const FString& Exe,const FString& Arguments,uint32 PipeSize=0)
        {
            if(Exe.IsEmpty()||!OpenOutput(PipeSize)||!FPlatformProcess::CreatePipe(ErrorRead,ErrorWrite))return false;
            Handle=FPlatformProcess::CreateProc(*Exe,*Arguments,false,true,true,nullptr,0,nullptr,Write,nullptr,ErrorWrite);
            FPlatformProcess::ClosePipe(nullptr,Write);Write=nullptr;FPlatformProcess::ClosePipe(nullptr,ErrorWrite);ErrorWrite=nullptr;
            return Handle.IsValid();
        }
        ~FProcess(){if(Handle.IsValid()){if(FPlatformProcess::IsProcRunning(Handle))FPlatformProcess::TerminateProc(Handle,true);FPlatformProcess::CloseProc(Handle);}FPlatformProcess::ClosePipe(Read,Write);FPlatformProcess::ClosePipe(ErrorRead,ErrorWrite);}
        void DrainError(FString& Error){const FString More=FPlatformProcess::ReadPipe(ErrorRead);if(!More.IsEmpty())Error=(Error+More).Right(2048);}
    };
    bool Probe(const FString& File,FOdysseyVideoInfo& Info,FString& Error,TFunctionRef<bool()> Cancelled)
    {
        Error.Empty();
        if(File.Contains(TEXT("\""))||File.Contains(TEXT("://"))||FPaths::IsRelative(File)||!IFileManager::Get().FileExists(*File)){Error=TEXT("Choose an existing local video file.");return false;}
        FProcess Process;
        if(!Process.Start(Tool(TEXT("ffprobe")),FString::Printf(TEXT("-v error -protocol_whitelist file,pipe -show_entries stream=codec_type,width,height,avg_frame_rate,r_frame_rate,duration:format=duration -of json \"%s\""),*File)))
        {Error=TEXT("Video decoder unavailable. Install the Odyssey FFmpeg runtime or add FFmpeg to PATH.");return false;}
        FString Output;const double Deadline=FPlatformTime::Seconds()+30;
        while(!Cancelled())
        {
            Output+=FPlatformProcess::ReadPipe(Process.Read);Process.DrainError(Error);
            if(Output.Len()>262144||FPlatformTime::Seconds()>Deadline){Error=TEXT("Video metadata could not be read.");return false;}
            if(!FPlatformProcess::IsProcRunning(Process.Handle)){Output+=FPlatformProcess::ReadPipe(Process.Read);break;}
            FPlatformProcess::Sleep(.005f);
        }
        if(Cancelled())return false;
        TSharedPtr<FJsonObject> Root;const TArray<TSharedPtr<FJsonValue>>* Streams=nullptr;
        if(!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(Output),Root)||!Root->TryGetArrayField(TEXT("streams"),Streams)||Streams->IsEmpty())
        {if(Error.IsEmpty())Error=TEXT("No decodable video stream was found.");return false;}
        TSharedPtr<FJsonObject> Stream;
        Info.HasAudio=false;
        for(const auto& Entry:*Streams)
        {
            const auto Item=Entry->AsObject();
            FString Kind;
            if(!Item||!Item->TryGetStringField(TEXT("codec_type"),Kind))continue;
            if(Kind==TEXT("audio"))Info.HasAudio=true;
            if(!Stream&&Kind==TEXT("video"))Stream=Item;
        }
        if(!Stream){Error=TEXT("No video stream found.");return false;}
        double W=0,H=0;Stream->TryGetNumberField(TEXT("width"),W);Stream->TryGetNumberField(TEXT("height"),H);
        if(W<64||H<64||W>8192||H>8192){Error=TEXT("Video dimensions must be between 64 and 8192 pixels.");return false;}
        Info.Size=FIntPoint(int32(W),int32(H));FString Rate,Num,Den;
        Stream->TryGetStringField(TEXT("avg_frame_rate"),Rate);
        auto ParseRate=[&]{int32 N=0,D=0;return Rate.Split(TEXT("/"),&Num,&Den)&&LexTryParseString(N,*Num)&&LexTryParseString(D,*Den)&&N>0&&D>0&&double(N)/D<=240?(Info.Rate=FFrameRate(N,D),true):false;};
        if(!ParseRate()){Stream->TryGetStringField(TEXT("r_frame_rate"),Rate);if(!ParseRate())Info.Rate=FFrameRate(30,1);}
        FString Duration;Stream->TryGetStringField(TEXT("duration"),Duration);
        if(!LexTryParseString(Info.Duration,*Duration)||Info.Duration<=0)
        {const TSharedPtr<FJsonObject>* Format=nullptr;if(Root->TryGetObjectField(TEXT("format"),Format))(*Format)->TryGetStringField(TEXT("duration"),Duration);LexTryParseString(Info.Duration,*Duration);}
        if(!FMath::IsFinite(Info.Duration)||Info.Duration<=0||Info.Duration>86400){Error=TEXT("Video duration must be between zero and 24 hours.");return false;}
        Error.Empty();return true;
    }
    // Decode only the scene's first audio stream. Keep a bounded pipe and
    // a short mixer queue, even when playing a multi-hour local recording.
    constexpr int32 AudioRate=48000,BytesPerSecond=AudioRate*2*sizeof(int16);
    FAudioPlayback::FAudioPlayback()=default;
    bool FAudioPlayback::Start(const FOdysseyVideoInputConfig& Config,const FOdysseyVideoInfo& Info)
    {
        check(IsInGameThread());
        if(!Info.HasAudio||!Config.AudioClock||Config.File.Contains(TEXT("\"")))return false;
        const double Rate=Info.Rate.AsDecimal();
        const double First=FMath::CeilToDouble(Config.InSeconds*Rate-1.e-7)/Rate;
        const double End=Config.OutSeconds>0?FMath::Min(Config.OutSeconds,Info.Duration):Info.Duration;
        if(End<=First)return false;
        Wave.Reset(NewObject<USoundWaveProcedural>());
        Wave->SetSampleRate(AudioRate);Wave->NumChannels=2;
        Wave->Duration=INDEFINITELY_LOOPING_DURATION;
        Wave->VirtualizationMode=EVirtualizationMode::PlayWhenSilent;
        FAudioDevice::FCreateComponentParams Params;
        Params.bAutoDestroy=false;Params.bPlay=false;
        Player.Reset(FAudioDevice::CreateComponent(Wave.Get(),Params));
        if(!Player.IsValid())return false;
        Player->bPreviewComponent=true;Player->bIsUISound=true;Player->bAllowSpatialization=false;
        Decoder=MakeShared<FProcess>();
        const FString Args=FString::Printf(TEXT("-nostdin -hide_banner -loglevel error -protocol_whitelist file,pipe -ss %.9f -i \"%s\" -map 0:a:0 -vn -sn -dn -af aresample=async=1:first_pts=0,apad -t %.9f -ac 2 -ar %d -f s16le pipe:1"),
            First,*Config.File,End-First,AudioRate);
        if(!Decoder->Start(Tool(TEXT("ffmpeg")),Args,65536))return false;
        Clock=Config.AudioClock;
        LastProgress=FPlatformTime::Seconds();
        return true;
    }
    FAudioPlayback::~FAudioPlayback()
    {
        if(Player.IsValid())
        {
            Player->Stop();
            Player->SetSound(nullptr);
        }
        UE_LOG(LogTemp,Display,TEXT("Odyssey video audio stopped: %.3f s consumed by Unreal mixer"),double(Consumed)/BytesPerSecond);
    }
    bool FAudioPlayback::Playing() const{return Player.IsValid()&&Player->IsPlaying();}
    void FAudioPlayback::Mute(bool Muted){if(Player.IsValid())Player->SetVolumeMultiplier(Muted?0.f:1.f);}
    void FAudioPlayback::Tick(bool HasVideoFrame)
    {
        if(!Decoder||!Wave.IsValid()||!Player.IsValid())return;
        const double Now=FPlatformTime::Seconds();
        if(Wave->GetAvailableAudioByteCount()<BytesPerSecond/3)
        {
            TArray<uint8> Chunk;
            if(FPlatformProcess::ReadPipeToArray(Decoder->Read,Chunk))
            {
                Wave->QueueAudio(Chunk.GetData(),Chunk.Num());
                Queued+=Chunk.Num();
                LastProgress=Now;
            }
            FString Error;Decoder->DrainError(Error);
            if(!Error.IsEmpty())Status=TEXT("Video audio decode error.");
        }
        if(!HasVideoFrame)return;
        if(!Started&&Queued>0)
        {
            Player->Play();
            Started=true;
            LastProgress=Now;
        }
        const int64 Played=Queued-Wave->GetAvailableAudioByteCount();
        if(Played>Consumed)
        {
            Consumed=Played;LastProgress=Now;
            Clock->Store(double(Consumed)/BytesPerSecond);
        }
        if(Now-LastProgress>1.0)
        {
            Player->Stop();
            Decoder.Reset();
            Clock->Store(-1.);
            if(Consumed==0||Queued>Consumed)Status=TEXT("Video audio unavailable.");
        }
    }
    bool Decode(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,TFunctionRef<void(FOdysseyVideoInputFrame&&)> Emit,FString& Error)
    {
        FOdysseyVideoInfo Info;if(!Probe(Config.File,Info,Error,Cancelled))return false;
        FIntRect Crop;if(!Config.CropPixels(Info.Size,Crop)){Error=TEXT("The video crop is too small.");return false;}
        const bool Realtime=Config.AudioClock.IsValid();
        FIntPoint Size=FOdysseyVideoInputConfig::OutputSize(Crop.Size());
        if(Realtime&&FMath::Max(Size.X,Size.Y)>720)
        {
            const double Scale=720./FMath::Max(Size.X,Size.Y);
            Size={FMath::Max(1,FMath::RoundToInt32(Size.X*Scale)),FMath::Max(1,FMath::RoundToInt32(Size.Y*Scale))};
        }
        const int32 Bytes=Size.X*Size.Y*4;
        const double SourceRate=Info.Rate.AsDecimal();
        const FFrameRate OutputRate=Realtime&&SourceRate>30?FFrameRate(30,1):Info.Rate;
        const double FPS=OutputRate.AsDecimal(),StartSeconds=FMath::CeilToDouble(Config.InSeconds*SourceRate-1.e-7)/SourceRate;
        const double End=Config.OutSeconds>0?FMath::Min(Config.OutSeconds,Info.Duration):Info.Duration;
        if(StartSeconds>=End){Error=TEXT("No video frames in the selected scene range.");return false;}
        const FString Args=FString::Printf(TEXT("-nostdin -hide_banner -loglevel error -protocol_whitelist file,pipe -ss %.9f -i \"%s\" -map 0:v:0 -an -sn -dn -t %.9f -vf \"crop=%d:%d:%d:%d,scale=%d:%d:flags=neighbor,fps=%d/%d\" -pix_fmt bgra -f rawvideo pipe:1"),
            StartSeconds,*Config.File,End-StartSeconds,Crop.Width(),Crop.Height(),Crop.Min.X,Crop.Min.Y,Size.X,Size.Y,OutputRate.Numerator,OutputRate.Denominator);
        FProcess Process;if(!Process.Start(Tool(TEXT("ffmpeg")),Args,1024*1024)){Error=TEXT("Could not start the local video decoder.");return false;}
        TArray<uint8> Buffer,Chunk;Buffer.Reserve(Bytes+1024*1024);int32 Frame=0;double WallStart=0,LastData=FPlatformTime::Seconds();
        while(!Cancelled())
        {
            const bool Read=FPlatformProcess::ReadPipeToArray(Process.Read,Chunk);
            if(Read){Buffer.Append(Chunk);LastData=FPlatformTime::Seconds();}
            Process.DrainError(Error);
            while(Buffer.Num()>=Bytes&&!Cancelled())
            {
                const double Seconds=StartSeconds+Frame/FPS;if(Seconds>=End-1.e-8)return true;
                if(Frame==0)WallStart=FPlatformTime::Seconds();
                // Decode ahead of playback. The renderer holds results until their
                // source time. A negative clock means the audio device went away.
                while(!Cancelled())
                {
                    const double Clock=Realtime?Config.AudioClock->Load():-1.;
                    const double Now=FPlatformTime::Seconds();
                    if(Clock>=0)WallStart=Now-Clock-FOdysseyVideoInputConfig::LookAhead;
                    if(Now-WallStart+1.e-6>=Frame/FPS)break;
                    FPlatformProcess::Sleep(.002f);
                }
                if(Cancelled())break;
                if(Realtime&&Config.AudioClock->Load()>Frame/FPS+1./FPS)
                {
                    Buffer.RemoveAt(0,Bytes,EAllowShrinking::No);
                    ++Frame;
                    continue;
                }
                FOdysseyVideoInputFrame Image;Image.Size=Size;Image.SourceSeconds=Seconds;Image.Rate=Info.Rate;Image.BGRA.Append(Buffer.GetData(),Bytes);
                for(int32 I=3;I<Bytes;I+=4)Image.BGRA[I]=255;
                Buffer.RemoveAt(0,Bytes,EAllowShrinking::No);Emit(MoveTemp(Image));++Frame;
            }
            if(!Read&&!FPlatformProcess::IsProcRunning(Process.Handle)&&Buffer.Num()<Bytes)
            {int32 Code=0;FPlatformProcess::GetProcReturnCode(Process.Handle,&Code);if(Code!=0||Frame==0){if(Error.IsEmpty())Error=TEXT("Local video decoding failed.");return false;}return true;}
            if(FPlatformTime::Seconds()-LastData>30){Error=TEXT("Local video decoding timed out.");return false;}
            // Do not introduce a timer wait between chunks of a single image.
            if(!Read)FPlatformProcess::Sleep(.001f);
        }
        return true;
    }
}

namespace OdysseyVideoTimecode
{
    FString Format(double Seconds,FFrameRate Rate)
    {
        if(!FMath::IsFinite(Seconds)||Seconds<0||Seconds>86400||!Rate.IsValid()||Rate.Numerator<=0)return TEXT("00:00:00:00");
        return FTimecode::FromFrameNumber(FFrameNumber(FMath::RoundToInt32(Seconds*Rate.AsDecimal())),Rate,FTimecode::IsDropFormatTimecodeSupported(Rate)).ToString();
    }
    bool Parse(const FString& Text,FFrameRate Rate,double& Seconds)
    {
        TArray<FString> Fields;Text.Replace(TEXT(";"),TEXT(":")).ParseIntoArray(Fields,TEXT(":"),false);
        if(Fields.Num()!=4||!Rate.IsValid()||Rate.Numerator<=0)return false;
        int32 N[4];for(int32 I=0;I<4;++I){if(Fields[I].IsEmpty())return false;for(TCHAR C:Fields[I])if(!FChar::IsDigit(C))return false;if(!LexTryParseString(N[I],*Fields[I]))return false;}
        const int32 Nominal=FMath::RoundToInt(Rate.AsDecimal());
        if(N[0]>23||N[1]>59||N[2]>59||N[3]>=Nominal)return false;
        const bool Drop=Text.Contains(TEXT(";"));if(Drop&&!FTimecode::IsDropFormatTimecodeSupported(Rate))return false;
        if(Drop&&N[1]%10!=0&&N[2]==0&&N[3]<(Nominal/30)*2)return false;
        Seconds=FTimecode(N[0],N[1],N[2],N[3],Drop).ToFrameNumber(Rate).Value/Rate.AsDecimal();return true;
    }
}
