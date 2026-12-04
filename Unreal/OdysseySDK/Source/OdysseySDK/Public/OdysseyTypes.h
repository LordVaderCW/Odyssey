// Odyssey Unreal adapter: OdysseyTypes.h
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#pragma once
#include "CoreMinimal.h"
#include "OdysseyTypes.generated.h"

UENUM(BlueprintType)
enum class EOdysseyGame : uint8
{
    KotOR UMETA(DisplayName = "Knights of the Old Republic"),
    KotOR2 UMETA(DisplayName = "Knights of the Old Republic II")
};

USTRUCT(BlueprintType)
struct ODYSSEYSDK_API FOdysseyCommandResult
{
    GENERATED_BODY()
    UPROPERTY(BlueprintReadOnly, Category = "Odyssey") bool bSuccess = false;
    UPROPERTY(BlueprintReadOnly, Category = "Odyssey") int32 ExitCode = -1;
    UPROPERTY(BlueprintReadOnly, Category = "Odyssey") FString Output;
    UPROPERTY(BlueprintReadOnly, Category = "Odyssey") FString Error;
    UPROPERTY(BlueprintReadOnly, Category = "Odyssey") bool bTruncated = false;

    /** Constructs an unsuccessful command result containing the supplied error message. */
    static FOdysseyCommandResult Failure(const FString& Message)
    {
        FOdysseyCommandResult Result;
        Result.Error = Message;
        return Result;
    }
};

DECLARE_DELEGATE_OneParam(FOdysseyResultCallback, const FOdysseyCommandResult&);
