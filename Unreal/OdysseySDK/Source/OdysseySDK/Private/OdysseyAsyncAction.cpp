// Odyssey Unreal adapter: OdysseyAsyncAction.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "OdysseyAsyncAction.h"
#include "OdysseySubsystem.h"
#include "Engine/Engine.h"

/** Creates a Blueprint async action for a terminal command; scripts retain normal local permissions. */
UOdysseyAsyncAction* UOdysseyAsyncAction::ExecuteOdysseyCommand(UObject* WorldContextObject, const FString& InCommand)
{
    UOdysseyAsyncAction* Action = NewObject<UOdysseyAsyncAction>();
    Action->Command = InCommand;
    Action->RegisterWithGameInstance(WorldContextObject);
    return Action;
}

/** Creates an async action that configures a game directory in the shared SDK session. */
UOdysseyAsyncAction* UOdysseyAsyncAction::ConfigureOdysseyGame(UObject* WorldContextObject, EOdysseyGame Game, const FString& Directory)
{ return ExecuteOdysseyCommand(WorldContextObject, UOdysseySubsystem::GameCommand(Game, Directory)); }

/** Creates an async action that discards the shared SDK session state. */
UOdysseyAsyncAction* UOdysseyAsyncAction::ResetOdysseySession(UObject* WorldContextObject)
{
    auto* Action = ExecuteOdysseyCommand(WorldContextObject, FString());
    Action->bReset = true;
    return Action;
}

/** Submits this Blueprint action through the engine subsystem. */
void UOdysseyAsyncAction::Activate()
{
    auto* Subsystem = GEngine ? GEngine->GetEngineSubsystem<UOdysseySubsystem>() : nullptr;
    if (!Subsystem) { Finish(FOdysseyCommandResult::Failure(TEXT("Odyssey subsystem is unavailable."))); return; }
    auto Callback = FOdysseyResultCallback::CreateUObject(this, &UOdysseyAsyncAction::Finish);
    if (bReset) Subsystem->ResetSession(Callback);
    else Subsystem->ExecuteCommand(Command, Callback);
}

/** Broadcasts Completed or Failed and releases this asynchronous Blueprint action. */
void UOdysseyAsyncAction::Finish(const FOdysseyCommandResult& Result)
{
    if (Result.bSuccess) Completed.Broadcast(Result);
    else Failed.Broadcast(Result);
    SetReadyToDestroy();
}
