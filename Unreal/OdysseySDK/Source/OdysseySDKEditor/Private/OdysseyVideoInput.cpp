// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyVideoInput.h"
#include "OdysseyVideoCodec.h"
#include "HAL/FileManager.h"
#include "HAL/PlatformProcess.h"
#include "Misc/Paths.h"

#if PLATFORM_WINDOWS
#include "Windows/AllowWindowsPlatformTypes.h"
#include "Windows/WindowsHWrapper.h"
#include <d3d11.h>
#include <dxgi1_2.h>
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
FIntPoint FOdysseyVideoInputConfig::OutputSize(FIntPoint Size,int32 LongEdge)
{
    if(Size.X<=0||Size.Y<=0)return FIntPoint::ZeroValue;
    const double Scale=FMath::Min(1.,double(LongEdge)/FMath::Max(Size.X,Size.Y));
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
    // A dedicated device keeps readback off Unreal's render thread. Never acquire
    // a neighbouring output if the selected display is removed or reconfigured.
    struct FDesktopDuplication
    {
        Microsoft::WRL::ComPtr<ID3D11Device> Device;
        Microsoft::WRL::ComPtr<ID3D11DeviceContext> Context;
        Microsoft::WRL::ComPtr<IDXGIOutputDuplication> Output;
        Microsoft::WRL::ComPtr<ID3D11Texture2D> Readback;
        TArray<int32> Columns,Rows;
        TArray<uint8> LastImage;
        D3D11_BOX Box{};

        bool Open(const FString& Name,const FIntRect& Bounds,const FIntRect& Crop,FIntPoint Size)
        {
            using Microsoft::WRL::ComPtr;
            ComPtr<IDXGIFactory1> Factory;
            if(FAILED(CreateDXGIFactory1(IID_PPV_ARGS(&Factory))))return false;
            ComPtr<IDXGIAdapter1> Adapter;
            for(UINT A=0;Factory->EnumAdapters1(A,Adapter.ReleaseAndGetAddressOf())==S_OK;++A)
            {
                ComPtr<IDXGIOutput> Display;
                for(UINT I=0;Adapter->EnumOutputs(I,Display.ReleaseAndGetAddressOf())==S_OK;++I)
                {
                    DXGI_OUTPUT_DESC Desc{};
                    if(FAILED(Display->GetDesc(&Desc))||!Desc.AttachedToDesktop||Name!=Desc.DeviceName)continue;
                    const RECT& R=Desc.DesktopCoordinates;
                    if(Desc.Rotation!=DXGI_MODE_ROTATION_IDENTITY||FIntRect(R.left,R.top,R.right,R.bottom)!=Bounds)return false;
                    ComPtr<IDXGIOutput1> Extended;
                    if(FAILED(Display.As(&Extended))||FAILED(D3D11CreateDevice(Adapter.Get(),D3D_DRIVER_TYPE_UNKNOWN,nullptr,
                        D3D11_CREATE_DEVICE_BGRA_SUPPORT,nullptr,0,D3D11_SDK_VERSION,&Device,nullptr,&Context))
                        ||FAILED(Extended->DuplicateOutput(Device.Get(),&Output)))return false;
                    D3D11_TEXTURE2D_DESC Texture{};
                    Texture.Width=Crop.Width();Texture.Height=Crop.Height();Texture.MipLevels=Texture.ArraySize=1;
                    Texture.Format=DXGI_FORMAT_B8G8R8A8_UNORM;Texture.SampleDesc.Count=1;
                    Texture.Usage=D3D11_USAGE_STAGING;Texture.CPUAccessFlags=D3D11_CPU_ACCESS_READ;
                    if(FAILED(Device->CreateTexture2D(&Texture,nullptr,&Readback)))return false;
                    Box={UINT(Crop.Min.X),UINT(Crop.Min.Y),0,UINT(Crop.Max.X),UINT(Crop.Max.Y),1};
                    for(int32 X=0;X<Size.X;++X)Columns.Add((2*X+1)*Crop.Width()/(2*Size.X));
                    for(int32 Y=0;Y<Size.Y;++Y)Rows.Add((2*Y+1)*Crop.Height()/(2*Size.Y));
                    return true;
                }
            }
            return false;
        }

        bool Read(TArray<uint8>& Pixels)
        {
            DXGI_OUTDUPL_FRAME_INFO Info{};
            Microsoft::WRL::ComPtr<IDXGIResource> Resource;
            const HRESULT Result=Output->AcquireNextFrame(4,&Info,&Resource);
            // A static desktop produces no new frame. Keep the current face live.
            if(Result==DXGI_ERROR_WAIT_TIMEOUT){Pixels=LastImage;return true;}
            if(FAILED(Result))return false;
            Microsoft::WRL::ComPtr<ID3D11Texture2D> Image;
            const bool Valid=Resource&&SUCCEEDED(Resource.As(&Image));
            if(Valid)Context->CopySubresourceRegion(Readback.Get(),0,0,0,0,Image.Get(),0,&Box);
            if(FAILED(Output->ReleaseFrame())||!Valid)return false;
            D3D11_MAPPED_SUBRESOURCE Data{};
            if(FAILED(Context->Map(Readback.Get(),0,D3D11_MAP_READ,0,&Data)))return false;
            LastImage.SetNumUninitialized(Columns.Num()*Rows.Num()*4);
            uint8* Dest=LastImage.GetData();
            for(int32 Y:Rows)
            {
                const uint8* Row=static_cast<const uint8*>(Data.pData)+Y*Data.RowPitch;
                for(int32 X:Columns){FMemory::Memcpy(Dest,Row+4*X,4);Dest[3]=255;Dest+=4;}
            }
            Context->Unmap(Readback.Get(),0);
            Pixels=LastImage;
            return true;
        }
    };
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
        const FIntPoint Size=FOdysseyVideoInputConfig::OutputSize(Crop.Size(),720);
        auto Fast=MakeUnique<FDesktopDuplication>();
        if(!Fast->Open(Config.DisplayDevice,Bounds,Crop,Size))Fast.Reset();
        TUniquePtr<FDesktopFrame> Fallback;
        UE_LOG(LogTemp,Display,TEXT("Odyssey desktop capture %s, %d x %d"),Fast?TEXT("DXGI"):TEXT("GDI"),Size.X,Size.Y);
        constexpr double Interval=1./24.;
        double Next=FPlatformTime::Seconds(),Start=Next,Check=Start+1;
        while(WaitUntil(Next,Cancelled))
        {
            const double Now=FPlatformTime::Seconds();
            if(Now>=Check)
            {
                FIntRect Current;
                if(!DisplayBounds(Config.DisplayDevice,Current)||Current!=Bounds){Error=TEXT("Display disconnected or its layout changed. Reselect the display.");return false;}Check=Now+1;
            }
            FOdysseyVideoInputFrame Result;Result.Size=Size;Result.SourceSeconds=Now-Start;Result.Rate=FFrameRate(24,1);
            if(Fast&&!Fast->Read(Result.BGRA))
            {
                Fast.Reset();
                UE_LOG(LogTemp,Display,TEXT("Odyssey desktop duplication unavailable, switching to GDI"));
            }
            if(!Fast)
            {
                if(!Fallback)Fallback=MakeUnique<FDesktopFrame>(Size);
                auto& Capture=*Fallback;
                FIntRect Current;
                if(!Capture.Pixels||!DisplayBounds(Config.DisplayDevice,Current)||Current!=Bounds||
                    !StretchBlt(Capture.Memory,0,0,Size.X,Size.Y,Capture.Screen,Bounds.Min.X+Crop.Min.X,Bounds.Min.Y+Crop.Min.Y,Crop.Width(),Crop.Height(),SRCCOPY|CAPTUREBLT))
                {Error=TEXT("Display capture failed. Reselect the display.");return false;}
                GdiFlush();
                Result.BGRA.SetNumUninitialized(Size.X*Size.Y*4);
                FMemory::Memcpy(Result.BGRA.GetData(),Capture.Pixels,Result.BGRA.Num());
                for(int32 I=3;I<Result.BGRA.Num();I+=4)Result.BGRA[I]=255;
            }
            if(!Result.BGRA.IsEmpty())Emit(MoveTemp(Result));
            Next=FMath::Max(Next+Interval,FPlatformTime::Seconds());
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
