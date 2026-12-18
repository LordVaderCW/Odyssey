// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
#include "OdysseyFacePoseLibrary.h"

/** Expression-only transport; incoming desktop speech keeps its independent playhead. */
class SOdysseyFacePoseTransport : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseyFacePoseTransport) : _ShowSubtitles(true) {}
        SLATE_ATTRIBUTE(bool, ShowSubtitles)
        SLATE_EVENT(FSimpleDelegate, OnToggleSubtitles)
    SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseyFacePoseLibrary> Library,TFunction<double()> SpeechSeconds,FSimpleDelegate Changed);
private:
    TSharedPtr<FOdysseyFacePoseLibrary> Model;
    TFunction<double()> Seconds;
    FSimpleDelegate OnChanged;
    bool ResumeAfterScrub=false;
};
