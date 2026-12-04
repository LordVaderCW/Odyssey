#include "OdysseyAsyncAction.h"
#include "OdysseySubsystem.h"
#include "Engine/Engine.h"

UOdysseyAsyncAction* UOdysseyAsyncAction::ExecuteOdysseyCommand(UObject* WorldContextObject, const FString& InCommand)
{
    UOdysseyAsyncAction* Action = NewObject<UOdysseyAsyncAction>();
    Action->Command = InCommand;
    Action->RegisterWithGameInstance(WorldContextObject);
    return Action;
}

UOdysseyAsyncAction* UOdysseyAsyncAction::ConfigureOdysseyGame(UObject* WorldContextObject, EOdysseyGame Game, const FString& Directory)
{ return ExecuteOdysseyCommand(WorldContextObject, UOdysseySubsystem::GameCommand(Game, Directory)); }

UOdysseyAsyncAction* UOdysseyAsyncAction::ResetOdysseySession(UObject* WorldContextObject)
{
    auto* Action = ExecuteOdysseyCommand(WorldContextObject, FString());
    Action->bReset = true;
    return Action;
}

void UOdysseyAsyncAction::Activate()
{
    auto* Subsystem = GEngine ? GEngine->GetEngineSubsystem<UOdysseySubsystem>() : nullptr;
    if (!Subsystem) { Finish(FOdysseyCommandResult::Failure(TEXT("Odyssey subsystem is unavailable."))); return; }
    auto Callback = FOdysseyResultCallback::CreateUObject(this, &UOdysseyAsyncAction::Finish);
    if (bReset) Subsystem->ResetSession(Callback);
    else Subsystem->ExecuteCommand(Command, Callback);
}

void UOdysseyAsyncAction::Finish(const FOdysseyCommandResult& Result)
{
    if (Result.bSuccess) Completed.Broadcast(Result);
    else Failed.Broadcast(Result);
    SetReadyToDestroy();
}
