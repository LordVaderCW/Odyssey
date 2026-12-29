// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
#include "Styling/SlateColor.h"
class SWidget;

/** Original supplied artwork with alpha-aware mip filtering for compact UI sizes. */
namespace OdysseyDNAIcons
{
    void Initialize();
    void Shutdown();
    TSharedRef<SWidget> Content(const FName& Name);
    /** SDK wordmark at its original aspect ratio, owned by the registered Slate style. */
    TSharedRef<SWidget> SdkLogo(float Height=36.f);
    /** DNA wordmark at its original aspect ratio. */
    TSharedRef<SWidget> DnaLogo(float Height=36.f);
    TSharedRef<SWidget> ExpandCollapse(TAttribute<bool> Expanded);
    FSlateColor StateColor(bool Active);
}
