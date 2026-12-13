// Copyright (C) 2026 LordVaderCW. SPDX-License-Identifier: GPL-3.0-only
#pragma once
#include "Commandlets/Commandlet.h"
#include "OdysseyImportFaceCommandlet.generated.h"
/** Converts standard CurveTable CSV and WAV into native Unreal assets in the target project. */
UCLASS()
class UOdysseyImportFaceCommandlet : public UCommandlet
{
    GENERATED_BODY()
public:
    UOdysseyImportFaceCommandlet();
    virtual int32 Main(const FString& Params) override;
};
