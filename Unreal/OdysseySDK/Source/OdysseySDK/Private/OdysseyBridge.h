// Odyssey Unreal adapter: OdysseyBridge.h
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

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
    /** Creates the worker thread and wake event; clamps the timeout to 1-600 seconds. */
    FOdysseyBridge(FString InExecutable, float InTimeout);
    /** Stops and joins the worker before releasing the pooled wake event. */
    virtual ~FOdysseyBridge();
    /** Queues a tool call; returns false when stopping, unavailable, or at the 64-request limit. */
    bool Enqueue(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback);
    /** Processes requests sequentially until stopped, then fails remaining queued requests. */
    virtual uint32 Run() override;
    /** Requests worker shutdown and wakes the queue so pending work can be cancelled. */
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
    /** Starts and initializes the private terminal process, or reports a lost/failed session. */
    bool Connect(FString& Error);
    /** Closes process and pipe resources owned by this bridge. */
    void Close();
    /** Serializes a JSON-RPC message to the child input pipe; reports transport errors. */
    bool Send(const TSharedRef<FJsonObject>& Message, FString& Error);
    /** Sends a numbered request and waits for its matching response on the worker thread. */
    bool Exchange(const FString& Method, const TSharedRef<FJsonObject>& Params, TSharedPtr<FJsonObject>& Result, FString& Error);
    /** Reads the matching response while enforcing timeout and process-lifetime checks. */
    bool ReadResponse(int32 Id, TSharedPtr<FJsonObject>& Result, FString& Error);
    /** Executes a queued MCP tool request and converts its response to an Unreal result. */
    FOdysseyCommandResult Execute(const FRequest& Request);
    /** Dispatches the completion callback on the Unreal game thread. */
    static void Deliver(FOdysseyResultCallback Callback, FOdysseyCommandResult Result);
};
