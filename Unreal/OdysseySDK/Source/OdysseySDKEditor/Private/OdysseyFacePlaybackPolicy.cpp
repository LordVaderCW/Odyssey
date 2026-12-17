// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacePlaybackPolicy.h"
#include "Editor/EditorPerformanceSettings.h"
#include "Editor.h"
#include "Engine/Engine.h"
namespace
{
    int32 OpenPreviews=0;
    float PreviousMaxFPS=0;
    bool PreviousThrottle=true;
    FDelegateHandle ThrottleDelegate;
}
FOdysseyFacePlaybackPolicy::FOdysseyFacePlaybackPolicy()
{
    check(IsInGameThread());
    if(OpenPreviews++==0)
    {
        auto* Settings=GetMutableDefault<UEditorPerformanceSettings>();
        PreviousThrottle=Settings->bThrottleCPUWhenNotForeground;
        if(GEngine){PreviousMaxFPS=GEngine->GetMaxFPS();GEngine->SetMaxFPS(60);}
        // UE 5.6 also disables viewport realtime directly from this setting.
        Settings->bThrottleCPUWhenNotForeground=false;
        if(GEditor)
        {
            auto Delegate=UEditorEngine::FShouldDisableCPUThrottling::CreateLambda([]{return true;});
            ThrottleDelegate=Delegate.GetHandle();GEditor->ShouldDisableCPUThrottlingDelegates.Add(Delegate);
        }
    }
}
FOdysseyFacePlaybackPolicy::~FOdysseyFacePlaybackPolicy()
{
    check(IsInGameThread());
    if(--OpenPreviews==0)
    {
        GetMutableDefault<UEditorPerformanceSettings>()->bThrottleCPUWhenNotForeground=PreviousThrottle;
        if(GEngine)GEngine->SetMaxFPS(PreviousMaxFPS);
        if(GEditor)GEditor->ShouldDisableCPUThrottlingDelegates.RemoveAll([](const UEditorEngine::FShouldDisableCPUThrottling& Delegate){return Delegate.GetHandle()==ThrottleDelegate;});
        ThrottleDelegate.Reset();
    }
}

void FOdysseyFacePlaybackPolicy::SetFrameRate(int FPS){if(GEngine&&(FPS==30||FPS==60))GEngine->SetMaxFPS(FPS);}
