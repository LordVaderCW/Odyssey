// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once

#include "Containers/Ticker.h"
#include "MetaHumanLocalLiveLinkSubject.h"
#include "UObject/StrongObjectPtr.h"

// UE 5.6 joins its processing thread in the local subject's base destructor.
// By then ExtractPipelineData is pure virtual and the video members are gone.
// Keep the concrete subject AND its settings alive through Run (including
// analytics), even when Live Link removes it outside our Stop button.
template<class VideoSubject>
class TOdysseyCaptureSubject : public VideoSubject
{
public:
    using VideoSubject::VideoSubject;

    uint32 Run() override
    {
        const uint32 Result=Stopping.Load()?0:VideoSubject::Run();
        Finished.Store(true);
        return Result;
    }

    void Stop() override
    {
        Stopping.Store(true);
        VideoSubject::Stop();
    }

    // Called on the game thread only, outside the Live Link collection lock.
    // During editor exit there may not be another ticker pass to release us.
    void DrainForExit()
    {
        while(!Finished.Load())
        {
            FMetaHumanLocalLiveLinkSubject::Stop();
            FPlatformProcess::Sleep(.001f);
        }
        if(auto Pin=Lifetime.Pin())Pin->Worker.Reset();
    }

    template<class Subject>
    static TSharedPtr<FMetaHumanLocalLiveLinkSubject> Protect(TSharedPtr<Subject> Instance,
        UMetaHumanLocalLiveLinkSubjectSettings* Settings)
    {
        auto Pin=MakeShared<FLifetime>();
        Pin->Worker=Instance;
        Pin->Settings.Reset(Settings);
        Instance->Lifetime=Pin;
        FTSTicker::GetCoreTicker().AddTicker(FTickerDelegate::CreateLambda(
            [Pin](float)
            {
                auto& Worker=Pin->Worker;
                if(!Worker||Worker->Finished.Load())return false;
                // A Stop racing the worker's initialization can precede Pipeline.Run.
                // Retry cancellation without joining the solver under Live Link's lock.
                if(Worker->Stopping.Load())Worker->FMetaHumanLocalLiveLinkSubject::Stop();
                return true;
            }));
        return Instance;
    }
private:
    struct FLifetime
    {
        TStrongObjectPtr<UMetaHumanLocalLiveLinkSubjectSettings> Settings;
        TSharedPtr<TOdysseyCaptureSubject> Worker;
    };
    TWeakPtr<FLifetime> Lifetime;
    TAtomic<bool> Stopping{false},Finished{false};
};
