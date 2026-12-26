// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "OdysseyVideoInput.h"
namespace OdysseyVideoCodec
{
    FString Tool(const TCHAR* Name);
    bool Available();
    bool Probe(const FString& File,FOdysseyVideoInfo& Info,FString& Error,TFunctionRef<bool()> Cancelled);
    bool Decode(const FOdysseyVideoInputConfig& Config,TFunctionRef<bool()> Cancelled,TFunctionRef<void(FOdysseyVideoInputFrame&&)> Emit,FString& Error);
}
