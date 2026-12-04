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
    UOdysseySubsystem();
    UOdysseySubsystem(FVTableHelper& Helper);
    virtual ~UOdysseySubsystem();
    virtual void Deinitialize() override;
    void ExecuteCommand(const FString& Command, FOdysseyResultCallback Callback);
    void ResetSession(FOdysseyResultCallback Callback);
    UFUNCTION(BlueprintCallable, Category = "Odyssey") void Disconnect();
    UFUNCTION(BlueprintPure, Category = "Odyssey") FString GetTerminalExecutable() const;
    UFUNCTION(BlueprintPure, Category = "Odyssey") static FString QuoteArgument(const FString& Argument);
    UFUNCTION(BlueprintPure, Category = "Odyssey") static FString GameCommand(EOdysseyGame Game, const FString& Directory);
private:
    void Submit(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback);
    TUniquePtr<FOdysseyBridge> Bridge;
};
