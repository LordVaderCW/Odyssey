#include "OdysseySubsystem.h"
#include "OdysseyBridge.h"
#include "OdysseySettings.h"
#include "Interfaces/IPluginManager.h"
#include "Misc/Paths.h"

UOdysseySubsystem::UOdysseySubsystem() = default;
UOdysseySubsystem::UOdysseySubsystem(FVTableHelper& Helper) : Super(Helper) {}
UOdysseySubsystem::~UOdysseySubsystem() = default;
void UOdysseySubsystem::Deinitialize() { Disconnect(); Super::Deinitialize(); }
void UOdysseySubsystem::Disconnect() { check(IsInGameThread()); Bridge.Reset(); }

FString UOdysseySubsystem::GetTerminalExecutable() const
{
    const FString Override = GetDefault<UOdysseySettings>()->TerminalExecutable.FilePath;
    if (!Override.IsEmpty()) return FPaths::ConvertRelativePathToFull(Override);
    const auto Plugin = IPluginManager::Get().FindPlugin(TEXT("OdysseySDK"));
    return Plugin.IsValid() ? FPaths::ConvertRelativePathToFull(FPaths::Combine(Plugin->GetBaseDir(),
        TEXT("Binaries/ThirdParty/Odyssey/OdysseyDeveloperTerminal.exe"))) : FString();
}

FString UOdysseySubsystem::QuoteArgument(const FString& Argument)
{ return TEXT("\"") + Argument.Replace(TEXT("\""), TEXT("\"\"")) + TEXT("\""); }

FString UOdysseySubsystem::GameCommand(EOdysseyGame Game, const FString& Directory)
{ return FString::Printf(TEXT("game set %d %s"), Game == EOdysseyGame::KotOR ? 1 : 2, *QuoteArgument(Directory)); }

void UOdysseySubsystem::ExecuteCommand(const FString& Command, FOdysseyResultCallback Callback)
{
    check(IsInGameThread());
    if (Command.TrimStartAndEnd().IsEmpty() || Command.Len() > 32768)
    { Callback.ExecuteIfBound(FOdysseyCommandResult::Failure(TEXT("Enter a command of between 1 and 32768 characters."))); return; }
    Submit(TEXT("terminal_execute"), Command, MoveTemp(Callback));
}

void UOdysseySubsystem::ResetSession(FOdysseyResultCallback Callback)
{ Submit(TEXT("terminal_reset"), FString(), MoveTemp(Callback)); }

void UOdysseySubsystem::Submit(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback)
{
    check(IsInGameThread());
    if (!Bridge) Bridge = MakeUnique<FOdysseyBridge>(GetTerminalExecutable(), GetDefault<UOdysseySettings>()->CommandTimeoutSeconds);
    if (!Bridge->Enqueue(Tool, Value, Callback))
        Callback.ExecuteIfBound(FOdysseyCommandResult::Failure(TEXT("The Odyssey queue is full or the worker could not start.")));
}
