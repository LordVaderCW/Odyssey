// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#include "OdysseyFacePlaybackPolicy.h"
#include "Editor/EditorPerformanceSettings.h"
#include "Editor.h"
#include "Engine/Engine.h"
#include "Application/ThrottleManager.h"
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
        // Slate normally suppresses editor viewport work while a mouse button is
        // held on a control. Both speech and pose playback must keep rendering
        // through buttons, sliders, popup menus and splitter drags.
        FSlateThrottleManager::Get().DisableThrottle(true);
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
        FSlateThrottleManager::Get().DisableThrottle(false);
        GetMutableDefault<UEditorPerformanceSettings>()->bThrottleCPUWhenNotForeground=PreviousThrottle;
        if(GEngine)GEngine->SetMaxFPS(PreviousMaxFPS);
        if(GEditor)GEditor->ShouldDisableCPUThrottlingDelegates.RemoveAll([](const UEditorEngine::FShouldDisableCPUThrottling& Delegate){return Delegate.GetHandle()==ThrottleDelegate;});
        ThrottleDelegate.Reset();
    }
}

void FOdysseyFacePlaybackPolicy::SetFrameRate(int FPS){if(GEngine&&(FPS==30||FPS==60))GEngine->SetMaxFPS(FPS);}
