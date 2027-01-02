// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "OdysseyVideoInput.h"
#include "UObject/StrongObjectPtr.h"

class UAudioComponent;
class USoundWaveProcedural;
namespace OdysseyVideoCodec
{
    struct FProcess;
    class FAudioPlayback
    {
    public:
        FAudioPlayback();
        bool Start(const FOdysseyVideoInputConfig& Config,const FOdysseyVideoInfo& Info);
        ~FAudioPlayback();
        void Tick(bool HasVideoFrame);
        void Mute(bool Muted);
        bool Playing() const;
        FString Status;
    private:
        TSharedPtr<FProcess> Decoder;
        TStrongObjectPtr<USoundWaveProcedural> Wave;
        TStrongObjectPtr<UAudioComponent> Player;
        TSharedPtr<TAtomic<double>> Clock;
        int64 Queued=0,Consumed=0;
        double LastProgress=0;
        bool Started=false;
    };
    FString Tool(const TCHAR* Name);
    bool Available();
    bool Probe(const FString& File,FOdysseyVideoInfo& Info,FString& Error,TFunctionRef<bool()> Cancelled);
    bool Decode(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,TFunctionRef<void(FOdysseyVideoInputFrame&&)> Emit,FString& Error);
}
