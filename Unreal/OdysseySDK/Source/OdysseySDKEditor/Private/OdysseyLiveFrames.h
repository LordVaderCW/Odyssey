// Copyright (C) 2027 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "HAL/PlatformMemory.h"

// Session-local, one writer per slot. Each slot contains a 32-bit generation,
// a UTF-16 code unit count and the payload. Odd generations are in progress.
// Keep the two aligned offsets in sync with FacePreviewBridge.cpp.
class FOdysseyLiveFrames
{
    static constexpr int32 FrameLimit=262144, FeedbackLimit=65536;
    static constexpr int32 ReturnOffset=64+2*FrameLimit, Size=ReturnOffset+64+2*FeedbackLimit;
    FPlatformMemory::FSharedMemoryRegion* Region=nullptr;
    int32 LastRead=0;
    FString Session;
public:
    ~FOdysseyLiveFrames(){Reset();}
    void Reset()
    {
        if(Region)FPlatformMemory::UnmapNamedSharedMemoryRegion(Region);
        Region=nullptr;Session.Reset();LastRead=0;
    }
    bool Active() const{return Region!=nullptr;}
    void Connect(const FString& Id)
    {
        if(Session==Id)return;
        Reset();Session=Id;
        FGuid Guid;
        if(FGuid::ParseExact(Id,EGuidFormats::Digits,Guid))
            Region=FPlatformMemory::MapNamedSharedMemoryRegion(Guid.ToString(EGuidFormats::DigitsWithHyphensInBraces),false,
                FPlatformMemory::ESharedMemoryAccess::Read|FPlatformMemory::ESharedMemoryAccess::Write,Size);
    }
    bool Read(FString& Json)
    {
        if(!Region)return false;
        auto* Header=static_cast<int32*>(Region->GetAddress());
        const int32 Before=FPlatformAtomics::InterlockedCompareExchange(Header,0,0);
        if(!Before||(Before&1)||Before==LastRead)return false;
        const int32 Length=Header[1];
        if(Length<1||Length>FrameLimit)return false;
        FString Copy(Length,reinterpret_cast<const TCHAR*>(Header+2));
        if(FPlatformAtomics::InterlockedCompareExchange(Header,0,0)!=Before)return false;
        LastRead=Before;Json=MoveTemp(Copy);return true;
    }
    void Publish(const FString& Json)
    {
        if(!Region||Json.Len()>FeedbackLimit)return;
        auto* Header=reinterpret_cast<int32*>(static_cast<uint8*>(Region->GetAddress())+ReturnOffset);
        const int32 Next=(FPlatformAtomics::InterlockedCompareExchange(Header,0,0)&0x3ffffffe)+2;
        FPlatformAtomics::InterlockedExchange(Header,Next-1);
        Header[1]=Json.Len();
        FMemory::Memcpy(Header+2,*Json,Json.Len()*sizeof(TCHAR));
        FPlatformAtomics::InterlockedExchange(Header,Next);
    }
};
