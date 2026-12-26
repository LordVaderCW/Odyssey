// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyVideoCodec.h"
#include "HAL/PlatformProcess.h"
#include "HAL/FileManager.h"
#include "Interfaces/IPluginManager.h"
#include "Misc/Paths.h"
#include "Serialization/JsonSerializer.h"
#include "Misc/Timecode.h"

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
        bool Start(const FString& Exe,const FString& Arguments)
        {
            if(Exe.IsEmpty()||!FPlatformProcess::CreatePipe(Read,Write)||!FPlatformProcess::CreatePipe(ErrorRead,ErrorWrite))return false;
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
        if(!Process.Start(Tool(TEXT("ffprobe")),FString::Printf(TEXT("-v error -protocol_whitelist file,pipe -select_streams v:0 -show_entries stream=width,height,avg_frame_rate,r_frame_rate,duration:format=duration -of json \"%s\""),*File)))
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
        const auto Stream=(*Streams)[0]->AsObject();if(!Stream){Error=TEXT("Invalid video metadata.");return false;}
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
    bool Decode(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,TFunctionRef<void(FOdysseyVideoInputFrame&&)> Emit,FString& Error)
    {
        FOdysseyVideoInfo Info;if(!Probe(Config.File,Info,Error,Cancelled))return false;
        FIntRect Crop;if(!Config.CropPixels(Info.Size,Crop)){Error=TEXT("The video crop is too small.");return false;}
        const FIntPoint Size=FOdysseyVideoInputConfig::OutputSize(Crop.Size());const int32 Bytes=Size.X*Size.Y*4;
        const double FPS=Info.Rate.AsDecimal(),StartSeconds=FMath::CeilToDouble(Config.InSeconds*FPS-1.e-7)/FPS;
        const double End=Config.OutSeconds>0?FMath::Min(Config.OutSeconds,Info.Duration):Info.Duration;
        if(StartSeconds>=End){Error=TEXT("No video frames in the selected scene range.");return false;}
        const FString Args=FString::Printf(TEXT("-nostdin -hide_banner -loglevel error -protocol_whitelist file,pipe -ss %.9f -i \"%s\" -map 0:v:0 -an -sn -dn -t %.9f -vf \"crop=%d:%d:%d:%d,scale=%d:%d:flags=neighbor,fps=%d/%d\" -pix_fmt bgra -f rawvideo pipe:1"),
            StartSeconds,*Config.File,End-StartSeconds,Crop.Width(),Crop.Height(),Crop.Min.X,Crop.Min.Y,Size.X,Size.Y,Info.Rate.Numerator,Info.Rate.Denominator);
        FProcess Process;if(!Process.Start(Tool(TEXT("ffmpeg")),Args)){Error=TEXT("Could not start the local video decoder.");return false;}
        TArray<uint8> Buffer,Chunk;int32 Frame=0;double WallStart=0,LastData=FPlatformTime::Seconds();
        while(!Cancelled())
        {
            if(FPlatformProcess::ReadPipeToArray(Process.Read,Chunk)){Buffer.Append(Chunk);LastData=FPlatformTime::Seconds();}
            Process.DrainError(Error);
            while(Buffer.Num()>=Bytes&&!Cancelled())
            {
                const double Seconds=StartSeconds+Frame/FPS;if(Seconds>=End-1.e-8)return true;
                if(Frame==0)WallStart=FPlatformTime::Seconds();
                while(!Cancelled()&&FPlatformTime::Seconds()<WallStart+Frame/FPS)FPlatformProcess::Sleep(.002f);
                if(Cancelled())break;
                FOdysseyVideoInputFrame Image;Image.Size=Size;Image.SourceSeconds=Seconds;Image.Rate=Info.Rate;Image.BGRA.Append(Buffer.GetData(),Bytes);
                for(int32 I=3;I<Bytes;I+=4)Image.BGRA[I]=255;
                Buffer.RemoveAt(0,Bytes,EAllowShrinking::No);Emit(MoveTemp(Image));++Frame;
            }
            if(!FPlatformProcess::IsProcRunning(Process.Handle)&&Buffer.Num()<Bytes)
            {int32 Code=0;FPlatformProcess::GetProcReturnCode(Process.Handle,&Code);if(Code!=0||Frame==0){if(Error.IsEmpty())Error=TEXT("Local video decoding failed.");return false;}return true;}
            if(FPlatformTime::Seconds()-LastData>30){Error=TEXT("Local video decoding timed out.");return false;}
            FPlatformProcess::Sleep(.002f);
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
