// Odyssey Unreal adapter: OdysseyAsyncAction.h
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#pragma once
#include "CoreMinimal.h"
#include "Kismet/BlueprintAsyncActionBase.h"
#include "OdysseyTypes.h"
#include "OdysseyAsyncAction.generated.h"

DECLARE_DYNAMIC_MULTICAST_DELEGATE_OneParam(FOdysseyAsyncResult, const FOdysseyCommandResult&, Result);

UCLASS()
class ODYSSEYSDK_API UOdysseyAsyncAction : public UBlueprintAsyncActionBase
{
    GENERATED_BODY()
public:
    UPROPERTY(BlueprintAssignable) FOdysseyAsyncResult Completed;
    UPROPERTY(BlueprintAssignable) FOdysseyAsyncResult Failed;

    // Scripts and plugins retain their normal local file/process access.
    /** Creates a Blueprint async action for a terminal command; scripts retain normal local permissions. */
    UFUNCTION(BlueprintCallable, meta = (BlueprintInternalUseOnly = "true", WorldContext = "WorldContextObject"), Category = "Odyssey")
    static UOdysseyAsyncAction* ExecuteOdysseyCommand(UObject* WorldContextObject, const FString& Command);
    /** Creates an async action that configures a game directory in the shared SDK session. */
    UFUNCTION(BlueprintCallable, meta = (BlueprintInternalUseOnly = "true", WorldContext = "WorldContextObject"), Category = "Odyssey")
    static UOdysseyAsyncAction* ConfigureOdysseyGame(UObject* WorldContextObject, EOdysseyGame Game, const FString& Directory);
    /** Creates an async action that discards the shared SDK session state. */
    UFUNCTION(BlueprintCallable, meta = (BlueprintInternalUseOnly = "true", WorldContext = "WorldContextObject"), Category = "Odyssey")
    static UOdysseyAsyncAction* ResetOdysseySession(UObject* WorldContextObject);
    /** Submits this Blueprint action through the engine subsystem. */
    virtual void Activate() override;
private:
    FString Command;
    bool bReset = false;
    /** Broadcasts Completed or Failed and releases this asynchronous Blueprint action. */
    void Finish(const FOdysseyCommandResult& Result);
};
