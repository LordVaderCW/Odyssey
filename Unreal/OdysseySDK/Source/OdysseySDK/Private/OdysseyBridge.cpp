// Odyssey Unreal adapter: OdysseyBridge.cpp
// Copyright (C) 2026 LordVaderCW
// SPDX-License-Identifier: GPL-3.0-only
// Licensed under GNU GPL version 3 only; see LICENSE. No warranty.

#include "OdysseyBridge.h"
#include "Async/Async.h"
#include "Dom/JsonObject.h"
#include "HAL/FileManager.h"
#include "HAL/RunnableThread.h"
#include "Misc/Paths.h"
#include "Serialization/JsonReader.h"
#include "Serialization/JsonSerializer.h"
#include "Policies/CondensedJsonPrintPolicy.h"

namespace
{
    /** Decodes the buffered UTF-8 protocol bytes into an Unreal string. */
    FString DecodeUtf8(const TArray<uint8>& Bytes)
    {
        if (Bytes.IsEmpty()) return FString();
        const FUTF8ToTCHAR Converted(reinterpret_cast<const ANSICHAR*>(Bytes.GetData()), Bytes.Num());
        return FString(Converted.Length(), Converted.Get());
    }
}

/** Creates the worker thread and wake event; clamps the timeout to 1-600 seconds. */
FOdysseyBridge::FOdysseyBridge(FString InExecutable, float InTimeout)
    : Executable(MoveTemp(InExecutable)), Timeout(FMath::Clamp(InTimeout, 1.0f, 600.0f))
{
    Wake = FPlatformProcess::GetSynchEventFromPool(false);
    Thread = FRunnableThread::Create(this, TEXT("Odyssey SDK Bridge"));
}

/** Stops and joins the worker before releasing the pooled wake event. */
FOdysseyBridge::~FOdysseyBridge()
{
    /** Requests worker shutdown and wakes the queue so pending work can be cancelled. */
    Stop();
    if (Thread) { Thread->WaitForCompletion(); delete Thread; }
    FPlatformProcess::ReturnSynchEventToPool(Wake);
}

/** Queues a tool call; returns false when stopping, unavailable, or at the 64-request limit. */
bool FOdysseyBridge::Enqueue(const FString& Tool, const FString& Value, FOdysseyResultCallback Callback)
{
    if (!Thread || bStopping || Pending.GetValue() >= 64) return false;
    Pending.Increment();
    Queue.Enqueue({ Tool, Value, MoveTemp(Callback) });
    Wake->Trigger();
    return true;
}

/** Requests worker shutdown and wakes the queue so pending work can be cancelled. */
void FOdysseyBridge::Stop() { bStopping = true; Wake->Trigger(); }

/** Dispatches the completion callback on the Unreal game thread. */
void FOdysseyBridge::Deliver(FOdysseyResultCallback Callback, FOdysseyCommandResult Result)
{
    AsyncTask(ENamedThreads::GameThread, [Callback = MoveTemp(Callback), Result = MoveTemp(Result)]() mutable {
        Callback.ExecuteIfBound(Result);
    });
}

/** Processes requests sequentially until stopped, then fails remaining queued requests. */
uint32 FOdysseyBridge::Run()
{
    while (!bStopping)
    {
        FRequest Request;
        if (!Queue.Dequeue(Request)) { Wake->Wait(50); continue; }
        FOdysseyCommandResult Result = Execute(Request);
        /** Dispatches the completion callback on the Unreal game thread. */
        Deliver(MoveTemp(Request.Callback), MoveTemp(Result));
        Pending.Decrement();
    }
    /** Closes process and pipe resources owned by this bridge. */
    Close();
    FRequest Request;
    while (Queue.Dequeue(Request))
    {
        /** Dispatches the completion callback on the Unreal game thread. */
        Deliver(MoveTemp(Request.Callback), FOdysseyCommandResult::Failure(TEXT("Odyssey connection closed. The command was not run.")));
        Pending.Decrement();
    }
    return 0;
}

/** Starts and initializes the private terminal process, or reports a lost/failed session. */
bool FOdysseyBridge::Connect(FString& Error)
{
    if (Process.IsValid() && FPlatformProcess::IsProcRunning(Process)) return true;
    if (Process.IsValid()) bSessionLost = true;
    /** Closes process and pipe resources owned by this bridge. */
    Close();
    if (bSessionLost)
    {
        Error = TEXT("The Odyssey session ended. Disconnect, then configure the game again; in-memory state was lost."); return false;
    }
    if (!IFileManager::Get().FileExists(*Executable))
    {
        Error = TEXT("Odyssey terminal not found. Stage the host or set its executable in Project Settings > Plugins > Odyssey SDK. Path: ") + Executable;
        return false;
    }
    void* ChildOut = nullptr;
    void* ChildIn = nullptr;
    void* ChildError = nullptr;
    const bool bPipes = FPlatformProcess::CreatePipe(ReadOut, ChildOut) &&
        FPlatformProcess::CreatePipe(ChildIn, WriteIn, true) && FPlatformProcess::CreatePipe(ReadError, ChildError);
    if (bPipes)
        Process = FPlatformProcess::CreateProc(*Executable, TEXT("--mcp"), false, true, true, nullptr,
            0, *FPaths::GetPath(Executable), ChildOut, ChildIn, ChildError);
    FPlatformProcess::ClosePipe(nullptr, ChildOut);
    FPlatformProcess::ClosePipe(ChildIn, nullptr);
    FPlatformProcess::ClosePipe(nullptr, ChildError);
    if (!Process.IsValid())
    { Close(); Error = TEXT("Could not start Odyssey. Check the .NET Framework installation and host DLLs."); return false; }
    const TSharedRef<FJsonObject> Params = MakeShared<FJsonObject>();
    Params->SetStringField(TEXT("protocolVersion"), TEXT("2025-11-25"));
    Params->SetObjectField(TEXT("capabilities"), MakeShared<FJsonObject>());
    const TSharedRef<FJsonObject> Client = MakeShared<FJsonObject>();
    Client->SetStringField(TEXT("name"), TEXT("odyssey-unreal"));
    Client->SetStringField(TEXT("version"), TEXT("0.1.0"));
    Params->SetObjectField(TEXT("clientInfo"), Client);
    TSharedPtr<FJsonObject> Result;
    if (!Exchange(TEXT("initialize"), Params, Result, Error)) { Close(); return false; }
    FString Version;
    if (!Result->TryGetStringField(TEXT("protocolVersion"), Version) || Version != TEXT("2025-11-25"))
    { Error = TEXT("Unsupported MCP protocol version."); Close(); return false; }
    const TSharedRef<FJsonObject> Ready = MakeShared<FJsonObject>();
    Ready->SetStringField(TEXT("jsonrpc"), TEXT("2.0"));
    Ready->SetStringField(TEXT("method"), TEXT("notifications/initialized"));
    if (!Send(Ready, Error)) { Close(); return false; }
    return true;
}

/** Closes process and pipe resources owned by this bridge. */
void FOdysseyBridge::Close()
{
    FPlatformProcess::ClosePipe(nullptr, WriteIn); WriteIn = nullptr;
    if (Process.IsValid())
    {
        const double Deadline = FPlatformTime::Seconds() + 0.25;
        while (FPlatformProcess::IsProcRunning(Process) && FPlatformTime::Seconds() < Deadline)
            FPlatformProcess::Sleep(0.01f);
        if (FPlatformProcess::IsProcRunning(Process)) FPlatformProcess::TerminateProc(Process, true);
        FPlatformProcess::CloseProc(Process);
        Process.Reset();
    }
    FPlatformProcess::ClosePipe(ReadOut, nullptr); ReadOut = nullptr;
    FPlatformProcess::ClosePipe(ReadError, nullptr); ReadError = nullptr;
    Incoming.Reset(); Diagnostics.Reset();
}

/** Serializes a JSON-RPC message to the child input pipe; reports transport errors. */
bool FOdysseyBridge::Send(const TSharedRef<FJsonObject>& Message, FString& Error)
{
    FString Text;
    const auto Writer = TJsonWriterFactory<TCHAR, TCondensedJsonPrintPolicy<TCHAR>>::Create(&Text);
    FJsonSerializer::Serialize(Message, Writer);
    Text += TEXT("\n");
    FTCHARToUTF8 Bytes(*Text);
    int32 Written = 0;
    if (!FPlatformProcess::WritePipe(WriteIn, reinterpret_cast<const uint8*>(Bytes.Get()), Bytes.Length(), &Written) || Written != Bytes.Length())
    { Error = TEXT("Could not send the command to Odyssey."); return false; }
    return true;
}

/** Sends a numbered request and waits for its matching response on the worker thread. */
bool FOdysseyBridge::Exchange(const FString& Method, const TSharedRef<FJsonObject>& Params, TSharedPtr<FJsonObject>& Result, FString& Error)
{
    const int32 Id = ++NextId;
    const TSharedRef<FJsonObject> Message = MakeShared<FJsonObject>();
    Message->SetStringField(TEXT("jsonrpc"), TEXT("2.0"));
    Message->SetNumberField(TEXT("id"), Id);
    Message->SetStringField(TEXT("method"), Method);
    Message->SetObjectField(TEXT("params"), Params);
    /** Serializes a JSON-RPC message to the child input pipe; reports transport errors. */
    return Send(Message, Error) && ReadResponse(Id, Result, Error);
}

/** Reads the matching response while enforcing timeout and process-lifetime checks. */
bool FOdysseyBridge::ReadResponse(int32 Id, TSharedPtr<FJsonObject>& Result, FString& Error)
{
    const double Deadline = FPlatformTime::Seconds() + Timeout;
    while (!bStopping && FPlatformTime::Seconds() < Deadline)
    {
        TArray<uint8> Bytes;
        FPlatformProcess::ReadPipeToArray(ReadOut, Bytes);
        Incoming.Append(Bytes);
        Bytes.Reset();
        FPlatformProcess::ReadPipeToArray(ReadError, Bytes);
        Diagnostics.Append(Bytes.GetData(), FMath::Min(Bytes.Num(), 65536 - Diagnostics.Num()));
        if (Incoming.Num() > 4 * 1024 * 1024) { Error = TEXT("Odyssey response exceeded 4 MiB."); return false; }
        int32 End;
        while (Incoming.Find(static_cast<uint8>('\n'), End))
        {
            TArray<uint8> Line;
            Line.Append(Incoming.GetData(), End);
            Incoming.RemoveAt(0, End + 1, EAllowShrinking::No);
            TSharedPtr<FJsonObject> Message;
            if (!FJsonSerializer::Deserialize(TJsonReaderFactory<>::Create(DecodeUtf8(Line)), Message) || !Message.IsValid())
            { Error = TEXT("Odyssey wrote invalid JSON to the protocol stream."); return false; }
            if (!Message->HasField(TEXT("id"))) continue;
            double ResponseId;
            if (!Message->TryGetNumberField(TEXT("id"), ResponseId) || ResponseId != Id)
            { Error = TEXT("Unexpected Odyssey response identifier."); return false; }
            const TSharedPtr<FJsonObject>* Object;
            if (Message->TryGetObjectField(TEXT("error"), Object))
            {
                (*Object)->TryGetStringField(TEXT("message"), Error);
                if (Error.IsEmpty()) Error = TEXT("Odyssey returned a protocol error.");
                return false;
            }
            if (!Message->TryGetObjectField(TEXT("result"), Object))
            { Error = TEXT("Odyssey response did not contain a result."); return false; }
            Result = *Object;
            return true;
        }
        if (!FPlatformProcess::IsProcRunning(Process))
        { Error = TEXT("Odyssey process exited. ") + DecodeUtf8(Diagnostics); return false; }
        FPlatformProcess::Sleep(0.01f);
    }
    Error = bStopping ? TEXT("Odyssey connection closed.") : TEXT("Odyssey command timed out. The host was stopped; session state was lost.");
    return false;
}

/** Executes a queued MCP tool request and converts its response to an Unreal result. */
FOdysseyCommandResult FOdysseyBridge::Execute(const FRequest& Request)
{
    FString Error;
    if (!Connect(Error)) return FOdysseyCommandResult::Failure(Error);
    const TSharedRef<FJsonObject> Params = MakeShared<FJsonObject>();
    Params->SetStringField(TEXT("name"), Request.Tool);
    const TSharedRef<FJsonObject> Arguments = MakeShared<FJsonObject>();
    if (Request.Tool == TEXT("terminal_execute")) Arguments->SetStringField(TEXT("command"), Request.Value);
    Params->SetObjectField(TEXT("arguments"), Arguments);
    TSharedPtr<FJsonObject> Response;
    if (!Exchange(TEXT("tools/call"), Params, Response, Error))
    { bSessionLost = true; Close(); return FOdysseyCommandResult::Failure(Error); }
    const TSharedPtr<FJsonObject>* Data;
    FOdysseyCommandResult Result;
    double ExitCode;
    bool bIsError;
    if (!Response->TryGetObjectField(TEXT("structuredContent"), Data) ||
        !(*Data)->TryGetNumberField(TEXT("exitCode"), ExitCode) ||
        !(*Data)->TryGetStringField(TEXT("stdout"), Result.Output) ||
        !(*Data)->TryGetStringField(TEXT("stderr"), Result.Error) ||
        !(*Data)->TryGetBoolField(TEXT("truncated"), Result.bTruncated) ||
        !Response->TryGetBoolField(TEXT("isError"), bIsError))
        /** Constructs an unsuccessful command result containing the supplied error message. */
        return FOdysseyCommandResult::Failure(TEXT("Odyssey returned an incomplete tool result."));
    Result.ExitCode = static_cast<int32>(ExitCode);
    Result.bSuccess = !bIsError && Result.ExitCode == 0;
    return Result;
}
