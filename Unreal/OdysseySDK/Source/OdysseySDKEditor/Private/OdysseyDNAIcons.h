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
    FSlateColor StateColor(bool Active);
}
