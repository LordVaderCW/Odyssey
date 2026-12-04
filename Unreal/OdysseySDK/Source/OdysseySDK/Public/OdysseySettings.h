// Odyssey Unreal adapter: OdysseySettings.h
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#pragma once
#include "CoreMinimal.h"
#include "Engine/DeveloperSettings.h"
#include "Engine/EngineTypes.h"
#include "OdysseySettings.generated.h"

UCLASS(Config = Engine, DefaultConfig, meta = (DisplayName = "Odyssey SDK"))
class ODYSSEYSDK_API UOdysseySettings : public UDeveloperSettings
{
    GENERATED_BODY()
public:
    // Empty uses the bundled host. Changes apply after Disconnect.
    UPROPERTY(Config, EditAnywhere, Category = "Connection", meta = (FilePathFilter = "exe"))
    FFilePath TerminalExecutable;
    UPROPERTY(Config, EditAnywhere, Category = "Connection", meta = (ClampMin = "1", ClampMax = "600", Units = "s"))
    float CommandTimeoutSeconds = 60.0f;
    UPROPERTY(Config, EditAnywhere, Category = "Games") FDirectoryPath KotORDirectory;
    UPROPERTY(Config, EditAnywhere, Category = "Games") FDirectoryPath KotOR2Directory;
    /** Places the settings object under the Plugins category in Project Settings. */
    virtual FName GetCategoryName() const override { return TEXT("Plugins"); }
};
