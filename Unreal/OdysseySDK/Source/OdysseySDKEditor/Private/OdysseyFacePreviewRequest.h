// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "CoreMinimal.h"

/** Bounded desktop request consumed by the module ticker, independent of viewport/tab lifetime. */
namespace OdysseyFacePreviewRequest
{
    bool IsOpenRequest(const FString& Json);
    /** Removes a request before invoking OpenTab; malformed requests never open a tab. */
    bool Consume(const FString& FrameFile,TFunctionRef<void()> OpenTab);
}
