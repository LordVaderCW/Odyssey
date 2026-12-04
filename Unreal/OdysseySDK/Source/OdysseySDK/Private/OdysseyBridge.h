#pragma once
#include "CoreMinimal.h"
#include "Containers/Queue.h"
#include "HAL/PlatformProcess.h"
#include "HAL/Runnable.h"
#include "HAL/ThreadSafeBool.h"
#include "HAL/ThreadSafeCounter.h"
#include "OdysseyTypes.h"

class FJsonObject;
class FRunnableThread;

class FOdysseyBridge final : public FRunnable
{
public:
    FOdysseyBridge(FString InExecutable, float InTimeout);
    virtual ~FOdysseyBridge();
    bool Enqueue(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback);
    virtual uint32 Run() override;
    virtual void Stop() override;
private:
    struct FRequest { FString Tool; FString Value; FOdysseyResultCallback Callback; };
    FString Executable;
    float Timeout;
    TQueue<FRequest, EQueueMode::Mpsc> Queue;
    FThreadSafeBool bStopping = false;
    FThreadSafeCounter Pending;
    FEvent* Wake = nullptr;
    FRunnableThread* Thread = nullptr;
    FProcHandle Process;
    void* ReadOut = nullptr;
    void* WriteIn = nullptr;
    void* ReadError = nullptr;
    TArray<uint8> Incoming;
    TArray<uint8> Diagnostics;
    int32 NextId = 0;
    bool bSessionLost = false;
    bool Connect(FString& Error);
    void Close();
    bool Send(const TSharedRef<FJsonObject>& Message, FString& Error);
    bool Exchange(const FString& Method, const TSharedRef<FJsonObject>& Params, TSharedPtr<FJsonObject>& Result, FString& Error);
    bool ReadResponse(int32 Id, TSharedPtr<FJsonObject>& Result, FString& Error);
    FOdysseyCommandResult Execute(const FRequest& Request);
    static void Deliver(FOdysseyResultCallback Callback, FOdysseyCommandResult Result);
};
