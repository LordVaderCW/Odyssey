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
    UFUNCTION(BlueprintCallable, meta = (BlueprintInternalUseOnly = "true", WorldContext = "WorldContextObject"), Category = "Odyssey")
    static UOdysseyAsyncAction* ExecuteOdysseyCommand(UObject* WorldContextObject, const FString& Command);
    UFUNCTION(BlueprintCallable, meta = (BlueprintInternalUseOnly = "true", WorldContext = "WorldContextObject"), Category = "Odyssey")
    static UOdysseyAsyncAction* ConfigureOdysseyGame(UObject* WorldContextObject, EOdysseyGame Game, const FString& Directory);
    UFUNCTION(BlueprintCallable, meta = (BlueprintInternalUseOnly = "true", WorldContext = "WorldContextObject"), Category = "Odyssey")
    static UOdysseyAsyncAction* ResetOdysseySession(UObject* WorldContextObject);
    virtual void Activate() override;
private:
    FString Command;
    bool bReset = false;
    void Finish(const FOdysseyCommandResult& Result);
};
