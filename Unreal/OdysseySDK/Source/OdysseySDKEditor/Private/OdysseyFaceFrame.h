// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"
/** Validated snapshot of facial controls; timing is recording-relative double seconds. */
struct FOdysseyFaceFrame
{
    FString Session;
    double Sequence=0, Seconds=0;
    bool Active=false;
    TMap<FName,float> Curves;
    /** Rejects oversized, malformed or unsupported frames without changing Out. */
    static bool Parse(const FString& Json,FOdysseyFaceFrame& Out);
};
