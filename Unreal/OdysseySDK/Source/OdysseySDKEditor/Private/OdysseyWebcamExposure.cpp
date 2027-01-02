// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyWebcamSource.h"

#if PLATFORM_WINDOWS
#include "Windows/AllowWindowsPlatformTypes.h"
#include "Windows/WindowsHWrapper.h"
#include <dshow.h>
#include <wrl/client.h>
#include "Windows/HideWindowsPlatformTypes.h"

namespace OdysseyExposure
{
    using Microsoft::WRL::ComPtr;

    // WMF and DirectShow can use different interface GUIDs for the same PnP instance.
    // Never match on friendly name or camera index. Identical cameras may be attached.
    FString Instance(FString Path)
    {
        Path.RemoveFromStart(TEXT("vidcap://"));
        Path.RemoveFromStart(TEXT("@device:pnp:"));
        int32 Guid=Path.Find(TEXT("#{"));
        return Guid>0?Path.Left(Guid):FString();
    }

    ComPtr<IAMCameraControl> FindControl(const FString& URL)
    {
        const FString Target=Instance(URL);
        ComPtr<ICreateDevEnum> Devices;
        ComPtr<IEnumMoniker> List;
        ComPtr<IBindCtx> Context;
        if(Target.IsEmpty()||FAILED(CreateBindCtx(0,&Context))
            ||FAILED(CoCreateInstance(CLSID_SystemDeviceEnum,nullptr,CLSCTX_INPROC_SERVER,IID_PPV_ARGS(&Devices)))
            ||Devices->CreateClassEnumerator(CLSID_VideoInputDeviceCategory,&List,0)!=S_OK)return {};
        ComPtr<IMoniker> Item;
        while(List->Next(1,Item.ReleaseAndGetAddressOf(),nullptr)==S_OK)
        {
            LPOLESTR Name=nullptr;
            if(FAILED(Item->GetDisplayName(Context.Get(),nullptr,&Name)))continue;
            const FString Candidate=Instance(Name);
            CoTaskMemFree(Name);
            if(!Target.Equals(Candidate,ESearchCase::IgnoreCase))continue;
            ComPtr<IBaseFilter> Filter;
            ComPtr<IAMCameraControl> Control;
            if(SUCCEEDED(Item->BindToObject(Context.Get(),nullptr,IID_PPV_ARGS(&Filter))))Filter.As(&Control);
            return Control;
        }
        return {};
    }
}
#endif

bool FOdysseyWebcamSource::ApplyExposure()
{
    if(!RestoreExposure())return false;
    if(Exposure==0)return true;
    if(!Device||(Exposure!=-6&&Exposure!=-7))return false;
#if PLATFORM_WINDOWS
    auto Control=OdysseyExposure::FindControl(Device->URL);
    long Low,High,Step,DefaultValue,Capabilities,Value,Mode;
    if(!Control||FAILED(Control->GetRange(CameraControl_Exposure,&Low,&High,&Step,&DefaultValue,&Capabilities))
        ||!(Capabilities&CameraControl_Flags_Manual)||Exposure<Low||Exposure>High||Step<=0||(Exposure-Low)%Step
        ||FAILED(Control->Get(CameraControl_Exposure,&Value,&Mode))
        ||(Mode!=CameraControl_Flags_Manual&&Mode!=CameraControl_Flags_Auto))return false;
    if(Mode==CameraControl_Flags_Manual&&Value==Exposure)return true;
    SavedExposure=Value;SavedMode=Mode;ExposureURL=Device->URL;
    if(FAILED(Control->Set(CameraControl_Exposure,Exposure,CameraControl_Flags_Manual))
        ||FAILED(Control->Get(CameraControl_Exposure,&Value,&Mode))||Value!=Exposure||Mode!=CameraControl_Flags_Manual)
    {
        Control.Reset();
        RestoreExposure();
        return false;
    }
    UE_LOG(LogTemp,Display,TEXT("Odyssey capture exposure %d (previous %d, mode %d)"),Exposure,SavedExposure,SavedMode);
    return true;
#else
    return false;
#endif
}

bool FOdysseyWebcamSource::RestoreExposure()
{
    if(ExposureURL.IsEmpty())return true;
#if PLATFORM_WINDOWS
    auto Control=OdysseyExposure::FindControl(ExposureURL);
    long Value,Mode;
    if(Control&&SUCCEEDED(Control->Set(CameraControl_Exposure,SavedExposure,SavedMode))
        &&SUCCEEDED(Control->Get(CameraControl_Exposure,&Value,&Mode))&&Mode==SavedMode
        &&(Mode==CameraControl_Flags_Auto||Value==SavedExposure))
    {
        ExposureURL.Reset();
        UE_LOG(LogTemp,Display,TEXT("Odyssey capture exposure restored %d (mode %d)"),SavedExposure,SavedMode);
        return true;
    }
#endif
    UE_LOG(LogTemp,Warning,TEXT("Odyssey capture could not restore exposure. Reconnect the camera and check its settings."));
    return false;
}
