// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Widgets/SCompoundWidget.h"
#include "OdysseySpeechBlend.h"
/** Native sidebar controls for the speech transition layer, before expression blending. */
class SOdysseySpeechBlend : public SCompoundWidget
{
public:
    SLATE_BEGIN_ARGS(SOdysseySpeechBlend){} SLATE_END_ARGS()
    void Construct(const FArguments&,TSharedRef<FOdysseySpeechBlend> Model,FSimpleDelegate Changed,FSimpleDelegate Save);
    TSharedRef<SWidget> BlendingControls();
private:
    TSharedPtr<FOdysseySpeechBlend> Settings;
    FSimpleDelegate OnChanged,OnSave;
    TArray<TSharedPtr<FString>> Shapes;
    TSharedRef<SWidget> Number(const TCHAR* Label,float FOdysseySpeechBlend::*Member,float Max);
};
