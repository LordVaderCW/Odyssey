// Odyssey Unreal adapter: OdysseySubsystem.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "OdysseySubsystem.h"
#include "OdysseyBridge.h"
#include "OdysseySettings.h"
#include "Interfaces/IPluginManager.h"
#include "Misc/Paths.h"

/** Constructs the engine-wide SDK subsystem, including Unreal hot-reload construction support. */
UOdysseySubsystem::UOdysseySubsystem() = default;
/** Constructs the engine-wide SDK subsystem, including Unreal hot-reload construction support. */
UOdysseySubsystem::UOdysseySubsystem(FVTableHelper& Helper) : Super(Helper) {}
/** Destroys the subsystem and its owned bridge. */
UOdysseySubsystem::~UOdysseySubsystem() = default;
/** Disconnects the SDK session before engine-subsystem shutdown. */
void UOdysseySubsystem::Deinitialize() { Disconnect(); Super::Deinitialize(); }
/** Disconnects the shared SDK session and discards unsaved host state. */
void UOdysseySubsystem::Disconnect() { check(IsInGameThread()); Bridge.Reset(); }

/** Resolves the configured terminal executable or the bundled x86 host. */
FString UOdysseySubsystem::GetTerminalExecutable() const
{
    const FString Override = GetDefault<UOdysseySettings>()->TerminalExecutable.FilePath;
    if (!Override.IsEmpty()) return FPaths::ConvertRelativePathToFull(Override);
    const auto Plugin = IPluginManager::Get().FindPlugin(TEXT("OdysseySDK"));
    return Plugin.IsValid() ? FPaths::ConvertRelativePathToFull(FPaths::Combine(Plugin->GetBaseDir(),
        TEXT("Binaries/ThirdParty/Odyssey/OdysseyDeveloperTerminal.exe"))) : FString();
}

/** Quotes one terminal argument and doubles embedded quotation marks. */
FString UOdysseySubsystem::QuoteArgument(const FString& Argument)
{ return TEXT("\"") + Argument.Replace(TEXT("\""), TEXT("\"\"")) + TEXT("\""); }

/** Builds a quoted game-configuration command for the selected game and directory. */
FString UOdysseySubsystem::GameCommand(EOdysseyGame Game, const FString& Directory)
{ return FString::Printf(TEXT("game set %d %s"), Game == EOdysseyGame::KotOR ? 1 : 2, *QuoteArgument(Directory)); }

/** Queues a terminal command; completion is delivered on the game thread. */
void UOdysseySubsystem::ExecuteCommand(const FString& Command, FOdysseyResultCallback Callback)
{
    check(IsInGameThread());
    if (Command.TrimStartAndEnd().IsEmpty() || Command.Len() > 32768)
    { Callback.ExecuteIfBound(FOdysseyCommandResult::Failure(TEXT("Enter a command of between 1 and 32768 characters."))); return; }
    /** Creates the bridge when needed and submits a tool request with a completion callback. */
    Submit(TEXT("terminal_execute"), Command, MoveTemp(Callback));
}

/** Queues a reset that discards loaded resources, edits and configured game paths. */
void UOdysseySubsystem::ResetSession(FOdysseyResultCallback Callback)
{ Submit(TEXT("terminal_reset"), FString(), MoveTemp(Callback)); }

/** Creates the bridge when needed and submits a tool request with a completion callback. */
void UOdysseySubsystem::Submit(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback)
{
    check(IsInGameThread());
    if (!Bridge) Bridge = MakeUnique<FOdysseyBridge>(GetTerminalExecutable(), GetDefault<UOdysseySettings>()->CommandTimeoutSeconds);
    if (!Bridge->Enqueue(Tool, Value, Callback))
        Callback.ExecuteIfBound(FOdysseyCommandResult::Failure(TEXT("The Odyssey queue is full or the worker could not start.")));
}
