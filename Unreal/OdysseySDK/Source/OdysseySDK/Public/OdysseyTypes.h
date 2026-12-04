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

    static FOdysseyCommandResult Failure(const FString& Message)
    {
        FOdysseyCommandResult Result;
        Result.Error = Message;
        return Result;
    }
};

DECLARE_DELEGATE_OneParam(FOdysseyResultCallback, const FOdysseyCommandResult&);
