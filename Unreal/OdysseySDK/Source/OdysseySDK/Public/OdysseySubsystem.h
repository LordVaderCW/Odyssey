// Odyssey Unreal adapter: OdysseySubsystem.h
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#pragma once
#include "CoreMinimal.h"
#include "Subsystems/EngineSubsystem.h"
#include "OdysseyTypes.h"
#include "OdysseySubsystem.generated.h"

class FOdysseyBridge;

// One session per Unreal process, shared by the editor and Blueprints.
UCLASS()
class ODYSSEYSDK_API UOdysseySubsystem : public UEngineSubsystem
{
    GENERATED_BODY()
public:
    /** Constructs the engine-wide SDK subsystem, including Unreal hot-reload construction support. */
    UOdysseySubsystem();
    /** Constructs the engine-wide SDK subsystem, including Unreal hot-reload construction support. */
    UOdysseySubsystem(FVTableHelper& Helper);
    /** Destroys the subsystem and its owned bridge. */
    virtual ~UOdysseySubsystem();
    /** Disconnects the SDK session before engine-subsystem shutdown. */
    virtual void Deinitialize() override;
    /** Queues a terminal command; completion is delivered on the game thread. */
    void ExecuteCommand(const FString& Command, FOdysseyResultCallback Callback);
    /** Queues a reset that discards loaded resources, edits and configured game paths. */
    void ResetSession(FOdysseyResultCallback Callback);
    /** Disconnects the shared SDK session and discards unsaved host state. */
    /** Resolves the configured terminal executable or the bundled x86 host. */
    UFUNCTION(BlueprintCallable, Category = "Odyssey") void Disconnect();
    /** Quotes one terminal argument and doubles embedded quotation marks. */
    UFUNCTION(BlueprintPure, Category = "Odyssey") FString GetTerminalExecutable() const;
    /** Builds a quoted game-configuration command for the selected game and directory. */
    UFUNCTION(BlueprintPure, Category = "Odyssey") static FString QuoteArgument(const FString& Argument);
    UFUNCTION(BlueprintPure, Category = "Odyssey") static FString GameCommand(EOdysseyGame Game, const FString& Directory);
private:
    /** Creates the bridge when needed and submits a tool request with a completion callback. */
    void Submit(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback);
    TUniquePtr<FOdysseyBridge> Bridge;
};
