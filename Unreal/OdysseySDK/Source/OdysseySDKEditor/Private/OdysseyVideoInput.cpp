// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyVideoInput.h"
#include "OdysseyVideoCodec.h"
#include "HAL/FileManager.h"
#include "HAL/PlatformProcess.h"
#include "Misc/Paths.h"

#if PLATFORM_WINDOWS
#include "Windows/AllowWindowsPlatformTypes.h"
#include "Windows/WindowsHWrapper.h"
#include <mfapi.h>
#include <mfidl.h>
#include <mfreadwrite.h>
#include <wrl/client.h>
#include "Windows/HideWindowsPlatformTypes.h"
#endif

bool FOdysseyVideoInputConfig::CropPixels(FIntPoint Size,FIntRect& Rect) const
{
    Rect=FIntRect();
    if(Size.X<=0||Size.Y<=0||!Crop.bIsValid||!FMath::IsFinite(Crop.Min.X)||!FMath::IsFinite(Crop.Min.Y)
        ||!FMath::IsFinite(Crop.Max.X)||!FMath::IsFinite(Crop.Max.Y)||Crop.Min.X<0||Crop.Min.Y<0
        ||Crop.Max.X>1||Crop.Max.Y>1||Crop.Min.X>=Crop.Max.X||Crop.Min.Y>=Crop.Max.Y)return false;
    Rect=FIntRect(FMath::FloorToInt(Crop.Min.X*Size.X),FMath::FloorToInt(Crop.Min.Y*Size.Y),
        FMath::CeilToInt(Crop.Max.X*Size.X),FMath::CeilToInt(Crop.Max.Y*Size.Y));
    return Rect.Width()>=64&&Rect.Height()>=64;
}
FIntPoint FOdysseyVideoInputConfig::OutputSize(FIntPoint Size)
{
    if(Size.X<=0||Size.Y<=0)return FIntPoint::ZeroValue;
    const double Scale=FMath::Min(1.,1280./FMath::Max(Size.X,Size.Y));
    return {FMath::Max(1,FMath::RoundToInt32(Size.X*Scale)),FMath::Max(1,FMath::RoundToInt32(Size.Y*Scale))};
}
#if PLATFORM_WINDOWS
namespace OdysseyVideoInputPrivate
{
    // Friendly names and display topology are only needed for the picker.
    bool DisplayBounds(const FString& Device,FIntRect& Bounds)
    {
        DEVMODEW Mode={};Mode.dmSize=sizeof(Mode);
        if(Device.IsEmpty()||!EnumDisplaySettingsW(*Device,ENUM_CURRENT_SETTINGS,&Mode))return false;
        const int32 X=Mode.dmPosition.x,Y=Mode.dmPosition.y;
        Bounds=FIntRect(X,Y,X+int32(Mode.dmPelsWidth),Y+int32(Mode.dmPelsHeight));
        return Bounds.Width()>0&&Bounds.Height()>0;
    }
}
#endif
bool FOdysseyVideoInputConfig::Validate(FString& Error) const
{
    Error.Empty();FIntRect Rect;
    if(!CropPixels({8192,8192},Rect)){Error=TEXT("Choose a non-empty crop inside the video (0 to 1).");return false;}
    if(!FMath::IsFinite(InSeconds)||!FMath::IsFinite(OutSeconds)||InSeconds<0||OutSeconds<0
        ||InSeconds>86400||OutSeconds>86400||(OutSeconds>0&&OutSeconds<=InSeconds))
    {Error=TEXT("Scene out must follow scene in, or be zero for the end of the file (maximum 24 hours).");return false;}
    if(Kind==EOdysseyVideoInput::Display)
    {
#if PLATFORM_WINDOWS
        if(OdysseyVideoInputPrivate::DisplayBounds(DisplayDevice,Rect))return true;
#endif
        Error=TEXT("Select an available display, then Start tracking.");return false;
    }
    if(FPaths::IsRelative(File)||File.Contains(TEXT("://"))||!IFileManager::Get().FileExists(*File))
    {Error=TEXT("Choose an existing local video file.");return false;}
    return true;
}

#if PLATFORM_WINDOWS
namespace OdysseyVideoInputPrivate
{
    using Microsoft::WRL::ComPtr;
    FString MonitorName(const WCHAR* Device)
    {
        UINT32 PathCount=0,ModeCount=0;
        if(GetDisplayConfigBufferSizes(QDC_ONLY_ACTIVE_PATHS,&PathCount,&ModeCount)==ERROR_SUCCESS)
        {
            TArray<DISPLAYCONFIG_PATH_INFO> Paths;Paths.SetNumZeroed(PathCount);
            TArray<DISPLAYCONFIG_MODE_INFO> Modes;Modes.SetNumZeroed(ModeCount);
            if(QueryDisplayConfig(QDC_ONLY_ACTIVE_PATHS,&PathCount,Paths.GetData(),&ModeCount,Modes.GetData(),nullptr)==ERROR_SUCCESS)
                for(UINT32 I=0;I<PathCount;++I)
                {
                    DISPLAYCONFIG_SOURCE_DEVICE_NAME Source={};Source.header.type=DISPLAYCONFIG_DEVICE_INFO_GET_SOURCE_NAME;Source.header.size=sizeof(Source);
                    Source.header.adapterId=Paths[I].sourceInfo.adapterId;Source.header.id=Paths[I].sourceInfo.id;
                    if(DisplayConfigGetDeviceInfo(&Source.header)!=ERROR_SUCCESS||FCString::Stricmp(Source.viewGdiDeviceName,Device)!=0)continue;
                    DISPLAYCONFIG_TARGET_DEVICE_NAME Target={};Target.header.type=DISPLAYCONFIG_DEVICE_INFO_GET_TARGET_NAME;Target.header.size=sizeof(Target);
                    Target.header.adapterId=Paths[I].targetInfo.adapterId;Target.header.id=Paths[I].targetInfo.id;
                    if(DisplayConfigGetDeviceInfo(&Target.header)==ERROR_SUCCESS&&Target.monitorFriendlyDeviceName[0])return Target.monitorFriendlyDeviceName;
                }
        }
        DISPLAY_DEVICEW Monitor={};Monitor.cb=sizeof(Monitor);
        return EnumDisplayDevicesW(Device,0,&Monitor,0)&&Monitor.DeviceString[0]?FString(Monitor.DeviceString):TEXT("Display");
    }
    BOOL CALLBACK EnumDisplay(HMONITOR Monitor,HDC,LPRECT,LPARAM Context)
    {
        MONITORINFOEXW Info={};Info.cbSize=sizeof(Info);
        if(GetMonitorInfoW(Monitor,&Info))
        {
            auto Display=MakeShared<FOdysseyVideoDisplay>();Display->Device=Info.szDevice;
            Display->Name=MonitorName(Info.szDevice);
            Display->Bounds=FIntRect(Info.rcMonitor.left,Info.rcMonitor.top,Info.rcMonitor.right,Info.rcMonitor.bottom);
            Display->Label=FString::Printf(TEXT("%s | %s | %d x %d%s"),*Display->Name,*Display->Device,Display->Bounds.Width(),Display->Bounds.Height(),
                Info.dwFlags&MONITORINFOF_PRIMARY?TEXT(" | Primary"):TEXT(""));
            reinterpret_cast<TArray<TSharedPtr<FOdysseyVideoDisplay>>*>(Context)->Add(Display);
        }
        return 1;
    }
    struct FDesktopFrame
    {
        HDC Screen=nullptr,Memory=nullptr;HBITMAP Bitmap=nullptr;HGDIOBJ Previous=nullptr;void* Pixels=nullptr;
        explicit FDesktopFrame(FIntPoint Size)
        {
            Screen=GetDC(nullptr);if(!Screen)return;Memory=CreateCompatibleDC(Screen);if(!Memory)return;
            BITMAPINFO Info={};Info.bmiHeader.biSize=sizeof(BITMAPINFOHEADER);Info.bmiHeader.biWidth=Size.X;
            Info.bmiHeader.biHeight=-Size.Y;Info.bmiHeader.biPlanes=1;Info.bmiHeader.biBitCount=32;Info.bmiHeader.biCompression=BI_RGB;
            Bitmap=CreateDIBSection(Screen,&Info,DIB_RGB_COLORS,&Pixels,nullptr,0);
            if(Bitmap){Previous=SelectObject(Memory,Bitmap);if(!Previous||Previous==HGDI_ERROR)Pixels=nullptr;SetStretchBltMode(Memory,COLORONCOLOR);}
        }
        ~FDesktopFrame(){if(Previous&&Previous!=HGDI_ERROR)SelectObject(Memory,Previous);if(Bitmap)DeleteObject(Bitmap);if(Memory)DeleteDC(Memory);if(Screen)ReleaseDC(nullptr,Screen);}
    };
    bool WaitUntil(double Time,TFunctionRef<bool()> Cancelled)
    {
        while(!Cancelled()&&FPlatformTime::Seconds()<Time)FPlatformProcess::Sleep(.002f);
        return !Cancelled();
    }
    bool Display(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,TFunctionRef<void(FOdysseyVideoInputFrame&&)> Emit,FString& Error)
    {
        FIntRect Bounds(0,0,0,0);
        if(!DisplayBounds(Config.DisplayDevice,Bounds)){Error=TEXT("Display disconnected.");return false;}
        FIntRect Crop;if(!Config.CropPixels(Bounds.Size(),Crop)){Error=TEXT("Display crop is too small (minimum 64 x 64).");return false;}
        const FIntPoint Size=FOdysseyVideoInputConfig::OutputSize(Crop.Size());
        FDesktopFrame Capture(Size);
        if(!Capture.Pixels||!Capture.Memory){Error=TEXT("Windows could not open the selected display for capture.");return false;}
        double Next=FPlatformTime::Seconds(),Start=Next,Check=Start+1;
        while(WaitUntil(Next,Cancelled))
        {
            const double Now=FPlatformTime::Seconds();
            if(Now>=Check)
            {
                FIntRect Current;
                if(!DisplayBounds(Config.DisplayDevice,Current)||Current!=Bounds){Error=TEXT("Display disconnected or its layout changed. Reselect the display.");return false;}Check=Now+1;
            }
            if(!StretchBlt(Capture.Memory,0,0,Size.X,Size.Y,Capture.Screen,Bounds.Min.X+Crop.Min.X,Bounds.Min.Y+Crop.Min.Y,Crop.Width(),Crop.Height(),SRCCOPY|CAPTUREBLT))
            {Error=TEXT("Display capture failed.");return false;}
            GdiFlush();
            FOdysseyVideoInputFrame Result;Result.Size=Size;Result.SourceSeconds=Now-Start;Result.BGRA.SetNumUninitialized(Size.X*Size.Y*4);
            FMemory::Memcpy(Result.BGRA.GetData(),Capture.Pixels,Result.BGRA.Num());
            for(int32 I=3;I<Result.BGRA.Num();I+=4)Result.BGRA[I]=255;
            Emit(MoveTemp(Result));Next=FMath::Max(Next+1./30.,FPlatformTime::Seconds());
        }
        return true;
    }
    struct FMediaLifetime
    {
        HRESULT Com=CoInitializeEx(nullptr,COINIT_MULTITHREADED);
        HRESULT Media=FAILED(Com)&&Com!=RPC_E_CHANGED_MODE?Com:MFStartup(MF_VERSION,MFSTARTUP_LITE);
        ~FMediaLifetime(){if(SUCCEEDED(Media))MFShutdown();if(SUCCEEDED(Com))CoUninitialize();}
    };
    bool File(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,TFunctionRef<void(FOdysseyVideoInputFrame&&)> Emit,FString& Error)
    {
        FMediaLifetime Lifetime;HRESULT HR=Lifetime.Media;
        // Compare scene bounds in Media Foundation's integer 100 ns clock. Comparing
        // converted doubles under /fp:fast can exclude the in frame and include the out frame.
        const int64 InTime=FMath::RoundToInt64(Config.InSeconds*10000000.);
        const int64 OutTime=FMath::RoundToInt64(Config.OutSeconds*10000000.);
        ComPtr<IMFAttributes> Attributes;ComPtr<IMFSourceReader> Reader;ComPtr<IMFMediaType> Type;
        if(SUCCEEDED(HR))HR=MFCreateAttributes(&Attributes,2);
        if(SUCCEEDED(HR))HR=Attributes->SetUINT32(MF_SOURCE_READER_ENABLE_VIDEO_PROCESSING,1);
        if(SUCCEEDED(HR))HR=MFCreateSourceReaderFromURL(*Config.File,Attributes.Get(),&Reader);
        if(SUCCEEDED(HR))HR=Reader->SetStreamSelection(MF_SOURCE_READER_ALL_STREAMS,0);
        if(SUCCEEDED(HR))HR=Reader->SetStreamSelection(MF_SOURCE_READER_FIRST_VIDEO_STREAM,1);
        if(SUCCEEDED(HR))HR=MFCreateMediaType(&Type);
        if(SUCCEEDED(HR))HR=Type->SetGUID(MF_MT_MAJOR_TYPE,MFMediaType_Video);
        if(SUCCEEDED(HR))HR=Type->SetGUID(MF_MT_SUBTYPE,MFVideoFormat_RGB32);
        if(SUCCEEDED(HR))HR=Reader->SetCurrentMediaType(MF_SOURCE_READER_FIRST_VIDEO_STREAM,nullptr,Type.Get());
        if(SUCCEEDED(HR)&&Config.InSeconds>0)
        {
            PROPVARIANT Position={};Position.vt=VT_I8;Position.hVal.QuadPart=InTime;
            HR=Reader->SetCurrentPosition(GUID_NULL,Position);
        }
        if(FAILED(HR)){Error=FString::Printf(TEXT("Cannot decode local video (Windows error 0x%08x). Try an MP4/H.264 file."),uint32(HR));return false;}
        double Start=0;bool Any=false;
        while(!Cancelled())
        {
            ComPtr<IMFSample> Sample;DWORD Flags=0;LONGLONG Timestamp=0;
            HR=Reader->ReadSample(MF_SOURCE_READER_FIRST_VIDEO_STREAM,0,nullptr,&Flags,&Timestamp,&Sample);
            if(FAILED(HR)||(Flags&MF_SOURCE_READERF_ERROR)){Error=TEXT("Local video decoding failed.");return false;}
            if(Flags&MF_SOURCE_READERF_ENDOFSTREAM)break;
            if(!Sample)continue;
            const double Seconds=Timestamp/10000000.;
            if(Timestamp<InTime)continue;
            if(Config.OutSeconds>0&&Timestamp>=OutTime)break;
            if(!Any){Start=FPlatformTime::Seconds()-(Seconds-Config.InSeconds);Any=true;}
            if(!WaitUntil(Start+Seconds-Config.InSeconds,Cancelled))break;
            ComPtr<IMFMediaType> Current;UINT32 Width=0,Height=0;
            HR=Reader->GetCurrentMediaType(MF_SOURCE_READER_FIRST_VIDEO_STREAM,&Current);
            if(SUCCEEDED(HR))HR=MFGetAttributeSize(Current.Get(),MF_MT_FRAME_SIZE,&Width,&Height);
            FIntRect Crop;
            if(FAILED(HR)||Width>8192||Height>8192||!Config.CropPixels({int32(Width),int32(Height)},Crop))
            {Error=TEXT("Unsupported video dimensions or crop; maximum input is 8192 pixels per side, minimum crop 64 x 64.");return false;}
            ComPtr<IMFMediaBuffer> Buffer;ComPtr<IMF2DBuffer> Buffer2D;
            HR=Sample->ConvertToContiguousBuffer(&Buffer);if(SUCCEEDED(HR))Buffer.As(&Buffer2D);
            BYTE* Bytes=nullptr;LONG Stride=0;DWORD Length=0;bool Locked2D=false;
            if(Buffer2D){HR=Buffer2D->Lock2D(&Bytes,&Stride);Locked2D=SUCCEEDED(HR);}
            if(!Locked2D&&Buffer)
            {
                HR=Buffer->Lock(&Bytes,nullptr,&Length);Stride=static_cast<LONG>(MFGetAttributeUINT32(Current.Get(),MF_MT_DEFAULT_STRIDE,Width*4));
                if(SUCCEEDED(HR)&&(Stride==MIN_int32||int64(FMath::Abs(Stride))*Height>Length||FMath::Abs(Stride)<int32(Width*4)))
                {Buffer->Unlock();Error=TEXT("Invalid decoded video buffer.");return false;}
                if(SUCCEEDED(HR)&&Stride<0)Bytes+=int64(-Stride)*(Height-1);
            }
            if(FAILED(HR)||!Bytes){Error=TEXT("Could not read decoded video pixels.");return false;}
            FOdysseyVideoInputFrame Result;Result.Size=FOdysseyVideoInputConfig::OutputSize(Crop.Size());Result.SourceSeconds=Seconds;
            UINT32 RateN=30,RateD=1;if(SUCCEEDED(MFGetAttributeRatio(Current.Get(),MF_MT_FRAME_RATE,&RateN,&RateD))&&RateN&&RateD)Result.Rate=FFrameRate(RateN,RateD);
            Result.BGRA.SetNumUninitialized(Result.Size.X*Result.Size.Y*4);
            for(int32 Y=0;Y<Result.Size.Y;++Y)
            {
                const BYTE* Row=Bytes+int64(Crop.Min.Y+Y*Crop.Height()/Result.Size.Y)*Stride;
                for(int32 X=0;X<Result.Size.X;++X)
                {
                    uint8* Pixel=Result.BGRA.GetData()+4*(Y*Result.Size.X+X);
                    FMemory::Memcpy(Pixel,Row+4*(Crop.Min.X+X*Crop.Width()/Result.Size.X),4);Pixel[3]=255;
                }
            }
            if(Locked2D)Buffer2D->Unlock2D();else Buffer->Unlock();
            Emit(MoveTemp(Result));
        }
        if(!Any&&!Cancelled()){Error=TEXT("No video frames in the selected scene range.");return false;}
        return true;
    }
}
#endif

TArray<TSharedPtr<FOdysseyVideoDisplay>> FOdysseyVideoInput::Displays()
{
    TArray<TSharedPtr<FOdysseyVideoDisplay>> Result;
#if PLATFORM_WINDOWS
    EnumDisplayMonitors(nullptr,nullptr,OdysseyVideoInputPrivate::EnumDisplay,reinterpret_cast<LPARAM>(&Result));
#endif
    return Result;
}
bool FOdysseyVideoInput::Run(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,TFunctionRef<void(FOdysseyVideoInputFrame&&)> Frame,FString& Error)
{
    if(!Config.Validate(Error))return false;
    if(Config.Kind==EOdysseyVideoInput::File&&OdysseyVideoCodec::Available())return OdysseyVideoCodec::Decode(Config,Cancelled,Frame,Error);
#if PLATFORM_WINDOWS
    return Config.Kind==EOdysseyVideoInput::Display?OdysseyVideoInputPrivate::Display(Config,Cancelled,Frame,Error):OdysseyVideoInputPrivate::File(Config,Cancelled,Frame,Error);
#else
    Error=TEXT("Display and local-video capture currently require Windows.");return false;
#endif
}
bool FOdysseyVideoInput::Probe(const FString& File,FOdysseyVideoInfo& Info,FString& Error,TFunctionRef<bool()> Cancelled)
{
    return OdysseyVideoCodec::Probe(File,Info,Error,Cancelled);
}
